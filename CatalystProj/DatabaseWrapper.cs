using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CatalystProj
{
    internal class DatabaseGateway
    {
        SqlConnection con;

        public DatabaseGateway(string serverName = "DESKTOP-OTH9NTQ", string dbName = "Management_System")
        {
            string cnstring = $"Data Source = {serverName}\\SQLEXPRESS; Initial Catalog={dbName}; Integrated Security = True; Encrypt=false";
            con = new SqlConnection(cnstring);
        }

        public void executeNonQuery(string sqlquery, List<string> parameters, List<string> values)
        {
            con.Open();
            SqlCommand cm = new SqlCommand(sqlquery, con);

            for (int i = 0; i < parameters.Count; i++)
            {
                cm.Parameters.AddWithValue(parameters[i], values[i]);
            }

            cm.ExecuteNonQuery();
            con.Close();
        }

        public List<List<string>> executeQuery(string sqlquery, List<string> parameters, List<string> values)
        {
            List<List<string>> result = new List<List<string>>();

            con.Open();
            SqlCommand cm = new SqlCommand(sqlquery, con);

            // Add parameters
            for (int i = 0; i < parameters.Count; i++)
            {
                cm.Parameters.AddWithValue(parameters[i], values[i]);
            }

            // Execute query
            SqlDataReader reader = cm.ExecuteReader();

            while (reader.Read())
            {
                List<string> row = new List<string>();

                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row.Add(reader[i].ToString());
                }

                result.Add(row);
            }

            reader.Close();
            con.Close();

            return result;
        }
    }
}