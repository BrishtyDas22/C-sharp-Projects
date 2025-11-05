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
    public partial class Manager_Profile : Form
    {
        private Timer timer1;
        private string currentUsername;
        private string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        public Manager_Profile(string username)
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
            string query = "SELECT * FROM Registration_Table WHERE Username = @Username";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Username", currentUsername);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                txtFullName.Text = reader["Full_Name"].ToString();
                txtUsername.Text = reader["Username"].ToString();
                txtPassword.Text = reader["Password"].ToString();
                txtConfirmPassword.Text = reader["Confirm_Password"].ToString();
                txtRole.Text = reader["Role"].ToString();
                txtSalary.Text = reader["Salary"].ToString();
                txtContact.Text = reader["Contact_Number"].ToString();
                txtEmail.Text = reader["Email"].ToString();
                txtAddress.Text = reader["Address"].ToString();

                dtpDOB.Value = Convert.ToDateTime(reader["Date_of_Birth"]);
                txtJoinDate.Text = Convert.ToDateTime(reader["Join_Date"]).ToShortDateString();

                string gender = reader["Gender"].ToString();
                if (gender == "Male") rbMale.Checked = true;
                else if (gender == "Female") rbFemale.Checked = true;
            }
            conn.Close();
        }

        private void Manager_Profile_Load(object sender, EventArgs e)
        {
           

        }

        private void button1_Click(object sender, EventArgs e)
        {
        
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password and Confirm Password do not match!");
                return;
            }

            string gender = rbMale.Checked ? "Male" : "Female";

            SqlConnection conn = new SqlConnection(connectionString);

            string query = "UPDATE Registration_Table SET " +
                           "Full_Name = '" + txtFullName.Text + "', " +
                           "Password = '" + txtPassword.Text + "', " +
                           "Confirm_Password = '" + txtConfirmPassword.Text + "', " +
                           "Gender = '" + gender + "', " +
                           "Date_of_Birth = '" + dtpDOB.Value.ToString("yyyy-MM-dd") + "', " +
                           "Contact_Number = '" + txtContact.Text + "', " +
                           "Email = '" + txtEmail.Text + "', " +
                           "Address = '" + txtAddress.Text + "' " +
                           "WHERE Username = '" + currentUsername + "'";

            SqlCommand cmd = new SqlCommand(query, conn);

            conn.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            conn.Close();

            if (rowsAffected > 0)
                MessageBox.Show("Profile updated successfully.");
            else
                MessageBox.Show("Update failed.");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Manager_Product_Info manager_Product_Info = new Manager_Product_Info(currentUsername);
            manager_Product_Info.Show();
            this.Hide();
        }

        private void btnemployeeinfo_Click(object sender, EventArgs e)
        {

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
    }
}

