using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;
namespace AccesoDatos
{
    public class T_MAE_SUBCLASIFICACION_CERT_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_MAE_SUBCLASIFICACION_CERT> prd_select_subclasificacion(string Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_SELECT_SUBCLASIFICACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Giro, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Subclasificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SUBCLASIFICACION_CERT> l_T_MAE_SUBCLASIFICACION_CERT = new List<T_MAE_SUBCLASIFICACION_CERT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SUBCLASIFICACION_CERT o_T_MAE_SUBCLASIFICACION_CERT = new T_MAE_SUBCLASIFICACION_CERT();
                        o_T_MAE_SUBCLASIFICACION_CERT.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_MAE_SUBCLASIFICACION_CERT.XID_SUBCLASIFICACION_CERT = CShrapEncryption.EncryptString(dr["ID_SUBCLASIFICA_CERT_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_MAE_SUBCLASIFICACION_CERT.Add(o_T_MAE_SUBCLASIFICACION_CERT);
                    }

                    cn.Close();
                    return l_T_MAE_SUBCLASIFICACION_CERT;
                }
            }
        }
    }
}
