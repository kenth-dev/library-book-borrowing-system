namespace Library_Book_Borrowing_System
{
    partial class StudentDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentDashboard));
            btnExit = new Button();
            panel1 = new Panel();
            btnClose = new Button();
            label2 = new Label();
            pictureBox1 = new PictureBox();
            panel2 = new Panel();
            btnReturn = new Button();
            btnLogin = new Button();
            btnLogOut = new Button();
            label1 = new Label();
            grdBooks = new DataGridView();
            label3 = new Label();
            txtSearchTitle = new TextBox();
            btnSearch = new PictureBox();
            groupBox1 = new GroupBox();
            btnPreview = new Button();
            btnBorrow = new Button();
            txtStatus = new TextBox();
            label9 = new Label();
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
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grdBooks).BeginInit();
            ((System.ComponentModel.ISupportInitialize)btnSearch).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.BackColor = Color.FromArgb(10, 83, 149);
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonFace;
            btnExit.Location = new Point(1395, -14);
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
            panel1.TabIndex = 4;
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
            btnClose.TabIndex = 6;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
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
            panel2.Controls.Add(btnReturn);
            panel2.Controls.Add(btnLogin);
            panel2.Controls.Add(btnLogOut);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label1);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(190, 600);
            panel2.TabIndex = 5;
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(10, 83, 149);
            btnReturn.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = SystemColors.ControlLight;
            btnReturn.Location = new Point(26, 213);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(139, 45);
            btnReturn.TabIndex = 17;
            btnReturn.Text = "Return Book";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(10, 83, 149);
            btnLogin.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = SystemColors.ControlLight;
            btnLogin.Location = new Point(26, 150);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(139, 45);
            btnLogin.TabIndex = 16;
            btnLogin.Text = "Borrow Book";
            btnLogin.UseVisualStyleBackColor = false;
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
            btnLogOut.TabIndex = 15;
            btnLogOut.Text = "Log Out";
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(18, 107);
            label1.Name = "label1";
            label1.Size = new Size(164, 25);
            label1.TabIndex = 5;
            label1.Text = "Welcome, Student";
            // 
            // grdBooks
            // 
            grdBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdBooks.Location = new Point(215, 103);
            grdBooks.Name = "grdBooks";
            grdBooks.Size = new Size(853, 229);
            grdBooks.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(213, 62);
            label3.Name = "label3";
            label3.Size = new Size(212, 30);
            label3.TabIndex = 7;
            label3.Text = "Books in the Library";
            // 
            // txtSearchTitle
            // 
            txtSearchTitle.Location = new Point(838, 64);
            txtSearchTitle.Name = "txtSearchTitle";
            txtSearchTitle.Size = new Size(230, 23);
            txtSearchTitle.TabIndex = 8;
            txtSearchTitle.Text = "Search Book Title";
            // 
            // btnSearch
            // 
            btnSearch.Image = Properties.Resources.searh_icon;
            btnSearch.Location = new Point(807, 60);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(28, 32);
            btnSearch.SizeMode = PictureBoxSizeMode.Zoom;
            btnSearch.TabIndex = 9;
            btnSearch.TabStop = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnPreview);
            groupBox1.Controls.Add(btnBorrow);
            groupBox1.Controls.Add(txtStatus);
            groupBox1.Controls.Add(label9);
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
            groupBox1.Location = new Point(215, 356);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(853, 215);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Preview";
            // 
            // btnPreview
            // 
            btnPreview.BackColor = Color.FromArgb(10, 83, 149);
            btnPreview.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPreview.ForeColor = SystemColors.ControlLight;
            btnPreview.Location = new Point(536, 154);
            btnPreview.Name = "btnPreview";
            btnPreview.Size = new Size(116, 40);
            btnPreview.TabIndex = 30;
            btnPreview.Text = "Preview";
            btnPreview.UseVisualStyleBackColor = false;
            btnPreview.Click += btnPreview_Click;
            // 
            // btnBorrow
            // 
            btnBorrow.BackColor = Color.FromArgb(10, 83, 149);
            btnBorrow.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBorrow.ForeColor = SystemColors.ControlLight;
            btnBorrow.Location = new Point(677, 154);
            btnBorrow.Name = "btnBorrow";
            btnBorrow.Size = new Size(116, 40);
            btnBorrow.TabIndex = 18;
            btnBorrow.Text = "Borrow";
            btnBorrow.UseVisualStyleBackColor = false;
            btnBorrow.Click += btnBorrow_Click;
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(691, 108);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(102, 29);
            txtStatus.TabIndex = 29;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(637, 114);
            label9.Name = "label9";
            label9.Size = new Size(54, 20);
            label9.TabIndex = 28;
            label9.Text = "Status:";
            // 
            // txtYear
            // 
            txtYear.Location = new Point(536, 109);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(96, 29);
            txtYear.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(491, 114);
            label8.Name = "label8";
            label8.Size = new Size(44, 20);
            label8.TabIndex = 26;
            label8.Text = "Year:";
            // 
            // txtAuthor
            // 
            txtAuthor.Location = new Point(536, 58);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(257, 29);
            txtAuthor.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(473, 62);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 24;
            label7.Text = "Author:";
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(229, 157);
            txtCategory.Name = "txtCategory";
            txtCategory.Size = new Size(210, 29);
            txtCategory.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(149, 161);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 22;
            label6.Text = "Category:";
            // 
            // txtPublisher
            // 
            txtPublisher.Location = new Point(229, 109);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.Size = new Size(210, 29);
            txtPublisher.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(147, 112);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 20;
            label5.Text = "Publisher:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(229, 58);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(210, 29);
            txtTitle.TabIndex = 19;
            // 
            // pictureBox3
            // 
            pictureBox3.BorderStyle = BorderStyle.Fixed3D;
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(16, 48);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(115, 150);
            pictureBox3.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox3.TabIndex = 18;
            pictureBox3.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(181, 67);
            label4.Name = "label4";
            label4.Size = new Size(42, 20);
            label4.TabIndex = 0;
            label4.Text = "Title:";
            // 
            // StudentDashboard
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
            Name = "StudentDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentDashboard";
            Load += StudentDashboard_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)grdBooks).EndInit();
            ((System.ComponentModel.ISupportInitialize)btnSearch).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Panel panel1;
        private Label label2;
        private PictureBox pictureBox1;
        private Panel panel2;
        private Button btnLogOut;
        private Label label1;
        private Button btnClose;
        private Button btnReturn;
        private Button btnLogin;
        private DataGridView grdBooks;
        private Label label3;
        private TextBox txtSearchTitle;
        private PictureBox btnSearch;
        private GroupBox groupBox1;
        private TextBox txtCategory;
        private Label label6;
        private TextBox txtPublisher;
        private Label label5;
        private TextBox txtTitle;
        private PictureBox pictureBox3;
        private Label label4;
        private TextBox txtStatus;
        private Label label9;
        private TextBox txtYear;
        private Label label8;
        private TextBox txtAuthor;
        private Label label7;
        private Button btnBorrow;
        private Button btnPreview;
    }
}