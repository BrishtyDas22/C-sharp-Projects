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
    public partial class InventoryStuffNotice : Form
    {
        private string searchedTitle = "";
        private Timer timer1;
        private string currentUsername;
        public InventoryStuffNotice(string username)
        {
            InitializeComponent();
            StartClock();
            currentUsername = username;
        }

        private void InventoryStuffNotice_Load(object sender, EventArgs e)
        {
            show();
            clear();
            ShowNotificationCount();
           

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
        private void show()
        {

            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "SELECT * FROM Notices";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds);

                dgvNotices.AutoGenerateColumns = true;
                dgvNotices.DataSource = ds.Tables[0];

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading notices: " + ex.Message);
            }


        }

        private void clear()
        {
            txtTitle.Text = "";
            rtbMessage.Text = "";
            txtPostedBy.Text = "";
            dtpDatePosted.Value = DateTime.Now;
            txtSearch.Text = "";
            searchedTitle = "";
        }


        private void ShowNotificationCount()
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = @"SELECT COUNT(*) FROM Notices WHERE DatePosted >= DATEADD(DAY, -3, GETDATE())";
                SqlDataAdapter adp = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                adp.Fill(ds);

                int count = 0;
                if (ds.Tables[0].Rows.Count > 0)
                {
                    count = Convert.ToInt32(ds.Tables[0].Rows[0][0]);
                }

                lblNotification.Text = " New Notices: [" + count + "]";

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting notices: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNotices.Rows[e.RowIndex];

                txtTitle.Text = row.Cells[1].Value.ToString();
                rtbMessage.Text = row.Cells[2].Value.ToString();
                txtPostedBy.Text = row.Cells[3].Value.ToString();
                dtpDatePosted.Value = Convert.ToDateTime(row.Cells[4].Value);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

            try
            {
                if (txtSearch.Text.Trim() == "")
                {
                    MessageBox.Show("Type Title to search first!");
                    return;
                }

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string q = "SELECT NoticeID, Title, Message, PostedBy, DatePosted FROM Notices WHERE Title LIKE '" + txtSearch.Text.Trim() + "%'";

                SqlDataAdapter adp = new SqlDataAdapter(q, conn);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                DataTable dt = ds.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    searchedTitle = row[1].ToString();

                    dgvNotices.DataSource = dt;

                    txtTitle.Text = row[1].ToString();
                    rtbMessage.Text = row[2].ToString();
                    txtPostedBy.Text = row[3].ToString();
                    dtpDatePosted.Value = Convert.ToDateTime(row[4]);
                }
                else
                {
                    MessageBox.Show("No notices found with that Title!");
                    searchedTitle = "";
                    clear();
                    dgvNotices.DataSource = null;
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            clear();
            show();
            ShowNotificationCount();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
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

        private void button2_Click(object sender, EventArgs e)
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

        private void btnemployeefeedback_Click(object sender, EventArgs e)
        {
            InventorystuffFeedback inventoryStuffFeedback = new InventorystuffFeedback(currentUsername);
            inventoryStuffFeedback.Show();
            this.Hide();
        }

        private void btnnotice_Click(object sender, EventArgs e)
        {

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
