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
using System.Configuration;

namespace AccesoDatos
{
    public class T_GENM_REGISTRO_RPAS_DA : BaseConexion
    {
        public List<T_GENM_REGISTRO_RPAS> prd_Search_Registro_Rpas(T_GENM_REGISTRO_RPAS p_Genm_Registro_Rpas, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SEARCH_REGISTRO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_P_Solicitud", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Registro_Rpas.P_SOLICITUD;
                    cmd.Parameters.Add("In_Id_Tipo_Persona", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Genm_Registro_Rpas.ID_TIPO_PERSONA);
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Registro_Rpas.XNOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Fecha_Emision_Desde", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Registro_Rpas.XFECHA_EMISION_DESDE;
                    cmd.Parameters.Add("In_Fecha_Emision_Hasta", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Registro_Rpas.XFECHA_EMISION_HASTA;
                    cmd.Parameters.Add("In_Flg_Historico", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Registro_Rpas.FLG_HISTORICO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Registro_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_REGISTRO_RPAS> l_Genm_Registro_Rpas = new List<T_GENM_REGISTRO_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS();
                        o_Genm_Registro_Rpas.XID_REGISTRO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_REGISTRO_RPAS"]), VariablesWeb.AuthKey);
                        o_Genm_Registro_Rpas.NUMERO_REGISTRO = DataUtil.ObjectToString(dr["NUMERO_REGISTRO"]);
                        o_Genm_Registro_Rpas.ID_TIPO_PERSONA = DataUtil.ObjectToInt(dr["ID_TIPO_PERSONA"]);
                        o_Genm_Registro_Rpas.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.RUC = DataUtil.ObjectToString(dr["RUC"]);
                        o_Genm_Registro_Rpas.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Registro_Rpas.DIRECCION_EMPRESA = DataUtil.ObjectToString(dr["DIRECCION_EMPRESA"]);
                        o_Genm_Registro_Rpas.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Registro_Rpas.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Registro_Rpas.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Registro_Rpas.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_Genm_Registro_Rpas.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        o_Genm_Registro_Rpas.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Registro_Rpas.DESC_TIPO_PERSONA = DataUtil.ObjectToString(dr["DESC_TIPO_PERSONA"]);
                        o_Genm_Registro_Rpas.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.P_SOLICITUD = DataUtil.ObjectToString(dr["P_SOLICITUD"]);
                        o_Genm_Registro_Rpas.XFECHA_SOLICITUD = DataUtil.ObjectToString(dr["FECHA_SOLICITUD"]);
                        o_Genm_Registro_Rpas.XFECHA_EMISION = DataUtil.ObjectToString(dr["FECHA_EMISION"]);
                        o_Genm_Registro_Rpas.FLG_ENTREGADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENTREGADO"]));
                        o_Genm_Registro_Rpas.FLG_HISTORICO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_HISTORICO"]));
                        o_Genm_Registro_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Registro_Rpas.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[9].Value));
                        l_Genm_Registro_Rpas.Add(o_Genm_Registro_Rpas);
                    }

                    cn.Close();

                    return l_Genm_Registro_Rpas;
                }
            }
        }

        public T_GENM_REGISTRO_RPAS prd_Get_Registro_Rpas(string XID_REGISTRO_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_GET_REGISTRO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Registro_Rpas", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_REGISTRO_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Registro_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_REGISTRO_RPAS o_Genm_Registro_Rpas = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS();
                        o_Genm_Registro_Rpas.XID_REGISTRO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_REGISTRO_RPAS"]), VariablesWeb.AuthKey);
                        o_Genm_Registro_Rpas.XID_PROPIETARIO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PROPIETARIO_RPAS"]), VariablesWeb.AuthKey);
                        o_Genm_Registro_Rpas.XID_AERONAVE_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_AERONAVE_RPAS"]), VariablesWeb.AuthKey);
                        o_Genm_Registro_Rpas.NUMERO_REGISTRO = DataUtil.ObjectToString(dr["NUMERO_REGISTRO"]);
                        o_Genm_Registro_Rpas.XFECHA_SOLICITUD = DataUtil.ObjectToString(dr["FECHA_SOLICITUD"]);
                        o_Genm_Registro_Rpas.XFECHA_EMISION = DataUtil.ObjectToString(dr["FECHA_EMISION"]);
                        o_Genm_Registro_Rpas.ID_TIPO_PERSONA = DataUtil.ObjectToInt(dr["ID_TIPO_PERSONA"]);
                        o_Genm_Registro_Rpas.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Registro_Rpas.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Registro_Rpas.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Registro_Rpas.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Registro_Rpas.RUC = DataUtil.ObjectToString(dr["RUC"]);
                        o_Genm_Registro_Rpas.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.MARCA = DataUtil.ObjectToString(dr["MARCA"]);
                        o_Genm_Registro_Rpas.MODELO = DataUtil.ObjectToString(dr["MODELO"]);
                        o_Genm_Registro_Rpas.NUMERO_SERIE = DataUtil.ObjectToString(dr["NUMERO_SERIE"]);
                        o_Genm_Registro_Rpas.DESC_PAIS = DataUtil.ObjectToString(dr["DESC_PAIS"]);
                        o_Genm_Registro_Rpas.DESC_TIPO_MOTOR_RPAS = DataUtil.ObjectToString(dr["DESC_TIPO_MOTOR_RPAS"]);
                        o_Genm_Registro_Rpas.CANT_MOTOR = DataUtil.ObjectToInt(dr["CANT_MOTOR"]);
                        o_Genm_Registro_Rpas.FRECUENCIA = DataUtil.ObjectToString(dr["FRECUENCIA"]);
                        o_Genm_Registro_Rpas.PESO_MAX_DESPEGUE = DataUtil.ObjectToString(dr["PESO_MAX_DESPEGUE"]);
                        o_Genm_Registro_Rpas.MIN_AUTONOMIA = DataUtil.ObjectToInt(dr["MIN_AUTONOMIA"]);
                        o_Genm_Registro_Rpas.INFO_ADICIONAL = DataUtil.ObjectToString(dr["INFO_ADICIONAL"]);
                        o_Genm_Registro_Rpas.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_Genm_Registro_Rpas.DIRECCION_EMPRESA = DataUtil.ObjectToString(dr["DIRECCION_EMPRESA"]);
                        o_Genm_Registro_Rpas.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        o_Genm_Registro_Rpas.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Registro_Rpas.URL_FOTO_AERONAVE = DataUtil.ObjectToString(dr["URL_FOTO_AERONAVE"]);
                        o_Genm_Registro_Rpas.URL_FOTO_PARACAIDAS = DataUtil.ObjectToString(dr["URL_FOTO_PARACAIDAS"]);
                        o_Genm_Registro_Rpas.URL_MAN_OPERACION = DataUtil.ObjectToString(dr["URL_MAN_OPERACION"]);
                        o_Genm_Registro_Rpas.FLG_PARACAIDAS = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_PARACAIDAS"]));
                        o_Genm_Registro_Rpas.FLG_CAMARA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_CAMARA"]));
                        o_Genm_Registro_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Registro_Rpas;
                }
            }
        }

        public Dictionary<string, object> prd_Send_Registro_Rpas(T_GENM_REGISTRO_RPAS o_Genm_Registro_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SEND_REGISTRO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Registro_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Registro_Rpas.XID_REGISTRO_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Registro_Rpas.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Registro_Rpas.FEC_ACT;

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

        public T_GENM_REGISTRO_RPAS prd_Get_Registro_Rpas_Por_Numero(string XNUMERO_REGISTRO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.prd_Get_Registro_Rpas_X_Numero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Registro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XNUMERO_REGISTRO, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("Out_Cur_Registro_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_REGISTRO_RPAS o_Genm_Registro_Rpas = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS();
                        o_Genm_Registro_Rpas.XID_REGISTRO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_REGISTRO_RPAS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Genm_Registro_Rpas.NUMERO_REGISTRO = DataUtil.ObjectToString(dr["NUMERO_REGISTRO"]);
                        o_Genm_Registro_Rpas.ID_TIPO_PERSONA = DataUtil.ObjectToInt(dr["ID_TIPO_PERSONA"]);
                        o_Genm_Registro_Rpas.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.RUC = DataUtil.ObjectToString(dr["RUC"]);
                        o_Genm_Registro_Rpas.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Registro_Rpas.DIRECCION_EMPRESA = DataUtil.ObjectToString(dr["DIRECCION_EMPRESA"]);
                        o_Genm_Registro_Rpas.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Registro_Rpas.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Registro_Rpas.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Registro_Rpas.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_Genm_Registro_Rpas.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        o_Genm_Registro_Rpas.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Registro_Rpas.DESC_TIPO_PERSONA = DataUtil.ObjectToString(dr["DESC_TIPO_PERSONA"]);
                        o_Genm_Registro_Rpas.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Registro_Rpas.P_SOLICITUD = DataUtil.ObjectToString(dr["P_SOLICITUD"]);
                        o_Genm_Registro_Rpas.XFECHA_SOLICITUD = DataUtil.ObjectToString(dr["FECHA_SOLICITUD"]);
                        o_Genm_Registro_Rpas.FLG_ENTREGADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ENTREGADO"]));
                        o_Genm_Registro_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Registro_Rpas;
                }
            }
        }

        public Dictionary<string, object> prd_Disable_Registro_Rpas(T_GENM_REGISTRO_RPAS o_Genm_Registro_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_DISABLE_REGISTRO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Registro_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Registro_Rpas.XID_REGISTRO_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Registro_Rpas.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Registro_Rpas.FEC_ACT;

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
    }
}
