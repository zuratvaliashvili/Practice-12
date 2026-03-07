using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem;

internal class MemberService
{
    Member[] members = new Member[100];
    int cnt = 0;


    public void Initialize(int id, string FirstName, string LastName, int Age, string Email, string PersonalNumber)
    {
        for (int i = 0; i < members.Length; i++)
        {
            members[i] = new Member();
            members[i].Id = 0;
            members[i].FirstName = "";
            members[i].LastName = "";
            members[i].Age = 0;
            members[i].Email = "";
            members[i].PersonalNumber = "";
        }
        if(cnt == 0)
        {
            members[0].Id = id;
            members[0].FirstName = FirstName;
            members[0].LastName = LastName;
            members[0].Age = Age;
            members[0].Email = Email;
            members[0].PersonalNumber = PersonalNumber;
            cnt++;
            members[0].CreatedOn = DateTime.Now;
        }
        else
        {
            Console.WriteLine("Already Initialized!");
        }
    }

    public void AddMember(int id, string FirstName, string LastName, int Age, string Email, string PersonalNumber)
    {
        if(cnt > 0)
        {
            members[cnt].Id = id;
            members[cnt].FirstName = FirstName;
            members[cnt].LastName = LastName;
            members[cnt].Age = Age;
            members[cnt].Email = Email;
            members[cnt].PersonalNumber = PersonalNumber;
            members[cnt].CreatedOn = DateTime.Now;
            cnt++;
            
        }
        else
        {
            Console.WriteLine("Initialize First!");
        }

    }


    public void GetAllMembers()
    {
        for(int i = 0; i < 100; i++)
        {
            if(members[i].Id != 0)
            {
                members[i].PrintInfo();
            }
        }
    }

    public void UpdateMember(int id, string FirstName, string LastName, int Age, string Email, string PersonalNumber)
    {
        bool p = false;
        for (int i = 0; i < cnt; i++)
        {
            if (members[i].Id == id)
            {
                members[i].FirstName = FirstName;
                members[i].LastName = LastName;
                members[i].Age = Age;
                members[i].Email = Email;
                members[i].PersonalNumber = PersonalNumber;
                members[i].CreatedOn = DateTime.Now;
                p = true;
            }
        }
        if (p == false)
        {
            Console.WriteLine("Invalid Id");
        }
    }

    public void DeleteMember(int id)
    {
        bool p = false;
        for (int i = 0; i < cnt; i++)
        {
            if (members[i].Id == id)
            {
                members[i].Id = 0;
                p = true;
            }
        }
        if (p == false)
        {
            Console.WriteLine("Invalid Id");
        }
    }

}
