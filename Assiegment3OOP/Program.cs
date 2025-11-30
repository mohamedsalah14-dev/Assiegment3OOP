namespace Assiegment3OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] employee = Employee.createEmployee(3);
            Employee.InsertEmployee(employee);
            Console.Clear();
            Employee.PrintEmployees(employee);
            Employee.SortArray(employee);



        }
    }
}
