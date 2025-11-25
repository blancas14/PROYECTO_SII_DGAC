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
    public class T_GENM_REPOSITORIO_DA : BaseConexion
    {
        public T_GENM_REPOSITORIO prd_listar_archivo_dgacx(int Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_DGAC.prd_listar_archivo_dgac", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = Index;
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_REPOSITORIO o_Genm_Archivo = new T_GENM_REPOSITORIO();

                    o_Genm_Archivo.l_Genm_Carpeta = new List<T_MAE_CARPETA_DGAC>();
                    o_Genm_Archivo.l_Gend_Archivo = new List<T_GENM_REPOSITORIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARPETA_DGAC obj_Genm_Carpeta = new T_MAE_CARPETA_DGAC();
                        obj_Genm_Carpeta.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_DGAC"]);
                        obj_Genm_Carpeta.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        //obj_Genm_Archivo.SELECTED = (obj_Genm_Archivo.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO);

                        o_Genm_Archivo.l_Genm_Carpeta.Add(obj_Genm_Carpeta);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_REPOSITORIO obj_Genm_Archivo = new T_GENM_REPOSITORIO();
                        obj_Genm_Archivo.ID_REPOSITORIO = Convert.ToInt32(dr["ID_REPOSITORIO"]);
                        obj_Genm_Archivo.XID_REPOSITORIO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_REPOSITORIO"]), VariablesWeb.AuthKey);
                        obj_Genm_Archivo.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_DGAC"]);
                        obj_Genm_Archivo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_Genm_Archivo.NOMBRE = dr["NOMBRE"].ToString().Trim();
                        obj_Genm_Archivo.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        //obj_Genm_Archivo.RUTA = dr["RUTA"].ToString().Trim();
                        obj_Genm_Archivo.RUTA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["RUTA"]), VariablesWeb.AuthKey);
                        obj_Genm_Archivo.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        obj_Genm_Archivo.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        obj_Genm_Archivo.XFEC_REG = dr["FEC_REGISTRO"].ToString().Trim();
                        obj_Genm_Archivo.user_load = dr["LOGIN"].ToString().Trim();
                        o_Genm_Archivo.l_Gend_Archivo.Add(obj_Genm_Archivo);
                    }

                    cn.Close();
                    return o_Genm_Archivo;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_repositorio(T_GENM_REPOSITORIO o_T_GENM_REPOSITORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_DGAC.prd_inserta_repositorio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Carpeta_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.ID_CARPETA_DGAC;
                    cmd.Parameters.Add("In_Nombre", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.NOMBRE;
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.ARCHIVO;
                    cmd.Parameters.Add("In_Ruta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.RUTA;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_REPOSITORIO prd_obtener_archivo(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_DGAC.prd_obtener_archivo", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Repositorio", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_REPOSITORIO o_Genm_Archivo = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Archivo = new T_GENM_REPOSITORIO();                        
                        o_Genm_Archivo.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_DGAC"]);
                        o_Genm_Archivo.ID_CARPETA_ORIGEN = Convert.ToInt32(dr["ID_CARPETA_ORIGEN"]);
                        o_Genm_Archivo.NOMBRE = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Archivo.ARCHIVO = dr["ARCHIVO"].ToString().Trim();                  
                    }

                    cn.Close();
                    return o_Genm_Archivo;
                }
            }
        }

        public List<T_GENM_REPOSITORIO> prd_listar_archivo_dgac(int ID_PERSONA_NATURAL, string In_Texto, string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_DGAC.prd_listar_archivo_dgac", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Texto).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPOSITORIO> l_Genm_Archivo = new List<T_GENM_REPOSITORIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPOSITORIO o_Genm_Archivo = new T_GENM_REPOSITORIO();
                        o_Genm_Archivo.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_DGAC"]);
                        o_Genm_Archivo.ID_CARPETA_ORIGEN = Convert.ToInt32(dr["ID_CARPETA_ORIGEN"]);
                        o_Genm_Archivo.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Genm_Archivo.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_CARPETA_DGAC"]), VariablesWeb.AuthKey) + "^" + dr["TIPO_ARCHIVO"].ToString().Trim();
                        o_Genm_Archivo.NOMBRE = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Archivo.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        o_Genm_Archivo.XFEC_REG = dr["FEC_REGISTRO"].ToString().Trim();
                        o_Genm_Archivo.user_load = dr["LOGIN"].ToString().Trim();
                        o_Genm_Archivo.FLG_DIRECTORIO = Convert.ToInt32(dr["FLG_DIRECTORIO"]);
                        l_Genm_Archivo.Add(o_Genm_Archivo);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }

        public List<T_GENM_REPOSITORIO> prd_listar_archivo_colaborador(int ID_PERSONA_NATURAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_DGAC.prd_listar_archivo_colaborador", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPOSITORIO> l_Genm_Archivo = new List<T_GENM_REPOSITORIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPOSITORIO o_Genm_Archivo = new T_GENM_REPOSITORIO();
                        o_Genm_Archivo.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_DGAC"]);
                        o_Genm_Archivo.ID_CARPETA_ORIGEN = Convert.ToInt32(dr["ID_CARPETA_ORIGEN"]);                        
                        o_Genm_Archivo.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_CARPETA_DGAC"]), VariablesWeb.AuthKey) + "^" + dr["TIPO_ARCHIVO"].ToString().Trim();
                        o_Genm_Archivo.NOMBRE = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Archivo.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        o_Genm_Archivo.XFEC_REG = dr["FEC_REGISTRO"].ToString().Trim();
                        o_Genm_Archivo.user_load = dr["LOGIN"].ToString().Trim();
                        o_Genm_Archivo.FLG_DIRECTORIO = Convert.ToInt32(dr["FLG_DIRECTORIO"]);
                        l_Genm_Archivo.Add(o_Genm_Archivo);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }

        public List<T_GENM_REPOSITORIO> prd_listar_archivo_carpetas(int ID_PERSONA_NATURAL, string In_Texto, string str_fec_ini, string str_fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_DGAC.prd_listar_archivo_carpetas", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Texto).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("Out_Cur_Carpeta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REPOSITORIO> l_Genm_Archivo = new List<T_GENM_REPOSITORIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_REPOSITORIO o_Genm_Archivo = new T_GENM_REPOSITORIO();
                        o_Genm_Archivo.ID_CARPETA_DGAC = Convert.ToInt32(dr["ID_CARPETA_DGAC"]);
                        o_Genm_Archivo.ID_CARPETA_ORIGEN = Convert.ToInt32(dr["ID_CARPETA_ORIGEN"]);
                        o_Genm_Archivo.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_Genm_Archivo.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_CARPETA_DGAC"]), VariablesWeb.AuthKey) + "^" + dr["TIPO_ARCHIVO"].ToString().Trim();
                        o_Genm_Archivo.NOMBRE = dr["DESCRIPCION"].ToString().Trim();
                        o_Genm_Archivo.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        o_Genm_Archivo.XFEC_REG = dr["FEC_REGISTRO"].ToString().Trim();
                        o_Genm_Archivo.user_load = dr["LOGIN"].ToString().Trim();
                        o_Genm_Archivo.FLG_DIRECTORIO = Convert.ToInt32(dr["FLG_DIRECTORIO"]);
                        l_Genm_Archivo.Add(o_Genm_Archivo);
                    }

                    cn.Close();
                    return l_Genm_Archivo;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_archivo(T_GENM_REPOSITORIO o_T_GENM_REPOSITORIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPOSITORIO_DGAC.prd_eliminar_archivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Carpeta", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_REPOSITORIO.XID_CARPETA_DGAC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_REPOSITORIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    return result;

                }
            }
        }
        

        
    }
}
