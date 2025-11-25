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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GEND_CONCEPTO_PAGO_ONLINE_DA : BaseConexion
    {
        public List<T_GEND_CONCEPTO_PAGO_ONLINE> prd_pag_concepto_pago_online(int PAGE, int PAGESIZE, string NRO_DOCUMENTO, string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_ONLINE.prd_pag_concepto_pago_online", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_NRO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = NRO_DOCUMENTO ?? "";
                    cmd.Parameters.Add("IN_NOMBRE_COMPLETO", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO ?? "";
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("OUT_CUR_CONCEPTO_PAGO_ONLINE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CONCEPTO_PAGO_ONLINE> l_GEND_CONCEPTO_PAGO_ONLINE = new List<T_GEND_CONCEPTO_PAGO_ONLINE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CONCEPTO_PAGO_ONLINE o_GEND_CONCEPTO_PAGO_ONLINE = new T_GEND_CONCEPTO_PAGO_ONLINE();
                        o_GEND_CONCEPTO_PAGO_ONLINE.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_GEND_CONCEPTO_PAGO_ONLINE.ID_PAGO_ONLINE = Convert.ToInt32(dr["ID_PAGO_ONLINE"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.ID_CONCEPTO_PAGO = Convert.ToInt32(dr["ID_CONCEPTO_PAGO"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.ID_LOCAL_TRAMITE_ONLINE = Convert.ToInt32(dr["ID_LOCAL_TRAMITE_ONLINE"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.ID_LICENCIA = Convert.ToInt32(dr["ID_LICENCIA"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(dr["ID_PERSONAL_AERONAUTICO"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.ID_EMISION_CARD = Convert.ToInt32(dr["ID_EMISION_CARD"]);

                        o_GEND_CONCEPTO_PAGO_ONLINE.CODIGO_UNICO_BN = dr["CODIGO_UNICO_BN"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.FEC_PAGO = dr["FEC_PAGO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.HORA_PAGO = dr["HORA_PAGO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.CODIGO_TUPA = dr["CODIGO_TUPA"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.CODIGO_TRIBUTO = dr["CODIGO_TRIBUTO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.DESCRIPCION_PAGO = dr["DESCRIPCION_PAGO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.LOCAL_TRAMITE = dr["LOCAL_TRAMITE"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.PERSONAL_AERONAUTICO = dr["PERSONAL_AERONAUTICO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.NRO_LICENCIA = DataUtil.ObjectToString(dr["NRO_LICENCIA"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.TIPO_TRAMITE = DataUtil.ObjectToString(dr["TIPO_TRAMITE"]);

                        o_GEND_CONCEPTO_PAGO_ONLINE.UIT = Convert.ToDouble(dr["UIT"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.MONTO_PAGO = Convert.ToDouble(dr["MONTO_PAGO"]);
                        
                        o_GEND_CONCEPTO_PAGO_ONLINE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_GEND_CONCEPTO_PAGO_ONLINE.FLG_APTO_BANDEJA_ONLINE = Convert.ToBoolean(Convert.ToInt16(dr["FLG_APTO_BANDEJA_ONLINE"].ToString().Trim()));
                        o_GEND_CONCEPTO_PAGO_ONLINE.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GEND_CONCEPTO_PAGO_ONLINE.Add(o_GEND_CONCEPTO_PAGO_ONLINE);
                    }

                    cn.Close();
                    return l_GEND_CONCEPTO_PAGO_ONLINE;
                }
            }
        }


        public Dictionary<string, object> prd_ins_apto_bandeja_online(T_GEND_CONCEPTO_PAGO_ONLINE o_Gend_Concepto_Pago_Online)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_ONLINE.prd_ins_apto_bandeja_online", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Pago_Online", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Concepto_Pago_Online.ID_PAGO_ONLINE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Concepto_Pago_Online.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Concepto_Pago_Online.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_ins_apto_lbandeja_online(XElement xEleBandeja)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_ONLINE.prd_ins_apto_lbandeja_online", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("XEleBandeja", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleBandeja.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        /*
        public Dictionary<string, object> prd_actualiza_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_actualiza_Persona_Natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NOMBRE.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_PATERNO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.APELLIDO_MATERNO.ToString().Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.CORREO;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.DIRECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Persona_natural.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_natural.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_natural.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.TELEFONO_ADICIONAL;

                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XTIPOESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XID_NACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_natural.XDISTRITO== null ? "" : CShrapEncryption.DecryptString(o_Genm_Persona_natural.XDISTRITO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_Genm_Persona_natural.FECHA_NACIMIENTO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }


        public T_GENM_PERSONA_NATURAL prd_detalle_persona_natural(T_GENM_PERSONA_NATURAL o_Genm_Persona_natural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_detalle_persona_natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_natural.XPERSONANATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Persona_Natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PERSONA_NATURAL obj_Genm_Persona_Natural = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        obj_Genm_Persona_Natural.ID_PERSONA_NATURAL = 0;
                        obj_Genm_Persona_Natural.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NOMBRE = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.TIPO_DOCUMENTO = dr["TIPO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.CORREO = dr["CORREO"].ToString().Trim();
                        obj_Genm_Persona_Natural.TELEFONO = dr["TELEFONO"].ToString().Trim();
                        obj_Genm_Persona_Natural.DIRECCION = dr["DIRECCION"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Persona_Natural.TELEFONO_ADICIONAL = dr["TELEFONO_ADICIONAL"].ToString().Trim();

                        obj_Genm_Persona_Natural.XTIPOGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FECHA_NACIMIENTO = dr["FECHA_NACIMIENTO"].ToString().Trim();

                    }

                    //obj_Genm_Persona_Natural.ListaDireccion 

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }*/

        public List<T_GEND_CONCEPTO_PAGO_ONLINE> prd_pag_hatencion_online(int PAGE, int PAGESIZE, string NRO_DOCUMENTO, string NOMBRE_COMPLETO, string XID_TIPO_TRAMITE_ONLINE, string XID_TIPO_LICENCIA, string _Fecha_Inicio, string _Fecha_Hasta, bool flg_all_Range)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_ONLINE.prd_ListaTramites_Aetendidos", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(_Fecha_Inicio);
                    cmd.Parameters.Add("In_FechaFin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(_Fecha_Hasta);
                    cmd.Parameters.Add("In_Flg_All", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(flg_all_Range) ;
                    cmd.Parameters.Add("In_Nro_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NRO_DOCUMENTO ?? "";
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO ?? "";
                    cmd.Parameters.Add("In_Id_Tipo_Tramite", OracleDbType.Int32, ParameterDirection.Input).Value = XID_TIPO_TRAMITE_ONLINE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_TRAMITE_ONLINE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = XID_TIPO_LICENCIA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Page", OracleDbType.Int32, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("In_PageSize", OracleDbType.Int32, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("Out_Cur_AptoBandejaOnline", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CONCEPTO_PAGO_ONLINE> l_GEND_CONCEPTO_PAGO_ONLINE = new List<T_GEND_CONCEPTO_PAGO_ONLINE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CONCEPTO_PAGO_ONLINE o_GEND_CONCEPTO_PAGO_ONLINE = new T_GEND_CONCEPTO_PAGO_ONLINE();
                        o_GEND_CONCEPTO_PAGO_ONLINE.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.PERSONAL_AERONAUTICO = dr["PERSONAL_AERONAUTICO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.TIPO_DOCUMENTO = dr["DESCRIPCION"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.NUMERO_DOCUMENTO = dr["NRO_DOCUMENTO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.DESCRIPCION_PAGO = dr["DESC_TRAMITE"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.CODIGO_TRIBUTO = dr["DESC_LICENCIA"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.FEC_TRAMITE = dr["FEC_TRAMITE"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.LOGIN_ATENCION = dr["LOGIN_ATENCION"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.FEC_ATENCION = dr["FEC_ATENCION"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.TotalVirtual = Convert.ToInt32(cmd.Parameters[10].Value.ToString().Trim());
                        l_GEND_CONCEPTO_PAGO_ONLINE.Add(o_GEND_CONCEPTO_PAGO_ONLINE);
                    }

                    cn.Close();
                    return l_GEND_CONCEPTO_PAGO_ONLINE;
                }
            }
        }

        public List<T_GEND_CONCEPTO_PAGO_ONLINE> prd_Export_hatencion_online(string NRO_DOCUMENTO, string NOMBRE_COMPLETO, string XID_TIPO_TRAMITE_ONLINE, string XID_TIPO_LICENCIA, string _Fecha_Inicio, string _Fecha_Hasta, bool flg_all_Range)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_ONLINE.prd_ExportTramites_Aetendidos", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(_Fecha_Inicio);
                    cmd.Parameters.Add("In_FechaFin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(_Fecha_Hasta);
                    cmd.Parameters.Add("In_Flg_All", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(flg_all_Range);
                    cmd.Parameters.Add("In_Nro_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = NRO_DOCUMENTO ?? "";
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO ?? "";
                    cmd.Parameters.Add("In_Id_Tipo_Tramite", OracleDbType.Int32, ParameterDirection.Input).Value = XID_TIPO_TRAMITE_ONLINE == null || XID_TIPO_TRAMITE_ONLINE.Trim().Length==0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_TRAMITE_ONLINE.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = XID_TIPO_LICENCIA == null || XID_TIPO_LICENCIA.Trim().Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_AptoBandejaOnline", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_CONCEPTO_PAGO_ONLINE> l_GEND_CONCEPTO_PAGO_ONLINE = new List<T_GEND_CONCEPTO_PAGO_ONLINE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_CONCEPTO_PAGO_ONLINE o_GEND_CONCEPTO_PAGO_ONLINE = new T_GEND_CONCEPTO_PAGO_ONLINE();
                        o_GEND_CONCEPTO_PAGO_ONLINE.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        o_GEND_CONCEPTO_PAGO_ONLINE.PERSONAL_AERONAUTICO = dr["PERSONAL_AERONAUTICO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.TIPO_DOCUMENTO = dr["DESCRIPCION"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.NUMERO_DOCUMENTO = dr["NRO_DOCUMENTO"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.DESCRIPCION_PAGO = dr["DESC_TRAMITE"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.NRO_LICENCIA = dr["NRO_LICENCIA"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.CODIGO_TRIBUTO = dr["DESC_LICENCIA"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.FEC_TRAMITE = dr["FEC_TRAMITE"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.LOGIN_ATENCION = dr["LOGIN_ATENCION"].ToString().Trim();
                        o_GEND_CONCEPTO_PAGO_ONLINE.FEC_ATENCION = dr["FEC_ATENCION"].ToString().Trim();
                        l_GEND_CONCEPTO_PAGO_ONLINE.Add(o_GEND_CONCEPTO_PAGO_ONLINE);
                    }

                    cn.Close();
                    return l_GEND_CONCEPTO_PAGO_ONLINE;
                }
            }
        }




    }
}
