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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_ASIGNA_SLOT_DA : BaseConexion
    {
        public List<T_GENM_ASIGNA_SLOT> prd_pag_asigna_slot(int Id_Temporada_Slot, int Id_Aerolinea, int Id_Aeropuerto, int Id_Tipo_Operacion, string Flight, string Aircraft, int Id_Etiqueta_Slot, string str_fec_ini, string str_fec_fin, string str_fec_ini_LT, string str_fec_fin_LT, bool usarFechaLT, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_pag_asigna_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Temporada_Slot);
                    cmd.Parameters.Add("In_Id_Aerolinea", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Aerolinea);
                    cmd.Parameters.Add("In_Id_Aeropuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Aeropuerto);
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Operacion);
                    cmd.Parameters.Add("In_Flight", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flight).ToUpper();
                    cmd.Parameters.Add("In_Aircraft", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Aircraft).ToUpper();
                    cmd.Parameters.Add("In_Id_Etiqueta_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Etiqueta_Slot);
                    cmd.Parameters.Add("In_Date_Utc_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_ini) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Date_Utc_Fin", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_fin) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Date_Lt_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_ini_LT) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_ini_LT.Trim()).Date;
                    cmd.Parameters.Add("In_Date_Lt_Fin", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_fin_LT) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_fin_LT.Trim()).Date;
                    cmd.Parameters.Add("In_Flg_Fecha", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt16(usarFechaLT).ToString();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ASIGNA_SLOT> Notam = new List<T_GENM_ASIGNA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ASIGNA_SLOT o_Slot = new T_GENM_ASIGNA_SLOT();
                        o_Slot.XID_ASIGNA_SLOT = CShrapEncryption.EncryptString(dr["ID_ASIGNA_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Slot.FLIGHT = DataUtil.ObjectToStringTryParse(dr["FLIGHT"]);
                        o_Slot.AIRPORT = DataUtil.ObjectToStringTryParse(dr["AIRPORT"]);
                        o_Slot.SEASON = DataUtil.ObjectToStringTryParse(dr["SEASON"]);
                        o_Slot.AD = DataUtil.ObjectToStringTryParse(dr["AD"]);
                        o_Slot.SEATS = DataUtil.ObjectToStringTryParse(dr["SEATS"]);
                        o_Slot.AIRCRAFT = DataUtil.ObjectToStringTryParse(dr["AIRCRAFT"]);
                        o_Slot.OD = DataUtil.ObjectToStringTryParse(dr["OD"]);
                        o_Slot.VIA = DataUtil.ObjectToStringTryParse(dr["VIA"]);
                        o_Slot.S_FECHA_UTC = DataUtil.ObjectToStringTryParse(dr["S_DATE_UTC"]);
                        o_Slot.S_TIME_UTC = DataUtil.ObjectToStringTryParse(dr["S_TIME_UTC"]);
                        o_Slot.R_TIME_UTC = DataUtil.ObjectToStringTryParse(dr["R_TIME_UTC"]);
                        o_Slot.S_FECHA_LT = DataUtil.ObjectToStringTryParse(dr["S_DATE_LT"]);
                        o_Slot.S_TIME_LT = DataUtil.ObjectToStringTryParse(dr["S_TIME_LT"]);
                        o_Slot.R_TIME_LT = DataUtil.ObjectToStringTryParse(dr["R_TIME_LT"]);
                        o_Slot.RSN = DataUtil.ObjectToStringTryParse(dr["RSN"]);
                        o_Slot.SERV = DataUtil.ObjectToStringTryParse(dr["SERV"]);
                        o_Slot.TERMINAL = DataUtil.ObjectToStringTryParse(dr["TERMINAL"]);
                        o_Slot.DESC_ETIQUETA = DataUtil.ObjectToStringTryParse(dr["DESC_ETIQUETA"]);
                        o_Slot.CODIGO_OACI = DataUtil.ObjectToStringTryParse(dr["CODIGO_OACI"]);
                        o_Slot.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_Slot.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        o_Slot.ID_ETIQUETA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_ETIQUETA_SLOT"]);
                        o_Slot.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        Notam.Add(o_Slot);
                    }

                    cn.Close();
                    return Notam;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_slot(T_GENM_ASIGNA_SLOT o_Slot, XElement xFechasHoras, XElement xDatosSlot)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_inserta_slot", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Etiqueta_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = o_Slot.ID_ETIQUETA_SLOT;
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = o_Slot.ID_TEMPORADA_SLOT;
                    cmd.Parameters.Add("In_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Slot.ARCHIVO;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Slot.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Slot.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Slot.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Slot.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Fecha_Hora_Slot", OracleDbType.XmlType, ParameterDirection.Input).Value = xFechasHoras.ToString();
                    cmd.Parameters.Add("In_Xml_Datos_Slot", OracleDbType.XmlType, ParameterDirection.Input).Value = xDatosSlot.ToString();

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

        public List<T_GENM_ASIGNA_SLOT> prd_rpt_asigna_slot(int Id_Temporada_Slot, int Id_Aerolinea, int Id_Aeropuerto, int Id_Tipo_Operacion, string Flight, string Aircraft, int Id_Etiqueta_Slot, string str_fec_ini, string str_fec_fin, string str_fec_ini_LT, string str_fec_fin_LT, bool usarFechaLT)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_rpt_asigna_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Temporada_Slot);
                    cmd.Parameters.Add("In_Id_Aerolinea", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Aerolinea);
                    cmd.Parameters.Add("In_Id_Aeropuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Aeropuerto);
                    cmd.Parameters.Add("In_Id_Tipo_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Tipo_Operacion);
                    cmd.Parameters.Add("In_Flight", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Flight).ToUpper();
                    cmd.Parameters.Add("In_Aircraft", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(Aircraft).ToUpper();
                    cmd.Parameters.Add("In_Id_Etiqueta_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Etiqueta_Slot);
                    cmd.Parameters.Add("In_Date_Utc_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_ini) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_ini.Trim()).Date;
                    cmd.Parameters.Add("In_Date_Utc_Fin", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_fin) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_fin.Trim()).Date;
                    cmd.Parameters.Add("In_Date_Lt_Inicio", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_ini_LT) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_ini_LT.Trim()).Date;
                    cmd.Parameters.Add("In_Date_Lt_Fin", OracleDbType.Date, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(str_fec_fin_LT) ? (object)DBNull.Value : Convert.ToDateTime(str_fec_fin_LT.Trim()).Date;
                    cmd.Parameters.Add("In_Flg_Fecha", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt16(usarFechaLT).ToString();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_ASIGNA_SLOT> Notam = new List<T_GENM_ASIGNA_SLOT>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_ASIGNA_SLOT o_Slot = new T_GENM_ASIGNA_SLOT();
                        o_Slot.XID_ASIGNA_SLOT = CShrapEncryption.EncryptString(dr["ID_ASIGNA_SLOT"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Slot.FLIGHT = DataUtil.ObjectToStringTryParse(dr["FLIGHT"]);
                        o_Slot.AIRPORT = DataUtil.ObjectToStringTryParse(dr["AIRPORT"]);
                        o_Slot.SEASON = DataUtil.ObjectToStringTryParse(dr["SEASON"]);
                        o_Slot.AD = DataUtil.ObjectToStringTryParse(dr["AD"]);
                        o_Slot.SEATS = DataUtil.ObjectToStringTryParse(dr["SEATS"]);
                        o_Slot.AIRCRAFT = DataUtil.ObjectToStringTryParse(dr["AIRCRAFT"]);
                        o_Slot.OD = DataUtil.ObjectToStringTryParse(dr["OD"]);
                        o_Slot.VIA = DataUtil.ObjectToStringTryParse(dr["VIA"]);
                        o_Slot.S_FECHA_UTC = DataUtil.ObjectToStringTryParse(dr["S_DATE_UTC"]);
                        o_Slot.S_TIME_UTC = DataUtil.ObjectToStringTryParse(dr["S_TIME_UTC"]);
                        o_Slot.R_TIME_UTC = DataUtil.ObjectToStringTryParse(dr["R_TIME_UTC"]);
                        o_Slot.S_FECHA_LT = DataUtil.ObjectToStringTryParse(dr["S_DATE_LT"]);
                        o_Slot.S_TIME_LT = DataUtil.ObjectToStringTryParse(dr["S_TIME_LT"]);
                        o_Slot.R_TIME_LT = DataUtil.ObjectToStringTryParse(dr["R_TIME_LT"]);
                        o_Slot.RSN = DataUtil.ObjectToStringTryParse(dr["RSN"]);
                        o_Slot.SERV = DataUtil.ObjectToStringTryParse(dr["SERV"]);
                        o_Slot.TERMINAL = DataUtil.ObjectToStringTryParse(dr["TERMINAL"]);
                        o_Slot.DESC_ETIQUETA = DataUtil.ObjectToStringTryParse(dr["DESC_ETIQUETA"]);
                        o_Slot.CODIGO_OACI = DataUtil.ObjectToStringTryParse(dr["CODIGO_OACI"]);
                        o_Slot.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_Slot.FECHA_REGISTRO = DataUtil.ObjectToStringTryParse(dr["FECHA_REGISTRO"]);
                        o_Slot.ID_ETIQUETA_SLOT = DataUtil.ObjectToIntTryParse(dr["ID_ETIQUETA_SLOT"]);
                        Notam.Add(o_Slot);
                    }

                    cn.Close();
                    return Notam;
                }
            }
        }
        public T_GENM_ASIGNA_SLOT prd_get_psa_season_asig_slot(int Id_Temporada_Slot)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PORTAL.prd_get_psa_season_asig_slot", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Fecha_Inicio_Temp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Fecha_Fin_Temp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Fecha_Min_LT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Fecha_Max_LT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Temporada_Slot", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Temporada_Slot);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_ASIGNA_SLOT o_Datos = new T_GENM_ASIGNA_SLOT();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }
                    o_Datos.l_T_Genm_Persona_Juridica = l_GENM_PERSONA_JURIDICA;
                    o_Datos.S_FECHA_INICIO_UTC = cmd.Parameters[0].Value.ToString().Trim();
                    o_Datos.S_FECHA_FIN_UTC = cmd.Parameters[1].Value.ToString().Trim();
                    o_Datos.S_FECHA_INICIO_LT = cmd.Parameters[2].Value.ToString().Trim();
                    o_Datos.S_FECHA_FIN_LT = cmd.Parameters[3].Value.ToString().Trim();

                    cn.Close();
                    return o_Datos;
                }
            }
        }

    }
}
