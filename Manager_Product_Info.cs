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
    public partial class Manager_Product_Info : Form
    {
        private string searchedProductName = "";
        private string searchedCategory = "";
        private Timer timer1;
        private string currentUsername;
        public Manager_Product_Info(string username)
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
        private void Manager_Product_Info_Load(object sender, EventArgs e)
        {
            ShowProducts();
            LoadRequestedProducts();


        }

        private void ShowProducts()
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "SELECT * FROM Products_Table";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                dgvProducts.DataSource = ds.Tables[0];

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtProdName.Text = "";
            cmbCategoryEntry.SelectedIndex = -1;
            txtQuantity.Text = "";
            txtPrice.Text = "";
            txtProductName.Text = "";
            comboBox_Category.SelectedIndex = -1;
            searchedProductName = "";
            searchedCategory = "";
            dtpdate.Value = DateTime.Today;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            ShowProducts();
            ClearFields();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtProdName.Text == "" || cmbCategoryEntry.Text == "" || txtQuantity.Text == "" || txtPrice.Text == "")
                {
                    MessageBox.Show("All fields are required.");
                    return;
                }

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "INSERT INTO Products_Table (Product_Name, Category, Quantity, Price, Date) VALUES ('"
                    + txtProdName.Text + "', '"
                    + cmbCategoryEntry.Text + "', '"
                    + txtQuantity.Text + "', '"
                    + txtPrice.Text + "', '"
                    + dtpdate.Value.ToString("yyyy-MM-dd") + "')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                conn.Close();
                ShowProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (searchedProductName == "")
                {
                    MessageBox.Show("Please select a product first.");
                    return;
                }

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "UPDATE Products_Table SET Product_Name='" + txtProdName.Text
                    + "', Category='" + cmbCategoryEntry.Text
                    + "', Quantity='" + txtQuantity.Text
                    + "', Price='" + txtPrice.Text
                    + "', Date='" + dtpdate.Value.ToString("yyyy-MM-dd")
                    + "' WHERE Product_Name='" + searchedProductName + "'";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                conn.Close();
                ShowProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update error: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (searchedProductName == "")
                {
                    MessageBox.Show("Please select a product first.");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure to delete this product?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "DELETE FROM Products_Table WHERE Product_Name='" + searchedProductName + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                conn.Close();
                ShowProducts();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                
                string query = "SELECT * FROM Products_Table WHERE Quantity < 10";
                SqlDataAdapter adp = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                adp.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    dgvProducts.DataSource = ds.Tables[0];
                }
                else
                {
                    MessageBox.Show("No low stock products.");
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Low stock alert error: " + ex.Message);
            }
        }
        private void dgvRequestedProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
          
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtProdName.Text = row.Cells[1].Value.ToString();
                cmbCategoryEntry.Text = row.Cells[2].Value.ToString();
                txtQuantity.Text = row.Cells[3].Value.ToString();
                txtPrice.Text = row.Cells[4].Value.ToString();
                dtpdate.Value = Convert.ToDateTime(row.Cells[5].Value);

                searchedProductName = row.Cells[1].Value.ToString();
                searchedCategory = row.Cells[2].Value.ToString();
            }
        }
        private void LoadRequestedProducts(string filter = "")
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "";
                if (filter == "")
                {
                    query = "SELECT * FROM Request_Product_Table";
                }
                else
                {
                    query = "SELECT * FROM Request_Product_Table WHERE Product_Name LIKE '" + filter + "%'";
                }

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                dgvRequestedProducts.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requested products: " + ex.Message);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string productName = txtProductName.Text.Trim();
                string category = comboBox_Category.Text.Trim();

                bool hasProductName = productName != "";
                bool hasCategory = category != "";

                if (!hasProductName && !hasCategory)
                {
                    MessageBox.Show("Please enter Product Name or select Category to search.");
                    conn.Close();
                    return;
                }

                string query = "";
                if (hasProductName && hasCategory)
                {
                    query = "SELECT * FROM Products_Table WHERE Product_Name LIKE '" + productName + "%' AND Category='" + category + "'";
                }
                else if (hasProductName)
                {
                    query = "SELECT * FROM Products_Table WHERE Product_Name LIKE '" + productName + "%'";
                }
                else if (hasCategory)
                {
                    query = "SELECT * FROM Products_Table WHERE Category='" + category + "'";
                }

                SqlDataAdapter adp = new SqlDataAdapter(query, conn);
                DataSet ds = new DataSet();
                adp.Fill(ds);

                dgvProducts.DataSource = ds.Tables[0];

                if (ds.Tables[0].Rows.Count > 0)
                {
                    DataRow row = ds.Tables[0].Rows[0];
                    txtProdName.Text = row[1].ToString();              
                    cmbCategoryEntry.Text = row[2].ToString();   
                    txtQuantity.Text = row[3].ToString();              
                    txtPrice.Text = row[4].ToString();
                    dtpdate.Value = Convert.ToDateTime(row[5]);
                    
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        private void dgvProducts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            int quantity = Convert.ToInt32(dgvProducts.Rows[e.RowIndex].Cells[3].Value);
            if (quantity < 10)
            {
                dgvProducts.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.Red;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvRequestedProducts.CurrentRow != null)
            {
                DataGridViewRow row = dgvRequestedProducts.CurrentRow;
                string productName = row.Cells["Product_Name"].Value.ToString();
                string category = row.Cells["Category"].Value.ToString();
                int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                string requestId = row.Cells["Request_ID"].Value.ToString();

                try
                {
                    string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                    SqlConnection conn = new SqlConnection(connectionString);
                    conn.Open();

                    string insertQuery = "INSERT INTO Products_Table (Product_Name, Category, Quantity, Price, Date) VALUES ('"
                        + productName + "', '"
                        + category + "', '"
                        + quantity + "', '"
                        + price + "', '"
                        + DateTime.Today.ToString("yyyy-MM-dd") + "')";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.ExecuteNonQuery();

                    string deleteQuery = "DELETE FROM Request_Product_Table WHERE Request_ID = '" + requestId + "'";
                    SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                    deleteCmd.ExecuteNonQuery();

                    conn.Close();
                    MessageBox.Show("Product approved and added to stock.");
                    LoadRequestedProducts();
                    ShowProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during approval: " + ex.Message);
                }
            }

        }

        private void btnRejectRequest_Click(object sender, EventArgs e)
        {
            if (dgvRequestedProducts.CurrentRow != null)
            {
                string requestId = dgvRequestedProducts.CurrentRow.Cells["Request_ID"].Value.ToString();

                DialogResult result = MessageBox.Show("Reject this product request?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    try
                    {
                        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                        SqlConnection conn = new SqlConnection(connectionString);
                        conn.Open();

                        string deleteQuery = "DELETE FROM Request_Product_Table WHERE Request_ID = '" + requestId + "'";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                        deleteCmd.ExecuteNonQuery();

                        conn.Close();
                        MessageBox.Show("Request rejected and removed.");
                        LoadRequestedProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error rejecting request: " + ex.Message);
                    }
                }
            }

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string searchText = txtFindRequest.Text.Trim();
            LoadRequestedProducts(searchText);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtFindRequest.Clear();
            LoadRequestedProducts();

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

        private void Dahbbutton_Click(object sender, EventArgs e)
        {
            manager_report_check manager_Report_Check = new manager_report_check(currentUsername);
            manager_Report_Check.Show();
            this.Hide();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            Manager_Profile manager_Profile = new Manager_Profile(currentUsername); 
            manager_Profile.Show();
            this.Hide();
        }
    }
}



