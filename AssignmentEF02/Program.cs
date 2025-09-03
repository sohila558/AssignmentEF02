using AssignmentEF02.Context;
using AssignmentEF02.Entities;

namespace AssignmentEF02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            AppDbContext context = new AppDbContext();

            #region Create - Insert
            //var instructor = new Instructor()
            //{
            //    Name = "Ahmed",
            //    Bonus = 2000,
            //    Salary = 12000,
            //    Address = "Cairo",
            //    Dept_Id = 1,
            //    HourRate = 300
            //};

            //var department = new Department()
            //{
            //    Name = "HR",
            //    Ins_Id = 1,
            //    HiringDate = DateTime.Now
            //};

            //var student01 = new Student()
            //{
            //    FName = "Sohila",
            //    LName = "Tarek",
            //    Address = "Cairo",
            //    Age = 24,
            //    Dep_Id = 1
            //};

            //var student02 = new Student()
            //{
            //    FName = "Rawan",
            //    LName = "Tarek",
            //    Address = "Cairo",
            //    Age = 24,
            //    Dep_Id = 1
            //};

            //context.Add(student01);
            //context.Add(student02);
            //context.Add(instructor);
            //context.Add(department); 
            //context.SaveChanges();

            #endregion

            #region Select
            //var Result = context.Students.Select(S => S.FName);

            //foreach (var item in Result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region Update
            //var Result = context.Departments.FirstOrDefault();

            //Result.Name = "hr";

            //context.SaveChanges(); 
            #endregion

            #region Delete
            //var Result = context.Students.LastOrDefault();

            //context.Students.Remove(Result);
            //context.SaveChanges(); 
            #endregion

        }
    }
}
