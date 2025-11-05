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
    public partial class Employee_Details : Form

    {
        private string searchedUsername = "";
        private string searchedRole = "";
        private Timer timer1;
        private string currentUsername;
        public Employee_Details(string username)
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
                string query = "SELECT * FROM Registration_Table";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adp = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                dgvEmployees.AutoGenerateColumns = true;
                dgvEmployees.DataSource = ds.Tables[0];
                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void clear()
        {
            txtFullName.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
            txtEmail.Text = "";
            txtContactNumber.Text = "";
            txtAddress.Text = "";
            txtSalary.Text = "";
            rbMale.Checked = false;
            rbFemale.Checked = false;
            cmbRole.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Now;
            dtpJoinDate.Value = DateTime.Now;
            txtSearch.Text = "";
            searchedUsername = "";
            searchedRole = "";
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Employee_Details_Load(object sender, EventArgs e)
        {

            show();
        }
        private void ShowAllUsers()
        {

        }

        private void ShowUsersByRole(string role)
        {


        }

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];
                txtFullName.Text = row.Cells[1].Value.ToString();
                txtUsername.Text = row.Cells[2].Value.ToString();
                txtPassword.Text = row.Cells[3].Value.ToString();
                txtConfirmPassword.Text = row.Cells[4].Value.ToString();
                cmbRole.Text = row.Cells[5].Value.ToString();
                string gender = row.Cells[6].Value.ToString();
                rbMale.Checked = gender == "Male";
                rbFemale.Checked = gender == "Female";
                dtpDOB.Value = Convert.ToDateTime(row.Cells[7].Value);
                txtContactNumber.Text = row.Cells[8].Value.ToString();
                txtEmail.Text = row.Cells[9].Value.ToString();
                txtAddress.Text = row.Cells[10].Value.ToString();
                dtpJoinDate.Value = Convert.ToDateTime(row.Cells[11].Value);
                txtSalary.Text = row.Cells[12].Value.ToString();

                searchedUsername = row.Cells[2].Value.ToString();
                searchedRole = row.Cells[5].Value.ToString();
            }


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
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
                if (txtUsername.Text == "" || txtPassword.Text == "" || txtConfirmPassword.Text == "" || txtSalary.Text == "")
                {
                    MessageBox.Show("Username, Password, Confirm Password, and Salary are required.");
                    return;
                }
                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }
                if (cmbRole.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a Role.");
                    return;
                }

                string gender = rbMale.Checked ? "Male" : "Female";

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string q = "INSERT INTO Registration_Table (Full_Name, Username, Password, Confirm_Password, Role, Gender, Date_of_Birth, Contact_Number, Email, Address, Join_Date, Salary) VALUES ('"
                            + txtFullName.Text + "', '"
                            + txtUsername.Text + "', '"
                            + txtPassword.Text + "', '"
                            + txtConfirmPassword.Text + "', '"
                            + cmbRole.Text + "', '"
                            + gender + "', '"
                            + dtpDOB.Value.ToString("yyyy-MM-dd") + "', '"
                            + txtContactNumber.Text + "', '"
                            + txtEmail.Text + "', '"
                            + txtAddress.Text + "', '"
                            + dtpJoinDate.Value.ToString("yyyy-MM-dd") + "', '"
                            + txtSalary.Text + "')";

                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.ExecuteNonQuery();
                conn.Close();

                show();
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding user: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (searchedUsername == "")
                {
                    MessageBox.Show("Please search and select a user first.");
                    return;
                }

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string gender = rbMale.Checked ? "Male" : "Female";
                string q = "UPDATE Registration_Table SET Full_Name='" + txtFullName.Text
                            + "', Username='" + txtUsername.Text
                            + "', Password='" + txtPassword.Text
                            + "', Confirm_Password='" + txtConfirmPassword.Text
                            + "', Role='" + cmbRole.Text
                            + "', Gender='" + gender
                            + "', Date_of_Birth='" + dtpDOB.Value.ToString("yyyy-MM-dd")
                            + "', Contact_Number='" + txtContactNumber.Text
                            + "', Email='" + txtEmail.Text
                            + "', Address='" + txtAddress.Text
                            + "', Join_Date='" + dtpJoinDate.Value.ToString("yyyy-MM-dd")
                            + "', Salary='" + txtSalary.Text
                            + "' WHERE Username='" + searchedUsername + "'";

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
                if (searchedUsername == "")
                {
                    MessageBox.Show("Search and select a user first.");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure to delete this record?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string q = "DELETE FROM Registration_Table WHERE Username='" + searchedUsername + "'";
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
                if (txtSearch.Text == "")
                {
                    MessageBox.Show("Type Username to search first!");
                    return;
                }

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string q = "SELECT * FROM Registration_Table WHERE Username LIKE '" + txtSearch.Text + "%'";
                SqlDataAdapter adp = new SqlDataAdapter(q, conn);
                DataSet ds = new DataSet();
                adp.Fill(ds);
                DataTable dt = ds.Tables[0];

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    searchedUsername = row[2].ToString();
                    searchedRole = row[5].ToString();

                    dgvEmployees.DataSource = dt;

                    txtFullName.Text = row[1].ToString();
                    txtUsername.Text = row[2].ToString();
                    txtPassword.Text = row[3].ToString();
                    txtConfirmPassword.Text = row[4].ToString();
                    cmbRole.Text = row[5].ToString();
                    string gender = row[6].ToString();
                    rbMale.Checked = gender == "Male";
                    rbFemale.Checked = gender == "Female";
                    dtpDOB.Value = Convert.ToDateTime(row[7]);
                    txtContactNumber.Text = row[8].ToString();
                    txtEmail.Text = row[9].ToString();
                    txtAddress.Text = row[10].ToString();
                    dtpJoinDate.Value = Convert.ToDateTime(row[11]);
                    txtSalary.Text = row[12].ToString();
                }
                else
                {
                    MessageBox.Show("Invalid Username!");
                    searchedUsername = "";
                    searchedRole = "";
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void btnnoticeboard_Click(object sender, EventArgs e)
        {
            Admin_Notice admin_Notice = new Admin_Notice(currentUsername);
            admin_Notice.Show();
            this.Close();
        }

        private void labelemail_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {

            this.Hide();
            Admin_Profile adminprofile = new Admin_Profile(currentUsername);
            adminprofile.Show();
        }

        private void btnstocklevel_Click(object sender, EventArgs e)
        {
            Stock_Details stock_Details = new Stock_Details(currentUsername);
            stock_Details.Show();
            this.Hide();
        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            Admin_s_Dashboard admin_S_Dashboard = new Admin_s_Dashboard(currentUsername);
            admin_S_Dashboard.Show();
            this.Hide();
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



