using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace PatientEnquirySystem
{

    public static class Db
    {
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(
                ConfigurationManager
                    .ConnectionStrings["PatientEnquiryDb"]
                    .ConnectionString
            );
        }
    }
}