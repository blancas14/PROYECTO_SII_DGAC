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
    public class T_GENM_CERTIFICACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_CERTIFICACION> prd_pagina_certificacion(string Id_Persona_juridica, string tipo_usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_pagina_certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Per_Jur", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIFICACION> l_GENM_CERTIFICACION = new List<T_GENM_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICACION o_TGENM_CERTIFICACION = new T_GENM_CERTIFICACION();
                        o_TGENM_CERTIFICACION.XCERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CERTIFICACION.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CERTIFICACION.TIPO_GIRO = dr["GIRO"].ToString().Trim();
                        o_TGENM_CERTIFICACION.TIPO_ESTADO_CERT = dr["TIPO_ESTADO"].ToString().Trim();
                        o_TGENM_CERTIFICACION.NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString().Trim();
                        o_TGENM_CERTIFICACION.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString().Trim();
                        o_TGENM_CERTIFICACION.XTIPO_USUARIO = tipo_usuario;
                        l_GENM_CERTIFICACION.Add(o_TGENM_CERTIFICACION);
                    }

                    cn.Close();
                    return l_GENM_CERTIFICACION;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_certificacion(T_GENM_CERTIFICACION o_Genm_Certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_inserta_certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XGIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fase", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.XFASE.ToString();
                    cmd.Parameters.Add("In_Id_Estado_certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XESTADO_CERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.RESOLUCION_DIRECTORIAL);
                    cmd.Parameters.Add("In_Nro_certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NRO_CERTIFICADO;
                    cmd.Parameters.Add("In_Flg_opspecs", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_OPSPECS).ToString();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DIRECCION_CERTIFICACION.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicial", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_INICIAL;
                    cmd.Parameters.Add("In_Fecha_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CERTIFICADO;
                    cmd.Parameters.Add("In_Nombre_Base_Principal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOMBRE_BASE_PRINCIPAL.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Certificacion", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CADUCIDAD;

     
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[16].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[17].Value.ToString().Trim());
                    result.Add("Id_Certificacion", CShrapEncryption.EncryptString(cmd.Parameters[18].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

        public T_GENM_CERTIFICACION prd_detalle_certificacion(T_GENM_CERTIFICACION o_Genm_Certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XCERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CERTIFICACION obj_Genm_Certificacion = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Certificacion = new T_GENM_CERTIFICACION();
                        obj_Genm_Certificacion.XCERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Certificacion.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Certificacion.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Certificacion.XRAP = CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Certificacion.XFASE = dr["FASE"].ToString().Trim();
                        obj_Genm_Certificacion.XESTADO_CERTIFICACION = CShrapEncryption.EncryptString(dr["ID_ESTADO_AUTO_CERT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Certificacion.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString().Trim();
                        obj_Genm_Certificacion.NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString().Trim();
                        obj_Genm_Certificacion.FLG_OPSPECS = Convert.ToBoolean(Convert.ToInt16(dr["FLG_OPSPECS"].ToString().Trim()));
                        obj_Genm_Certificacion.FECHA_INICIAL = DateTime.Parse(dr["FECHA_INICIAL"].ToString().Trim());
                        obj_Genm_Certificacion.FECHA_CERTIFICADO = DataUtil.ObjectToDateTimeNull(dr["FECHA_CERTIFICADO"]);
                        obj_Genm_Certificacion.FECHA_CADUCIDAD = DataUtil.ObjectToDateTimeNull(dr["FECHA_CADUCIDAD"]);
                        obj_Genm_Certificacion.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString();
                        obj_Genm_Certificacion.DIRECCION_CERTIFICACION = dr["DIRECCION"].ToString();
                        obj_Genm_Certificacion.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Certificacion.OBS_ACTUALIZACION = DataUtil.NullStringUpper(dr["OBS_ACTUALIZACION"]);
                        obj_Genm_Certificacion.DESC_GIRO = dr["DESC_GIRO"].ToString().Trim();
                        obj_Genm_Certificacion.DESC_SUBGIRO = dr["DESC_SUBGIRO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_Genm_Certificacion;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_certificacion(T_GENM_CERTIFICACION o_Genm_Certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_actualiza_certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XCERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XGIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fase", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.XFASE.ToString();
                    cmd.Parameters.Add("In_Id_Estado_certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XESTADO_CERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.RESOLUCION_DIRECTORIAL);
                    cmd.Parameters.Add("In_Nro_certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NRO_CERTIFICADO;
                    cmd.Parameters.Add("In_Flg_opspecs", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_OPSPECS).ToString();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.DIRECCION_CERTIFICACION);
                    cmd.Parameters.Add("In_Fecha_Inicial", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_INICIAL;
                    cmd.Parameters.Add("In_Fecha_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CERTIFICADO;
                    cmd.Parameters.Add("In_Nombre_Base_Principal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOMBRE_BASE_PRINCIPAL.ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CADUCIDAD;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[17].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[18].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public string prd_select_gend_rap_certificacion(string Id_certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_gend_rap_certi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_certificacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_rap_certi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_RAP"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        public string prd_select_gend_Habilitacion_certificacion(string Id_certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_gend_habilit_certi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_certificacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_habilit_certi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');

                }
            }
        }

        public Dictionary<string, object> prd_eliminar_certificacion(T_GENM_CERTIFICACION o_certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_eliminar_certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_certificacion.XCERTIFICACION, VariablesWeb.AuthKey);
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

        public List<T_GENM_CERTIFICACION> prd_pagina_certificacion_Det(string Id_Persona_juridica, string tipo_usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Pagina_DetCertificado", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Per_Jur", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIFICACION> l_GENM_CERTIFICACION = new List<T_GENM_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICACION o_TGENM_CERTIFICACION = new T_GENM_CERTIFICACION();
                        o_TGENM_CERTIFICACION.XCERTIFICACION = CShrapEncryption.EncryptString(dr["ID_CERTIFICACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CERTIFICACION.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CERTIFICACION.TIPO_GIRO = dr["GIRO"].ToString().Trim();
                        o_TGENM_CERTIFICACION.TIPO_RAP = dr["STR_RAP"].ToString().Trim();
                        o_TGENM_CERTIFICACION.STR_FECHA_INICIAL = dr["STR_FECHA_INICIAL"].ToString().Trim();
                        o_TGENM_CERTIFICACION.FASE = dr["FASE"].ToString().Trim();
                        o_TGENM_CERTIFICACION.NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString().Trim();
                        o_TGENM_CERTIFICACION.STR_FECHA_CERTIFICADO = dr["STR_FECHA_CERTIFICADO"].ToString().Trim();
                        o_TGENM_CERTIFICACION.STR_FECHA_CADUCIDAD = dr["STR_FECHA_CADUCIDAD"].ToString().Trim();
                        o_TGENM_CERTIFICACION.XTIPO_USUARIO = tipo_usuario;

                        o_TGENM_CERTIFICACION.FLG_RESOLUCION = Convert.ToBoolean(Convert.ToInt16( dr["FLG_RESOLUCION"].ToString().Trim()));
                        o_TGENM_CERTIFICACION.XID_RESOLUCION_CERTIF = CShrapEncryption.EncryptString(dr["ID_RESOLUCION_CERTIF"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_PO = DataUtil.StringToBool(dr["FLG_ACTIVO_PO"].ToString().Trim());
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_LC = DataUtil.StringToBool(dr["FLG_ACTIVO_LC"].ToString().Trim());
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_RCC = DataUtil.StringToBool(dr["FLG_ACTIVO_RCC"].ToString().Trim());
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_AF = DataUtil.StringToBool(dr["FLG_ACTIVO_AF"].ToString().Trim());
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_EI = DataUtil.StringToBool(dr["FLG_ACTIVO_EI"].ToString().Trim());
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_EO = DataUtil.StringToBool(dr["FLG_ACTIVO_EO"].ToString().Trim());
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_EE = DataUtil.StringToBool(dr["FLG_ACTIVO_EE"].ToString().Trim());
                        o_TGENM_CERTIFICACION.FLG_ACTIVO_AE = DataUtil.StringToBool(dr["FLG_ACTIVO_AE"].ToString().Trim());

                        l_GENM_CERTIFICACION.Add(o_TGENM_CERTIFICACION);
                    }

                    cn.Close();
                    return l_GENM_CERTIFICACION;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_Emision(T_GENM_CERTIFICACION o_Genm_Certificacion, XElement xEleRap, XElement xEleHAbilitación)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_actualiza_certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_certificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XCERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.RESOLUCION_DIRECTORIAL);
                    cmd.Parameters.Add("In_Nro_certificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NRO_CERTIFICADO;
                    cmd.Parameters.Add("In_Flg_opspecs", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_OPSPECS).ToString();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.DIRECCION_CERTIFICACION);
                    cmd.Parameters.Add("In_Fecha_Inial", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_INICIAL;
                    cmd.Parameters.Add("In_Fecha_Certificado", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CERTIFICADO;
                    cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FECHA_CADUCIDAD;
                    cmd.Parameters.Add("In_Nombre_Base_Principal", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.NOMBRE_BASE_PRINCIPAL);
                    cmd.Parameters.Add("In_Id_Estado", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32( CShrapEncryption.DecryptString(o_Genm_Certificacion.XESTADO_CERTIFICACION,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Certificacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Certificacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_FlagRD", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_FLAG_RD).ToString();
                    cmd.Parameters.Add("In_Nombre_File_RD", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOMBRE_FILE_RD;
                    cmd.Parameters.Add("In_Desc_File_RD", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_FILE_RD;
                    cmd.Parameters.Add("In_Nombre_File_PO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOM_FILE_PERMISO_OPERACION;
                    cmd.Parameters.Add("In_Desc_File_PO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_ADJUNTO_PERMISO_OPERACION;
                    cmd.Parameters.Add("In_Flg_Act_PO", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ACTIVO_PO).ToString();
                    cmd.Parameters.Add("In_Nombre_File_LC", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOM_FILE_LISTA_CAPACIDADES;
                    cmd.Parameters.Add("In_Desc_File_LC", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_ADJUNTO_LISTA_CAPACIDADES;
                    cmd.Parameters.Add("In_Flg_Act_LC", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ACTIVO_LC).ToString();
                    cmd.Parameters.Add("In_Nombre_File_AF", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOM_FILE_AUTORIZACION_FUNC;
                    cmd.Parameters.Add("In_Desc_File_AF", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_ADJUNTO_AUTORIZACION_FUNC;
                    cmd.Parameters.Add("In_Flg_Act_AF", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ACTIVO_AF).ToString();
                    cmd.Parameters.Add("In_Nombre_File_EI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOM_FILE_ESPECIF_INSTRUC;
                    cmd.Parameters.Add("In_Desc_File_EI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_ADJUNTO_ESPECIF_INSTRUC;
                    cmd.Parameters.Add("In_Flg_Act_EI", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ACTIVO_EI).ToString();
                    cmd.Parameters.Add("In_Nombre_File_EO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOM_FILE_ESPECIF_OPERACION;
                    cmd.Parameters.Add("In_Desc_File_EO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_ADJUNTO_ESPECIF_OPERACION;
                    cmd.Parameters.Add("In_Flg_Act_EO", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ACTIVO_EO).ToString();
                    cmd.Parameters.Add("In_Nombre_File_EE", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOM_FILE_ESPECIF_ENTRENA;
                    cmd.Parameters.Add("In_Desc_File_EE", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_ADJUNTO_ESPECIF_ENTRENA;
                    cmd.Parameters.Add("In_Flg_Act_EE", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ACTIVO_EE).ToString();
                    cmd.Parameters.Add("In_Nombre_File_AE", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.NOM_FILE_APROBACION_ESPECI;
                    cmd.Parameters.Add("In_Desc_File_AE", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Certificacion.DESC_ADJUNTO_APROBACION_ESPECI;
                    cmd.Parameters.Add("In_Flg_Act_AE", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_ACTIVO_AE).ToString();

                    cmd.Parameters.Add("In_Obs_Actualizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Certificacion.OBS_ACTUALIZACION);

                    cmd.Parameters.Add("In_Flg_Modifica", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Certificacion.FLG_MODIFICA_HABILITACION).ToString();
                    cmd.Parameters.Add("In_XEleRap", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleRap.ToString();
                    cmd.Parameters.Add("In_XEleHabilitacion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleHAbilitación.ToString();

                    cmd.Parameters.Add("In_Id_TipoActividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XID_TIPO_ACTIVIDAD_CERTIFICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tupa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Certificacion.XID_TUPA, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public List<T_GENM_CERTIFICACION> prd_get_pj_certificacion(int Id_Persona_juridica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_SNSP.prd_get_pj_certificacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Persona_juridica;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CERTIFICACION> l_GENM_CERTIFICACION = new List<T_GENM_CERTIFICACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CERTIFICACION o_TGENM_CERTIFICACION = new T_GENM_CERTIFICACION();
                        o_TGENM_CERTIFICACION.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CERTIFICACION.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_TGENM_CERTIFICACION.TIPO_GIRO = DataUtil.ObjectToStringTryParse(dr["GIRO"]);
                        o_TGENM_CERTIFICACION.ID_ESTADO_AUTO_CERT = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_AUTO_CERT"]);
                        l_GENM_CERTIFICACION.Add(o_TGENM_CERTIFICACION);
                    }

                    cn.Close();
                    return l_GENM_CERTIFICACION;
                }
            }
        }

        public T_MAE_TUPA PRD_GET_TUPA_FASE_F5(T_GENM_CERTIFICACION o_Genm_Certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_GET_TUPA_FASE_F5", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Certificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Certificacion.XCERTIFICACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tupa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_TUPA obj_Mae_TUPA = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Mae_TUPA = new T_MAE_TUPA();
                        obj_Mae_TUPA.XID_TUPA = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_TUPA"]), VariablesWeb.AuthKey);
                        obj_Mae_TUPA.CODIGO = DataUtil.ObjectToString(dr["CODIGO"]);
                    }

                    cn.Close();

                    return obj_Mae_TUPA;
                }
            }
        }
    }
}
