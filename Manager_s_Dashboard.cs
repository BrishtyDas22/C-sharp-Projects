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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace GrocyDeskFinal
{
    public partial class manager_report_check : Form
    {
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private string currentUsername;
        private Timer timer1;
        public manager_report_check(String username)
        {
            InitializeComponent();
            loadgridview();
            currentUsername = username;
            StartClock();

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
        private void LoadCheckHistory()
        {
            try
            {
                string connStr = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connStr);
                conn.Open();

                string query = "SELECT * FROM Product_Check_History ORDER BY Checked_Date DESC";
                SqlDataAdapter adp = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adp.Fill(dt);

                dgvCheckHistory.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading check history: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string productName = txtSearchProduct.Text.Trim();
            string category = cmbSearchCategory.Text.Trim();

            if (productName == "" && category == "")
            {
                MessageBox.Show("Please enter a product name or select a category.");
                return;
            }

            try
            {
                string connStr = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connStr);
                conn.Open();

                string query = "";

                if (productName != "" && category != "")
                {
                    query = "SELECT * FROM Product_Check_History WHERE Product_Name LIKE '" + productName + "%' AND Category = '" + category + "'";
                }
                else if (productName != "")
                {
                    query = "SELECT * FROM Product_Check_History WHERE Product_Name LIKE '" + productName + "%'";
                }
                else if (category != "")
                {
                    query = "SELECT * FROM Product_Check_History WHERE Category = '" + category + "'";
                }

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvCheckHistory.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No matching records found.");
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Find error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

            LoadCheckHistory();
            txtSearchProduct.Text = "";
            cmbSearchCategory.SelectedIndex = -1;
        }

        private void manager_report_check_Load(object sender, EventArgs e)
        {
            LoadCheckHistory();
            cmbSearchCategory.SelectedIndex = -1;
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            this.Hide();
            Manager_Profile profile = new Manager_Profile(currentUsername);
            profile.Show();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            
        }
        private void loadgridview()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM Sales_Histroy ORDER BY Date DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridViewSales.DataSource = dt;
                dataGridViewSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            finally
            {
                conn.Close();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            DateTime selectedDate = dateTimePicker1.Value.Date;

            string query = "SELECT * FROM Sales_Histroy WHERE CAST(Date AS DATE) = '" + selectedDate.ToString("yyyy-MM-dd") + "' ORDER BY Date DESC";

            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dataGridViewSales.DataSource = dt;
            dataGridViewSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadgridview();
        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Manager_Product_Info manager_Product_Info = new Manager_Product_Info(currentUsername);
            manager_Product_Info.Show();
            this.Hide();

        }

        private void btnemployeeattentence_Click(object sender, EventArgs e)
        {
            Manager__Attendence manager__Attendence = new Manager__Attendence(currentUsername);
            manager__Attendence.Show();
            this.Hide();
        }

        private void btnemployeefeedback_Click(object sender, EventArgs e)
        {
            Manager_Employee_Feedback manager_Employee_Feedback = new Manager_Employee_Feedback(currentUsername);
            manager_Employee_Feedback.Show();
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
    }
}
