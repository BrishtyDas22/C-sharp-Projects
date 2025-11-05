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
    public partial class Stock_Details : Form
    {
        private string searchedProductName = "";
        private string searchedCategory = "";
        private Timer timer1;
        private string currentUsername;
        public Stock_Details(string username)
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

        private void show()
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

                dgvProducts.AutoGenerateColumns = true;
                dgvProducts.DataSource = ds.Tables[0];

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message);
            }
        }

        private void clear()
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

        private void label2_Click(object sender, EventArgs e)
        {

        }






        private void cmbCatagory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            Admin_s_Dashboard admin_S_Dashboard = new Admin_s_Dashboard(currentUsername);
            admin_S_Dashboard.Show();
            this.Hide();
        }

        private void Stock_Details_Load(object sender, EventArgs e)
        {
         show();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            show();
            clear();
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

                string q = "INSERT INTO Products_Table (Product_Name, Category, Quantity, Price, Date) VALUES ('"
              + txtProdName.Text + "', '"
              + cmbCategoryEntry.Text + "', '"
              + txtQuantity.Text + "', '"
              + txtPrice.Text + "', '"
              + dtpdate.Value.ToString("yyyy-MM-dd") + "')";


                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.ExecuteNonQuery();

                conn.Close();

                show();
                clear();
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

                string q = "UPDATE Products_Table SET Product_Name='" + txtProdName.Text
             + "', Category='" + cmbCategoryEntry.Text
             + "', Quantity='" + txtQuantity.Text
             + "', Price='" + txtPrice.Text
             + "', Date='" + dtpdate.Value.ToString("yyyy-MM-dd")
             + "' WHERE Product_Name='" + searchedProductName + "'";



                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.ExecuteNonQuery();

                conn.Close();

                show();
                clear();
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

                string q = "DELETE FROM Products_Table WHERE Product_Name='" + searchedProductName + "'";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.ExecuteNonQuery();

                conn.Close();

                show();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Delete error: " + ex.Message);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {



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
        private void dgvProducts_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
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

        private void btnFind_Click_1(object sender, EventArgs e)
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

        private void dgvProducts_RowPrePaint_1(object sender, DataGridViewRowPrePaintEventArgs e)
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

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEmployeeDetails_Click(object sender, EventArgs e)
        {
            Employee_Details emp = new Employee_Details(currentUsername);
            emp.Show();
            this.Hide();
        }

        private void btnnoticeboard_Click(object sender, EventArgs e)
        {
            Admin_Notice admin_Notice = new Admin_Notice(currentUsername);
            admin_Notice.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin_Schedule admin_Schedule = new Admin_Schedule(currentUsername);
            admin_Schedule.Show();
            this.Hide();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin_Profile adminprofile = new Admin_Profile(currentUsername);
            adminprofile.Show();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}


