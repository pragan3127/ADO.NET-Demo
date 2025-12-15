using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace Ado.NET_Demo.Assignment_Folder
{

    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }

        public override string ToString()
        {
            return $"Employee[Id : {Id}, Name : {Name}, Salary : {Salary}]";
        }
    }

    public  class EmployeeDetails
    {
        public static void M1()
        {
            Employee e = new Employee()
            {
                Name = "Shravani",
                Salary = 75000,
            };

            /*string query = "insert into tblEmployee(EmpName,Salary) values(@EmpName,@Salary)";
            string constring = "Server = DELL; Database = Employee; Trusted_Connection = True; TrustServerCertificate = True;";


            SqlConnection con = new SqlConnection(constring);
            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@EmpName", e.Name);
            cmd.Parameters.Add("@Salary",SqlDbType.Decimal).Value = e.Salary;

          int res =  cmd.ExecuteNonQuery();
            con.Close();

           string opRes= res > 0 ? "Data Added Successfully" : "Data Failed to Added";
            Console.WriteLine(opRes);*/


            //FOR UPDATION

            string query = "update tblStudent set Name='Sandhya' where [Name] = 'Sharavani'";
            string constring = "Server = DELL; Database = Employee; Trusted_Connection = True; TrustServerCertificate = True";
            SqlConnection con = new SqlConnection(constring);
            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);

            
        }
    }
}
