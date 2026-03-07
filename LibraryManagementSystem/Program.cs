using LibraryManagementSystem;

MemberService a = new MemberService();

a.Initialize(1212, "luka", "gelovani", 12, "fjojo764@gmail.com", "01026002406");
a.AddMember(1213, "luka", "gelovani", 12, "fjojo764@gmail.com", "01026002406");
a.UpdateMember(1213, "gela", "gelovani", 12, "fjojo764@gmail.com", "01026002406");
a.DeleteMember(1212);
a.GetAllMembers();




