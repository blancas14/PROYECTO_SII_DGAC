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
    public class T_GEND_EVALUACION_ARCHIVO_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_file_eval(T_GEND_EVALUACION_ARCHIVO o_T_Gend_Evaluacion_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_file_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Eval_Complementaria", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.ID_EVALUACION_COMPLEMENTARIA;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Gend_Evaluacion_Archivo.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Evaluacion_Archivo.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.FEC_REG;
                    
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

        public T_GEND_EVALUACION_ARCHIVO prd_det_files_evaluacion(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_det_files_evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(Index);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_EVALUACION_ARCHIVO obj_l_T_Gend_Archivo_Lista = null;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_l_T_Gend_Archivo_Lista = new T_GEND_EVALUACION_ARCHIVO();
                        obj_l_T_Gend_Archivo_Lista.ID_EVALUACION_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_ARCHIVO"]);
                        obj_l_T_Gend_Archivo_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_l_T_Gend_Archivo_Lista;
                }
            }
        }
        public List<string> prd_listar_archivos_ide(int Id_Evaluacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_listar_archivos_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(Id_Evaluacion);
                    cmd.Parameters.Add("Out_Cur_Archivo_Eval", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<string> l_T_Gend_Archivo_Lista = new List<string>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EVALUACION_ARCHIVO obj_l_T_Gend_Archivo_Lista = new T_GEND_EVALUACION_ARCHIVO();
                        obj_l_T_Gend_Archivo_Lista.ID_EVALUACION_ARCHIVO = DataUtil.ObjectToIntTryParse(dr["ID_EVALUACION_ARCHIVO"]);
                        obj_l_T_Gend_Archivo_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        l_T_Gend_Archivo_Lista.Add(obj_l_T_Gend_Archivo_Lista.ARCHIVO);
                    }

                    cn.Close();
                    return l_T_Gend_Archivo_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_update_file_eval(T_GEND_EVALUACION_ARCHIVO o_T_Gend_Evaluacion_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_update_file_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Eval_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.ID_EVALUACION_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.FEC_REG;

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

        public Dictionary<string, object> prd_delete_file_eval(T_GEND_EVALUACION_ARCHIVO o_T_Gend_Evaluacion_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_delete_file_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Eval_Complementaria", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.ID_EVALUACION_COMPLEMENTARIA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Evaluacion_Archivo.FEC_REG;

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
