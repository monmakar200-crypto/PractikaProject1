using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace PractikaProject1
{
    public partial class ReportsForm : Form
    {
        private string connectionString = @"Data Source=MOTTYLEKPC\SQLSERVERS;Initial Catalog=CargoTransportation;Integrated Security=True";

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData(string filter = "")
        {
            string query = @"
                SELECT
                    s.ShipmentID,
                    s.DepartureCity,
                    s.ArrivalCity,
                    s.DepartureDate,
                    s.ArrivalDate,
                    d.FullName AS DriverName,
                    c.ClientName,
                    g.Description AS CargoDescription,
                    t.LicensePlate AS TransportLicensePlate
                FROM Shipments s
                INNER JOIN Drivers d ON s.DriverID = d.DriverID
                INNER JOIN Clients c ON s.ClientID = c.ClientID
                INNER JOIN Cargo g ON s.CargoID = g.CargoID
                INNER JOIN Transport t ON s.TransportID = t.TransportID";

            if (!string.IsNullOrWhiteSpace(filter))
            {
                query += " WHERE " + filter;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewReport.DataSource = dataTable;
                }

                // Настройка заголовков столбцов
                SetColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetColumnHeaders()
        {
            if (dataGridViewReport.Columns["ShipmentID"] != null)
            {
                dataGridViewReport.Columns["ShipmentID"].HeaderText = "ID перевозки";
                dataGridViewReport.Columns["ShipmentID"].Visible = false;
            }
            if (dataGridViewReport.Columns["DepartureCity"] != null)
                dataGridViewReport.Columns["DepartureCity"].HeaderText = "Город отправления";

            if (dataGridViewReport.Columns["ArrivalCity"] != null)
                dataGridViewReport.Columns["ArrivalCity"].HeaderText = "Город прибытия";

            if (dataGridViewReport.Columns["DepartureDate"] != null)
                dataGridViewReport.Columns["DepartureDate"].HeaderText = "Дата отправления";

            if (dataGridViewReport.Columns["ArrivalDate"] != null)
                dataGridViewReport.Columns["ArrivalDate"].HeaderText = "Дата прибытия";

            if (dataGridViewReport.Columns["DriverName"] != null)
                dataGridViewReport.Columns["DriverName"].HeaderText = "ФИО водителя";

            if (dataGridViewReport.Columns["ClientName"] != null)
                dataGridViewReport.Columns["ClientName"].HeaderText = "Клиент";

            if (dataGridViewReport.Columns["CargoDescription"] != null)
                dataGridViewReport.Columns["CargoDescription"].HeaderText = "Описание груза";

            if (dataGridViewReport.Columns["TransportLicensePlate"] != null)
                dataGridViewReport.Columns["TransportLicensePlate"].HeaderText = "Гос. номер ТС";
        }

        private void buttonGenerateReport_Click(object sender, EventArgs e)
        {
            DateTime fromDate = dateTimePickerFrom.Value.Date;
            DateTime toDate = dateTimePickerTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("Дата 'с' не может быть позже даты 'по'.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"
                SELECT
                    s.ShipmentID,
                    s.DepartureCity,
                    s.ArrivalCity,
                    s.DepartureDate,
                    s.ArrivalDate,
                    d.FullName AS DriverName,
                    c.ClientName,
                    g.Description AS CargoDescription,
                    t.LicensePlate AS TransportLicensePlate
                FROM Shipments s
                INNER JOIN Drivers d ON s.DriverID = d.DriverID
                INNER JOIN Clients c ON s.ClientID = c.ClientID
                INNER JOIN Cargo g ON s.CargoID = g.CargoID
                INNER JOIN Transport t ON s.TransportID = t.TransportID
                WHERE s.DepartureDate >= @FromDate AND s.DepartureDate <= @ToDate";

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@FromDate", fromDate);
                    command.Parameters.AddWithValue("@ToDate", toDate);

                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewReport.DataSource = dataTable;
                }

                SetColumnHeaders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении запроса: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            // Сброс фильтра и загрузка всех данных
            LoadData();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();

            // Проверяем, есть ли открытая форма MainForm, и показываем её
            if (Application.OpenForms["MainForm"] != null)
            {
                Application.OpenForms["MainForm"].Show();
            }
        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            if (dataGridViewReport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF файлы (*.pdf)|*.pdf";
                saveFileDialog.Title = "Сохранить как PDF";
                saveFileDialog.FileName = "Отчет_по_перевозкам_за_промежуток_времени.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Создание документа PDF
                        Document doc = new Document(PageSize.A4, 10, 10, 10, 10);
                        PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                        doc.Open();

                        // 📌 Подключаем шрифт Arial с поддержкой кириллицы
                        BaseFont baseFont = BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        Font font = new Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
                        Font fontBold = new Font(baseFont, 10, iTextSharp.text.Font.BOLD);

                        // 📌 Определение количества видимых колонок
                        int visibleColumnCount = dataGridViewReport.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);
                        PdfPTable pdfTable = new PdfPTable(visibleColumnCount) { WidthPercentage = 100 };

                        // 📌 Заголовки таблицы
                        foreach (DataGridViewColumn column in dataGridViewReport.Columns)
                        {
                            if (column.Visible)
                            {
                                PdfPCell headerCell = new PdfPCell(new Phrase(column.HeaderText, fontBold));
                                headerCell.BackgroundColor = new BaseColor(240, 240, 240); // светло-серый фон
                                pdfTable.AddCell(headerCell);
                            }
                        }

                        // 📌 Данные таблицы
                        foreach (DataGridViewRow row in dataGridViewReport.Rows)
                        {
                            if (row.IsNewRow) continue;

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (dataGridViewReport.Columns[cell.ColumnIndex].Visible)
                                {
                                    string text = cell.Value?.ToString() ?? "";
                                    PdfPCell dataCell = new PdfPCell(new Phrase(text, font));
                                    pdfTable.AddCell(dataCell);
                                }
                            }
                        }

                        // 📌 Добавляем таблицу в документ
                        doc.Add(pdfTable);
                        doc.Close();

                        MessageBox.Show("Отчёт успешно экспортирован в PDF.", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при экспорте: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

    }

}


