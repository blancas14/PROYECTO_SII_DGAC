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
    public class T_GEND_ACTIVIDAD_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public T_GEND_ACTIVIDAD_DS prd_detalle_actividas_ds(string id_actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_detalle_Actividad_Insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(id_actividad, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GEND_ACTIVIDAD_DS obj_TGEND_ACTIVIDAD_DS = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGEND_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS();

                        obj_TGEND_ACTIVIDAD_DS.ID_ACTIVIDAD_DS = 0;
                        obj_TGEND_ACTIVIDAD_DS.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()));
                        obj_TGEND_ACTIVIDAD_DS.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.DESC_HABILITACION = dr["DESC_HABILITACION"].ToString().Trim();
                        obj_TGEND_ACTIVIDAD_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.ID_TIPO_INSPECCION = Convert.ToInt16(dr["ID_TIPO_INSPECCION"].ToString().Trim());
                        //Convert.ToInt16(dr["ID_TIPO_INSPECCION"].ToString().Trim());
                        //obj_TGEND_ACTIVIDAD_DS.ID_TIPO_INSPECCION = Convert.ToInt16("95");
                        obj_TGEND_ACTIVIDAD_DS.DESC_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString().Trim();
                        obj_TGEND_ACTIVIDAD_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.DESC_DIRECCION = dr["DESC_DIRECCION"].ToString().Trim();
                        obj_TGEND_ACTIVIDAD_DS.DESC_COORDINACION = dr["DESC_COORDINACION"].ToString().Trim();
                        obj_TGEND_ACTIVIDAD_DS.FECHA_INICIO = DataUtil.ObjectToDateTimeNull(dr["FECHA_INICIO"]);
                        obj_TGEND_ACTIVIDAD_DS.FECHA_FIN = DataUtil.ObjectToDateTimeNull(dr["FECHA_FIN"]);
                        obj_TGEND_ACTIVIDAD_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.RAZON_SOCIAL_COMPLETA = dr["RAZON_SOCIAL"].ToString().Trim();
                        obj_TGEND_ACTIVIDAD_DS.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                    + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim()));
                        
                        obj_TGEND_ACTIVIDAD_DS.AERODROMO_DESCRIPCION_COMPLETA = (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : ("HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_HELIPUERTO"]).Trim()))
                            : ("AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " - " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim());

                        obj_TGEND_ACTIVIDAD_DS.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_TGEND_ACTIVIDAD_DS.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        obj_TGEND_ACTIVIDAD_DS.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        obj_TGEND_ACTIVIDAD_DS.XID_AERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.XID_HELIPUERTO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString(), VariablesWeb.AuthKey);
                        obj_TGEND_ACTIVIDAD_DS.RAZON_SOCIAL_AVSEC = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESC_GIRO"].ToString() + ((dr["DES_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DES_HABILITACION"].ToString().Trim() : string.Empty);
                        obj_TGEND_ACTIVIDAD_DS.DESC_CIUDAD = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim();
                        obj_TGEND_ACTIVIDAD_DS.XID_CIUDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_CIUDAD"]).ToString(), VariablesWeb.AuthKey);                        
                    }

                    cn.Close();
                    return obj_TGEND_ACTIVIDAD_DS;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_multiselect_persona_juridica(string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_multiselect_per_juridica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        o_PersonaJuridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_PersonaJuridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        PersonaJuridicas.Add(o_PersonaJuridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }

        public Dictionary<string, object> prd_create_otro_servicio(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_otro_servicio", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> prd_inserta_otro_servi_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_otro_servi_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XCIUDAD);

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

        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds_aprob(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, int ID_GIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_actividad_ds_aprob", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_DIRECCION_COORDINACION.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_ANO.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = ID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = (XID_PLAN_VIGILANCIA_DS.Equals(string.Empty) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = (o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 ? o_Actividad.RAZON_SOCIAL : o_Actividad.NOMBRE_COMPLETO) + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);
                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));

                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_base_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string XCoodinacionTecnica = "", string IdInspeccionBase = "0", string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_actividad_base_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;

                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCoodinacionTecnica, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspeccion_Base", OracleDbType.Varchar2, ParameterDirection.Input).Value = IdInspeccionBase;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904) ? o_Actividad.RAZON_SOCIAL : o_Actividad.NOMBRE_COMPLETO) + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);
                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.data_toogle = "prueba";
                        o_Actividad.FLG_REPROGRAMADO = DataUtil.ObjectToInt32(dr["FLG_REPROGRAMADO"]);
                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }
        /**/
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds_aero(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_actividad_ds_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904) ? o_Actividad.RAZON_SOCIAL : o_Actividad.NOMBRE_COMPLETO) + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" / HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" / AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()))
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);

                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.data_toogle = "prueba";
                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }
        /**/
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_actividad_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 921 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 922 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 923) ? o_Actividad.RAZON_SOCIAL : o_Actividad.NOMBRE_COMPLETO) + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" / HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" / AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()))
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);

                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.data_toogle = "prueba";
                        o_Actividad.FLG_REPROGRAMADO = DataUtil.ObjectToInt32(dr["FLG_REPROGRAMADO"]);
                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }
        /**/
        public List<T_GEND_ACTIVIDAD_DS> prd_select_actividad_avsec_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string XCIUDAD = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_select_actividad_avsec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = XCIUDAD;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904) ? o_Actividad.RAZON_SOCIAL : o_Actividad.NOMBRE_COMPLETO) 
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);

                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.data_toogle = "prueba";
                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }
        /**/
        public Dictionary<string, object> prd_create_orden_inspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_orden_inspeccion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    //cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_create_orden_inspeccion_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_orden_inspec_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    //cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_CIUDAD;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_orden_insp_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_orden_insp_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[22].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[24].Value.ToString().Trim());

                    return result;
                }
            }
        }
        /******************************/
        public Dictionary<string, object> prd_inserta_orden_insp_no_programada_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_inserta_orden_insp_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XID_DISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XID_DISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[22].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[24].Value.ToString().Trim());

                    return result;
                }
            }
        }
        /******************************/
        public Dictionary<string, object> prd_actualiza_orden_insp_no_programada_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_DGAC.prd_actualiza_orden_insp_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XID_DISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XID_DISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[24].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[25].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GEND_ACTIVIDAD_DS prd_sel_det_actividad_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_det_actividad_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Actividad.ID_TIPO_ACTIVIDAD_DS = 881;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Actividad.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Actividad.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Actividad.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Actividad.T_GENM_DEPARTAMENTO = Departamentos;

                    cn.Close();
                    return o_Actividad;
                }
            }
        }
        public T_GEND_ACTIVIDAD_DS prd_sel_det_activi_avsec_ds()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_det_activi_avsec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Actividad.ID_TIPO_ACTIVIDAD_DS = 881;

                    List<T_MAE_TIPO_LUGAR_DS> Tipos_Lugar = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_Tipo_Lugar = new T_MAE_TIPO_LUGAR_DS();
                        o_Tipo_Lugar.ID_TIPO_LUGAR_DS = Convert.ToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Tipo_Lugar.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Tipos_Lugar.Add(o_Tipo_Lugar);
                    }
                    o_Actividad.T_MAE_TIPO_LUGAR_DS = Tipos_Lugar;

                    List<T_MAE_AERODROMO> Aerodromos = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_AERODROMO o_Aerodromo = new T_MAE_AERODROMO();
                        o_Aerodromo.ID_AERODROMO = Convert.ToInt32(dr["ID_AERODROMO"]);
                        o_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Aerodromos.Add(o_Aerodromo);
                    }
                    o_Actividad.T_MAE_AERODROMO = Aerodromos;

                    List<T_GENM_HELIPUERTO> Helipuertos = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HELIPUERTO o_Helipuerto = new T_GENM_HELIPUERTO();
                        o_Helipuerto.ID_HELIPUERTO = Convert.ToInt32(dr["ID_HELIPUERTO"]);
                        o_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Helipuertos.Add(o_Helipuerto);
                    }
                    o_Actividad.T_GENM_HELIPUERTO = Helipuertos;

                    List<T_GENM_DEPARTAMENTO> Departamentos = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_Departamento = new T_GENM_DEPARTAMENTO();
                        o_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Departamento.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        Departamentos.Add(o_Departamento);
                    }
                    o_Actividad.T_GENM_DEPARTAMENTO = Departamentos;

                    cn.Close();
                    return o_Actividad;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aut_ae_i(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente, string In_Id_TipoAutorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_aut_ae_i", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        PersonaJuridicas.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp_auto(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente, string In_Id_TipoAutorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_insp_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                               (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey);

                        PersonaJuridicas.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aer_aer_i(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_aer_aer_i", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        PersonaJuridicas.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp_ae(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_insp_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey);

                        PersonaJuridicas.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp_nav(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_insp_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        o_PersonaJuridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_PersonaJuridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim(); ;
                        o_PersonaJuridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

                        PersonaJuridicas.Add(o_PersonaJuridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_insp(List<int> ID_GIRO, string XID_INSPECTOR, int DESCRIPCION_ANO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> PersonaJuridicas = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                        o_PersonaJuridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_PersonaJuridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_PersonaJuridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

                        PersonaJuridicas.Add(o_PersonaJuridica);
                    }

                    cn.Close();
                    return PersonaJuridicas;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_sel_otro_servicio_x_coord(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_otro_servicio_x_coord", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACTIVIDAD_DS> TiposAct = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_TipoActividad = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_TipoActividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_TipoActividad.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoActividad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposAct.Add(o_TipoActividad);
                    }

                    cn.Close();
                    return TiposAct;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_sel_tipo_actividad_x_coord(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_tipo_actividad_x_coord", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACTIVIDAD_DS> TiposAct = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_TipoActividad = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_TipoActividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_TipoActividad.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoActividad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposAct.Add(o_TipoActividad);
                    }

                    cn.Close();
                    return TiposAct;
                }
            }
        }

        public Dictionary<string, object> prd_aprobar_orden_inspeccion_x_mes(string XID_ACTIVIDAD_DS, DateTime FEC_ACT, int ID_USUARIO_ACT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_aprobar_orden_insp_x_mes", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = FEC_ACT;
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

        public T_GEND_ACTIVIDAD_DS prd_get_actividad_ds(string XID_ACTIVIDAD_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_get_actividad_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_ACTIVIDAD_DS o_Actividad = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.DESC_ANO = dr["DESC_ANO"].ToString();
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.DESC_GIRO = dr["DESC_GIRO"].ToString() + ((DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim().Equals(string.Empty)) ? string.Empty : (" - " + DataUtil.ObjectToStringTryParse(dr["DES_HABILITACION"]).Trim()) );
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.RAZON_SOCIAL_COMPLETA = dr["RAZON_SOCIAL"].ToString().Trim().ToUpper();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                    (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim()));

                        o_Actividad.AERODROMO_DESCRIPCION_COMPLETA = (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : ("HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HELIPUERTO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_HELIPUERTO"]).Trim()))
                            : ("AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_AERODROMO"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim() + " " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim()));

                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.DESC_ESTADO_ACTIVIDAD = dr["DESC_ESTADO_ACTIVIDAD"].ToString();
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.DESC_TIPO_LUGAR_DS = DataUtil.ObjectToString(dr["DESC_TIPO_LUGAR_DS"]);
                        o_Actividad.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.MOTIVO = DataUtil.ObjectToString(dr["MOTIVO"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]);
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]);
                        o_Actividad.XID_AERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString(), VariablesWeb.AuthKey);
                        o_Actividad.XID_HELIPUERTO = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString(), VariablesWeb.AuthKey);
                        switch (o_Actividad.ID_TIPO_LUGAR_DS)
                        {
                            case 883: o_Actividad.DESC_LUGAR = dr["DESC_AERODROMO"].ToString(); break;
                            case 901: o_Actividad.DESC_LUGAR = dr["DESC_HELIPUERTO"].ToString(); break;
                            case 902: o_Actividad.DESC_LUGAR = dr["DESC_DISTRITO"].ToString(); break;
                            case 921: o_Actividad.DESC_LUGAR = "PAIS: " + dr["DES_PAIS"].ToString().Trim() + " - CIUDAD: " + dr["DES_CIUDAD"].ToString().Trim(); break;
                            default: o_Actividad.DESC_LUGAR = ""; break;
                        }
                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.ID_INSPECTOR_RESPONSABLE = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR_RESPONSABLE"]);
                        o_Actividad.NOMBRE_INSPECTOR_BASE = dr["INSPECTOR_BASE"].ToString();
                        o_Actividad.NOMBRE_INSPECTORES_BASE = dr["INSPECTORES_BASE"].ToString();
                        o_Actividad.RAZON_SOCIAL_AVSEC = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESC_GIRO"].ToString() + ((dr["DES_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DES_HABILITACION"].ToString().Trim() : string.Empty);
                        o_Actividad.XID_CIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.FLG_REPROGRAMADO = Convert.ToInt32(dr["FLG_REPROGRAMADO"]);
                        o_Actividad.ID_HABILITACION = DataUtil.ObjectToInt32(dr["ID_HABILITACION"]);
                        //o_Actividad.XID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToStringTryParse(dr["ID_LISTA_VERIFICACION_DSA"]) == "0" ? "0" : CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey); 
                    }

                    cn.Close();
                    return o_Actividad;
                }
            }
        }

        public Dictionary<string, object> prd_save_actividad_ds(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_edita_actividad_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_ESTADO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StringObjectToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StringObjectToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.MOTIVO.ToUpper();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_ACT;                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_CARGO;
                    cmd.Parameters.Add("In_Id_Colaboradores", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XID_INSPECTOR_COLABORADOR.ToString().Trim();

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

        public Dictionary<string, object> prd_save_actividad_avsec_ds(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_edita_actividad_ds_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_ESTADO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StringObjectToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StringObjectToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Motivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.MOTIVO.ToUpper();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_CARGO;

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
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero_aero(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_aero_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO.ToArray());
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION.ToArray());

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_aero(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO.ToArray());
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION.ToArray());

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto_ae(List<int> ID_GIRO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente = 0, string In_Id_TipoAutorizacion = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_auto_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO.ToArray());
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION.ToArray());
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_auto(List<int> ID_GIRO, List<int> ID_HABILITACION, int In_Id_Estado_Vigente = 0, string In_Id_TipoAutorizacion = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO.ToArray());
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION.ToArray());
                    cmd.Parameters.Add("In_Id_Estado_Vigente", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Estado_Vigente;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_nav(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_nav", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro(List<int> ID_GIRO, List<int> ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_GIRO.ToArray());
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_HABILITACION.ToArray());

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_GIRO> prd_multiselect_giro(string XGIRO)
        {
            List<T_GENM_GIRO> T_Genm_Giro = new List<T_GENM_GIRO>();

            foreach (var item in XGIRO.Split(','))
            {
                T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                o_Giro.DESCRIPCION = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);
                o_Giro.XGIRO = item;
                T_Genm_Giro.Add(o_Giro);
            }

            return T_Genm_Giro;
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_multiselect_empresa(string XID_PERSONA_JURIDICA)
        {
            List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

            foreach (var item in XID_PERSONA_JURIDICA.Split(','))
            {
                T_GENM_PERSONA_JURIDICA o_PerJuri = new T_GENM_PERSONA_JURIDICA();
                o_PerJuri.RAZON_SOCIAL = CShrapEncryption.DecryptString(item.Split('^')[3], VariablesWeb.AuthKey);
                o_PerJuri.XPERSONAJURIDICA = item;
                T_Genm_Persona_Juridica.Add(o_PerJuri);
            }

            return T_Genm_Persona_Juridica;
        }
        
        public List<T_GENM_GIRO> prd_select_giros(string XID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_giros", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("Out_Cur_Giros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"].ToString());
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return T_Genm_Giro;
                }
            }
        }

        public dynamic prd_select_coord_x_giro_habil(string XCOORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EMPMANTOS.prd_select_coord_x_giro_habil", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        o_T_Genm_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_T_Genm_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        l_T_Genm_Giro.Add(o_T_Genm_Giro);
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_giro_hab_aero(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_giro_hab_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_ae(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, string XID_AERODROMO, string XID_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro2_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));

                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);

                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_giro_auto_hab_aero(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, int In_Id_EstadoAutoCert, int In_Id_TipoAutorizacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_giro_auto_hab_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_EstadoAutoCert", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_EstadoAutoCert;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();

                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_auto(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, string XID_AERODROMO, int In_Id_EstadoAutoCert, int In_Id_TipoAutorizacion, string XID_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro2_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_AERODROMO;

                    cmd.Parameters.Add("In_Id_EstadoAutoCert", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_EstadoAutoCert;
                    cmd.Parameters.Add("In_Id_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_TipoAutorizacion;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HELIPUERTO;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" - HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()));

                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_HELIPUERTO"]).ToString().Trim(), VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);

                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);

                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro_nav(int XID_GIRO, string XID_PERSONA_JURIDICA, int ID_HABILITACION, string XID_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro_nav2", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_AERODROMO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);

                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_SE_ae(int XID_GIRO, string XID_PERSONA_JURIDICA, string ID_AERODROMO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro2_SE_ae", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = ID_AERODROMO;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() +
                                                                (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty) ? string.Empty : " - AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim());
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(dr["ID_AERODROMO"]).ToString().Trim(), VariablesWeb.AuthKey);
                        
                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cer_giro2_SE(int XID_GIRO, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_per_cer_giro2_SE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Persona_Juridica.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                        T_Genm_Persona_Juridica.Add(o_T_Genm_Persona_Juridica);
                    }

                    cn.Close();
                    return T_Genm_Persona_Juridica;
                }
            }
        }

        public Dictionary<string, object> prd_act_inp_base_responsable(int Id_Actividad, int Id_Inspector, int Id_Usuario)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_act_inp_base_responsable", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Actividad;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Usuario;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());
                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[6].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[7].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[8].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_det_inp_base(T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_det_inp_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = T_Gend_Inspec_Base_Det_Inspec.FEC_REG;
                    cmd.Parameters.Add("In_Id_Inspeccion_Base_Detalle", OracleDbType.Int32, ParameterDirection.Input).Value = T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE;
                    cmd.Parameters.Add("In_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD;
                    cmd.Parameters.Add("In_Inspeccion_Base", OracleDbType.Int32, ParameterDirection.Input).Value = T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public List<T_GENM_INSPECTOR> prd_inspector_x_base(int Id_Coordinacion_Tecnica, string XTipo_Actividad, string XActividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inspector_x_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XTipo_Actividad, VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XActividad, VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR> l_TGENM_INSPECTOR = new List<T_GENM_INSPECTOR>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_TGENM_INSPECTOR = new T_GENM_INSPECTOR();
                        o_TGENM_INSPECTOR.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        o_TGENM_INSPECTOR.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_INSPECTOR.XNOMBRECOMPLETO = dr["XNOMBRECOMPLETO"].ToString().Trim();
                        l_TGENM_INSPECTOR.Add(o_TGENM_INSPECTOR);
                    }

                    cn.Close();
                    return l_TGENM_INSPECTOR;
                }
            }
        }

        public List<int> prd_inspectores_x_base(int Id_Coordinacion_Tecnica, string XTipo_Actividad, string XActividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inspectores_x_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XTipo_Actividad, VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XActividad, VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("Out_Cur_Inspector_Base", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<int> XID_INSPECTOR_OTRO = new List<int>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR"]);
                        XID_INSPECTOR_OTRO.Add(o_Inspector.ID_INSPECTOR);
                    }

                    cn.Close();
                    return XID_INSPECTOR_OTRO;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_emp_gir_x_lug_avsec_insp(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_emp_gir_x_lug_avsec_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica(string XCOORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_coord_tecnica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)                                                                    
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["RAZON_SOCIAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_list_giro_habi_per_j(int ID_COORDINACION_TECNICA, List<int> ID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_list_giro_habi_per_j", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_PERSONA_JURIDICA.ToArray());
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_list_giro_habi_x_perj(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_list_giro_habi_x_perj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;                    
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_x_insp(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_cord_tec_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_Inspector);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Ano);
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["RAZON_SOCIAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_gir_hab_perj_x_insp(List<int> ID_PERSONA_JURIDICA, int Id_Coordinacion_Tecnica, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_gir_hab_perj_x_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_INSPECTOR);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica_insp(string XCOORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_coord_tecnica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["RAZON_SOCIAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_multiselect_empresa_insp(string XID_PERSONA_JURIDICA)
        {
            List<T_GENM_PERSONA_JURIDICA> T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

            T_GENM_PERSONA_JURIDICA o_Sin_PerJuri = new T_GENM_PERSONA_JURIDICA();

            o_Sin_PerJuri.RAZON_SOCIAL = "SIN EMPRESA";
            o_Sin_PerJuri.XPERSONAJURIDICA = CShrapEncryption.EncryptString("441", VariablesWeb.AuthKey)
                                         + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                          + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                           + "^" + CShrapEncryption.EncryptString("SIN EMPRESA", VariablesWeb.AuthKey);
            

            foreach (var item in XID_PERSONA_JURIDICA.Split(','))
            {
                T_GENM_PERSONA_JURIDICA o_PerJuri = new T_GENM_PERSONA_JURIDICA();
                o_PerJuri.RAZON_SOCIAL = CShrapEncryption.DecryptString(item.Split('^')[3], VariablesWeb.AuthKey);
                o_PerJuri.XPERSONAJURIDICA = item;
                T_Genm_Persona_Juridica.Add(o_PerJuri);
            }
            T_Genm_Persona_Juridica.Add(o_Sin_PerJuri);

            return T_Genm_Persona_Juridica;
        }

        public List<T_GENM_GIRO> prd_sel_list_giro_habi(int Id_Coordinacion_Tecnica, string XID_GIRO, string XHABILITACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_list_giro_habi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;                    
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XHABILITACION;
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_emp_x_baja(string XID_COORDINACION_TECNICA, string XID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_emp_x_baja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_GIRO> prd_select_gir_hab_x_baja(int ID_COORDINACION_TECNICA, string XID_INSPECTOR, List<int> ID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_gir_hab_x_baja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_PERSONA_JURIDICA.ToArray());
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO =   CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                         + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_select_bandeja_insp_baja(string XID_COORDINACION_TECNICA, string XID_INSPECTOR, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_bandeja_insp_baja", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_INSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.DESC_GIRO = dr["DESCRIPCION_GIRO"].ToString();
                        o_Actividad.ID_HABILITACION = DataUtil.ObjectToInt32(dr["ID_HABILITACION"]);
                        o_Actividad.DESC_MES = dr["DES_MES"].ToString();
                        
                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_habi_x_perj(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO, string XID_HABILITACIONES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giro_habi_x_perj", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HABILITACIONES;
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public Dictionary<string, object> prd_aprobar_reprogramacion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_aprobar_reprogramacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_ACT;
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

        public string prd_sel_actividad_reprog( int ID_ACTIVIDAD_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_actividad_reprog", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = ID_ACTIVIDAD_DS;
                    cmd.Parameters.Add("Out_Id_Actividad_DS", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    string aleatorio = CShrapEncryption.EncryptString(cmd.Parameters[1].Value.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cn.Close();
                    return aleatorio;

                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_inter(string XCOORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_cord_tec_inter", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["RAZON_SOCIAL"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["FLG_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_list_gir_hab_pj_int(int ID_COORDINACION_TECNICA, List<int> ID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_list_gir_hab_pj_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_PERSONA_JURIDICA.ToArray());
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }

                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giro_hab_pj_int(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO, string XID_HABILITACIONES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giro_hab_pj_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HABILITACIONES;
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_insp_int(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_insp_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Id_Inspector);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(In_Ano);
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["RAZON_SOCIAL"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["FLG_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giha_pj_ins_int(List<int> ID_PERSONA_JURIDICA, int Id_Coordinacion_Tecnica, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giha_pj_ins_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = String.Join(",", ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_INSPECTOR);
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica_insp_int(string XCOORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_air_ope_cord_tec_inter", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["RAZON_SOCIAL"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                    + "^" + CShrapEncryption.EncryptString(dr["FLG_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }

                    cn.Close();
                    return l_GENM_PERSONA_JURIDICA;
                }
            }
        }

        public List<T_GENM_GIRO> prd_sel_giha_x_pj_int(int Id_Coordinacion_Tecnica, int ID_PERSONA_JURIDICA, string XID_GIRO, string XID_HABILITACIONES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_giha_x_pj_int", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HABILITACIONES;
                    cmd.Parameters.Add("Out_Cur_Giro_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_GIRO o_Giro = new T_GENM_GIRO();
                        o_Giro.ID_GIRO = Convert.ToInt32(dr["ID_GIRO"]);
                        o_Giro.XGIRO = CShrapEncryption.EncryptString(dr["DESCRIPCION_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey)
                                            + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Giro.ID_HABILITACION = Convert.ToInt32(dr["ID_HABILITACION"]);
                        o_Giro.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey);
                        o_Giro.DESCRIPCION = dr["DESCRIPCION_GIRO"].ToString();
                        Giros.Add(o_Giro);

                    }
                    cn.Close();
                    return Giros;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_orden_avsec_pv(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_orden_avsec_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;                    
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;                    
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_CIUDAD;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public Dictionary<string, object> prd_inserta_ord_air_insp_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_ord_air_insp_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[22].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[24].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_insert_insp_no_prog_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_insp_no_prog_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XID_DISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XID_DISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[22].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[24].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actua_insp_no_prog_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actua_insp_no_prog_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XID_DISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XID_DISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[24].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[25].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_rpt_activi_inspec_ds(string XID_PLAN_VIGILANCIA_DS, int ID_MES, string XID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_rpt_activi_inspec_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        //o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                       
                        o_Actividad.title = dr["ABREV_NOMBRE"].ToString() + ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 921 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 922 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 923) ? (
                                (
                                    (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                                    (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" / " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_HELIPUERTO"]).Trim()))
                                    : (" / " + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CIUDAD_AERODROMO"]).Trim())) + " / " + o_Actividad.DESC_TIPO_INSPECCION + " / " + (dr["RAZON_SOCIAL"].ToString())
                                ) : (" / " + o_Actividad.DESC_TIPO_ACTIVIDAD));
                       
                        o_Actividad.RAZON_SOCIAL = (dr["RAZON_SOCIAL"].ToString()) + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" / HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" / AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()))
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD) + " / " + o_Actividad.NOMBRE_COMPLETO;                        
                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        //o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.color = "#337ab7";
                        o_Actividad.data_toogle = "prueba";
                        o_Actividad.FLG_REPROGRAMADO = DataUtil.ObjectToInt32(dr["FLG_REPROGRAMADO"]);
                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }

        public List<T_GEND_ACTIVIDAD_DS> prd_sel_actividad_base_pv_ds(string XID_DIRECCION_COORDINACION, int ID_MES, string XID_ANO, string XGIRO, string XID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, int ID_INSPECTOR, string ID_HABILITACION = "", string ID_AERODROMO = "", string ID_HELIPUERTO = "", string Id_Tipo_Inspeccion_Base = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_actividad_base_pv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XGIRO;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = ID_INSPECTOR;
                    //cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("Out_Cur_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Inspeccion_Base", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Tipo_Inspeccion_Base;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
                        o_Actividad.ID_DIRECCION_COORDINACION = Convert.ToInt32(dr["ID_DIRECCION_COORDINACION"]);
                        o_Actividad.ID_MES = Convert.ToInt32(dr["ID_MES"]);
                        o_Actividad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_Actividad.ID_GIRO = DataUtil.ObjectToInt32(dr["ID_GIRO"]);
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToInt32(dr["ID_PERSONA_JURIDICA"]);
                        o_Actividad.ID_PLAN_VIGI_ANUAL_DS = DataUtil.ObjectToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"]);
                        o_Actividad.ID_PLAN_VIGILANCIA_DS = Convert.ToInt32(dr["ID_PLAN_VIGILANCIA_DS"]);
                        o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_ESTADO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_ESTADO_ACTIVIDAD_DS"]);
                        o_Actividad.ID_TIPO_LUGAR_DS = DataUtil.ObjectToInt32(dr["ID_TIPO_LUGAR_DS"]);
                        o_Actividad.ID_DISTRITO = DataUtil.ObjectToInt32(dr["ID_DISTRITO"]);
                        o_Actividad.ID_TIPO_INSPECCION = DataUtil.ObjectToInt32(dr["ID_TIPO_INSPECCION"]);
                        o_Actividad.ID_LUGAR = DataUtil.ObjectToInt32(dr["ID_LUGAR"]);
                        o_Actividad.FECHA_INICIO = Convert.ToDateTime(dr["FECHA_INICIO"]);
                        o_Actividad.FECHA_FIN = Convert.ToDateTime(dr["FECHA_FIN"]);
                        o_Actividad.FLG_CUMPLIDO = Convert.ToBoolean(DataUtil.ObjectToInt32(dr["FLG_CUMPLIDO"]));

                        o_Actividad.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_Actividad.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_Actividad.DESC_TIPO_INSPECCION = DataUtil.ObjectToString(dr["DESC_TIPO_INSPECCION"]);
                        o_Actividad.DESC_TIPO_ACTIVIDAD = dr["DESC_TIPO_ACTIVIDAD"].ToString();

                        o_Actividad.XID_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(dr["ID_DIRECCION_COORDINACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_INSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Actividad.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_Actividad.id = o_Actividad.ID_ACTIVIDAD_DS;
                        o_Actividad.title = ((o_Actividad.ID_TIPO_ACTIVIDAD_DS != 903 && o_Actividad.ID_TIPO_ACTIVIDAD_DS != 904) ? o_Actividad.RAZON_SOCIAL : o_Actividad.NOMBRE_COMPLETO) + (
                            (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ?
                            (DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim().Equals(string.Empty) ? string.Empty : (" / HELIPUERTO: " + DataUtil.ObjectToStringTryParse(dr["OACI_HELIPUERTO"]).Trim()))
                            : (" / AERODROMO: " + DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim()))
                            + " - " + (o_Actividad.ID_TIPO_INSPECCION > 0 ? o_Actividad.DESC_TIPO_INSPECCION : o_Actividad.DESC_TIPO_ACTIVIDAD);

                        o_Actividad.start = o_Actividad.FECHA_INICIO.Value.ToString("yyyy-MM-dd");
                        o_Actividad.end = o_Actividad.FECHA_FIN.Value.AddDays(1).ToString("yyyy-MM-dd");
                        o_Actividad.color = (o_Actividad.ID_TIPO_INSPECCION == 0 ? "#777" : DataUtil.ObjectToString(dr["COLOR"]));
                        o_Actividad.data_toogle = "prueba";
                        o_Actividad.FLG_REPROGRAMADO = DataUtil.ObjectToInt32(dr["FLG_REPROGRAMADO"]);
                        Actividades.Add(o_Actividad);
                    }

                    cn.Close();
                    return Actividades;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_ord_ope_insp_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_ord_ope_insp_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[22].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[24].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_insert_no_prog_ops_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_no_prog_ops_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XID_DISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XID_DISTRITO, VariablesWeb.AuthKey)));                      
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[22].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[24].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actua_no_prog_ope_base(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_actua_no_prog_ope_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.FECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XID_DISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XID_DISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_Actividad.XID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Inspector_Ops", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_OPS;
                    cmd.Parameters.Add("In_Id_Inspector_Air", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR_AIR;

                    cmd.Parameters.Add("Out_Id_Inspeccion_Base", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Inspec_Base_Detalle", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[19].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[20].Value.ToString().Trim());

                    result.Add("Out_Id_Inspeccion_Base", cmd.Parameters[23].Value.ToString().Trim());
                    result.Add("Out_Id_Inspec_Base_Detalle", cmd.Parameters[24].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[25].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_create_order_insp_avsec(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_create_order_insp_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    //cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_CIUDAD;
                    cmd.Parameters.Add("Out_Id_Actividad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());
                    result.Add("Out_Id_Actividad", cmd.Parameters[23].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_MAE_TIPO_ACTIVIDAD_DS> prd_sel_tip_act_x_cord_avsec(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_sel_tip_act_x_cord_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_ACTIVIDAD_DS> TiposAct = new List<T_MAE_TIPO_ACTIVIDAD_DS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_TipoActividad = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_TipoActividad.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(dr["ID_TIPO_ACTIVIDAD_DS"]);
                        o_TipoActividad.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TipoActividad.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        TiposAct.Add(o_TipoActividad);
                    }

                    cn.Close();
                    return TiposAct;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_orden_insp_air_ops(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_inserta_orden_insp_air_ops", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_MES;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_ACTIVIDAD_DS;
                    //cmd.Parameters.Add("In_Id_Estado_Actividad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Actividad.XID_ESTADO_ACTIVIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_INICIO);
                    cmd.Parameters.Add("In_Fec_Fin", OracleDbType.Date, ParameterDirection.Input).Value = Convert.ToDateTime(o_Actividad.XFECHA_FIN);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Actividad.OBSERVACION).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_LUGAR_DS;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = (String.IsNullOrEmpty(o_Actividad.XDISTRITO) ? "0" : (CShrapEncryption.DecryptString(o_Actividad.XDISTRITO, VariablesWeb.AuthKey)));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_LUGAR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Actividad.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_AERODROMO;
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Actividad.ID_HELIPUERTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[18].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[19].Value.ToString().Trim());

                    return result;
                }
            }
        }


    }
}
