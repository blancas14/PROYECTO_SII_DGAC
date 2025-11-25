using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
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
    public class T_GENM_USUARIO_PVE_DA : BaseConexion
    {
        public List<T_GENM_PERSONA_NATURAL_PVE> prd_Search_Persona_Natural_Pve(T_GENM_PERSONA_NATURAL_PVE p_Genm_Persona_Natural_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_SEARCH_PERSONA_NAT_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Persona_Natural_Pve.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Persona_Natural_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Persona_Natural_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_NATURAL_PVE> l_Genm_Persona_Natural_Pve = new List<T_GENM_PERSONA_NATURAL_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve = new T_GENM_PERSONA_NATURAL_PVE();
                        o_Genm_Persona_Natural_Pve.XID_PERSONA_NATURAL_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_DOCUMENTO"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_PAIS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PAIS"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Persona_Natural_Pve.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Persona_Natural_Pve.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Persona_Natural_Pve.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Persona_Natural_Pve.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Persona_Natural_Pve.FECHA_NACIMIENTO = DataUtil.ObjectToString(dr["FECHA_NACIMIENTO"]);
                        o_Genm_Persona_Natural_Pve.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_Genm_Persona_Natural_Pve.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Genm_Persona_Natural_Pve.USERNAME = DataUtil.ObjectToString(dr["USERNAME"]);
                        o_Genm_Persona_Natural_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Persona_Natural_Pve.DESC_PAIS = DataUtil.ObjectToString(dr["DESC_PAIS"]);
                        o_Genm_Persona_Natural_Pve.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Persona_Natural_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Persona_Natural_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
                        l_Genm_Persona_Natural_Pve.Add(o_Genm_Persona_Natural_Pve);
                    }

                    cn.Close();

                    return l_Genm_Persona_Natural_Pve;
                }
            }
        }

        public T_GENM_PERSONA_NATURAL_PVE prd_Get_Persona_Natural_Pve(string XID_PERSONA_NATURAL_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_GET_PERSONA_NAT_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_PERSONA_NATURAL_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Persona_Natural_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Persona_Natural_Pve = new T_GENM_PERSONA_NATURAL_PVE();
                        o_Genm_Persona_Natural_Pve.XID_PERSONA_NATURAL_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_NATURAL_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_DOCUMENTO"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_PAIS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PAIS"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Persona_Natural_Pve.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Persona_Natural_Pve.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Persona_Natural_Pve.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Persona_Natural_Pve.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Persona_Natural_Pve.FECHA_NACIMIENTO = DataUtil.ObjectToString(dr["FECHA_NACIMIENTO"]);
                        o_Genm_Persona_Natural_Pve.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_Genm_Persona_Natural_Pve.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA = DataUtil.ObjectToString(dr["URL_FOTOGRAFIA"]);
                        o_Genm_Persona_Natural_Pve.FLG_FOTOGRAFIA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_FOTOGRAFIA"])); 
                        o_Genm_Persona_Natural_Pve.USERNAME = DataUtil.ObjectToString(dr["USERNAME"]);
                        o_Genm_Persona_Natural_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Persona_Natural_Pve.DESC_PAIS = DataUtil.ObjectToString(dr["DESC_PAIS"]);
                        o_Genm_Persona_Natural_Pve.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Persona_Natural_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Persona_Natural_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Persona_Natural_Pve(T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_INSERT_PERSONA_NAT_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_Natural_Pve.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Persona_Natural_Pve.XID_PAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Persona_Natural_Pve.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = EncriptacionHelper.Encrypt(o_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.APELLIDO_MATERNO);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.NOMBRES);
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_Natural_Pve.CORREO).ToLower();
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.FECHA_NACIMIENTO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_Natural_Pve.DIRECCION).ToUpper();
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.TELEFONO;
                    cmd.Parameters.Add("In_Url_Fotografia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Persona_Natural_Pve(T_GENM_PERSONA_NATURAL_PVE o_Genm_Persona_Natural_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_UPDATE_PERSONA_NAT_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Persona_Natural_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_Natural_Pve.XID_PERSONA_NATURAL_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Persona_Natural_Pve.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Persona_Natural_Pve.XID_PAIS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Persona_Natural_Pve.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.APELLIDO_MATERNO);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Persona_Natural_Pve.NOMBRES);
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_Natural_Pve.CORREO).ToLower();
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.FECHA_NACIMIENTO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Persona_Natural_Pve.DIRECCION).ToUpper();
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.TELEFONO;
                    cmd.Parameters.Add("In_Url_Fotografia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.URL_FOTOGRAFIA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Persona_Natural_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Persona_Natural_Pve.FEC_ACT;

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

        public List<T_GENM_USUARIO_PVE> prd_Select_Usuario_Pve(string NOMBRE_COMPLETO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_SELECT_USUARIO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO;
                    cmd.Parameters.Add("Out_Cur_Usuario_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO_PVE> l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO_PVE o_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE();
                        o_Genm_Usuario_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Usuario_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Usuario_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Usuario_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        l_Genm_Usuario_Pve.Add(o_Genm_Usuario_Pve);
                    }

                    cn.Close();

                    return l_Genm_Usuario_Pve;
                }
            }
        }

        public T_GENM_USUARIO_PVE prd_Get_Or_New_Usuario_Pve(T_GENM_PERSONA_NATURAL_PVE p_Genm_Persona_Natural_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_GET_OR_NEW_USUARIO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Documento_Tupa", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Persona_Natural_Pve.ID_DOCUMENTO_TUPA;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(p_Genm_Persona_Natural_Pve.NUMERO_DOCUMENTO);
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(p_Genm_Persona_Natural_Pve.APELLIDO_PATERNO);
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(p_Genm_Persona_Natural_Pve.APELLIDO_MATERNO);
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(p_Genm_Persona_Natural_Pve.NOMBRES);
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Persona_Natural_Pve.CORREO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = EncriptacionHelper.Encrypt(EncriptacionHelper.GenerateClave());
                    cmd.Parameters.Add("Out_Cur_Usuario_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_USUARIO_PVE o_Genm_Usuario_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE();
                        o_Genm_Usuario_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Usuario_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                    }

                    cn.Close();

                    return o_Genm_Usuario_Pve;
                }
            }
        }
    }
}









