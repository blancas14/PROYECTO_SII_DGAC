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
    public class T_GENM_NOTIFICACION_EXAMEN_PVE_DA : BaseConexion
    {
        public Dictionary<string, object> prd_Insert_Notifica_Examen_Pve(T_GENM_NOTIFICACION_EXAMEN_PVE o_Genm_Notifica_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_INSERT_NOTIFICA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Notificacion_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Notifica_Examen_Pve.ID_NOTIFICACION_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Contenido", OracleDbType.Clob, ParameterDirection.Input).Value = o_Genm_Notifica_Examen_Pve.CONTENIDO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Notifica_Examen_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Notifica_Examen_Pve.FEC_REG;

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
        public T_GENM_NOTIFICACION_EXAMEN_PVE prd_Get_Notifica_Examen_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_GET_NOTIFICA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_NOTIFICACION_EXAMEN_PVE o_Genm_Notifica_Examen_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Notifica_Examen_Pve = new T_GENM_NOTIFICACION_EXAMEN_PVE();
                        o_Genm_Notifica_Examen_Pve.XID_NOTIFICACION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_NOTIFICACION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Notifica_Examen_Pve.CONTENIDO = DataUtil.ObjectToString(dr["CONTENIDO"]);
                    }

                    cn.Close();

                    return o_Genm_Notifica_Examen_Pve;
                }
            }
        }
    }
}
