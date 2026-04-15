namespace Inheritance
{
    public class Sales : employee
    {
        public  decimal Salesvolume {get; set;}

        public decimal comossion { get; set; }
        public override decimal calculate()
        {
            return base.calculate() + calculateComossion();
        }
        public decimal calculateComossion()
        {
            return Salesvolume * comossion;
        }
        public override string ToString()
        {
            return $"Employee ID: {id}, \nName: {name}, \nLogged Hours: {loggedhours}, \nWage: {wage}, \nBaseSalary: {baseSalary()}, \nOvertime: {overTime()}, \nComossion:{calculateComossion()}, \nTotal Salary with Hardship: {calculate()}";
        }
    }




}
