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
    public partial class ClientsForm : Form
    {
        public ClientsForm()
        {
            InitializeComponent();
        }

        private void clientsBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.clientsBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.cargoTransportationDataSet);

        }

        private void ClientsForm_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "cargoTransportationDataSet.Clients". При необходимости она может быть перемещена или удалена.
            this.clientsTableAdapter.Fill(this.cargoTransportationDataSet.Clients);

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.clientsBindingSource.EndEdit();  // Завершаем редактирование
                this.tableAdapterManager.UpdateAll(this.cargoTransportationDataSet);  // Сохраняем в базу данных

                MessageBox.Show("Данные сохранены успешно.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении данных: " + ex.Message);
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            // Проверяем, что строка выбрана
            if (dataGridViewClients.SelectedRows.Count > 0)
            {
                // Получаем индекс выбранной строки
                int rowIndex = dataGridViewClients.SelectedRows[0].Index;

                // Удаляем строку из DataTable
                cargoTransportationDataSet.Clients.Rows[rowIndex].Delete();

                // Обновляем DataGridView
                dataGridViewClients.Refresh();
            }
            else
            {
                MessageBox.Show("Выберите строку для удаления.");
            }
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            // Создаем новую строку в таблице
            DataRow newRow = cargoTransportationDataSet.Clients.NewRow();

            // Добавляем строку в DataTable
            cargoTransportationDataSet.Clients.Rows.Add(newRow);

            // Обновляем DataGridView
            dataGridViewClients.Refresh();
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            string filter = textBoxFilter.Text.Trim();

            if (!string.IsNullOrEmpty(filter))
            {
                clientsBindingSource.Filter = $"ClientName LIKE '%{filter}%' OR Phone LIKE '%{filter}%' OR Email LIKE '%{filter}%'";
            }
            else
            {
                clientsBindingSource.RemoveFilter();
            }
        }



        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            // Очищаем фильтр
            clientsBindingSource.RemoveFilter();
            textBoxFilter.Clear();
        }

        private void buttonBack_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.OpenForms["MainForm"].Show();
        }

        private void buttonExportPdf_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "PDF файлы (*.pdf)|*.pdf";
                saveFileDialog.Title = "Сохранить как PDF";
                saveFileDialog.FileName = "Отчет_по_клиентам.pdf";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Создание PDF документа
                        iTextSharp.text.Document doc = new iTextSharp.text.Document(iTextSharp.text.PageSize.A4, 10, 10, 10, 10);
                        iTextSharp.text.pdf.PdfWriter.GetInstance(doc, new System.IO.FileStream(saveFileDialog.FileName, System.IO.FileMode.Create));
                        doc.Open();

                        // Подключаем шрифт с кириллицей
                        iTextSharp.text.pdf.BaseFont baseFont = iTextSharp.text.pdf.BaseFont.CreateFont(@"C:\Windows\Fonts\arial.ttf", iTextSharp.text.pdf.BaseFont.IDENTITY_H, iTextSharp.text.pdf.BaseFont.EMBEDDED);
                        iTextSharp.text.Font font = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);
                        iTextSharp.text.Font fontBold = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.BOLD);

                        // Заголовок
                        iTextSharp.text.Paragraph header = new iTextSharp.text.Paragraph("Отчёт по клиентам", new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.BOLD));
                        header.Alignment = iTextSharp.text.Element.ALIGN_CENTER;
                        doc.Add(header);
                        doc.Add(new iTextSharp.text.Paragraph("Дата: " + DateTime.Now.ToShortDateString(), font));
                        doc.Add(new iTextSharp.text.Paragraph(" "));

                        // Создаём таблицу
                        int visibleColumnCount = dataGridViewClients.Columns.Cast<DataGridViewColumn>().Count(c => c.Visible);
                        iTextSharp.text.pdf.PdfPTable pdfTable = new iTextSharp.text.pdf.PdfPTable(visibleColumnCount) { WidthPercentage = 100 };

                        // Заголовки таблицы
                        foreach (DataGridViewColumn column in dataGridViewClients.Columns)
                        {
                            if (column.Visible)
                            {
                                var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Phrase(column.HeaderText, fontBold));
                                cell.BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240);
                                pdfTable.AddCell(cell);
                            }
                        }

                        // Данные
                        foreach (DataGridViewRow row in dataGridViewClients.Rows)
                        {
                            if (row.IsNewRow) continue;

                            foreach (DataGridViewCell cell in row.Cells)
                            {
                                if (dataGridViewClients.Columns[cell.ColumnIndex].Visible)
                                {
                                    string text = cell.Value?.ToString() ?? "";
                                    pdfTable.AddCell(new iTextSharp.text.Phrase(text, font));
                                }
                            }
                        }

                        // Добавляем таблицу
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

