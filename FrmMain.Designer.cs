namespace CurrencyConverter
{
    partial class FrmMain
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
            this.pnISidebar = new System.Windows.Forms.Panel();
            this.btnToggleMenu = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.btnAnalysis = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.pnIContent = new System.Windows.Forms.Panel();
            this.pnlFavorites = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.pnlAnalysis = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlConvert = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlRates = new System.Windows.Forms.Panel();
            this.lblRates = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.pnISidebar.SuspendLayout();
            this.pnIContent.SuspendLayout();
            this.pnlFavorites.SuspendLayout();
            this.pnlAnalysis.SuspendLayout();
            this.pnlConvert.SuspendLayout();
            this.pnlRates.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnISidebar
            // 
            this.pnISidebar.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnISidebar.Controls.Add(this.btnLogout);
            this.pnISidebar.Controls.Add(this.btnAnalysis);
            this.pnISidebar.Controls.Add(this.btnToggleMenu);
            this.pnISidebar.Controls.Add(this.btnFavorites);
            this.pnISidebar.Controls.Add(this.btnConvert);
            this.pnISidebar.Controls.Add(this.btnRates);
            this.pnISidebar.Controls.Add(this.btnHome);
            this.pnISidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnISidebar.Location = new System.Drawing.Point(0, 0);
            this.pnISidebar.Name = "pnISidebar";
            this.pnISidebar.Size = new System.Drawing.Size(200, 461);
            this.pnISidebar.TabIndex = 0;
            // 
            // btnToggleMenu
            // 
            this.btnToggleMenu.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnToggleMenu.FlatAppearance.BorderSize = 0;
            this.btnToggleMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToggleMenu.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnToggleMenu.ForeColor = System.Drawing.Color.White;
            this.btnToggleMenu.Location = new System.Drawing.Point(0, 12);
            this.btnToggleMenu.Name = "btnToggleMenu";
            this.btnToggleMenu.Size = new System.Drawing.Size(200, 45);
            this.btnToggleMenu.TabIndex = 6;
            this.btnToggleMenu.Text = "☰  القائمة  ";
            this.btnToggleMenu.UseVisualStyleBackColor = false;
            this.btnToggleMenu.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(0, 314);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(200, 45);
            this.btnLogout.TabIndex = 5;
            this.btnLogout.Text = "تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnAnalysis
            // 
            this.btnAnalysis.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnAnalysis.FlatAppearance.BorderSize = 0;
            this.btnAnalysis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnalysis.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnalysis.ForeColor = System.Drawing.Color.White;
            this.btnAnalysis.Location = new System.Drawing.Point(-3, 262);
            this.btnAnalysis.Name = "btnAnalysis";
            this.btnAnalysis.Size = new System.Drawing.Size(200, 45);
            this.btnAnalysis.TabIndex = 4;
            this.btnAnalysis.Text = "التحليل التاريخي";
            this.btnAnalysis.UseVisualStyleBackColor = false;
            this.btnAnalysis.UseWaitCursor = true;
            this.btnAnalysis.Click += new System.EventHandler(this.btnAnalysis_Click);
            // 
            // btnFavorites
            // 
            this.btnFavorites.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnFavorites.FlatAppearance.BorderSize = 0;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavorites.ForeColor = System.Drawing.Color.White;
            this.btnFavorites.Location = new System.Drawing.Point(-3, 211);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(200, 45);
            this.btnFavorites.TabIndex = 3;
            this.btnFavorites.Text = "المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = false;
            this.btnFavorites.Click += new System.EventHandler(this.btnFavorites_Click);
            // 
            // btnConvert
            // 
            this.btnConvert.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnConvert.FlatAppearance.BorderSize = 0;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(0, 160);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(200, 45);
            this.btnConvert.TabIndex = 2;
            this.btnConvert.Text = "تحويل العملات";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnRates
            // 
            this.btnRates.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnRates.FlatAppearance.BorderSize = 0;
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRates.ForeColor = System.Drawing.Color.White;
            this.btnRates.Location = new System.Drawing.Point(0, 114);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(200, 45);
            this.btnRates.TabIndex = 1;
            this.btnRates.Text = "أسعار العملات";
            this.btnRates.UseVisualStyleBackColor = false;
            this.btnRates.Click += new System.EventHandler(this.btnRates_Click);
            // 
            // btnHome
            // 
            this.btnHome.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnHome.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnHome.FlatAppearance.BorderSize = 0;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(-3, 63);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(200, 45);
            this.btnHome.TabIndex = 0;
            this.btnHome.Text = "الرئيسية";
            this.btnHome.UseVisualStyleBackColor = false;
            this.btnHome.Click += new System.EventHandler(this.btnHome_Click);
            // 
            // pnIContent
            // 
            this.pnIContent.BackColor = System.Drawing.Color.White;
            this.pnIContent.Controls.Add(this.pnlFavorites);
            this.pnIContent.Controls.Add(this.pnlAnalysis);
            this.pnIContent.Controls.Add(this.pnlConvert);
            this.pnIContent.Controls.Add(this.pnlRates);
            this.pnIContent.Controls.Add(this.lblDescription);
            this.pnIContent.Controls.Add(this.lblWelcome);
            this.pnIContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnIContent.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnIContent.ForeColor = System.Drawing.SystemColors.Control;
            this.pnIContent.Location = new System.Drawing.Point(200, 0);
            this.pnIContent.Name = "pnIContent";
            this.pnIContent.Size = new System.Drawing.Size(584, 461);
            this.pnIContent.TabIndex = 1;
            this.pnIContent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnIContent_Paint);
            // 
            // pnlFavorites
            // 
            this.pnlFavorites.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlFavorites.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFavorites.Controls.Add(this.label3);
            this.pnlFavorites.Location = new System.Drawing.Point(333, 280);
            this.pnlFavorites.Name = "pnlFavorites";
            this.pnlFavorites.Size = new System.Drawing.Size(200, 79);
            this.pnlFavorites.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.MidnightBlue;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(46, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(107, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "العملات المفضلة";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // pnlAnalysis
            // 
            this.pnlAnalysis.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlAnalysis.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAnalysis.Controls.Add(this.label2);
            this.pnlAnalysis.Location = new System.Drawing.Point(56, 280);
            this.pnlAnalysis.Name = "pnlAnalysis";
            this.pnlAnalysis.Size = new System.Drawing.Size(200, 79);
            this.pnlAnalysis.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.MidnightBlue;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(51, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "التحليل التاريخي";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // pnlConvert
            // 
            this.pnlConvert.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlConvert.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlConvert.Controls.Add(this.label1);
            this.pnlConvert.Location = new System.Drawing.Point(56, 160);
            this.pnlConvert.Name = "pnlConvert";
            this.pnlConvert.Size = new System.Drawing.Size(191, 73);
            this.pnlConvert.TabIndex = 3;
            this.pnlConvert.Paint += new System.Windows.Forms.PaintEventHandler(this.btnConvert_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.MidnightBlue;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(41, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "تحويل العملات";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // pnlRates
            // 
            this.pnlRates.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlRates.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlRates.Controls.Add(this.lblRates);
            this.pnlRates.Location = new System.Drawing.Point(333, 160);
            this.pnlRates.Name = "pnlRates";
            this.pnlRates.Size = new System.Drawing.Size(200, 73);
            this.pnlRates.TabIndex = 2;
            this.pnlRates.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlRates_Paint);
            // 
            // lblRates
            // 
            this.lblRates.AutoSize = true;
            this.lblRates.BackColor = System.Drawing.Color.MidnightBlue;
            this.lblRates.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRates.ForeColor = System.Drawing.Color.White;
            this.lblRates.Location = new System.Drawing.Point(58, 28);
            this.lblRates.Name = "lblRates";
            this.lblRates.Size = new System.Drawing.Size(95, 20);
            this.lblRates.TabIndex = 0;
            this.lblRates.Text = "أسعار العملات";
            this.lblRates.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRates.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblDescription.Location = new System.Drawing.Point(145, 103);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(391, 18);
            this.lblDescription.TabIndex = 1;
            this.lblDescription.Text = "يمكنك إدارة أسعار العملات وتحويل المبالغ ومتابعة التغيرات التاريخية بسهولة";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblWelcome.Location = new System.Drawing.Point(187, 41);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(281, 29);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "أهلاً بك في نظام تحويل العملات";
            this.lblWelcome.Click += new System.EventHandler(this.label1_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.pnIContent);
            this.Controls.Add(this.pnISidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام تجويل العملات ";
            this.pnISidebar.ResumeLayout(false);
            this.pnIContent.ResumeLayout(false);
            this.pnIContent.PerformLayout();
            this.pnlFavorites.ResumeLayout(false);
            this.pnlFavorites.PerformLayout();
            this.pnlAnalysis.ResumeLayout(false);
            this.pnlAnalysis.PerformLayout();
            this.pnlConvert.ResumeLayout(false);
            this.pnlConvert.PerformLayout();
            this.pnlRates.ResumeLayout(false);
            this.pnlRates.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnISidebar;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnAnalysis;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Panel pnIContent;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Panel pnlRates;
        private System.Windows.Forms.Label lblRates;
        private System.Windows.Forms.Panel pnlFavorites;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel pnlAnalysis;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnlConvert;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnToggleMenu;
    }
}