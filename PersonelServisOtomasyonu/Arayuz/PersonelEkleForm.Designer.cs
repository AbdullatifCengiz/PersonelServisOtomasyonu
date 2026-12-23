namespace PersonelServisOtomasyonu
{
    partial class PersonelEkleForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            txtAd = new DevExpress.XtraEditors.TextEdit();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            txtSoyad = new DevExpress.XtraEditors.TextEdit();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            cmbDepartman = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            cmbMahalle = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            cmbFabrika = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            cmbArac = new DevExpress.XtraEditors.ComboBoxEdit();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            txtKonum = new DevExpress.XtraEditors.TextEdit();
            lblOneri = new DevExpress.XtraEditors.LabelControl();
            btnKaydet = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbDepartman.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbMahalle.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbFabrika.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cmbArac.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtKonum.Properties).BeginInit();
            SuspendLayout();
            labelControl1.Location = new System.Drawing.Point(30, 20);
            labelControl1.Name = "labelControl1";
            labelControl1.Text = "Ad:";
            txtAd.Location = new System.Drawing.Point(30, 40);
            txtAd.Name = "txtAd";
            txtAd.Size = new System.Drawing.Size(340, 28);
            txtAd.TabIndex = 0;
            labelControl2.Location = new System.Drawing.Point(30, 80);
            labelControl2.Name = "labelControl2";
            labelControl2.Text = "Soyad:";
            txtSoyad.Location = new System.Drawing.Point(30, 100);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new System.Drawing.Size(340, 28);
            txtSoyad.TabIndex = 1;
            labelControl3.Location = new System.Drawing.Point(30, 140);
            labelControl3.Name = "labelControl3";
            labelControl3.Text = "Departman:";
            cmbDepartman.Location = new System.Drawing.Point(30, 160);
            cmbDepartman.Name = "cmbDepartman";
            cmbDepartman.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbDepartman.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbDepartman.Size = new System.Drawing.Size(340, 28);
            cmbDepartman.TabIndex = 2;
            labelControl4.Location = new System.Drawing.Point(30, 200);
            labelControl4.Name = "labelControl4";
            labelControl4.Text = "Mahalle:";
            cmbMahalle.Location = new System.Drawing.Point(30, 220);
            cmbMahalle.Name = "cmbMahalle";
            cmbMahalle.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbMahalle.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbMahalle.Size = new System.Drawing.Size(340, 28);
            cmbMahalle.TabIndex = 3;
            labelControl5.Location = new System.Drawing.Point(30, 260);
            labelControl5.Name = "labelControl5";
            labelControl5.Text = "Çalıştığı Fabrika:";
            cmbFabrika.Location = new System.Drawing.Point(30, 280);
            cmbFabrika.Name = "cmbFabrika";
            cmbFabrika.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbFabrika.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbFabrika.Size = new System.Drawing.Size(340, 28);
            cmbFabrika.TabIndex = 4;
            labelControl6.Location = new System.Drawing.Point(30, 320);
            labelControl6.Name = "labelControl6";
            labelControl6.Text = "Servis Aracı:";
            cmbArac.Location = new System.Drawing.Point(30, 340);
            cmbArac.Name = "cmbArac";
            cmbArac.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] { new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo) });
            cmbArac.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            cmbArac.Size = new System.Drawing.Size(340, 28);
            cmbArac.TabIndex = 5;
            labelControl7.Location = new System.Drawing.Point(30, 380);
            labelControl7.Name = "labelControl7";
            labelControl7.Text = "Ev Konumu (Google Haritalar linki, isteğe bağlı):";
            txtKonum.Location = new System.Drawing.Point(30, 400);
            txtKonum.Name = "txtKonum";
            txtKonum.Size = new System.Drawing.Size(340, 28);
            txtKonum.TabIndex = 6;
            lblOneri.Location = new System.Drawing.Point(30, 442);
            lblOneri.Name = "lblOneri";
            lblOneri.Text = "Mahalle seçildiğinde uygun servis önerilir.";
            btnKaydet.Appearance.BackColor = System.Drawing.Color.SeaGreen;
            btnKaydet.Appearance.ForeColor = System.Drawing.Color.White;
            btnKaydet.Location = new System.Drawing.Point(30, 470);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new System.Drawing.Size(340, 42);
            btnKaydet.TabIndex = 7;
            btnKaydet.Text = "KAYDET";
            btnKaydet.Click += btnKaydet_Click;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(400, 532);
            Controls.Add(btnKaydet);
            Controls.Add(lblOneri);
            Controls.Add(txtKonum);
            Controls.Add(labelControl7);
            Controls.Add(cmbArac);
            Controls.Add(labelControl6);
            Controls.Add(cmbFabrika);
            Controls.Add(labelControl5);
            Controls.Add(cmbMahalle);
            Controls.Add(labelControl4);
            Controls.Add(cmbDepartman);
            Controls.Add(labelControl3);
            Controls.Add(txtSoyad);
            Controls.Add(labelControl2);
            Controls.Add(txtAd);
            Controls.Add(labelControl1);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PersonelEkleForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "YENİ PERSONEL";
            ((System.ComponentModel.ISupportInitialize)txtAd.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSoyad.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbDepartman.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbMahalle.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbFabrika.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)cmbArac.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtKonum.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txtAd;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit txtSoyad;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.ComboBoxEdit cmbDepartman;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.ComboBoxEdit cmbMahalle;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.ComboBoxEdit cmbFabrika;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.ComboBoxEdit cmbArac;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.TextEdit txtKonum;
        private DevExpress.XtraEditors.LabelControl lblOneri;
        private DevExpress.XtraEditors.SimpleButton btnKaydet;
    }
}
