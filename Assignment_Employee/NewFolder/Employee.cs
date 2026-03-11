namespace Assignment_Employee.NewFolder
{

    public abstract class Employee
    {
        public string Name { get; set; }

        public decimal Salary { get; protected set; }

        public Employee(string name)
        {
            Name = name;
        }

        public abstract void CalculateSalary();

        public void PrintDetails()
        {
            Console.WriteLine("-----------------------");
            Console.WriteLine("Employee Name: " + Name);
            Console.WriteLine("Salary: " + SalaryHelper.FormatSalary(Salary));
        }
    }
}
