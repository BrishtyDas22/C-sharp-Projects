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

namespace GrocyDeskFinal
{
    public partial class Manager__Attendence : Form
    {
        private Timer timer1;
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private string currentUsername;
        public Manager__Attendence(string username)
        {
            InitializeComponent();
            StartClock();
            currentUsername = username;
        }
        private void StartClock()
        {
            timer1 = new Timer();
            timer1.Interval = 1000;
            timer1.Tick += Timer1_Tick;
            timer1.Start();
        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            lbltime.Text = DateTime.Now.ToString("hh:mm:ss tt");
        }
        private void LoadAttendanceCounts()
        {
            int cashierCount = 0;
            int staffCount = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string cashierQuery = "SELECT COUNT(*) FROM Attendence_Table WHERE Role = 'Cashier' AND Status = 'Present'";
                using (SqlCommand cmdCashier = new SqlCommand(cashierQuery, conn))
                {
                    using (SqlDataReader reader = cmdCashier.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            cashierCount = reader.GetInt32(0);
                        }
                    }
                }

               
                string staffQuery = "SELECT COUNT(*) FROM Attendence_Table WHERE Role = 'Inventory Stuff' AND Status = 'Present'";
                using (SqlCommand cmdStaff = new SqlCommand(staffQuery, conn))
                {
                    using (SqlDataReader reader = cmdStaff.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            staffCount = reader.GetInt32(0);
                        }
                    }
                }
            }

            
            labelCashier.Text = $"Total Cashier Attend [{cashierCount}]";
            labelStuff.Text = $"Total Stuff Attend [{staffCount}]";
        }

        private void Manager__Attendence_Load(object sender, EventArgs e)
        {
            LoadAttendanceCounts();
            LoadAllAttendanceData();
        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Manager_Product_Info manager_Product_Info = new Manager_Product_Info(currentUsername);
            manager_Product_Info.Show();
            this.Hide();
        }

        private void btnemployeefeedback_Click(object sender, EventArgs e)
        {
            Manager_Employee_Feedback manager__feed = new Manager_Employee_Feedback(currentUsername);
            manager__feed.Show();
            this.Hide();
        }

        private void btnnotice_Click(object sender, EventArgs e)
        {
            Manager_Notice manager_Notice = new Manager_Notice(currentUsername);
            manager_Notice.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void Dahbbutton_Click(object sender, EventArgs e)
        {
            manager_report_check manager_Report_Check = new manager_report_check(currentUsername);
            manager_Report_Check.Show();
            this.Hide();
        }

        private void btnemployeeinfo_Click(object sender, EventArgs e)
        {

        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            Manager_Profile manager_Profile = new Manager_Profile(currentUsername);
            manager_Profile.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            LoadAllAttendanceData();
        }
        private void LoadAllAttendanceData()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Attendence_Table";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string selectedDate = dateTimePicker1.Value.Date.ToString("yyyy-MM-dd");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                string query = "SELECT * FROM Attendence_Table WHERE 1=1";

                if (!string.IsNullOrEmpty(username))
                {
                    query += " AND Username = '" + username + "'";
                }

                if (!string.IsNullOrEmpty(selectedDate))
                {
                    query += " AND CAST(Date as date) = '" + selectedDate + "'";
                }

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void btnemployeeattentence_Click(object sender, EventArgs e)
        {

        }
    }
}
