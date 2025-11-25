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
    public class T_GENM_TRANSACCION_RPAS_DA : BaseConexion
    {
        public Dictionary<string, object> prd_Start_Transaccion_Rpas(T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_START_TRANSACCION_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Transaccion_Rpas", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Transaccion_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.ID_TRANSACCION_STD;
                    cmd.Parameters.Add("In_Id_Tipo_Persona_Std", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.ID_TIPO_PERSONA_STD;
                    cmd.Parameters.Add("In_Id_Tipo_Documento_Std", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.StringToInt(o_Genm_Transaccion_Rpas.ID_TIPO_DOCUMENTO_STD);
                    cmd.Parameters.Add("In_Ruc", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.RUC;
                    cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.RAZON_SOCIAL;
                    cmd.Parameters.Add("In_Direccion_Empresa", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.DIRECCION_EMPRESA;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Nombres", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.NOMBRES;
                    cmd.Parameters.Add("In_Apellido_Paterno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.APELLIDO_PATERNO;
                    cmd.Parameters.Add("In_Apellido_Materno", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.APELLIDO_MATERNO;
                    cmd.Parameters.Add("In_Direccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.DIRECCION;
                    cmd.Parameters.Add("In_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.TELEFONO;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.CORREO;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("XID_TRANSACCION_RPAS", CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(cmd.Parameters[2].Value), ConfigurationManager.AppSettings["EncryptedText"]));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_End_Transaccion_Rpas(T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_END_TRANSACCION_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Registro_Rpas", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Numero_Registro", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Transaccion_Std", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.ID_TRANSACCION_STD;
                    cmd.Parameters.Add("In_P_Solicitud", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.P_SOLICITUD;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("XID_REGISTRO_RPAS", CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(cmd.Parameters[2].Value), ConfigurationManager.AppSettings["EncryptedText"]));
                    result.Add("NUMERO_REGISTRO", DataUtil.ObjectToString(cmd.Parameters[3].Value));
                    result.Add("CORREO", DataUtil.ObjectToString(cmd.Parameters[4].Value));

                    return result;
                }
            }
        }

        public T_GENM_TRANSACCION_RPAS prd_Select_Transaccion_Rpas(string XID_TRANSACCION_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_TRANSACCION_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Transaccion_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Transaccion_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TRANSACCION_RPAS, ConfigurationManager.AppSettings["EncryptedText"]);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Transaccion_Rpas = new T_GENM_TRANSACCION_RPAS();
                        o_Genm_Transaccion_Rpas.XID_TRANSACCION_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TRANSACCION_RPAS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Genm_Transaccion_Rpas.ID_TIPO_PERSONA = DataUtil.ObjectToInt(dr["ID_TIPO_PERSONA"]);
                        o_Genm_Transaccion_Rpas.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]);
                        o_Genm_Transaccion_Rpas.RUC = DataUtil.ObjectToString(dr["RUC"]);
                        o_Genm_Transaccion_Rpas.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Transaccion_Rpas.DIRECCION_EMPRESA = DataUtil.ObjectToString(dr["DIRECCION_EMPRESA"]);
                        o_Genm_Transaccion_Rpas.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Transaccion_Rpas.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Transaccion_Rpas.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Transaccion_Rpas.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Transaccion_Rpas.DIRECCION = DataUtil.ObjectToString(dr["DIRECCION"]);
                        o_Genm_Transaccion_Rpas.TELEFONO = DataUtil.ObjectToString(dr["TELEFONO"]);
                        o_Genm_Transaccion_Rpas.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Transaccion_Rpas.DESC_TIPO_PERSONA = DataUtil.ObjectToString(dr["DESC_TIPO_PERSONA"]);
                        o_Genm_Transaccion_Rpas.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Transaccion_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Transaccion_Rpas;
                }
            }
        }

        public List<T_GENM_PAIS> prd_Select_Pais()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_PAIS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PAIS> l_Genm_Pais = new List<T_GENM_PAIS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PAIS o_Genm_Pais = new T_GENM_PAIS();
                        o_Genm_Pais.XPAIS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PAIS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Genm_Pais.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Genm_Pais.Add(o_Genm_Pais);
                    }

                    cn.Close();

                    return l_Genm_Pais;
                }
            }
        }

        public List<T_MAE_TIPO_MOTOR_RPAS> prd_Select_Tipo_Motor_Rpas()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_TIPO_MOTOR_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Motor_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_MOTOR_RPAS> l_Mae_Tipo_Motor_Rpas = new List<T_MAE_TIPO_MOTOR_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas = new T_MAE_TIPO_MOTOR_RPAS();
                        o_Mae_Tipo_Motor_Rpas.XID_TIPO_MOTOR_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_MOTOR_RPAS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Mae_Tipo_Motor_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Tipo_Motor_Rpas.Add(o_Mae_Tipo_Motor_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Motor_Rpas;
                }
            }
        }

        public List<T_MAE_MARCA_RPAS> prd_Select_Marca_Rpas()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_MARCA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Marca_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MARCA_RPAS> l_Mae_Marca_Rpas = new List<T_MAE_MARCA_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MARCA_RPAS o_Mae_Marca_Rpas = new T_MAE_MARCA_RPAS();
                        o_Mae_Marca_Rpas.XID_MARCA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCA_RPAS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Mae_Marca_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Marca_Rpas.Add(o_Mae_Marca_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Marca_Rpas;
                }
            }
        }

        public List<T_MAE_MODELO_RPAS> prd_Select_Modelo_Rpas(string XID_MARCA_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_SELECT_MODELO_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MARCA_RPAS, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("Out_Cur_Modelo_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MODELO_RPAS> l_Mae_Modelo_Rpas = new List<T_MAE_MODELO_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas = new T_MAE_MODELO_RPAS();
                        o_Mae_Modelo_Rpas.XID_MODELO_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MODELO_RPAS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Mae_Modelo_Rpas.XID_MARCA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCA_RPAS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Mae_Modelo_Rpas.XID_PAIS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PAIS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Mae_Modelo_Rpas.XID_TIPO_MOTOR_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_MOTOR_RPAS"]), ConfigurationManager.AppSettings["EncryptedText"]);
                        o_Mae_Modelo_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Modelo_Rpas.CANT_MOTOR = DataUtil.ObjectToInt(dr["CANT_MOTOR"]);
                        o_Mae_Modelo_Rpas.FRECUENCIA = DataUtil.ObjectToString(dr["FRECUENCIA"]);
                        o_Mae_Modelo_Rpas.PESO_MAX_DESPEGUE = DataUtil.ObjectToString(dr["PESO_MAX_DESPEGUE"]);
                        o_Mae_Modelo_Rpas.MIN_AUTONOMIA = DataUtil.ObjectToInt(dr["MIN_AUTONOMIA"]);
                        o_Mae_Modelo_Rpas.NOM_MAN_OPERACION = DataUtil.ObjectToString(dr["NOM_MAN_OPERACION"]);
                        o_Mae_Modelo_Rpas.URL_MAN_OPERACION = DataUtil.ObjectToString(dr["URL_MAN_OPERACION"]);
                        o_Mae_Modelo_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Mae_Modelo_Rpas.Add(o_Mae_Modelo_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Modelo_Rpas;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Transaccion_Rpas(T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_TRAMITE_RPAS.PRD_UPDATE_TRANSACCION_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Correo", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Transaccion_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Transaccion_Rpas.XID_TRANSACCION_RPAS, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Transaccion_Rpas.XID_MARCA_RPAS, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("In_Id_Modelo_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Transaccion_Rpas.XID_MODELO_RPAS, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("In_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Transaccion_Rpas.XID_PAIS, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("In_Id_Tipo_Motor_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Transaccion_Rpas.XID_TIPO_MOTOR_RPAS, ConfigurationManager.AppSettings["EncryptedText"]);
                    cmd.Parameters.Add("In_Marca", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.MARCA;
                    cmd.Parameters.Add("In_Modelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.MODELO;
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.NUMERO_SERIE;
                    cmd.Parameters.Add("In_Cant_Motor", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.CANT_MOTOR;
                    cmd.Parameters.Add("In_Frecuencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.FRECUENCIA;
                    cmd.Parameters.Add("In_Peso_Max_Despegue", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.PESO_MAX_DESPEGUE;
                    cmd.Parameters.Add("In_Min_Autonomia", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.MIN_AUTONOMIA;
                    cmd.Parameters.Add("In_Nom_Man_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.NOM_MAN_OPERACION;
                    cmd.Parameters.Add("In_Url_Man_Operacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.URL_MAN_OPERACION;
                    cmd.Parameters.Add("In_Url_Foto_Aeronave", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.URL_FOTO_AERONAVE;
                    cmd.Parameters.Add("In_Url_Foto_Paracaidas", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.URL_FOTO_PARACAIDAS;
                    cmd.Parameters.Add("In_Flg_Paracaidas", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Transaccion_Rpas.FLG_PARACAIDAS);
                    cmd.Parameters.Add("In_Flg_Camara", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Transaccion_Rpas.FLG_CAMARA);
                    cmd.Parameters.Add("In_Flg_Condiciones", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Transaccion_Rpas.FLG_CONDICIONES);
                    cmd.Parameters.Add("In_Info_Adicional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.INFO_ADICIONAL;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Transaccion_Rpas.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("correo", DataUtil.ObjectToString(cmd.Parameters[2].Value));

                    return result;
                }
            }
        }
    }
}
