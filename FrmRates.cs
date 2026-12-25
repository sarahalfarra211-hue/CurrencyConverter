
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;
using System.Globalization;
using System.Web.Script.Serialization;

namespace CurrencyConverter
{
    public partial class FrmRates : Form

    {
        private IRateProvider service =
        new CachedRateProvider(new CurrencyRateService());
        public FrmRates()
        {
            InitializeComponent();
        }

        private void FrmRates_Load(object sender, EventArgs e)
        {
            RefreshAvailableDates();
        }

        
        private void RefreshAvailableDates()
        {
            string folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("مجلد بيانات الأسعار غير موجود");
                return;
            }

            string[] files = Directory.GetFiles(
                folderPath, "*.json");

            List<DateTime> dates = new List<DateTime>();

            foreach (string file in files)
            {
                string fileName =
                    Path.GetFileNameWithoutExtension(file);

                DateTime date;

                if (DateTime.TryParseExact(
                    fileName,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out date))
                {
                    dates.Add(date);
                }
            }

            if (dates.Count == 0)
            {
                MessageBox.Show("لا توجد ملفات أسعار متاحة");
                return;
            }

            dates.Sort();

            dtpDate.MinDate = dates[0];
            dtpDate.MaxDate = dates[dates.Count - 1];

            if (dtpDate.Value.Date < dates[0] ||
                dtpDate.Value.Date > dates[dates.Count - 1])
            {
                dtpDate.Value = dates[dates.Count - 1];
            }

            LoadSelectedRates();
        }

        
        private void LoadSelectedRates()
        {
          

            try
            {
                Dictionary<string, decimal> rates =
                    service.LoadRates(dtpDate.Value);

                dgvRates.Rows.Clear();
                foreach (KeyValuePair<string, decimal> item in rates)
                {
                    dgvRates.Rows.Add(
                        item.Key,
                        item.Key,
                        item.Value.ToString("0.0000")
                    );
                }

                label1.Text = "عدد العملات: " + rates.Count;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تنبيه");
            }
        }

        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            LoadSelectedRates();
        }

        private void dgvRates_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        
        private void btnImport_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Filter = "JSON Files (*.json)|*.json";
            dialog.Multiselect = true;
            dialog.Title = "اختاري ملفات أسعار العملات";

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string folderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Data"
            );

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            int successCount = 0;
            int failedCount = 0;

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            foreach (string selectedFile in dialog.FileNames)
            {
                try
                {
                    string json = File.ReadAllText(selectedFile);

                    Dictionary<string, object> data =
                        serializer.Deserialize<Dictionary<string, object>>(json);

                    if (data == null ||
                        !data.ContainsKey("date") ||
                        !data.ContainsKey("base") ||
                        !data.ContainsKey("rates"))
                    {
                        throw new Exception("بيانات الملف غير مكتملة");
                    }

                    string dateText = data["date"].ToString();

                    DateTime fileDate;

                    if (!DateTime.TryParseExact(
                        dateText,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out fileDate))
                    {
                        throw new Exception("تاريخ الملف غير صحيح");
                    }

                    if (data["base"].ToString() != "USD")
                        throw new Exception("العملة الأساسية يجب أن تكون USD");

                    Dictionary<string, object> ratesData =
                        data["rates"] as Dictionary<string, object>;

                    if (ratesData == null || ratesData.Count == 0)
                        throw new Exception("بيانات أسعار العملات غير صحيحة");

                    foreach (KeyValuePair<string, object> item in ratesData)
                    {
                        decimal price;

                        if (!decimal.TryParse(
                            Convert.ToString(
                                item.Value,
                                CultureInfo.InvariantCulture),
                            NumberStyles.Number,
                            CultureInfo.InvariantCulture,
                            out price) || price <= 0)
                        {
                            throw new Exception("يوجد سعر عملة غير صحيح");
                        }
                    }

                    if (!ratesData.ContainsKey("USD") ||
                        Convert.ToDecimal(ratesData["USD"]) != 1)
                    {
                        throw new Exception(
                            "سعر الدولار الأساسي يجب أن يساوي 1");
                    }

                    string destinationFile = Path.Combine(
                        folderPath,
                        fileDate.ToString(
                            "yyyy-MM-dd",
                            CultureInfo.InvariantCulture) + ".json"
                    );

                    File.Copy(selectedFile, destinationFile, true);

                    successCount++;
                }
                catch
                {
                    failedCount++;
                }
            }

            MessageBox.Show(
                "تم استيراد " + successCount + " ملف بنجاح\n" +
                "فشل استيراد " + failedCount + " ملف",
                "نتيجة الاستيراد"
            );

            
            RefreshAvailableDates();
        }
    }
}
