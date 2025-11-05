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
    public partial class Cashier_Attendence : Form
    {
        private Timer timer1;
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private string currentUsername;
        public Cashier_Attendence(string username)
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

        private void Cashier_Attendence_Load(object sender, EventArgs e)
        {
            LoadMyAttendance();
        }
        private void LoadMyAttendance()
        {
            

            string query = "SELECT Username, Date, Status, Role FROM Attendence_Table WHERE Username = '" + currentUsername + "'";

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand plus = new SqlCommand(query, con);
            SqlDataAdapter adapter = new SqlDataAdapter(plus);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string username = txtUsername.Text.Trim();
                string role = txtRole.Text.Trim();
                string date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                string status = checkBoxPresent.Checked ? "Present" : "";

                string query = "INSERT INTO Attendence_Table (Username, Date, Status, Role) VALUES ('"
                    + username + "', '"
                    + date + "', '"
                    + status + "', '"
                    + role + "')";

                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                SqlCommand plus = new SqlCommand(query, con);
                plus.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Attendance submitted successfully!");
                LoadMyAttendance();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting attendance:\n" + ex.Message);
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Dahbbutton_Click(object sender, EventArgs e)
        {
            Cashier_Dashboard cashier_Dashboard = new Cashier_Dashboard(currentUsername);
        }

        private void SlHistory_Click(object sender, EventArgs e)
        {
            Sales_History sales_History = new Sales_History(currentUsername);
            sales_History.ShowDialog();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cashier_Stock_Details cashier_Stock_Details = new Cashier_Stock_Details(currentUsername);
            cashier_Stock_Details.ShowDialog();
            this.Close ();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void FeedBack_Click(object sender, EventArgs e)
        {
            CashierFeedback cashierFeedback = new CashierFeedback(currentUsername);
            cashierFeedback.ShowDialog();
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
            this .Close();
        }

        private void LogOut_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Close();
        }
    }
}
