namespace Library_Book_Borrowing_System
{
    partial class ManageStudents
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageStudents));
            btnSearch = new PictureBox();
            txtSearchStudent = new TextBox();
            label3 = new Label();
            grdStudents = new DataGridView();
            txtStudentId = new TextBox();
            label9 = new Label();
            btnDelete = new Button();
            groupBox1 = new GroupBox();
            txtYearLvl = new TextBox();
            label10 = new Label();
            btnAdd = new Button();
            txtEmail = new TextBox();
            label8 = new Label();
            txtContact = new TextBox();
            label7 = new Label();
            txtCourse = new TextBox();
            label6 = new Label();
            txtLname = new TextBox();
            label5 = new Label();
            txtFname = new TextBox();
            pictureBox3 = new PictureBox();
            label4 = new Label();
            btnDashboard = new Button();
            label1 = new Label();
            btnExit = new Button();
            panel1 = new Panel();
            btnexit1 = new Button();
            label2 = new Label();
            button1 = new Button();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btnLogOut = new Button();
            btnRecords = new Button();
            btnPayments = new Button();
            ((System.ComponentModel.ISupportInitialize)btnSearch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdStudents).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnSearch
            // 
            btnSearch.Image = Properties.Resources.searh_icon;
            btnSearch.Location = new Point(800, 59);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(28, 32);
            btnSearch.SizeMode = PictureBoxSizeMode.Zoom;
            btnSearch.TabIndex = 21;
            btnSearch.TabStop = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearchStudent
            // 
            txtSearchStudent.Location = new Point(831, 63);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.Size = new Size(230, 23);
            txtSearchStudent.TabIndex = 20;
            txtSearchStudent.Text = "Search Student ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(206, 62);
            label3.Name = "label3";
            label3.Size = new Size(175, 30);
            label3.TabIndex = 19;
            label3.Text = "Students Record";
            // 
            // grdStudents
            // 
            grdStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdStudents.Location = new Point(208, 102);
            grdStudents.Name = "grdStudents";
            grdStudents.Size = new Size(853, 229);
            grdStudents.TabIndex = 18;
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(602, 133);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(190, 29);
            txtStudentId.TabIndex = 35;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(511, 137);
            label9.Name = "label9";
            label9.Size = new Size(85, 20);
            label9.TabIndex = 34;
            label9.Text = "Student ID:";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(10, 83, 149);
            btnDelete.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ControlLight;
            btnDelete.Location = new Point(686, 172);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 40);
            btnDelete.TabIndex = 33;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtStudentId);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(txtYearLvl);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(txtEmail);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtContact);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtCourse);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtLname);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtFname);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(208, 355);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(853, 233);
            groupBox1.TabIndex = 22;
            groupBox1.TabStop = false;
            groupBox1.Text = "Student Profile";
            // 
            // txtYearLvl
            // 
            txtYearLvl.Location = new Point(235, 169);
            txtYearLvl.Name = "txtYearLvl";
            txtYearLvl.Size = new Size(210, 29);
            txtYearLvl.TabIndex = 31;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(149, 173);
            label10.Name = "label10";
            label10.Size = new Size(82, 20);
            label10.TabIndex = 30;
            label10.Text = "Year Level:";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(10, 83, 149);
            btnAdd.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = SystemColors.ControlLight;
            btnAdd.Location = new Point(561, 172);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(106, 40);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(602, 84);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(190, 29);
            txtEmail.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(546, 89);
            label8.Name = "label8";
            label8.Size = new Size(50, 20);
            label8.TabIndex = 26;
            label8.Text = "Email:";
            // 
            // txtContact
            // 
            txtContact.Location = new Point(602, 34);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(190, 29);
            txtContact.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(531, 38);
            label7.Name = "label7";
            label7.Size = new Size(65, 20);
            label7.TabIndex = 24;
            label7.Text = "Contact:";
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(235, 128);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(210, 29);
            txtCourse.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(169, 132);
            label6.Name = "label6";
            label6.Size = new Size(60, 20);
            label6.TabIndex = 22;
            label6.Text = "Course:";
            // 
            // txtLname
            // 
            txtLname.Location = new Point(235, 80);
            txtLname.Name = "txtLname";
            txtLname.Size = new Size(210, 29);
            txtLname.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(145, 84);
            label5.Name = "label5";
            label5.Size = new Size(84, 20);
            label5.TabIndex = 20;
            label5.Text = "Last Name:";
            // 
            // txtFname
            // 
            txtFname.Location = new Point(237, 34);
            txtFname.Name = "txtFname";
            txtFname.Size = new Size(210, 29);
            txtFname.TabIndex = 19;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.Fixed3D;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(16, 38);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(115, 160);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 18;
            pictureBox3.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(144, 38);
            label4.Name = "label4";
            label4.Size = new Size(87, 20);
            label4.TabIndex = 0;
            label4.Text = "First Name:";
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(10, 83, 149);
            btnDashboard.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = SystemColors.ControlLight;
            btnDashboard.Location = new Point(27, 159);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(139, 45);
            btnDashboard.TabIndex = 11;
            btnDashboard.Text = "Manage Books";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(12, 107);
            label1.Name = "label1";
            label1.Size = new Size(135, 21);
            label1.TabIndex = 5;
            label1.Text = "Welcome, Admin";
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.BackColor = Color.FromArgb(10, 83, 149);
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonFace;
            btnExit.Location = new Point(2097, -66);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(48, 23);
            btnExit.TabIndex = 0;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 83, 149);
            panel1.Controls.Add(btnexit1);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnExit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(190, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(910, 49);
            panel1.TabIndex = 16;
            // 
            // btnexit1
            // 
            btnexit1.Anchor = AnchorStyles.None;
            btnexit1.BackColor = Color.FromArgb(10, 83, 149);
            btnexit1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnexit1.ForeColor = SystemColors.ButtonFace;
            btnexit1.Location = new Point(850, 14);
            btnexit1.Name = "btnexit1";
            btnexit1.Size = new Size(48, 23);
            btnexit1.TabIndex = 36;
            btnexit1.Text = "X";
            btnexit1.UseVisualStyleBackColor = false;
            btnexit1.Click += btnexit1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(14, 9);
            label2.Name = "label2";
            label2.Size = new Size(309, 28);
            label2.TabIndex = 4;
            label2.Text = "Library Borrowing System | USLT";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(10, 83, 149);
            button1.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ControlLight;
            button1.Location = new Point(27, 222);
            button1.Name = "button1";
            button1.Size = new Size(139, 45);
            button1.TabIndex = 12;
            button1.Text = "Manage Students";
            button1.UseVisualStyleBackColor = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.Fixed3D;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(48, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(93, 78);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(10, 83, 149);
            panel2.Controls.Add(btnLogOut);
            panel2.Controls.Add(btnRecords);
            panel2.Controls.Add(btnPayments);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(btnDashboard);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(190, 600);
            panel2.TabIndex = 17;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.FromArgb(10, 83, 149);
            btnLogOut.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogOut.ForeColor = SystemColors.ControlLight;
            btnLogOut.Image = (Image)resources.GetObject("btnLogOut.Image");
            btnLogOut.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogOut.Location = new Point(27, 543);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(139, 45);
            btnLogOut.TabIndex = 16;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // btnRecords
            // 
            btnRecords.BackColor = Color.FromArgb(10, 83, 149);
            btnRecords.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRecords.ForeColor = SystemColors.ControlLight;
            btnRecords.Location = new Point(27, 352);
            btnRecords.Name = "btnRecords";
            btnRecords.Size = new Size(139, 45);
            btnRecords.TabIndex = 14;
            btnRecords.Text = "Records";
            btnRecords.UseVisualStyleBackColor = false;
            btnRecords.Click += btnRecords_Click;
            // 
            // btnPayments
            // 
            btnPayments.BackColor = Color.FromArgb(10, 83, 149);
            btnPayments.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayments.ForeColor = SystemColors.ControlLight;
            btnPayments.Location = new Point(27, 287);
            btnPayments.Name = "btnPayments";
            btnPayments.Size = new Size(139, 45);
            btnPayments.TabIndex = 13;
            btnPayments.Text = "View Payments";
            btnPayments.UseVisualStyleBackColor = false;
            btnPayments.Click += btnPayments_Click;
            // 
            // ManageStudents
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchStudent);
            Controls.Add(label3);
            Controls.Add(grdStudents);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ManageStudents";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ManageStudents";
            Load += ManageStudents_Load;
            ((System.ComponentModel.ISupportInitialize)btnSearch).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdStudents).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox btnSearch;
        private TextBox txtSearchStudent;
        private Label label3;
        private DataGridView grdStudents;
        private TextBox txtStudentId;
        private Label label9;
        private Button btnDelete;
        private GroupBox groupBox1;
        private TextBox txtYearLvl;
        private Label label10;
        private Button btnAdd;
        private TextBox txtEmail;
        private Label label8;
        private TextBox txtContact;
        private Label label7;
        private TextBox txtCourse;
        private Label label6;
        private TextBox txtLname;
        private Label label5;
        private TextBox txtFname;
        private PictureBox pictureBox3;
        private Label label4;
        private Button btnDashboard;
        private Label label1;
        private Button btnExit;
        private Panel panel1;
        private Label label2;
        private Button button1;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Button btnLogOut;
        private Button btnRecords;
        private Button btnPayments;
        private Button btnexit1;
    }
}