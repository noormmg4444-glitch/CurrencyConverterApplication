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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            IRatesLoader loader = new JsonRatesLoader();
            loader.Load();
        }

        private void btnToggleMenu_Click(object sender, EventArgs e)
        {
            if (pnlMenu.Width == 220)
            {
                pnlMenu.Width = 60;
                btnToggleMenu.Text = "فتح";
            }
            else
            {
                pnlMenu.Width = 220;
                btnToggleMenu.Text = "القائمة";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(lblWelcome);
            pnlContent.Controls.Add(lblDescription);
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            RatesForm ratesForm = new RatesForm();
            ratesForm.TopLevel = false;
            ratesForm.FormBorderStyle = FormBorderStyle.None;
            ratesForm.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(ratesForm);
            ratesForm.Show();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            convertForm convert = new convertForm();
            convert.TopLevel = false;
            convert.FormBorderStyle = FormBorderStyle.None;
            convert.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(convert);
            convert.Show();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            FavoritesForm favoritesForm = new FavoritesForm();
            favoritesForm.TopLevel = false;
            favoritesForm.FormBorderStyle = FormBorderStyle.None;
            favoritesForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(favoritesForm);
            favoritesForm.Show();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            HistoryForm historyForm = new HistoryForm();
            historyForm.TopLevel = false;
            historyForm.FormBorderStyle = FormBorderStyle.None;
            historyForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(historyForm);
            historyForm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FavoritesDataStore.ClearFavorites();
            this.Close();

        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
