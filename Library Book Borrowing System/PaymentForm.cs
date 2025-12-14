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
    public partial class PaymentForm : Form
    {
        string connectionString = "server=localhost; uid=root;pwd=123;database=library_db; port=3306;";

        private int currentAdminId;
        private string currentAdminName;

        public PaymentForm(int adminId, string fullName)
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

        private void PaymentForm_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            string query = "SELECT * FROM payments";

            conn.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            grdPayments.DataSource = dt;
            conn.Close();

            // Set up search textbox events
            SetupSearchTextBox();
        }

        private void SetupSearchTextBox()
        {
            // Add event handlers for placeholder text
            txtSearchPayment.Enter += TxtSearchPayment_Enter;
            txtSearchPayment.Leave += TxtSearchPayment_Leave;
            txtSearchPayment.ForeColor = Color.Gray;
        }

        private void TxtSearchPayment_Enter(object sender, EventArgs e)
        {
            if (txtSearchPayment.Text == "Search Payment History")
            {
                txtSearchPayment.Text = "";
                txtSearchPayment.ForeColor = Color.Black;
            }
        }

        private void TxtSearchPayment_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchPayment.Text))
            {
                txtSearchPayment.Text = "Search Payment History";
                txtSearchPayment.ForeColor = Color.Gray;
            }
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

        private void btnRecords_Click(object sender, EventArgs e)
        {
            BorrowRecords recordsForm = new BorrowRecords(currentAdminId, currentAdminName);
            recordsForm.Show();
            this.Hide();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchPayment.Text.Trim();

            // If search text is empty or is the placeholder, show all payments
            if (string.IsNullOrWhiteSpace(searchText) || searchText == "Search Payment History")
            {
                PaymentForm_Load(sender, e);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Search by student_id or book_id
                    string query = @"SELECT * FROM payments 
                                   WHERE student_id LIKE @searchText 
                                   OR book_id LIKE @searchText 
                                   OR payment_id LIKE @searchText";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        grdPayments.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No payment records found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching payments: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
