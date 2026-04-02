using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LibrarySystem.Models
{
    public class LibraryRepository
    {
        private string connectionString;
        public LibraryRepository(string Conn)
        {
            connectionString = Conn;
        }
        //CREATE ACCOUNT(DONE)
        public bool CreateAccount(LibraryAccount LibAccount)
        {
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string checkQuery = "SELECT COUNT(*) FROM LibraryAccount WHERE AccountName = @AccountName";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, Conn))
                {
                    checkCmd.Parameters.AddWithValue("@AccountName", LibAccount.AccountName);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        Console.WriteLine("Username already taken. Please choose another one.");
                        return false; 
                    }
                }
                string insertQuery = "INSERT INTO LibraryAccount(AccountName, Password, Role) " +
                                     "VALUES(@AccountName, @Password, @Role)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, Conn))
                {
                    insertCmd.Parameters.AddWithValue("@AccountName", LibAccount.AccountName);
                    insertCmd.Parameters.AddWithValue("@Password", LibAccount.Password);
                    insertCmd.Parameters.AddWithValue("@Role", "User");

                    insertCmd.ExecuteNonQuery();
                    Console.WriteLine("Account created successfully!");
                    return true;
                }
            }
        }
        //LOGIN ACCOUNT (DONE)
        public enum LoginResult
        {
            Success,
            UserNotFound,
            WrongPassword
        }

        public LoginResult CheckCredentials(string username, string password, out string? role)
        {
            role = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string userQuery =
                    "SELECT Password, Role FROM LibraryAccount WHERE AccountName = @AccountName";

                using (SqlCommand cmd = new SqlCommand(userQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@AccountName", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return LoginResult.UserNotFound;
                        }

                        string storedPassword = reader.GetString(0);
                        string storedRole = reader.GetString(1);

                        if (storedPassword != password)
                        {
                            return LoginResult.WrongPassword;
                        }

                        role = storedRole;
                        return LoginResult.Success;
                    }
                }
            }
        }
        //ADD BOOK
        public void AddBook(Book AddBook)
        {
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string query = "INSERT INTO Book(BookName, Author, BookPage, Status)" +
                    "VALUES(@BookName, @Author, @BookPage, @Status)";
                using (SqlCommand cmd = new SqlCommand(query, Conn))
                {
                    cmd.Parameters.AddWithValue("@BookName", AddBook.BookName);
                    cmd.Parameters.AddWithValue("@Author", AddBook.Author);
                    cmd.Parameters.AddWithValue("@BookPage", AddBook.BookPages);
                    cmd.Parameters.AddWithValue("@Status", "Available");
                    cmd.ExecuteNonQuery();
                }
            }
        }
        //UPDATE BOOK
        public void UpdateBook(Book UpdateBook)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"UPDATE Book
                         SET BookName = @BookName,
                             Author = @Author,
                             BookPage = @BookPage,
                             Status = @Status
                         WHERE BookID = @BookID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookName", UpdateBook.BookName);
                    cmd.Parameters.AddWithValue("@Author", UpdateBook.Author);
                    cmd.Parameters.AddWithValue("@BookPage", UpdateBook.BookPages);
                    cmd.Parameters.AddWithValue("@Status", UpdateBook.Status);
                    cmd.Parameters.AddWithValue("@BookID", UpdateBook.BookID);

                    cmd.ExecuteNonQuery();
                }
            }
        }
        //CHECK IF THE ID EXIST
        public bool IsBookIDExist(int bookID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM Book WHERE BookID = @BookID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookID);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        public bool IsBookIDExistInBorrow(int bookID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM BorrowRecord WHERE BookID = @BookID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BookID", bookID);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        //CHECK IF THE BORROW ID EXIST
        public bool IsBorrowIDExist(int borrowID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM BorrowRecord WHERE BorrowID = @BorrowID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@BorrowID", borrowID);

                    int count = (int)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
        //GET ALL BOOKS
        public List<Book> GetAllBook()
        {
         
            List<Book> AllBooks = new List<Book>();
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string query = "SELECT BookID, BookName, Author, BookPage, Status FROM Book WHERE Status = 'Available'"; ;
                using (SqlCommand cmd = new SqlCommand(query, Conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Book s = new Book
                            {
                                BookID = reader.GetInt32(0),
                                BookName = reader.GetString(1),
                                Author = reader.GetString(2),
                                BookPages = reader.GetInt32(3),
                                Status = reader.GetString(4)
                            };
                            AllBooks.Add(s);
                        }
                    }
                }
            }
            return AllBooks;
        }
        //GET ALL BOOKS WITH ANY STATUS
        public List<Book> GetAllBooks()
        {

            List<Book> AllBooks = new List<Book>();
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string query = "SELECT BookID, BookName, Author, BookPage, Status FROM Book";
                using (SqlCommand cmd = new SqlCommand(query, Conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Book s = new Book
                            {
                                BookID = reader.GetInt32(0),
                                BookName = reader.GetString(1),
                                Author = reader.GetString(2),
                                BookPages = reader.GetInt32(3),
                                Status = reader.GetString(4)
                            };
                            AllBooks.Add(s);
                        }
                    }
                }
            }
            return AllBooks;
        }
        //VIEW ALL BORROWED BOOKS USER SIDE
        public List<Book> ViewBorrowedBooks()
        {

            List<Book> AllBooks = new List<Book>();
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string query = "SELECT BookID, BookName, Author, BookPage, Status FROM Book WHERE Status = 'Borrowed'"; ;
                using (SqlCommand cmd = new SqlCommand(query, Conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Book s = new Book
                            {
                                BookID = reader.GetInt32(0),
                                BookName = reader.GetString(1),
                                Author = reader.GetString(2),
                                BookPages = reader.GetInt32(3),
                                Status = reader.GetString(4)
                            };
                            AllBooks.Add(s);
                        }
                    }
                }
            }
            return AllBooks;
        }
        //VIEW ALL PENDING BOOKS
        public List<BorrowRecord> ViewPendingBooks()
        {
            List<BorrowRecord> pendingBooks = new List<BorrowRecord>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT BorrowID, BookID, BookName, BorrowDate, DueDate, BookStatus, Borrower 
                         FROM BorrowRecord 
                         WHERE BookStatus = 'Pending'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BorrowRecord record = new BorrowRecord
                        {
                            BorrowID = reader.GetInt32(0),
                            BookID = reader.GetInt32(1),
                            BookName = reader.GetString(2),
                            BorrowDate = reader.GetDateTime(3).ToString("yyyy-MM-dd"),
                            DueDate = reader.GetDateTime(4).ToString("yyyy-MM-dd"),
                            BookStatus = reader.GetString(5),
                            Borrower = reader.GetString(6)
                        };
                        pendingBooks.Add(record);
                    }
                }
            }

            return pendingBooks;
        }
        //VIEW ALL BORROWED LIBRARIAN SIDE
        public List<BorrowRecord> ViewBorrowBooks()
        {
            List<BorrowRecord> pendingBooks = new List<BorrowRecord>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT BorrowID, BookID, BookName, BorrowDate, DueDate, BookStatus, Borrower 
                         FROM BorrowRecord 
                         WHERE BookStatus = 'Borrowed'";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BorrowRecord record = new BorrowRecord
                        {
                            BorrowID = reader.GetInt32(0),
                            BookID = reader.GetInt32(1),
                            BookName = reader.GetString(2),
                            BorrowDate = reader.GetDateTime(3).ToString("yyyy-MM-dd"),
                            DueDate = reader.GetDateTime(4).ToString("yyyy-MM-dd"),
                            BookStatus = reader.GetString(5),
                            Borrower = reader.GetString(6)
                        };
                        pendingBooks.Add(record);
                    }
                }
            }

            return pendingBooks;
        }
        //DELETE BOOK
        public void DeleteBook(int BookID)
        {
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string query = "DELETE FROM Book WHERE BookID=@BookID";
                using (SqlCommand cmd = new SqlCommand(query, Conn))
                {
                    cmd.Parameters.AddWithValue("@BookID", BookID);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        //SEARCH BOOK (BY NAME)
        public List<Book> SearchBook(string BookName)
        {
            List<Book> ListSearchBook = new List<Book>();
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string query = "SELECT BookID, BookName, Author, BookPage, Status " +
                               "FROM Book WHERE BookName LIKE @BookName";
                using (SqlCommand cmd = new SqlCommand(query, Conn))
                {
                    cmd.Parameters.AddWithValue("@BookName", "%" + BookName + "%");
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Book SearchBook = new Book
                            {
                                BookID = reader.GetInt32(0),
                                BookName = reader.GetString(1),
                                Author = reader.GetString(2),
                                BookPages = reader.GetInt32(3),
                                Status = reader.GetString(4)
                            };
                            ListSearchBook.Add(SearchBook);
                        }
                    }
                }
            }
            return ListSearchBook;
        }
        //SEARCH BOOK (BY ID)
        public Book? SearchBookByID(int bookID)
        {
            using SqlConnection Conn = new SqlConnection(connectionString);
            Conn.Open();
            string query = "SELECT BookID, BookName, Author, BookPage, Status FROM Book WHERE BookID = @BookID";

            using SqlCommand cmd = new SqlCommand(query, Conn);
            cmd.Parameters.AddWithValue("@BookID", bookID);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Book
                {
                    BookID = reader.GetInt32(0),
                    BookName = reader.GetString(1),
                    Author = reader.GetString(2),
                    BookPages = reader.GetInt32(3),
                    Status = reader.GetString(4)
                };
            }
            return null;
        }
        //USERNAME VALIDATION
        public bool IsUsernameTaken(string username)
        {
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();

                string query = "SELECT COUNT(*) FROM LibraryAccount WHERE AccountName = @AccountName";

                using (SqlCommand cmd = new SqlCommand(query, Conn))
                {
                    cmd.Parameters.AddWithValue("@AccountName", username);

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            }
        }
        //VALIDATE PASSWORD
        public string ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Password cannot be empty.";

            List<string> errors = new List<string>();

            if (password.Length < 8)
                errors.Add("\nPassword must be at least 8 characters long.");

            if (!Regex.IsMatch(password, @"[A-Z]"))
                errors.Add("\nPassword must contain at least one uppercase letter.");

            if (!Regex.IsMatch(password, @"\d"))
                errors.Add("\nPassword must contain at least one number.");

            if (!Regex.IsMatch(password, @"[\W_]"))
                errors.Add("\nPassword must contain at least one special character.");

            if (errors.Count == 0)
                return "Valid";

            return string.Join(" ", errors);
        }
        //BORROW PENDING REPO
        public string SetBookToPending(int bookId)
        {
            string retrievedBookName = "";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string selectQuery = @"SELECT BookName 
                               FROM Book 
                               WHERE BookID = @BookID";

                using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@BookID", bookId);

                    object result = selectCmd.ExecuteScalar();
                    if (result != null)
                    {
                        retrievedBookName = result.ToString();
                    }
                }

                string updateQuery = @"UPDATE Book
                               SET Status = 'Pending'
                               WHERE BookID = @BookID";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@BookID", bookId);
                    updateCmd.ExecuteNonQuery();
                }
            }

            return retrievedBookName;
        }
        public string GetCurrentDateForSQL()
        {
            return DateTime.Now.ToString("yyyy-MM-dd");
        }
        //CREATE NEW BORROW
        public bool CreateBorrow(BorrowRecord borrowRecord)
        {
            using (SqlConnection Conn = new SqlConnection(connectionString))
            {
                Conn.Open();
                string insertQuery = "INSERT INTO BorrowRecord(BookID, BookName, BorrowDate,DueDate,BookStatus,Borrower) " +
                                     "VALUES(@BookID, @BookName, @BorrowDate, @DueDate, @BookStatus, @Borrower)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, Conn))
                {
                    insertCmd.Parameters.AddWithValue("@BookID", borrowRecord.BookID);
                    insertCmd.Parameters.AddWithValue("@BookName", borrowRecord.BookName);
                    insertCmd.Parameters.AddWithValue("@BorrowDate", borrowRecord.BorrowDate);
                    insertCmd.Parameters.AddWithValue("@DueDate", borrowRecord.DueDate);
                    insertCmd.Parameters.AddWithValue("@BookStatus", borrowRecord.BookStatus);
                    insertCmd.Parameters.AddWithValue("@Borrower", borrowRecord.Borrower);

                    insertCmd.ExecuteNonQuery();
                    Console.WriteLine("Pending Request");
                    return true;
                }
            }
        }
        //CONFIRM BOOK BORROW
        public void ConfirmBorrow(int borrowId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                int bookId;
                string selectQuery = @"SELECT BookID FROM BorrowRecord WHERE BorrowID = @BorrowID";
                using (SqlCommand selectCmd = new SqlCommand(selectQuery, conn))
                {
                    selectCmd.Parameters.AddWithValue("@BorrowID", borrowId);
                    object result = selectCmd.ExecuteScalar();

                    if (result == null)
                    {
                        throw new Exception("Borrow ID not found.");
                    }

                    bookId = (int)result;
                }

                string updateBorrowRecordQuery = @"UPDATE BorrowRecord
                                           SET BookStatus = 'Borrowed'
                                           WHERE BorrowID = @BorrowID";
                using (SqlCommand updateBorrowCmd = new SqlCommand(updateBorrowRecordQuery, conn))
                {
                    updateBorrowCmd.Parameters.AddWithValue("@BorrowID", borrowId);
                    updateBorrowCmd.ExecuteNonQuery();
                }

                string updateBookQuery = @"UPDATE Book
                                   SET Status = 'Borrowed'
                                   WHERE BookID = @BookID";
                using (SqlCommand updateBookCmd = new SqlCommand(updateBookQuery, conn))
                {
                    updateBookCmd.Parameters.AddWithValue("@BookID", bookId);
                    updateBookCmd.ExecuteNonQuery();
                }
            }
        }
        //RETRIEVE BOOK BY USERNAME
        public List<BorrowRecord> GetBorrowedBooksByUser(string username)
        {
            List<BorrowRecord> borrowedBooks = new List<BorrowRecord>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT BookID, BookName, BorrowDate, DueDate
            FROM BorrowRecord
            WHERE BookStatus = 'Borrowed'
            AND Borrower = @Borrower";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Borrower", username);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BorrowRecord record = new BorrowRecord
                            {
                                BookID = reader.GetInt32(0),
                                BookName = reader.GetString(1),
                                BorrowDate = reader.GetDateTime(2).ToString("yyyy-MM-dd"),
                                DueDate = reader.GetDateTime(3).ToString("yyyy-MM-dd"),
                            };

                            borrowedBooks.Add(record);
                        }
                    }
                }
            }

            return borrowedBooks;
        }
        //RETURN BOOK
        public void ReturnBook(int bookID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string updateBorrowRecord = @"
                    UPDATE BorrowRecord
                    SET BookStatus = 'Returned'
                    WHERE BookID = @BookID
                    AND BookStatus = 'Borrowed'";

                        using (SqlCommand cmd = new SqlCommand(updateBorrowRecord, conn, transaction))
                        {
                            cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;
                            cmd.ExecuteNonQuery();
                        }

                        string updateBook = @"
                    UPDATE Book
                    SET Status = 'Available'
                    WHERE BookID = @BookID";

                        using (SqlCommand cmd = new SqlCommand(updateBook, conn, transaction))
                        {
                            cmd.Parameters.Add("@BookID", SqlDbType.Int).Value = bookID;
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
