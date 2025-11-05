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
    public partial class Inventory_Stuff_Request_Product : Form
    {
        private string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";

        private Timer timer1;
        private string currentUsername;
        public Inventory_Stuff_Request_Product(string username)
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

        private void Inventory_Stuff_Request_Product_Load(object sender, EventArgs e)
        {
            LoadAllProducts();
            LoadRequestedProducts();
            ClearInputs();

        }
        private void LoadRequestedProducts()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM Request_Product_Table";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvRequestedProducts.AutoGenerateColumns = true;
                dgvRequestedProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requested products: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void LoadAllProducts()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM Products_Table";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dgvProducts.AutoGenerateColumns = true;
                dgvProducts.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ClearInputs()
        {
            txtSearchProduct.Text = "";
            comboBoxSearchCategory.SelectedIndex = -1;
        }

        private void ClearRequestForm()
        {
            txtRequestProductName.Text = "";
            cmbRequestCategory.SelectedIndex = -1;
            txtRequestQuantity.Text = "";
            txtRequestPrice.Text = "";
            txtRequestedBy.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (txtRequestProductName.Text == "" || cmbRequestCategory.Text == "" || txtRequestQuantity.Text == "" || txtRequestPrice.Text == "" || txtRequestedBy.Text == "")
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                string query = "INSERT INTO Request_Product_Table (Product_Name, Category, Quantity, Price, Requested_By) " +
                               "VALUES ('" + txtRequestProductName.Text + "', '" + cmbRequestCategory.Text + "', '" +
                               txtRequestQuantity.Text + "', '" + txtRequestPrice.Text + "', '" + txtRequestedBy.Text + "')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Product request submitted successfully.");
                LoadRequestedProducts();
                ClearRequestForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Submit error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllProducts();
            ClearInputs();
            LoadRequestedProducts();
            ClearRequestForm();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {

            string productName = txtSearchProduct.Text.Trim();
            string category = comboBoxSearchCategory.Text.Trim();

            if (productName == "" && category == "")
            {
                MessageBox.Show("Please enter Product Name or select Category to search.");
                return;
            }

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "";

                if (productName != "" && category != "")
                {
                    query = "SELECT * FROM Products_Table WHERE Product_Name LIKE '" + productName + "%' AND Category = '" + category + "'";
                }
                else if (productName != "")
                {
                    query = "SELECT * FROM Products_Table WHERE Product_Name LIKE '" + productName + "%'";
                }
                else if (category != "")
                {
                    query = "SELECT * FROM Products_Table WHERE Category = '" + category + "'";
                }

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvProducts.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No matching products found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void dgvProducts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            try
            {
                if (dgvProducts.Rows[e.RowIndex].Cells["Quantity"].Value != null)
                {
                    int quantity = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells["Quantity"].Value);
                    if (quantity < 10)
                        dgvProducts.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
                    else
                        dgvProducts.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
            catch { }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

                   
                    txtRequestProductName.Text = row.Cells["Product_Name"].Value.ToString();
                    cmbRequestCategory.Text = row.Cells["Category"].Value.ToString();
                    txtRequestQuantity.Text = row.Cells["Quantity"].Value.ToString();
                    txtRequestPrice.Text = row.Cells["Price"].Value.ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading selected product info: " + ex.Message);
                }
            }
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

        private void dgvRequestedProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
