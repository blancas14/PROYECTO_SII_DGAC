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
    public class T_GENM_CONTACTO_PNATURAL_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_Inserta_Contacto_CNatural(T_GENM_CONTACTO_PNATURAL oContactoPNatural)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_Persona_Natural", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.NOMBRES_C;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.APELLIDO_PATERNO_C;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.APELLIDO_MATERNO_C;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CTDOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.NUMERO_DOCUMENTO_C;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.CORREO_C;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.TELEFONO_C;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.DIRECCION_C;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oContactoPNatural.FLG_ESTADO_C).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_REG_C;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_REG_C;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_ACT_C;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_ACT_C;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.TELEFONO_ADICIONAL_C;

                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CNACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.XID_CDISTRITO == null ? "" : CShrapEncryption.DecryptString(oContactoPNatural.XID_CDISTRITO, VariablesWeb.AuthKey); ;

                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(oContactoPNatural.FECHA_NACIMIENTO_C);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        //INSERTA PERSONA NATURAL DEL NEGOCIO DE CERTIFICACIONES
        public Dictionary<string, object> prd_Inserta_Contacto_CNatural_WWSS(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                //using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_inserta_PN_wwss", cn))
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_add_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XCARGO, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.NOMBRES_C;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.APELLIDO_PATERNO_C;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.APELLIDO_MATERNO_C;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CTDOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.NUMERO_DOCUMENTO_C;
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.CORREO_C;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.TELEFONO_C;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.DIRECCION_C;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oContactoPNatural.FLG_ESTADO_C).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_REG_C;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_REG_C;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_ACT_C;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_ACT_C;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.TELEFONO_ADICIONAL_C;

                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CNACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.XID_CDISTRITO == null ? "" : CShrapEncryption.DecryptString(oContactoPNatural.XID_CDISTRITO, VariablesWeb.AuthKey); ;

                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(oContactoPNatural.FECHA_NACIMIENTO_C);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[16].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_add_contacto_auto(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XID_PERSONA_JURIDICA, string XAUTORIZACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_add_contacto_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Autorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XAUTORIZACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.NOMBRES_C);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.APELLIDO_PATERNO_C);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.APELLIDO_MATERNO_C);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CTDOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.NUMERO_DOCUMENTO_C);
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.CORREO_C);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.TELEFONO_C);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.DIRECCION_C);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oContactoPNatural.FLG_ESTADO_C).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_REG_C;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_REG_C;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_ACT_C;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_ACT_C;                    
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.TELEFONO_ADICIONAL_C);
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CNACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.XID_CDISTRITO == null ? "" : CShrapEncryption.DecryptString(oContactoPNatural.XID_CDISTRITO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(oContactoPNatural.FECHA_NACIMIENTO_C);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public T_GENM_CONTACTO_PNATURAL prd_det_contacto_auto(string In_Contacto_Auto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_det_contacto_auto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto_Auto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Contacto_Auto, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONTACTO_PNATURAL obj_Genm_Persona_Natural = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_CONTACTO_PNATURAL();                        
                        obj_Genm_Persona_Natural.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NOMBRES_C = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO_C = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO_C = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);                        
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO_C = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.CORREO_C = dr["CORREO"].ToString().Trim();
                        obj_Genm_Persona_Natural.TELEFONO_C = dr["TELEFONO"].ToString().Trim();
                        obj_Genm_Persona_Natural.DIRECCION_C = dr["DIRECCION"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO_C = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Persona_Natural.TELEFONO_ADICIONAL_C = dr["TELEFONO_ADICIONAL"].ToString().Trim();

                        obj_Genm_Persona_Natural.XID_CGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FECHA_NACIMIENTO_C = dr["FECHA_NACIMIENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_Genm_Persona_Natural.FLG_PERSONAL_AERONAUTICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PERSONAL_AERONAUTICO"].ToString()));
                    }

                    //obj_Genm_Persona_Natural.ListaDireccion 

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }

        public Dictionary<string, object> prd_add_contacto(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_add_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.NOMBRES_C);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.APELLIDO_PATERNO_C);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.APELLIDO_MATERNO_C);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CTDOCUMENTO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.NUMERO_DOCUMENTO_C);
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.CORREO_C);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.TELEFONO_C);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.DIRECCION_C);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oContactoPNatural.FLG_ESTADO_C).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_REG_C;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_REG_C;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_ACT_C;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_ACT_C;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.TELEFONO_ADICIONAL_C);
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CESTADOCIVIL, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CNACIONALIDAD, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.XID_CDISTRITO == null ? "" : CShrapEncryption.DecryptString(oContactoPNatural.XID_CDISTRITO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(oContactoPNatural.FECHA_NACIMIENTO_C);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

        public T_GENM_CONTACTO_PNATURAL prd_det_contacto(string In_Contacto)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_det_contacto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contacto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Contacto, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_CONTACTO_PNATURAL obj_Genm_Persona_Natural = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Persona_Natural = new T_GENM_CONTACTO_PNATURAL();
                        obj_Genm_Persona_Natural.XID_PERSONA_NATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NOMBRES_C = dr["NOMBRES"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_PATERNO_C = dr["APELLIDO_PATERNO"].ToString().Trim();
                        obj_Genm_Persona_Natural.APELLIDO_MATERNO_C = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]).Trim();
                        obj_Genm_Persona_Natural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.NUMERO_DOCUMENTO_C = dr["NUMERO_DOCUMENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.CORREO_C = dr["CORREO"].ToString().Trim();
                        obj_Genm_Persona_Natural.TELEFONO_C = dr["TELEFONO"].ToString().Trim();
                        obj_Genm_Persona_Natural.DIRECCION_C = dr["DIRECCION"].ToString().Trim();
                        obj_Genm_Persona_Natural.FLG_ESTADO_C = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        obj_Genm_Persona_Natural.TELEFONO_ADICIONAL_C = dr["TELEFONO_ADICIONAL"].ToString().Trim();

                        obj_Genm_Persona_Natural.XID_CGENERO = CShrapEncryption.EncryptString(dr["ID_TIPO_GENERO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CESTADOCIVIL = CShrapEncryption.EncryptString(dr["ID_TIPO_ESTADO_CIVIL"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(dr["ID_NACIONALIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CDEPARTAMENTO = CShrapEncryption.EncryptString(dr["ID_DEPARTAMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CPROVINCIA = CShrapEncryption.EncryptString(dr["ID_PROVINCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.XID_CDISTRITO = CShrapEncryption.EncryptString(dr["UBIGEO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Persona_Natural.FECHA_NACIMIENTO_C = dr["FECHA_NACIMIENTO"].ToString().Trim();
                        obj_Genm_Persona_Natural.XCARGO = CShrapEncryption.EncryptString(dr["ID_CARGO"].ToString().Trim(), VariablesWeb.AuthKey);

                        obj_Genm_Persona_Natural.FLG_PERSONAL_AERONAUTICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PERSONAL_AERONAUTICO"].ToString()));

                    }

                    //obj_Genm_Persona_Natural.ListaDireccion 

                    cn.Close();
                    return obj_Genm_Persona_Natural;
                }
            }
        }
        public Dictionary<string, object> prd_add_contacto_pa(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL.prd_add_contacto_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_PersonaJuridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XCARGO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.NOMBRES_C);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.APELLIDO_PATERNO_C);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.APELLIDO_MATERNO_C);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CTDOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.NUMERO_DOCUMENTO_C);
                    cmd.Parameters.Add("In_correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.CORREO_C);
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.TELEFONO_C);
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.DIRECCION_C);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oContactoPNatural.FLG_ESTADO_C).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_REG_C;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_REG_C;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = oContactoPNatural.ID_USUARIO_ACT_C;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = oContactoPNatural.FEC_ACT_C;
                    cmd.Parameters.Add("In_Telefono_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oContactoPNatural.TELEFONO_ADICIONAL_C);
                    cmd.Parameters.Add("In_Id_Tipo_Genero", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CGENERO, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Tipo_Estado_Civil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CESTADOCIVIL, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CPAIS, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Id_Nacionalidad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oContactoPNatural.XID_CNACIONALIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ubigeo", OracleDbType.Varchar2, ParameterDirection.Input).Value = oContactoPNatural.XID_CDISTRITO == null ? "" : CShrapEncryption.DecryptString(oContactoPNatural.XID_CDISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fec_Nacimiento", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(oContactoPNatural.FECHA_NACIMIENTO_C).Date;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());

                    cn.Close();
                    return result;
                }
            }
        }

    }
}
