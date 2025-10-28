using System.ComponentModel.DataAnnotations;

namespace EmployeeDataAccess.Model;
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int YearsEmployed { get; set; }

    public Employee(int id, string name)
    {
        this.Id = id;
        this.Name = name;
    }

    public Employee(int id, string name, int yearsEmployed) : this(id, name)
    {
        YearsEmployed = yearsEmployed;
    }

    public Employee(string name, int yearsEmployed)
    {
        this.Name = name;
        YearsEmployed = yearsEmployed;
    }

    public Employee()
    {
    }
}