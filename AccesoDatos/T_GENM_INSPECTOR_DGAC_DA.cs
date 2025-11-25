using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Newtonsoft.Json;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_INSPECTOR_DGAC_DA : BaseConexion
    {
        public List<T_GENM_INSPECTOR_DGAC> prd_Search_Inspector_DGAC(T_GENM_INSPECTOR_DGAC p_Genm_Inspector_DGAC, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_SEARCH_INSPECTOR_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Inspector_DGAC.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Inspector_DGAC.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Inspector_DGAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_INSPECTOR_DGAC> l_Genm_Inspector_DGAC = new List<T_GENM_INSPECTOR_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC = new T_GENM_INSPECTOR_DGAC();
                        o_Genm_Inspector_DGAC.ID_INSPECTOR_DGAC = DataUtil.ObjectToInt32(dr["ID_INSPECTOR_DGAC"]);
                        o_Genm_Inspector_DGAC.XID_INSPECTOR_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_DGAC"]), VariablesWeb.AuthKey);
                        o_Genm_Inspector_DGAC.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Inspector_DGAC.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Inspector_DGAC.DESC_COORDINACION_TECNICA = DataUtil.ObjectToString(dr["DESC_COORDINACION_TECNICA"]);
                        o_Genm_Inspector_DGAC.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Inspector_DGAC.NUMERO_RESOLUCION = DataUtil.ObjectToString(dr["NUMERO_RESOLUCION"]);
                        o_Genm_Inspector_DGAC.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Inspector_DGAC.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Genm_Inspector_DGAC.Add(o_Genm_Inspector_DGAC);
                    }

                    cn.Close();

                    return l_Genm_Inspector_DGAC;
                }
            }
        }

        public T_GENM_INSPECTOR_DGAC prd_Get_Inspector_DGAC(string XID_INSPECTOR_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_GET_INSPECTOR_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_INSPECTOR_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspector_DGAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector_Card", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC = null;
                    T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                        o_Gend_Inspector_Card.XID_INSPECTOR_CARD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_CARD"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.XID_INSPECTOR_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_DGAC"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Gend_Inspector_Card.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Gend_Inspector_Card.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Gend_Inspector_Card.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Inspector_Card.TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["TIPO_DOCUMENTO"]);
                        o_Gend_Inspector_Card.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Inspector_Card.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        o_Gend_Inspector_Card.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        o_Gend_Inspector_Card.NUMERO_RESOLUCION = DataUtil.ObjectToString(dr["NUMERO_RESOLUCION"]);
                        o_Gend_Inspector_Card.XFECHA_EMISION = DataUtil.ObjectToString(dr["FECHA_EMISION"]);
                        o_Gend_Inspector_Card.XFECHA_VIGENCIA = DataUtil.ObjectToString(dr["FECHA_VIGENCIA"]);
                        o_Gend_Inspector_Card.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Gend_Inspector_Card.DIRECTOR = DataUtil.ObjectToString(dr["DIRECTOR"]);
                        o_Gend_Inspector_Card.CARGO_DIRECTOR = DataUtil.ObjectToString(dr["CARGO_DIRECTOR"]);
                        o_Gend_Inspector_Card.URL_FIRMA_DIRECTOR = DataUtil.ObjectToString(dr["URL_FIRMA_DIRECTOR"]);
                        o_Gend_Inspector_Card.URL_IMAGEN_QR = DataUtil.ObjectToString(dr["URL_IMAGEN_QR"]);
                        o_Gend_Inspector_Card.COD_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["COD_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.XCOD_INSPECTOR_CARD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["COD_INSPECTOR_CARD"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Gend_Inspector_Card.DESC_TRAMITE_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_TRAMITE_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.ID_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["ID_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Inspector_DGAC = new T_GENM_INSPECTOR_DGAC();
                        o_Genm_Inspector_DGAC.XID_INSPECTOR_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_DGAC"]), VariablesWeb.AuthKey);
                        o_Genm_Inspector_DGAC.XID_TRABAJADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRABAJADOR"]), VariablesWeb.AuthKey);
                        o_Genm_Inspector_DGAC.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL"]), VariablesWeb.AuthKey);
                        o_Genm_Inspector_DGAC.XID_DIRECCION_MTC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIRECCION_MTC"]), VariablesWeb.AuthKey);
                        o_Genm_Inspector_DGAC.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_Genm_Inspector_DGAC.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Inspector_DGAC.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Inspector_DGAC.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Inspector_DGAC.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Inspector_DGAC.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Inspector_DGAC.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Inspector_DGAC.DESC_COORDINACION_TECNICA = DataUtil.ObjectToString(dr["DESC_COORDINACION_TECNICA"]);
                        o_Genm_Inspector_DGAC.DESC_DIRECCION_MTC = DataUtil.ObjectToString(dr["DESC_DIRECCION_MTC"]);
                        o_Genm_Inspector_DGAC.NUMERO_RESOLUCION = DataUtil.ObjectToString(dr["NUMERO_RESOLUCION"]);
                        o_Genm_Inspector_DGAC.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Genm_Inspector_DGAC.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Inspector_DGAC.Object_Inspector_Card = o_Gend_Inspector_Card;
                    }

                    cn.Close();

                    return o_Genm_Inspector_DGAC;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Inspector_Card(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_INSERT_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspector_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Inspector_Card.XID_INSPECTOR_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.NOMBRES;
                    cmd.Parameters.Add("In_Tipo_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Direccion_MTC", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.DIRECCION_MTC;
                    cmd.Parameters.Add("In_Numero_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.NUMERO_RESOLUCION;
                    cmd.Parameters.Add("In_Fecha_Emision", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.XFECHA_EMISION;
                    cmd.Parameters.Add("In_Fecha_Vigencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.XFECHA_VIGENCIA;
                    cmd.Parameters.Add("In_Url_Fotografia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.URL_FOTOGRAFIA;
                    cmd.Parameters.Add("In_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.DIRECTOR;
                    cmd.Parameters.Add("In_Cargo_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.CARGO_DIRECTOR;
                    cmd.Parameters.Add("In_DNI_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.DNI_DIRECTOR;
                    cmd.Parameters.Add("In_Url_Firma_Director", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.URL_FIRMA_DIRECTOR;
                    cmd.Parameters.Add("In_CPO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.CPO;
                    cmd.Parameters.Add("In_Cargo_CPO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.CARGO_CPO;
                    cmd.Parameters.Add("In_DNI_CPO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.DNI_CPO;
                    cmd.Parameters.Add("In_Url_Firma_CPO", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.URL_FIRMA_CPO;
                    cmd.Parameters.Add("In_Url_Imagen_QR", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Inspector_Card.URL_IMAGEN_QR;
                    cmd.Parameters.Add("In_Cod_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Inspector_Card.COD_INSPECTOR_CARD;
                    cmd.Parameters.Add("In_Id_Tramite_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Inspector_Card.ID_TRAMITE_INSPECTOR_CARD;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Inspector_Card.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Inspector_Card.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public T_GEND_INSPECTOR_CARD prd_Get_Inspector_Card_X_Codigo(string XCOD_INSPECTOR_CARD)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_GET_INSPECTOR_CARD_X_CODE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cod_Inspector_Card", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XCOD_INSPECTOR_CARD, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("Out_Cur_Inspector_Card", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                        o_Gend_Inspector_Card.ID_INSPECTOR_DGAC = DataUtil.ObjectToInt(dr["ID_INSPECTOR_DGAC"]);
                        o_Gend_Inspector_Card.XID_INSPECTOR_CARD = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_CARD"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.XID_INSPECTOR_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_DGAC"]), VariablesWeb.AuthKey);
                        o_Gend_Inspector_Card.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Gend_Inspector_Card.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Gend_Inspector_Card.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Gend_Inspector_Card.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Gend_Inspector_Card.TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["TIPO_DOCUMENTO"]);
                        o_Gend_Inspector_Card.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Gend_Inspector_Card.COORDINACION_TECNICA = DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]);
                        o_Gend_Inspector_Card.DIRECCION_MTC = DataUtil.ObjectToString(dr["DIRECCION_MTC"]);
                        o_Gend_Inspector_Card.NUMERO_RESOLUCION = DataUtil.ObjectToString(dr["NUMERO_RESOLUCION"]);
                        o_Gend_Inspector_Card.XFECHA_EMISION = DataUtil.ObjectToString(dr["FECHA_EMISION"]);
                        o_Gend_Inspector_Card.XFECHA_VIGENCIA = DataUtil.ObjectToString(dr["FECHA_VIGENCIA"]);
                        o_Gend_Inspector_Card.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Gend_Inspector_Card.DIRECTOR = DataUtil.ObjectToString(dr["DIRECTOR"]);
                        o_Gend_Inspector_Card.CARGO_DIRECTOR = DataUtil.ObjectToString(dr["CARGO_DIRECTOR"]);
                        o_Gend_Inspector_Card.URL_FIRMA_DIRECTOR = DataUtil.ObjectToString(dr["URL_FIRMA_DIRECTOR"]);
                        o_Gend_Inspector_Card.URL_IMAGEN_QR = DataUtil.ObjectToString(dr["URL_IMAGEN_QR"]);
                        o_Gend_Inspector_Card.COD_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["COD_INSPECTOR_CARD"]);
                        //o_Gend_Inspector_Card.ID_TRAMITE_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["ID_TRAMITE_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_TRAMITE_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_TRAMITE_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.ID_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToInt(dr["ID_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.DESC_ESTADO_INSPECTOR_CARD = DataUtil.ObjectToString(dr["DESC_ESTADO_INSPECTOR_CARD"]);
                        o_Gend_Inspector_Card.FLG_VIGENTE = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_VIGENTE"]));
                        o_Gend_Inspector_Card.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Inspector_Card;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Inspector_DGAC(T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_INSERT_INSPECTOR_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_DIRECCION_MTC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspector_DGAC.NUMERO_RESOLUCION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspector_DGAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspector_DGAC.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Inspector_DGAC(T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_UPDATE_INSPECTOR_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspector_DGAC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_INSPECTOR_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_PERSONA_NATURAL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_MTC", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_DIRECCION_MTC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Resolucion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Inspector_DGAC.NUMERO_RESOLUCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Inspector_DGAC.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Inspector_DGAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Inspector_DGAC.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));

                    return result;
                }
            }
        }

        #region EXTRAS
        public int prd_Get_Cod_Inspector_Card()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_GET_COD_INSPECTOR_CARD", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cod_Inspector_Card", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    return DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[0].Value));
                }
            }
        }

        public T_GENM_FIRMA_LIC prd_Get_Firma_DG()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_GET_FIRMA_DG", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Firma_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_FIRMA_LIC o_Genm_Firma_Lic = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Firma_Lic = new T_GENM_FIRMA_LIC();
                        o_Genm_Firma_Lic.ID_FIRMA_LIC = DataUtil.ObjectToInt(dr["ID_FIRMA_LIC"]);
                        o_Genm_Firma_Lic.PERSONA_NATURAL = DataUtil.ObjectToString(dr["NOMBRE_DIRECTOR"]);
                        o_Genm_Firma_Lic.URL_FIRMA = DataUtil.ObjectToString(dr["URL_FIRMA_DIRECTOR"]);
                        o_Genm_Firma_Lic.CARGO = DataUtil.ObjectToString(dr["DESC_CARGO"]);
                        o_Genm_Firma_Lic.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Firma_Lic;
                }
            }
        }

        public T_GENM_FIRMA_LIC prd_Get_Firma_CPO()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_GET_FIRMA_CPO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Firma_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_FIRMA_LIC o_Genm_Firma_Lic = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Firma_Lic = new T_GENM_FIRMA_LIC();
                        o_Genm_Firma_Lic.ID_FIRMA_LIC = DataUtil.ObjectToInt(dr["ID_FIRMA_LIC"]);
                        o_Genm_Firma_Lic.PERSONA_NATURAL = DataUtil.ObjectToString(dr["NOMBRE_DIRECTOR"]);
                        o_Genm_Firma_Lic.URL_FIRMA = DataUtil.ObjectToString(dr["URL_FIRMA_DIRECTOR"]);
                        o_Genm_Firma_Lic.CARGO = DataUtil.ObjectToString(dr["DESC_CARGO"]);
                        o_Genm_Firma_Lic.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Firma_Lic;
                }
            }
        }
        #endregion
    }
}
