using System;

namespace lesson_9.Domain.Models;
//1
// public class Person
// {
//     public int Id{get;set;}
//     public string? Name{get;set;}
//     public string? Surname{get;set;}
//     public int Age{get;set;}
//     public  Person(int id,string? name,string? surname,int age)
//     {
//         Id = id;
//         Name = name;
//         Surname = surname;
//         Age = age;
//     }
// }


// public class Student
// {
//     public string? FullName{get;set;}
//     public int? Age {get;set;}
//      public int? Id{get;set;}

//     public Student(){}
//     public Student(string fullName,int age, int id)
//     {
//         FullName = fullName;
//         Age = age;
//         Id = id;
//     } 
// }


//2

// public class Student
// {
//     public int Id { get; set; }
//     public string? Name { get; set; }
//     public int Age { get; set; }
// }

//homework
//1

public class Student
{
    public int Id;
    public string? Firstname;
    public string? Lastname;
    public DateTime BirthDate;
    public string? Address;
}

public class Teacher
{
    public int Id;
    public string? Firstname;
    public string? Lastname;
    public string? Position;
    public int ExperienceAmount;
}

    public class Course
    {
        public int Id;
        public string? Title;
        public string? Description;
        public decimal Fee;
        public bool HasDiscount;
    }

public class Post
{
    public int Id;
    public string? Title;
    public string? Description;
    public int VoteAmount;
    public DateTime CreatedAt;
}
