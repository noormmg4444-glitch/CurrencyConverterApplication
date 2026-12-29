using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverterApplication
{
    public partial class FavoritesForm : Form
    {
        public FavoritesForm()
        {
            InitializeComponent();
            dgvFavorites.CellDoubleClick += dgvFavorites_CellContentClick;
        }

        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            dgvFavorites.Rows.Clear();

            foreach (Tuple<string, string> pair in FavoritesDataStore.GetFavorites())
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private void btnRemoveFavorite_Click(object sender, EventArgs e)
        {

            if (dgvFavorites.CurrentRow == null ||
                dgvFavorites.CurrentRow.IsNewRow)
            {
                MessageBox.Show("يرجى تحديد زوج العملات المراد حذفه");
                return;
            }

            string fromCurrency =
                dgvFavorites.CurrentRow.Cells[0].Value.ToString();

            string toCurrency =
                dgvFavorites.CurrentRow.Cells[1].Value.ToString();

            bool removed = FavoritesDataStore.RemoveFavorite(fromCurrency, toCurrency);

            if (removed)
            {
                dgvFavorites.Rows.Remove(dgvFavorites.CurrentRow);
                MessageBox.Show("تم حذف زوج العملات من المفضلة بنجاح");
            }
            else
            {
                MessageBox.Show("لم يتم العثور على زوج العملات");
            }

        }

        private void btnUserFavorite_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null ||
    dgvFavorites.CurrentRow.IsNewRow ||
    dgvFavorites.CurrentRow.Cells[0].Value == null ||
    dgvFavorites.CurrentRow.Cells[1].Value == null)
            {
                MessageBox.Show("يرجى تحديد زوج العملات أولاً");
                return;
            }

            string fromCurrency =
                dgvFavorites.CurrentRow.Cells[0].Value.ToString();

            string toCurrency =
                dgvFavorites.CurrentRow.Cells[1].Value.ToString();

            Control contentPanel = this.Parent;

            if (contentPanel == null)
            {
                MessageBox.Show("تعذر فتح صفحة التحويل");
                return;
            }

            convertForm form = new convertForm();

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            contentPanel.Controls.Clear();
            contentPanel.Controls.Add(form);

            form.Show();
            form.SetFavoritePair(fromCurrency, toCurrency);
        }

        private void dgvFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            dgvFavorites.CurrentCell =
                dgvFavorites.Rows[e.RowIndex].Cells[0];

            dgvFavorites.Rows[e.RowIndex].Selected = true;

            btnUserFavorite.PerformClick();
        }
    }
}
