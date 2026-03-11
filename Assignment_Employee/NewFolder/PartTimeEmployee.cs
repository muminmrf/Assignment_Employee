namespace Assignment_Employee.NewFolder
{

    public class PartTimeEmployee : Employee
    {
        public int HoursWorked { get; set; }

        public decimal HourRate { get; set; }

        public PartTimeEmployee(string name, int hoursWorked, decimal hourRate)
            : base(name)
        {
            HoursWorked = hoursWorked;
            HourRate = hourRate;
        }

        public override void CalculateSalary()
        {
            Salary = HoursWorked * HourRate;
        }
    }
}
