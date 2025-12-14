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
    public partial class StudentDashboard : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=123;database=library_db; port=3306";
        private int currentStudentId;
        private string currentStudentName;

        public StudentDashboard(int studentId, string fullName)
        {
            InitializeComponent();
            currentStudentId = studentId;
            currentStudentName = fullName;
            LoadStudentInfo();
        }

        private void LoadStudentInfo()
        {
            // Extract first name from full name and update the welcome label
            string firstName = currentStudentName.Split(' ')[0];
            label1.Text = $"Welcome, {firstName}";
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

        private void btnClose_Click(object sender, EventArgs e)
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

        private void StudentDashboard_Load(object sender, EventArgs e)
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
                StudentDashboard_Load(sender, e);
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

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            // Check if a book is selected
            if (grdBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to borrow.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = grdBooks.SelectedRows[0];

                // Get book_id - using correct column name from database (lowercase)
                int bookId = Convert.ToInt32(selectedRow.Cells["book_id"].Value);
                string bookStatus = selectedRow.Cells["Status"].Value?.ToString() ?? "";
                string bookTitle = selectedRow.Cells["Title"].Value?.ToString() ?? "";

                // Check if book is available
                if (bookStatus != "Available")
                {
                    MessageBox.Show("This book is currently not available for borrowing.", "Book Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirm borrow action
                var result = MessageBox.Show(
                    $"Do you want to borrow '{bookTitle}'?\n\nDue date will be 3 days from today.",
                    "Confirm Borrow",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // 1. Update book status to 'Borrowed'
                        string updateBookQuery = "UPDATE books SET Status = 'Borrowed' WHERE book_id = @bookId";
                        using (MySqlCommand cmd = new MySqlCommand(updateBookQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@bookId", bookId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Insert borrow record
                        DateTime borrowDate = DateTime.Now.Date; // Use Date only to avoid time portion
                        DateTime dueDate = borrowDate.AddDays(3); // 3 days borrowing period

                        string insertBorrowQuery = @"INSERT INTO borrow_records 
                            (book_id, student_id, borrow_date, due_date, status) 
                            VALUES (@bookId, @studentId, @borrowDate, @dueDate, 'borrowed')";

                        long borrowId;
                        using (MySqlCommand cmd = new MySqlCommand(insertBorrowQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@bookId", bookId);
                            cmd.Parameters.AddWithValue("@studentId", currentStudentId);
                            cmd.Parameters.AddWithValue("@borrowDate", borrowDate);
                            cmd.Parameters.AddWithValue("@dueDate", dueDate);
                            cmd.ExecuteNonQuery();
                            borrowId = cmd.LastInsertedId;
                        }

                        // 3. Insert payment record (initially unpaid with 0 penalty)
                        string insertPaymentQuery = @"INSERT INTO payments 
                            (borrow_id, student_id, book_id, penalty_amount, amount_paid, payment_status) 
                            VALUES (@borrowId, @studentId, @bookId, 0.00, 0.00, 'unpaid')";

                        using (MySqlCommand cmd = new MySqlCommand(insertPaymentQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@borrowId", borrowId);
                            cmd.Parameters.AddWithValue("@studentId", currentStudentId);
                            cmd.Parameters.AddWithValue("@bookId", bookId);
                            cmd.ExecuteNonQuery();
                        }

                        // Commit transaction
                        transaction.Commit();

                        MessageBox.Show(
                            $"Book borrowed successfully!\n\nTitle: {bookTitle}\nBorrow Date: {borrowDate.ToShortDateString()}\nDue Date: {dueDate.ToShortDateString()}",
                            "Borrow Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Refresh the books grid
                        StudentDashboard_Load(sender, e);

                        // Clear preview textboxes
                        ClearPreviewFields();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Transaction failed: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error borrowing book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (grdBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book from the list to preview.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get the selected row
                DataGridViewRow selectedRow = grdBooks.SelectedRows[0];

                // Populate the textboxes with the selected book information
                txtTitle.Text = selectedRow.Cells["Title"].Value?.ToString() ?? "";
                txtPublisher.Text = selectedRow.Cells["Publisher"].Value?.ToString() ?? "";
                txtCategory.Text = selectedRow.Cells["Category"].Value?.ToString() ?? "";
                txtAuthor.Text = selectedRow.Cells["Author"].Value?.ToString() ?? "";
                txtYear.Text = selectedRow.Cells["Year_Published"].Value?.ToString() ?? "";
                txtStatus.Text = selectedRow.Cells["Status"].Value?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading book details: " + ex.Message + "\nPlease check if the column names match your database.", "Preview Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPreviewFields()
        {
            txtTitle.Clear();
            txtPublisher.Clear();
            txtCategory.Clear();
            txtAuthor.Clear();
            txtYear.Clear();
            txtStatus.Clear();
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            StudentReturn returnForm = new StudentReturn(currentStudentId, currentStudentName);
            returnForm.ShowDialog();

            StudentDashboard_Load(sender, e);
        }
    }
}
