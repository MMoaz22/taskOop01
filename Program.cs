namespace taskOop01
{
    internal class Program
    {

        class Book(string title, string author, string isbn)
        {
            public string Title = title;
            public string Author = author;
            public string ISBN = isbn;
            public bool IsAvailable = true;
        }
        class Library()
        {
            public List<Book> Books = new List<Book>();

            public void AddBook(Book book)
            {
                Books.Add(book);
                Console.WriteLine("Book added: " + book.Title);
            }

            public Book FindBook(string title)
            {
                for (int i = 0; i < Books.Count; i++)
                {
                    if (Books[i].Title.Contains(title))
                    {
                        return Books[i];
                    }
                }
                return null;
            }

            public void BorrowBook(string title)
            {
                Book book = FindBook(title);

                if (book == null)
                {
                    Console.WriteLine("Book not found.");
                }
                else if (book.IsAvailable == false)
                {
                    Console.WriteLine("Book already borrowed.");
                }
                else
                {
                    book.IsAvailable = false;
                    Console.WriteLine("You borrowed: " + book.Title);
                }
            }

            public void ReturnBook(string title)
            {
                Book book = FindBook(title);

                if (book == null)
                {
                    Console.WriteLine("Book not found.");
                }
                else if (book.IsAvailable == true)
                {
                    Console.WriteLine("Book was not borrowed.");
                }
                else
                {
                    book.IsAvailable = true;
                    Console.WriteLine("Book returned: " + book.Title);
                }
            }
        }


        static void Main(string[] args)
        {
            Library library = new Library();

            //library.AddBook(new Book("The Great Gatsby", "F. Scott Fitzgerald", "9780743273565"));
            //library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", "9780061120084"));
            //library.AddBook(new Book("1984", "George Orwell", "9780451524935"));

            //library.BorrowBook("Gatsby");
            //library.BorrowBook("1984");
            //library.BorrowBook("Harry Potter");

            
            //library.ReturnBook("Gatsby");
            //library.ReturnBook("Harry Potter");


            do
            {
                Console.WriteLine("welcome to the library\r\n" +
                    "Menu:\r\n" +
                    "1- Add Book\r\n" +
                    "2- search for books \r\n" +
                    "3- borrow books \r\n" +
                    "4- return books\r\n" +
                    "5 - Quit");
                int choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter book title:");
                        string title = Console.ReadLine();
                        Console.WriteLine("Enter book author:");
                        string author = Console.ReadLine();
                        Console.WriteLine("Enter book ISBN:");
                        string isbn = Console.ReadLine();
                        library.AddBook(new Book(title, author, isbn));
                        break;
                        case 2:
                            Console.WriteLine("Enter book title to search:");
                            string searchTitle = Console.ReadLine();
                            Book foundBook = library.FindBook(searchTitle);
                            break;
                        case 3:
                            Console.WriteLine("Enter book title to borrow:");
                            string borrowTitle = Console.ReadLine();
                            library.BorrowBook(borrowTitle);
                            break;
                        case 4:
                            Console.WriteLine("Enter book title to return:");
                            string returnTitle = Console.ReadLine();
                            library.ReturnBook(returnTitle);
                            break;
                        case 5:
                        Console.WriteLine("good bay");
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            while (true);
        }
    }
}
