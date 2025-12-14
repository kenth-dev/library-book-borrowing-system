namespace Library_Book_Borrowing_System
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            btnExit = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            cboChoice = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            chkShowPword = new CheckBox();
            btnLogin = new Button();
            label5 = new Label();
            label6 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(177, 85);
            label1.Name = "label1";
            label1.Size = new Size(109, 37);
            label1.TabIndex = 0;
            label1.Text = "Library";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 83, 149);
            panel1.Controls.Add(btnExit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(374, 49);
            panel1.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.BackColor = Color.FromArgb(10, 83, 149);
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonFace;
            btnExit.Location = new Point(314, 12);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(48, 23);
            btnExit.TabIndex = 0;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(77, 233);
            label2.Name = "label2";
            label2.Size = new Size(93, 28);
            label2.TabIndex = 2;
            label2.Text = "Login as:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.USLT_LOGO;
            pictureBox1.Location = new Point(45, 87);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(140, 123);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // cboChoice
            // 
            cboChoice.DropDownStyle = ComboBoxStyle.DropDownList;
            cboChoice.FormattingEnabled = true;
            cboChoice.Items.AddRange(new object[] { "Student", "Admin" });
            cboChoice.Location = new Point(176, 238);
            cboChoice.Name = "cboChoice";
            cboChoice.Size = new Size(110, 23);
            cboChoice.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(53, 296);
            label3.Name = "label3";
            label3.Size = new Size(78, 20);
            label3.TabIndex = 5;
            label3.Text = "Username:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(53, 358);
            label4.Name = "label4";
            label4.Size = new Size(73, 20);
            label4.TabIndex = 6;
            label4.Text = "Password:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(53, 319);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(276, 23);
            txtUsername.TabIndex = 7;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(53, 381);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(276, 23);
            txtPassword.TabIndex = 8;
            // 
            // chkShowPword
            // 
            chkShowPword.AutoSize = true;
            chkShowPword.Location = new Point(221, 410);
            chkShowPword.Name = "chkShowPword";
            chkShowPword.Size = new Size(108, 19);
            chkShowPword.TabIndex = 9;
            chkShowPword.Text = "Show Password";
            chkShowPword.UseVisualStyleBackColor = true;
            chkShowPword.CheckedChanged += chkShowPword_CheckedChanged_1;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(10, 83, 149);
            btnLogin.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ControlLight;
            btnLogin.Location = new Point(116, 461);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(139, 45);
            btnLogin.TabIndex = 10;
            btnLogin.Text = "Log in";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(176, 122);
            label5.Name = "label5";
            label5.Size = new Size(153, 37);
            label5.TabIndex = 11;
            label5.Text = "Borrowing";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(176, 159);
            label6.Name = "label6";
            label6.Size = new Size(109, 37);
            label6.TabIndex = 12;
            label6.Text = "System";
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(374, 576);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(btnLogin);
            Controls.Add(chkShowPword);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(cboChoice);
            Controls.Add(pictureBox1);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Button btnExit;
        private Label label2;
        private PictureBox pictureBox1;
        private ComboBox cboChoice;
        private Label label3;
        private Label label4;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkShowPword;
        private Button btnLogin;
        private Label label5;
        private Label label6;
    }
}
