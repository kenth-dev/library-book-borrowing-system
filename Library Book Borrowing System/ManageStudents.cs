using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MySql.Data;

namespace Library_Book_Borrowing_System
{
    public partial class ManageStudents : Form
    {
        string connectionString = "server=localhost; uid=root;pwd=123;database=library_db; port=3306;";

        private int currentAdminId;
        private string currentAdminName;

        public ManageStudents(int adminId, string fullName)
        {
            InitializeComponent();
            currentAdminId = adminId;
            currentAdminName = fullName;
            LoadAdminInfo();
        }

        private void LoadAdminInfo()
        {
            // Update the welcome label with admin name
            label1.Text = $"Welcome, {currentAdminName}";
        }

        private void ManageStudents_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            string query = "SELECT * FROM students";

            conn.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            grdStudents.DataSource = dt;
            conn.Close();

            // Set up search textbox events
            SetupSearchTextBox();
        }

        private void SetupSearchTextBox()
        {
            // Add event handlers for placeholder text
            txtSearchStudent.Enter += TxtSearchStudent_Enter;
            txtSearchStudent.Leave += TxtSearchStudent_Leave;
            txtSearchStudent.ForeColor = Color.Gray;
        }

        private void TxtSearchStudent_Enter(object sender, EventArgs e)
        {
            if (txtSearchStudent.Text == "Search Student ID")
            {
                txtSearchStudent.Text = "";
                txtSearchStudent.ForeColor = Color.Black;
            }
        }

        private void TxtSearchStudent_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchStudent.Text))
            {
                txtSearchStudent.Text = "Search Student ID";
                txtSearchStudent.ForeColor = Color.Gray;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchStudent.Text.Trim();

            // If search text is empty or is the placeholder, show all students
            if (string.IsNullOrWhiteSpace(searchText) || searchText == "Search Student ID")
            {
                ManageStudents_Load(sender, e);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Search by student_id, first_name, or last_name
                    string query = @"SELECT * FROM students 
                                   WHERE student_id LIKE @searchText 
                                   OR first_name LIKE @searchText 
                                   OR last_name LIKE @searchText
                                   OR CONCAT(first_name, ' ', last_name) LIKE @searchText";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        grdStudents.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No students found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching students: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnexit1_Click(object sender, EventArgs e)
        {
            // Close the ManageStudents form
            var result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
                return;

            var loginForm = Application.OpenForms.OfType<LoginForm>().FirstOrDefault()
                            ?? new LoginForm();

            this.Hide();
            loginForm.Show();
            loginForm.BringToFront();
            this.Close();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            string query = "INSERT INTO students (first_name, last_name, course, year_level, contact, email) " +
                           "VALUES (@FirstName, @LastName, @Course, @YearLevel, @Contact, @Email)";

            conn.Open();
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FirstName", txtFname.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLname.Text);
            cmd.Parameters.AddWithValue("@Course", txtCourse.Text);
            cmd.Parameters.AddWithValue("@YearLevel", txtYearLvl.Text);
            cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
            cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
            cmd.ExecuteNonQuery();
            conn.Close();

            // Refresh the data grid
            ManageStudents_Load(sender, e);
            MessageBox.Show("Student added successfully!", "Added");

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtStudentId.Text, out int studentId))
            {
                MessageBox.Show("Invalid Student ID");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this student?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes) return;

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = "DELETE FROM students WHERE student_id = @StudentID";

                conn.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@StudentID", MySqlDbType.Int32).Value = studentId;

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        MessageBox.Show("Student deleted successfully.", "Deleted");
                    else
                        MessageBox.Show("No record found to delete.", "No Record");
                }
            }

            // Refresh the data grid
            ManageStudents_Load(sender, e);
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            PaymentForm paymentForm = new PaymentForm(currentAdminId, currentAdminName);
            paymentForm.Show();
            this.Hide();
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard dashboardForm = new AdminDashboard(currentAdminId, currentAdminName);
            dashboardForm.Show();
            this.Hide();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            BorrowRecords recordsForm = new BorrowRecords(currentAdminId, currentAdminName);
            recordsForm.Show();
            this.Hide();
        }
    }
}

