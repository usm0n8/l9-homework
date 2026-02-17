using System;

namespace Domain.Models;

public class Employees
{
    public class Employee
{
    public string Firstname {get; set;} = "";

    public string Lastname {get; set;} = "";

    public int BirthDate {get; set;}

    public decimal Salary{get; set;}

    public Department Department {get; set;}
}
}
