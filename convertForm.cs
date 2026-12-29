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
    public partial class convertForm : Form
    {
        public convertForm()
        {
            InitializeComponent();
        }

        private void lblAmount_Click(object sender, EventArgs e)
        {

        }

        
        
           private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            decimal amount;

            if (decimal.TryParse(txtAmount.Text, out amount)
                && amount > 0
                && cmbFrom.SelectedItem != null
                && cmbTo.SelectedItem != null)
            {
                btnCalculate_Click(sender, EventArgs.Empty);
            }
            else
            {
                txtResult.Clear();
                lblExchangeRate.Text = "سعر الصرف: --";
            }
        }
        

        private void convertForm_Load(object sender, EventArgs e)
        {
            var latestRates = CurrencyDataStore.GetLatestRates();

            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            foreach (string currencyCode in latestRates.Keys)
            {
                cmbFrom.Items.Add(currencyCode);
                cmbTo.Items.Add(currencyCode);
            }

            if (cmbFrom.Items.Count > 0)
            {
                cmbFrom.SelectedIndex = 0;
                cmbTo.SelectedIndex = cmbTo.Items.Count > 1 ? 1 : 0;
            }
            DateTime? latestDate = CurrencyDataStore.GetLatestDate();

            if (latestDate.HasValue)
            {
                lblLatestDate.Text = "تاريخ الأسعار: " +
                    latestDate.Value.ToString("dd-MM-yyyy");
            }
            else
            {
                lblLatestDate.Text = "تاريخ الأسعار: لا توجد بيانات";
            }
        }


        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal amount;

if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
{
    MessageBox.Show("يرجى إدخال مبلغ صحيح أكبر من صفر");
    txtAmount.Focus();
    return;
}

if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
{
    MessageBox.Show("يرجى اختيار العملتين أولاً");
    return;
}
            var latestRates = CurrencyDataStore.GetLatestRates();

            string fromCurrency = cmbFrom.SelectedItem.ToString();
            string toCurrency = cmbTo.SelectedItem.ToString();

            if (!latestRates.ContainsKey(fromCurrency) ||
                !latestRates.ContainsKey(toCurrency))
            {
                MessageBox.Show("أسعار العملات غير متوفرة، يرجى استيراد الأسعار أولاً");
                return;
            }

            CurrencyConversionBase converter = new DailyCurrencyConverter();

            decimal convertedAmount = converter.Convert(
                amount,
                latestRates[fromCurrency],
                latestRates[toCurrency]);
            txtResult.Text = convertedAmount.ToString("F4");
            decimal exchangeRate = latestRates[toCurrency] / latestRates[fromCurrency];
            lblExchangeRate.Text = "سعر الصرف: 1 " + fromCurrency + " = " + exchangeRate.ToString("F4") + " " + toCurrency;
        }
        public void SetFavoritePair(string fromCurrency, string toCurrency)
        {
            if (!cmbFrom.Items.Contains(fromCurrency) ||
                !cmbTo.Items.Contains(toCurrency))
            {
                MessageBox.Show("يرجى استيراد أسعار العملات أولاً");
                return;
            }

            cmbFrom.SelectedItem = fromCurrency;
            cmbTo.SelectedItem = toCurrency;

            txtResult.Clear();
            lblExchangeRate.Text = "سعر الصرف: --";
        }
        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                return;
            }

            int fromIndex = cmbFrom.SelectedIndex;
            int toIndex = cmbTo.SelectedIndex;

            cmbFrom.SelectedIndex = toIndex;
            cmbTo.SelectedIndex = fromIndex;

            decimal amount;

            if (decimal.TryParse(txtAmount.Text, out amount) && amount > 0)
            {
                btnCalculate_Click(sender, EventArgs.Empty);
            }
            else
            {
                txtResult.Clear();
                lblExchangeRate.Text = "سعر الصرف: --";
            }

        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار العملتين أولاً");
                return;
            }

            string fromCurrency = cmbFrom.SelectedItem.ToString();
            string toCurrency = cmbTo.SelectedItem.ToString();

            if (fromCurrency == toCurrency)
            {
                MessageBox.Show("لا يمكن إضافة نفس العملة للمفضلة");
                return;
            }

            bool added = FavoritesDataStore.AddFavorite(fromCurrency, toCurrency);

            if (added)
            {
                MessageBox.Show("تمت إضافة زوج العملات إلى المفضلة بنجاح");
            }
            else
            {
                MessageBox.Show("زوج العملات موجود بالفعل في المفضلة");
            }
        }

        private void lblLatestDate_Click(object sender, EventArgs e)
        {

        }
    }
}
    