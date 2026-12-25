namespace CurrencyConverter
{
    partial class FrmConvert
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblFrom = new System.Windows.Forms.Label();
            this.cmbFrom = new System.Windows.Forms.ComboBox();
            this.labTo = new System.Windows.Forms.Label();
            this.cmbTo = new System.Windows.Forms.ComboBox();
            this.btnSwap = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.lblRateDate = new System.Windows.Forms.Label();
            this.lblUnitRate = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.Location = new System.Drawing.Point(47, 33);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(180, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "تحويل العملات ";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Tahoma", 14F);
            this.lblAmount.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblAmount.Location = new System.Drawing.Point(48, 169);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(64, 23);
            this.lblAmount.TabIndex = 1;
            this.lblAmount.Text = "المبلغ:";
            // 
            // txtAmount
            // 
            this.txtAmount.Location = new System.Drawing.Point(223, 174);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(200, 20);
            this.txtAmount.TabIndex = 2;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Tahoma", 14F);
            this.lblFrom.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFrom.Location = new System.Drawing.Point(48, 120);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(102, 23);
            this.lblFrom.TabIndex = 3;
            this.lblFrom.Text = "من العملة :";
            // 
            // cmbFrom
            // 
            this.cmbFrom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFrom.FormattingEnabled = true;
            this.cmbFrom.Location = new System.Drawing.Point(223, 125);
            this.cmbFrom.Name = "cmbFrom";
            this.cmbFrom.Size = new System.Drawing.Size(200, 21);
            this.cmbFrom.TabIndex = 4;
            // 
            // labTo
            // 
            this.labTo.AutoSize = true;
            this.labTo.Font = new System.Drawing.Font("Tahoma", 14F);
            this.labTo.ForeColor = System.Drawing.Color.MidnightBlue;
            this.labTo.Location = new System.Drawing.Point(48, 266);
            this.labTo.Name = "labTo";
            this.labTo.Size = new System.Drawing.Size(107, 23);
            this.labTo.TabIndex = 5;
            this.labTo.Text = "إلى العملة :";
            // 
            // cmbTo
            // 
            this.cmbTo.BackColor = System.Drawing.Color.White;
            this.cmbTo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTo.FormattingEnabled = true;
            this.cmbTo.Location = new System.Drawing.Point(223, 271);
            this.cmbTo.Name = "cmbTo";
            this.cmbTo.Size = new System.Drawing.Size(200, 21);
            this.cmbTo.TabIndex = 6;
            // 
            // btnSwap
            // 
            this.btnSwap.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnSwap.ForeColor = System.Drawing.Color.White;
            this.btnSwap.Location = new System.Drawing.Point(223, 217);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(200, 37);
            this.btnSwap.TabIndex = 7;
            this.btnSwap.Text = "تبديل العملات ";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click_1);
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(223, 355);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(200, 29);
            this.btnConvert.TabIndex = 8;
            this.btnConvert.Text = "تحويل ";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.AutoSize = true;
            this.lblResultTitle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblResultTitle.Location = new System.Drawing.Point(48, 311);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(119, 19);
            this.lblResultTitle.TabIndex = 9;
            this.lblResultTitle.Text = "نتيجة التحويل :";
            // 
            // txtResult
            // 
            this.txtResult.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.txtResult.Location = new System.Drawing.Point(223, 311);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(200, 27);
            this.txtResult.TabIndex = 10;
            this.txtResult.Text = "00.0";
            this.txtResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnAddFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFavorite.ForeColor = System.Drawing.Color.White;
            this.btnAddFavorite.Location = new System.Drawing.Point(223, 408);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(200, 29);
            this.btnAddFavorite.TabIndex = 11;
            this.btnAddFavorite.Text = "إضافة إلى المفضلة ";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);
            // 
            // lblRateDate
            // 
            this.lblRateDate.AutoSize = true;
            this.lblRateDate.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblRateDate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblRateDate.Location = new System.Drawing.Point(293, 74);
            this.lblRateDate.Name = "lblRateDate";
            this.lblRateDate.Size = new System.Drawing.Size(130, 17);
            this.lblRateDate.TabIndex = 12;
            this.lblRateDate.Text = "إلى تاريخ آخر تحديث:";
            // 
            // lblUnitRate
            // 
            this.lblUnitRate.AutoSize = true;
            this.lblUnitRate.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblUnitRate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblUnitRate.Location = new System.Drawing.Point(47, 74);
            this.lblUnitRate.Name = "lblUnitRate";
            this.lblUnitRate.Size = new System.Drawing.Size(120, 17);
            this.lblUnitRate.TabIndex = 13;
            this.lblUnitRate.Text = "سعر وحدة التحويل:";
            // 
            // FrmConvert
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.lblUnitRate);
            this.Controls.Add(this.lblRateDate);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResultTitle);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.cmbTo);
            this.Controls.Add(this.labTo);
            this.Controls.Add(this.cmbFrom);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.lblTitle);
            this.Name = "FrmConvert";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "تحويل العملات ";
            this.Load += new System.EventHandler(this.FrmConvert_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.ComboBox cmbFrom;
        private System.Windows.Forms.Label labTo;
        private System.Windows.Forms.ComboBox cmbTo;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Label lblRateDate;
        private System.Windows.Forms.Label lblUnitRate;
    }
}