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
    public partial class DriversForm : Form
    {
        public DriversForm()
        {
            InitializeComponent();
        }

        private void driversBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.driversBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.cargoTransportationDataSet);

        }

        private void DriversForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "cargoTransportationDataSet.Drivers". При необходимости она может быть перемещена или удалена.
            this.driversTableAdapter.Fill(this.cargoTransportationDataSet.Drivers);

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.OpenForms["MainForm"].Show();
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            string filter = textBoxDriverFilter.Text;

            if (!string.IsNullOrEmpty(filter))
            {
                driversBindingSource.Filter = $"FullName LIKE '%{filter}%' OR LicenseNumber LIKE '%{filter}%'";
            }
            else
            {
                driversBindingSource.RemoveFilter();
            }
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            driversBindingSource.RemoveFilter();
            textBoxDriverFilter.Clear();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers.CurrentRow != null)
            {
                driversBindingSource.RemoveCurrent();
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Сохраняем изменения в таблице водителей
                this.Validate();
                this.driversBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.cargoTransportationDataSet);

                MessageBox.Show("Данные сохранены успешно.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message);
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            driversBindingSource.AddNew();
        }

        private void textBoxDriverFilter_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            if (dataGridViewDrivers.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF файлы (*.pdf)|*.pdf";
                saveFileDialog.Title = "Сохранить как PDF";
                saveFileDialog.FileName = "Отчет_по_водителям.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Создание PDF-документа
                        iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10, 10, 10, 10);
                        iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(saveFileDialog.FileName, System.IO.FileMode.Create));
                        doc.Open();

                        // Подключаем шрифт для поддержки кириллицы
                        iTextSharp.text.pdf.BaseFont baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);
                        iTextSharp.text.Font font = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font fontBold = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD);

                        // Заголовок
                        iTextSharp.text.Paragraph header = new iTextSharp.text.Paragraph("Отчёт по водителям", new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD));
                        header.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        doc.Add(header);
                        doc.Add(new iTextSharp.text.Paragraph("Дата: " + DateTime.Now.ToShortDateString(), font));
                        doc.Add(new iTextSharp.text.Paragraph(" "));

                        // Создание таблицы
                        int visibleColumnCount = dataGridViewDrivers.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);
                        iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(visibleColumnCount) { WidthPercentage = 100 };

                        // Заголовки столбцов
                        foreach (DataGridViewColumn column in dataGridViewDrivers.Columns)
                        {
                            if (column.Visible)
                            {
                                var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(column.HeaderText, fontBold));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240);
                                pdfTable.AddCell(cell);
                            }
                        }

                        // Данные таблицы
                        foreach (DataGridViewRow row in dataGridViewDrivers.Rows)
                        {
                            if (row.IsNewRow) continue;

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (dataGridViewDrivers.Columns[cell.ColumnIndex].Visible)
                                {
                                    string text = cell.Value?.ToString() ?? "";
                                    pdfTable.AddCell(new iTextSharp.text.Phrase(text, font));
                                }
                            }
                        }

                        // Добавляем таблицу в документ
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

        private void dataGridViewDrivers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}