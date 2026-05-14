using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PractikaProject1
{
    public partial class AddShipmentForm : Form
    {
        private string connectionString = @"Data Source=MOTTYLEKPC\SQLSERVERS;Initial Catalog=CargoTransportation;Integrated Security=True";

        public AddShipmentForm()
        {
            InitializeComponent();
        }

        private void AddShipmentForm_Load(object sender, EventArgs e)
        {
            // Загружаем данные в ComboBox'ы при открытии формы
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            LoadDrivers();
            LoadClients();
            LoadCargo();
            LoadTransport();
        }

        private void LoadDrivers()
        {
            DataTable table = new DataTable();
            using (var conn = new SqlConnection(connectionString))
            {
                var query = "SELECT DriverID, FullName FROM Drivers";
                var adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(table);
            }

            comboBoxDriver.DataSource = table;
            comboBoxDriver.DisplayMember = "FullName";
            comboBoxDriver.ValueMember = "DriverID";
            comboBoxDriver.SelectedIndex = -1;
        }

        private void LoadClients()
        {
            DataTable table = new DataTable();
            using (var conn = new SqlConnection(connectionString))
            {
                var query = "SELECT ClientID, ClientName FROM Clients";
                var adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(table);
            }

            comboBoxClient.DataSource = table;
            comboBoxClient.DisplayMember = "ClientName";
            comboBoxClient.ValueMember = "ClientID";
            comboBoxClient.SelectedIndex = -1;
        }

        private void LoadCargo()
        {
            DataTable table = new DataTable();
            using (var conn = new SqlConnection(connectionString))
            {
                var query = "SELECT CargoID, Description FROM Cargo";
                var adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(table);
            }

            comboBoxCargo.DataSource = table;
            comboBoxCargo.DisplayMember = "Description";
            comboBoxCargo.ValueMember = "CargoID";
            comboBoxCargo.SelectedIndex = -1;
        }

        private void LoadTransport()
        {
            DataTable table = new DataTable();
            using (var conn = new SqlConnection(connectionString))
            {
                var query = "SELECT TransportID, LicensePlate FROM Transport";
                var adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(table);
            }

            comboBoxTransport.DataSource = table;
            comboBoxTransport.DisplayMember = "LicensePlate";
            comboBoxTransport.ValueMember = "TransportID";
            comboBoxTransport.SelectedIndex = -1;
        }

        private void buttonAddShipment_Click(object sender, EventArgs e)
        {
            string departureCity = textBoxDepartureCity.Text.Trim();
            string arrivalCity = textBoxArrivalCity.Text.Trim();
            DateTime departureDate = dateTimePickerDepartureDate.Value.Date;
            DateTime arrivalDate = dateTimePickerArrivalDate.Value.Date;

            if (string.IsNullOrEmpty(departureCity) || string.IsNullOrEmpty(arrivalCity))
            {
                MessageBox.Show("Пожалуйста, заполните города отправления и прибытия.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (departureDate > arrivalDate)
            {
                MessageBox.Show("Дата отправления не может быть позже даты прибытия.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxDriver.SelectedValue == null ||
                comboBoxClient.SelectedValue == null ||
                comboBoxCargo.SelectedValue == null ||
                comboBoxTransport.SelectedValue == null)
            {
                MessageBox.Show("Пожалуйста, выберите водителя, клиента, груз и транспорт.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int driverId = Convert.ToInt32(comboBoxDriver.SelectedValue);
            int clientId = Convert.ToInt32(comboBoxClient.SelectedValue);
            int cargoId = Convert.ToInt32(comboBoxCargo.SelectedValue);
            int transportId = Convert.ToInt32(comboBoxTransport.SelectedValue);

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    var query = @"INSERT INTO Shipments
                    (DepartureCity, ArrivalCity, DepartureDate, ArrivalDate, DriverID, ClientID, CargoID, TransportID)
                    VALUES
                    (@DepartureCity, @ArrivalCity, @DepartureDate, @ArrivalDate, @DriverID, @ClientID, @CargoID, @TransportID)";

                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@DepartureCity", SqlDbType.NVarChar).Value = departureCity;
                        cmd.Parameters.Add("@ArrivalCity", SqlDbType.NVarChar).Value = arrivalCity;
                        cmd.Parameters.Add("@DepartureDate", SqlDbType.Date).Value = departureDate;
                        cmd.Parameters.Add("@ArrivalDate", SqlDbType.Date).Value = arrivalDate;
                        cmd.Parameters.Add("@DriverID", SqlDbType.Int).Value = driverId;
                        cmd.Parameters.Add("@ClientID", SqlDbType.Int).Value = clientId;
                        cmd.Parameters.Add("@CargoID", SqlDbType.Int).Value = cargoId;
                        cmd.Parameters.Add("@TransportID", SqlDbType.Int).Value = transportId;

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }


                MessageBox.Show("Перевозка успешно добавлена.", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении перевозки: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
