using Assignment_Employee.NewFolder;

class Program
{
    static void Main(string[] args)
    {
        Employee emp1 = new FullTimeEmployee("Ahmad", 1000, 200);
        Employee emp2 = new PartTimeEmployee("Sara", 80, 10);
        Employee emp3 = new Intern("Ali", 300);

        emp1.CalculateSalary();
        emp2.CalculateSalary();
        emp3.CalculateSalary();

        emp1.PrintDetails();
        emp2.PrintDetails();
        emp3.PrintDetails();
    }
}