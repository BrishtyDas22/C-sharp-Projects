using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace GrocyDeskFinal
{
    public partial class Inventory_Stuff_Stock_Details : Form
    {
        private string currentUsername; 
        private Timer timer1;
        public Inventory_Stuff_Stock_Details(string username)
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

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            
          
        }
        private void LoadCheckHistory()
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "SELECT * FROM Product_Check_History ORDER BY Checked_Date DESC";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvCheckHistory.DataSource = dt;
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading check history: " + ex.Message);
            }
        }

        private void dgvProducts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {


        }
        private void LoadProducts()
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);

                conn.Open();

                string query = "SELECT * FROM Products_Table";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvProducts.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }

        }

        private void Inventory_Stuff_Stock_Details_Load(object sender, EventArgs e)
        {
            LoadProducts();           
            LoadCheckHistory();       
            dtpCheckedDate.Value = DateTime.Today;
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                try
                {
                    txtproductName.Text = row.Cells[1].Value.ToString();
                    cmbcategory.Text = row.Cells[2].Value.ToString();
                    txtquantity.Text = row.Cells[3].Value.ToString();
                    txtprice.Text = row.Cells[4].Value.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading selected product: " + ex.Message);
                }
            }
        }

        private void btnSubmitCheck_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product from the list.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCheckedBy.Text))
            {
                MessageBox.Show("Please enter the name of the checker.");
                return;
            }

            string productName = txtproductName.Text;
            string category = cmbcategory.Text;
            string quantity = txtquantity.Text;
            string price = txtprice.Text;
            string checkedBy = txtCheckedBy.Text;
            string checkedDate = dtpCheckedDate.Value.ToString("yyyy-MM-dd");

            try
            {
                string connStr = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connStr);
                conn.Open();

                string insertQuery = "INSERT INTO Product_Check_History (Product_Name, Category, Quantity, Price, Checked_By, Checked_Date) VALUES ('"
                    + productName + "', '"
                    + category + "', "
                    + quantity + ", "
                    + price + ", '"
                    + checkedBy + "', '"
                    + checkedDate + "')";

                SqlCommand cmd = new SqlCommand(insertQuery, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Check info submitted successfully.");
                txtCheckedBy.Clear();
                dtpCheckedDate.Value = DateTime.Today;
                LoadCheckHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error submitting the check info: " + ex.Message);
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Request_Product inventory_Stuff_Request_Product = new Inventory_Stuff_Request_Product(currentUsername);
            inventory_Stuff_Request_Product.Show();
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

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            this.Hide();
            Inventory_Stuff_Profile profile = new Inventory_Stuff_Profile(currentUsername); 
            profile.Show();
        }
    }
    }

