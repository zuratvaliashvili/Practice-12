using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace LibraryManagementSystem.Services;

internal static class BookService
{
    static Book[] books = new Book[100];
    private static int bookcount = 1;
    public static void Initialize()
    {
        Book[] initialBooks = new Book[10];

        initialBooks[0] = new Book("Clean Code", "Robert Martin", "Programming",2008);
        initialBooks[1] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[2] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[3] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[4] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[5] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[6] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[7] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[8] = new Book("Clean Code", "Robert Martin", "Programming", 2008);
        initialBooks[9] = new Book("Clean Code", "Robert Martin", "Programming", 2008);

        for (int i = 0; i < 10; i++) books[i] = initialBooks[i];
        bookcount = 10;
    }

    public static void AddBook(string title, string author, string gener, int publishedYear)
    {
        books[bookcount] = new Book(title, author, gener, publishedYear);
        bookcount++;
    }

    public static void GetAllBooks()
    {
        foreach(var book in books)
        {
            if(book != null)
            {
                book.PrintInfo();
            }
        }
    }

    public static void UpdateBook(int id, string title, string author, string gener, int publishedYear)
    {
        for(int i = 0; i < bookcount; i++)
        {
            if(books[i].Id == id)
            {
                books[i].Title = title;
                books[i].Author = author;
                books[i].Genre = gener;
                books[i].PublishedYear = publishedYear;
            }
        }
    }


    public static void DeleteBook(int id)
    {
        for(int i = 0; i < bookcount; i++)
        {
            if( books[i].Id == id)
            {
                books[i] = null;
                break;
            }
        }
    }

}