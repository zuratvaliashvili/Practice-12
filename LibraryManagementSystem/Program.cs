using LibraryManagementSystem;
using LibraryManagementSystem.Services;
using LibraryManagementSystem.Models;


int ch = -1;

while (ch != 0)
{
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("1 - Register Member");
    Console.WriteLine("2 - Show All Members");
    Console.WriteLine("3 - Update Member");
    Console.WriteLine("4 - Delete Member");
    Console.WriteLine();
    Console.WriteLine("5 - Add Book");
    Console.WriteLine("6 - Show All Books");
    Console.WriteLine("7 - Update Book");
    Console.WriteLine("8 - Delete Book");
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("0 - Exit");
    Console.WriteLine("---------------------------");
    Console.WriteLine();
    Console.Write("Your Choice : ");
    ch = Convert.ToInt32(Console.ReadLine());


    switch (ch)
    {
        case 1:
            Member a = new Member();
            Console.Write("FirsName : ");
            a.FirstName = Console.ReadLine();
            Console.Write("LastName : ");
            a.LastName = Console.ReadLine();
            Console.Write("Age : ");
            a.Age = Convert.ToInt32(Console.ReadLine());
            Console.Write("email : ");
            a.Email = Console.ReadLine();
            Console.Write("PersonalNumber : ");
            a.PersonalNumber = Console.ReadLine();
            MemberService.AddMember(a);
        break;



        case 2:
            MemberService.GetAllMembers();
        break;


        case 3:
            int id1 = -1;
            Console.Write("Id : ");
            id1 = Convert.ToInt32(Console.ReadLine());
            Member b = new Member();
            Console.Write("FirsName : ");
            b.FirstName = Console.ReadLine();
            Console.Write("LastName : ");
            b.LastName = Console.ReadLine();
            Console.Write("Age : ");
            b.Age = Convert.ToInt32(Console.ReadLine());
            Console.Write("email : ");
            b.Email = Console.ReadLine();
            Console.Write("PersonalNumber : ");
            b.PersonalNumber = Console.ReadLine();
            MemberService.UpdateMember(id1, b);
        break;



        case 4:
            int id2 = -1;
            Console.Write("Id : ");
            id2 = Convert.ToInt32(Console.ReadLine());
            MemberService.DeleteMember(id2);
        break;

    }
    
    
}




