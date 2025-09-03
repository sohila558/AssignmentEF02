using Demo.Context;
using Demo.Entities;

namespace Demo
{
    internal class Program
    {
        static void Main()
        {
            #region CRUD Operation
            // CRUD Operation
            // Create - Read - Update - Delete

            //AppDbContext context = new AppDbContext();

            //try
            //{
            //    // Code
            //}
            //finally
            //{
            //    context.Dispose();
            //}


            //using (AppDbContext context = new AppDbContext())
            //{
            //    // CRUD
            //}


            //using AppDbContext context = new AppDbContext();

            #region Create - Insert

            // Create - Insert

            //var Employee = new Employee()
            //{
            //    Name = "Ahmed Ali",
            //    Salary = 12000,
            //    Address = "Cairo",
            //    Age = 25
            //};

            //context.Add(Employee);

            //Employee.Name = "Khaled";

            //Console.WriteLine(context.Employees.Add(Employee).State); // Detchaed

            //context.Employees.Add(Employee);

            //Console.WriteLine(context.Employees.Add(Employee).State); // Added

            //var Result = context.SaveChanges();

            //Console.WriteLine(context.Employees.Add(Employee).State); // UnChanged

            //Employee.Name = "Omar";

            //Console.WriteLine(context.Employees.Add(Employee).State); // Modified

            //Console.WriteLine(Result);

            //context.Employees.Add(Employee);
            //context.SaveChanges();


            //Console.WriteLine(context.Employees.Add(Employee).State);
            //context.Entry(Employee).State = Microsoft.EntityFrameworkCore.EntityState.Added;
            //Console.WriteLine(context.Employees.Add(Employee).State);
            //context.SaveChanges(); 
            #endregion

            #region Read - Select

            // Read - Select

            // var Result = context.Employees.Where(E => E.Id == 40).FirstOrDefault();
            //var Result = context.Employees.FirstOrDefault(E => E.Id == 40);

            //Console.WriteLine(context.Entry(Result).State); // Unchanged

            // var Result = context.Employees.Select(E => E.Name);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item.Name);
            //}

            //Console.WriteLine(Result?.Name);
            //Console.WriteLine(Result?.Id); 
            #endregion

            #region Update

            // Update

            //var Result = context.Employees.FirstOrDefault(E => E.Id == 40);

            //Console.WriteLine(context.Entry(Result).State);

            //Result.Name = "Omar Ahmed";
            //Console.WriteLine(context.Entry(Result).State);

            //context.Update(Result);
            //Console.WriteLine(context.Entry(Result).State);

            //context.SaveChanges();
            //Console.WriteLine(context.Entry(Result).State); 
            #endregion

            #region Delete
            // Delete
            //var Result = context.Employees.FirstOrDefault(E => E.Id == 40);
            //Console.WriteLine(context.Entry(Result).State); // Unchanged 

            //context.Employees.Remove(Result);
            //Console.WriteLine(context.Entry(Result).State); // Deleted

            //context.SaveChanges();
            //Console.WriteLine(context.Entry(Result).State); // Detached 
            #endregion 
            #endregion








        }
    }
}
