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
    public partial class Sales_History : Form
    {
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private Timer timer1;
        private string currentUsername;
        public Sales_History(string username)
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

        private void Sales_History_Load(object sender, EventArgs e)
        {
           
        }


        private void Searchbutton_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePicker1.Value.Date;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Sales_Histroy 
                             WHERE CAST(Date AS DATE) = @selectedDate 
                             ORDER BY Date DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@selectedDate", selectedDate);

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewSales.DataSource = dt;
                dataGridViewSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void paybutton_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Sales_Histroy ORDER BY Date DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewSales.DataSource = dt;
                dataGridViewSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Dahbbutton_Click(object sender, EventArgs e)
        {
            Cashier_Dashboard cashier_Dashboard = new Cashier_Dashboard(currentUsername);
            cashier_Dashboard.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cashier_Stock_Details cashier_Stock = new Cashier_Stock_Details(currentUsername);
            cashier_Stock.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cashier_Attendence cashier_Attendence = new Cashier_Attendence(currentUsername);
            cashier_Attendence.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CashierFeedback  cashierFeedback = new CashierFeedback(currentUsername);
            cashierFeedback.Show();
            this.Close();
        }

        private void NoticeBoard_Click(object sender, EventArgs e)
        {
            CashierNotice cashierNotice = new CashierNotice(currentUsername);   
            cashierNotice.Show();
            this.Close();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            Cashier_Profile cashier_Profile = new Cashier_Profile(currentUsername);
            cashier_Profile.Show();
            this.Close();
        }

        private void LogOut_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}
