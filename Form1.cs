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
using System.Data.SqlClient;

namespace project_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
             @"Data Source=AHMEDMEKY\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;TrustServerCertificate=True");

            string query = "INSERT INTO Customers (Name, Phone, Address) VALUES (@Name, @Phone, @Address)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Customer Added Successfully");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(
    @"Data Source=AHMEDMEKY\SQLEXPRESS;Initial Catalog=project;Integrated Security=True;TrustServerCertificate=True");

            string query = "SELECT * FROM Customers";

            SqlDataAdapter adapter = new SqlDataAdapter(query, con);
            DataTable table = new DataTable();

            adapter.Fill(table);

            dgvCustomers.DataSource = table;
        }
    }
}
