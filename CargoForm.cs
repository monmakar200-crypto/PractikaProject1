using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.Reflection;


namespace PractikaProject1
{
    public partial class CargoForm : Form
    {
        public CargoForm()
        {
            InitializeComponent();
        }

        private void cargoBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.cargoBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.cargoTransportationDataSet);

        }

        private void CargoForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "cargoTransportationDataSet.Cargo". При необходимости она может быть перемещена или удалена.
            this.cargoTableAdapter.Fill(this.cargoTransportationDataSet.Cargo);

        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.OpenForms["MainForm"].Show();
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            string filter = textBoxCargoFilter.Text.Trim();

            if (!string.IsNullOrEmpty(filter))
            {
                // Фильтрация: если filter можно преобразовать в число — используем сравнение
                var conditions = new List<string>();

                // По описанию — обычный LIKE
                conditions.Add($"Description LIKE '%{filter}%'");

                // Пытаемся интерпретировать filter как число
                if (decimal.TryParse(filter, out decimal number))
                {
                    // Точное сравнение для числовых полей
                    conditions.Add($"Weight = {number.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                    conditions.Add($"Volume = {number.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
                }

                cargoBindingSource.Filter = string.Join(" OR ", conditions);
            }
            else
            {
                cargoBindingSource.RemoveFilter();
            }
        }


        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            // Очищаем фильтр
            cargoBindingSource.RemoveFilter();
            textBoxCargoFilter.Clear();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewCargo.CurrentRow != null)
            {
                cargoBindingSource.RemoveCurrent();  // Удаляем выбранный груз
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.cargoBindingSource.EndEdit();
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
            cargoBindingSource.AddNew();  // Добавляем новый груз
        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            if (dataGridViewCargo.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF файлы (*.pdf)|*.pdf";
                saveFileDialog.Title = "Сохранить как PDF";
                saveFileDialog.FileName = "Отчет_по_грузам.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Document doc = new Document(PageSize.A4, 10, 10, 10, 10);
                        PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                        doc.Open();

                        // Используем iTextSharp.text.Font с полным именем
                        BaseFont baseFont = BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                        iTextSharp.text.Font font = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font fontBold = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD);

                        // Заголовок
                        Paragraph header = new Paragraph("Отчёт по грузам", new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD));
                        header.Alignment = Element.ALIGN_CENTER;
                        doc.Add(header);
                        doc.Add(new Paragraph("Дата: " + DateTime.Now.ToShortDateString(), font));
                        doc.Add(new Paragraph(" "));

                        // Колонки
                        int visibleColumnCount = dataGridViewCargo.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);
                        PdfPTable pdfTable = new PdfPTable(visibleColumnCount) { WidthPercentage = 100 };

                        foreach (DataGridViewColumn column in dataGridViewCargo.Columns)
                        {
                            if (column.Visible)
                            {
                                PdfPCell headerCell = new PdfPCell(new Phrase(column.HeaderText, fontBold));
                                headerCell.BackgroundColor = new BaseColor(240, 240, 240);
                                pdfTable.AddCell(headerCell);
                            }
                        }

                        // Данные
                        foreach (DataGridViewRow row in dataGridViewCargo.Rows)
                        {
                            if (row.IsNewRow) continue;

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (dataGridViewCargo.Columns[cell.ColumnIndex].Visible)
                                {
                                    string text = cell.Value?.ToString() ?? "";
                                    PdfPCell dataCell = new PdfPCell(new Phrase(text, font));
                                    pdfTable.AddCell(dataCell);
                                }
                            }
                        }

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
