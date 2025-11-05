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
    public partial class Inventory_Stuff_Attendence : Form
    {
        private Timer timer1;
        private string currentUsername;
        public Inventory_Stuff_Attendence(string username)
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
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private void Inventory_Stuff_Attendence_Load(object sender, EventArgs e)
        {

        }
        private void LoadMyAttendance()
        {
            string username = txtUsername.Text.Trim();

            string query = "SELECT Username, Date, Status, Role FROM Attendence_Table WHERE Username = '" + username + "'";

            SqlConnection con = new SqlConnection(connectionString);
            con.Open();

            SqlCommand plus = new SqlCommand(query, con);
            SqlDataAdapter adapter = new SqlDataAdapter(plus);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dataGridView1.DataSource = dt;

            con.Close();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
        

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Request_Product inventory_Stuff_Request_Product = new Inventory_Stuff_Request_Product(currentUsername);
            inventory_Stuff_Request_Product.Show();
            this.Hide();
        }

        private void btnemployeeinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Stock_Details inventory_Stuff_Stock_Details = new Inventory_Stuff_Stock_Details(currentUsername);
            inventory_Stuff_Stock_Details.Show();
            this.Hide();
        }

        private void FeedBack_Click(object sender, EventArgs e)
        {
            InventoryDtuffProductFeedBack inventoryDtuffProductFeedBack = new InventoryDtuffProductFeedBack(currentUsername);
            inventoryDtuffProductFeedBack.Show();
            this.Hide();
        }

        private void btnemployeefeedback_Click(object sender, EventArgs e)
        {
            InventorystuffFeedback inventorystuffFeedback = new InventorystuffFeedback(currentUsername);
            inventorystuffFeedback.Show();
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

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Profile inventory_Stuff_Profile = new Inventory_Stuff_Profile(currentUsername);
            inventory_Stuff_Profile.Show();
            this.Hide();
        }
    }
}
