namespace Am5SelectorApp
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvBoards = new System.Windows.Forms.DataGridView();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnFilter = new System.Windows.Forms.Button();
            this.txtMaxPrice = new System.Windows.Forms.TextBox();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.cbSort = new System.Windows.Forms.ComboBox();
            this.btnSort = new System.Windows.Forms.Button();
            this.btnTestMode = new System.Windows.Forms.Button();
            this.btnEndTest = new System.Windows.Forms.Button();
            this.lblTotalCount = new System.Windows.Forms.Label();
            this.btnSaveToFile = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBoards)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvBoards
            // 
            this.dgvBoards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBoards.Location = new System.Drawing.Point(0, 1);
            this.dgvBoards.Name = "dgvBoards";
            this.dgvBoards.Size = new System.Drawing.Size(799, 288);
            this.dgvBoards.TabIndex = 0;
            this.dgvBoards.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBoards_CellContentClick);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(12, 297);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(92, 44);
            this.btnAdd.TabIndex = 1;
            this.btnAdd.Text = "Add motherboard";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click_1);
            // 
            // btnFilter
            // 
            this.btnFilter.Location = new System.Drawing.Point(589, 295);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(92, 46);
            this.btnFilter.TabIndex = 2;
            this.btnFilter.Text = "do jake ceny?";
            this.btnFilter.UseVisualStyleBackColor = true;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            // 
            // txtMaxPrice
            // 
            this.txtMaxPrice.Location = new System.Drawing.Point(588, 347);
            this.txtMaxPrice.Name = "txtMaxPrice";
            this.txtMaxPrice.Size = new System.Drawing.Size(93, 20);
            this.txtMaxPrice.TabIndex = 3;
            this.txtMaxPrice.TextChanged += new System.EventHandler(this.txtMaxPrice_TextChanged);
            // 
            // btnShowAll
            // 
            this.btnShowAll.Location = new System.Drawing.Point(392, 297);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(92, 45);
            this.btnShowAll.TabIndex = 4;
            this.btnShowAll.Text = "Reset";
            this.btnShowAll.UseVisualStyleBackColor = true;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // cbSort
            // 
            this.cbSort.FormattingEnabled = true;
            this.cbSort.Items.AddRange(new object[] {
            "Všechny",
            "Cena (od nejlevnější)",
            "Cena (od nejdražší)",
            "Podle chipsetu",
            "Pouze s chladičem",
            "Pouze bez chladiče",
            "Pouze s Wi-Fi",
            "Pouze bez Wi-Fi"});
            this.cbSort.Location = new System.Drawing.Point(489, 346);
            this.cbSort.Name = "cbSort";
            this.cbSort.Size = new System.Drawing.Size(93, 21);
            this.cbSort.TabIndex = 5;
            // 
            // btnSort
            // 
            this.btnSort.Location = new System.Drawing.Point(490, 295);
            this.btnSort.Name = "btnSort";
            this.btnSort.Size = new System.Drawing.Size(93, 45);
            this.btnSort.TabIndex = 6;
            this.btnSort.Text = "Seřadit";
            this.btnSort.UseVisualStyleBackColor = true;
            this.btnSort.Click += new System.EventHandler(this.btnSort_Click);
            // 
            // btnTestMode
            // 
            this.btnTestMode.Location = new System.Drawing.Point(12, 415);
            this.btnTestMode.Name = "btnTestMode";
            this.btnTestMode.Size = new System.Drawing.Size(111, 23);
            this.btnTestMode.TabIndex = 7;
            this.btnTestMode.Text = "Test Mode";
            this.btnTestMode.UseVisualStyleBackColor = true;
            this.btnTestMode.Click += new System.EventHandler(this.btnTestMode_Click);
            // 
            // btnEndTest
            // 
            this.btnEndTest.Location = new System.Drawing.Point(129, 415);
            this.btnEndTest.Name = "btnEndTest";
            this.btnEndTest.Size = new System.Drawing.Size(111, 23);
            this.btnEndTest.TabIndex = 8;
            this.btnEndTest.Text = "Ukončit Test Mode";
            this.btnEndTest.UseVisualStyleBackColor = true;
            this.btnEndTest.Click += new System.EventHandler(this.btnEndTest_Click);
            // 
            // lblTotalCount
            // 
            this.lblTotalCount.AutoSize = true;
            this.lblTotalCount.Location = new System.Drawing.Point(709, 296);
            this.lblTotalCount.Name = "lblTotalCount";
            this.lblTotalCount.Size = new System.Drawing.Size(79, 13);
            this.lblTotalCount.TabIndex = 9;
            this.lblTotalCount.Text = "Počet desek: 0";
            // 
            // btnSaveToFile
            // 
            this.btnSaveToFile.Location = new System.Drawing.Point(695, 392);
            this.btnSaveToFile.Name = "btnSaveToFile";
            this.btnSaveToFile.Size = new System.Drawing.Size(93, 46);
            this.btnSaveToFile.TabIndex = 10;
            this.btnSaveToFile.Text = "Uložit do souboru";
            this.btnSaveToFile.UseVisualStyleBackColor = true;
            this.btnSaveToFile.Click += new System.EventHandler(this.btnSaveToFile_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(110, 299);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(92, 43);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "Smazat";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSaveToFile);
            this.Controls.Add(this.lblTotalCount);
            this.Controls.Add(this.btnEndTest);
            this.Controls.Add(this.btnTestMode);
            this.Controls.Add(this.btnSort);
            this.Controls.Add(this.cbSort);
            this.Controls.Add(this.btnShowAll);
            this.Controls.Add(this.txtMaxPrice);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.dgvBoards);
            this.Name = "Form1";
            this.ShowIcon = false;
            this.Text = "AM5 Motherboard Selector ";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBoards)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvBoards;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.TextBox txtMaxPrice;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.ComboBox cbSort;
        private System.Windows.Forms.Button btnSort;
        private System.Windows.Forms.Button btnTestMode;
        private System.Windows.Forms.Button btnEndTest;
        private System.Windows.Forms.Label lblTotalCount;
        private System.Windows.Forms.Button btnSaveToFile;
        private System.Windows.Forms.Button btnDelete;
    }
}

