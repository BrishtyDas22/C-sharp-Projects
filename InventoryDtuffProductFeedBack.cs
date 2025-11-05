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
    public partial class InventoryDtuffProductFeedBack : Form
    {
        private Timer timer1;
        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private string currentUsername;
        public InventoryDtuffProductFeedBack(string username)
        {
            InitializeComponent();
            LoadExpiryFeedback();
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

        private void btnexpiryed_Click(object sender, EventArgs e)
        {
            string type = "";
            if (ckbExpired.Checked) type = "Expired";
            else if (ckbBroken.Checked) type = "Broken";
            else if (ckbLost.Checked) type = "Lost";
            else if (ckbStolen.Checked) type = "Stolen";

            // Build SQL insert query
            string query = "INSERT INTO InventoryStuffProductFeedback (Username, Product_Name, Type, Today_Date, Expired_Date, Quantity) " +
                           "VALUES ('" + usernametxt.Text + "', '" + productnametxt.Text + "', '" + type + "', '" +
                           todaydatepiker.Value.ToString("yyyy-MM-dd") + "', '" +
                           expireddate.Value.ToString("yyyy-MM-dd") + "', '" + quentity.Text + "')";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Feedback submitted successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
                finally
                {
                    conn.Close();
                }
            }

            ClearFields();
            LoadExpiryFeedback();
        }
        private void ClearFields()
        {
            usernametxt.Clear();
            productnametxt.Clear();
            quentity.Clear();
            todaydatepiker.Value = DateTime.Now;
            expireddate.Value = DateTime.Now;
            ckbExpired.Checked = false;
            ckbBroken.Checked = false;
            ckbLost.Checked = false;
            ckbStolen.Checked = false;
        }
        private void LoadExpiryFeedback()
        {
            string query = "SELECT * FROM InventoryStuffProductFeedback";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                expiryedgridview.DataSource = dt;
            }
        }

        private void btnnotice_Click(object sender, EventArgs e)
        {
            InventoryStuffNotice notice = new InventoryStuffNotice(currentUsername);
            notice.Show();
            notice.Close();
        }

        private void btnemployeefeedback_Click(object sender, EventArgs e)
        {

        }

        private void btnemployeeattentence_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Attendence inventory_Stuff_Attendence = new Inventory_Stuff_Attendence(currentUsername);
            inventory_Stuff_Attendence.Show();  
            this.Close();
        }

        private void btnemployeeinfo_Click(object sender, EventArgs e)
        {

        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Request_Product inventory_Stuff_Request_Product = new Inventory_Stuff_Request_Product(currentUsername);
            inventory_Stuff_Request_Product.Show();
            this.Close();
        }

        private void FeedBack_Click(object sender, EventArgs e)
        {

        }

        private void btnemployeeinfo_Click_1(object sender, EventArgs e)
        {
            Inventory_Stuff_Stock_Details inventory_Stuff_Stock_Details = new Inventory_Stuff_Stock_Details(currentUsername);
            inventory_Stuff_Stock_Details.Show();
            this.Close();

        }

        private void Dahbbutton_Click(object sender, EventArgs e)
        {

        }

        private void btnemployeefeedback_Click_1(object sender, EventArgs e)
        {
            InventorystuffFeedback inventorystuffFeedback = new InventorystuffFeedback(currentUsername);
            inventorystuffFeedback.Show();
            this.Close();
        }

        private void btnemployeeattentence_Click_1(object sender, EventArgs e)
        {
            Inventory_Stuff_Attendence inventory_Stuff_Attendence = new Inventory_Stuff_Attendence(currentUsername);
            inventory_Stuff_Attendence.Show();
            this.Close();
        }

        private void btnnotice_Click_1(object sender, EventArgs e)
        {
            InventoryStuffNotice inventoryStuffNotice = new InventoryStuffNotice(currentUsername);
            inventoryStuffNotice.Show();
            this.Close();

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
