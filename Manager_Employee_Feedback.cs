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
    public partial class Manager_Employee_Feedback : Form
    {
        private Timer timer1;
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private string currentUsername;
        public Manager_Employee_Feedback(string username)
        {
            InitializeComponent();
            LoadEmployeeFeedback();
            StartClock();
            currentUsername = username;
            LoadAllData();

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
        private void ClearFields()
        {
            txtusername.Text = "";
            Feedback.Text = "";
            txtusername.Focus();
        }
        private void LoadAllData()
        {
            string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP (1000) [No], [Username], [Product_Name], [Type], [Today_Date], [Expired_Date], [Quantity] FROM InventoryStuffProductFeedback";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void LoadEmployeeFeedback()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM EmployeFeedback";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridviewemployefeedback.DataSource = dt;
            }
        }
        private void RefreshFeedbackGrid()
        {
            using (SqlConnection conn = new SqlConnection(@"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True"))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM EmployeFeedback", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gridviewemployefeedback.DataSource = dt;
            }
        }

        private void btnsent_Click(object sender, EventArgs e)
        {
            string role = "Manager";
            string username = txtusername.Text;
            string feedback = Feedback.Text;

            using (SqlConnection conn = new SqlConnection(@"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True"))
            {
                
                string query = "INSERT INTO EmployeFeedback (Role, Username, Feedback) VALUES ('" + role + "','" + username + "','" + feedback + "')";

                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.InsertCommand = new SqlCommand(query, conn);

                conn.Open();
                adapter.InsertCommand.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Feedback inserted successfully!");
                LoadEmployeeFeedback(); 
            }
            ClearFields();
            RefreshFeedbackGrid();
        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Manager_Product_Info manager_Product_Info = new Manager_Product_Info(currentUsername);
            manager_Product_Info.Show();
            this.Hide();
        }

        private void btnemployeeinfo_Click(object sender, EventArgs e)
        {

        }

        private void btnemployeefeedback_Click(object sender, EventArgs e)
        {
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

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            Manager_Profile manager_Profile = new Manager_Profile(currentUsername); 
            manager_Profile.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void SearchByDate(DateTime selectedDate)
        {
            string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT [No], [Username], [Product_Name], [Type], [Today_Date], [Expired_Date], [Quantity] FROM InventoryStuffProductFeedback WHERE CAST(Today_Date AS DATE) = @SelectedDate";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@SelectedDate", selectedDate.Date);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }
        private void btnemployeeattentence_Click(object sender, EventArgs e)
        {
            Manager__Attendence manager__Att = new Manager__Attendence(currentUsername); 
            manager__Att.Show();
            this.Hide();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value;
            SearchByDate(selectedDate);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }
    }
}
