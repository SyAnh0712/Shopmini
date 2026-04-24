using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopmini
{
     internal class Global
    {
        public static String getConnectionString()
        {
            String getstring = @"Data Source=msi\sqlserver;Initial Catalog=Shop;Integrated Security=True";
            return getstring;
        }

        public static SqlConnection GetConnection()
        {
            String conn_str = getConnectionString();
            SqlConnection connection = new SqlConnection(conn_str);
            if (connection.State != System.Data.ConnectionState.Open)
                connection.Open();

            return connection;
        }
    }
}
