using LibrarySystem.Models;
using System.Windows.Markup;
using static LibrarySystem.Models.LibraryRepository;
string connectionString = "Server=.\\SQLEXPRESS;Database=LibraryManagementSystem;Trusted_Connection=True;Encrypt=False;";
LibraryRepository LibraryRepo = new LibraryRepository(connectionString);
bool MenuRunning = true;

while (MenuRunning)
{
    Console.WriteLine("===========================");
    Console.WriteLine("Library System");
    Console.WriteLine("1.Create Account");//DONE (REPOSITORY)
    Console.WriteLine("2.Login Account");//DONE (REPOSITORY)
    Console.WriteLine("3.Exit");//DONE
    Console.Write("Choice: ");
    string MenuChoic = Console.ReadLine();
    if(!int.TryParse(MenuChoic, out int MenuChoice) || MenuChoice<1 || MenuChoice>3)
    {
        Console.WriteLine("Invalid Choice");
    }
    else
    {
        switch (MenuChoice) {
            //CREATE ACCOUNT
            case 1:
                LibraryAccount LibAcc = new LibraryAccount();
                Console.WriteLine("===========================\n");
                Console.WriteLine("\n===========================");
                Console.WriteLine("CREATE ACCOUNT");
                //CREATE USERNAME

                while (true)
                {
                    Console.Write("Username: ");
                    LibAcc.AccountName = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(LibAcc.AccountName))
                    {
                        Console.WriteLine("Invalid UserName");
                            continue;
                    }
                    if (LibraryRepo.IsUsernameTaken(LibAcc.AccountName))
                    {
                        Console.WriteLine("Username is already taken.");
                        Console.WriteLine("===========================");
                    }
                    else
                    {
                        break;
                    }
                }
                //CREATE PASSWORD

                bool Password = true;
                while (Password)
                {
                    Console.Write("Password: ");
                    LibAcc.Password = Console.ReadLine();
                    string Validation = LibraryRepo.ValidatePassword(LibAcc.Password);
                    if (Validation== "Valid")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("===========================");
                        Console.WriteLine(Validation);
                        Console.WriteLine("===========================\n");
                    }
                }
                LibraryRepo.CreateAccount(LibAcc);
                Console.WriteLine("===========================\n");
                break;
            case 2:
                string Role = "";
                string username;
                
                //LOGIN ACCOUNT(DONE)
                Console.WriteLine("===========================");
                Console.WriteLine("LOGIN ACCOUNT");
                //LOGIN USERNAME
                while (true)
                {
                    Console.Write("Username: ");
                    username = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(username))
                    {
                        Console.WriteLine("Invalid Username");
                        continue;
                    }
                    break;
                }

                // PASSWORD
                string password;
                while (true)
                {
                    Console.Write("Password: ");
                    password = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(password))
                    {
                        Console.WriteLine("Invalid Password");
                        continue;
                    }
                    break;
                }

                LoginResult result = LibraryRepo.CheckCredentials(username, password, out Role);

                switch (result)
                {
                    case LoginResult.Success:
                        Console.WriteLine("Login successful!");
                        break;

                    case LoginResult.UserNotFound:
                        Console.WriteLine("Username not found.");
                        break;

                    case LoginResult.WrongPassword:
                        Console.WriteLine("Wrong password.");
                        break;
                }
                string LogUsername = username;
                if (Role == "User")
                {
                    bool UserMenu = true;
                    while (UserMenu)
                    {
                        Console.WriteLine("===========================");
                        Console.WriteLine("Welcome To The Library System");
                        Console.WriteLine("===========================");
                        Console.WriteLine("Users Menu");
                        Console.WriteLine("===========================");
                        Console.WriteLine("1.View Available Books\n2.Search Book\n3.Borrow Book\n4.Return Book\n5.View My Borrowed Books & Due Dates\n6.Logout");
                        Console.Write("Choice: ");
                        string UserMenuChoic = Console.ReadLine();
                        Console.WriteLine("===========================");
                        if (!int.TryParse(UserMenuChoic, out int UserMenuChoice)||UserMenuChoice<1||UserMenuChoice>7)
                        {
                            Console.WriteLine("\n===========================");
                            Console.WriteLine("Invalid Choice");
                            Console.WriteLine("===========================\n");
                            continue;
                        }
                        else
                        {
                            switch (UserMenuChoice)
                            {
                                //1.VIEW AVAILABLE BOOKS (DONE)(DONE PAGINATION)
                                case 1:
                                    List<Book> books = LibraryRepo.GetAllBook();
                                    if (books.Count == 0)
                                    {
                                        Console.WriteLine("No Books Available");
                                    }
                                    else
                                    {
                                        int pageSize = 10;
                                        int totalBooks = books.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
                                        int currentPage = 1; 
                                        while (true)
                                        {
                                            if (totalBooks == 0)
                                            {
                                                Console.WriteLine("No Books Available");
                                                break;
                                            }

                                            int startIndex = (currentPage - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPage {currentPage}/{totalPages}");
                                            Console.WriteLine("========================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |", "BOOK ID", "BOOK NAME", "AUTHOR", "PAGES");
                                            Console.WriteLine("========================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                Book book = books[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |",
                                                    book.BookID,
                                                    book.BookName,
                                                    book.Author,
                                                    book.BookPages);
                                            }

                                            Console.WriteLine("========================================================================");

                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");
                                            if (!int.TryParse(Console.ReadLine(), out int nextPage) || nextPage == 0)
                                                break;

                                            if (nextPage < 1 || nextPage > totalPages)
                                            {
                                                Console.WriteLine("Invalid Page Number.");
                                                continue;
                                            }

                                            currentPage = nextPage;
                                        }
                                    }
                                    break;

                                // 2. SEARCH BOOKS
                                case 2:
                                    Console.WriteLine("Type The Book Name You Want To Find");
                                    while (true)
                                    {
                                        Console.Write("Book Name: ");
                                        string bookname = Console.ReadLine();

                                        if (string.IsNullOrWhiteSpace(bookname))
                                        {
                                            Console.WriteLine("Invalid Book Name");
                                            continue;
                                        }

                                        List<Book> searchBook = LibraryRepo.SearchBook(bookname);

                                        if (searchBook.Count == 0)
                                        {
                                            Console.WriteLine("Book Not Found In The Library.");
                                            continue;
                                        }

                                        int pageSize = 10;
                                        int totalBooks = searchBook.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
                                        int currentPage = 1;

                                        while (true)
                                        {
                                            int startIndex = (currentPage - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPage {currentPage}/{totalPages}");
                                            Console.WriteLine("========================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |", "BOOK ID", "BOOK NAME", "AUTHOR", "PAGES");
                                            Console.WriteLine("========================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                Book book = searchBook[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |",
                                                    book.BookID,
                                                    book.BookName,
                                                    book.Author,
                                                    book.BookPages);
                                            }

                                            Console.WriteLine("========================================================================");

                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");
                                            if (!int.TryParse(Console.ReadLine(), out int nextPage) || nextPage == 0)
                                                break;

                                            if (nextPage < 1 || nextPage > totalPages)
                                            {
                                                Console.WriteLine("Invalid Page Number.");
                                                continue;
                                            }

                                            currentPage = nextPage;
                                        }

                                        break;
                                    }
                                    break;
                                //3. BORROW BOOKS(DONE)
                                case 3:
                                    List<Book> Borrow = LibraryRepo.GetAllBook();

                                    if (Borrow.Count == 0)
                                    {
                                        Console.WriteLine("No Books Available");
                                    }
                                    else
                                    {
                                        int pageSize = 10;
                                        int totalBooks = Borrow.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
                                        int currentPage = 1;

                                        while (true)
                                        {
                                            if (totalBooks == 0)
                                            {
                                                Console.WriteLine("No Books Available");
                                                break;
                                            }

                                            int startIndex = (currentPage - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPage {currentPage}/{totalPages}");
                                            Console.WriteLine("========================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |", "BOOK ID", "BOOK NAME", "AUTHOR", "PAGES");
                                            Console.WriteLine("========================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                Book book = Borrow[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |",
                                                    book.BookID,
                                                    book.BookName,
                                                    book.Author,
                                                    book.BookPages);
                                            }

                                            Console.WriteLine("========================================================================");

                                            Console.WriteLine("Input The Book ID You Want To Borrow | 0 = Skip: ");
                                            Console.Write("BookID: ");
                                            string BookID = Console.ReadLine();

                                            if (int.TryParse(BookID, out int BookId))
                                            {
                                                if (BookId == 0)
                                                {

                                                }
                                                else if (LibraryRepo.IsBookIDExist(BookId))
                                                {
                                                    int loanDays = 0;
                                                    string BookName = LibraryRepo.SetBookToPending(BookId);

                                                    BorrowRecord NewReq = new BorrowRecord
                                                    {
                                                        BookID = BookId,
                                                        BookName = BookName,
                                                        Borrower = username,
                                                        BookStatus = "Pending"
                                                    };

                                                    Console.WriteLine("Days You Want To Borrow?");
                                                    Console.WriteLine("1. 7 Days");
                                                    Console.WriteLine("2. 14 Days");
                                                    Console.WriteLine("3. 21 Days");
                                                    Console.Write("Choice: ");
                                                    string Choice = Console.ReadLine();

                                                    if (int.TryParse(Choice, out int choice) && choice >= 1 && choice <= 3)
                                                    {
                                                        loanDays = choice switch
                                                        {
                                                            1 => 7,
                                                            2 => 14,
                                                            3 => 21,
                                                            _ => 7
                                                        };

                                                        DateTime borrowDate = DateTime.Now.Date;
                                                        DateTime dueDate = borrowDate.AddDays(loanDays);
                                                        NewReq.BorrowDate = borrowDate.ToString("yyyy-MM-dd");
                                                        NewReq.DueDate = dueDate.ToString("yyyy-MM-dd");
                                                        LibraryRepo.CreateBorrow(NewReq);
                                                        Console.WriteLine("Book Borrow Request Created Successfully.");
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("Invalid Choice");
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Book ID Does Not Exist");
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid ID");
                                            }

                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");
                                            if (!int.TryParse(Console.ReadLine(), out int nextPage) || nextPage == 0)
                                                break;

                                            if (nextPage < 1 || nextPage > totalPages)
                                            {
                                                Console.WriteLine("Invalid Page Number.");
                                                continue;
                                            }

                                            currentPage = nextPage;
                                        }
                                    }
                                    break;
                                //4. RETURN BOOKS
                                case 4:
                                    {
                                        int pageSize = 10;
                                        int currentPage = 1;

                                        while (true)
                                        {
                                            List<BorrowRecord> Return = LibraryRepo.GetBorrowedBooksByUser(username);
                                            int totalRecords = Return.Count;

                                            if (totalRecords == 0)
                                            {
                                                Console.WriteLine("No Borrowed Books.");
                                                break;
                                            }

                                            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                                            if (currentPage > totalPages)
                                                currentPage = totalPages;

                                            int startIndex = (currentPage - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalRecords);

                                            Console.WriteLine($"\nPage {currentPage}/{totalPages}");
                                            Console.WriteLine("================================================================================");
                                            Console.WriteLine("| {0,-3} | {1,-25} | {2,-12} | {3,-12} | {4,-12} |",
                                                "NO", "BOOK ID", "BOOK NAME", "BORROW DATE", "DUE DATE");
                                            Console.WriteLine("================================================================================");

                                            int number = startIndex + 1;
                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                var r = Return[i];
                                                Console.WriteLine("| {0,-3} | {1,-25} | {2,-12} | {3,-12} | {4,-12} |",
                                                    number++,
                                                    r.BookID,
                                                    r.BookName,
                                                    r.BorrowDate,
                                                    r.DueDate);
                                            }

                                            Console.WriteLine("================================================================================");
                                            Console.WriteLine("Enter The BookID You Want To Return (or press ENTER to skip):");
                                            Console.Write("BookID: ");
                                            string BookReturn = Console.ReadLine()?.Trim();

                                            if (!string.IsNullOrEmpty(BookReturn))
                                            {
                                                if (int.TryParse(BookReturn, out int Bookreturn))
                                                {
                                                    if (LibraryRepo.IsBookIDExistInBorrow(Bookreturn))
                                                    {
                                                        LibraryRepo.ReturnBook(Bookreturn);
                                                        Console.WriteLine("Return Successfully");
                                                        continue;
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("Invalid BookID");
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Invalid BookID");
                                                }
                                            }
                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");
                                            if (!int.TryParse(Console.ReadLine(), out int nextPage) || nextPage == 0)
                                                break;

                                            if (nextPage < 1 || nextPage > totalPages)
                                            {
                                                Console.WriteLine("Invalid Page Number.");
                                                continue;
                                            }

                                            currentPage = nextPage;
                                        }
                                    }
                                    break;
                                //5. VIEW MY BORROW BOOKS/DUE DATES(DONE)
                                case 5:
                                    List<BorrowRecord> records = LibraryRepo.GetBorrowedBooksByUser(username);

                                    if (records.Count == 0)
                                    {
                                        Console.WriteLine("No Borrowed Books.");
                                    }
                                    else
                                    {
                                        int pageSize = 10;
                                        int totalRecords = records.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                                        int currentPage = 1; 

                                        while (true)
                                        {
                                            if (totalRecords == 0)
                                            {
                                                Console.WriteLine("No Borrowed Books.");
                                                break;
                                            }

                                            int startIndex = (currentPage - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalRecords);

                                            Console.WriteLine($"\nPage {currentPage}/{totalPages}");
                                            Console.WriteLine("================================================================================");
                                            Console.WriteLine("| {0,-3} | {1,-25} | {2,-12} | {3,-12} | {4, -12} |",
                                                "NO","BOOK ID", "BOOK NAME", "BORROW DATE", "DUE DATE");
                                            Console.WriteLine("================================================================================");

                                            int number = startIndex + 1;
                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                var r = records[i];
                                                Console.WriteLine("| {0,-3} | {1,-25} | {2,-12} | {3,-12} | {4, -12} |",
                                                    number++,
                                                    r.BookID,
                                                    r.BookName,
                                                    r.BorrowDate,
                                                    r.DueDate);
                                            }

                                            Console.WriteLine("================================================================================");

                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");
                                            if (!int.TryParse(Console.ReadLine(), out int nextPage) || nextPage == 0)
                                                break;

                                            if (nextPage < 1 || nextPage > totalPages)
                                            {
                                                Console.WriteLine("Invalid Page Number.");
                                                continue;
                                            }

                                            currentPage = nextPage;
                                        }
                                    }
                                    break;
                                //6. LOGOUT (DONE)
                                case 6:
                                    Console.WriteLine("Logging Out........");
                                    UserMenu = false;
                                    break;
                            }
                        }
                    }
                }
                else if(Role == "Librarian")
                {
                    Book books = new Book();
                    bool LibrarianMenu = true;
                    while (LibrarianMenu)
                    {
                        Console.WriteLine("===========================");
                        Console.WriteLine("Welcome To The Library System");
                        Console.WriteLine("Librarian Menu");
                        Console.WriteLine("1.Add Book\n2.Update Book\n3.Remove Book\n4.View All Books\n5.View All Borrowed Books\n6.Approve/Return Record\n7.Logout");
                        Console.Write("Choice: ");
                        string UserMenuChoic = Console.ReadLine();
                        Console.WriteLine("===========================");
                        if (!int.TryParse(UserMenuChoic, out int UserMenuChoice) || UserMenuChoice < 1 || UserMenuChoice > 7)
                        {
                            Console.WriteLine("\n===========================");
                            Console.WriteLine("Invalid Choice");
                            Console.WriteLine("===========================\n");
                            continue;
                        }
                        else
                        {

                            switch (UserMenuChoice)
                            {
                                //1.ADD BOOK(DONE)
                                case 1:
                                        Console.WriteLine("\n===========================");
                                        Console.WriteLine("ADD BOOK");
                                    while (true)
                                    {
                                        Console.Write("Book Name: ");
                                        books.BookName = Console.ReadLine();
                                        if (string.IsNullOrWhiteSpace(books.BookName))
                                        {
                                            Console.WriteLine("Invalid Book Name");
                                            continue;
                                        }
                                        else
                                        {
                                            break;
                                        }
                                    }
                                    while (true)
                                    {
                                            Console.Write("Author Name: ");
                                            books.Author = Console.ReadLine();
                                            if (string.IsNullOrWhiteSpace(books.Author))
                                            {
                                                Console.WriteLine("Invalid Author Name");
                                                continue;
                                            }
                                            else
                                            {
                                                break;
                                            }
                                    }
                                    while (true)
                                    {
                                        Console.Write("Book Pages: ");
                                        string Pages = Console.ReadLine();
                                        if (!int.TryParse(Pages, out int bookpages)&&bookpages<1)
                                        {
                                            Console.WriteLine("Invalid Book Page");
                                            continue;
                                        }
                                        else
                                        {
                                            books.BookPages = bookpages;
                                            break;
                                        }
                                    }
                                    LibraryRepo.AddBook(books);
                                    Console.WriteLine("Book Add Successfully");
                                    Console.WriteLine("===========================");
                                    break;
                                //2. UPDATE BOOK (DONE)
                                case 2:
                                    Console.WriteLine("UPDATE BOOK");
                                    Console.WriteLine("Type The Book Name You Want To Update");

                                    while (true)
                                    {
                                        Console.Write("Book Name: ");
                                        string bookname = Console.ReadLine();

                                        if (string.IsNullOrWhiteSpace(bookname))
                                        {
                                            Console.WriteLine("Invalid Book Name");
                                            continue;
                                        }

                                        List<Book> searchBook = LibraryRepo.SearchBook(bookname);

                                        if (searchBook.Count == 0)
                                        {
                                            Console.WriteLine("Book Not Found In The Library.");
                                            continue;
                                        }

                                        int pageSize = 10;
                                        int totalBooks = searchBook.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
                                        int currentPage = 1;

                                        while (true)
                                        {
                                            if (totalBooks == 0)
                                            {
                                                Console.WriteLine("No Books Found.");
                                                break;
                                            }

                                            int startIndex = (currentPage - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPage {currentPage}/{totalPages}");
                                            Console.WriteLine("========================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |", "BOOK ID", "BOOK NAME", "AUTHOR", "PAGES");
                                            Console.WriteLine("========================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                Book book = searchBook[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} |",
                                                    book.BookID,
                                                    book.BookName,
                                                    book.Author,
                                                    book.BookPages);
                                            }

                                            Console.WriteLine("========================================================================");

                                            Console.WriteLine("Input Book ID Of The Book You Want To Update | 0 = Skip: ");
                                            Console.Write("BookID: ");
                                            string idInput = Console.ReadLine();

                                            if (int.TryParse(idInput, out int updateID))
                                            {
                                                if (updateID == 0)
                                                {
                                                }
                                                else if (LibraryRepo.IsBookIDExist(updateID))
                                                {
                                                    Book UpdateBook = new Book();
                                                    UpdateBook.BookID = updateID;

                                                    while (true)
                                                    {
                                                        Console.Write("Book Name: ");
                                                        UpdateBook.BookName = Console.ReadLine();
                                                        if (string.IsNullOrWhiteSpace(UpdateBook.BookName))
                                                        {
                                                            Console.WriteLine("Invalid Book Name");
                                                            continue;
                                                        }
                                                        break;
                                                    }

                                                    while (true)
                                                    {
                                                        Console.Write("Author: ");
                                                        UpdateBook.Author = Console.ReadLine();
                                                        if (string.IsNullOrWhiteSpace(UpdateBook.Author))
                                                        {
                                                            Console.WriteLine("Invalid Author Name");
                                                            continue;
                                                        }
                                                        break;
                                                    }

                                                    while (true)
                                                    {
                                                        Console.Write("Book Page: ");
                                                        string bookpage = Console.ReadLine();
                                                        if (int.TryParse(bookpage, out int bookpages) && bookpages < 1)
                                                        {
                                                            Console.WriteLine("Invalid Book Page");
                                                            continue;
                                                        }
                                                        UpdateBook.BookPages = bookpages;
                                                        break;
                                                    }

                                                    while (true)
                                                    {
                                                        Console.WriteLine("Book Status");
                                                        Console.WriteLine("1.Available");
                                                        Console.WriteLine("2.Unavailable");
                                                        Console.Write("Status: ");
                                                        string statuss = Console.ReadLine();
                                                        if (int.TryParse(statuss, out int statusss) && (statusss < 1 || statusss > 2))
                                                        {
                                                            Console.WriteLine("Invalid Status");
                                                            continue;
                                                        }
                                                        UpdateBook.Status = statusss == 1 ? "Available" : "Unavailable";
                                                        break;
                                                    }

                                                    LibraryRepo.UpdateBook(UpdateBook);
                                                    Console.WriteLine("Book Updated Successfully");

                                                    searchBook = LibraryRepo.SearchBook(bookname);
                                                    totalBooks = searchBook.Count;
                                                    totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
                                                    if (currentPage > totalPages) currentPage = totalPages;
                                                    continue;
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Book ID Does Not Exist");
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid ID input.");
                                            }

                                            if (totalBooks == 0)
                                            {
                                                Console.WriteLine("No Books Found.");
                                                break;
                                            }

                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");
                                            if (!int.TryParse(Console.ReadLine(), out int nextPage) || nextPage == 0)
                                                break;

                                            if (nextPage < 1 || nextPage > totalPages)
                                            {
                                                Console.WriteLine("Invalid page number.");
                                                continue;
                                            }

                                            currentPage = nextPage;
                                        }

                                        break;
                                    }
                                    break;
                                //3. REMOVE BOOK (DONE)
                                case 3:
                                    List<Book> bookssss = LibraryRepo.GetAllBooks();
                                    if (bookssss.Count == 0)
                                    {
                                        Console.WriteLine("No Books Available");
                                    }
                                    else
                                    {
                                        int pageSize = 10;
                                        int totalBooks = bookssss.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);
                                        int currentPage = 1;

                                        while (true)
                                        {
                                            if (totalBooks == 0)
                                            {
                                                Console.WriteLine("No Books Available");
                                                break;
                                            }

                                            int startIndex = (currentPage - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPage {currentPage}/{totalPages}");
                                            Console.WriteLine("=====================================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} | {4,-10} |", "BOOK ID", "BOOK NAME", "AUTHOR", "PAGES", "STATUS");
                                            Console.WriteLine("=====================================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                Book book = bookssss[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} | {4,-10} |",
                                                    book.BookID,
                                                    book.BookName,
                                                    book.Author,
                                                    book.BookPages,
                                                    book.Status);
                                            }

                                            Console.WriteLine("=====================================================================================");

                                            Console.WriteLine("Input The Book ID You Want To Remove In The System | 0 = Skip: ");
                                            Console.Write("Book ID: ");
                                            string bookid = Console.ReadLine();

                                            if (int.TryParse(bookid, out int delbook))
                                            {
                                                if (delbook == 0)
                                                {
   
                                                }
                                                else if (LibraryRepo.IsBookIDExist(delbook))
                                                {
                                                    LibraryRepo.DeleteBook(delbook);
                                                    Console.WriteLine("Book Removed Successfully");

                                                    bookssss = LibraryRepo.GetAllBooks();
                                                    totalBooks = bookssss.Count;
                                                    totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);

                                                    if (currentPage > totalPages) currentPage = totalPages;

                                                    continue;
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Book ID Does Not Exist");
                                                }
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid ID input.");
                                            }

                                            if (totalBooks == 0)
                                            {
                                                Console.WriteLine("No Books Available");
                                                break;
                                            }

                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");
                                            if (!int.TryParse(Console.ReadLine(), out int nextPage) || nextPage == 0)
                                                break;

                                            if (nextPage < 1 || nextPage > totalPages)
                                            {
                                                Console.WriteLine("Invalid page number.");
                                                continue;
                                            }

                                            currentPage = nextPage;
                                        }
                                    }
                                    break;
                                //4. VIEW ALL BOOKS (DONE)
                                case 4:
                                    List<Book> bookss = LibraryRepo.GetAllBooks();

                                    if (bookss.Count == 0)
                                    {
                                        Console.WriteLine("No Books Available");
                                    }
                                    else
                                    {
                                        int pageSize = 10;
                                        int totalBooks = bookss.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);

                                        int pageNumber = 1;

                                        while (true)
                                        {
                                            int startIndex = (pageNumber - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPAGE {pageNumber} / {totalPages}");
                                            Console.WriteLine("=====================================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} | {4,-10} |",
                                                "BOOK ID", "BOOK NAME", "AUTHOR", "PAGES", "STATUS");
                                            Console.WriteLine("=====================================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                Book book = bookss[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-20} | {3,-6} | {4,-10} |",
                                                    book.BookID,
                                                    book.BookName,
                                                    book.Author,
                                                    book.BookPages,
                                                    book.Status);
                                            }

                                            Console.WriteLine("=====================================================================================");
                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");

                                            string input = Console.ReadLine();

                                            if (input == "0")
                                                break;

                                            if (!int.TryParse(input, out pageNumber) ||
                                                pageNumber < 1 || pageNumber > totalPages)
                                            {
                                                Console.WriteLine("Invalid page number.");
                                                pageNumber = 1;
                                            }
                                        }
                                    }
                                    break;
                                //5. VIEW ALL BORROWED BOOKS (DONE)
                                case 5:
                                    List<BorrowRecord> Bor = LibraryRepo.ViewBorrowBooks();

                                    if (Bor.Count == 0)
                                    {
                                        Console.WriteLine("No Borrowed Books Available");
                                    }
                                    else
                                    {
                                        int pageSize = 10;
                                        int totalBooks = Bor.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);

                                        int pageNumber = 1;

                                        while (true)
                                        {
                                            int startIndex = (pageNumber - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPAGE {pageNumber} / {totalPages}");
                                            Console.WriteLine("=====================================================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-12} | {3,-12} | {4,-10} | {5,-15} |",
                                                "BorrowID", "Book Name", "Borrow Date", "Due Date", "Status", "Borrower");
                                            Console.WriteLine("=====================================================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                BorrowRecord record = Bor[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-12} | {3,-12} | {4,-10} | {5,-15} |",
                                                    record.BorrowID,
                                                    record.BookName,
                                                    record.BorrowDate,
                                                    record.DueDate,
                                                    record.BookStatus,
                                                    record.Borrower);
                                            }

                                            Console.WriteLine("=====================================================================================================");
                                            Console.Write($"Enter Page Number (1-{totalPages}) | 0 = Exit: ");

                                            string input = Console.ReadLine();

                                            if (input == "0")
                                                break;

                                            if (!int.TryParse(input, out pageNumber) ||
                                                pageNumber < 1 || pageNumber > totalPages)
                                            {
                                                Console.WriteLine("Invalid page number.");
                                                pageNumber = 1;
                                            }
                                        }
                                    }
                                    break;
                                //6. APPROVE/ RECORD RETURN(DONE)
                                case 6:
                                    List<BorrowRecord> pend = LibraryRepo.ViewPendingBooks();

                                    if (pend.Count == 0)
                                    {
                                        Console.WriteLine("No Pending Books Available");
                                    }
                                    else
                                    {
                                        int pageSize = 10;
                                        int totalBooks = pend.Count;
                                        int totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);

                                        int pageNumber = 1;

                                        while (true)
                                        {
                                            if (totalBooks == 0)
                                            {
                                                Console.WriteLine("No Pending Books Available");
                                                break;
                                            }

                                            int startIndex = (pageNumber - 1) * pageSize;
                                            int endIndex = Math.Min(startIndex + pageSize, totalBooks);

                                            Console.WriteLine($"\nPAGE {pageNumber} / {totalPages}");
                                            Console.WriteLine("=====================================================================================================");
                                            Console.WriteLine("| {0,-8} | {1,-25} | {2,-12} | {3,-12} | {4,-10} | {5,-15} |",
                                                "BorrowID", "Book Name", "Borrow Date", "Due Date", "Status", "Borrower");
                                            Console.WriteLine("=====================================================================================================");

                                            for (int i = startIndex; i < endIndex; i++)
                                            {
                                                BorrowRecord record = pend[i];
                                                Console.WriteLine("| {0,-8} | {1,-25} | {2,-12} | {3,-12} | {4,-10} | {5,-15} |",
                                                    record.BorrowID,
                                                    record.BookName,
                                                    record.BorrowDate,
                                                    record.DueDate,
                                                    record.BookStatus,
                                                    record.Borrower);
                                            }

                                            Console.WriteLine("=====================================================================================================");
                                            Console.WriteLine("Enter Page Number | A = Approve Book | 0 = Exit");
                                            Console.Write("Choice: ");
                                            string input = Console.ReadLine();

                                            if (input == "0")
                                                break;

                                            if (input.Equals("A", StringComparison.OrdinalIgnoreCase))
                                            {
                                                Console.Write("BorrowID: ");
                                                string borrow = Console.ReadLine();

                                                if (!int.TryParse(borrow, out int Borrow))
                                                {
                                                    Console.WriteLine("Invalid BorrowID");
                                                    continue;
                                                }

                                                if (LibraryRepo.IsBorrowIDExist(Borrow))
                                                {
                                                    LibraryRepo.ConfirmBorrow(Borrow);
                                                    Console.WriteLine("Request Approved");

                                                    pend = LibraryRepo.ViewPendingBooks();
                                                    totalBooks = pend.Count;
                                                    totalPages = (int)Math.Ceiling((double)totalBooks / pageSize);

                                                    if (pageNumber > totalPages)
                                                        pageNumber = totalPages == 0 ? 1 : totalPages;
                                                }
                                                else
                                                {
                                                    Console.WriteLine("BorrowID Does Not Exist");
                                                }

                                                continue;
                                            }
                                            if (!int.TryParse(input, out pageNumber) ||
                                                pageNumber < 1 || pageNumber > totalPages)
                                            {
                                                Console.WriteLine("Invalid Page Number.");
                                                pageNumber = 1;
                                            }
                                        }
                                    }
                                    break;
                                case 7:
                                    Console.WriteLine("Logging Out........");
                                    LibrarianMenu = false;
                                    break;
                            }
                        }
                    }
                }

                    break;
            case 3:
                Console.WriteLine("Thank You For Using The Library System");
                MenuRunning = false;
                break;
        }

    }
}