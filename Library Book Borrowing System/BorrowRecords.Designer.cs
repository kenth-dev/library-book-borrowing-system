namespace Library_Book_Borrowing_System
{
    partial class BorrowRecords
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BorrowRecords));
            btnDashboard = new Button();
            btnExit = new Button();
            panel1 = new Panel();
            btnexit1 = new Button();
            label2 = new Label();
            btnStudents = new Button();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btnLogOut = new Button();
            button3 = new Button();
            btnPayments = new Button();
            label1 = new Label();
            txtSearchStudent = new TextBox();
            label3 = new Label();
            grdBorrowRecords = new DataGridView();
            btnSearch = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdBorrowRecords).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnSearch).BeginInit();
            SuspendLayout();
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
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.BackColor = Color.FromArgb(10, 83, 149);
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonFace;
            btnExit.Location = new Point(2807, -118);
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
            panel1.TabIndex = 29;
            // 
            // btnexit1
            // 
            btnexit1.Anchor = AnchorStyles.None;
            btnexit1.BackColor = Color.FromArgb(10, 83, 149);
            btnexit1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnexit1.ForeColor = SystemColors.ButtonFace;
            btnexit1.Location = new Point(850, 12);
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
            // btnStudents
            // 
            btnStudents.BackColor = Color.FromArgb(10, 83, 149);
            btnStudents.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStudents.ForeColor = SystemColors.ControlLight;
            btnStudents.Location = new Point(27, 222);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(139, 45);
            btnStudents.TabIndex = 12;
            btnStudents.Text = "Manage Students";
            btnStudents.UseVisualStyleBackColor = false;
            btnStudents.Click += btnStudents_Click;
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
            panel2.Controls.Add(button3);
            panel2.Controls.Add(btnPayments);
            panel2.Controls.Add(btnStudents);
            panel2.Controls.Add(btnDashboard);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(190, 600);
            panel2.TabIndex = 30;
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
            // button3
            // 
            button3.BackColor = Color.FromArgb(10, 83, 149);
            button3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = SystemColors.ControlLight;
            button3.Location = new Point(27, 352);
            button3.Name = "button3";
            button3.Size = new Size(139, 45);
            button3.TabIndex = 14;
            button3.Text = "Records";
            button3.UseVisualStyleBackColor = false;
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
            // txtSearchStudent
            // 
            txtSearchStudent.Location = new Point(831, 59);
            txtSearchStudent.Name = "txtSearchStudent";
            txtSearchStudent.Size = new Size(230, 23);
            txtSearchStudent.TabIndex = 33;
            txtSearchStudent.Text = "Search Records";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(206, 59);
            label3.Name = "label3";
            label3.Size = new Size(169, 30);
            label3.TabIndex = 32;
            label3.Text = "Borrow Records";
            // 
            // grdBorrowRecords
            // 
            grdBorrowRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdBorrowRecords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdBorrowRecords.Location = new Point(208, 98);
            grdBorrowRecords.Name = "grdBorrowRecords";
            grdBorrowRecords.Size = new Size(853, 475);
            grdBorrowRecords.TabIndex = 31;
            // 
            // btnSearch
            // 
            btnSearch.Image = Properties.Resources.searh_icon;
            btnSearch.Location = new Point(800, 55);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(28, 32);
            btnSearch.SizeMode = PictureBoxSizeMode.Zoom;
            btnSearch.TabIndex = 34;
            btnSearch.TabStop = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // BorrowRecords
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(panel1);
            Controls.Add(panel2);
            Controls.Add(txtSearchStudent);
            Controls.Add(label3);
            Controls.Add(grdBorrowRecords);
            Controls.Add(btnSearch);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BorrowRecords";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BorrowRecords";
            Load += BorrowRecords_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdBorrowRecords).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnSearch).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnDashboard;
        private Button btnExit;
        private Panel panel1;
        private Button btnexit1;
        private Label label2;
        private Button btnStudents;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Button btnLogOut;
        private Button button3;
        private Button btnPayments;
        private Label label1;
        private TextBox txtSearchStudent;
        private Label label3;
        private DataGridView grdBorrowRecords;
        private PictureBox btnSearch;
    }
}