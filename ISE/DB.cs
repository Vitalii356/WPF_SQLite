using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace ISE
{
    public static class DB
    {
        public static string GetConnectionString()
        {
            var connection = ConfigurationManager.ConnectionStrings["DefaultConnection"];
            if (connection == null)
                throw new Exception("Connection string 'DefaultConnection' not found");

            return connection.ConnectionString; 
        }
    }
}
