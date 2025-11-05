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
    public partial class CashierFeedback : Form
    {
        private Timer timer1;
        private string currentUsername;
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        public CashierFeedback(string username)
        {
            InitializeComponent();
            LoadEmployeeFeedback();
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
        private void ClearFields()
        {
            txtusername.Text = "";
            Feedback.Text = "";
            txtusername.Focus(); 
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
            string role = "Cashier";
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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void SlHistory_Click(object sender, EventArgs e)
        {
            Sales_History sales_History = new Sales_History(currentUsername);
            sales_History.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cashier_Stock_Details cashier_Stock_Details = new Cashier_Stock_Details(currentUsername);
            cashier_Stock_Details.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cashier_Attendence cashier_attendence = new Cashier_Attendence(currentUsername);
            cashier_attendence.Show();
            this.Hide();
        }

        private void NoticeBoard_Click(object sender, EventArgs e)
        {
            CashierNotice board = new CashierNotice(currentUsername);
            board.Show();
            this.Hide();
        }

        private void LogOut_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void Dahbbutton_Click(object sender, EventArgs e)
        {
            Cashier_Dashboard cashier_Dashboard = new Cashier_Dashboard(currentUsername);
            cashier_Dashboard.Show();
            this.Hide();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            Cashier_Profile cashier_Profile = new Cashier_Profile(currentUsername);
            cashier_Profile.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
    }
}
