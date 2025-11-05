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
    public partial class Admin_Schedule : Form
    {

        string connectionString = @"Data Source=Brishty-Das22\SQLEXPRESS;Initial Catalog=GrocyDesk;Integrated Security=True";
        private Timer timer1;
        private string currentUsername;
        string searchedEmployeeName = "";

        public Admin_Schedule(string username)
        {
            InitializeComponent();
            StartClock();
            currentUsername = username;
            LoadScheduleData();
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

        private string GetWorkingDays()
        {
            string days = "";

            if (chkSat.Checked) days += "Sat,";
            if (chkSun.Checked) days += "Sun,";
            if (chkMon.Checked) days += "Mon,";
            if (chkTue.Checked) days += "Tue,";
            if (chkWed.Checked) days += "Wed,";
            if (chkThu.Checked) days += "Thu,";
            if (chkFri.Checked) days += "Fri,";

            if (days != "")
                days = days.Remove(days.Length - 1);

            return days;
        }

        private void SetWorkingDaysCheckboxes(string workingDays)
        {
            chkSat.Checked = chkSun.Checked = chkMon.Checked = chkTue.Checked = chkWed.Checked = chkThu.Checked = chkFri.Checked = false;

            if (string.IsNullOrEmpty(workingDays))
                return;

            string[] days = workingDays.Split(',');

            foreach (string day in days)
            {
                string d = day.Trim();
                if (d == "Sat") chkSat.Checked = true;
                else if (d == "Sun") chkSun.Checked = true;
                else if (d == "Mon") chkMon.Checked = true;
                else if (d == "Tue") chkTue.Checked = true;
                else if (d == "Wed") chkWed.Checked = true;
                else if (d == "Thu") chkThu.Checked = true;
                else if (d == "Fri") chkFri.Checked = true;
            }
        }

        private void ClearForm()
        {
            txtEmployeeName.Clear();
            dtpEntryTime.Value = DateTime.Now;
            dtpExitTime.Value = DateTime.Now;
            cmbShift.SelectedIndex = -1;
            chkSat.Checked = chkSun.Checked = chkMon.Checked = chkTue.Checked = chkWed.Checked = chkThu.Checked = chkFri.Checked = false;
            txtSearch.Clear();
            dataGridViewSchedule.ClearSelection();
        }

        private void LoadScheduleData()
        {
            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                string query = "SELECT * FROM Employee_Schedule_Table";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();
                adapter.Fill(table);

                dataGridViewSchedule.DataSource = table;
                dataGridViewSchedule.ClearSelection();

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }



        private void btnEmployeeDetails_Click(object sender, EventArgs e)
        {
            Employee_Details ed = new Employee_Details(currentUsername);
            ed.Show();
            this.Hide();
        }

        private void btnstocklevel_Click(object sender, EventArgs e)
        {
            Stock_Details stock_Details = new Stock_Details(currentUsername);
            stock_Details.Show();
            this.Hide();
        }

        private void btnnoticeboard_Click(object sender, EventArgs e)
        {
            Admin_Notice admin_Notice = new Admin_Notice(currentUsername);
            admin_Notice.Show();
            this.Hide();
        }

        private void btnlogout_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnmyprofile_Click(object sender, EventArgs e)
        {

            this.Hide();
            Admin_Profile adminprofile = new Admin_Profile(currentUsername);
            adminprofile.Show();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnAdminDashboard_Click(object sender, EventArgs e)
        {
            Admin_s_Dashboard admin_S_Dashboard = new Admin_s_Dashboard(currentUsername);
            admin_S_Dashboard.Show();
            this.Hide();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                string searchText = txtSearch.Text.Trim();

                if (string.IsNullOrEmpty(searchText))
                {
                    MessageBox.Show("Please enter employee name to search.");
                    return;
                }

                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                string query = "SELECT Employee_Name, Entry_Time, Exit_Time, Shift, Working_Days FROM Employee_Schedule_Table WHERE Employee_Name LIKE '%" + searchText.Replace("'", "''") + "%'";

                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable table = new DataTable();
                adapter.Fill(table);

                if (table.Rows.Count > 0)
                {
                    dataGridViewSchedule.DataSource = table;
                    dataGridViewSchedule.ClearSelection();

                    DataRow row = table.Rows[0];
                    txtEmployeeName.Text = row["Employee_Name"].ToString();
                    DateTime entryTime;
                    if (DateTime.TryParse(row["Entry_Time"].ToString(), out entryTime))
                        dtpEntryTime.Value = entryTime;
                    DateTime exitTime;
                    if (DateTime.TryParse(row["Exit_Time"].ToString(), out exitTime))
                        dtpExitTime.Value = exitTime;
                    cmbShift.Text = row["Shift"].ToString();
                    SetWorkingDaysCheckboxes(row["Working_Days"].ToString());

                    dataGridViewSchedule.Rows[0].Selected = true;
                }
                else
                {
                    MessageBox.Show("No records found.");
                    ClearForm();
                }
                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching record: " + ex.Message);
            }

        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
                {
                    MessageBox.Show("Please enter employee name.");
                    return;
                }

                string workingDays = GetWorkingDays();

                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                string query = "INSERT INTO Employee_Schedule_Table (Employee_Name, Entry_Time, Exit_Time, Shift, Working_Days) VALUES ('"
                    + txtEmployeeName.Text.Replace("'", "''") + "', '"
                    + dtpEntryTime.Value.ToString("HH:mm:ss") + "', '"
                    + dtpExitTime.Value.ToString("HH:mm:ss") + "', '"
                    + cmbShift.Text.Replace("'", "''") + "', '"
                    + workingDays.Replace("'", "''") + "')";

                SqlCommand command = new SqlCommand(query, con);
                int rowsAffected = command.ExecuteNonQuery();


                con.Close();

                MessageBox.Show("Added successfully!");
                LoadScheduleData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding record: " + ex.Message);
            }

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            if (dataGridViewSchedule.CurrentRow == null)
            {
                MessageBox.Show("Please select a schedule record to update.");
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
                {
                    MessageBox.Show("Please enter employee name to update.");
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure to update this schedule?", "Confirm", MessageBoxButtons.YesNo);
                if (result == DialogResult.No) return;



                string query = "UPDATE Employee_Schedule_Table SET Entry_Time='" + dtpEntryTime.Value.ToString("HH:mm:ss")
              + "', Exit_Time='" + dtpExitTime.Value.ToString("HH:mm:ss")
              + "', Shift='" + cmbShift.Text
              + "', Working_Days='" + GetWorkingDays()
              + "' WHERE Employee_Name='" + searchedEmployeeName + "'";


                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Schedule updated successfully!");
                LoadScheduleData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating schedule: " + ex.Message);
            }



        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewSchedule.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a record to delete.");
                    return;
                }

                string nameToDelete = dataGridViewSchedule.SelectedRows[0].Cells["Employee_Name"].Value.ToString();

                DialogResult dr = MessageBox.Show("Are you sure to delete record for " + nameToDelete + "?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (dr == DialogResult.No) return;

                SqlConnection con = new SqlConnection(connectionString);
                con.Open();

                string query = "DELETE FROM Employee_Schedule_Table WHERE Employee_Name='" + nameToDelete.Replace("'", "''") + "'";

                SqlCommand command = new SqlCommand(query, con);
                int rowsAffected = command.ExecuteNonQuery();


                con.Close();

                MessageBox.Show("Deleted successfully!");
                LoadScheduleData();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting record: " + ex.Message);
            }

        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadScheduleData();
            ClearForm();
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridViewSchedule_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridViewSchedule.Rows[e.RowIndex];
                    txtEmployeeName.Text = row.Cells["Employee_Name"].Value.ToString();

                    DateTime entryTime;
                    if (DateTime.TryParse(row.Cells["Entry_Time"].Value.ToString(), out entryTime))
                        dtpEntryTime.Value = entryTime;

                    DateTime exitTime;
                    if (DateTime.TryParse(row.Cells["Exit_Time"].Value.ToString(), out exitTime))
                        dtpExitTime.Value = exitTime;

                    cmbShift.Text = row.Cells["Shift"].Value.ToString();

                    SetWorkingDaysCheckboxes(row.Cells["Working_Days"].Value.ToString());

                   
                    searchedEmployeeName = row.Cells["Employee_Name"].Value.ToString();

                    
                    dataGridViewSchedule.ClearSelection();
                    dataGridViewSchedule.Rows[e.RowIndex].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading selected row: " + ex.Message);
            }
        }
    }

}
    
    
  

