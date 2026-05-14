using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Linq;

namespace PractikaProject1
{
    public partial class ShipmentsForm : Form
    {
        private string connectionString = @"Data Source=MOTTYLEKPC\SQLSERVERS;Initial Catalog=CargoTransportation;Integrated Security=True";

       
        private readonly DataTable shipmentsTable = new DataTable();

        public ShipmentsForm()
        {
            InitializeComponent();
            dataGridViewShipments.AutoGenerateColumns = true;
        }

        private void ShipmentsForm_Load(object sender, EventArgs e)
        {
            LoadShipmentsWithDetails();
        }

        private void LoadShipmentsWithDetails()
        {
            const string query = @"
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
        INNER JOIN Transport t ON s.TransportID = t.TransportID;";

            shipmentsTable.Clear();
            using (var conn = new SqlConnection(connectionString))
            using (var adapter = new SqlDataAdapter(query, conn))
            {
                adapter.Fill(shipmentsTable);
                dataGridViewShipments.DataSource = shipmentsTable;
            }

            // Задаем русские заголовки
            if (dataGridViewShipments.Columns["ShipmentID"] != null)
                dataGridViewShipments.Columns["ShipmentID"].HeaderText = "ID перевозки";

            if (dataGridViewShipments.Columns["DepartureCity"] != null)
                dataGridViewShipments.Columns["DepartureCity"].HeaderText = "Город отправления";

            if (dataGridViewShipments.Columns["ArrivalCity"] != null)
                dataGridViewShipments.Columns["ArrivalCity"].HeaderText = "Город прибытия";

            if (dataGridViewShipments.Columns["DepartureDate"] != null)
                dataGridViewShipments.Columns["DepartureDate"].HeaderText = "Дата отправления";

            if (dataGridViewShipments.Columns["ArrivalDate"] != null)
                dataGridViewShipments.Columns["ArrivalDate"].HeaderText = "Дата прибытия";

            if (dataGridViewShipments.Columns["DriverName"] != null)
                dataGridViewShipments.Columns["DriverName"].HeaderText = "Водитель";

            if (dataGridViewShipments.Columns["ClientName"] != null)
                dataGridViewShipments.Columns["ClientName"].HeaderText = "Клиент";

            if (dataGridViewShipments.Columns["CargoDescription"] != null)
                dataGridViewShipments.Columns["CargoDescription"].HeaderText = "Описание груза";

            if (dataGridViewShipments.Columns["TransportLicensePlate"] != null)
                dataGridViewShipments.Columns["TransportLicensePlate"].HeaderText = "Гос. номер ТС";
        }




        private void buttonFilter_Click(object sender, EventArgs e)
        {
            string filter = textBoxFilter.Text.Trim();

            if (!string.IsNullOrEmpty(filter))
            {
                var conditions = new List<string>
        {
            $"DepartureCity LIKE '%{filter}%'",
            $"ArrivalCity LIKE '%{filter}%'"
        };

                if (DateTime.TryParse(filter, out DateTime date))
                {
                    string dateStr = date.ToString("MM/dd/yyyy"); // формат зависит от локали
                    conditions.Add($"Convert(DepartureDate, 'System.String') LIKE '%{dateStr}%'");
                }

                shipmentsTable.DefaultView.RowFilter = string.Join(" OR ", conditions);
            }
            else
            {
                shipmentsTable.DefaultView.RowFilter = string.Empty;
            }
        }


        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            shipmentsTable.DefaultView.RowFilter = string.Empty;
            textBoxFilter.Clear();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewShipments.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления.");
                return;
            }

            // Получаем ID из скрытой колонки dataGridViewTextBoxColumn1
            var selectedRow = dataGridViewShipments.SelectedRows[0];

            if (selectedRow.Cells["dataGridViewTextBoxColumn1"].Value == null ||
                !int.TryParse(selectedRow.Cells["dataGridViewTextBoxColumn1"].Value.ToString(), out int shipmentId))
            {
                MessageBox.Show("Ошибка: не удалось получить ID перевозки.");
                return;
            }

            if (MessageBox.Show("Удалить эту перевозку?", "Подтвердите", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try
                {
                    DeleteShipment(shipmentId);
                    LoadShipmentsWithDetails(); // Перезагружаем данные
                    MessageBox.Show("Перевозка успешно удалена.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}");
                }
            }
        }


        private void DeleteShipment(int shipmentId)
        {
            const string deleteQuery = "DELETE FROM Shipments WHERE ShipmentID = @ShipmentID";
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(deleteQuery, conn))
            {
                cmd.Parameters.AddWithValue("@ShipmentID", shipmentId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddShipmentForm();
            addForm.ShowDialog();
            if (addForm.DialogResult == DialogResult.OK)
            {
                LoadShipmentsWithDetails();
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Изменения сохранять не нужно, данные перезагружаются автоматически.");
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            Close();
            Application.OpenForms["MainForm"].Show();
        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            if (dataGridViewShipments.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF файлы (*.pdf)|*.pdf";
                saveFileDialog.Title = "Сохранить как PDF";
                saveFileDialog.FileName = "Отчет_по_перевозкам.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Создание PDF-документа
                        iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10, 10, 10, 10);
                        iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(saveFileDialog.FileName, System.IO.FileMode.Create));
                        doc.Open();

                        // Шрифт с поддержкой кириллицы
                        iTextSharp.text.pdf.BaseFont baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);
                        iTextSharp.text.Font font = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font fontBold = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD);

                        // Заголовок
                        iTextSharp.text.Paragraph header = new iTextSharp.text.Paragraph("Отчёт по перевозкам", new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD));
                        header.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        doc.Add(header);
                        doc.Add(new iTextSharp.text.Paragraph("Дата: " + DateTime.Now.ToShortDateString(), font));
                        doc.Add(new iTextSharp.text.Paragraph(" "));

                        // Создание таблицы
                        int visibleColumnCount = dataGridViewShipments.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);
                        iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(visibleColumnCount)
                        {
                            WidthPercentage = 100
                        };

                        // Заголовки столбцов
                        foreach (DataGridViewColumn column in dataGridViewShipments.Columns)
                        {
                            if (column.Visible)
                            {
                                var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(column.HeaderText, fontBold))
                                {
                                    BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240)
                                };
                                pdfTable.AddCell(cell);
                            }
                        }

                        // Данные таблицы
                        foreach (DataGridViewRow row in dataGridViewShipments.Rows)
                        {
                            if (row.IsNewRow) continue;

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (dataGridViewShipments.Columns[cell.ColumnIndex].Visible)
                                {
                                    string text = cell.Value?.ToString() ?? "";
                                    pdfTable.AddCell(new iTextSharp.text.Phrase(text, font));
                                }
                            }
                        }

                        // Добавление таблицы в документ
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

