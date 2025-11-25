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
    public class T_GEND_ARCHIVO_IDS_DA : BaseConexion
    {
        public List<T_GEND_ARCHIVO_IDS> prd_lista_files_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_lista_files_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_IDS> l_T_Gend_Archivo_IDS = new List<T_GEND_ARCHIVO_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_IDS obj_T_Gend_Archivo_IDS = new T_GEND_ARCHIVO_IDS();
                        obj_T_Gend_Archivo_IDS.XID_ARCHIVO_IDS = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_Gend_Archivo_IDS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        l_T_Gend_Archivo_IDS.Add(obj_T_Gend_Archivo_IDS);
                    }

                    cn.Close();
                    return l_T_Gend_Archivo_IDS;
                }
            }
        }

        public Dictionary<string, object> prd_insert_file_ids(T_GEND_ARCHIVO_IDS o_T_Gend_Archivo_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_insert_file_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_IDS.XID_AERONAVE_IDS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Gend_Archivo_IDS.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_IDS.ARCHIVO.Trim();                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_IDS.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_delete_file_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_delete_file_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Archivo_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;                    
                    cmd.Parameters.Add("Out_Ruta", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("ruta", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GEND_ARCHIVO_IDS prd_get_files_ids(T_GEND_ARCHIVO_IDS o_Gend_Archivo_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_get_files_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Archivo_IDS.XID_ARCHIVO_IDS.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_IDS obj_T_Gend_Archivo_IDS = null;
                    
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_Gend_Archivo_IDS = new T_GEND_ARCHIVO_IDS();
                        obj_T_Gend_Archivo_IDS.XID_ARCHIVO_IDS = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_IDS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_IDS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_Gend_Archivo_IDS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_T_Gend_Archivo_IDS;
                }
            }
        }

    }
}
