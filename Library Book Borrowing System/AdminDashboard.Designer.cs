namespace Library_Book_Borrowing_System
{
    partial class AdminDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminDashboard));
            btnExit = new Button();
            panel1 = new Panel();
            btnClose = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btnLogOut = new Button();
            btnRecords = new Button();
            btnPayments = new Button();
            btnStudents = new Button();
            btnLogin = new Button();
            label1 = new Label();
            groupBox1 = new GroupBox();
            txtBookID = new TextBox();
            label9 = new Label();
            btnDelete = new Button();
            txtISBN = new TextBox();
            label10 = new Label();
            btnAdd = new Button();
            txtYear = new TextBox();
            label8 = new Label();
            txtAuthor = new TextBox();
            label7 = new Label();
            txtCategory = new TextBox();
            label6 = new Label();
            txtPublisher = new TextBox();
            label5 = new Label();
            txtTitle = new TextBox();
            pictureBox3 = new PictureBox();
            label4 = new Label();
            btnSearch = new PictureBox();
            txtSearchTitle = new TextBox();
            label3 = new Label();
            grdBooks = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnSearch).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdBooks).BeginInit();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.BackColor = Color.FromArgb(10, 83, 149);
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonFace;
            btnExit.Location = new Point(1742, -40);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(48, 23);
            btnExit.TabIndex = 0;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 83, 149);
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnExit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(190, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(910, 49);
            panel1.TabIndex = 6;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.None;
            btnClose.BackColor = Color.FromArgb(10, 83, 149);
            btnClose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ButtonFace;
            btnClose.Location = new Point(850, 14);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(48, 23);
            btnClose.TabIndex = 8;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click_1;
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
            panel2.Controls.Add(btnStudents);
            panel2.Controls.Add(btnLogin);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(190, 600);
            panel2.TabIndex = 7;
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
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(10, 83, 149);
            btnLogin.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ControlLight;
            btnLogin.Location = new Point(27, 159);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(139, 45);
            btnLogin.TabIndex = 11;
            btnLogin.Text = "Manage Books";
            btnLogin.UseVisualStyleBackColor = false;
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
            // groupBox1
            // 
            groupBox1.Controls.Add(txtBookID);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(txtISBN);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(txtYear);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtAuthor);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtCategory);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtPublisher);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(208, 361);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(853, 227);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Preview";
            // 
            // txtBookID
            // 
            txtBookID.Location = new Point(602, 128);
            txtBookID.Name = "txtBookID";
            txtBookID.Size = new Size(190, 29);
            txtBookID.TabIndex = 35;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(529, 132);
            label9.Name = "label9";
            label9.Size = new Size(67, 20);
            label9.TabIndex = 34;
            label9.Text = "Book ID:";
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
            // txtISBN
            // 
            txtISBN.Location = new Point(235, 169);
            txtISBN.Name = "txtISBN";
            txtISBN.Size = new Size(210, 29);
            txtISBN.TabIndex = 31;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(183, 173);
            label10.Name = "label10";
            label10.Size = new Size(46, 20);
            label10.TabIndex = 30;
            label10.Text = "ISBN:";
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
            // txtYear
            // 
            txtYear.Location = new Point(602, 79);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(190, 29);
            txtYear.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(482, 85);
            label8.Name = "label8";
            label8.Size = new Size(114, 20);
            label8.TabIndex = 26;
            label8.Text = "Year Published:";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(602, 29);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(190, 29);
            txtAuthor.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(534, 38);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 24;
            label7.Text = "Author:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(235, 128);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(210, 29);
            txtCategory.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(155, 132);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 22;
            label6.Text = "Category:";
            // 
            // txtPublisher
            // 
            txtPublisher.Location = new Point(235, 80);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(210, 29);
            txtPublisher.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(153, 83);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 20;
            label5.Text = "Publisher:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(235, 29);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(210, 29);
            txtTitle.TabIndex = 19;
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
            label4.Location = new Point(187, 38);
            label4.Name = "label4";
            label4.Size = new Size(42, 20);
            label4.TabIndex = 0;
            label4.Text = "Title:";
            // 
            // btnSearch
            // 
            btnSearch.Image = Properties.Resources.searh_icon;
            btnSearch.Location = new Point(800, 65);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(28, 32);
            btnSearch.SizeMode = PictureBoxSizeMode.Zoom;
            btnSearch.TabIndex = 14;
            btnSearch.TabStop = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearchTitle
            // 
            txtSearchTitle.Location = new Point(831, 69);
            txtSearchTitle.Name = "txtSearchTitle";
            txtSearchTitle.Size = new Size(230, 23);
            txtSearchTitle.TabIndex = 13;
            txtSearchTitle.Text = "Search Book Title";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(206, 68);
            label3.Name = "label3";
            label3.Size = new Size(175, 30);
            label3.TabIndex = 12;
            label3.Text = "Books Inventory";
            // 
            // grdBooks
            // 
            grdBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdBooks.Location = new Point(208, 108);
            grdBooks.Name = "grdBooks";
            grdBooks.Size = new Size(853, 229);
            grdBooks.TabIndex = 11;
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(groupBox1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearchTitle);
            Controls.Add(label3);
            Controls.Add(grdBooks);
            Controls.Add(panel1);
            Controls.Add(panel2);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AdminDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AdminDashboard";
            Load += AdminDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnSearch).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Panel panel1;
        private Label label2;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Button btnRecords;
        private Button btnPayments;
        private Button btnStudents;
        private Button btnLogin;
        private Label label1;
        private Button btnLogOut;
        private Button btnClose;
        private GroupBox groupBox1;
        private Button btnAdd;
        private TextBox txtYear;
        private Label label8;
        private TextBox txtAuthor;
        private Label label7;
        private TextBox txtCategory;
        private Label label6;
        private TextBox txtPublisher;
        private Label label5;
        private TextBox txtTitle;
        private PictureBox pictureBox3;
        private Label label4;
        private PictureBox btnSearch;
        private TextBox txtSearchTitle;
        private Label label3;
        private DataGridView grdBooks;
        private TextBox txtISBN;
        private Label label10;
        private Button btnDelete;
        private TextBox txtBookID;
        private Label label9;
    }
}