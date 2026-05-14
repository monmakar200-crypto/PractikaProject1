using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PractikaProject1
{
    public partial class TransportForm : Form
    {
        public TransportForm()
        {
            InitializeComponent();
        }

        private void transportBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.transportBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.cargoTransportationDataSet);

        }

        private void TransportForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "cargoTransportationDataSet.Transport". При необходимости она может быть перемещена или удалена.
            this.transportTableAdapter.Fill(this.cargoTransportationDataSet.Transport);

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Создаем новую строку в таблице
            DataRow newRow = cargoTransportationDataSet.Transport.NewRow();

            // Добавляем строку в DataTable
            cargoTransportationDataSet.Transport.Rows.Add(newRow);

            // Обновляем DataGridView
            dataGridViewTransport.Refresh();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            // Проверяем, что строка выбрана
            if (dataGridViewTransport.SelectedRows.Count > 0)
            {
                // Получаем индекс выбранной строки
                int rowIndex = dataGridViewTransport.SelectedRows[0].Index;

                // Удаляем строку из DataTable
                cargoTransportationDataSet.Transport.Rows[rowIndex].Delete();

                // Обновляем DataGridView
                dataGridViewTransport.Refresh();
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.");
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Сохраняем изменения в базу данных
                this.transportTableAdapter.Update(this.cargoTransportationDataSet.Transport);
                MessageBox.Show("Изменения успешно сохранены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message);
            }
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            string filter = textBoxFilter.Text;

            if (!string.IsNullOrEmpty(filter))
            {
                // Фильтруем по LicensePlate, Model и VehicleType
                transportBindingSource.Filter = $"LicensePlate LIKE '%{filter}%' OR Model LIKE '%{filter}%' OR VehicleType LIKE '%{filter}%'";
            }
            else
            {
                transportBindingSource.RemoveFilter();
            }
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            // Очищаем фильтр
            transportBindingSource.RemoveFilter();
            textBoxFilter.Clear();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.OpenForms["MainForm"].Show();
        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            if (dataGridViewTransport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF файлы (*.pdf)|*.pdf";
                saveFileDialog.Title = "Сохранить как PDF";
                saveFileDialog.FileName = "Отчет_по_транспорту.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Создание документа
                        iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10, 10, 10, 10);
                        iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(saveFileDialog.FileName, System.IO.FileMode.Create));
                        doc.Open();

                        // Подключаем шрифт для поддержки кириллицы
                        iTextSharp.text.pdf.BaseFont baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(
                            @"C:\Windows\Fonts\arial.ttf",
                            iTextSharp.text.pdf.BaseFont.IDENTITY_H,
                            iTextSharp.text.pdf.BaseFont.EMBEDDED);

                        iTextSharp.text.Font font = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font fontBold = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD);

                        // Заголовок
                        iTextSharp.text.Paragraph header = new iTextSharp.text.Paragraph("Отчёт по транспорту", new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD));
                        header.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        doc.Add(header);
                        doc.Add(new iTextSharp.text.Paragraph("Дата: " + DateTime.Now.ToShortDateString(), font));
                        doc.Add(new iTextSharp.text.Paragraph(" ")); // отступ

                        // Подсчёт видимых столбцов
                        int visibleColumnCount = dataGridViewTransport.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);
                        iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(visibleColumnCount)
                        {
                            WidthPercentage = 100
                        };

                        // Заголовки столбцов
                        foreach (DataGridViewColumn column in dataGridViewTransport.Columns)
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

                        // Данные строк
                        foreach (DataGridViewRow row in dataGridViewTransport.Rows)
                        {
                            if (row.IsNewRow) continue;

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (dataGridViewTransport.Columns[cell.ColumnIndex].Visible)
                                {
                                    string text = cell.Value?.ToString() ?? "";
                                    pdfTable.AddCell(new iTextSharp.text.Phrase(text, font));
                                }
                            }
                        }

                        // Добавление таблицы в PDF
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
