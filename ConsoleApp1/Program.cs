using EF_Session4.Contexts;
using EF_Session4.Models;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using TestContext context = new TestContext();
            // Mapping Strategies

            #region Loading ..
            //الخلاصة:

            //Eager Loading → كل حاجة في Query واحد(مناسب لو هتستخدم البيانات كلها).

            //Lazy Loading → البيانات تتجاب أول ما تطلبها(ممكن يعمل Queries كتير من غير ما تاخد بالك).

            //Explicit Loading → زي Lazy لكن انت اللي بتقرر امتى وإيه يتجاب(تحكم أكبر)

            #region Eager Loading ..
            //Eager Loading 
            // use it when you need all releated data
            // Benifits =>  reduce requests to DB 
            // Not Benifits =>  get all data without customize it

            //var res = context.Departments.Include(e=>e.Manager).FirstOrDefault(d=>d.Id==1);
            //Console.WriteLine($"Dept Name : {res.Name} , Manager Name : {res.Manager.Name}");   
            #endregion

            #region Explicit Loading ..
            // Benifits =>  NOT GET Needed data only if you need it and you must control on it 
            // tell him first give me department and then tell him second to give me manager of this department
            // Not Benifits =>  more requests to DB  not saved query

            // one to one
            //var dept = context.Departments.FirstOrDefault(d => d.Id == 1);
            //context.Entry(dept).Reference(d => d.Manager).Load();

            //Console.WriteLine($"Dept Name : {dept.Name} , Manager Name : {dept.Manager.Name}");

            //one to many 

            //var dept = context.Departments.FirstOrDefault(d => d.Id == 1);
            //context.Entry<Department>(dept).Collection(d => d.Students).Load();

            //foreach (var std in dept.Students) // if run this so it make the join 
            //{
            //    Console.WriteLine(std.FName);
            //}
            #endregion

            #region Lazy Loading ..
            // Benifits =>  NOT GET Needed data only if you need it and reduce requests to DB 
            // Not Benifits =>  
            // install Proxies
            // in Contexts in connection => .UseLazyLoadingProxies()
            // each class must be public and virtual Relation Property
            //var dept = context.Departments.FirstOrDefault(d => d.Id == 1);
            //foreach (var std in dept.Students) // if run this so it make the join 
            //{
            //    Console.WriteLine(std.FName);
            //}
            #endregion
            #endregion

            #region Data Seeding

            #region Manual
            // when make inserted by context 
            //var dept = new Department()
            //{
            //    Name = "HR"
            //};
            //context.Add(dept);
            //context.SaveChanges();
            #endregion

            #region by Migration
            // int configuring of student class
            // add-migration AddDataSeedingToStudentTable
            //S.HasData(new Student()
            //{
            //    Id = 10,
            //    FName = "Sobih",
            //    LName = "Mohamed",
            //    Address = "Cairo",
            //    Age = 22,
            //    DeptId = 1,
            //});
            #endregion

            #region From Files
            // put the file in the .net9 folder 
            // and then create folder called Data inside it class inside it method take the context 

            // and start read the file and convert it to list nad make add range
            //CompanyDataSeed.InitializeData(context);
            #endregion

            #endregion

            #region Join

            #region Inner Join
            // need get EmpId EmpName DeptName DeptId

            //Fluent Syntax
            //var res = context.Departments.Join(context.Instructors,
            //                                   d => d.Id,
            //                                   i => i.Id,
            //                                   (d, i) => new
            //                                   {
            //                                       deptId = d.Id,
            //                                       deptName = d.Name,
            //                                       empId = i.Id,
            //                                       empName = i.Name
            //                                   }
            //                                  ).ToList();
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            // Query Syntax
            //var res = from D in context.Departments
            //          join I in context.Instructors
            //          on D.Id equals I.Dept_ID
            //          select new
            //          {
            //              DeptId = D.Id,
            //              DeptName = D.Name,
            //              InstId = I.Id,
            //              InstName = I.Name
            //          };
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            // get department manager name and id and name and id for department
            //fluent syntax
            //var res = context.Instructors.Join(context.Departments,
            //                                   i => i.Id,
            //                                   d => d.Ins_Id,
            //                                   (i, d) => new
            //                                   {
            //                                       ManagerId = i.Id,
            //                                       ManagerName = i.Name,
            //                                       DeptId = d.Id,
            //                                       DeptName = d.Name
            //                                   }
            //                                  ).ToList();
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //query syntax
            //var res2 = from I in context.Instructors
            //          join D in context.Departments
            //          on I.Id equals D.Ins_Id
            //          select new
            //          {
            //              ManagerId = I.Id,
            //              ManagerName = I.Name,
            //              DeptId = D.Id,
            //              DeptName = D.Name
            //          };
            //foreach (var item in res2)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Outer Join => left outer join
            // make left outer join between department and instructor
            //Fluent
            //var res = context.Departments.GroupJoin(context.Instructors,
            //                                      d => d.Id,
            //                                      i => i.Dept_ID,
            //                                      (d, instructors) => new
            //                                      {
            //                                          Department = d,
            //                                          Instructors = instructors.DefaultIfEmpty()
            //                                      }
            //                                     ); // can make => .where(g=>g.Instructors.Count() > 1)
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item.Department.Name);
            //    Console.WriteLine("-----------");
            //    foreach (var inst in item.Instructors)
            //    {
            //        Console.WriteLine(inst.Name);
            //    }
            //    Console.WriteLine("=====================");
            //}

            // Query Syntax
            //var res = from D in context.Departments
            //          join I in context.Instructors
            //          on D.Id equals I.Dept_ID
            //          into DeptInst
            //          select new
            //          {
            //              Department = D,
            //              Instructors = DeptInst.DefaultIfEmpty()
            //          } 
            //          into Group
            //          where Group.Instructors.Count() >0 
            //          select Group;
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item.Department.Name);
            //    Console.WriteLine("-----------");
            //    foreach (var inst in item.Instructors)
            //    {
            //        Console.WriteLine(inst.Name);
            //    }
            //    Console.WriteLine("=====================");
            //}
            #endregion

            #region Cross Join
            // get all combinations between department and instructor
            // Query Syntax
            //var res = from D in context.Departments
            //          from I in context.Instructors
            //          select new
            //          {
            //              DeptName = D.Name,
            //              InstName = I.Name
            //          };

            //Fluent Syntax
            //var res = context.Departments.SelectMany(d => context.Instructors, (d, i) => new
            //{
            //    DeptName = d.Name,
            //    InstName = i.Name
            //});
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion

            #region TPC
            //1 Table-Per-Concrete-Class (TPC)

            // DbSet for FullTimeEmployee 
            // DbSet for PartTimeEmployee 

            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            //{
            //    Name = "John Doe",
            //    Age = 30,
            //    StartDate = DateOnly.FromDateTime(DateTime.Now),
            //    Salary = 60000m
            //};
            //context.FullTimeEmployees.Add(fullTimeEmployee);
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            //{
            //    Name = "Jane Smith",
            //    Age = 25,
            //    HourlyRate = 20m,
            //    CountOfHours = 120
            //};
            //context.PartTimeEmployees.Add(partTimeEmployee);
            //context.SaveChanges();
            #endregion

            #region TPH
            //2 Table-Per-Hierarchy (TPH)

            // DbSet for employee only 
            // and override onModelCreating method in TestContext class 
            // then modelBuilder.Entity<FullTimeEmployee>().HasBaseType<Employee>();
            // then modelBuilder.Entity<PartTimeEmployee>().HasBaseType<Employee>();
            // optional can edit on Discriminator column in migration file
            // by => modelBuilder.Entity<Employee>().HasDiscriminator<string>("EmpType")
            //                                      .HasValue<FullTimeEmployee>("FullTime")
            //                                      .HasValue<PartTimeEmployee>("PartTime")

            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            //{
            //    Name = "John Doe",
            //    Age = 30,
            //    StartDate = DateOnly.FromDateTime(DateTime.Now),
            //    Salary = 60000m
            //};
            //context.Employees.Add(fullTimeEmployee);
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            //{
            //    Name = "Jane Smith",
            //    Age = 25,
            //    HourlyRate = 20m,
            //    CountOfHours = 120
            //};
            //context.Employees.Add(partTimeEmployee);
            //context.SaveChanges();

            //var emps = context.Employees;
            //if (emps.Count() > 0)
            //{
            //    foreach (var item in emps.OfType<FullTimeEmployee>())
            //    {
            //        Console.WriteLine(item.Name + " " + item.Salary);
            //    }
            //    Console.WriteLine("====================");
            //    foreach (var item in emps.OfType<PartTimeEmployee>())
            //    {
            //        Console.WriteLine(item.Name + " " + item.HourlyRate);
            //    }
            //}
            #endregion

            #region TPT
            // Note: TPT is not natively supported in EF Core prior to version 5.0.
            // must override onModelCreating method in TestContext class
            // to make the modelBuilder.Entity<FullTimeEmployee>().ToTable("FullTimeEmployees");
            // to make the modelBuilder.Entity<PartTimeEmployee>().ToTable("PartTimeEmployees");

            // DbSet for FullTimeEmployee 
            // DbSet for PartTimeEmployee

            // if inserted in table fullTimeEmployees or partTimeEmployees
            // it also inserted in the main table Employees 
            // and if use Employee and insert it will not insert in the derived tables only Employee Table

            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            //{
            //    Name = "John Doe",
            //    Age = 30,
            //    StartDate = DateOnly.FromDateTime(DateTime.Now),
            //    Salary = 60000m
            //};
            //context.FullTimeEmployees.Add(fullTimeEmployee);
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            //{
            //    Name = "Jane Smith",
            //    Age = 25,
            //    HourlyRate = 20m,
            //    CountOfHours = 120
            //};
            //context.PartTimeEmployees.Add(partTimeEmployee);
            //context.SaveChanges();
            #endregion 
        }
    }
}
