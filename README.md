# YMH219 — Çok Dilli Çeviri Uygulaması (Multi-lingual Translator)



Bu proje, nesne tabanlı programlama ilkelerine uygun olarak modüler yapıda geliştirilmiş bir **C# Windows Forms (.NET)** çok dilli çeviri masaüstü uygulamasıdır. Uygulama, seçilen kaynak ve hedef dil çiftine göre metinleri asenkron olarak çevirir, yanıtları veri modellerine dönüştürür ve ağ, servis veya kullanıcı girdisi kaynaklı durumları kontrollü bir şekilde yönetir.



---



## Kullanılan Teknolojiler ve NuGet Paketleri



* **Programlama Dili ve Çerçeve:** C#, .NET (Windows Forms)

* **Ağ İletişimi ve JSON Serileştirme:** `System.Net.Http.HttpClient`, `System.Text.Json`

* **Çeviri Servisi:** [MyMemory Translation API](https://mymemory.translated.net/) (ücretsiz erişim; API anahtarı gerektirmez)

* **NuGet Paketleri:** Harici üçüncü parti NuGet paketi kullanılmamıştır; .NET temel sınıf kitaplıkları yeterlidir.

* **Sürüm Kontrolü ve Ortam:** Git / GitHub, Visual Studio (Windows Forms .NET), `.gitignore` ile derleme ve IDE artıklarının (`bin/`, `obj/`, `.vs/`) hariç tutulması



---



## Proje Mimarisi ve Modüler Yapı



Kod tabanı sorumlulukların ayrılması (Separation of Concerns) prensibine göre düzenlenmiştir:



* **`CeviriServisi.cs`:** Dış çeviri servisiyle (`HttpClient`) asenkron iletişim kuran, URL ve dil çifti parametresini hazırlayan, JSON yanıtını ayrıştıran ve ağ/HTTP/JSON istisnalarını yakalayan servis katmanı.

* **`TranslationModels.cs`:** Dil seçenekleri ve çeviri API yanıtı/sonucu için kullanılan veri modelleri ve yapıları.

* **`Form1` (`Form1.cs` / `Form1.Designer.cs`):** Kullanıcı arayüzü bileşenleri, dil seçimi ve dil değiştirme işlemleri, buton/alan durumlarının yönetilmesi ve kullanıcıya durum etiketi (`Label`) ile hata penceresi (`MessageBox`) üzerinden geri bildirim sağlanması.



---



## Uygulamanın Temel Özellikleri



* **Hazır Dil Listesi ile Kolay Seçim:** Kaynak dil ve hedef dil seçimi için açılır liste (`ComboBox`) desteği ve dilleri tek tıkla yer değiştirme (`⇄`) özelliği.

* **Asenkron Çeviri Akışı (`async/await`):** Çeviri isteği sırasında arayüzün donmasını önleyen asenkron çalışma yapısı; istek devam ederken kontrollerin kilitlenmesi ve `try-finally` bloğu ile işlem bitiminde durumun güvenli biçimde geri yüklenmesi.

* **Kapsamlı Hata Yönetimi ve Kullanıcı Geri Bildirimi:** Boş metin kontrolü, ağ bağlantı kopukluğu, zaman aşımı, erişilemeyen servis uç noktası ve geçersiz/beklenmeyen JSON yanıtları için anlamlı hata mesajları (`MessageBox`) ve durum çubuğu/etiketi (`Label`) bilgilendirmesi.

* **Temiz ve İzlenebilir Git Geçmişi:** Özelliklerin aşamalı commit'lerle işlenmesi ve derleme çıktılarının `.gitignore` ile repo dışında tutulması.



---



## Kurulum ve Çalıştırma Adımları

1. Depoyu yerel makineye klonla:

```bash
git clone https://github.com/Feleknazsnl/YMH219-Translator.git

---
``` 

## Ekran Görüntüleri

### Başarılı Çeviri
![Başarılı Çeviri](basarili-ceviri.png)

### Hata Durumu
![Hata Durumu](hata-durumu.png)



## Bilinen Sınırlamalar / Geliştirme Notları

* Çeviri işlemleri ücretsiz MyMemory Translation API servisine bağlı çalıştığından, kullanım sınırları, ağ kesintileri veya dış servis yanıt gecikmeleri çeviri sonucunu etkileyebilir.
* Harici üçüncü parti çeviri veya önbellekleme kütüphanesi kullanılmadığı için çeviri geçmişi kalıcı olarak saklanmamaktadır.
* İleride çeviri geçmişi listeleme, panoya kopyalama ve ek dil/arayüz geliştirmeleri yapılabilir.



**Öğrenci Adı Soyadı:** Feleknaz Sanli

**Öğrenci Numarası:** 240541039  

**Ders:** Nesne Tabanlı Programlama (YMH219) — Ek Uygulama Ödevi  


