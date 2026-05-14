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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private string userRole;

        public MainForm(string role)
        {
            InitializeComponent();
            this.userRole = role;
            ApplyAccessControl();
        }

        private void ApplyAccessControl()
        {
            if (userRole == "Оператор")
            {
                buttonReports.Enabled = false;
                buttonTransport.Enabled = false;
                buttonDrivers.Enabled = false;
                buttonClients.Enabled = false;
                buttonAnalytic.Enabled = false;
            }
            else if (userRole == "Менеджер")
            {
                buttonTransport.Enabled = false;
                buttonDrivers.Enabled = false;
            }
            // Администратор — всё доступно
        }

        private void buttonTransport_Click(object sender, EventArgs e)
        {
            this.Hide();
            TransportForm transportForm = new TransportForm();
            transportForm.Show();
        }

        private void buttonDrivers_Click(object sender, EventArgs e)
        {
            this.Hide();
            DriversForm driversForm = new DriversForm();
            driversForm.Show();
        }

        private void buttonCargo_Click(object sender, EventArgs e)
        {
            this.Hide();
            CargoForm cargoForm = new CargoForm();
            cargoForm.Show();
        }

        private void buttonClients_Click(object sender, EventArgs e)
        {
            this.Hide();
            ClientsForm clientsForm = new ClientsForm();
            clientsForm.Show();
        }

        private void buttonShipments_Click(object sender, EventArgs e)
        {
            this.Hide();
            ShipmentsForm shipmentsForm = new ShipmentsForm();
            shipmentsForm.Show();
        }

        private void buttonReports_Click(object sender, EventArgs e)
        {
            this.Hide();
            ReportsForm reportsForm = new ReportsForm();
            reportsForm.Show();
        }

        private void buttonAnalytic_Click(object sender, EventArgs e)
        {
            this.Hide();
            AnalyticsForm analyticsForm = new AnalyticsForm();
            analyticsForm.Show();
        }
    }
}




