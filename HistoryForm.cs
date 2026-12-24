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
    public partial class HistoryForm : Form
    {
        public HistoryForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void lblAverageRate_Click(object sender, EventArgs e)
        {

        }

        private void HistoryForm_Load(object sender, EventArgs e)
        {
            cmbCurrency.Items.Clear();

            var latestRates = CurrencyDataStore.GetLatestRates();

            foreach (string currencyCode in latestRates.Keys)
            {
                cmbCurrency.Items.Add(currencyCode);
            }

            if (cmbCurrency.Items.Count > 0)
            {
                cmbCurrency.SelectedIndex = 0;
            }

            var dates = CurrencyDataStore.GetDates();

            if (dates.Count > 0)
            {
                dtpFrom.Value = dates[0];
                dtpTo.Value = dates[dates.Count - 1];
            }

            chartHistory.Series.Clear();
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (cmbCurrency.SelectedItem == null)
{
    MessageBox.Show("يرجى اختيار العملة أولاً");
    return;
}

DateTime fromDate = dtpFrom.Value.Date;
DateTime toDate = dtpTo.Value.Date;

if (fromDate > toDate)
{
    MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
    return;
}

string currencyCode = cmbCurrency.SelectedItem.ToString();

chartHistory.Series.Clear();
chartHistory.ChartAreas.Clear();

var area = new System.Windows.Forms.DataVisualization.Charting.ChartArea("HistoryArea");

area.AxisX.Title = "التاريخ";
area.AxisY.Title = "السعر مقابل الدولار";
area.AxisX.LabelStyle.Format = "dd-MM";
area.AxisX.IntervalType =
    System.Windows.Forms.DataVisualization.Charting.DateTimeIntervalType.Days;
area.AxisX.Interval = 1;

chartHistory.ChartAreas.Add(area);

var series = new System.Windows.Forms.DataVisualization.Charting.Series(currencyCode);

series.ChartType =
    System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;

series.XValueType =
    System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime;

series.BorderWidth = 3;

chartHistory.Series.Add(series);

int count = 0;

foreach (DateTime date in CurrencyDataStore.GetDates())
{
    if (date.Date < fromDate || date.Date > toDate)
    {
        continue;
    }

    var rates = CurrencyDataStore.GetRates(date);

    if (rates.ContainsKey(currencyCode))
    {
        series.Points.AddXY(
            date.ToOADate(),
            (double)rates[currencyCode]
        );

        count++;
    }
}

if (count == 0)
{
    MessageBox.Show("لا توجد أسعار للعملة خلال الفترة المحددة");
}
            if (count > 0)
            {
                decimal minRate = decimal.MaxValue;
                decimal maxRate = decimal.MinValue;
                decimal totalRate = 0m;

                foreach (DateTime date in CurrencyDataStore.GetDates())
                {
                    if (date.Date < fromDate || date.Date > toDate)
                    {
                        continue;
                    }

                    var rates = CurrencyDataStore.GetRates(date);

                    if (rates.ContainsKey(currencyCode))
                    {
                        decimal rate = rates[currencyCode];

                        if (rate < minRate)
                        {
                            minRate = rate;
                        }

                        if (rate > maxRate)
                        {
                            maxRate = rate;
                        }

                        totalRate += rate;
                    }
                }

                decimal averageRate = totalRate / count;

                lblMaxRate.Text = "أعلى سعر: " + maxRate.ToString("F4");
                lblMinRate.Text = "أقل سعر: " + minRate.ToString("F4");
                lblAverageRate.Text = "المتوسط: " + averageRate.ToString("F4");
                lblDaysCount.Text = "عدد الأيام: " + count;
            }
            else
            {
                lblMaxRate.Text = "أعلى سعر: --";
                lblMinRate.Text = "أقل سعر: --";
                lblAverageRate.Text = "المتوسط: --";
                lblDaysCount.Text = "عدد الأيام: 0";
            }
        }
    }
}
