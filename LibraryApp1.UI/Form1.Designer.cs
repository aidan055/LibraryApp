namespace LibraryApp1.UI
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabAuthors = new System.Windows.Forms.TabPage();
            this.dgvAuthors = new System.Windows.Forms.DataGridView();
            this.btnDeleteAuthor = new System.Windows.Forms.Button();
            this.btnUpdateAuthor = new System.Windows.Forms.Button();
            this.btnAddAuthor = new System.Windows.Forms.Button();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();

            this.tabBooks = new System.Windows.Forms.TabPage();
            this.dgvBooks = new System.Windows.Forms.DataGridView();
            this.btnDeleteBook = new System.Windows.Forms.Button();
            this.btnUpdateBook = new System.Windows.Forms.Button();
            this.btnAddBook = new System.Windows.Forms.Button();
            this.chkIsAvailable = new System.Windows.Forms.CheckBox();
            this.txtPublishYear = new System.Windows.Forms.TextBox();
            this.cmbAuthor = new System.Windows.Forms.ComboBox();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();

            this.tabMembers = new System.Windows.Forms.TabPage();
            this.dgvMembers = new System.Windows.Forms.DataGridView();
            this.btnDeleteMember = new System.Windows.Forms.Button();
            this.btnUpdateMember = new System.Windows.Forms.Button();
            this.btnAddMember = new System.Windows.Forms.Button();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtFullName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblFullName = new System.Windows.Forms.Label();

            this.tabLoans = new System.Windows.Forms.TabPage();
            this.dgvLoans = new System.Windows.Forms.DataGridView();
            this.btnReturnBook = new System.Windows.Forms.Button();
            this.btnLendBook = new System.Windows.Forms.Button();
            this.cmbLoanMember = new System.Windows.Forms.ComboBox();
            this.cmbLoanBook = new System.Windows.Forms.ComboBox();
            this.lblLoanMember = new System.Windows.Forms.Label();
            this.lblLoanBook = new System.Windows.Forms.Label();

            this.tabControl1.SuspendLayout();
            this.tabAuthors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).BeginInit();
            this.tabBooks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).BeginInit();
            this.tabMembers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).BeginInit();
            this.tabLoans.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).BeginInit();
            this.SuspendLayout();

            // tabControl1
            this.tabControl1.Controls.Add(this.tabAuthors);
            this.tabControl1.Controls.Add(this.tabBooks);
            this.tabControl1.Controls.Add(this.tabMembers);
            this.tabControl1.Controls.Add(this.tabLoans);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(800, 480);

            // --- TAB 1: AUTHORS ---
            this.tabAuthors.Controls.Add(this.dgvAuthors);
            this.tabAuthors.Controls.Add(this.btnDeleteAuthor);
            this.tabAuthors.Controls.Add(this.btnUpdateAuthor);
            this.tabAuthors.Controls.Add(this.btnAddAuthor);
            this.tabAuthors.Controls.Add(this.txtLastName);
            this.tabAuthors.Controls.Add(this.txtFirstName);
            this.tabAuthors.Controls.Add(this.lblLastName);
            this.tabAuthors.Controls.Add(this.lblFirstName);
            this.tabAuthors.Text = "Müəlliflər";

            this.lblFirstName.Location = new System.Drawing.Point(20, 22);
            this.lblFirstName.Text = "Ad:";
            this.lblFirstName.AutoSize = true;
            this.txtFirstName.Location = new System.Drawing.Point(80, 19);
            this.txtFirstName.Size = new System.Drawing.Size(160, 22);

            this.lblLastName.Location = new System.Drawing.Point(260, 22);
            this.lblLastName.Text = "Soyad:";
            this.lblLastName.AutoSize = true;
            this.txtLastName.Location = new System.Drawing.Point(320, 19);
            this.txtLastName.Size = new System.Drawing.Size(160, 22);

            this.btnAddAuthor.Location = new System.Drawing.Point(20, 60);
            this.btnAddAuthor.Size = new System.Drawing.Size(100, 30);
            this.btnAddAuthor.Text = "Əlavə et";
            this.btnAddAuthor.Click += new System.EventHandler(this.btnAddAuthor_Click);

            this.btnUpdateAuthor.Location = new System.Drawing.Point(130, 60);
            this.btnUpdateAuthor.Size = new System.Drawing.Size(100, 30);
            this.btnUpdateAuthor.Text = "Yenilə";
            this.btnUpdateAuthor.Click += new System.EventHandler(this.btnUpdateAuthor_Click);

            this.btnDeleteAuthor.Location = new System.Drawing.Point(240, 60);
            this.btnDeleteAuthor.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteAuthor.Text = "Sil";
            this.btnDeleteAuthor.Click += new System.EventHandler(this.btnDeleteAuthor_Click);

            this.dgvAuthors.Location = new System.Drawing.Point(20, 105);
            this.dgvAuthors.Size = new System.Drawing.Size(740, 330);
            this.dgvAuthors.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAuthors.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAuthors.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAuthors_CellClick);

            // --- TAB 2: BOOKS ---
            this.tabBooks.Controls.Add(this.dgvBooks);
            this.tabBooks.Controls.Add(this.btnDeleteBook);
            this.tabBooks.Controls.Add(this.btnUpdateBook);
            this.tabBooks.Controls.Add(this.btnAddBook);
            this.tabBooks.Controls.Add(this.chkIsAvailable);
            this.tabBooks.Controls.Add(this.txtPublishYear);
            this.tabBooks.Controls.Add(this.cmbAuthor);
            this.tabBooks.Controls.Add(this.txtTitle);
            this.tabBooks.Controls.Add(this.lblYear);
            this.tabBooks.Controls.Add(this.lblAuthor);
            this.tabBooks.Controls.Add(this.lblTitle);
            this.tabBooks.Text = "Kitablar";

            this.lblTitle.Location = new System.Drawing.Point(20, 22);
            this.lblTitle.Text = "Kitab adı:";
            this.lblTitle.AutoSize = true;
            this.txtTitle.Location = new System.Drawing.Point(90, 19);
            this.txtTitle.Size = new System.Drawing.Size(150, 22);

            this.lblAuthor.Location = new System.Drawing.Point(255, 22);
            this.lblAuthor.Text = "Müəllif:";
            this.lblAuthor.AutoSize = true;
            this.cmbAuthor.Location = new System.Drawing.Point(310, 19);
            this.cmbAuthor.Size = new System.Drawing.Size(150, 24);
            this.cmbAuthor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblYear.Location = new System.Drawing.Point(475, 22);
            this.lblYear.Text = "İl:";
            this.lblYear.AutoSize = true;
            this.txtPublishYear.Location = new System.Drawing.Point(500, 19);
            this.txtPublishYear.Size = new System.Drawing.Size(80, 22);

            this.chkIsAvailable.Location = new System.Drawing.Point(600, 21);
            this.chkIsAvailable.Text = "Mövcuddur";
            this.chkIsAvailable.Checked = true;
            this.chkIsAvailable.AutoSize = true;

            this.btnAddBook.Location = new System.Drawing.Point(20, 60);
            this.btnAddBook.Size = new System.Drawing.Size(100, 30);
            this.btnAddBook.Text = "Əlavə et";
            this.btnAddBook.Click += new System.EventHandler(this.btnAddBook_Click);

            this.btnUpdateBook.Location = new System.Drawing.Point(130, 60);
            this.btnUpdateBook.Size = new System.Drawing.Size(100, 30);
            this.btnUpdateBook.Text = "Yenilə";
            this.btnUpdateBook.Click += new System.EventHandler(this.btnUpdateBook_Click);

            this.btnDeleteBook.Location = new System.Drawing.Point(240, 60);
            this.btnDeleteBook.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteBook.Text = "Sil";
            this.btnDeleteBook.Click += new System.EventHandler(this.btnDeleteBook_Click);

            this.dgvBooks.Location = new System.Drawing.Point(20, 105);
            this.dgvBooks.Size = new System.Drawing.Size(740, 330);
            this.dgvBooks.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBooks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBooks.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBooks_CellClick);

            // --- TAB 3: MEMBERS ---
            this.tabMembers.Controls.Add(this.dgvMembers);
            this.tabMembers.Controls.Add(this.btnDeleteMember);
            this.tabMembers.Controls.Add(this.btnUpdateMember);
            this.tabMembers.Controls.Add(this.btnAddMember);
            this.tabMembers.Controls.Add(this.txtPhone);
            this.tabMembers.Controls.Add(this.txtEmail);
            this.tabMembers.Controls.Add(this.txtFullName);
            this.tabMembers.Controls.Add(this.lblPhone);
            this.tabMembers.Controls.Add(this.lblEmail);
            this.tabMembers.Controls.Add(this.lblFullName);
            this.tabMembers.Text = "Üzvlər";

            this.lblFullName.Location = new System.Drawing.Point(20, 22);
            this.lblFullName.Text = "Ad Soyad:";
            this.lblFullName.AutoSize = true;
            this.txtFullName.Location = new System.Drawing.Point(90, 19);
            this.txtFullName.Size = new System.Drawing.Size(150, 22);

            this.lblEmail.Location = new System.Drawing.Point(255, 22);
            this.lblEmail.Text = "Email:";
            this.lblEmail.AutoSize = true;
            this.txtEmail.Location = new System.Drawing.Point(305, 19);
            this.txtEmail.Size = new System.Drawing.Size(160, 22);

            this.lblPhone.Location = new System.Drawing.Point(480, 22);
            this.lblPhone.Text = "Telefon:";
            this.lblPhone.AutoSize = true;
            this.txtPhone.Location = new System.Drawing.Point(540, 19);
            this.txtPhone.Size = new System.Drawing.Size(140, 22);

            this.btnAddMember.Location = new System.Drawing.Point(20, 60);
            this.btnAddMember.Size = new System.Drawing.Size(100, 30);
            this.btnAddMember.Text = "Əlavə et";
            this.btnAddMember.Click += new System.EventHandler(this.btnAddMember_Click);

            this.btnUpdateMember.Location = new System.Drawing.Point(130, 60);
            this.btnUpdateMember.Size = new System.Drawing.Size(100, 30);
            this.btnUpdateMember.Text = "Yenilə";
            this.btnUpdateMember.Click += new System.EventHandler(this.btnUpdateMember_Click);

            this.btnDeleteMember.Location = new System.Drawing.Point(240, 60);
            this.btnDeleteMember.Size = new System.Drawing.Size(100, 30);
            this.btnDeleteMember.Text = "Sil";
            this.btnDeleteMember.Click += new System.EventHandler(this.btnDeleteMember_Click);

            this.dgvMembers.Location = new System.Drawing.Point(20, 105);
            this.dgvMembers.Size = new System.Drawing.Size(740, 330);
            this.dgvMembers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMembers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMembers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMembers_CellClick);

            // --- TAB 4: LOANS ---
            this.tabLoans.Controls.Add(this.dgvLoans);
            this.tabLoans.Controls.Add(this.btnReturnBook);
            this.tabLoans.Controls.Add(this.btnLendBook);
            this.tabLoans.Controls.Add(this.cmbLoanMember);
            this.tabLoans.Controls.Add(this.cmbLoanBook);
            this.tabLoans.Controls.Add(this.lblLoanMember);
            this.tabLoans.Controls.Add(this.lblLoanBook);
            this.tabLoans.Text = "İcarələr";

            this.lblLoanBook.Location = new System.Drawing.Point(20, 22);
            this.lblLoanBook.Text = "Kitab:";
            this.lblLoanBook.AutoSize = true;
            this.cmbLoanBook.Location = new System.Drawing.Point(70, 19);
            this.cmbLoanBook.Size = new System.Drawing.Size(200, 24);
            this.cmbLoanBook.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.lblLoanMember.Location = new System.Drawing.Point(290, 22);
            this.lblLoanMember.Text = "Üzv:";
            this.lblLoanMember.AutoSize = true;
            this.cmbLoanMember.Location = new System.Drawing.Point(335, 19);
            this.cmbLoanMember.Size = new System.Drawing.Size(200, 24);
            this.cmbLoanMember.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.btnLendBook.Location = new System.Drawing.Point(20, 60);
            this.btnLendBook.Size = new System.Drawing.Size(130, 30);
            this.btnLendBook.Text = "İcarəyə ver";
            this.btnLendBook.Click += new System.EventHandler(this.btnLendBook_Click);

            this.btnReturnBook.Location = new System.Drawing.Point(165, 60);
            this.btnReturnBook.Size = new System.Drawing.Size(130, 30);
            this.btnReturnBook.Text = "Geri qaytar";
            this.btnReturnBook.Click += new System.EventHandler(this.btnReturnBook_Click);

            this.dgvLoans.Location = new System.Drawing.Point(20, 105);
            this.dgvLoans.Size = new System.Drawing.Size(740, 330);
            this.dgvLoans.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLoans.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // Form1
            this.ClientSize = new System.Drawing.Size(800, 480);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Kitabxana İdarəetmə Sistemi";
            this.Load += new System.EventHandler(this.Form1_Load);

            this.tabControl1.ResumeLayout(false);
            this.tabAuthors.ResumeLayout(false);
            this.tabAuthors.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuthors)).EndInit();
            this.tabBooks.ResumeLayout(false);
            this.tabBooks.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBooks)).EndInit();
            this.tabMembers.ResumeLayout(false);
            this.tabMembers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMembers)).EndInit();
            this.tabLoans.ResumeLayout(false);
            this.tabLoans.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoans)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabAuthors;
        private System.Windows.Forms.DataGridView dgvAuthors;
        private System.Windows.Forms.Button btnDeleteAuthor;
        private System.Windows.Forms.Button btnUpdateAuthor;
        private System.Windows.Forms.Button btnAddAuthor;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.Label lblFirstName;

        private System.Windows.Forms.TabPage tabBooks;
        private System.Windows.Forms.DataGridView dgvBooks;
        private System.Windows.Forms.Button btnDeleteBook;
        private System.Windows.Forms.Button btnUpdateBook;
        private System.Windows.Forms.Button btnAddBook;
        private System.Windows.Forms.CheckBox chkIsAvailable;
        private System.Windows.Forms.TextBox txtPublishYear;
        private System.Windows.Forms.ComboBox cmbAuthor;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.Label lblTitle;

        private System.Windows.Forms.TabPage tabMembers;
        private System.Windows.Forms.DataGridView dgvMembers;
        private System.Windows.Forms.Button btnDeleteMember;
        private System.Windows.Forms.Button btnUpdateMember;
        private System.Windows.Forms.Button btnAddMember;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblFullName;

        private System.Windows.Forms.TabPage tabLoans;
        private System.Windows.Forms.DataGridView dgvLoans;
        private System.Windows.Forms.Button btnReturnBook;
        private System.Windows.Forms.Button btnLendBook;
        private System.Windows.Forms.ComboBox cmbLoanMember;
        private System.Windows.Forms.ComboBox cmbLoanBook;
        private System.Windows.Forms.Label lblLoanMember;
        private System.Windows.Forms.Label lblLoanBook;
    }
}