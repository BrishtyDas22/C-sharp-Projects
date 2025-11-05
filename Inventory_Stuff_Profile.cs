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
    public partial class Inventory_Stuff_Profile : Form
    {
        private Timer timer1;
        private string currentUsername;
        private string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        public Inventory_Stuff_Profile(string username)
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
        private void Inventory_Stuff_Profile_Load(object sender, EventArgs e)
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

        private void btnmyprofile_Click(object sender, EventArgs e)
        {

        }

        private void btnemployeeinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Stock_Details inventory_Stuff_Stock_Details = new Inventory_Stuff_Stock_Details(currentUsername);
            inventory_Stuff_Stock_Details.Show();
            this.Hide();

        }

        private void btnproductinfo_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Request_Product inventory_Stuff_Request_Product = new Inventory_Stuff_Request_Product(currentUsername);
            inventory_Stuff_Request_Product.Show();
            this.Hide();
        }

        private void FeedBack_Click(object sender, EventArgs e)
        {
            InventoryDtuffProductFeedBack inventoryDtuffProductFeedBack = new InventoryDtuffProductFeedBack(currentUsername);
            inventoryDtuffProductFeedBack.Show();
            this.Hide();
        }

        private void btnemployeefeedback_Click(object sender, EventArgs e)
        {
            InventorystuffFeedback inventorystuffFeedback = new InventorystuffFeedback(currentUsername);
            inventorystuffFeedback.Show();
            this.Hide();
        }

        private void btnemployeeattentence_Click(object sender, EventArgs e)
        {
            Inventory_Stuff_Attendence inventory_Stuff_Attendence = new Inventory_Stuff_Attendence(currentUsername);
            inventory_Stuff_Attendence.Show();
            this.Hide();
        }

        private void btnnotice_Click(object sender, EventArgs e)
        {
            InventoryStuffNotice inventoryStuffNotice = new InventoryStuffNotice(currentUsername);
            inventoryStuffNotice.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnmyprofile_Click_1(object sender, EventArgs e)
        {

        }
    }
    }

