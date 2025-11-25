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
    public class T_GENM_USUARIO_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public T_GENM_USUARIO prd_logym(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_logym", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_LOGIN", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("OUT_ID_USUARIO", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_LOGIN", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_PASSWORD", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_ESTADO", OracleDbType.Char, 1).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_USUARIO_INTERNO", OracleDbType.Char, 1).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_PERSONA_NATURAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_ID_PERSONA_JURIDICA", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DE_PERSONA_JURIDICA", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_DC_PERSONA_JURIDICA", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_RUC_PERSONA_JURIDICA", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DIR_EMP_PERSONA_JURIDICA", OracleDbType.Varchar2, 200).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_ID_COORDINACION_TECNICA", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DE_COORDINACION_TECNICA", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_CARGO", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DE_CARGO", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_PERSONA_NAT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_PERFIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_MENU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_DIRECCION_COORDINACION", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_INSPECTOR", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_ID_PERSONA_JURIDICA_OLD", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_LOCAL_MEDICO", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_CUR_PERFIL_URL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cmd.Parameters.Add("IN_FLG_EXTRANET", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLG_EXTRANET).ToString();
                    
                    cmd.Parameters.Add("OUT_ID_TRABAJADOR", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_PERSONAL_AERONAUTICO", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_DE_COORDI_TECNICA_RRHH", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_ID_AERODROMO", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_DEPENDENCIA", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_COD_DEPENDENCIA", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_FLG_AERODROMO", OracleDbType.Char, 1).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("OUT_ID_EVALUADOR_PVE", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    o_GENM_USUARIO.FLAG_RESULT = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[16].Value.ToString().Trim()));
                    o_GENM_USUARIO.MESSAGE = cmd.Parameters[16].Value.ToString().Trim();

                    if (o_GENM_USUARIO.FLAG_RESULT)
                    {
                        o_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());
                        o_GENM_USUARIO.LOGIN = cmd.Parameters[2].Value.ToString().Trim();
                        o_GENM_USUARIO.PASSWORD = cmd.Parameters[3].Value.ToString().Trim();
                        o_GENM_USUARIO.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim()));
                        o_GENM_USUARIO.FLAG_USUARIO_INTERNO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim()));
                        o_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(cmd.Parameters[6].Value.ToString().Trim());

                        if (o_GENM_USUARIO.FLAG_USUARIO_INTERNO)
                        {
                            o_GENM_USUARIO.XCARGO = cmd.Parameters[14].Value.ToString().Trim();
                            o_GENM_USUARIO.DE_CARGO = cmd.Parameters[15].Value.ToString().Trim();
                            o_GENM_USUARIO.XCOORDINACION_TECNICA = cmd.Parameters[12].Value.ToString().Trim();
                            o_GENM_USUARIO.DE_COORDINACION_TECNICA = cmd.Parameters[13].Value.ToString().Trim();
                            o_GENM_USUARIO.DE_COORDINACION_TECNICA_RRHH = cmd.Parameters[29].Value.ToString().Trim();
                            o_GENM_USUARIO.XID_DIRECCION_COORDINACION = cmd.Parameters[21].Value.ToString().Trim();
                            o_GENM_USUARIO.XID_INSPECTOR = cmd.Parameters[22].Value.ToString().Trim();
                            o_GENM_USUARIO.XID_TRABAJADOR = cmd.Parameters[27].Value.ToString().Trim();
                            o_GENM_USUARIO.XID_PERSONAL_AERONAUTICO = cmd.Parameters[28].Value.ToString().Trim();
                            o_GENM_USUARIO.XID_EVALUADOR_PVE = cmd.Parameters[34].Value.ToString().Trim();
                        }
                        else
                        {
                            o_GENM_USUARIO.XPERSONA_JURIDICA = cmd.Parameters[7].Value.ToString().Trim();
                            o_GENM_USUARIO.RAZON_SOCIAL = cmd.Parameters[8].Value.ToString().Trim();

                            o_GENM_USUARIO.NOMBRE_COMERCIAL = cmd.Parameters[9].Value.ToString().Trim();
                            o_GENM_USUARIO.RUC = cmd.Parameters[10].Value.ToString().Trim();
                            o_GENM_USUARIO.DIRECCION_COMPLETA = cmd.Parameters[11].Value.ToString().Trim();
                            o_GENM_USUARIO.XPERSONA_JURIDICA_OLD = cmd.Parameters[23].Value.ToString().Trim();
                            o_GENM_USUARIO.XID_LOCAL_MEDICO = cmd.Parameters[24].Value.ToString().Trim();

                            o_GENM_USUARIO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(cmd.Parameters[30].Value.ToString().Trim());
                            o_GENM_USUARIO.ID_DEPENDENCIA_ATS = DataUtil.ObjectToIntTryParse(cmd.Parameters[31].Value.ToString().Trim());
                            o_GENM_USUARIO.CODIGO_DEPENDENCIA = cmd.Parameters[32].Value.ToString().Trim();
                            o_GENM_USUARIO.FLG_AERODROMO = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[33].Value.ToString().Trim()));
                        }

                        DataSet ds = new DataSet();
                        da.Fill(ds);

                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                            o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString().Trim());
                            o_T_GENM_PERSONA_NATURAL.NOMBRE = dr["NOMBRES"].ToString().Trim();
                            o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                            o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString().Trim();
                            o_T_GENM_PERSONA_NATURAL.CORREO = dr["CORREO"].ToString().Trim();
                            o_T_GENM_PERSONA_NATURAL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                            o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = o_T_GENM_PERSONA_NATURAL.NOMBRE + ' ' + o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO + ' ' + o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO;
                            o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                            o_GENM_USUARIO.o_T_GENM_PERSONA_NATURAL = o_T_GENM_PERSONA_NATURAL;
                            o_GENM_USUARIO.NOMBRE_COMPLETO = o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                        }

                        o_GENM_USUARIO.T_GENM_PERFILES = new List<T_GENM_PERFIL>();

                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            T_GENM_PERFIL o_TGENM_PERFIL = new T_GENM_PERFIL();
                            o_TGENM_PERFIL.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString().Trim());
                            o_TGENM_PERFIL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                            o_TGENM_PERFIL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                            //o_GENM_USUARIO.l_TGENM_PERFIL = o_TGENM_PERFIL;
                            o_GENM_USUARIO.T_GENM_PERFILES.Add(o_TGENM_PERFIL);
                        }

                        List<T_GENM_MENU> l_T_GENM_MENU = new List<T_GENM_MENU>();

                        foreach (DataRow dr in ds.Tables[2].Rows)
                        {
                            T_GENM_MENU o_T_GENM_MENU = new T_GENM_MENU();
                            o_T_GENM_MENU.ID_MENU = Convert.ToInt32(dr["ID_MENU"].ToString().Trim());
                            o_T_GENM_MENU.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                            o_T_GENM_MENU.URL = dr["URL"].ToString().Trim();
                            o_T_GENM_MENU.Accion = "";
                            o_T_GENM_MENU.Controladora = "";
                            if (!dr["URL"].ToString().Trim().Equals("#"))
                            {
                                string[] str = dr["URL"].ToString().Trim().Split(new string[] { "/" }, StringSplitOptions.None);
                                o_T_GENM_MENU.Controladora = dr["URL"].ToString().Trim().Split('/')[1].ToString() == null ? "" : dr["URL"].ToString().Trim().Split('/')[1].ToString();
                                o_T_GENM_MENU.Accion = dr["URL"].ToString().Trim().Split('/')[2].ToString() == null ? "" : dr["URL"].ToString().Trim().Split('/')[2].ToString();
                            }

                            o_T_GENM_MENU.ORDEN = Convert.ToInt32(dr["ID_MENU"].ToString().Trim());
                            o_T_GENM_MENU.RUTA_MENU = dr["RUTA_MENU"].ToString().Trim();
                            o_T_GENM_MENU.ID_MENU_ORIGEN = Convert.ToInt32(dr["ID_MENU_ORIGEN"].ToString().Trim());
                            o_T_GENM_MENU.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                            l_T_GENM_MENU.Add(o_T_GENM_MENU);
                        }

                        o_GENM_USUARIO.l_T_GENM_MENU = l_T_GENM_MENU;
                        
                        o_GENM_USUARIO.l_GEND_PERFIL_URL = new List<T_GEND_PERFIL_URL>();

                        foreach (DataRow dr in ds.Tables[3].Rows)
                        {
                            T_GEND_PERFIL_URL o_GEND_PERFIL_URL = new T_GEND_PERFIL_URL();
                            o_GEND_PERFIL_URL.ID_PERFIL_URL = Convert.ToInt32(dr["ID_PERFIL_URL"]);
                            o_GEND_PERFIL_URL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                            o_GEND_PERFIL_URL.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));

                            o_GENM_USUARIO.l_GEND_PERFIL_URL.Add(o_GEND_PERFIL_URL);
                        }
                        
                    }
                    else
                    {
                        o_GENM_USUARIO = null;
                    }

                    cn.Close();
                }
            }

            return o_GENM_USUARIO;
        }

        public List<T_GENM_USUARIO> prd_get_usuarios(string LOGIN, int ID_PERFIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_usuario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERFIL;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_PERFIL> prd_get_perfiles()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_perfil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Perfil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERFIL> T_GENM_PERFILES = new List<T_GENM_PERFIL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERFIL o_TGENM_PERFIL = new T_GENM_PERFIL();
                        o_TGENM_PERFIL.XPERFIL = CShrapEncryption.EncryptString(dr["ID_PERFIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERFIL.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_TGENM_PERFIL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PERFIL.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        T_GENM_PERFILES.Add(o_TGENM_PERFIL);
                    }

                    cn.Close();
                    return T_GENM_PERFILES;
                }
            }
        }

        public T_GENM_USUARIO prd_get_usuario(int ID_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_detalle_usuario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_USUARIO obj_GENM_USUARIO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_USUARIO = new T_GENM_USUARIO();
                        obj_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        obj_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        obj_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        obj_GENM_USUARIO.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        obj_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        obj_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        obj_GENM_USUARIO.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                    }

                    cn.Close();

                    return obj_GENM_USUARIO;
                }
            }
        }

        public Dictionary<string, object> prd_create_usuario(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_inserta_usuario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLAG_USUARIO_INTERNO).ToString();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Usuario", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("Id_Usuario", CShrapEncryption.EncryptString(cmd.Parameters[9].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_personas(string NOMBRE_COMPLETO, bool FLAG_USUARIO_INTERNO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_personas", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(FLAG_USUARIO_INTERNO).ToString();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Persona_Natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.CORREO = dr["CORREO"].ToString();
                        T_GENM_PERSONA_NATURALES.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return T_GENM_PERSONA_NATURALES;
                }
            }
        }

        public Dictionary<string, object> prd_update_usuario(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_update_usuario", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO;
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.FLAG_USUARIO_INTERNO==true?"":CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.XPERSONA_JURIDICA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_USUARIO.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_usuario_perfil(T_GEND_USUARIO_PERFIL o_TGEND_USUARIO_PERFIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_inserta_usuario_perfil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_USUARIO_PERFIL.XUSUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_USUARIO_PERFIL.XID_PERFIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_USUARIO_PERFIL.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_USUARIO_PERFIL.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_USUARIO_PERFIL.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_USUARIO_PERFIL.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_USUARIO_PERFIL.FEC_ACT;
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

        public Dictionary<string, object> prd_delete_usu_perfil_estado(T_GENM_USUARIO o_TGEM_USUARIO)        
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_delete_usu_perfil_estado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEM_USUARIO.XUSUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEM_USUARIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEM_USUARIO.FEC_ACT;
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

        public string prd_select_gend_usuario_perfil(string Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_select_gend_usuario_perfil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Usuario, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Usuario_Perfil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_PERFIL"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        public Dictionary<string, object> prd_inserta_usuario_general(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_inserta_usuario_general", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLAG_USUARIO_INTERNO).ToString();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Usuario", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.XPERSONA_JURIDICA == null ? o_GENM_USUARIO.XPERSONA_JURIDICA : CShrapEncryption.DecryptString(o_GENM_USUARIO.XPERSONA_JURIDICA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("Id_Usuario", CShrapEncryption.EncryptString(cmd.Parameters[9].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public T_GENM_USUARIO prd_get_usuario_general(string XID_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_det_usuario_general", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_USUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_USUARIO obj_GENM_USUARIO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_USUARIO = new T_GENM_USUARIO();
                        obj_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        obj_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        obj_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        obj_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        obj_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_GENM_USUARIO.XPERSONA_JURIDICA = dr["ID_PERSONA_JURIDICA"].ToString().Equals(string.Empty) == true ? dr["ID_PERSONA_JURIDICA"].ToString() : CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                    }
                   
                    cn.Close();

                    return obj_GENM_USUARIO;
                }
            }
        }

        public List<string> prd_select_usuario_perfil(string XUSUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_select_gend_usuario_perfil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XUSUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Usuario_Perfil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> XPERFIL = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_USUARIO_PERFIL o_TGEND_USUARIO_PERFIL = new T_GEND_USUARIO_PERFIL();
                        o_TGEND_USUARIO_PERFIL.XID_PERFIL = CShrapEncryption.EncryptString(dr["ID_PERFIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        XPERFIL.Add(o_TGEND_USUARIO_PERFIL.XID_PERFIL);
                    }

                    cn.Close();
                    return XPERFIL;
                }
            }
        }

        public List<string> prd_select_giro_perfil(string XUSUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_select_giro_perfil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XUSUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Usuario_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> XID_GIRO = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_USUARIO_GIRO o_TGEND_USUARIO_GIRO = new T_GEND_USUARIO_GIRO();
                        o_TGEND_USUARIO_GIRO.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        XID_GIRO.Add(o_TGEND_USUARIO_GIRO.XID_GIRO);
                    }

                    cn.Close();
                    return XID_GIRO;
                }
            }
        }


        /*EXTRANET*/

        public List<T_GENM_PERFIL> prd_get_perfilesE(string xid_persona_juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_perfilE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32( CShrapEncryption.DecryptString(xid_persona_juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Perfil", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERFIL> T_GENM_PERFILES = new List<T_GENM_PERFIL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERFIL o_TGENM_PERFIL = new T_GENM_PERFIL();
                        o_TGENM_PERFIL.XPERFIL = CShrapEncryption.EncryptString(dr["ID_PERFIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERFIL.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_TGENM_PERFIL.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_TGENM_PERFIL.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        T_GENM_PERFILES.Add(o_TGENM_PERFIL);
                    }

                    cn.Close();
                    return T_GENM_PERFILES;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_get_usuariosE(string xid_persona_juridica, int id_usuario, string LOGIN, int ID_PERFIL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_usuarioE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32( CShrapEncryption.DecryptString(xid_persona_juridica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = id_usuario;
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERFIL;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_personasE(string NOMBRE_COMPLETO, int ID_PERSONA_NATURAL, string XIDPERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_personasE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XIDPERSONA_JURIDICA,VariablesWeb.AuthKey)).ToString();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cur_Persona_Natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.CORREO = dr["CORREO"].ToString();
                        T_GENM_PERSONA_NATURALES.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return T_GENM_PERSONA_NATURALES;
                }
            }
        }

        public Dictionary<string, object> prd_delete_usu_giro_estado(T_GENM_USUARIO o_TGEM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_delete_usu_giro_estado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEM_USUARIO.XUSUARIO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEM_USUARIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEM_USUARIO.FEC_ACT;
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

        public List<T_GENM_USUARIO> prd_get_usuariosPJ(string LOGIN, string XPERSONAJURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_usuarioPJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(XPERSONAJURIDICA)==""?0: Convert.ToInt32(CShrapEncryption.DecryptString(XPERSONAJURIDICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_USUARIO.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public Dictionary<string, object> prd_update_usuarioPJ(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_update_usuarioPJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO;
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Id_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.XPERSONA_JURIDICA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_USUARIO.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_usuario_generalPJ(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_inserta_usuario_generalPJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLAG_USUARIO_INTERNO).ToString();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Usuario", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.XPERSONA_JURIDICA == null ? o_GENM_USUARIO.XPERSONA_JURIDICA : CShrapEncryption.DecryptString(o_GENM_USUARIO.XPERSONA_JURIDICA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("Id_Usuario", CShrapEncryption.EncryptString(cmd.Parameters[9].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_get_GrupousuariosPJ(string LOGIN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_GrupousuarioPJ", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(LOGIN.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_USUARIO.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_pagina_RecoverLogin(T_GENM_USUARIO o_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_RecoverLogin", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.CORREO_USUARIO.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.PASSWORD = CShrapEncryption.DecryptStrCnn(dr["PASSWORD"].ToString());
                        o_T_GENM_USUARIO.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_get_usuario_pj(string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_usuario_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);                        
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_USUARIO.CORREO = dr["CORREO"].ToString();
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_pagina_usuario_ex(string LOGIN, string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_pagina_usuario_ex", cn))
                {

                    string PJ = Id_Persona_Juridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Persona_Juridica , VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PJ);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_PERSONA_NATURAL> prd_pagina_personas_ex(string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_pagina_personas_ex", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO.Trim().ToUpper();
                    cmd.Parameters.Add("Out_Cur_Persona_Natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new List<T_GENM_PERSONA_NATURAL>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
                        o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"]);
                        o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString();
                        o_T_GENM_PERSONA_NATURAL.CORREO = dr["CORREO"].ToString();
                        T_GENM_PERSONA_NATURALES.Add(o_T_GENM_PERSONA_NATURAL);
                    }

                    cn.Close();
                    return T_GENM_PERSONA_NATURALES;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_user_general(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_inserta_user_general", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLAG_USUARIO_INTERNO).ToString();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Usuario", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.XPERSONA_JURIDICA == null ? o_GENM_USUARIO.XPERSONA_JURIDICA : CShrapEncryption.DecryptString(o_GENM_USUARIO.XPERSONA_JURIDICA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    result.Add("Id_Usuario", CShrapEncryption.EncryptString(cmd.Parameters[9].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_update_usuario_fecha(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_update_usuario_fecha", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_USUARIO.XUSUARIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public List<T_GENM_USUARIO> prd_get_user_avsec_pj(string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_get_user_avsec_pj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.Trim();
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.LOGIN = dr["FULLNAME_PERSONA_NATURAL"].ToString() + " - " + dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey) + "^" + CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_mail_inspector_dsa(int Id_Inspector, int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LISTA_VERIFICACION.prd_mail_inspector_dsa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Inspector);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Coordinacion_Tecnica);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_usuario_ide(BERegistrarUsuarioIDE o_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_inserta_usuario_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.DIRECCION;
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_TIPO_GENERO;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_TIPO_ESTADO_CIVIL;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PAIS;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_PERSONA_NATURAL.ID_NACIONALIDAD;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Usuario.o_T_GENM_PERSONA_NATURAL.FECHA_NACIMIENTO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_CARGO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_Usuario.o_T_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Usuario.o_T_GENM_USUARIO.LOGIN.Trim().ToUpper();                    
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Usuario.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Usuario.FEC_REG;
                                  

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

        public List<T_GENM_USUARIO> prd_get_filtros(string fec_inicio, string fec_fin, bool In_Flg)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_get_filtro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_inicio).Date;
                    cmd.Parameters.Add("In_Fecha_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(fec_fin).Date;
                    cmd.Parameters.Add("In_Flg_Usuario", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(In_Flg).ToString();                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = DataUtil.ObjectToStringTryParse(dr["NOMBRE_COMPLETO"]);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_user_avsec(string Id_Persona_Juridica, int Id_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_user_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.Trim();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Perfil;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.LOGIN = dr["FULLNAME_PERSONA_NATURAL"].ToString() + " - " + dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey) + "^" + CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }
        public List<T_GENM_USUARIO> prd_rpt_logeos_avsec(string Id_Persona_Juridica, string In_Id_Usuario, int Id_Perfil, int Id_Tipo_Reporte)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_rpt_logeos_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.Trim();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Usuario.Trim();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Perfil;
                    cmd.Parameters.Add("In_Id_Tipo_Reporte", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Tipo_Reporte;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToStringTryParse(dr["NOMBRES"]);
                        o_T_GENM_USUARIO.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_T_GENM_USUARIO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_T_GENM_USUARIO.FECHA_LOGEO = DataUtil.ObjectToStringTryParse(dr["FECHA_MAX_INGRESO"]);
                        o_T_GENM_USUARIO.FECHA_CARGA = DataUtil.ObjectToStringTryParse(dr["FECHA_LOAD_ARCHIVO"]);
                        o_T_GENM_USUARIO.FLG_DIAS = DataUtil.ObjectToIntTryParse(dr["FLG_DIAS"]);
                        //o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey) + "^" + CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        //o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey) + "^" + CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS.OrderBy(p => p.RAZON_SOCIAL).ToList();
                }
            }
        }

        public List<T_GENM_USUARIO> prd_rpt_noti_user_avsec(string Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_rpt_noti_user_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Persona_Juridica.Trim();                    
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = DataUtil.ObjectToStringTryParse(dr["FULLNAME_PERSONA_NATURAL"]);
                        o_T_GENM_USUARIO.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_T_GENM_USUARIO.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_T_GENM_USUARIO.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        o_T_GENM_USUARIO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS.OrderBy(p => p.RAZON_SOCIAL).ToList();
                }
            }
        }

        public T_GENM_USUARIO prd_get_usuario_extranet(string XID_PERSONA_NATURAL)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.PRD_PAGINA_USUARIO_EXISTENTE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_PersonaNatural", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_NATURAL.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_USUARIO obj_GENM_USUARIO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_USUARIO = new T_GENM_USUARIO();
                        obj_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_USUARIO.LOGIN = DataUtil.NullString(dr["LOGIN"].ToString());
                    }

                    cn.Close();

                    return obj_GENM_USUARIO;
                }
            }
        }
        public List<T_GENM_USUARIO> prd_mail_inspector_ide(int Id_Inspector, int Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDE.prd_mail_inspector_ide", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Inspector);
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Coordinacion_Tecnica);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }
        public List<T_GENM_USUARIO> prd_listar_usuario_no(int Id_Persona_Juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_listar_usuario_no", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Persona_Juridica);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);                        
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["NOMBRES"].ToString();
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public Dictionary<string, object> prd_update_user_general(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EXTRANET.prd_update_user_general", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO;
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN;
                    cmd.Parameters.Add("In_Id_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.FLAG_USUARIO_INTERNO == true ? "" : CShrapEncryption.EncryptStrCnn(DataUtil.ObjectToStringTryParse(o_GENM_USUARIO.PASSWORD));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.XPERSONA_JURIDICA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_USUARIO.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Clave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.FLG_CLAVE;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public List<T_GENM_USUARIO> prd_pagina_user_nav_ssp(string LOGIN, string Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_pagina_user_nav_ssp", cn))
                {

                    string PJ = Id_Persona_Juridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PJ);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_No", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Perfil);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["ESTADO_USUARIO"]));
                        o_T_GENM_USUARIO.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_USUARIO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"].ToString());
                        o_T_GENM_USUARIO.XUSUARIO = DataUtil.ObjectToStringTryParse(dr["ID_USUARIO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }
        public List<T_GENM_USUARIO> prd_pagina_user_ssp(string LOGIN, string Id_Persona_Juridica, int Id_Tipo_Suceso, int Id_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_pagina_user_ssp", cn))
                {

                    string PJ = Id_Persona_Juridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PJ);
                    cmd.Parameters.Add("In_Id_Tipo_Suceso_No", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Suceso);
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Perfil);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["ESTADO_USUARIO"]));
                        o_T_GENM_USUARIO.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_USUARIO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"].ToString());
                        o_T_GENM_USUARIO.XUSUARIO = DataUtil.ObjectToStringTryParse(dr["ID_USUARIO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_pagina_usuario_main(string LOGIN, int ID_PERFIL, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SEGURIDAD.prd_pagina_usuario_main", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERFIL;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = Convert.ToInt32(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.ID_PERFIL = Convert.ToInt32(dr["ID_PERFIL"].ToString());
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_USUARIO_INTERNO"]));
                        o_T_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_USUARIO.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_login_ssp(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_inserta_login_ssp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_GENM_USUARIO.XUSUARIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);                    
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Clave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.FLG_CLAVE;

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

        public T_GENM_USUARIO prd_get_usuario_login(int Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_usuario_login", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Usuario;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_USUARIO obj_GENM_USUARIO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_USUARIO = new T_GENM_USUARIO();
                        obj_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        obj_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                    }

                    cn.Close();

                    return obj_GENM_USUARIO;
                }
            }
        }

        public Dictionary<string, object> prd_asignar_perfil(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_asignar_perfil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERFIL;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_GENM_USUARIO.XUSUARIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_REG;
                    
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

        public List<T_GENM_USUARIO> prd_get_correo(string Id_Persona_Juridica, int Id_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANDEJA_CIAA.prd_get_correo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Perfil;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.CORREO = DataUtil.ObjectToStringTryParse(dr["CORREO"]);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_pagina_user_prevalidacion(string LOGIN, string Id_Persona_Juridica, int Id_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_PAGINA_USER_PREVALIDACION", cn))
                {
                    string PJ = Id_Persona_Juridica.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(Id_Persona_Juridica, VariablesWeb.AuthKey);
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(PJ);
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Perfil);
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"].ToString());
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        o_T_GENM_USUARIO.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        o_T_GENM_USUARIO.DESCRIPCION_PERFIL = dr["DESCRIPCION_PERFIL"].ToString();
                        o_T_GENM_USUARIO.CODIGO_OACI = dr["CODIGO_OACI"].ToString();
                        o_T_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        o_T_GENM_USUARIO.FLAG_USUARIO_INTERNO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["ESTADO_USUARIO"]));
                        o_T_GENM_USUARIO.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_USUARIO.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"].ToString());
                        o_T_GENM_USUARIO.XUSUARIO = DataUtil.ObjectToStringTryParse(dr["ID_USUARIO"]).Equals(string.Empty) ? "" : CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_login_prevalidacion(T_GENM_USUARIO o_GENM_USUARIO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_INSERT_LOGIN_PREVALIDACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_GENM_USUARIO.XUSUARIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_GENM_USUARIO.LOGIN.Trim().ToUpper();
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_GENM_USUARIO.PASSWORD);
                    cmd.Parameters.Add("In_Id_Idioma", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_GENM_USUARIO.XID_PV_IDIOMA_PREVALIDACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_USUARIO.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_USUARIO.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Flg_Clave", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_USUARIO.FLG_CLAVE;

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

        public T_GENM_USUARIO prd_get_usuario_login_prevalidacion(int Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_GESTION_USUARIOS.PRD_GET_USUARIO_LOGIN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Usuario;
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_USUARIO obj_GENM_USUARIO = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_GENM_USUARIO = new T_GENM_USUARIO();
                        obj_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        obj_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        obj_GENM_USUARIO.XID_PV_IDIOMA_PREVALIDACION = CShrapEncryption.EncryptString(dr["ID_PV_IDIOMA_PREVALIDACION"].ToString(), VariablesWeb.AuthKey);
                        obj_GENM_USUARIO.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                        obj_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_USUARIO"].ToString(), VariablesWeb.AuthKey);
                    }

                    cn.Close();

                    return obj_GENM_USUARIO;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_get_personal_rai(int Id_CT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_RAI.prd_get_personal_rai", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_CT;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO> T_GENM_USUARIOS = new List<T_GENM_USUARIO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {

                        T_GENM_USUARIO o_T_GENM_USUARIO = new T_GENM_USUARIO();
                        o_T_GENM_USUARIO.ID_USUARIO = Convert.ToInt32(dr["ID_USUARIO"]);
                        o_T_GENM_USUARIO.FULLNAME_PERSONA_NATURAL = dr["FULLNAME_PERSONA_NATURAL"].ToString();
                        T_GENM_USUARIOS.Add(o_T_GENM_USUARIO);
                    }

                    cn.Close();
                    return T_GENM_USUARIOS;
                }
            }
        }
    }
}
