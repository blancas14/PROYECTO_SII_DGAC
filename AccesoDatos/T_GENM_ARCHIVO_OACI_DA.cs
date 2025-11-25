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

namespace AccesoDatos
{
    public class T_GENM_ARCHIVO_OACI_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_file_oaci(T_GENM_ARCHIVO_OACI o_T_GENM_ARCHIVO_OACI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_inserta_file_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Informe_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_OACI.ID_INFORME_OACI;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_GENM_ARCHIVO_OACI.DESCRIPCION);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_OACI.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_ARCHIVO_OACI.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_OACI.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_OACI.FEC_REG;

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
        public T_GENM_ARCHIVO_OACI prd_det_files_oaci(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI.prd_det_files_oaci", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Index);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ARCHIVO_OACI obj_Archivo = null;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Archivo = new T_GENM_ARCHIVO_OACI();
                        obj_Archivo.ID_ARCHIVO_OACI = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_OACI"]);
                        obj_Archivo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_Archivo.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_Archivo;
                }
            }
        }
    }
}
