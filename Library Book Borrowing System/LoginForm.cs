using MySql.Data.MySqlClient;

namespace Library_Book_Borrowing_System
{
    public partial class LoginForm : Form
    {
        string connectionString = "server=localhost;uid=root;pwd=123;database=library_db; port=3306";

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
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

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Check if login type is selected
            if (cboChoice.SelectedItem == null)
            {
                MessageBox.Show("Please select a login type.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check if username and password are entered
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Please enter a username.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter a password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string choice = cboChoice.SelectedItem.ToString();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (choice == "Admin")
            {
                // Authenticate admin from database
                var adminInfo = AuthenticateAdmin(username, password);
                
                if (adminInfo.HasValue)
                {
                    this.Hide();
                    AdminDashboard adminDashboard = new AdminDashboard(adminInfo.Value.adminId, adminInfo.Value.fullName);
                    adminDashboard.Show();
                }
                else
                {
                    MessageBox.Show("Invalid admin credentials.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (choice == "Student")
            {
                // Authenticate student using email and password
                var studentInfo = AuthenticateStudent(username, password);
                
                if (studentInfo.HasValue)
                {
                    this.Hide();
                    StudentDashboard studentDashboard = new StudentDashboard(studentInfo.Value.studentId, studentInfo.Value.fullName);
                    studentDashboard.Show();
                }
                else
                {
                    MessageBox.Show("Invalid student credentials. Please use your USLT email.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private (int adminId, string fullName)? AuthenticateAdmin(string username, string password)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT admin_id, full_name FROM admins WHERE username = @username AND password = @password";
                    
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);
                        
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int adminId = reader.GetInt32("admin_id");
                                string fullName = reader.GetString("full_name");
                                
                                return (adminId, fullName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return null;
        }

        private (int studentId, string fullName)? AuthenticateStudent(string email, string password)
        {
            // Check if password is correct (all students use "uslt")
            if (password != "uslt")
            {
                return null;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT student_id, first_name, last_name FROM students WHERE email = @email";
                    
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@email", email);
                        
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int studentId = reader.GetInt32("student_id");
                                string firstName = reader.GetString("first_name");
                                string lastName = reader.GetString("last_name");
                                string fullName = $"{firstName} {lastName}";
                                
                                return (studentId, fullName);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
            return null;
        }

        private void chkShowPword_CheckedChanged_1(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = chkShowPword.Checked ? '\0' : '*';
        }
    }
}
