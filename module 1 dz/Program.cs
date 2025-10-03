using System;
using System.Collections.Generic;

class Book
{
    public string Title;
    public string Author;
    public string ISBN;
    public int Copies;
    public Book(string title,string author,string isbn,int copies)
    {
        Title =title;
        Author =author;
        ISBN= isbn;
        Copies =copies;
    }
}
class Reader
{
    public string Name;
    public int ReaderId;
    public Reader(string name,int readerId)
    {
        Name= name;
        ReaderId =readerId;
    }
}
class Library
{
    public List<Book> Books= new List<Book>();
    public List<Reader> Readers =new List<Reader>();
    public void AddBook(Book book)
    {
        Books.Add(book);
        Console.WriteLine($"Книга '{book.Title}' добавлена");
    }
    public void RemoveBook(string isbn)
    {
        Book book= Books.Find(b=>b.ISBN== isbn);
        if (book!=null)
        {
            Books.Remove(book);
            Console.WriteLine($"Книга '{book.Title}' удалена");
        }
        else
        {
            Console.WriteLine("Книга не найдена");
        }
    }

    public void RegisterReader(Reader reader)
    {
        Readers.Add(reader);
        Console.WriteLine($"Читатель {reader.Name} зарегистрирован");
    }

    public void BorrowBook(string isbn, int readerId)
    {
        Book book = Books.Find(b => b.ISBN == isbn);
        Reader reader = Readers.Find(r=> r.ReaderId == readerId);

        if (book !=null &&reader!= null&&book.Copies >0)
        {
            book.Copies--;
            Console.WriteLine($"Читатель {reader.Name} взял книгу '{book.Title}'. Осталось {book.Copies} экз");
        }
        else
        {
            Console.WriteLine("Невозможно выдать книгу");
        }
    }
    public void ReturnBook(string isbn, int readerId)
    {
        Book book= Books.Find(b=>b.ISBN== isbn);
        Reader reader =Readers.Find(r=>r.ReaderId== readerId);
        if (book != null && reader != null)
        {
            book.Copies++;
            Console.WriteLine($"Читатель {reader.Name} вернул книгу '{book.Title}'. Теперь {book.Copies} экз");
        }
        else
        {
            Console.WriteLine("Невозможно вернуть книгу");
        }
    }
}
class Program
{
    static void Main()
    {
        Library library = new Library();
        Book book1 = new Book("Война и мир", "Л. Толстой", "111", 3);
        Book book2 = new Book("Преступление и наказание", "Ф. Достоевский", "222", 2);
        library.AddBook(book1);
        library.AddBook(book2);
        Reader reader1 = new Reader("Моисеев Руслан", 1);
        Reader reader2 = new Reader("Абубакаров Тимур", 2);
        library.RegisterReader(reader1);
        library.RegisterReader(reader2);
        library.BorrowBook("111", 1);
        library.BorrowBook("222", 2);
        library.ReturnBook("111", 1);
        library.RemoveBook("222");
        Console.ReadLine();
    }
}
