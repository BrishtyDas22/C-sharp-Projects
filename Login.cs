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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnloginregi_Click(object sender, EventArgs e)
        {
            this.Hide();
            Admin_Registration registration = new Admin_Registration();
            registration.Show();
        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
      
            try
            {
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (username == "" || password == "")
                {
                    MessageBox.Show("Please enter both username and password.");
                    return;
                }

                string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True;";
                SqlConnection conn = new SqlConnection(connectionString);
                conn.Open();

                
                string adminQuery = "SELECT * FROM Admin_Registration_Table WHERE Username = '" + username + "' AND Password = '" + password + "'";
                SqlCommand adminCmd = new SqlCommand(adminQuery, conn);
                SqlDataReader adminReader = adminCmd.ExecuteReader();

                if (adminReader.Read())
                {
                    MessageBox.Show("Welcome Admin!");
                    adminReader.Close();
                    conn.Close();

                    this.Hide();
                    Admin_s_Dashboard adminDash = new Admin_s_Dashboard(username);
                    adminDash.Show();
                    return;
                }

                adminReader.Close(); 

                
                string userQuery = "SELECT * FROM Registration_Table WHERE Username = '" + username + "' AND Password = '" + password + "'";
                SqlCommand userCmd = new SqlCommand(userQuery, conn);
                SqlDataReader userReader = userCmd.ExecuteReader();

                if (userReader.Read())
                {
                    string role = userReader["Role"].ToString();
                    MessageBox.Show("Login successful as " + role + "!");

                    userReader.Close();
                    conn.Close();
                    this.Hide();

                    if (role == "Manager")
                    {
                        manager_report_check managerDash = new manager_report_check(username);
                        managerDash.Show();
                    }
                    else if (role == "Inventory Stuff")
                    {
                        Inventory_Stuff_Stock_Details inventoryStock = new Inventory_Stuff_Stock_Details(username);
                        inventoryStock.Show();
                    }
                    else if (role == "Cashier")
                    {
                        Cashier_Dashboard cashierDash = new Cashier_Dashboard(username);
                        cashierDash.Show();
                    }
                    else
                    {
                        MessageBox.Show("Unknown role. Please contact admin.");
                    }
                }
                else
                {
                    userReader.Close();
                    conn.Close();
                    MessageBox.Show("Invalid username or password.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void loginpanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

