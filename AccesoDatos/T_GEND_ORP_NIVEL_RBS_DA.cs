using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GEND_ORP_NIVEL_RBS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_insertar_orp(T_GEND_ORP_NIVEL_RBS o_GEND_ORP_NIVEL_RBS, XElement xEleContenido, XElement xEleResultado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_insertar_orp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_ORP_NIVEL_RBS.ID_VIGILANCIA_RBS;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GEND_ORP_NIVEL_RBS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GEND_ORP_NIVEL_RBS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GEND_ORP_NIVEL_RBS.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Contenido", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleContenido.ToString();
                    cmd.Parameters.Add("In_Xml_Resultado", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleResultado.ToString();


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    return result;


                }
            }

        }
    }
}
