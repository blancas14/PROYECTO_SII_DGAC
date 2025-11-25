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
    public class T_GEND_ARCHIVO_LISTA_DSA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_file_lista_dsa(T_GEND_ARCHIVO_LISTA_DSA o_T_GEND_ARCHIVO_LISTA_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_inserta_file_lista_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contenido", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GEND_ARCHIVO_LISTA_DSA.ID_CONTENIDO_LISTA_DSA);
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GEND_ARCHIVO_LISTA_DSA.ID_INSPECCION_LISTA_DSA);                    
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_LISTA_DSA.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_LISTA_DSA.DESCRIPCION.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GEND_ARCHIVO_LISTA_DSA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_LISTA_DSA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_LISTA_DSA.FEC_REG;
                                        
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

        public List<T_GEND_ARCHIVO_LISTA_DSA> prd_sel_files_lista_dsa(T_GEND_ARCHIVO_LISTA_DSA o_T_GEND_ARCHIVO_LISTA_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_sel_files_lista_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contendio", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_LISTA_DSA.ID_CONTENIDO_LISTA_DSA;
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_LISTA_DSA> l_T_Gend_Archivo_Lista = new List<T_GEND_ARCHIVO_LISTA_DSA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_LISTA_DSA obj_l_T_Gend_Archivo_Lista = new T_GEND_ARCHIVO_LISTA_DSA();
                        obj_l_T_Gend_Archivo_Lista.XID_ARCHIVO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_l_T_Gend_Archivo_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        obj_l_T_Gend_Archivo_Lista.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_LISTA_DSA"]);                    
                        
                        l_T_Gend_Archivo_Lista.Add(obj_l_T_Gend_Archivo_Lista);
                    }

                    cn.Close();
                    return l_T_Gend_Archivo_Lista;
                }
            }
        }

        public T_GEND_ARCHIVO_LISTA_DSA prd_det_files_lista_dsa(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_det_files_lista_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(),VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_LISTA_DSA obj_l_T_Gend_Archivo_Lista = null;
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_l_T_Gend_Archivo_Lista = new T_GEND_ARCHIVO_LISTA_DSA();
                        obj_l_T_Gend_Archivo_Lista.XID_ARCHIVO_LISTA_DSA = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_LISTA_DSA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_l_T_Gend_Archivo_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        obj_l_T_Gend_Archivo_Lista.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_LISTA_DSA"]);
                                                
                    }

                    cn.Close();
                    return obj_l_T_Gend_Archivo_Lista;
                }
            }
        }

        public Dictionary<string, object> prd_delete_files_lista_dsa(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_delete_files_lista_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Ruta", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Archivo_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("ruta", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("cantidad", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public int prd_get_cantidad_file(T_GEND_ARCHIVO_LISTA_DSA o_T_GEND_ARCHIVO_LISTA_DSA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_get_cantidad_file", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GEND_ARCHIVO_LISTA_DSA.ID_CONTENIDO_LISTA_DSA);
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GEND_ARCHIVO_LISTA_DSA.ID_INSPECCION_LISTA_DSA);


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    int cantidad = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString());

                    cn.Close();
                    return cantidad;
                }
            }
        }

    }
}
