namespace Assignment_Employee.NewFolder
{

    public class Intern : Employee
    {
        public decimal Stipend { get; set; }

        public Intern(string name, decimal stipend)
            : base(name)
        {
            Stipend = stipend;
        }

        public override void CalculateSalary()
        {
            Salary = Stipend;
        }
    }
}
