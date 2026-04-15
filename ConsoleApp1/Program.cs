using System;
using System.Net.NetworkInformation;

namespace ConsoleApp1;

public class Program
{
    static void Main()
    {
        User user = new User("Віка", "urh4@gmail.com");

        Course course1 = new FreeCourse("Англійська", "Для початківців");
        Course course2 = new PaidCourse("Німецька", "Про рівень", 800m);
        Course course3 = new PaidCourse("Французька", "Для початківців", 600m);
        Course course4 = new FreeCourse("Іспанська", "Для початківців");

        user.AddCourse(course1);
        user.AddCourse(course2);
        user.AddCourse(course3);
        user.AddCourse(course4);

        Console.WriteLine("Список курсів: ");
        user.Show();

        Console.WriteLine("Загальна вартість всіх курсів: " + user.GetTotalAmount());

        Console.WriteLine("Видалення курса: " + course2);
        user.RemoveCourse(course2);

        Console.WriteLine("Після видалення: ");
        user.Show();
        
    }
}