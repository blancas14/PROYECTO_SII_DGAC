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
using UtilesWeb;
using UtilFactoria;


namespace AccesoDatos
{
    public class T_GENM_AUTORIZACION_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_AUTORIZACION> prd_pagina_autorizacion(string Id_Persona_juridica, string tipo_empresa, string tipo_usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_pagina_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Filtro_Id_Per_Jur", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona_juridica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AUTORIZACION> l_GENM_AUTORIZACION = new List<T_GENM_AUTORIZACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AUTORIZACION o_TGENM_AUTORIZACION = new T_GENM_AUTORIZACION();
                        o_TGENM_AUTORIZACION.XAUTORIZACION = CShrapEncryption.EncryptString(dr["ID_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_AUTORIZACION.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_AUTORIZACION.TIPO_AUTORIZACION = dr["TIPO_AUTORIZACION"].ToString().Trim();
                        o_TGENM_AUTORIZACION.ID_TIPO_AUTORIZACION_ORIGEN = DataUtil.ObjectToInt32(dr["ID_TIPO_AUTORIZACION_ORIGEN"]);
                        o_TGENM_AUTORIZACION.TIPO_AUTORIZACION_ORIGEN = dr["TIPO_AUTORIZACION_ORIGEN"].ToString().Trim();
                        o_TGENM_AUTORIZACION.TIPO_ESTADO = dr["TIPO_ESTADO"].ToString().Trim();
                        o_TGENM_AUTORIZACION.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString().Trim();
                        o_TGENM_AUTORIZACION.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString().Trim();
                        o_TGENM_AUTORIZACION.XNACIONALIDAD = tipo_empresa;
                        o_TGENM_AUTORIZACION.XTIPO_USUARIO = tipo_usuario;
                        o_TGENM_AUTORIZACION.SITUACION = DataUtil.ObjectToStringTryParse(dr["SITUACION"]);
                        l_GENM_AUTORIZACION.Add(o_TGENM_AUTORIZACION);
                    }

                    cn.Close();
                    return l_GENM_AUTORIZACION;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_autorizacion(T_GENM_AUTORIZACION o_Genm_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_inserta_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XTIPO_AUTORIZACION_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XTIPO_AUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XESTADO_AUTO_CERT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.RESOLUCION_DIRECTORIAL.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_CADUCIDAD;
                    cmd.Parameters.Add("In_Nombre_Base_Principal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.NOMBRE_BASE_PRINCIPAL.ToUpper();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.DIRECCION_AUTORIZACION.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Resolucion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_RESOLUCION;
                    cmd.Parameters.Add("In_Fecha_Publicacion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_PUBLICACION_PERUANO;
                    cmd.Parameters.Add("In_Numero_PVI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.NUMERO_PVI;
                    cmd.Parameters.Add("In_Flg_Ampliacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_AMPLIACION).ToString();
                    cmd.Parameters.Add("In_Flg_Renovacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_RENOVACION).ToString();
                    //cmd.Parameters.Add("In_Cadena_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.CADENA_TIPO_ACTIVIDAD;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Autorizacion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Autorizacion", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[17].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[18].Value.ToString().Trim());
                    result.Add("Id_Autorizacion", CShrapEncryption.EncryptString(cmd.Parameters[19].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;         
                }
            }
        }

        public T_GENM_AUTORIZACION prd_detalle_autorizacion(T_GENM_AUTORIZACION o_Genm_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_detalle_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XAUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Autorizacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_AUTORIZACION obj_Genm_Autorizacion = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Autorizacion = new T_GENM_AUTORIZACION();
                        obj_Genm_Autorizacion.XAUTORIZACION = CShrapEncryption.EncryptString(dr["ID_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Autorizacion.XPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Autorizacion.XTIPO_AUTORIZACION_ORIGEN = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION_ORIGEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Autorizacion.TIPO = dr["ID_TIPO_AUTORIZACION_ORIGEN"].ToString().Trim();
                        obj_Genm_Autorizacion.XTIPO_AUTORIZACION = CShrapEncryption.EncryptString(dr["ID_TIPO_AUTORIZACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Autorizacion.XESTADO_AUTO_CERT = CShrapEncryption.EncryptString(dr["ID_ESTADO_AUTO_CERT"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Autorizacion.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString().Trim();
                        obj_Genm_Autorizacion.FECHA_INICIO = DataUtil.ObjectToDateTimeNull(dr["FECHA_INICIO"]);
                        obj_Genm_Autorizacion.FECHA_CADUCIDAD = DataUtil.ObjectToDateTimeNull(dr["FECHA_CADUCIDAD"]); 
                        obj_Genm_Autorizacion.NOMBRE_BASE_PRINCIPAL = dr["NOMBRE_BASE_PRINCIPAL"].ToString();
                        obj_Genm_Autorizacion.DIRECCION_AUTORIZACION = dr["DIRECCION"].ToString();
                        obj_Genm_Autorizacion.FECHA_RESOLUCION = DateTime.Parse(dr["FECHA_RESOLUCION"].ToString());
                        obj_Genm_Autorizacion.FECHA_PUBLICACION_PERUANO = DateTime.Parse(dr["FECHA_PUBLICACION_PERUANO"].ToString());
                        obj_Genm_Autorizacion.NUMERO_PVI = dr["NUMERO_PVI"].ToString();
                        obj_Genm_Autorizacion.FLG_AMPLIACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_AMPLIACION"].ToString().Trim()));
                        obj_Genm_Autorizacion.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Autorizacion.FLG_RENOVACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RENOVACION"].ToString().Trim()));
                        obj_Genm_Autorizacion.FLG_MODIFICACION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_MODIFICACION"].ToString().Trim()));
                        obj_Genm_Autorizacion.TXA_MODIFICACION = dr["OBS_MODIFICACION"].ToString();
                    }

                    cn.Close();
                    return obj_Genm_Autorizacion;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_autorizacion(T_GENM_AUTORIZACION o_Genm_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_actualiza_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XAUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XPERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XTIPO_AUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Autorizacion_Origen", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XTIPO_AUTORIZACION_ORIGEN, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Autorizacion.XESTADO_AUTO_CERT, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Resolucion_Directorial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.RESOLUCION_DIRECTORIAL.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_INICIO;
                    cmd.Parameters.Add("In_Fecha_Caducidad", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_CADUCIDAD;
                    cmd.Parameters.Add("In_Nombre_Base_Principal", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.NOMBRE_BASE_PRINCIPAL.ToUpper();
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.DIRECCION_AUTORIZACION.ToUpper();
                    cmd.Parameters.Add("In_Fecha_Resolucion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_RESOLUCION;
                    cmd.Parameters.Add("In_Fecha_Publicacion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FECHA_PUBLICACION_PERUANO;
                    cmd.Parameters.Add("In_Numero_PVI", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.NUMERO_PVI;
                    cmd.Parameters.Add("In_Flg_Ampliacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_AMPLIACION).ToString();
                    cmd.Parameters.Add("In_Flg_Renovacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_RENOVACION).ToString();

                    cmd.Parameters.Add("In_Flg_Modificacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_MODIFICACION).ToString();
                    cmd.Parameters.Add("In_Obs_Modificacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.TXA_MODIFICACION == null ? "" : o_Genm_Autorizacion.TXA_MODIFICACION.Trim() ;

                    //cmd.Parameters.Add("In_Cadena_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Autorizacion.CADENA_TIPO_ACTIVIDAD;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Autorizacion.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Autorizacion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Autorizacion.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[20].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[21].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_eliminar_autorizacion(T_GENM_AUTORIZACION o_autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_eliminar_autorizacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_autorizacion.XAUTORIZACION, VariablesWeb.AuthKey);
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

        //Obtiene el listado de historicos
        public List<T_GENM_AUTORIZACION> prd_pagina_historico(string Id_Persona)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_historico_autorizaciones", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Historico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AUTORIZACION> Historico = new List<T_GENM_AUTORIZACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AUTORIZACION o_Historico = new T_GENM_AUTORIZACION();
                        o_Historico.SITUACION = dr["SITUACION"].ToString();
                        o_Historico.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Historico.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString();
                        o_Historico.FECHA_INICIO_H = dr["FECHA_INICIO"].ToString();
                        o_Historico.FECHA_CADUCIDAD_H = dr["FECHA_CADUCIDAD"].ToString();
                        o_Historico.DESC_ESTADO = dr["DESC_ESTADO"].ToString();
                        o_Historico.LOGIN = dr["LOGIN"].ToString();
                        o_Historico.FEC_HISTORICO = dr["FEC_HISTORICO"].ToString();
                        o_Historico.XID_HISTORICO = CShrapEncryption.EncryptString(dr["XID_HISTORICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Historico.Add(o_Historico);
                    }

                    cn.Close();
                    return Historico;
                }
            }
        }

        public Dictionary<string, object> prd_insrt_gend_auto_tip_activi(T_GEND_AUTORIZAC_TIP_ACTIVIDAD o_TGEND_AUTO_TIP_ACTIV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_insrt_gend_auto_tip_activi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AUTO_TIP_ACTIV.XID_AUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_tip_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_AUTO_TIP_ACTIV.XID_TIPO_ACTIVIDAD_AUTORIZAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_AUTO_TIP_ACTIV.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AUTO_TIP_ACTIV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_AUTO_TIP_ACTIV.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AUTO_TIP_ACTIV.FEC_REG;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_AUTO_TIP_ACTIV.FEC_ACT;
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

        public string prd_select_gend_auto_tip_act(string Id_Autorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_select_gend_auto_tip_act", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Autorizacion, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_gend_auto_tip_act", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        varDato = varDato + "," + CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_AUTORIZAC"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    return varDato.TrimEnd(',');
                }
            }
        }

        //Obtiene el listado de historicos POR AUTORIZACION
        public List<T_GENM_AUTORIZACION> prd_pagina_historicobyAut(string Id_Persona, string XAUTORIZACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPRESAS.prd_historico_autorizaciones2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Persona, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAUTORIZACION, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("Out_Cur_Historico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_AUTORIZACION> Historico = new List<T_GENM_AUTORIZACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_AUTORIZACION o_Historico = new T_GENM_AUTORIZACION();
                        o_Historico.SITUACION = dr["SITUACION"].ToString();
                        o_Historico.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        o_Historico.RESOLUCION_DIRECTORIAL = dr["RESOLUCION_DIRECTORIAL"].ToString();
                        o_Historico.FECHA_INICIO_H = dr["FECHA_INICIO"].ToString();
                        o_Historico.FECHA_CADUCIDAD_H = dr["FECHA_CADUCIDAD"].ToString();
                        o_Historico.DESC_ESTADO = dr["DESC_ESTADO"].ToString();
                        o_Historico.LOGIN = dr["LOGIN"].ToString().Trim().Length == 0 ? "SII_DGAC" : dr["LOGIN"].ToString();
                        o_Historico.FEC_HISTORICO = dr["FEC_HISTORICO"].ToString();
                        o_Historico.XID_HISTORICO = CShrapEncryption.EncryptString(dr["XID_HISTORICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        Historico.Add(o_Historico);
                    }

                    cn.Close();
                    return Historico;
                }
            }
        }


        public List<BETramitePVN> prd_pag_concepto_pago_online(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10, int TipoAmbito = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_BANDEJA_TRAMITE", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_FechaTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(FECHA_TRAMITE);
                    cmd.Parameters.Add("In_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(TIPO_AUTORIZACION).Length==0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NroTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(NRO_TRAMITE);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(RAZON_SOCIAL);
                    cmd.Parameters.Add("In_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(SOLICITANTE);
                    cmd.Parameters.Add("In_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(OPERADOR);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TipoAmbito);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(),VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString()));
                        o_BETramitePVN.RUC = dr["RUC"].ToString();
                        o_BETramitePVN.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_BETramitePVN.STR_FEC_TRAMITE = dr["FEC_TRAMITE"].ToString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["STR_EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD =  dr["DESC_ACTIVIDAD"].ToString().Trim().Replace(":","").Replace(",",", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());

                        o_BETramitePVN.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));

                        o_BETramitePVN.PASO_PERMISO = Convert.ToInt32(dr["PASO_PERMISO"].ToString().Trim());
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO =CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = dr["DESC_SITUACION"].ToString().Trim();
                        o_BETramitePVN.COLOR = dr["COLOR"].ToString().Trim();

                        o_BETramitePVN.FULL_NAME_SOLICITANTE = DataUtil.NullStringUpper(dr["FULL_NAME_SOLICITANTE"]);
                        o_BETramitePVN.ID_OPERADOR_PERMISO_AUT = DataUtil.ObjectToInt32(dr["ID_OPERADOR_PERMISO_AUT"]);
                        o_BETramitePVN.RAZON_SOCIAL_OPERADOR = DataUtil.NullStringUpper(dr["RAZON_SOCIAL_OPERADOR"]);

                        //o_BETramitePVN.FLG_RESPONDIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONDIDO"].ToString().Trim()));

                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }

        public List<BETramitePVN> PRD_LISTA_BANDEJA_TRAMITE_PVI(string FECHA_TRAMITE, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10, int TipoAmbito = 0, string flgArchivado = "0")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_LISTA_BANDEJA_TRAMITE_PVI", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_FechaTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(FECHA_TRAMITE);
                    cmd.Parameters.Add("In_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(TIPO_AUTORIZACION).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NroTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_TRAMITE);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(RAZON_SOCIAL);
                    cmd.Parameters.Add("In_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(SOLICITANTE);
                    cmd.Parameters.Add("In_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(OPERADOR);
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TipoAmbito);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Archivado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.NullStringUpper(flgArchivado);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = pageSize;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.STR_FEC_TRAMITE = dr["FECHA_SOLICITUD"].ToString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["MOTIVO_VUELO"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());

                        o_BETramitePVN.FLG_DERIVABLE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVABLE"].ToString().Trim()));
                        o_BETramitePVN.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));
                        o_BETramitePVN.FLG_REVISADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_REVISADO"].ToString().Trim()));

                        o_BETramitePVN.PASO_PERMISO = Convert.ToInt32(dr["PASO_PERMISO"].ToString().Trim());
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = dr["DESC_SITUACION_ESP"].ToString().Trim();
                        o_BETramitePVN.COLOR = dr["COLOR"].ToString().Trim();

                        o_BETramitePVN.FULL_NAME_SOLICITANTE = DataUtil.NullStringUpper(dr["SOLICITANTE"]);
                        o_BETramitePVN.RAZON_SOCIAL_OPERADOR = DataUtil.NullStringUpper(dr["OPERADOR"]);
                        o_BETramitePVN.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_EMISION_PERMIS_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_NUM_PERMISO = DataUtil.NullStringUpper(dr["CORRELATIVO"]);
                        o_BETramitePVN.NUM_ACTUALIZACION = DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]) == "0" ? "N/A" : DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]);
                        o_BETramitePVN.STR_OBS_DERIVA = DataUtil.NullStringUpper(dr["OBSERVACION_EMISION"]);
                        o_BETramitePVN.STR_FEC_EMISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_EMISION"]) == null ? "N/A" : dr["FECHA_EMISION"].ToString(); ;

                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }

        public List<BETramitePVN> PRD_LISTA_BANDEJA_HTRAMITE_PVI(string NRO_PV, string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10, int TipoAmbito = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_BANDEJA_HTRAMITE_PVI", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nro_Pv", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_PV);
                    cmd.Parameters.Add("In_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(TIPO_AUTORIZACION).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NroTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_TRAMITE);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(RAZON_SOCIAL);
                    cmd.Parameters.Add("In_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(SOLICITANTE);
                    cmd.Parameters.Add("In_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(OPERADOR);
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TipoAmbito);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = pageSize;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_SOL_PERMIS_INTERNACI"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.STR_FEC_TRAMITE = Convert.ToDateTime(dr["FECHA_SOLICITUD"]).ToShortDateString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["MOTIVO_VUELO"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());

                        o_BETramitePVN.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));

                        o_BETramitePVN.PASO_PERMISO = Convert.ToInt32(dr["PASO_PERMISO"].ToString().Trim());
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = dr["DESC_SITUACION"].ToString().Trim();
                        o_BETramitePVN.COLOR = dr["COLOR"].ToString().Trim();

                        o_BETramitePVN.FULL_NAME_SOLICITANTE = DataUtil.NullStringUpper(dr["SOLICITANTE"]);
                        o_BETramitePVN.RAZON_SOCIAL_OPERADOR = DataUtil.NullStringUpper(dr["OPERADOR"]);
                        o_BETramitePVN.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(dr["ID_EMISION_PERMIS_VUELO_PV"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_NUM_PERMISO = DataUtil.NullStringUpper(dr["CORRELATIVO"]);
                        o_BETramitePVN.NUM_ACTUALIZACION = DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]) == "0" ? "N/A" : DataUtil.NullStringUpper(dr["NUM_ACTUALIZACION"]);
                        o_BETramitePVN.STR_OBS_DERIVA = DataUtil.NullStringUpper(dr["OBSERVACION_EMISION"]);
                        o_BETramitePVN.STR_FEC_EMISION = DataUtil.ObjectToDateTimeNull(dr["FECHA_EMISION"]) == null ? "N/A" : dr["FECHA_EMISION"].ToString(); ;

                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }

        public List<BETramitePVN> prd_pag_Hconcepto_pago_online(string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, int page = 0, int pageSize = 10, int Tipo_Ambito = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_HBANDEJA_TRAMITE", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TIPO_AUTORIZACION);
                    cmd.Parameters.Add("In_NroTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(NRO_TRAMITE);
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(RAZON_SOCIAL);
                    cmd.Parameters.Add("In_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(SOLICITANTE);
                    cmd.Parameters.Add("In_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(OPERADOR);
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(Tipo_Ambito);
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PERMISO_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString()));
                        o_BETramitePVN.RUC = dr["RUC"].ToString();
                        o_BETramitePVN.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_BETramitePVN.STR_FEC_TRAMITE = dr["FEC_TRAMITE"].ToString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["STR_EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["DESC_ACTIVIDAD"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[8].Value.ToString().Trim());

                        o_BETramitePVN.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));

                        o_BETramitePVN.PASO_PERMISO = Convert.ToInt32(dr["PASO_PERMISO"].ToString().Trim());
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = dr["DESC_SITUACION"].ToString().Trim();
                        o_BETramitePVN.COLOR = dr["COLOR"].ToString().Trim();

                        o_BETramitePVN.DESC_NUM_PERMISO = DataUtil.NullString(dr["DESC_NUM_PERMISO"].ToString().Trim());

                        o_BETramitePVN.FULL_NAME_SOLICITANTE = DataUtil.NullStringUpper(dr["FULL_NAME_SOLICITANTE"]);
                        o_BETramitePVN.ID_OPERADOR_PERMISO_AUT = DataUtil.ObjectToInt32(dr["ID_OPERADOR_PERMISO_AUT"]);
                        o_BETramitePVN.RAZON_SOCIAL_OPERADOR = DataUtil.NullStringUpper(dr["RAZON_SOCIAL_OPERADOR"]);

                        //o_BETramitePVN.FLG_RESPONDIDO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RESPONDIDO"].ToString().Trim()));

                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }
    }
}
