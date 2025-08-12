using System;
using System.Data.SqlClient;
using System.Runtime.Remoting.Messaging;
using System.Text;

namespace SQL
{
    class Program
    {
        static void Main(string[] args)
        {
            String sqlServer = "SQL05";
            String database = "master";

            // Windows Authentication Login
            String conString = "Server = " + sqlServer + "; Database = " + database + "; Integrated Security = True;";

            SqlConnection con = new SqlConnection(conString);

            try
            {
                con.Open();
                Console.WriteLine("Auth success!");
            }
            catch
            {
                Console.WriteLine("Auth failed");
                Environment.Exit(0);
            }

            //WRITE CODE HERE!
            String querylogin = "SELECT SYSTEM_USER;";
            SqlCommand command = new SqlCommand(querylogin, con);
            SqlDataReader reader = command.ExecuteReader();
            reader.Read();
            Console.WriteLine("Logged in as: " + reader[0]);
            reader.Close();

            String queryUser = "SELECT USER_NAME();";
            command = new SqlCommand(queryUser, con);
            reader = command.ExecuteReader();
            reader.Read();
            Console.WriteLine("Mapped to the user: " + reader[0]);
            reader.Close();

            String queryPublicRole = "SELECT IS_SRVROLEMEMBER('public');";
            command = new SqlCommand(queryPublicRole, con);
            reader = command.ExecuteReader();
            reader.Read();
            if (reader[0].ToString() == "1")
            {
                Console.WriteLine("User is a member of public role");
            }
            else
            {
                Console.WriteLine("User is NOT a member of public role");
            }
            reader.Close();

            String querySysadminRole = "SELECT IS_SRVROLEMEMBER('sysadmin');";
            command = new SqlCommand(querySysadminRole, con);
            reader = command.ExecuteReader();
            reader.Read();
            if (reader[0].ToString() == "1")
            {
                Console.WriteLine("User is a member of sysadmin role");
            }
            else
            {
                Console.WriteLine("User is NOT a member of sysadmin role");
            }
            reader.Close();

            con.Close();
            //END OF CODE!

            con.Close();
        }
    }
}