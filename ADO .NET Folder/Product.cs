using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ado.NET_Demo.ADO_.NET_Folder
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
        {
            return $"Product [Id : {Id}, Name : {Name}, Price : {Price}]";
        }
    }

    public class Demo 
    {
        public static void A1()
    {
            Product p = new Product()
            {
                Name="Watch",
                Price = 20000,
            };

            string query = "insert into tblProduct([name],price) values(@name,@price)";
            string constring = "Server =DELL;Database = db168;Trusted_Connection = true;TrustServerCertificate=True;";

            SqlConnection con = new SqlConnection(constring);
            con.Open();

            SqlCommand  cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@name", p.Name);
            cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = p.Price;
            int res = cmd.ExecuteNonQuery();
            con.Close();
            string opRes = res > 0 ? "Data Added" : "Data Not Added";
            Console.WriteLine(opRes);

            //connection
            


        }
    }
}
