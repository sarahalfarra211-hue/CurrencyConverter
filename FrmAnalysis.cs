
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public partial class FrmAnalysis : Form
    {
        private CurrencyRateService service =
            new CurrencyRateService();

        private RateArchive archive =
            new RateArchive();

        public FrmAnalysis()
        {
            System.Threading.Thread.CurrentThread.CurrentCulture =
                new System.Globalization.CultureInfo("en-US");

            System.Threading.Thread.CurrentThread.CurrentUICulture =
                new System.Globalization.CultureInfo("en-US");

            InitializeComponent();
        }

        private void FrmAnalysis_Load(object sender, EventArgs e)
        {
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "yyyy-MM-dd";

            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "yyyy-MM-dd";

            dtpFrom.Value = new DateTime(2026, 12, 1);
            dtpTo.Value = new DateTime(2026, 12, 5);

            cmbCurrency.Items.Clear();

            cmbCurrency.Items.Add("ILS");
            cmbCurrency.Items.Add("JOD");
            cmbCurrency.Items.Add("EGP");
            cmbCurrency.Items.Add("SAR");
            cmbCurrency.Items.Add("AED");
            cmbCurrency.Items.Add("KWD");
            cmbCurrency.Items.Add("QAR");
            cmbCurrency.Items.Add("BHD");
            cmbCurrency.Items.Add("OMR");
            cmbCurrency.Items.Add("TRY");

            cmbCurrency.SelectedItem = "ILS";
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCurrency.SelectedItem == null)
                {
                    MessageBox.Show("اختاري العملة أولاً");
                    return;
                }

                string currency =
                    cmbCurrency.SelectedItem.ToString();

                DateTime fromDate = dtpFrom.Value.Date;
                DateTime toDate = dtpTo.Value.Date;

                if (fromDate > toDate)
                {
                    MessageBox.Show(
                        "تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                    return;
                }

                chartHistory.Series.Clear();
                chartHistory.ChartAreas.Clear();

                ChartArea area = new ChartArea("MainArea");
                chartHistory.ChartAreas.Add(area);

                Series series = new Series("سعر العملة");
                series.ChartType = SeriesChartType.Line;
                series.BorderWidth = 3;
                series.MarkerStyle = MarkerStyle.Circle;
                series.MarkerSize = 7;

                chartHistory.Series.Add(series);

                DateTime currentDate = fromDate;

                while (currentDate <= toDate)
                {
                    try
                    {
                        Dictionary<string, decimal> rates =
                            archive.GetRates(currentDate);

                        if (rates == null)
                        {
                            rates = service.LoadRates(currentDate);

                            archive.AddRates(currentDate, rates);
                        }

                        if (rates.ContainsKey(currency))
                        {
                            series.Points.AddXY(
                                currentDate.ToString("yyyy-MM-dd"),
                                rates[currency]);
                        }
                    }
                    catch (System.IO.FileNotFoundException)
                    {
                        // تخطي اليوم الذي لا يوجد له ملف أسعار
                    }

                    currentDate = currentDate.AddDays(1);
                }

                if (series.Points.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للفترة المحددة");
                    return;
                }

                decimal total = 0;
                decimal max = decimal.MinValue;
                decimal min = decimal.MaxValue;

                foreach (DataPoint point in series.Points)
                {
                    decimal price =
                        Convert.ToDecimal(point.YValues[0]);

                    total += price;

                    if (price > max)
                        max = price;

                    if (price < min)
                        min = price;
                }

                decimal average = total / series.Points.Count;

                lblAverage.Text = "متوسط السعر: " +
                    average.ToString("0.0000");

                lblMax.Text = "أعلى سعر: " +
                    max.ToString("0.0000");

                lblMin.Text = "أقل سعر: " +
                    min.ToString("0.0000");

                lblDays.Text = "عدد الأيام: " +
                    series.Points.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ: " + ex.Message);
            }
        }
    }
}
