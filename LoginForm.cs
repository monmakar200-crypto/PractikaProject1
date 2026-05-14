using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PractikaProject1
{
    public partial class LoginForm : Form
    {
        private string connectionString =
            @"Data Source=MOTTYLEKPC\SQLSERVERS;Initial Catalog=EHouseCRM;Integrated Security=True;Encrypt=False";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string login = textBoxUsername.Text.Trim();
            string password = textBoxPassword.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query =
                    "SELECT Role FROM Users WHERE Login = @login AND Password = @password";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@login", login);
                cmd.Parameters.AddWithValue("@password", password);

                conn.Open();

                var role = cmd.ExecuteScalar() as string;

                if (role != null)
                {
                    MessageBox.Show("Добро пожаловать, " + login + "!");

                    MainForm mainForm = new MainForm(role);

                    this.Hide();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.");
                }
            }
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}