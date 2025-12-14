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

namespace Library_Book_Borrowing_System
{
    public partial class StudentReturn : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=123;database=library_db; port=3306";
        private int currentStudentId;
        private string currentStudentName;
        private const decimal PENALTY_PER_DAY = 50.00m; // ₱50 per day overdue

        public StudentReturn(int studentId, string fullName)
        {
            InitializeComponent();
            currentStudentId = studentId;
            currentStudentName = fullName;
            LoadStudentInfo();
            LoadBorrowedBooks();
            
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

        private void LoadStudentInfo()
        {
            // Extract first name from full name and update the welcome label
            string firstName = currentStudentName.Split(' ')[0];
            label1.Text = $"Welcome, {firstName}";
        }

        private void LoadBorrowedBooks()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    // Query to get borrowed books for the current student
                    string query = @"SELECT 
                        br.borrow_id,
                        b.book_id,
                        b.Title,
                        b.Author,
                        br.borrow_date,
                        br.due_date,
                        br.status,
                        CASE 
                            WHEN CURDATE() > br.due_date AND br.status = 'borrowed' THEN 'Overdue'
                            ELSE 'On Time'
                        END as return_status
                    FROM borrow_records br
                    INNER JOIN books b ON br.book_id = b.book_id
                    WHERE br.student_id = @studentId 
                    AND br.status = 'borrowed'
                    ORDER BY br.borrow_date DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", currentStudentId);

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        grdBorrowedBooks.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("You don't have any borrowed books to return.", "No Borrowed Books", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading borrowed books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClosed_Click(object sender, EventArgs e)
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

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

            if (result == DialogResult.Yes)
            {
                // Close this form first
                this.Close();

                // Find and close the StudentDashboard
                foreach (Form form in Application.OpenForms)
                {
                    if (form is StudentDashboard)
                    {
                        form.Close();
                        break;
                    }
                }

                // Find the hidden LoginForm and show it
                foreach (Form form in Application.OpenForms)
                {
                    if (form is LoginForm loginForm)
                    {
                        loginForm.Show();
                        loginForm.BringToFront();
                        return;
                    }
                }

                // If LoginForm not found, create a new one
                LoginForm newLoginForm = new LoginForm();
                newLoginForm.Show();
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            StudentDashboard dashboardForm = new StudentDashboard(currentStudentId, currentStudentName);
            dashboardForm.Show();
            this.Close();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearchTitle.Text.Trim();

            // If search text is empty, reload all borrowed books
            if (string.IsNullOrWhiteSpace(searchText) || searchText == "Search Book Title")
            {
                LoadBorrowedBooks();
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT 
                        br.borrow_id,
                        b.book_id,
                        b.Title,
                        b.Author,
                        br.borrow_date,
                        br.due_date,
                        br.status,
                        CASE 
                            WHEN CURDATE() > br.due_date AND br.status = 'borrowed' THEN 'Overdue'
                            ELSE 'On Time'
                        END as return_status
                    FROM borrow_records br
                    INNER JOIN books b ON br.book_id = b.book_id
                    WHERE br.student_id = @studentId 
                    AND br.status = 'borrowed'
                    AND b.Title LIKE @searchText
                    ORDER BY br.borrow_date DESC";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@studentId", currentStudentId);
                        cmd.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        grdBorrowedBooks.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No borrowed books found matching your search.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching books: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnView_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (grdBorrowedBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a borrowed book from the list.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Get the selected row
                DataGridViewRow selectedRow = grdBorrowedBooks.SelectedRows[0];

                // Populate the textboxes with the selected book information
                txtTitle.Text = selectedRow.Cells["Title"].Value?.ToString() ?? "";
                txtBorrowDate.Text = Convert.ToDateTime(selectedRow.Cells["borrow_date"].Value).ToShortDateString();
                txtDueDate.Text = Convert.ToDateTime(selectedRow.Cells["due_date"].Value).ToShortDateString();

                // Get the status from borrow_records table
                string borrowStatus = selectedRow.Cells["status"].Value?.ToString() ?? "";

                // Calculate penalty if overdue
                DateTime dueDate = Convert.ToDateTime(selectedRow.Cells["due_date"].Value);
                DateTime today = DateTime.Now.Date;
                string returnStatus = selectedRow.Cells["return_status"].Value?.ToString() ?? "";

                if (today > dueDate && borrowStatus == "borrowed")
                {
                    // Calculate days overdue
                    int daysOverdue = (today - dueDate).Days;
                    decimal penalty = daysOverdue * PENALTY_PER_DAY;

                    // Show status as borrowed with overdue information
                    txtStatus.Text = $"{borrowStatus} (Overdue by {daysOverdue} day(s))";
                    txtStatus.ForeColor = Color.Red;
                    txtPenalty.Text = $"₱{penalty:N2}";
                    txtPenalty.ForeColor = Color.Red;
                }
                else if (borrowStatus == "borrowed")
                {
                    // Book is borrowed but not overdue
                    txtStatus.Text = borrowStatus;
                    txtStatus.ForeColor = Color.Green;
                    txtPenalty.Text = "₱0.00";
                    txtPenalty.ForeColor = Color.Green;
                }
                else
                {
                    // Other status (returned, overdue, etc.)
                    txtStatus.Text = borrowStatus;
                    txtStatus.ForeColor = Color.Black;
                    txtPenalty.Text = "₱0.00";
                    txtPenalty.ForeColor = Color.Black;
                }

                // Make textboxes read-only
                txtTitle.ReadOnly = true;
                txtBorrowDate.ReadOnly = true;
                txtDueDate.ReadOnly = true;
                txtStatus.ReadOnly = true;
                txtPenalty.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading book details: " + ex.Message, "Preview Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (grdBorrowedBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a borrowed book to return.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = grdBorrowedBooks.SelectedRows[0];
                int borrowId = Convert.ToInt32(selectedRow.Cells["borrow_id"].Value);
                int bookId = Convert.ToInt32(selectedRow.Cells["book_id"].Value);
                string bookTitle = selectedRow.Cells["Title"].Value?.ToString() ?? "";
                DateTime dueDate = Convert.ToDateTime(selectedRow.Cells["due_date"].Value);
                DateTime today = DateTime.Now.Date;

                // Check if book is overdue
                bool isOverdue = today > dueDate;
                decimal penaltyAmount = 0;

                if (isOverdue)
                {
                    int daysOverdue = (today - dueDate).Days;
                    penaltyAmount = daysOverdue * PENALTY_PER_DAY;

                    // Check if penalty has been paid
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string checkPaymentQuery = @"SELECT payment_status, penalty_amount, amount_paid 
                                                     FROM payments 
                                                     WHERE borrow_id = @borrowId";

                        using (MySqlCommand cmd = new MySqlCommand(checkPaymentQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@borrowId", borrowId);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string paymentStatus = reader.GetString("payment_status");
                                    decimal storedPenalty = reader.GetDecimal("penalty_amount");
                                    decimal amountPaid = reader.GetDecimal("amount_paid");

                                    // Check if payment is not fully paid
                                    if (paymentStatus != "paid")
                                    {
                                        MessageBox.Show(
                                            $"This book is overdue by {daysOverdue} day(s).\n\n" +
                                            $"Penalty: ₱{penaltyAmount:N2}\n" +
                                            $"Amount Paid: ₱{amountPaid:N2}\n\n" +
                                            $"Please settle the penalty before returning the book.",
                                            "Payment Required",
                                            MessageBoxButtons.OK,
                                            MessageBoxIcon.Warning);
                                        return;
                                    }
                                }
                            }
                        }
                    }
                }

                // Confirm return
                var result = MessageBox.Show(
                    $"Are you sure you want to return '{bookTitle}'?",
                    "Confirm Return",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Process the return
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // 1. Update borrow_records - set status to 'returned' and return_date
                        string updateBorrowQuery = @"UPDATE borrow_records 
                                                     SET status = 'returned', 
                                                         return_date = @returnDate 
                                                     WHERE borrow_id = @borrowId";

                        using (MySqlCommand cmd = new MySqlCommand(updateBorrowQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@returnDate", today);
                            cmd.Parameters.AddWithValue("@borrowId", borrowId);
                            cmd.ExecuteNonQuery();
                        }

                        // 2. Update book status to 'Available'
                        string updateBookQuery = @"UPDATE books 
                                                   SET Status = 'Available' 
                                                   WHERE book_id = @bookId";

                        using (MySqlCommand cmd = new MySqlCommand(updateBookQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@bookId", bookId);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Update payment record if there was a penalty
                        if (isOverdue)
                        {
                            string updatePaymentQuery = @"UPDATE payments 
                                                          SET penalty_amount = @penalty 
                                                          WHERE borrow_id = @borrowId";

                            using (MySqlCommand cmd = new MySqlCommand(updatePaymentQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@penalty", penaltyAmount);
                                cmd.Parameters.AddWithValue("@borrowId", borrowId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Commit transaction
                        transaction.Commit();

                        MessageBox.Show(
                            $"Book returned successfully!\n\nTitle: {bookTitle}\nReturn Date: {today.ToShortDateString()}",
                            "Return Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Refresh the borrowed books grid
                        LoadBorrowedBooks();

                        // Clear the preview fields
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
                MessageBox.Show("Error returning book: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPreviewFields()
        {
            txtTitle.Clear();
            txtBorrowDate.Clear();
            txtDueDate.Clear();
            txtStatus.Clear();
            txtPenalty.Clear();
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            // Check if a row is selected
            if (grdBorrowedBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a borrowed book to pay the penalty.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if penalty amount is displayed
            if (string.IsNullOrWhiteSpace(txtPenalty.Text) || txtPenalty.Text == "₱0.00")
            {
                MessageBox.Show("There is no penalty to pay for this book.", "No Penalty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DataGridViewRow selectedRow = grdBorrowedBooks.SelectedRows[0];
                int borrowId = Convert.ToInt32(selectedRow.Cells["borrow_id"].Value);
                string bookTitle = selectedRow.Cells["Title"].Value?.ToString() ?? "";
                DateTime dueDate = Convert.ToDateTime(selectedRow.Cells["due_date"].Value);
                DateTime today = DateTime.Now.Date;

                // Calculate penalty
                int daysOverdue = (today - dueDate).Days;
                decimal penaltyAmount = daysOverdue * PENALTY_PER_DAY;

                // Confirm payment
                var result = MessageBox.Show(
                    $"Book: {bookTitle}\n" +
                    $"Days Overdue: {daysOverdue}\n" +
                    $"Penalty Amount: ₱{penaltyAmount:N2}\n\n" +
                    $"Do you confirm payment of this penalty?",
                    "Confirm Payment",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;

                // Process payment
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlTransaction transaction = conn.BeginTransaction();

                    try
                    {
                        // Update payment record
                        string updatePaymentQuery = @"UPDATE payments 
                                                      SET penalty_amount = @penalty,
                                                          amount_paid = @penalty,
                                                          payment_status = 'paid',
                                                          payment_date = NOW()
                                                      WHERE borrow_id = @borrowId";

                        using (MySqlCommand cmd = new MySqlCommand(updatePaymentQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@penalty", penaltyAmount);
                            cmd.Parameters.AddWithValue("@borrowId", borrowId);
                            cmd.ExecuteNonQuery();
                        }

                        // Commit transaction
                        transaction.Commit();

                        MessageBox.Show(
                            $"Payment successful!\n\n" +
                            $"Book: {bookTitle}\n" +
                            $"Amount Paid: ₱{penaltyAmount:N2}\n" +
                            $"Payment Date: {today.ToShortDateString()}\n\n" +
                            $"You can now return the book.",
                            "Payment Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Update the status text to show payment completed
                        txtStatus.Text = "borrowed (Payment Completed)";
                        txtStatus.ForeColor = Color.Green;

                        // Refresh the borrowed books grid
                        LoadBorrowedBooks();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("Payment transaction failed: " + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error processing payment: " + ex.Message, "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
