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
    public partial class Admin_Registration : Form
    {
        public Admin_Registration()
        {
            InitializeComponent();
        }

        private void btnregistration_Click(object sender, EventArgs e)
        {
            try
            {
              
                if (txtPassword.Text != txtConfirmPassword.Text)
                {
                    MessageBox.Show("Passwords do not match.");
                    return;
                }

               
                if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtUsername.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtConfirmPassword.Text) ||
                    (!rbMale.Checked && !rbFemale.Checked) ||
                    string.IsNullOrWhiteSpace(txtContactNumber.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtAddress.Text))
                {
                    MessageBox.Show("Please fill in all required fields.");
                    return;
                }

               
                string gender = rbMale.Checked ? "Male" : "Female";

               
                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True;";

               
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                string query = "INSERT INTO Admin_Registration_Table (Full_Name, Username, Password, Confirm_Password, Gender, Date_of_Birth, Contact_Number, Email, Address, Join_Date) " +
                               "VALUES ('" + txtFullName.Text + "', '" + txtUsername.Text + "', '" + txtPassword.Text + "', '" + txtConfirmPassword.Text + "', '" +
                               gender + "', '" + dtpDOB.Value.ToString("yyyy-MM-dd") + "', '" +
                               txtContactNumber.Text + "', '" + txtEmail.Text + "', '" + txtAddress.Text + "', '" +
                               dtpJoinDate.Value.ToString("yyyy-MM-dd") + "')";

                SqlCommand cmd = new SqlCommand(query, conn);
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Registration successful!");
                }
                else
                {
                    MessageBox.Show("Registration failed.");
                }

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login login = new Login();
            login.Show();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void panelregi_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
