using LibraryApp.DataAccess;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryApp.Business
{
    public class LoanService
    {
        private readonly IBaseRepository<Loan> _loanRepo = new LoanRepository();

        public List<Loan> GetAllLoans() => _loanRepo.GetAll();

        public void LendBook(Loan loan)
        {
            // Kitab hazırda başqasında icarədədirsə (ReturnDate null-dırsa) icazə vermir
            bool isAlreadyLoaned = _loanRepo.GetAll().Any(l => l.BookId == loan.BookId && l.ReturnDate == null);
            if (isAlreadyLoaned)
                throw new Exception("Bu kitab hazırda icarədədir.");

            loan.LoanDate = DateTime.Now;
            loan.ReturnDate = null;
            _loanRepo.Add(loan);
        }

        public void ReturnBook(int loanId)
        {
            var loan = _loanRepo.GetById(loanId);
            if (loan == null || loan.ReturnDate != null)
                throw new Exception("İcarə tapılmadı və ya artıq qaytarılıb.");

            loan.ReturnDate = DateTime.Now;
            _loanRepo.Update(loan);
        }
    }
}