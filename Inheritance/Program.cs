using System;
namespace Inheritance
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Employee Details:\n");
            manager m = new manager()
            {
                id = 10,
                name = "John Doe",
                    loggedhours = 200,
                    wage = 20
            };
           

            Maintance ma = new Maintance()
            {
                id = 11,
                name = "Walter",
                loggedhours = 150,
                wage = 15
            };
          
            Sales s = new Sales()
            {
                id = 12,
                name = "Smith",
                loggedhours = 180,
                wage = 18,
                Salesvolume = 5000m
            };

            employee[] employees = new employee[] { m, ma, s };

            foreach (var emp in employees)
            {
                Console.WriteLine(emp);
                Console.WriteLine();
            }

            Console.ReadKey();
        }
    }




}
