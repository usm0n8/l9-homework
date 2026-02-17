using System;
using Domain.Models;

namespace Infrastructure.Services;

public class DepartamentService
{
    private List<Department> departments = new List<Department>();

    public List<Department> GetDepartments()
    {
        return departments;
    }

    public void AddDepartments(Department department)
    {
        departments.Add(department);
    }

    public int CountDepartments(Department department)
    {
        return departments.Count();
    }
}
