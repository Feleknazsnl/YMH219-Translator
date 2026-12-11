namespace YMH219_Translator;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private Label lblKaynakDil = null!;
    private ComboBox cmbKaynakDil = null!;
    private Label lblHedefDil = null!;
    private ComboBox cmbHedefDil = null!;
    private Button btnDegistir = null!;
    private Label lblKaynakMetin = null!;
    private TextBox txtKaynakMetin = null!;
    private Button btnCevir = null!;
    private Label lblHedefMetin = null!;
    private TextBox txtHedefMetin = null!;
    private Label lblDurum = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblKaynakDil = new Label();
        cmbKaynakDil = new ComboBox();
        lblHedefDil = new Label();
        cmbHedefDil = new ComboBox();
        btnDegistir = new Button();
        lblKaynakMetin = new Label();
        txtKaynakMetin = new TextBox();
        btnCevir = new Button();
        lblHedefMetin = new Label();
        txtHedefMetin = new TextBox();
        lblDurum = new Label();

        SuspendLayout();

        // lblKaynakDil
        lblKaynakDil.AutoSize = true;
        lblKaynakDil.Location = new Point(20, 18);
        lblKaynakDil.Text = "Kaynak Dil:";

        // cmbKaynakDil
        cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynakDil.Location = new Point(20, 40);
        cmbKaynakDil.Size = new Size(190, 28);

        // btnDegistir
        btnDegistir.Location = new Point(222, 39);
        btnDegistir.Size = new Size(44, 30);
        btnDegistir.Text = "⇄";
        btnDegistir.Click += btnDegistir_Click;

        // lblHedefDil
        lblHedefDil.AutoSize = true;
        lblHedefDil.Location = new Point(278, 18);
        lblHedefDil.Text = "Hedef Dil:";

        // cmbHedefDil
        cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedefDil.Location = new Point(278, 40);
        cmbHedefDil.Size = new Size(190, 28);

        // lblKaynakMetin
        lblKaynakMetin.AutoSize = true;
        lblKaynakMetin.Location = new Point(20, 82);
        lblKaynakMetin.Text = "Çevrilecek Metin:";

        // txtKaynakMetin
        txtKaynakMetin.Location = new Point(20, 104);
        txtKaynakMetin.Multiline = true;
        txtKaynakMetin.ScrollBars = ScrollBars.Vertical;
        txtKaynakMetin.Size = new Size(448, 110);

        // btnCevir
        btnCevir.Location = new Point(20, 226);
        btnCevir.Size = new Size(448, 38);
        btnCevir.Text = "Çevir";
        btnCevir.Click += btnCevir_Click;

        // lblHedefMetin
        lblHedefMetin.AutoSize = true;
        lblHedefMetin.Location = new Point(20, 278);
        lblHedefMetin.Text = "Çeviri Sonucu:";

        // txtHedefMetin
        txtHedefMetin.Location = new Point(20, 300);
        txtHedefMetin.Multiline = true;
        txtHedefMetin.ReadOnly = true;
        txtHedefMetin.ScrollBars = ScrollBars.Vertical;
        txtHedefMetin.Size = new Size(448, 110);

        // lblDurum
        lblDurum.AutoSize = true;
        lblDurum.ForeColor = Color.DimGray;
        lblDurum.Location = new Point(20, 422);
        lblDurum.Text = "Hazır.";

        // Form1
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(488, 456);
        Controls.Add(lblKaynakDil);
        Controls.Add(cmbKaynakDil);
        Controls.Add(btnDegistir);
        Controls.Add(lblHedefDil);
        Controls.Add(cmbHedefDil);
        Controls.Add(lblKaynakMetin);
        Controls.Add(txtKaynakMetin);
        Controls.Add(btnCevir);
        Controls.Add(lblHedefMetin);
        Controls.Add(txtHedefMetin);
        Controls.Add(lblDurum);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        Text = "YMH219 - Çok Dilli Çeviri Uygulaması";
        Load += Form1_Load;

        ResumeLayout(false);
        PerformLayout();
    }
}