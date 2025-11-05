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
    public partial class Admin_s_Dashboard : Form
    {
        private Timer timer1;

        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private string currentUsername;
        public Admin_s_Dashboard(string username)
        {
            InitializeComponent();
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
        private void LoadDashboardCounts()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            string empQuery = "SELECT COUNT(*) AS TotalEmp FROM Registration_Table WHERE Role IN ('Employee', 'Cashier', 'Inventory Stuff', 'Manager')";
            SqlCommand empCmd = new SqlCommand(empQuery, conn);
            SqlDataReader empReader = empCmd.ExecuteReader();
            int totalEmp = 0;
            if (empReader.Read())
            {
                totalEmp = Convert.ToInt32(empReader["TotalEmp"]);
            }
            empReader.Close();
            labelEmployee.Text = "Total Employee [" + totalEmp + "]";

         
            string salesQuery = "SELECT COUNT(*) AS TotalSales FROM Sales_Histroy";
            SqlCommand salesCmd = new SqlCommand(salesQuery, conn);
            SqlDataReader salesReader = salesCmd.ExecuteReader();
            int totalSales = 0;
            if (salesReader.Read())
            {
                totalSales = Convert.ToInt32(salesReader["TotalSales"]);
            }
            salesReader.Close();
            labelSales.Text = "Total Sales [" + totalSales + "]";

           
            string incomeQuery = "SELECT SUM(Total) AS TotalIncome FROM Sales_Histroy";
            SqlCommand incomeCmd = new SqlCommand(incomeQuery, conn);
            SqlDataReader incomeReader = incomeCmd.ExecuteReader();
            decimal totalIncome = 0;
            if (incomeReader.Read() && incomeReader["TotalIncome"] != DBNull.Value)
            {
                totalIncome = Convert.ToDecimal(incomeReader["TotalIncome"]);
            }
            incomeReader.Close();
            labelIncome.Text = "Total Income [" + totalIncome.ToString("0.00") + " TK]";

            conn.Close();
        }


        private void Admin_s_Dashboard_Load(object sender, EventArgs e)
        {
            LoadAllSalesHistory();
            LoadDashboardCounts(); 
        }
        private void LoadAllSalesHistory()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT * FROM Sales_Histroy ORDER BY Date DESC";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridViewSales.DataSource = dt;
        }

        private void btnmanagerinfo_Click(object sender, EventArgs e)
        {
            Employee_Details ed = new Employee_Details(currentUsername);
            ed.Show();
            this.Hide();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            
            this.Hide();
            Admin_Profile adminprofile = new Admin_Profile(currentUsername);
            adminprofile.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnstocklevel_Click(object sender, EventArgs e)
        {
           Stock_Details stock_Details = new Stock_Details(currentUsername);
            stock_Details.Show();
            this.Hide();
        }

        private void btnnoticeboard_Click(object sender, EventArgs e)
        {
            Admin_Notice board = new Admin_Notice(currentUsername);
            board.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin_Schedule admin_Schedule = new Admin_Schedule(currentUsername);
            admin_Schedule.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DateTime selectedDate = dateTimePickerSearch.Value.Date;
            string formattedDate = selectedDate.ToString("yyyy-MM-dd");

            string query = "SELECT * FROM Sales_Histroy WHERE Date = '" + formattedDate + "' ORDER BY Date DESC";
            SqlConnection conn = new SqlConnection(connectionString);
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridViewSales.DataSource = dt;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LoadAllSalesHistory();
        }

        private void dataGridViewSales_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
