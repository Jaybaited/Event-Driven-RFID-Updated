using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RFIDAttendanceSystem.database
{
    public class DatabaseConnector
    {
        public String connectionString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;
        public String GetConnection()
        {
            return connectionString ?? string .Empty;
        }

    }
}
