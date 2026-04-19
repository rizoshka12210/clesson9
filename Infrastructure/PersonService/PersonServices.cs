using System;
using lesson_9.Domain.Models;
namespace lesson_9.Infrastructure.PersonService;

// public class PersonServices
// {
//     private List<Person> persons = [];
//     public void AddPerson(Person person)
//     {
//         persons.Add(person);
//     }
//     public void GetInfo()
//     {
//         foreach (var person in persons)
//         {
//             System.Console.WriteLine(person.Id+" "+person.Name+" "+person.Surname+" "+person.Age);
//         }
//     }
// }

//1
// public class StudentService
// {
//     private List<Student> students = [];
//     public void AddStudent(Student student)
//     {
//         students.Add(student);
//     }
//     public List<Student> ShowStudents()
//     {
//         return students;
//     }
//     public string UpdateStudent(Student student)
//     {
//         var st = new Student();
//         foreach (var item in students)
//         {
//             if(item.Id == student.Id)
//             {
//                 st = item;
//             }
//         }
//         st.FullName = student.FullName;
//         st.Age = student.Age;
//         return "Student updated successfully.";
//     }
//     public string DeleteStudent(int id)
//     {
//         var st = new Student();
//         foreach (var item in students)
//         {
//             if(item.Id == id)
//             {
//                 st = item;
//             }
//         }
//         students.Remove(st);
//         return "Student deleted successfully.";
//     }

// }


//2
// public class StudentService
// {
//     private List<Student> students = new List<Student>();
//     public void CreateStudent(Student student)
//     {
//         students.Add(student);
//     }
//     public List<Student> GetStudents()
//     {
//         return students;
//     }
//     public void UpdateStudent(Student student)
//     {
//         Student existing = null;

//         foreach (var s in students)
//         {
//             if (s.Id == student.Id)
//             {
//                 existing = s;
//                 break;
//             }
//         }

//         if (existing != null)
//         {
//             existing.Name = student.Name;
//             existing.Age = student.Age;
//         }
//     }
//     public void DeleteStudent(int id)
//     {
//         Student toRemove = null;

//         foreach (var s in students)
//         {
//             if (s.Id == id)
//             {
//                 toRemove = s;
//                 break;
//             }
//         }

//         if (toRemove != null)
//         {
//             students.Remove(toRemove);
//         }
//     }
// }


//homework
//1

public class StudentService
{
    public List<Student> students = new List<Student>();

    public List<Student> GetStudents()
    {
        return students;
    }

    public void AddStudent(Student student)
    {
        students.Add(student);
    }

    public void UpdateStudent(Student student)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Id == student.Id)
            {
                students[i] = student;
            }
        }
    }

    public void Delete(int id)
    {
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Id == id)
            {
                students.RemoveAt(i);
            }
        }
    }
}


public class TeacherService
{
    public List<Teacher> teachers = new List<Teacher>();

    public List<Teacher> GetTeacher()
    {
        return teachers;
    }

    public void AddTeacher(Teacher teacher)
    {
        teachers.Add(teacher);
    }

    public void UpdateTeacher(Teacher teacher)
    {
        for (int i = 0; i < teachers.Count; i++)
        {
            if (teachers[i].Id == teacher.Id)
            {
                teachers[i] = teacher;
            }
        }
    }

    public void Delete(int id)
    {
        for (int i = 0; i < teachers.Count; i++)
        {
            if (teachers[i].Id == id)
            {
                teachers.RemoveAt(i);
            }
        }
    }
}

public class CourseService
{
    public List<Course> courses = new List<Course>();

    public List<Course> GetCourses()
    {
        return courses;
    }

    public void AddCourses(Course course)
    {
        courses.Add(course);
    }

    public void UpdateStudent(Course course)
    {
        for (int i = 0; i < courses.Count; i++)
        {
            if (courses[i].Id == course.Id)
            {
                courses[i] = course;
            }
        }
    }

    public void Delete(int id)
    {
        for (int i = 0; i < courses.Count; i++)
        {
            if (courses[i].Id == id)
            {
                courses.RemoveAt(i);
            }
        }
    }
}

public class PostService
{
    public List<Post> posts = new List<Post>();

    public List<Post> GetPosts()
    {
        return posts;
    }

    public void AddPost(Post post)
    {
        posts.Add(post);
    }

    public void UpdatePost(Post post)
    {
        for (int i = 0; i < posts.Count; i++)
        {
            if (posts[i].Id == post.Id)
            {
                posts[i] = post;
            }
        }
    }

    public void Delete(int id)
    {
        for (int i = 0; i < posts.Count; i++)
        {
            if (posts[i].Id == id)
            {
                posts.RemoveAt(i);
            }
        }
    }
}

