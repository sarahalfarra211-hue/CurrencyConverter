
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class FrmFavorites : Form
    {
        public FrmFavorites()
        {
            InitializeComponent();

            btnUseFavorite.Click += btnUseFavorite_Click;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;
        }

        private void FrmFavorites_Load(object sender, EventArgs e)
        {
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            dgvFavorites.Rows.Clear();

            List<Tuple<string, string>> favorites =
                FavoriteManager.GetFavorites();

            foreach (Tuple<string, string> item in favorites)
            {
                dgvFavorites.Rows.Add(
                    item.Item1,
                    item.Item2,
                    item.Item1 + " → " + item.Item2
                );
            }

            lblInfo.Text = "عدد أزواج العملات المفضلة: " +
                favorites.Count;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختاري زوج العملات المراد حذفه");
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;

            string from = dgvFavorites.Rows[index].Cells[0].Value.ToString();
            string to = dgvFavorites.Rows[index].Cells[1].Value.ToString();

            if (FavoriteManager.RemoveFavorite(from, to))
            {
                LoadFavorites();
                MessageBox.Show("تم حذف زوج العملات من المفضلة");
            }
        }

        private void btnUseFavorite_Click(object sender, EventArgs e)
        {
            OpenSelectedPair();
        }

        private void dgvFavorites_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            OpenSelectedPair();
        }

        private void OpenSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختاري زوج العملات أولاً");
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;

            string from =
                dgvFavorites.Rows[index].Cells[0].Value.ToString();

            string to =
                dgvFavorites.Rows[index].Cells[1].Value.ToString();

            FrmMain main = this.ParentForm as FrmMain;

            if (main != null)
            {
                main.ShowConvert(from, to);
            }
        }
    }
}
