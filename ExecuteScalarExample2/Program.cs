using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace ExecuteScalarExample2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /* create reference variables */
            SqlConnection cn;
            SqlCommand cmd;

            /* create objects */
            cn = new SqlConnection();
            cmd = new SqlCommand();

            /* call properties */
            cn.ConnectionString = "data source=DESKTOP-S8CP3CH; integrated security=yes; initial catalog=SQLPRACTICE123";
            cmd.CommandText = "select count(*) from Employee";
            cmd.Connection = cn;

            /* call methods */
            cn.Open();
            object obj = cmd.ExecuteScalar();
            cn.Close();
            string n = Convert.ToString(obj);
            Console.WriteLine("Employee Count: " + n);
            Console.ReadKey();
        }
    }
}
