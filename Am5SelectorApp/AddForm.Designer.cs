namespace Am5SelectorApp
{
    partial class AddForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.brand1 = new System.Windows.Forms.Label();
            this.txtZnacka = new System.Windows.Forms.TextBox();
            this.model1 = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.Cena1 = new System.Windows.Forms.Label();
            this.txtCena = new System.Windows.Forms.TextBox();
            this.chkWiFi = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.chkChladic = new System.Windows.Forms.CheckBox();
            this.cmbChipset = new System.Windows.Forms.ComboBox();
            this.chipsetName = new System.Windows.Forms.Label();
            this.formatName = new System.Windows.Forms.Label();
            this.slotsName = new System.Windows.Forms.Label();
            this.cmbFormat = new System.Windows.Forms.ComboBox();
            this.cmbSlots = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // brand1
            // 
            this.brand1.AutoSize = true;
            this.brand1.Location = new System.Drawing.Point(12, 31);
            this.brand1.Name = "brand1";
            this.brand1.Size = new System.Drawing.Size(133, 13);
            this.brand1.TabIndex = 0;
            this.brand1.Text = "Znacka (asus, gigabyte...):";
            // 
            // txtZnacka
            // 
            this.txtZnacka.Location = new System.Drawing.Point(151, 24);
            this.txtZnacka.Name = "txtZnacka";
            this.txtZnacka.Size = new System.Drawing.Size(117, 20);
            this.txtZnacka.TabIndex = 1;
            // 
            // model1
            // 
            this.model1.AutoSize = true;
            this.model1.Location = new System.Drawing.Point(12, 63);
            this.model1.Name = "model1";
            this.model1.Size = new System.Drawing.Size(101, 13);
            this.model1.TabIndex = 2;
            this.model1.Text = "Model (aorus, tuf...):";
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(151, 60);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(117, 20);
            this.txtModel.TabIndex = 3;
            // 
            // Cena1
            // 
            this.Cena1.AutoSize = true;
            this.Cena1.Location = new System.Drawing.Point(12, 93);
            this.Cena1.Name = "Cena1";
            this.Cena1.Size = new System.Drawing.Size(98, 13);
            this.Cena1.TabIndex = 4;
            this.Cena1.Text = "Cena (v korunach):";
            // 
            // txtCena
            // 
            this.txtCena.Location = new System.Drawing.Point(151, 93);
            this.txtCena.Name = "txtCena";
            this.txtCena.Size = new System.Drawing.Size(117, 20);
            this.txtCena.TabIndex = 5;
            // 
            // chkWiFi
            // 
            this.chkWiFi.AutoSize = true;
            this.chkWiFi.Location = new System.Drawing.Point(15, 236);
            this.chkWiFi.Name = "chkWiFi";
            this.chkWiFi.Size = new System.Drawing.Size(74, 17);
            this.chkWiFi.TabIndex = 6;
            this.chkWiFi.Text = "Má Wi-Fi?";
            this.chkWiFi.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(151, 235);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(117, 41);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Uložit";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // chkChladic
            // 
            this.chkChladic.AutoSize = true;
            this.chkChladic.Location = new System.Drawing.Point(15, 259);
            this.chkChladic.Name = "chkChladic";
            this.chkChladic.Size = new System.Drawing.Size(84, 17);
            this.chkChladic.TabIndex = 8;
            this.chkChladic.Text = "Má chladič?";
            this.chkChladic.UseVisualStyleBackColor = true;
            // 
            // cmbChipset
            // 
            this.cmbChipset.FormattingEnabled = true;
            this.cmbChipset.Items.AddRange(new object[] {
            "X670E",
            "X670",
            "B650E",
            "B650",
            "A620",
            "B850",
            "X870E",
            "X870",
            "B840"});
            this.cmbChipset.Location = new System.Drawing.Point(151, 128);
            this.cmbChipset.Name = "cmbChipset";
            this.cmbChipset.Size = new System.Drawing.Size(121, 21);
            this.cmbChipset.TabIndex = 9;
            this.cmbChipset.SelectedIndexChanged += new System.EventHandler(this.cmbChipset_SelectedIndexChanged);
            // 
            // chipsetName
            // 
            this.chipsetName.AutoSize = true;
            this.chipsetName.Location = new System.Drawing.Point(12, 128);
            this.chipsetName.Name = "chipsetName";
            this.chipsetName.Size = new System.Drawing.Size(42, 13);
            this.chipsetName.TabIndex = 10;
            this.chipsetName.Text = "Chipset";
            // 
            // formatName
            // 
            this.formatName.AutoSize = true;
            this.formatName.Location = new System.Drawing.Point(12, 169);
            this.formatName.Name = "formatName";
            this.formatName.Size = new System.Drawing.Size(112, 13);
            this.formatName.TabIndex = 11;
            this.formatName.Text = "Format zakladni desky";
            // 
            // slotsName
            // 
            this.slotsName.AutoSize = true;
            this.slotsName.Location = new System.Drawing.Point(12, 203);
            this.slotsName.Name = "slotsName";
            this.slotsName.Size = new System.Drawing.Size(30, 13);
            this.slotsName.TabIndex = 12;
            this.slotsName.Text = "Slots";
            // 
            // cmbFormat
            // 
            this.cmbFormat.FormattingEnabled = true;
            this.cmbFormat.Items.AddRange(new object[] {
            "EATX",
            "ATX",
            "mATX",
            "MiniITX"});
            this.cmbFormat.Location = new System.Drawing.Point(151, 169);
            this.cmbFormat.Name = "cmbFormat";
            this.cmbFormat.Size = new System.Drawing.Size(121, 21);
            this.cmbFormat.TabIndex = 13;
            // 
            // cmbSlots
            // 
            this.cmbSlots.FormattingEnabled = true;
            this.cmbSlots.Items.AddRange(new object[] {
            "2",
            "4"});
            this.cmbSlots.Location = new System.Drawing.Point(151, 203);
            this.cmbSlots.Name = "cmbSlots";
            this.cmbSlots.Size = new System.Drawing.Size(121, 21);
            this.cmbSlots.TabIndex = 14;
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.cmbSlots);
            this.Controls.Add(this.cmbFormat);
            this.Controls.Add(this.slotsName);
            this.Controls.Add(this.formatName);
            this.Controls.Add(this.chipsetName);
            this.Controls.Add(this.cmbChipset);
            this.Controls.Add(this.chkChladic);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkWiFi);
            this.Controls.Add(this.txtCena);
            this.Controls.Add(this.Cena1);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.model1);
            this.Controls.Add(this.txtZnacka);
            this.Controls.Add(this.brand1);
            this.Name = "AddForm";
            this.ShowIcon = false;
            this.Text = "Add motherboard";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label brand1;
        private System.Windows.Forms.TextBox txtZnacka;
        private System.Windows.Forms.Label model1;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label Cena1;
        private System.Windows.Forms.TextBox txtCena;
        private System.Windows.Forms.CheckBox chkWiFi;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.CheckBox chkChladic;
        private System.Windows.Forms.ComboBox cmbChipset;
        private System.Windows.Forms.Label chipsetName;
        private System.Windows.Forms.Label formatName;
        private System.Windows.Forms.Label slotsName;
        private System.Windows.Forms.ComboBox cmbFormat;
        private System.Windows.Forms.ComboBox cmbSlots;
    }
}