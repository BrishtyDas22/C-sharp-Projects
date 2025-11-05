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
    public partial class Admin_Notice : Form
    {
        private Timer timer1;
        private string searchedTitle = "";
        private string currentUsername;
        public Admin_Notice(string username)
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

        private void Admin_Notice_Load(object sender, EventArgs e)
        {

            show();
            clear();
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

        private void dgvNotices_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "INSERT INTO Notices (Title, Message, PostedBy, DatePosted) VALUES ('"
                               + txtTitle.Text + "', '"
                               + rtbMessage.Text + "', '"
                               + txtPostedBy.Text + "', '"
                               + dtpDatePosted.Value.ToString("yyyy-MM-dd") + "')";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                conn.Close();

                show();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding notice: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvNotices.CurrentRow == null)
            {
                MessageBox.Show("Please select a notice to update.");
                return;
            }

            try
            {
                if (searchedTitle == "")
                {
                    MessageBox.Show("Search and select a notice first.");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure to update this notice?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();
                string query = "UPDATE Notices SET Title='" + txtTitle.Text
                                      + "', Message='" + rtbMessage.Text
                                      + "', PostedBy='" + txtPostedBy.Text
                                      + "', DatePosted='" + dtpDatePosted.Value.ToString("yyyy-MM-dd") + "'"
                                      + " WHERE Title='" + searchedTitle + "'";



                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                conn.Close();

                show();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating notice: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            try
            {
                if (searchedTitle == "")
                {
                    MessageBox.Show("Search and select a notice first.");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure to delete this notice?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string q = "DELETE FROM Notices WHERE Title = '" + searchedTitle + "'";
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
        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            Admin_s_Dashboard admin_S_Dashboard = new Admin_s_Dashboard(currentUsername);
            admin_S_Dashboard.Show();
            this.Close();

        }

        private void btnEmployeeDetails_Click(object sender, EventArgs e)
        {
           Employee_Details employee_Details = new Employee_Details(currentUsername);
           employee_Details.Show();
            this.Hide();
        }

        private void btnstocklevel_Click(object sender, EventArgs e)
        {
            Stock_Details ad = new Stock_Details(currentUsername);
            ad.Show();
            this.Hide();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin_Profile adminprofile = new Admin_Profile(currentUsername);
            adminprofile.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Admin_Schedule admin_Schedule = new Admin_Schedule(currentUsername);
            admin_Schedule.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
