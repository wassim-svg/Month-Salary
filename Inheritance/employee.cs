namespace Inheritance
{
    public class employee
    {

        public const int minloggedhours = 176;
        public int id {  get; set; }
        public string name { get; set; }

        public decimal loggedhours { get; set; }
        public decimal wage { get; set; }

        public virtual decimal calculate()
        {
            return baseSalary() + overTime();
        }

        public decimal baseSalary()
        {
            return wage * minloggedhours;
        }
        public decimal overTime()
        {
            var additionalhours = ((loggedhours - minloggedhours) > 0 ? (loggedhours - minloggedhours) : 0);

            return (wage * minloggedhours) + (additionalhours * wage * 1.5m);
        }

        

        public override string ToString()
        {
            return $"Employee ID: {id}, Name: {name}, Logged Hours: {loggedhours}, Wage: {wage}, BaseSalary: {baseSalary()}, Overtime: {overTime()}, Total Salary: {calculate()}";
        }
    }




}
