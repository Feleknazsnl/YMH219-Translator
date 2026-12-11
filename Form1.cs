namespace YMH219_Translator;

public partial class Form1 : Form
{
    private readonly CeviriServisi _ceviriServisi = new();

    public Form1()
    {
        InitializeComponent();
    }

    private void Form1_Load(object? sender, EventArgs e)
    {
        List<LanguageOption> kaynakDiller =
        [
            new() { Name = "Türkçe", Code = "tr" },
            new() { Name = "İngilizce", Code = "en" },
            new() { Name = "Almanca", Code = "de" },
            new() { Name = "Fransızca", Code = "fr" },
            new() { Name = "İspanyolca", Code = "es" },
            new() { Name = "İtalyanca", Code = "it" },
            new() { Name = "Arapça", Code = "ar" },
            new() { Name = "Rusça", Code = "ru" }
        ];

        List<LanguageOption> hedefDiller = kaynakDiller
            .Select(d => new LanguageOption { Name = d.Name, Code = d.Code })
            .ToList();

        cmbKaynakDil.DataSource = kaynakDiller;
        cmbHedefDil.DataSource = hedefDiller;

        cmbKaynakDil.SelectedIndex = 0; // Türkçe
        cmbHedefDil.SelectedIndex = 1; // İngilizce
    }

    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        int kaynakIndex = cmbKaynakDil.SelectedIndex;
        int hedefIndex = cmbHedefDil.SelectedIndex;

        if (kaynakIndex >= 0 && hedefIndex >= 0)
        {
            cmbKaynakDil.SelectedIndex = hedefIndex;
            cmbHedefDil.SelectedIndex = kaynakIndex;
        }
    }

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        string kaynakMetin = txtKaynakMetin.Text;

        if (string.IsNullOrWhiteSpace(kaynakMetin))
        {
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Text = "Lütfen çevrilecek bir metin girin.";
            MessageBox.Show(
                "Çeviri yapabilmek için önce kaynak metin kutusuna bir metin yazmalısın.",
                "Eksik Girdi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            txtKaynakMetin.Focus();
            return;
        }

        if (cmbKaynakDil.SelectedItem is not LanguageOption kaynakDil ||
            cmbHedefDil.SelectedItem is not LanguageOption hedefDil)
        {
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Text = "Lütfen kaynak ve hedef dili seçin.";
            return;
        }

        btnCevir.Enabled = false;
        btnDegistir.Enabled = false;
        UseWaitCursor = true;
        lblDurum.ForeColor = Color.DodgerBlue;
        lblDurum.Text = "Çevriliyor, lütfen bekleyin...";
        txtHedefMetin.Clear();

        try
        {
            string ceviri = await _ceviriServisi.CevirAsync(
                kaynakMetin,
                kaynakDil.Code,
                hedefDil.Code);

            txtHedefMetin.Text = ceviri;
            lblDurum.ForeColor = Color.SeaGreen;
            lblDurum.Text = $"Çeviri tamamlandı ({kaynakDil.Code} -> {hedefDil.Code}).";
        }
        catch (Exception ex)
        {
            lblDurum.ForeColor = Color.Firebrick;
            lblDurum.Text = "Çeviri başarısız oldu.";
            MessageBox.Show(
                ex.Message,
                "Çeviri Hatası",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            UseWaitCursor = false;
            btnCevir.Enabled = true;
            btnDegistir.Enabled = true;
        }
    }
}