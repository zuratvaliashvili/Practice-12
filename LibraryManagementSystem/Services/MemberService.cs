using LibraryManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Services;

internal static class MemberService
{
    static Member[] members = new Member[100];

    public static int membercount = 0;

    public  static void Initialize()
    {
        Member a = new Member("giorgi","beria",12,"fjojo764@gmail.com","01026432406");
        members[membercount] = a;
        membercount++;
    }

    public static void AddMember(string first, string last, int age, string email, string personal)
    {
        Member member = new Member(first, last, age, email, personal);
        members[membercount] = member;
        membercount++;
    }

    public static void AddMember(Member a)
    { 
        members[membercount] = a;
        membercount++;
    }

    public static void GetAllMembers()
    {
        foreach(var member in members)
        {
            if (member != null)
            {
                member.PrintInfo();
            }
        }
    }


    public static void UpdateMember(int id, string first, string last, int age, string email, string personal)
    {
        foreach(var member in members)
        {
            if(member != null && member.Id == id)
            {
                member.FirstName = first;
                member.LastName = last;
                member.Age = age;
                member.Email = email;
                member.PersonalNumber = personal;
            }
        }
    }

    public static void UpdateMember(int id, Member a)
    {
        for (int i = 0; i < 100; i++)
        {
            if(members[i].Id == id)
            {
                members[i] = a; 
                break;
            }
        }
        

    }

    public static void DeleteMember(int id)
    {
        for(int i = 0; i < membercount; i++)
        {
            if(members[i].Id == id)
            {
                members[i] = null;
                break;
            }
        }
    }

}
