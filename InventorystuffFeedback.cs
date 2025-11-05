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
    public partial class InventorystuffFeedback : Form
    {
        private Timer timer1;
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private string currentUsername;
        public InventorystuffFeedback(string username)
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
            string role = "Inventory Staff";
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
        private void ClearFields()
        {
            txtusername.Text = "";
            Feedback.Text = "";
                   }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {

        }

        private void btnemployeeinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Stock_Details inventory_Stuff_Stock_Details = new Inventory_Stuff_Stock_Details(currentUsername);
            inventory_Stuff_Stock_Details.Show();
            this.Hide();

        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Request_Product inventory_Stuff_Request_Product = new Inventory_Stuff_Request_Product(currentUsername);
            inventory_Stuff_Request_Product.Show();
            this.Hide();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            InventoryDtuffProductFeedBack inventoryDtuffProductFeedBack = new InventoryDtuffProductFeedBack(currentUsername);
            inventoryDtuffProductFeedBack.Show();
            this.Hide();
        }

        private void btnemployeeattentence_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Attendence inventory_Stuff_Attendence = new Inventory_Stuff_Attendence(currentUsername);
            inventory_Stuff_Attendence.Show();
            this.Hide();
        }

        private void btnnotice_Click(object sender, EventArgs e)
        {
            InventoryStuffNotice inventoryStuffNotice = new InventoryStuffNotice(currentUsername);
            inventoryStuffNotice.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnmyprofile_Click_1(object sender, EventArgs e)
        {
            Inventory_Stuff_Profile inventory_Stuff_Profile  = new Inventory_Stuff_Profile(currentUsername);
            inventory_Stuff_Profile.Show();
            this.Hide();
        }
    }
}
