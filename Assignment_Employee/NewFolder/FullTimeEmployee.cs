namespace Assignment_Employee.NewFolder
{

    public class FullTimeEmployee : Employee
    {
        public decimal Bonus { get; set; }

        public FullTimeEmployee(string name, decimal salary, decimal bonus)
            : base(name)
        {
            Salary = salary;
            Bonus = bonus;
        }

        public override void CalculateSalary()
        {
            Salary = Salary + Bonus;
        }
    }
}
