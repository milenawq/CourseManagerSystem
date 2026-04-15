using System;
using System.Runtime.CompilerServices;

namespace ConsoleApp1;

public class User
{
    public string Name {get; set;}
    public string Email {get; set;}
    private Course[] courses;

    public User(string name, string email)
    {
        Name = name;
        Email = email;
        courses = new Course[0];
    }
    public void AddCourse(Course course)
    {
        Course[] newCourse = new Course[courses.Length + 1];

        for (int i = 0; i < courses.Length; i++)
        {
            newCourse[i] = courses[i];
        }

        newCourse[courses.Length] = course;
        courses = newCourse;
    }

    public void RemoveCourse(Course course)
    {
        Course[] newCourses = new Course[courses.Length - 1];
        int index = -1;

        for (int i = 0; i < courses.Length; i++)
        {
            if (courses[i] == course)
            {
                index = i;
                break;
            } 
        }

        if (index == -1) 
            return;

        int j = 0;
        for (int i = 0; i < courses.Length; i++)
        {
            if (i != index)
            {
                newCourses[j] = courses[i];
                j++;
            }
        }

        courses = newCourses;

    }

    public decimal GetTotalAmount()
    {
        decimal totalAmount = 0m;

        for (int i = 0; i < courses.Length; i++)
        {
            totalAmount += courses[i].Price;
        }
        return totalAmount;
        
    }

    public void Show()
    {
        for (int i = 0; i < courses.Length; i++)
        {
            Console.WriteLine(courses[i]);
        }
    }

}
