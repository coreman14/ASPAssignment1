using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//List to ignore DB
var books = new List<Book>
{
    new() {
        Title = "The little Mermaid",
        Author = "Someone",
        IBSN = "20",
        ID = 1,
        IsAvailable = false
    },
    new() {
        Title = "The Undertake",
        Author = "Anyone",
        IBSN = "30",
        ID = 2
    }
};
var readers = new List<Reader>
{
    new()
    {
        Email = "aaa@aaa.com",
        Name = "A real Name",
        ID = 1
    }
};
var borrowedBooks = new List<BorrowedBook>
{
    new()
    {
        ID = 1,
        BookId = 1,
        ReaderId = 1,
        BorrowedDate = DateTime.Now,

    }
};

app.MapGet("/", () => "Hello World!");

app.MapGet("/books", () => books);
app.MapGet("/book/{id}", (int id) => books.FirstOrDefault((x) => x.ID == id));
app.MapPost("/book", (Book book) => {
    book.ID = books.Max((x) => x.ID) + 1; //Set ID
    books.Add(book);
    return book;
});
app.MapPut("/book/{id}", (int id, Book book) => {
    Book? oldBook = books.FirstOrDefault((x) => x.ID == id);
    if (oldBook != null)
    {
        book.ID = id;
        books.Remove(oldBook);
        books.Add(book);
        return true;
    }
    return false;
});
app.MapDelete("/book/{id}", (int id) =>
{
    Book? book = books.FirstOrDefault((x) => x.ID == id);
    if (book != null)
    {
        books.Remove(book);
        return true;
    }
    return false;
});

app.MapGet("/readers", () => readers);
app.MapGet("/reader/{id}", (int id) => readers.FirstOrDefault((x) => x.ID == id));
app.MapPost("/reader", (Reader reader) => {
    reader.ID = readers.Max((x) => x.ID) + 1; //Set ID
    readers.Add(reader);
    return reader;
});
app.MapPut("/reader/{id}", (int id, Reader reader) => {
    Reader? oldReader = readers.FirstOrDefault((x) => x.ID == id);
    if (oldReader != null)
    {
        reader.ID = id;
        readers.Remove(oldReader);
        readers.Add(reader);
        return true;
    }
    return false;
});
app.MapDelete("/reader/{id}", (int id) =>
{
    Reader? reader = readers.FirstOrDefault((x) => x.ID == id);
    if (reader != null)
    {
        readers.Remove(reader);
        return true;
    }
    return false;
});

app.MapGet("/borrows", () => borrowedBooks);
app.MapGet("/borrow/{id}", (int id) => borrowedBooks.FirstOrDefault((x) => x.ID == id));
app.MapPost("/borrow", (BorrowedBook borrowedBook) => {
    borrowedBook.ID = borrowedBooks.Max((x) => x.ID) + 1; //Set ID
    borrowedBooks.Add(borrowedBook);
    return borrowedBook;
});
app.MapPut("/borrow/{id}", (int id, BorrowedBook borrowedBook) => {
    BorrowedBook? oldBorrowedBook = borrowedBooks.FirstOrDefault((x) => x.ID == id);
    if (oldBorrowedBook != null)
    {
        borrowedBook.ID = id;
        borrowedBooks.Remove(oldBorrowedBook);
        borrowedBooks.Add(borrowedBook);
        return true;
    }
    return false;
});
app.MapDelete("/borrow/{id}", (int id) =>
{
    BorrowedBook? borrowedBook = borrowedBooks.FirstOrDefault((x) => x.ID == id);
    if (borrowedBook != null)
    {
        borrowedBooks.Remove(borrowedBook);
        return true;
    }
    return false;
});




app.Run();

class Book
{
    public int ID { get; set; }
    public required string Title { get; set; }
    public required string Author { get; set; }
    public required string IBSN { get; set; }
    public bool IsAvailable { get; set; } = true;
}
class Reader
{
    public int ID { get; set; }
    public required string Name { get; set; }
    public required string Email { get; set; }

}

class BorrowedBook
{
    public int ID { get; set; }
    public required int BookId  { get; set; }
    public required int ReaderId  { get; set; }
    public int DaysToBorrow  { get; set; } = 7;
    public required DateTime BorrowedDate { get; set; }
    public DateTime? ReturnedDate  { get; set; } = null;
    public bool IsReturned { get => ReturnedDate != null; }
}
