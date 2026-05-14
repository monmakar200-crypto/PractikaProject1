using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;


namespace PractikaProject1
{
    public partial class AnalyticsForm : Form
    {
        private string connectionString = @"Data Source=MOTTYLEKPC\SQLSERVERS;Initial Catalog=CargoTransportation;Integrated Security=True";

        public AnalyticsForm()
        {
            InitializeComponent();
        }

        private void AnalyticsForm_Load(object sender, EventArgs e)
        {
            // Инициализация диапазона дат
            dateFrom.Value = DateTime.Today.AddMonths(-1);
            dateTo.Value = DateTime.Today;

            // Создаём область графика, если её нет
            if (chartStats.ChartAreas.Count == 0)
                chartStats.ChartAreas.Add(new ChartArea("MainArea"));

            // Заполняем комбобокс и сразу отображаем первый график
            comboBoxChartType.SelectedIndex = 0;
            DrawCurrentChart();

        }

        private void comboBoxChartType_SelectedIndexChanged(object sender, EventArgs e)
        {
            DrawCurrentChart();
        }

        private void DrawCurrentChart()
        {
            switch (comboBoxChartType.SelectedItem.ToString().Trim())
            {
                case "Загрузка транспорта":
                    LoadTransportUsageChart();
                    break;
                case "Активные клиенты":
                    LoadTopClientsChart();
                    break;
                case "Вес и объём грузов":
                    LoadCargoStatsChart();
                    break;
                case "Рейтинг водителей":
                    LoadDriversRatingChart();
                    break;
            }
        }

        private void LoadTransportUsageChart()
        {
            chartStats.Legends.Clear();
            chartStats.Series.Clear();
            chartStats.Titles.Clear();
            chartStats.Titles.Add("Загрузка транспорта");

            Series series = new Series("Использования")
            {
                ChartType = SeriesChartType.Column
            };

            string query = @"
                SELECT t.LicensePlate, COUNT(*) AS UsageCount
                FROM Shipments s
                INNER JOIN Transport t ON s.TransportID = t.TransportID
                WHERE s.DepartureDate BETWEEN @from AND @to
                GROUP BY t.LicensePlate";

            FillSeries(series, query, "LicensePlate", "UsageCount");
        }

        private void LoadTopClientsChart()
        {
            chartStats.Legends.Clear();
            chartStats.Series.Clear();
            chartStats.Titles.Clear();
            chartStats.Titles.Add("Активные клиенты");

            Series series = new Series("Количество заказов")
            {
                ChartType = SeriesChartType.Column
            };

            string query = @"
                SELECT c.ClientName, COUNT(*) AS OrderCount
                FROM Shipments s
                INNER JOIN Clients c ON s.ClientID = c.ClientID
                WHERE s.DepartureDate BETWEEN @from AND @to
                GROUP BY c.ClientName";

            FillSeries(series, query, "ClientName", "OrderCount");
        }

        private void LoadCargoStatsChart()
        {
            chartStats.Series.Clear();
            chartStats.Titles.Clear();
            chartStats.Titles.Add("Вес и объём грузов по датам");

            // Серии: вес и объём
            Series weightSeries = new Series("Вес (т)")
            {
                ChartType = SeriesChartType.Line,
                IsValueShownAsLabel = true,
                Legend = "MainLegend"
            };
            Series volumeSeries = new Series("Объём (м³)")
            {
                ChartType = SeriesChartType.Line,
                IsValueShownAsLabel = true,
                Legend = "MainLegend"
            };

            // Добавляем легенду один раз
            if (chartStats.Legends.Count == 0)
                chartStats.Legends.Add(new Legend("MainLegend"));

            string query = @"
                SELECT s.DepartureDate, SUM(g.Weight) AS TotalWeight, SUM(g.Volume) AS TotalVolume
                FROM Shipments s
                INNER JOIN Cargo g ON s.CargoID = g.CargoID
                WHERE s.DepartureDate BETWEEN @from AND @to
                GROUP BY s.DepartureDate
                ORDER BY s.DepartureDate";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@from", dateFrom.Value.Date);
                cmd.Parameters.AddWithValue("@to", dateTo.Value.Date);

                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var date = reader.GetDateTime(0).ToShortDateString();
                    double weight = Convert.ToDouble(reader["TotalWeight"]);
                    double volume = Convert.ToDouble(reader["TotalVolume"]);
                    weightSeries.Points.AddXY(date, weight);
                    volumeSeries.Points.AddXY(date, volume);
                }
                reader.Close();
            }

            chartStats.Series.Add(weightSeries);
            chartStats.Series.Add(volumeSeries);
        }


        private void LoadDriversRatingChart()
        {
            chartStats.Legends.Clear();
            chartStats.Series.Clear();
            chartStats.Titles.Clear();
            chartStats.Titles.Add("Рейтинг водителей");

            Series series = new Series("Перевозки")
            {
                ChartType = SeriesChartType.Column
            };

            string query = @"
                SELECT d.FullName, COUNT(*) AS CountTrips
                FROM Shipments s
                INNER JOIN Drivers d ON s.DriverID = d.DriverID
                WHERE s.DepartureDate BETWEEN @from AND @to
                GROUP BY d.FullName";

            FillSeries(series, query, "FullName", "CountTrips");
        }

        private void FillSeries(Series series, string query, string xColumn, string yColumn)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@from", dateFrom.Value.Date);
                cmd.Parameters.AddWithValue("@to", dateTo.Value.Date);

                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    string xValue = reader[xColumn].ToString();
                    int yValue = Convert.ToInt32(reader[yColumn]);
                    series.Points.AddXY(xValue, yValue);
                }
                reader.Close();
            }
            chartStats.Series.Add(series);
        }

        private void buttonBack_Click_1(object sender, EventArgs e)
        {
            this.Close();
            Application.OpenForms["MainForm"].Show();
        }

        private void chartStats_Click(object sender, EventArgs e)
        {

        }

        private void buttonApplyFilter_Click(object sender, EventArgs e)
        {
            DrawCurrentChart();
        }
    }
}
