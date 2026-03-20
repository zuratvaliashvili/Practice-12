using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Models;

internal class Book
{
    private static int IdIncrementer = 1;
    public int Id;
    public string Title;
    public string Author;
    public string Genre;
    public int PublishedYear;


    public Book(string title, string author,string gener, int publishedYear)
    {
        Title = title;
        Author = author;
        Genre = gener;
        PublishedYear = publishedYear;
        Id = IdIncrementer;
        IdIncrementer++;
    } 

    public void PrintInfo()
    {
        Console.WriteLine("Id : " + Id);
        Console.WriteLine("Title : " + Title);
        Console.WriteLine("Author : " + Author);
        Console.WriteLine("Genre : " + Genre);
        Console.WriteLine("PublishedYear : " + PublishedYear);
        Console.WriteLine();
        Console.WriteLine("---------------------------------------");
        Console.WriteLine();
    }
}
