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
    public class T_GEND_ARCHIVO_DISCREPANCIA_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_ARCHIVO_DISCREPANCIA_DS> prd_sel_files_discr(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_sel_files_discr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdArchivoDiscrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DISCREPANCIA_DS.Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DISCREPANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_DISCREPANCIA_DS> l_T_Gend_Archivo_Discrepancia_DS = new List<T_GEND_ARCHIVO_DISCREPANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_DISCREPANCIA_DS obj_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DISCREPANCIA_DS();
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA = CShrapEncryption.EncryptString(dr["ID_DISCREPANCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_INSPECCION = CShrapEncryption.EncryptString(dr["ID_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_T_Gend_Archivo_Discrepancia_DS.Add(obj_T_Gend_Archivo_Discrepancia_DS);
                    }

                    cn.Close();
                    return l_T_Gend_Archivo_Discrepancia_DS;
                }
            }
        }

        public Dictionary<string, object> prd_insert_file_discr(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_insert_file_discr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION.ToUpper().Trim();

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_IdArchivoDiscrepancia", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());
                    result.Add("IdArchivo", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_del_file_discr(string Id_Archivo_Discrepancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_del_file_discr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_IdArchivoDiscrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo_Discrepancia, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Ruta", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("ruta", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_act_file_discr(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_act_file_discr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Discrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION.ToUpper().Trim();

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_IdArchivoDiscrepancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DISCREPANCIA_DS, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());
                    result.Add("IdArchivo", CShrapEncryption.DecryptString(o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DISCREPANCIA_DS, VariablesWeb.AuthKey));
                    return result;

                }
            }
        }

        public T_GEND_ARCHIVO_DISCREPANCIA_DS prd_det_files(string Id_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_det_archivo_discrepancia", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Archivo, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ARCHIVO_DISCREPANCIA_DS obj_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DISCREPANCIA_DS();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        
                        obj_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(dr["ID_ARCHIVO_DISCREPANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_T_Gend_Archivo_Discrepancia_DS.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_T_Gend_Archivo_Discrepancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_T_Gend_Archivo_Discrepancia_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_T_Gend_Archivo_Discrepancia_DS;
                }
            }
        }

        public List<T_GEND_ARCHIVO_DISCREPANCIA_DS> prd_sel_files_adjuntos(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_GEND_ARCHIVO_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_sel_files_adjuntos", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspeccion_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_DISCREPANCIA.ID_INSPECCION_LISTA_DSA;
                    cmd.Parameters.Add("In_Id_Contenido_Lista", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_ARCHIVO_DISCREPANCIA.ID_CONTENIDO_LISTA_DSA;
                    cmd.Parameters.Add("Out_Cur_File", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ARCHIVO_DISCREPANCIA_DS> l_T_Gend_Archivo_Lista = new List<T_GEND_ARCHIVO_DISCREPANCIA_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ARCHIVO_DISCREPANCIA_DS obj_l_T_Gend_Archivo_Lista = new T_GEND_ARCHIVO_DISCREPANCIA_DS();
                        obj_l_T_Gend_Archivo_Lista.XID_XARCHIVO = CShrapEncryption.EncryptString(dr["IDX"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_l_T_Gend_Archivo_Lista.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_l_T_Gend_Archivo_Lista.FLG_ARCHIVO = DataUtil.ObjectToStringTryParse(dr["FLG_ARCHIVO"]);
                        obj_l_T_Gend_Archivo_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_CONTENIDO_LISTA_DSA"]);
                        obj_l_T_Gend_Archivo_Lista.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(dr["ID_INSPECCION_LISTA_DSA"]);

                        l_T_Gend_Archivo_Lista.Add(obj_l_T_Gend_Archivo_Lista);
                    }

                    cn.Close();
                    return l_T_Gend_Archivo_Lista;
                }
            }
        }

    }
}
