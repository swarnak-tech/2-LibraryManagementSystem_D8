using System.Collections.Generic;
using System.Linq;

namespace LibraryManagementSystem
{
    public class Library
    
    {
        public List<Book> Books { get; set; } = new List<Book>();
        public List<Borrower> Borrowers { get; set; } = new List<Borrower>();

        public void AddBook(Book book)
        {
            Books.Add(book);
        }

        public void RegisterBorrower(Borrower borrower)
        {
            Borrowers.Add(borrower);
        }

        public void BorrowBook(string isbn, string cardNumber)
        {
            Book book = Books.First(b => b.ISBN == isbn && !b.IsBorrowed);
            Borrower borrower = Borrowers.First(br => br.LibraryCardNumber == cardNumber);
            borrower.BorrowBook(book);
        }

        public void ReturnBook(string isbn, string cardNumber)
        {
            Borrower borrower = Borrowers.First(br => br.LibraryCardNumber == cardNumber);
            Book book = borrower.BorrowedBooks.First(b => b.ISBN == isbn);
            borrower.ReturnBook(book);
        }
    }
}
