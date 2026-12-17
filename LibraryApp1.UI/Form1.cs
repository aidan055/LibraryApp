using LibraryApp.Business;
using LibraryApp.Entities;
using System;
using System.Linq;
using System.Windows.Forms;

namespace LibraryApp1.UI
{
    public partial class Form1 : Form
    {
        private readonly AuthorService _authorService = new AuthorService();
        private readonly BookService _bookService = new BookService();
        private readonly MemberService _memberService = new MemberService();
        private readonly LoanService _loanService = new LoanService();

        private int _selectedAuthorId = 0;
        private int _selectedBookId = 0;
        private int _selectedMemberId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblFirstName.Text = "Ad Soyad:";
            lblLastName.Visible = false;
            txtLastName.Visible = false;

            chkIsAvailable.Visible = false;
            lblPhone.Text = "Qiymət (Book) / Tel:";

            LoadAllData();
        }

        private void LoadAllData()
        {
            var authors = _authorService.GetAllAuthors();
            dgvAuthors.DataSource = authors;

            cmbAuthor.DataSource = authors;
            cmbAuthor.DisplayMember = "FullName";
            cmbAuthor.ValueMember = "AuthorId";

            var books = _bookService.GetAllBooks();
            dgvBooks.DataSource = books;

            cmbLoanBook.DataSource = books;
            cmbLoanBook.DisplayMember = "Title";
            cmbLoanBook.ValueMember = "BookId";

            var members = _memberService.GetAllMembers();
            dgvMembers.DataSource = members;

            cmbLoanMember.DataSource = members;
            cmbLoanMember.DisplayMember = "FullName";
            cmbLoanMember.ValueMember = "MemberId";

            dgvLoans.DataSource = _loanService.GetAllLoans();
        }

        // --- AUTHORS ---
        private void btnAddAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                _authorService.AddAuthor(new Author { FullName = txtFirstName.Text.Trim() });
                LoadAllData();
                txtFirstName.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdateAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedAuthorId == 0) return;
                _authorService.UpdateAuthor(new Author { AuthorId = _selectedAuthorId, FullName = txtFirstName.Text.Trim() });
                LoadAllData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteAuthor_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedAuthorId == 0) return;
                _authorService.DeleteAuthor(_selectedAuthorId);
                LoadAllData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvAuthors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedAuthorId = Convert.ToInt32(dgvAuthors.Rows[e.RowIndex].Cells["AuthorId"].Value);
                txtFirstName.Text = dgvAuthors.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
            }
        }

        // --- BOOKS ---
        private void btnAddBook_Click(object sender, EventArgs e)
        {
            try
            {
                _bookService.AddBook(new Book
                {
                    Title = txtTitle.Text.Trim(),
                    AuthorId = Convert.ToInt32(cmbAuthor.SelectedValue),
                    PublishYear = string.IsNullOrWhiteSpace(txtPublishYear.Text) ? (int?)null : int.Parse(txtPublishYear.Text.Trim()),
                    Price = 10.00m
                });
                LoadAllData();
                txtTitle.Clear(); txtPublishYear.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedBookId == 0) return;
                _bookService.UpdateBook(new Book
                {
                    BookId = _selectedBookId,
                    Title = txtTitle.Text.Trim(),
                    AuthorId = Convert.ToInt32(cmbAuthor.SelectedValue),
                    PublishYear = string.IsNullOrWhiteSpace(txtPublishYear.Text) ? (int?)null : int.Parse(txtPublishYear.Text.Trim()),
                    Price = 10.00m
                });
                LoadAllData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedBookId == 0) return;
                _bookService.DeleteBook(_selectedBookId);
                LoadAllData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvBooks_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedBookId = Convert.ToInt32(dgvBooks.Rows[e.RowIndex].Cells["BookId"].Value);
                txtTitle.Text = dgvBooks.Rows[e.RowIndex].Cells["Title"].Value.ToString();
                cmbAuthor.SelectedValue = Convert.ToInt32(dgvBooks.Rows[e.RowIndex].Cells["AuthorId"].Value);
                txtPublishYear.Text = dgvBooks.Rows[e.RowIndex].Cells["PublishYear"].Value?.ToString();
            }
        }

        // --- MEMBERS ---
        private void btnAddMember_Click(object sender, EventArgs e)
        {
            try
            {
                _memberService.AddMember(new Member { FullName = txtFullName.Text.Trim(), Email = txtEmail.Text.Trim() });
                LoadAllData();
                txtFullName.Clear(); txtEmail.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnUpdateMember_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedMemberId == 0) return;
                _memberService.UpdateMember(new Member { MemberId = _selectedMemberId, FullName = txtFullName.Text.Trim(), Email = txtEmail.Text.Trim() });
                LoadAllData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDeleteMember_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedMemberId == 0) return;
                _memberService.DeleteMember(_selectedMemberId);
                LoadAllData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedMemberId = Convert.ToInt32(dgvMembers.Rows[e.RowIndex].Cells["MemberId"].Value);
                txtFullName.Text = dgvMembers.Rows[e.RowIndex].Cells["FullName"].Value.ToString();
                txtEmail.Text = dgvMembers.Rows[e.RowIndex].Cells["Email"].Value?.ToString();
            }
        }

        // --- LOANS ---
        private void btnLendBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbLoanBook.SelectedValue == null || cmbLoanMember.SelectedValue == null) return;
                _loanService.LendBook(new Loan
                {
                    BookId = Convert.ToInt32(cmbLoanBook.SelectedValue),
                    MemberId = Convert.ToInt32(cmbLoanMember.SelectedValue)
                });
                LoadAllData();
                MessageBox.Show("Kitab icarəyə verildi!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLoans.CurrentRow == null) return;
                int loanId = Convert.ToInt32(dgvLoans.CurrentRow.Cells["LoanId"].Value);
                _loanService.ReturnBook(loanId);
                LoadAllData();
                MessageBox.Show("Kitab geri qaytarıldı!");
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}