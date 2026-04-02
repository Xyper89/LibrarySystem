using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class LibraryAccount
    {
        public int UserID { get; set; }
        public string AccountName { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }

    }
    public class Book
    {
        public int BookID {  get; set; }
        public string BookName { get; set; }
        public string Author { get; set; }
        public int BookPages {  get; set; }
        public string Status { get; set; }

    }
    public class BorrowRecord
    {
        public int BorrowID { get; set; }
        public int BookID { get; set; }
        public string BookName { get; set; }
        public string BorrowDate { get; set; }
        public string DueDate { get; set; }
        public string ReturnDate { get; set; }
        public string BookStatus { get; set; }
        public string Borrower { get; set; }

    }
}
