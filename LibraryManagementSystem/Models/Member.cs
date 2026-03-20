using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Services;

namespace LibraryManagementSystem.Models;

internal class Member
{
    private static int IdIncrementer = 1;
    public int Id = 0;
    public string FirstName = "";
    public string LastName = "";
    public int Age = 0;
    public string Email = "";
    public string PersonalNumber = "";
    public DateTime CreatedOn;


    public Member(string first, string last, int age, string email, string personal)
    {
        Id = IdIncrementer;
        FirstName = first; LastName = last; Age = age; Email = email; PersonalNumber = personal;
        CreatedOn = DateTime.Now;
        IdIncrementer++;
    }

    public Member()
    {
        
        IdIncrementer++;
        Id = MemberService.membercount;
        FirstName = "";
        LastName = "";
        Age = 0;
        Email = "";
        PersonalNumber = "";
        CreatedOn = DateTime.Now;
    }

    public void PrintInfo()
    {
        Console.WriteLine("Id: " + Id);
        Console.WriteLine("Name: " + FirstName + " " +LastName);
        Console.WriteLine("Age: " + Age);
        Console.WriteLine("Email: " + Email);
        Console.WriteLine("PersonalNumber: " + PersonalNumber);
        Console.WriteLine("CreatedOn: " + CreatedOn.Date.ToShortDateString());
        Console.WriteLine("-----------------------");
    }
}

