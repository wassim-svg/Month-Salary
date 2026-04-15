namespace Inheritance
{
    public class  manager: employee
    {
        public const decimal bonus = 500m;
        public override decimal calculate()
        {
            return base.calculate() + bonus * base.calculate();
        }

       public override string ToString()
        {
            return $"Employee ID: {id}, \nName: {name}, \nLogged Hours: {loggedhours}, \nWage: {wage}, \nBaseSalary: {baseSalary()}, \nOvertime: {overTime()}, \nTotal Salary with Bonus: {calculate()}";
        }


    }




}
