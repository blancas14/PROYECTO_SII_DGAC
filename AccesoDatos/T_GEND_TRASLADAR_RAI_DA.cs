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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_TRASLADAR_RAI_DA : BaseConexion
    {
        public Dictionary<string, object> prd_save_enviar_rai(T_GEND_TRASLADAR_RAI o_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_save_enviar_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    
                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_REPORTE_RAI;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.ID_USUARIO;
                    cmd.Parameters.Add("In_Mensaje", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Rai.MENSAJE;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Rai.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Rai.FEC_REG;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Rai.ID_PERFIL;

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

        public List<T_GEND_TRASLADAR_RAI> prd_get_pasos_rai(int Id_Reporte_Rai)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_pasos_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Reporte_Rai", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Reporte_Rai;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_TRASLADAR_RAI> l_Datos = new List<T_GEND_TRASLADAR_RAI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_TRASLADAR_RAI obj_Datos = new T_GEND_TRASLADAR_RAI();
                        obj_Datos.PASO = DataUtil.ObjectToIntTryParse(dr["PASO"]);
                        obj_Datos.DESC_CT = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        obj_Datos.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        obj_Datos.MENSAJE = DataUtil.ObjectToStringTryParse(dr["MENSAJE"]);

                        l_Datos.Add(obj_Datos);
                    }

                    cn.Close();

                    return l_Datos;
                }
            }
        }

    }
}
