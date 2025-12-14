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

    public partial class AdminDashboard : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=123;database=library_db; port=3306;";

        private int currentAdminId;
        private string currentAdminName;

        public AdminDashboard(int adminId, string fullName)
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

        private void btnClose_Click_1(object sender, EventArgs e)
        {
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            string query = "INSERT INTO books (Title, ISBN, Author, Publisher, Year_Published, Status, Category) " +
                           "VALUES (@Title, @ISBN @Author, @Publisher, @YearPublished, @Status, @Category)";

            conn.Open();
            MySqlCommand cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Title", txtTitle.Text);
            cmd.Parameters.AddWithValue("@ISBN", txtISBN.Text);
            cmd.Parameters.AddWithValue("@Author", txtAuthor.Text);
            cmd.Parameters.AddWithValue("@Publisher", txtPublisher.Text);
            cmd.Parameters.AddWithValue("@YearPublished", txtYear.Text);
            cmd.Parameters.AddWithValue("@Status", "Available");
            cmd.Parameters.AddWithValue("@Category", txtCategory.Text);
            cmd.ExecuteNonQuery();
            conn.Close();

            // Refresh the data grid
            AdminDashboard_Load(sender, e);
            MessageBox.Show("Book added successfully.", "Added");
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            MySqlConnection conn = new MySqlConnection(connectionString);
            string query = "SELECT * FROM books";

            conn.Open();
            MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            grdBooks.DataSource = dt;
            conn.Close();

            // Set up search textbox events
            SetupSearchTextBox();
        }

        private void SetupSearchTextBox()
        {
            // Add event handlers for placeholder text
            txtSearchTitle.Enter += TxtSearchTitle_Enter;
            txtSearchTitle.Leave += TxtSearchTitle_Leave;
            txtSearchTitle.ForeColor = Color.Gray;
        }

        private void TxtSearchTitle_Enter(object sender, EventArgs e)
        {
            if (txtSearchTitle.Text == "Search Book Title")
            {
                txtSearchTitle.Text = "";
                txtSearchTitle.ForeColor = Color.Black;
            }
        }

        private void TxtSearchTitle_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchTitle.Text))
            {
                txtSearchTitle.Text = "Search Book Title";
                txtSearchTitle.ForeColor = Color.Gray;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchTitle.Text.Trim();

            // If search text is empty or is the placeholder, show all books
            if (string.IsNullOrWhiteSpace(searchText) || searchText == "Search Book Title")
            {
                AdminDashboard_Load(sender, e);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Use LIKE with wildcards to search for partial matches in book title
                    string query = "SELECT * FROM books WHERE Title LIKE @searchText";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        // Add % wildcards for partial matching
                        cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        grdBooks.DataSource = dt;

                        // Optional: Show message if no results found
                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No books found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookID.Text, out var bookId))
            {
                MessageBox.Show("Invalid Book ID");
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this book?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            using var conn = new MySqlConnection(connectionString);
            using var cmd = new MySqlCommand("DELETE FROM books WHERE book_id = @BookID", conn);
            cmd.Parameters.Add("@BookID", MySqlDbType.Int32).Value = bookId;

            conn.Open();
            var rowsAffected = cmd.ExecuteNonQuery();

            MessageBox.Show(
                rowsAffected > 0 ? "Book deleted successfully." : "No record found to delete.",
                rowsAffected > 0 ? "Deleted" : "No Record"
            );

            AdminDashboard_Load(sender, e);
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            // Open the ManageStudents form
            ManageStudents manageStudentsForm = new ManageStudents(currentAdminId, currentAdminName);
            manageStudentsForm.ShowDialog();
            this.Hide();
        }

        private void btnPayments_Click(object sender, EventArgs e)
        {
            PaymentForm paymentForm = new PaymentForm(currentAdminId, currentAdminName);
            paymentForm.ShowDialog();
            this.Hide();
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            BorrowRecords borrowRecordsForm = new BorrowRecords(currentAdminId, currentAdminName);
            borrowRecordsForm.ShowDialog();
            this.Hide();
        }

    }
}
