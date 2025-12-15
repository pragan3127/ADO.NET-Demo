using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ado.NET_Demo.Assignment_Folder
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public override string ToString()
        {
            return $" Student : [Id :{Id} , Name :{Name}]";
        }
    }
    public class StudentData
    {
        public static void M2()
        {
            Student s = new Student()
            {
                Name = "Ganappa"
            };

            string query = "insert into tblStudent(Name) values(@Name)";
            string conString = "Server = DELL; Database = Employee; Trusted_Connection = True; TrustServerCertificate = True; ";

            SqlConnection con = new SqlConnection(conString);
            con.Open();

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", s.Name);

           int res = cmd.ExecuteNonQuery();
            con.Close();

           string opRes= res > 0 ? "Data Added Successfully" : "Failed to Added Data";
            Console.WriteLine(opRes);
            
        }
    }
}
