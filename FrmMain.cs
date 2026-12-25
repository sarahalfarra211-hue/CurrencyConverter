
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class FrmMain : Form
    {
        private Control[] homeControls;
        private bool isSidebarCollapsed = false;

        private int expandedWidth = 200;
        private int collapsedWidth = 65;

        public FrmMain()
        {
            InitializeComponent();

            
            homeControls = pnIContent.Controls
                .Cast<Control>().ToArray();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FavoriteManager.ClearFavorites();

            MessageBox.Show("تم تسجيل الخروج بنجاح");

            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void pnlRates_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            btnRates_Click(sender, e);
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            pnIContent.Controls.Clear();

            foreach (Control control in homeControls)
            {
                pnIContent.Controls.Add(control);
            }
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            pnIContent.Controls.Clear();

            FrmRates rates = new FrmRates();
            rates.TopLevel = false;
            rates.FormBorderStyle = FormBorderStyle.None;
            rates.Dock = DockStyle.Fill;

            pnIContent.Controls.Add(rates);
            rates.Show();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            pnIContent.Controls.Clear();

            FrmConvert convert = new FrmConvert();
            convert.TopLevel = false;
            convert.FormBorderStyle = FormBorderStyle.None;
            convert.Dock = DockStyle.Fill;

            pnIContent.Controls.Add(convert);
            convert.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            btnFavorites_Click(sender, e);
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            pnIContent.Controls.Clear();

            FrmFavorites favorites = new FrmFavorites();
            favorites.TopLevel = false;
            favorites.FormBorderStyle = FormBorderStyle.None;
            favorites.Dock = DockStyle.Fill;

            pnIContent.Controls.Add(favorites);
            favorites.Show();
        }

        private void btnAnalysis_Click(object sender, EventArgs e)
        {
            pnIContent.Controls.Clear();

            FrmAnalysis analysis = new FrmAnalysis();
            analysis.TopLevel = false;
            analysis.FormBorderStyle = FormBorderStyle.None;
            analysis.Dock = DockStyle.Fill;

            pnIContent.Controls.Add(analysis);
            analysis.Show();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            btnAnalysis_Click(sender, e);
        }

        private void pnIContent_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void btnConvert_Click(object sender, PaintEventArgs e)
        {

        }
        public void ShowConvert(string from, string to)
        {
            pnIContent.Controls.Clear();

            FrmConvert convert = new FrmConvert();

            convert.TopLevel = false;
            convert.FormBorderStyle = FormBorderStyle.None;
            convert.Dock = DockStyle.Fill;

            pnIContent.Controls.Add(convert);

            convert.Show();

            convert.SetCurrencyPair(from, to);
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
        
        }

        private void button1_Click(object sender, EventArgs e)
        {

            isSidebarCollapsed = !isSidebarCollapsed;

            if (isSidebarCollapsed)
            {
                pnISidebar.Width = collapsedWidth;
                btnToggleMenu.Text = "☰";

                btnHome.Text = "";
                btnRates.Text = "";
                btnConvert.Text = "";
                btnFavorites.Text = "";
                btnAnalysis.Text = "";
                btnLogout.Text = "";
            }
            else
            {
                pnISidebar.Width = expandedWidth;
                btnToggleMenu.Text = "☰";

                btnHome.Text = "الرئيسية";
                btnRates.Text = "أسعار العملات";
                btnConvert.Text = "تحويل العملات";
                btnFavorites.Text = "المفضلة";
                btnAnalysis.Text = "التحليل";
                btnLogout.Text = "تسجيل الخروج";
            }

        }
    }
}
