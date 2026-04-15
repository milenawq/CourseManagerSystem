using System;
using System.Dynamic;

namespace ConsoleApp1;

public class Course
{
    public string Name {get; set;}
    public string Description {get; set;}
    public decimal Price {get; protected set;}
    
    public Course(string name, string description, decimal price)
    {
        Name = name;
        Description = description;
        Price = price;   
    }

    public override string ToString()
    {
        return $"{Name} - {Description}, Ціна: {Price}";
    }

}
