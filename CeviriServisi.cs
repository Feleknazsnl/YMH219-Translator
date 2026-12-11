using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace YMH219_Translator;

public sealed class CeviriServisi
{
    private static readonly HttpClient HttpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(15)
    };

    public async Task<string> CevirAsync(
        string metin,
        string kaynakDil,
        string hedefDil,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(metin))
        {
            throw new ArgumentException("Çevrilecek metin boþ olamaz.", nameof(metin));
        }

        if (kaynakDil == hedefDil)
        {
            return metin.Trim();
        }

        string encodedText = Uri.EscapeDataString(metin.Trim());
        string langPair = Uri.EscapeDataString($"{kaynakDil}|{hedefDil}");
        string url = $"https://api.mymemory.translated.net/get?q={encodedText}&langpair={langPair}";

        try
        {
            using HttpResponseMessage response = await HttpClient.GetAsync(url, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Çeviri servisi geçici olarak yanýt veremedi (HTTP {(int)response.StatusCode}).");
            }

            MyMemoryResponse? payload = await response.Content
                .ReadFromJsonAsync<MyMemoryResponse>(cancellationToken: cancellationToken);

            string? translated = payload?.ResponseData?.TranslatedText;

            if (string.IsNullOrWhiteSpace(translated))
            {
                string detail = string.IsNullOrWhiteSpace(payload?.ResponseDetails)
                    ? "Servisten geçerli bir çeviri metni alýnamadý."
                    : payload.ResponseDetails;
                throw new InvalidOperationException(detail);
            }

            return translated;
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new TimeoutException("Çeviri isteði zaman aþýmýna uðradý. Ýnternet baðlantýný kontrol et.");
        }
        catch (HttpRequestException)
        {
            throw new InvalidOperationException(
                "Ýnternet baðlantýsý kurulamadý veya çeviri servisine eriþilemiyor.");
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("Çeviri servisinden dönen yanýt çözümlenemedi.");
        }
    }
}
