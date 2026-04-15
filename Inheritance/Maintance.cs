namespace Inheritance
{
    public class Maintance : employee
    {
        public const decimal hardship = 100m;
        public override decimal calculate()
        {
            return base.calculate() + hardship * base.calculate();
        }

        public override string ToString()
        {
            return $"Employee ID: {id}, \nName: {name}, \nLogged Hours: {loggedhours}, \nWage: {wage}, \nBaseSalary: {baseSalary()}, \nOvertime: {overTime()}, \nTotal Salary with Hardship: {calculate()}";
        }
    }




}
