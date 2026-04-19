using lesson_9.Domain.Models;
using lesson_9.Infrastructure.PersonService;

// var person = new PersonServices();
// var AddStudent = person.AddPerson;
// while (true)
// {
//     System.Console.WriteLine(@"1.Show all persons:  
// 2.Add person.");
//     var input = Console.ReadLine();
//     switch (input)
//     {
//         case "1":
//         person.GetInfo();
//         break;
//         case "2":
//          System.Console.Write("Enter ID of person: ");
//             var i = Convert.ToInt32(Console.ReadLine());
//         System.Console.Write("Enter Name of person: ");
//             var n = Console.ReadLine();
//         System.Console.Write("Enter Surname of person: ");
//             var s = Console.ReadLine();
//             System.Console.Write("Enter age of person: ");
//             var age = Convert.ToInt32(Console.ReadLine());
//             var o = new Person(i,n,s,age);
//             AddStudent(o);
//             break;
//         default:
//             break;
//     }

// }


//1
// var service = new StudentService();

// while (true)
// {
//     System.Console.WriteLine(@"1 - Show all students.
// 2 - Add new student.
// 3 - Update student.
// 4 - Delete student.
// 0 - Exit.");
//     var input = Console.ReadLine();
//     switch (input)
//     {
//         case "1":
//             var students = service.ShowStudents();
//             foreach (var x in students)
//             {
//                 System.Console.WriteLine(x.FullName+" "+x.Age+" "+x.Id);
//             }
//             break;
//         case "2":
//         System.Console.Write("Enter id of student: ");
//             var id = Convert.ToInt32(Console.ReadLine());
//             System.Console.Write("Enter fullname of student: ");
//             var fn = Console.ReadLine();
//             System.Console.Write("Enter age of student: ");
//             var age = Convert.ToInt32(Console.ReadLine());
//             var s = new Student(fn,age,id);
//             service.AddStudent(s);
//             break;
//         case "3":
//         System.Console.Write("Enter id of student: ");
//             var ids = Convert.ToInt32(Console.ReadLine());
//             System.Console.Write("Enter fullname of student: ");
//             var new_fn = Console.ReadLine();
//             System.Console.Write("Enter age of student: ");
//             var new_age = Convert.ToInt32(Console.ReadLine());
//             var st = new Student(new_fn,new_age,ids);
//             System.Console.WriteLine(service.UpdateStudent(st));
//             break;
//         case "4":
//             System.Console.Write("Enter id of student: ");
//             var i = Convert.ToInt32(Console.ReadLine());
//             System.Console.WriteLine(service.DeleteStudent(i));
//             break;
//         case "0":
//         return;
//         default:
//             break;
//     }
// }

//2

// var service = new StudentService();
// service.CreateStudent(new Student { Id = 1, Name = "Ivan", Age = 20 });
// service.CreateStudent(new Student { Id = 2, Name = "Anna", Age = 22 });
// Console.WriteLine("After Create:");
// Print(service);
// service.UpdateStudent(new Student { Id = 1, Name = "Ivan Updated", Age = 21 });
// Console.WriteLine("After Update:");
// Print(service);
// service.DeleteStudent(2);
// Console.WriteLine("After Delete:");
// Print(service);
// void Print(StudentService service)
// {
//     foreach (var s in service.GetStudents())
//     {
//         Console.WriteLine($"Id: {s.Id}, Name: {s.Name}, Age: {s.Age}");
//     }
// }


//homework
//1
StudentService studentService = new StudentService();
Student s1 = new Student();
s1.Id = 1;
s1.Firstname = "Ali";
s1.Lastname = "Karimov";
s1.Address = "Dushanbe";
studentService.AddStudent(s1);
var students = studentService.GetStudents();
foreach (var s in students)
{
    Console.WriteLine(s.Firstname + " " + s.Lastname);
}
TeacherService teacherService = new TeacherService();
Teacher teacher1 = new Teacher();
teacher1.Id = 1;
teacher1.Firstname = "Rustam";
teacher1.Lastname = "Rahmonov";
teacher1.Position = "Senior Teacher";
teacher1.ExperienceAmount = 5;
teacherService.AddTeacher(teacher1);
Console.WriteLine("Teachers:");
foreach (var t in teacherService.GetTeacher())
{
    Console.WriteLine(t.Id + " " + t.Firstname + " " + t.Lastname);
}
CourseService courseService = new CourseService();
Course course1 = new Course();
course1.Id = 1;
course1.Title = "C# Basic";
course1.Description = "Programming course";
course1.Fee = 500;
course1.HasDiscount = true;
courseService.AddCourses(course1);
Console.WriteLine("Courses:");
foreach (var c in courseService.GetCourses())
{
    Console.WriteLine(c.Id + " " + c.Title + " " + c.Fee);
}
PostService postService = new PostService();
Post post1 = new Post();
post1.Id = 1;
post1.Title = "First Post";
post1.Description = "This is first post";
post1.VoteAmount = 10;
post1.CreatedAt = DateTime.Now;
postService.AddPost(post1);
Console.WriteLine("Posts:");
foreach (var p in postService.GetPosts())
{
    Console.WriteLine(p.Id + " " + p.Title + " Votes:" + p.VoteAmount);
}