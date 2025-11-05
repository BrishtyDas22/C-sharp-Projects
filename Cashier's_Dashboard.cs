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
    public partial class Cashier_Dashboard : Form
    {
        private Timer timer1;
        private string currentUsername;
        private decimal grandTotal = 0;
        public Cashier_Dashboard(String username)
        {
            InitializeComponent();
            currentUsername = username;
            connect();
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


        private void connect()
        {
            string connStr = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                string query = "SELECT * FROM Products_Table";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                DataTable dt = new DataTable();
                dt.Load(reader);
                dataGridView1.DataSource = dt;
            }
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void Cashier_Dashboard_Load(object sender, EventArgs e)
        {
            RefreshReceipt();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {

            this.Hide();
            Cashier_Profile profile = new Cashier_Profile(currentUsername);
            profile.Show();
        }

        private void Searchbutton_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT * FROM Products_Table WHERE Product_Name LIKE @name + '%'";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@name", textsearch.Text);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                dataGridView1.DataSource = dt;
                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    textPprice.Text = row["Price"].ToString();
                }
                else
                {
                    MessageBox.Show("No product found.");
                }
            }
        }

        private void textquantity_TextChanged(object sender, EventArgs e)
        {
            if (textquantity.Text.Length > 0 && decimal.TryParse(textPprice.Text, out decimal pricePerUnit) && int.TryParse(textquantity.Text, out int quantity))
            {
                decimal totalPrice = pricePerUnit * quantity;
                textprice.Text = totalPrice.ToString("F2");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textPprice.Text = row.Cells["Price"].Value.ToString();
                textsearch.Text = row.Cells["Product_Name"].Value.ToString();
                if (!string.IsNullOrWhiteSpace(textquantity.Text))
                {
                    textquantity_TextChanged(null, null);
                }
            }
        }

        private void Add_Click(object sender, EventArgs e)
        {
            string productName = textsearch.Text;
            int quantity = int.Parse(textquantity.Text);
            decimal price = decimal.Parse(textPprice.Text);
            decimal total = decimal.Parse(textprice.Text);

            string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string insertQuery = @"INSERT INTO Receipt_Table (Product_Name, Quantity, Price, Total, Date) 
                       VALUES (@pname, @qty, @price, @total, @date)";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction);
                    insertCmd.Parameters.AddWithValue("@pname", productName);
                    insertCmd.Parameters.AddWithValue("@qty", quantity);
                    insertCmd.Parameters.AddWithValue("@price", price);
                    insertCmd.Parameters.AddWithValue("@total", total);
                    insertCmd.Parameters.AddWithValue("@date", DateTime.Now);

                    insertCmd.ExecuteNonQuery();

                    string updateQuery = @"UPDATE Products_Table 
                                           SET Quantity = Quantity - @qty 
                                           WHERE Product_Name = @pname";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction);
                    updateCmd.Parameters.AddWithValue("@qty", quantity);
                    updateCmd.Parameters.AddWithValue("@pname", productName);
                    updateCmd.ExecuteNonQuery();

                    transaction.Commit();

                    RefreshReceipt();


                    connect();
                    textsearch.Clear();
                    textPprice.Clear();
                    textquantity.Clear();
                    textprice.Clear();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Failed to add receipt or update stock.\n" + ex.Message);
                }
                conn.Close();
            }
        }
            private void LoadAllReceiptItems(SqlConnection conn)
        {
            string query = "SELECT * FROM Receipt_Table";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            dataGridViewReceipt.DataSource = dt;
            dataGridViewReceipt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void RefreshReceipt()
        {
            string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Receipt_Table";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                dataGridViewReceipt.DataSource = dt;
                dataGridViewReceipt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                grandTotal = 0;
                foreach (DataRow row in dt.Rows)
                {
                    grandTotal += Convert.ToDecimal(row["Total"]);
                }
                textTotalAmount.Text = grandTotal.ToString("F2");
            }
        }


        private void paybutton_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            try
            {
               
                for (int i = 0; i < dataGridViewReceipt.Rows.Count; i++)
                {
                    DataGridViewRow row = dataGridViewReceipt.Rows[i];
                    if (row.IsNewRow) continue;

                    string productName = row.Cells["Product_Name"].Value.ToString();
                    int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    decimal totalPrice = Convert.ToDecimal(row.Cells["Total"].Value);
                    DateTime date = Convert.ToDateTime(row.Cells["Date"].Value);

                   
                    string insertQuery = "INSERT INTO Sales_Histroy (Product_Name, Quantity, Price, Total, Date) " +
                                         "VALUES ('" + productName + "', " + quantity + ", " + price + ", " + totalPrice + ", '" + date.ToString("yyyy-MM-dd HH:mm:ss") + "')";

                    new SqlCommand(insertQuery, conn).ExecuteNonQuery();
                }

                new SqlCommand("DELETE FROM Receipt_Table", conn).ExecuteNonQuery();

                conn.Close();

                
                decimal total = decimal.Parse(textTotalAmount.Text);
                decimal pay = decimal.Parse(textPayAmount.Text);
                decimal change = pay - total;

                if (change < 0)
                {
                    MessageBox.Show("Insufficient payment.");
                    return;
                }

                textChange.Text = change.ToString("F2");

               
                dataGridViewReceipt.DataSource = null;
                grandTotal = 0;
                textTotalAmount.Text = "0.00";
                textPayAmount.Clear();
                textChange.Clear();
                textsearch.Clear();
                textPprice.Clear();
                textquantity.Clear();
                textprice.Clear();

                MessageBox.Show("Payment successful. Receipt saved to Sales History.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during payment process:\n" + ex.Message);
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }


        }

        private void textChange_TextChanged(object sender, EventArgs e)
        {
        }

        private void textPayAmount_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(textTotalAmount.Text, out decimal total) &&
    decimal.TryParse(textPayAmount.Text, out decimal pay))
            {
                decimal change = pay - total;
                if (change >= 0)
                    textChange.Text = change.ToString("F2");
                else
                    textChange.Text = "";
            }
            else
            {
                textChange.Text = "";
            }

        }

        private void dataGridViewReceipt_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dataGridViewReceipt.Rows[e.RowIndex].Selected = true;
            }
        }

        private void Remove_Click(object sender, EventArgs e)
        {
            if (dataGridViewReceipt.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridViewReceipt.SelectedRows[0];

               
                string productName = selectedRow.Cells["Product_Name"].Value.ToString();
                int quantity = Convert.ToInt32(selectedRow.Cells["Quantity"].Value);
                DateTime date = Convert.ToDateTime(selectedRow.Cells["Date"].Value);

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlTransaction transaction = conn.BeginTransaction();
                    try
                    {
                       
                        string deleteQuery = @"DELETE FROM Receipt_Table 
                                       WHERE Product_Name = @pname AND Quantity = @qty AND Date = @date";
                        SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction);
                        deleteCmd.Parameters.AddWithValue("@pname", productName);
                        deleteCmd.Parameters.AddWithValue("@qty", quantity);
                        deleteCmd.Parameters.AddWithValue("@date", date);
                        deleteCmd.ExecuteNonQuery();

                        
                        string updateQuery = "UPDATE Products_Table SET Quantity = Quantity + @qty WHERE Product_Name = @pname";
                        SqlCommand updateCmd = new SqlCommand(updateQuery, conn, transaction);
                        updateCmd.Parameters.AddWithValue("@qty", quantity);
                        updateCmd.Parameters.AddWithValue("@pname", productName);
                        updateCmd.ExecuteNonQuery();

                        transaction.Commit();
                        MessageBox.Show("Product removed from receipt and stock restored.");

                        RefreshReceipt();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error while deleting.\n" + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a row by clicking a cell before deleting.");
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void SlHistory_Click(object sender, EventArgs e)
        {
            Sales_History sales_History = new Sales_History(currentUsername);
            sales_History.Show();
            this.Hide();

        }

        private void NoticeBoard_Click(object sender, EventArgs e)
        {
            CashierNotice cashierNotice = new CashierNotice(currentUsername);
            cashierNotice.Show();
            this.Close();
        }

        private void FeedBack_Click(object sender, EventArgs e)
        {
            CashierFeedback cashierFeedback = new CashierFeedback(currentUsername);
            cashierFeedback.Show();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Cashier_Stock_Details cashier_Stock_Details = new Cashier_Stock_Details(currentUsername);
            cashier_Stock_Details.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Cashier_Attendence ca = new Cashier_Attendence(currentUsername);
            ca.Show();
            this.Close();
        }

        private void LogOut_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();   
            this.Close();
        }
    }

}

    

