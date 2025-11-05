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
    public partial class Cashier_Stock_Details : Form
    {
        private string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private Timer timer1;
        private string currentUsername;

        public Cashier_Stock_Details(string username)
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




        private void Cashier_Stock_Details_Load(object sender, EventArgs e)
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void cmbCategoryEntry_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpdate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblProductName_Click(object sender, EventArgs e)
        {

        }

        private void lbl_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtProdName_TextChanged(object sender, EventArgs e)
        {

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

        private void btnLowStock_Click(object sender, EventArgs e)
        {

            SqlConnection conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();
                string query = "SELECT * FROM Products_Table WHERE Quantity < 10";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    dgvProducts.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("No low stock products found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Low stock alert error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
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

        private void txtProductName_TextChanged(object sender, EventArgs e)
        {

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

        private void dgvRequestedProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
       
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRequestedProducts.Rows[e.RowIndex];

                txtRequestProductName.Text = row.Cells[1].Value.ToString(); 
                cmbRequestCategory.Text = row.Cells[2].Value.ToString();   
                txtRequestQuantity.Text = row.Cells[3].Value.ToString();   
                txtRequestPrice.Text = row.Cells[4].Value.ToString();      
                txtRequestedBy.Text = row.Cells[5].Value.ToString();        
            }
        }

        private void SlHistory_Click(object sender, EventArgs e)
        {
            Sales_History sales_History = new Sales_History(currentUsername);
            sales_History.Show();
            this.Hide();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cashier_Attendence cashier_Attendence = new Cashier_Attendence(currentUsername);
            cashier_Attendence.Show();
            this.Hide();
        }

        private void FeedBack_Click(object sender, EventArgs e)
        {
            CashierFeedback feedback = new CashierFeedback(currentUsername);   
            feedback.Show();
            this.Hide();
        }

        private void NoticeBoard_Click(object sender, EventArgs e)
        {
            CashierNotice board = new CashierNotice(currentUsername);
            board.Show();
            this.Hide();
        }

        private void LogOut_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void Dahbbutton_Click(object sender, EventArgs e)
        {
            Cashier_Dashboard cashier_Dashboard = new Cashier_Dashboard(currentUsername);
            cashier_Dashboard.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            Cashier_Profile cashier_Profile = new Cashier_Profile(currentUsername);
            cashier_Profile.Show();
            this.Hide();
        }
    }
}
    

