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
    public class T_GEND_ARCHIVO_VUELO_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_file_vuelo(T_GEND_ARCHIVO_VUELO o_T_Gend_Archivo_Vuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_inserta_file_vuelo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vuelo_Pertubador", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Vuelo.ID_VUELO_PERTUBADOR;
                    cmd.Parameters.Add("In_Id_Tipo_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Vuelo.ID_TIPO_ARCHIVO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Gend_Archivo_Vuelo.DESCRIPCION);
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Vuelo.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Vuelo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Vuelo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Vuelo.FEC_REG;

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
        public T_GEND_ARCHIVO_VUELO prd_det_files_vuelo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PASAJERO_PERTUBADOR.prd_det_files_vuelo", cn))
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

                    T_GEND_ARCHIVO_VUELO obj_l_T_Gend_Archivo_Lista = null;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_l_T_Gend_Archivo_Lista = new T_GEND_ARCHIVO_VUELO();
                        obj_l_T_Gend_Archivo_Lista.ID_ARCHIVO_VUELO = DataUtil.ObjectToIntTryParse(dr["ID_ARCHIVO_VUELO"]);
                        obj_l_T_Gend_Archivo_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_l_T_Gend_Archivo_Lista;
                }
            }
        }
    }
}
