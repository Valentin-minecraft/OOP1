namespace OOP_Fundamentals_Library
{
    public class Program
    {
        public static void Main(string[] args)
        {
            try
            {

                var customer = new Customer("Bob", 35, "CUST-001");

                var worker1 = new Worker("Anna", 28, "EMP-001", 50000, "Programer");
                var worker2 = new Worker("Max", 32, "EMP-002", 45000, "Nester");

                var manager = new Manager("Helen", 45, "MGR-001", 80000, "IT");

                Console.WriteLine("1. Team:");
                manager.AddToTeam(worker1);
                manager.AddToTeam(worker2);
                Console.WriteLine($"   {manager.Name} is leader {manager.Department}");
                Console.WriteLine($"   Team size: {manager.Team.Count}");
                Console.WriteLine($"   Team composition: {string.Join(", ", manager.Team.Select(w => w.Name))}\n");

           
                Console.WriteLine("2. Validation check:");
                try
                {
                    worker1.Age = -10; 
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"   Error: {ex.Message}\n");
                }

                Console.WriteLine("3. Polimorf output:");
                List<Person> people = new List<Person> { customer, worker1, worker2, manager };
                foreach (var person in people)
                {
                    person.PrintInfo();
                }
                Console.WriteLine();

            
                Console.WriteLine("4. Salary:");
                var payroll = new PayrollSystem();
                payroll.ProcessSalary(worker1);
                payroll.ProcessSalary(manager);
                Console.WriteLine();

              
                Console.WriteLine("5. Report:");
                ReportService.GenerateEmployeeReport(worker1);
                ReportService.GenerateEmployeeReport(manager);
                ReportService.GenerateCustomerReport(customer);
                Console.WriteLine();


                Console.WriteLine("6. Массовая обработка сотрудников:");
                var employees = new List<Employee> { worker1, worker2, manager };
                payroll.ProcessSalaries(employees);

             
                decimal totalSalary = employees.Sum(e => e.Salary);
                Console.WriteLine($"\nAll salary: {totalSalary}");

                Console.WriteLine("\nRefactoring done");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}