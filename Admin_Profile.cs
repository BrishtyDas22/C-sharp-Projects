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
    public partial class Admin_Profile : Form
    {
        private Timer timer1;

        private string currentUsername;
        private string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";

        public Admin_Profile(string username)
        {
            InitializeComponent();
            currentUsername = username;
            LoadProfileData();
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
        private void LoadProfileData()
        {
            SqlConnection conn = new SqlConnection(connectionString);
            string query = "SELECT * FROM Admin_Registration_Table WHERE Username = '" + currentUsername + "'";
            SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                txtFullName.Text = dt.Rows[0]["Full_Name"].ToString();
                txtUsername.Text = dt.Rows[0]["Username"].ToString();
                txtPassword.Text = dt.Rows[0]["Password"].ToString();
                txtConfirmPassword.Text = dt.Rows[0]["Confirm_Password"].ToString();
                string gender = dt.Rows[0]["Gender"].ToString();

                if (gender == "Male")
                    rbMale.Checked = true;
                else if (gender == "Female")
                    rbFemale.Checked = true;
                else
                {
                    rbMale.Checked = false;
                    rbFemale.Checked = false;
                }
                dtpDOB.Value = Convert.ToDateTime(dt.Rows[0]["Date_of_Birth"]);
                txtContact.Text = dt.Rows[0]["Contact_Number"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtAddress.Text = dt.Rows[0]["Address"].ToString();
                dtpJoinDate.Value = Convert.ToDateTime(dt.Rows[0]["Join_Date"]);
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }
        
        
        private void Admin_Profile_Load(object sender, EventArgs e)
        {
           
        }
      
        private void button1_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match!");
                return;
            }

            string selectedGender = rbMale.Checked ? "Male" : (rbFemale.Checked ? "Female" : "");

            string query = "UPDATE Admin_Registration_Table SET "
                + "Full_Name = '" + txtFullName.Text + "', "
                + "Password = '" + txtPassword.Text + "', "
                + "Confirm_Password = '" + txtConfirmPassword.Text + "', "
                + "Gender = '" + selectedGender + "', "
                + "Date_of_Birth = '" + dtpDOB.Value.ToString("yyyy-MM-dd") + "', "
                + "Contact_Number = '" + txtContact.Text + "', "
                + "Email = '" + txtEmail.Text + "', "
                + "Address = '" + txtAddress.Text + "' "
                + "WHERE Username = '" + currentUsername + "'";

            SqlConnection conn = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                conn.Close();

                if (rowsAffected > 0)
                    MessageBox.Show("Profile updated successfully!");
                else
                    MessageBox.Show("Update failed.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
          
        }
            
        

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login loin = new Login();
            loin.Show();
            this.Hide();

        }

        private void btnnoticeboard_Click(object sender, EventArgs e)
        {
            Admin_Notice admin_Notice = new Admin_Notice(currentUsername);
           admin_Notice.Show();
            this.Close();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {
            
        }

        private void btnEmployeeDetails_Click(object sender, EventArgs e)
        {
            Employee_Details employee_Details = new Employee_Details(currentUsername);
            employee_Details.Show();
            this.Hide();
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

        private void labelpass_Click(object sender, EventArgs e)
        {

        }

        private void labelemail_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
           Admin_Schedule admin_Schedule = new Admin_Schedule(currentUsername);
           admin_Schedule.Show();
            this.Hide();
        }
    }
}
