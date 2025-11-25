using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_ARCHIVO_EXTRANET_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_archivo_extranet(T_GENM_ARCHIVO_EXTRANET o_T_GENM_ARCHIVO_EXTRANET)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_inserta_archivo_extranet", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Det_Archivo", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Extranet", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_TIPO_ARCHIVO_EXTRANET.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ARCHIVO;
                    cmd.Parameters.Add("In_Ruta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.RUTA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ID_USUARIO_REG;                    
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.FEC_REG;                    
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ID_TIPO_ARCHIVO_ORIGEN;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_ANO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ID_GIRO;                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Id_Det_Archivo", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public T_GENM_ARCHIVO_EXTRANET prd_listar_archivo_exranet(string Id_Persona_Juridica, string Id_Usuario, bool flg_usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_listar_archivo_exranet", cn))
                {

                    string pj = Id_Persona_Juridica.Equals(string.Empty) == true ? "0" : Id_Persona_Juridica;
                    string usuario = Id_Usuario.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Usuario.Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = pj;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(usuario);
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo_Cab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Archivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_ARCHIVO_EXTRANET o_Genm_Archivo_Extranet = new T_GENM_ARCHIVO_EXTRANET();

                    o_Genm_Archivo_Extranet.FLG_USUARIO = flg_usuario;
                    o_Genm_Archivo_Extranet.T_Genm_Persona_Jurica = new List<T_GENM_PERSONA_JURIDICA>();
                    o_Genm_Archivo_Extranet.T_Genm_Usuario = new List<T_GENM_USUARIO>();
                    o_Genm_Archivo_Extranet.l_Mae_Tipo_Archivo_Cab = new List<T_MAE_TIPO_ARCHIVO_EXTRANET>();
                    o_Genm_Archivo_Extranet.l_Mae_Tipo_Archivo = new List<T_MAE_TIPO_ARCHIVO_EXTRANET>();
                    o_Genm_Archivo_Extranet.l_Genm_Archivo = new List<T_GENM_ARCHIVO_EXTRANET>();
                    o_Genm_Archivo_Extranet.l_Mae_Ano_Archivo = new List<T_MAE_TIPO_ARCHIVO_EXTRANET>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA obj_Genm_PJ = new T_GENM_PERSONA_JURIDICA();
                        obj_Genm_PJ.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_Genm_PJ.XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_Genm_PJ.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        
                        o_Genm_Archivo_Extranet.T_Genm_Persona_Jurica.Add(obj_Genm_PJ);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_USUARIO obj_Genm_Usuario = new T_GENM_USUARIO();
                        obj_Genm_Usuario.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_Genm_Usuario.XUSUARIO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_USUARIO"]), VariablesWeb.AuthKey);
                        obj_Genm_Usuario.FULLNAME_PERSONA_NATURAL = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        obj_Genm_Usuario.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);

                        o_Genm_Archivo_Extranet.T_Genm_Usuario.Add(obj_Genm_Usuario);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_ARCHIVO_EXTRANET obj_Mae_Anio_Archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                        obj_Mae_Anio_Archivo.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj_Mae_Anio_Archivo.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_Mae_Anio_Archivo.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_Mae_Anio_Archivo.DESC_ANIO = dr["DESC_ANIO"].ToString().Trim();                        

                        o_Genm_Archivo_Extranet.l_Mae_Ano_Archivo.Add(obj_Mae_Anio_Archivo);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_ARCHIVO_EXTRANET obj_Mae_Tipo_Archivo_Cab = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                        obj_Mae_Tipo_Archivo_Cab.ID_TIPO_ARCHIVO_ORIGEN = Convert.ToInt32(dr["ID_TIPO_ARCHIVO_ORIGEN"]);
                        obj_Mae_Tipo_Archivo_Cab.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_Mae_Tipo_Archivo_Cab.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_Mae_Tipo_Archivo_Cab.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_Mae_Tipo_Archivo_Cab.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj_Mae_Tipo_Archivo_Cab.DESC_ANIO = dr["DESC_ANIO"].ToString().Trim();

                        o_Genm_Archivo_Extranet.l_Mae_Tipo_Archivo_Cab.Add(obj_Mae_Tipo_Archivo_Cab);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_ARCHIVO_EXTRANET obj_Mae_Tipo_Archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                        obj_Mae_Tipo_Archivo.ID_TIPO_ARCHIVO_EXTRANET = Convert.ToInt32(dr["ID_TIPO_ARCHIVO_EXTRANET"]);
                        obj_Mae_Tipo_Archivo.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_Mae_Tipo_Archivo.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_Mae_Tipo_Archivo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_Mae_Tipo_Archivo.ID_TIPO_ARCHIVO_ORIGEN = Convert.ToInt32(dr["ID_TIPO_ARCHIVO_ORIGEN"]);
                        obj_Mae_Tipo_Archivo.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj_Mae_Tipo_Archivo.DESC_ANIO = dr["DESC_ANIO"].ToString().Trim();

                        o_Genm_Archivo_Extranet.l_Mae_Tipo_Archivo.Add(obj_Mae_Tipo_Archivo);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_ARCHIVO_EXTRANET obj_Genm_Archivo_Extranet = new T_GENM_ARCHIVO_EXTRANET();
                        obj_Genm_Archivo_Extranet.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        obj_Genm_Archivo_Extranet.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_Genm_Archivo_Extranet.ID_TIPO_ARCHIVO_EXTRANET = Convert.ToInt32(dr["ID_TIPO_ARCHIVO_EXTRANET"]);
                        obj_Genm_Archivo_Extranet.ID_DET_ARCHIVO_EXTRANET = Convert.ToInt32(dr["ID_DET_ARCHIVO_EXTRANET"]);
                        obj_Genm_Archivo_Extranet.ARCHIVO = dr["ARCHIVO"].ToString().Trim();
                        obj_Genm_Archivo_Extranet.RUTA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["RUTA"]), VariablesWeb.AuthKey);
                        obj_Genm_Archivo_Extranet.XID_DET_ARCHIVO_EXTRANET = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DET_ARCHIVO_EXTRANET"]), VariablesWeb.AuthKey);
                        obj_Genm_Archivo_Extranet.XFECHA_REGISTRO = dr["FEC_REGISTRO"].ToString().Trim();
                        obj_Genm_Archivo_Extranet.ID_TIPO_ARCHIVO_ORIGEN = Convert.ToInt32(dr["ID_TIPO_ARCHIVO_ORIGEN"]);
                        obj_Genm_Archivo_Extranet.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        obj_Genm_Archivo_Extranet.DESCRIPCION_ANO = dr["DESC_ANIO"].ToString().Trim();

                        o_Genm_Archivo_Extranet.l_Genm_Archivo.Add(obj_Genm_Archivo_Extranet);
                    }

                    cn.Close();
                    return o_Genm_Archivo_Extranet;
                }
            }
        }

        public bool prd_get_flg_confidencialidad(string Id_Persona_Juridica, string Id_Usuario)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using(OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_flg_confidencialidad",cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Usuario.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Var_Confidencialidad", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    bool flg_confidencialidad = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim()));
                    
                    cn.Close();
                    return flg_confidencialidad;
                }
            }
        }

        public Dictionary<string,object> prd_update_arch_confiden (T_GENM_ARCHIVO_EXTRANET o_T_GENM_ARCHIVO_EXTRANET)
        {
            using(OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_update_arch_confiden",cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag",Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[2].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[3].Value.ToString().Trim());

                    return result;


                }
            }
        }

        public List<BEAutocomplete> prd_get_archivo_pj(string Filtro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_archivo_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_dato", OracleDbType.Varchar2, ParameterDirection.Input).Value = Filtro.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_PJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BEAutocomplete> l_TGENM_PERSONA_JURIDICA = new List<BEAutocomplete>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BEAutocomplete o_TGENM_PERSONA_JURIDICA = new BEAutocomplete();
                        o_TGENM_PERSONA_JURIDICA.value = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.label = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_TGENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_TGENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_mail_archivos_avsec(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_mail_archivos_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_T_Genm_Usuario = new T_GENM_USUARIO();
                        o_T_Genm_Usuario.LOGIN = dr["LOGIN"].ToString();
                        l_T_Genm_Usuario.Add(o_T_Genm_Usuario);
                    }

                    cn.Close();
                    return l_T_Genm_Usuario;
                }
            }
        }

        public int prd_get_rows_confidencialidad(string Id_Persona_Juridica, string Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_rows_confidencialidad", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Usuario.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Var_Rows", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                                        
                    int flg_confidencialidad = Convert.ToInt32(cmd.Parameters[2].Value.ToString());

                    cn.Close();
                    return flg_confidencialidad;
                }
            }
        }

        public T_GENM_ARCHIVO_EXTRANET prd_mail_archivos_avsec_cc(int Id_Coordinacion_Tecnica, int Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_mail_archivos_avsec_cc", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Usuario;                    
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_ARCHIVO_EXTRANET T_Genm_Archivo_Extranet = new T_GENM_ARCHIVO_EXTRANET();

                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Usuario.Add(
                            new T_GENM_USUARIO()
                            {
                                LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"])

                            }
                        );
                    }

                    List<T_GENM_PERSONA_NATURAL> l_T_Genm_Persona_natural = new List<T_GENM_PERSONA_NATURAL>();

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        l_T_Genm_Persona_natural.Add(
                            new T_GENM_PERSONA_NATURAL()
                            {
                                CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"])
                            }
                        );
                    }



                    T_Genm_Archivo_Extranet.T_Genm_Usuario = l_T_Genm_Usuario;
                    T_Genm_Archivo_Extranet.T_Genm_Persona_Natural = l_T_Genm_Persona_natural;

                    cn.Close();
                    return T_Genm_Archivo_Extranet;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_archivo_masiva(XElement xEleArchivos)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_eliminar_archivo_masiva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleArchivo", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleArchivos.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_USUARIO> prd_mail_noti_avsec(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_mail_noti_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_T_Genm_Usuario = new T_GENM_USUARIO();
                        o_T_Genm_Usuario.CORREO = dr["LOGIN"].ToString() + ConfigurationManager.AppSettings["DomainMail"].ToString();
                        l_T_Genm_Usuario.Add(o_T_Genm_Usuario);
                    }

                    cn.Close();
                    return l_T_Genm_Usuario;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_oficio_extranet(T_GENM_ARCHIVO_EXTRANET o_T_GENM_ARCHIVO_EXTRANET, string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_oficio_extranet", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Extranet", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_TIPO_ARCHIVO_EXTRANET.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.DESCRIPCION.ToUpper();
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ARCHIVO;
                    cmd.Parameters.Add("In_Ruta", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.RUTA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.FEC_REG;
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ID_TIPO_ARCHIVO_ORIGEN;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_ARCHIVO_EXTRANET.XID_ANO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_ARCHIVO_EXTRANET.ID_GIRO;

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

        public Dictionary<string, object> prd_inserta_oficio_empresa(T_GEND_OFICIO_PS_EXTRANET o_T_GEND_OFICIO_PS_EXTRANET)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_oficio_empresa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Oficio_Inspeccion_PS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GEND_OFICIO_PS_EXTRANET.ID_OFICIO_INSPECCION_PS);
                    cmd.Parameters.Add("In_Id_Det_Archivo_Extranet", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GEND_OFICIO_PS_EXTRANET.ID_DET_ARCHIVO_EXTRANET);
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Origen", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_GEND_OFICIO_PS_EXTRANET.ID_TIPO_ARCHIVO_ORIGEN);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GEND_OFICIO_PS_EXTRANET.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GEND_OFICIO_PS_EXTRANET.FEC_REG;
                    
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
        public T_GENM_ARCHIVO_EXTRANET prd_get_archivo(int Id_Det_Archivo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_archivo", cn))
                {                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Det_Archivo", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Det_Archivo;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                   

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_ARCHIVO_EXTRANET o_Genm_Archivo_Extranet = new T_GENM_ARCHIVO_EXTRANET();
                                        
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Archivo_Extranet.RUTA = DataUtil.ObjectToStringTryParse(dr["RUTA"]);
                        o_Genm_Archivo_Extranet.ARCHIVO = DataUtil.ObjectToStringTryParse(dr["ARCHIVO"]);
                        o_Genm_Archivo_Extranet.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                    }

                    

                    cn.Close();
                    return o_Genm_Archivo_Extranet;
                }
            }
        }


    }
}
