using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_MENSAJE_ERROR_RAI_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_mensaje_error_rai(T_GEND_MENSAJE_ERROR_RAI o_Data)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_inserta_mensaje_error_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Data.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Campo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.CAMPO);
                    cmd.Parameters.Add("In_Mensaje_Error", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.MENSAJE_ERROR);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Data.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Data.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Data.FEC_REG;
                    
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

        public List<T_GEND_MENSAJE_ERROR_RAI> prd_get_mensaje_error_rai(int Id_Reporte_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_mensaje_error_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Reporte_Rai;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    
                    List<T_GEND_MENSAJE_ERROR_RAI> l_Mensaje = new List<T_GEND_MENSAJE_ERROR_RAI>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_MENSAJE_ERROR_RAI o_Data = new T_GEND_MENSAJE_ERROR_RAI();
                        o_Data.ID_MENSAJE_ERROR_RAI = DataUtil.ObjectToIntTryParse(dr["ID_MENSAJE_ERROR_RAI"]);
                        o_Data.CAMPO = DataUtil.ObjectToStringTryParse(dr["CAMPO"]);
                        o_Data.MENSAJE_ERROR = DataUtil.ObjectToStringTryParse(dr["MENSAJE_ERROR"]);
                        l_Mensaje.Add(o_Data);
                    }
                    


                    cn.Close();
                    return l_Mensaje;
                }
            }
        }

    }
}
