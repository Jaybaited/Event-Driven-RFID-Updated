using RFIDAttendanceSystem.database;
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

namespace RFIDAttendanceSystem.dashboard
{
    public partial class AddUser : Form
    {
        private static DatabaseConnector connector = new DatabaseConnector();
        public string connectionString = connector.GetConnection();
        public AddUser()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoadDataIntoDataGridView()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT * FROM Student"; 
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void AddUser_Load(object sender, EventArgs e)
        {
            LoadDataIntoDataGridView();
        }

        public void SaveRecord()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString)) 
                using (SqlCommand command = new SqlCommand("SaveRecords", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@student_id", txtUserId.Text);
                    command.Parameters.AddWithValue("@first_name", txtFName.Text);
                    command.Parameters.AddWithValue("@middle_name", txtMName.Text);
                    command.Parameters.AddWithValue("@last_name", txtLName.Text);
                    command.Parameters.AddWithValue("@gender", txtGender.Text);
                    command.Parameters.AddWithValue("@program", txtProgram.Text);
                    command.Parameters.AddWithValue("@age", txtAge.Text);

                    connection.Open();
                    command.ExecuteNonQuery();
                    connection.Close();

                    MessageBox.Show("Succesfully inserted records");
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        private void btnEnter_Click(object sender, EventArgs e)
        {
            SaveRecord();
            LoadDataIntoDataGridView();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LoadDataIntoDataGridView();
        }
    }
}
