namespace Library_Book_Borrowing_System
{
    partial class StudentReturn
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StudentReturn));
            txtPenalty = new TextBox();
            label8 = new Label();
            txtStatus = new TextBox();
            label7 = new Label();
            txtDueDate = new TextBox();
            label6 = new Label();
            txtBorrowDate = new TextBox();
            label5 = new Label();
            txtTitle = new TextBox();
            label4 = new Label();
            groupBox1 = new GroupBox();
            btnReturn = new Button();
            btnPay = new Button();
            btnView = new Button();
            pictureBox3 = new PictureBox();
            txtSearchTitle = new TextBox();
            label3 = new Label();
            grdBorrowedBooks = new DataGridView();
            button = new Button();
            btnDashboard = new Button();
            btnLogOut = new Button();
            label1 = new Label();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            btnClose = new Button();
            label2 = new Label();
            panel1 = new Panel();
            btnClosed = new Button();
            btnExit = new Button();
            btnSearch = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)grdBorrowedBooks).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)btnSearch).BeginInit();
            SuspendLayout();
            // 
            // txtPenalty
            // 
            txtPenalty.Location = new Point(536, 106);
            txtPenalty.Name = "txtPenalty";
            txtPenalty.Size = new Size(133, 29);
            txtPenalty.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(467, 114);
            label8.Name = "label8";
            label8.Size = new Size(63, 20);
            label8.TabIndex = 26;
            label8.Text = "Penalty:";
            // 
            // txtStatus
            // 
            txtStatus.Location = new Point(536, 63);
            txtStatus.Name = "txtStatus";
            txtStatus.Size = new Size(257, 29);
            txtStatus.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(476, 67);
            label7.Name = "label7";
            label7.Size = new Size(54, 20);
            label7.TabIndex = 24;
            label7.Text = "Status:";
            // 
            // txtDueDate
            // 
            txtDueDate.Location = new Point(234, 157);
            txtDueDate.Name = "txtDueDate";
            txtDueDate.Size = new Size(210, 29);
            txtDueDate.TabIndex = 23;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(155, 161);
            label6.Name = "label6";
            label6.Size = new Size(77, 20);
            label6.TabIndex = 22;
            label6.Text = "Due Date:";
            // 
            // txtBorrowDate
            // 
            txtBorrowDate.Location = new Point(234, 109);
            txtBorrowDate.Name = "txtBorrowDate";
            txtBorrowDate.Size = new Size(210, 29);
            txtBorrowDate.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(137, 115);
            label5.Name = "label5";
            label5.Size = new Size(99, 20);
            label5.TabIndex = 20;
            label5.Text = "Borrow Date:";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(234, 63);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(205, 29);
            txtTitle.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(190, 67);
            label4.Name = "label4";
            label4.Size = new Size(42, 20);
            label4.TabIndex = 0;
            label4.Text = "Title:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnReturn);
            groupBox1.Controls.Add(btnPay);
            groupBox1.Controls.Add(btnView);
            groupBox1.Controls.Add(txtPenalty);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(txtStatus);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(txtDueDate);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(txtBorrowDate);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Controls.Add(pictureBox3);
            groupBox1.Controls.Add(label4);
            groupBox1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(215, 356);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(853, 215);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "Book Return Status";
            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.FromArgb(10, 83, 149);
            btnReturn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReturn.ForeColor = SystemColors.ControlLight;
            btnReturn.Location = new Point(677, 153);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(116, 45);
            btnReturn.TabIndex = 33;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnPay
            // 
            btnPay.BackColor = Color.FromArgb(10, 83, 149);
            btnPay.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPay.ForeColor = SystemColors.ControlLight;
            btnPay.Location = new Point(705, 105);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(88, 37);
            btnPay.TabIndex = 32;
            btnPay.Text = "Pay";
            btnPay.UseVisualStyleBackColor = false;
            btnPay.Click += btnPay_Click;
            // 
            // btnView
            // 
            btnView.BackColor = Color.FromArgb(10, 83, 149);
            btnView.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnView.ForeColor = SystemColors.ControlLight;
            btnView.Location = new Point(536, 153);
            btnView.Name = "btnView";
            btnView.Size = new Size(116, 45);
            btnView.TabIndex = 31;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;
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
            // txtSearchTitle
            // 
            txtSearchTitle.Location = new Point(838, 64);
            txtSearchTitle.Name = "txtSearchTitle";
            txtSearchTitle.Size = new Size(230, 23);
            txtSearchTitle.TabIndex = 15;
            txtSearchTitle.Text = "Search Book Title";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ActiveCaptionText;
            label3.Location = new Point(213, 62);
            label3.Name = "label3";
            label3.Size = new Size(194, 30);
            label3.TabIndex = 14;
            label3.Text = "Borrowed Records";
            // 
            // grdBorrowedBooks
            // 
            grdBorrowedBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grdBorrowedBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            grdBorrowedBooks.Location = new Point(215, 103);
            grdBorrowedBooks.Name = "grdBorrowedBooks";
            grdBorrowedBooks.Size = new Size(853, 229);
            grdBorrowedBooks.TabIndex = 13;
            // 
            // button
            // 
            button.BackColor = Color.FromArgb(10, 83, 149);
            button.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button.ForeColor = SystemColors.ControlLight;
            button.Location = new Point(26, 213);
            button.Name = "button";
            button.Size = new Size(139, 45);
            button.TabIndex = 17;
            button.Text = "Return Book";
            button.UseVisualStyleBackColor = false;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.FromArgb(10, 83, 149);
            btnDashboard.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = SystemColors.ControlLight;
            btnDashboard.Location = new Point(26, 150);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(139, 45);
            btnDashboard.TabIndex = 16;
            btnDashboard.Text = "Borrow Book";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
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
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(10, 83, 149);
            panel2.Controls.Add(button);
            panel2.Controls.Add(btnDashboard);
            panel2.Controls.Add(btnLogOut);
            panel2.Controls.Add(pictureBox1);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(190, 600);
            panel2.TabIndex = 12;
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
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.None;
            btnClose.BackColor = Color.FromArgb(10, 83, 149);
            btnClose.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.ForeColor = SystemColors.ButtonFace;
            btnClose.Location = new Point(1205, -12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(48, 23);
            btnClose.TabIndex = 6;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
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
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(10, 83, 149);
            panel1.Controls.Add(btnClosed);
            panel1.Controls.Add(btnClose);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(btnExit);
            panel1.Location = new Point(190, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(910, 49);
            panel1.TabIndex = 11;
            // 
            // btnClosed
            // 
            btnClosed.Anchor = AnchorStyles.None;
            btnClosed.BackColor = Color.FromArgb(10, 83, 149);
            btnClosed.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClosed.ForeColor = SystemColors.ButtonFace;
            btnClosed.Location = new Point(850, 12);
            btnClosed.Name = "btnClosed";
            btnClosed.Size = new Size(48, 23);
            btnClosed.TabIndex = 18;
            btnClosed.Text = "X";
            btnClosed.UseVisualStyleBackColor = false;
            btnClosed.Click += btnClosed_Click;
            // 
            // btnExit
            // 
            btnExit.Anchor = AnchorStyles.None;
            btnExit.BackColor = Color.FromArgb(10, 83, 149);
            btnExit.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = SystemColors.ButtonFace;
            btnExit.Location = new Point(1750, -40);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(48, 23);
            btnExit.TabIndex = 0;
            btnExit.Text = "X";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            btnSearch.Image = Properties.Resources.searh_icon;
            btnSearch.Location = new Point(807, 60);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(28, 32);
            btnSearch.SizeMode = PictureBoxSizeMode.Zoom;
            btnSearch.TabIndex = 16;
            btnSearch.TabStop = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // StudentReturn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(groupBox1);
            Controls.Add(txtSearchTitle);
            Controls.Add(label3);
            Controls.Add(grdBorrowedBooks);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(btnSearch);
            FormBorderStyle = FormBorderStyle.None;
            Name = "StudentReturn";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentReturn";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)grdBorrowedBooks).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)btnSearch).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtPenalty;
        private Label label8;
        private TextBox txtStatus;
        private Label label7;
        private TextBox txtDueDate;
        private Label label6;
        private TextBox txtBorrowDate;
        private Label label5;
        private TextBox txtTitle;
        private Label label4;
        private GroupBox groupBox1;
        private PictureBox pictureBox3;
        private TextBox txtSearchTitle;
        private Label label3;
        private DataGridView grdBorrowedBooks;
        private Button button;
        private Button btnDashboard;
        private Button btnLogOut;
        private Label label1;
        private Panel panel2;
        private PictureBox pictureBox1;
        private Button btnClose;
        private Label label2;
        private Panel panel1;
        private Button btnExit;
        private PictureBox btnSearch;
        private Button btnClosed;
        private Button btnReturn;
        private Button btnPay;
        private Button btnView;
    }
}