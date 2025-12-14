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
    public partial class BorrowRecords : Form
    {
        string connectionString = "server=localhost; uid=root;pwd=123;database=library_db; port=3306;";

        private int currentAdminId;
        private string currentAdminName;

        public BorrowRecords(int adminId, string fullName)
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

        private void BorrowRecords_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            string query = "SELECT * FROM borrow_records";

            conn.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            grdBorrowRecords.DataSource = dt;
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
            if (txtSearchStudent.Text == "Search Payment History")
            {
                txtSearchStudent.Text = "";
                txtSearchStudent.ForeColor = Color.Black;
            }
        }

        private void TxtSearchStudent_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchStudent.Text))
            {
                txtSearchStudent.Text = "Search Payment History";
                txtSearchStudent.ForeColor = Color.Gray;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchStudent.Text.Trim();

            // If search text is empty or is the placeholder, show all records
            if (string.IsNullOrWhiteSpace(searchText) || searchText == "Search Payment History")
            {
                BorrowRecords_Load(sender, e);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Search by student_id, book_id, or borrow_id
                    string query = @"SELECT * FROM borrow_records 
                                   WHERE student_id LIKE @searchText 
                                   OR book_id LIKE @searchText 
                                   OR borrow_id LIKE @searchText";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        grdBorrowRecords.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No borrow records found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching borrow records: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnexit1_Click(object sender, EventArgs e)
        {
            // Close the form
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

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            AdminDashboard dashboardForm = new AdminDashboard(currentAdminId, currentAdminName);
            dashboardForm.Show();
            this.Hide();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            ManageStudents studentsForm = new ManageStudents(currentAdminId, currentAdminName);
            studentsForm.Show();
            this.Hide();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            PaymentForm paymentForm = new PaymentForm(currentAdminId, currentAdminName);
            paymentForm.Show();
            this.Hide();
        }
    }
}
