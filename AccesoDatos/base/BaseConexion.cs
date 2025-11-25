using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;

namespace AccesoDatos.Base
{
    public class BaseConexion
    {
        protected string cadena = CShrapEncryption.DecryptStrCnn(ConfigurationManager.ConnectionStrings["OraCnn"].ToString());
        //protected string cadena = "User ID=SII_DGAC; Password=123456; Data Source=SampleDataSource;";
        public string EjecutarConsulta(string consulta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand(consulta, cn))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.Clear();
                    cn.Open();

                    try
                    {
                        cmd.ExecuteNonQuery();

                        cn.Close();
                    }
                    catch (Exception e)
                    {
                        return "Error: " + e.Message;
                    }
                    
                    return "Ejecucion correcta";
                }
            }
        }
    }
}
