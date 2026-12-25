
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace CurrencyConverter
{
    public partial class FrmConvert : Form
    {
        private CurrencyRateService service =
            new CurrencyRateService();

        private CurrencyConversionService converter =
            new CurrencyConversionService();

        private Dictionary<string, decimal> rates;

        public FrmConvert()
        {
            InitializeComponent();
        }

        private DateTime GetLatestRatesDate()
        {
            string folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException(
                    "مجلد بيانات الأسعار غير موجود"
                );
            }

            string[] files = Directory.GetFiles(
                folderPath, "*.json");

            DateTime latestDate = DateTime.MinValue;

            foreach (string file in files)
            {
                string fileName =
                    Path.GetFileNameWithoutExtension(file);

                DateTime fileDate;

                if (DateTime.TryParseExact(
                    fileName,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out fileDate))
                {
                    if (fileDate > latestDate)
                    {
                        latestDate = fileDate;
                    }
                }
            }

            if (latestDate == DateTime.MinValue)
            {
                throw new FileNotFoundException(
                    "لا توجد ملفات أسعار صالحة داخل مجلد Data"
                );
            }

            return latestDate;
        }

        private void FrmConvert_Load(object sender, EventArgs e)
        {
            try
            {
                DateTime latestDate = GetLatestRatesDate();

                rates = service.LoadRates(latestDate);

                lblRateDate.Text = "تاريخ آخر تحديث: " +
                    latestDate.ToString("yyyy-MM-dd");

                cmbFrom.Items.Clear();
                cmbTo.Items.Clear();

                foreach (string code in rates.Keys)
                {
                    cmbFrom.Items.Add(code);
                    cmbTo.Items.Add(code);
                }

                cmbFrom.SelectedItem = "USD";
                cmbTo.SelectedItem = "ILS";

                txtAmount.TextChanged +=
                    (s, ev) => UpdateConversion();

                cmbFrom.SelectedIndexChanged +=
                    (s, ev) => UpdateConversion();

                cmbTo.SelectedIndexChanged +=
                    (s, ev) => UpdateConversion();

                UpdateConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        public void SetCurrencyPair(string from, string to)
        {
            if (cmbFrom.Items.Contains(from) &&
                cmbTo.Items.Contains(to))
            {
                cmbFrom.SelectedItem = from;
                cmbTo.SelectedItem = to;
            }
        }

        private void UpdateConversion()
        {
            if (rates == null ||
                cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
            {
                return;
            }

            decimal amount;

            if (!decimal.TryParse(txtAmount.Text, out amount)
                || amount < 0)
            {
                txtResult.Clear();
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            try
            {
                decimal unitRate = converter.GetUnitRate(
                    rates, from, to);

                decimal result = converter.ConvertAmount(
                    amount, rates, from, to);

                lblUnitRate.Text = "سعر وحدة التحويل: 1 " +
                    from + " = " +
                    unitRate.ToString("0.0000") + " " + to;

                txtResult.Text = result.ToString("0.0000");
            }
            catch (Exception ex)
            {
                txtResult.Clear();
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                if (rates == null ||
                    cmbFrom.SelectedItem == null ||
                    cmbTo.SelectedItem == null)
                {
                    MessageBox.Show("اختاري العملتين أولاً");
                    return;
                }

                decimal amount;

                if (!decimal.TryParse(txtAmount.Text, out amount)
                    || amount < 0)
                {
                    MessageBox.Show("أدخلي مبلغاً صحيحاً غير سالب");
                    return;
                }

                UpdateConversion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void btnSwap_Click_1(object sender, EventArgs e)
        {
            object temp = cmbFrom.SelectedItem;

            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;

            UpdateConversion();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null ||
                cmbTo.SelectedItem == null)
            {
                MessageBox.Show("اختاري العملتين أولاً");
                return;
            }

            string from = cmbFrom.SelectedItem.ToString();
            string to = cmbTo.SelectedItem.ToString();

            bool added = FavoriteManager.AddFavorite(from, to);

            if (added)
            {
                MessageBox.Show(
                    "تمت إضافة زوج العملات إلى المفضلة");
            }
            else
            {
                MessageBox.Show(
                    "زوج العملات موجود بالفعل في المفضلة");
            }
        }
    }
}
