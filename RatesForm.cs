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
    public partial class RatesForm : Form
    {
        public RatesForm()
        {
            InitializeComponent();
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "JSON Files (*.json)|*.json";
            openFileDialog.Multiselect = true;
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string filePath in openFileDialog.FileNames)
                {
                    string jsonText = System.IO.File.ReadAllText(filePath);
                    if (string.IsNullOrWhiteSpace(jsonText))
                    {
                        continue;
                    }
                    try
                    {
                        string fileName = System.IO.Path.GetFileName(filePath);
                        var jsonObject = Newtonsoft.Json.Linq.JObject.Parse(jsonText);
                        string dateText = (string)jsonObject["date"];
                        string baseCurrency = (string)jsonObject["base"];
                        var ratesObject = jsonObject["rates"] as Newtonsoft.Json.Linq.JObject;

                        if (ratesObject == null)


                        {
                            MessageBox.Show("الملف لا يحتوي على قسم أسعار العملات: " + fileName);
                            continue;
                        }
                        if (baseCurrency != "USD")
                        {
                            MessageBox.Show("العملة الأساسية في الملف ليست الدولار الأمريكي: " + fileName);
                        }
                        DateTime ratesDate;

                        if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd",
                            System.Globalization.CultureInfo.InvariantCulture,
                            System.Globalization.DateTimeStyles.None, out ratesDate))
                        {
                            MessageBox.Show("تاريخ الملف غير صحيح: " + fileName);
                            continue;
                        }
                        var rates = new System.Collections.Generic.Dictionary<string, decimal>();
                        bool hasInvalidRate = false;

                        foreach (var item in ratesObject.Properties())
                        {
                            decimal rate;

                            if (!decimal.TryParse(item.Value.ToString(),
                                System.Globalization.NumberStyles.Float,
                                System.Globalization.CultureInfo.InvariantCulture,
                                out rate) || rate <= 0)
                            {
                                hasInvalidRate = true;
                                break;
                            }

                            rates.Add(item.Name, rate);
                        }

                        if (hasInvalidRate)
                        {
                            MessageBox.Show("الملف يحتوي على أسعار غير صحيحة: " + fileName);
                            continue;
                        }
                        if (!rates.ContainsKey("USD") || rates["USD"] != 1m)
                        {
                            MessageBox.Show("سعر الدولار غير صحيح أو غير موجود في الملف: " + fileName);
                            continue;
                        }



                        CurrencyDataStore.SaveRates(ratesDate, rates);

                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء قراءة الملف: " + ex.Message);
                    }

                }
                cmbDates.Items.Clear();

                foreach (DateTime savedDate in CurrencyDataStore.GetDates())
                {
                    cmbDates.Items.Add(savedDate.ToString(
                        "dd-MM-yyyy",
                        System.Globalization.CultureInfo.InvariantCulture));
                }

                if (cmbDates.Items.Count > 0)
                {
                    cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
                }
                MessageBox.Show("انتهت معالجة الملفات. عدد الأيام المتاحة: " + cmbDates.Items.Count);
            }
        }

        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null)
            {
                return;
            }

            DateTime selectedDate;

            if (!DateTime.TryParseExact(
                cmbDates.SelectedItem.ToString(),
                "dd-MM-yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out selectedDate))
            {
                return;
            }

            var dailyRates = CurrencyDataStore.GetRates(selectedDate);

            dgvRates.Rows.Clear();

            var currencyNames = new System.Collections.Generic.Dictionary<string, string>()
{
    { "USD", "الدولار الأمريكي" },
    { "ILS", "الشيكل الإسرائيلي" },
    { "JOD", "الدينار الأردني" },
    { "EGP", "الجنيه المصري" },
    { "SAR", "الريال السعودي" },
    { "AED", "الدرهم الإماراتي" },
    { "KWD", "الدينار الكويتي" },
    { "QAR", "الريال القطري" },
    { "BHD", "الدينار البحريني" },
    { "OMR", "الريال العماني" },
    { "TRY", "الليرة التركية" }
};

            foreach (var item in dailyRates)
            {
                string currencyName = currencyNames.ContainsKey(item.Key)
                    ? currencyNames[item.Key]
                    : item.Key;

                dgvRates.Rows.Add(
                    item.Key,
                    currencyName,
                    item.Value.ToString("F4",
                        System.Globalization.CultureInfo.InvariantCulture));
            }

            lblDataDate.Text = "تاريخ البيانات: " + selectedDate.ToString("dd-MM-yyyy");
            lblCurrencyCount.Text = "عدد العملات: " + dailyRates.Count;

            if (dailyRates.Count == 0)
            {
                MessageBox.Show("لا توجد أسعار محفوظة لهذا التاريخ");
            }
        }

        private void RatesForm_Load(object sender, EventArgs e)
        {
            cmbDates.Items.Clear();

            foreach (DateTime savedDate in CurrencyDataStore.GetDates())
            {
                cmbDates.Items.Add(
                    savedDate.ToString("dd-MM-yyyy"));
            }

            if (cmbDates.Items.Count > 0)
            {
                cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
            }
            else
            {
                dgvRates.Rows.Clear();
                lblDataDate.Text = "تاريخ البيانات: --";
                lblCurrencyCount.Text = "عدد العملات: 0";
            }
        }
    }
}

