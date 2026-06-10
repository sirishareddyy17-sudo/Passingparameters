using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Passingparameters
{

    //passing parameters frormal and actual parametes
    //class MyClass
    //{
    //    internal void Add(int a,int b)
    //    {
    //        int c = a + b;//formal parameters
    //        Console.WriteLine("result is:" + c);//called function....
    //    }
    //}
    //internal class Program
    //{
    //    static void Main(string[] args)
    //    {
    //        MyClass obj=new MyClass();
    //        int x = 10;
    //        int y = 20;//actual parameters
    //        obj.Add(x,y);//calling functions

    //    }
    //}

    //sealed class example-1

    //    sealed    class Student
    //        {
    //            int sid;
    //            string sname;
    //            string college;

    //            public Student(int sid, string sname, string college)
    //            {
    //                this.sid = sid;
    //                this.sname = sname;
    //                this.college = college;
    //            }
    //            public void StudentDisplay()
    //            {
    //                Console.WriteLine("student id is:" + sid);

    //                Console.WriteLine("student name is:" + sname);

    //                Console.WriteLine("student college is:" + college);
    //            }
    //        }
    //        class College : Student
    //        {
    //            int cid;
    //            string cname;
    //            string address;

    //            public College(int cid, string cname, string address) : base(1, "siri", "xyz")
    //{
    //this.cid=cid;
    //this.cname=cname;
    //this.address=address;
    //}
    //public void CollegeDisplay()
    //            {
    //                Console.WriteLine("college id is : " + cid);
    //                Console.WriteLine("college name is : " + cname);
    //                Console.WriteLine("college address is : " + address);
    //                base.StudentDisplay();

    //            }
    //        }
    //internal class Program
    //    {
    //        static void Main(string[] args)
    //        {

    //            College c = new College(1, "xyzz", "hyd");
    //            c.CollegeDisplay();
    //        }
    //    }



    // It is sealed class inheritance not supports,,,so shows errpor if we inherit...
    //
    sealed class Employee
    {
        int eid;
        string ename;
        double esal;

        public Employee(int eid, string ename, double esal)
        {
            this.eid = eid;
            this.ename = ename;
            this.esal = esal;
        }
        public void EmployeeDisplay()
        {
            Console.WriteLine("employee name is :" + ename);
            Console.WriteLine("employee id is:" + eid);
            Console.WriteLine("employee salary is" + esal);
        }
    

    }
    //class Company : Employee
    //{
    //    int cid;
    //    string cname;

    //    public Company(int cid, string cname) : base(1, "siri", 10000)
    //    {
    //        this.cid = cid;
    //        this.cname = cname;
    //    }
    //    public void CompanyDisplay()
    //    {
    //        Console.WriteLine("company id is:" + cid);
    //        Console.WriteLine("company name is: " + cname);
    //        base.EmployeeDisplay();
    //    }
        
    //}
    internal class program
    {
        static void Main (string[] args)
        {
            //Company c = new Company(1, "infosys");
            //c.CompanyDisplay();
            Employee e = new Employee(1, "siri", 100000);
            e.EmployeeDisplay();
        }
    }
}




