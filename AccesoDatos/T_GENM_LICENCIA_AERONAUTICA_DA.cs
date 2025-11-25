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
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_LICENCIA_AERONAUTICA_DA : BaseConexion
    {
        public Dictionary<string, object> prd_Login_Usuario_Pa(T_GENM_USUARIO_PA o_Genm_Usuario_Pa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_LOGIN_USUARIO_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Usuario", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Login", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.LOGIN;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_Genm_Usuario_Pa.PASSWORD);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("XID_USUARIO_PA", CShrapEncryption.EncryptString(DataUtil.ObjectToString(cmd.Parameters[2].Value), ConfigHelper.GetSetting("EncryptedText")));

                    return result;
                }
            }
        }

        public T_GENM_USUARIO_PA prd_Get_Usuario_Pa(string XID_USUARIO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_GET_USUARIO_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Usuario_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_USUARIO_PA o_Genm_Usuario_Pa = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Usuario_Pa = new T_GENM_USUARIO_PA();
                        o_Genm_Usuario_Pa.XID_USUARIO_PA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Usuario_Pa.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Usuario_Pa.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LICENCIA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Usuario_Pa.LOGIN = DataUtil.ObjectToString(dr["LOGIN"]);
                        o_Genm_Usuario_Pa.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Usuario_Pa.DESC_TIPO_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_LICENCIA"]);
                        o_Genm_Usuario_Pa.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Usuario_Pa;
                }
            }
        }

        public T_GENM_PERSONAL_AERONAUTICO prd_Get_Personal_Aeronautico(string XID_USUARIO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_GET_PERSONAL_AERONAUTICO", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Personal_Aeronautico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PERSONAL_AERONAUTICO o_Genm_Personal_Aeronautico = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO();
                        o_Genm_Personal_Aeronautico.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Personal_Aeronautico.ID_TIPO_GENERO = DataUtil.ObjectToInt(dr["ID_TIPO_GENERO"]);
                        o_Genm_Personal_Aeronautico.ID_TIPO_DOCUMENTO = DataUtil.ObjectToInt(dr["ID_TIPO_DOCUMENTO"]); 
                        o_Genm_Personal_Aeronautico.NOMBRES = DataUtil.ObjectToString(dr["NOMBRES"]);
                        o_Genm_Personal_Aeronautico.APELLIDO_PATERNO = DataUtil.ObjectToString(dr["APELLIDO_PATERNO"]);
                        o_Genm_Personal_Aeronautico.APELLIDO_MATERNO = DataUtil.ObjectToString(dr["APELLIDO_MATERNO"]);
                        o_Genm_Personal_Aeronautico.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Personal_Aeronautico.XFECHA_NACIMIENTO = DataUtil.ObjectToString(dr["FECHA_NACIMIENTO"]);
                        o_Genm_Personal_Aeronautico.DESC_TIPO_GENERO = DataUtil.ObjectToString(dr["DESC_TIPO_GENERO"]);
                        o_Genm_Personal_Aeronautico.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Personal_Aeronautico.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Personal_Aeronautico.ARCHIVO_FOTO = DataUtil.ObjectToString(dr["ARCHIVO_FOTO"]);
                        o_Genm_Personal_Aeronautico.ARCHIVO_FIRMA = DataUtil.ObjectToString(dr["ARCHIVO_FIRMA"]);
                        o_Genm_Personal_Aeronautico.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Personal_Aeronautico;
                }
            }
        }

        public List<T_GENM_LICENCIA> prd_Select_Licencia(string XID_USUARIO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_SELECT_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LICENCIA> l_Genm_Licencia = new List<T_GENM_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Licencia = new T_GENM_LICENCIA();
                        o_Genm_Licencia.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Licencia.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Licencia.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_FUNCION"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Licencia.NRO_LICENCIA = DataUtil.ObjectToString(dr["NRO_LICENCIA"]);
                        o_Genm_Licencia.DESC_TIPO_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_LICENCIA"]);
                        o_Genm_Licencia.DESC_TIPO_FUNCION = DataUtil.ObjectToString(dr["DESC_TIPO_FUNCION"]);
                        o_Genm_Licencia.XFECHA_EXPEDICION = DataUtil.ObjectToString(dr["FECHA_EXPEDICION"]);
                        o_Genm_Licencia.FLG_SUSPENCION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_SUSPENCION"]));
                        o_Genm_Licencia.FLG_ACU_HORA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ACU_HORA"]));
                        o_Genm_Licencia.FLG_HISTORICO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_HISTORICO"]));
                        o_Genm_Licencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Licencia.Add(o_Genm_Licencia);
                    }

                    cn.Close();

                    return l_Genm_Licencia;
                }
            }
        }

        public T_GENM_LICENCIA prd_Get_Licencia(string XID_LICENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_GET_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_LICENCIA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_LICENCIA o_Genm_Licencia = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Licencia = new T_GENM_LICENCIA();
                        o_Genm_Licencia.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LICENCIA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Licencia.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Licencia.NRO_LICENCIA = DataUtil.ObjectToString(dr["NRO_LICENCIA"]);
                        o_Genm_Licencia.DESC_TIPO_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_LICENCIA"]);
                        o_Genm_Licencia.XFECHA_EXPEDICION = DataUtil.ObjectToString(dr["FECHA_EXPEDICION"]);
                        o_Genm_Licencia.FLG_SUSPENCION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_SUSPENCION"]));
                        o_Genm_Licencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Licencia;
                }
            }
        }

        public Dictionary<string, object> prd_Validate_Usuario_Pa(T_GENM_USUARIO_PA o_Genm_Usuario_Pa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_VALIDATE_USUARIO_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Licencia", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.NUMERO_DOCUMENTO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("XID_LICENCIA", CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(cmd.Parameters[2].Value), ConfigHelper.GetSetting("EncryptedText")));

                    return result;
                }
            }
        }

        public List<T_MAE_TIPO_LICENCIA> prd_Select_Tipo_Licencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_SELECT_TIPO_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_LICENCIA> l_Mae_Tipo_Licencia = new List<T_MAE_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Mae_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
                        o_Mae_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Mae_Tipo_Licencia.DESCRIPCION_ESPANOL = DataUtil.ObjectToString(dr["DESCRIPCION_ESPANOL"]);
                        o_Mae_Tipo_Licencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Mae_Tipo_Licencia.Add(o_Mae_Tipo_Licencia);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Licencia;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Usuario_Pa(T_GENM_USUARIO_PA o_Genm_Usuario_Pa)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_INSERT_USUARIO_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Usuario_Pa", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Id_Tipo_Documento", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.NUMERO_DOCUMENTO;
                    cmd.Parameters.Add("In_Fecha_Nacimiento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.XFECHA_NACIMIENTO;
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Usuario_Pa.XID_TIPO_LICENCIA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("In_Nro_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.NRO_LICENCIA;
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.XFECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Usuario_Pa.CORREO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_Genm_Usuario_Pa.PASSWORD);
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("XID_USUARIO_PA", CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(cmd.Parameters[2].Value), ConfigHelper.GetSetting("EncryptedText")));

                    return result;
                }
            }
        }

        public List<T_GENM_EVALUACION_LIC> prd_Select_Nivel_Oaci(string XID_USUARIO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_SELECT_NIVEL_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_LIC> l_Genm_Evaluacion_Lic = new List<T_GENM_EVALUACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Evaluacion_Lic = new T_GENM_EVALUACION_LIC();
                        o_Genm_Evaluacion_Lic.XID_EVALUACION_LIC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_LIC"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Evaluacion_Lic.XID_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LICENCIA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Evaluacion_Lic.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_EVALUACION_LIC"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Evaluacion_Lic.DES_TIPO_EVALUACION = DataUtil.ObjectToString(dr["DESC_TIPO_EVALUACION_LIC"]);
                        o_Genm_Evaluacion_Lic.FECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Evaluacion_Lic.XFECHA_VENCIMIENTO = DataUtil.ObjectToString(dr["FECHA_VENCIMIENTO"]);
                        o_Genm_Evaluacion_Lic.XFECHA_PRORROGA = DataUtil.ObjectToString(dr["FECHA_PRORROGA"]);
                        o_Genm_Evaluacion_Lic.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Evaluacion_Lic.Add(o_Genm_Evaluacion_Lic);
                    }

                    cn.Close();

                    return l_Genm_Evaluacion_Lic;
                }
            }
        }

        public T_GENM_RECORD_HORA prd_Select_Record_Hora(string XID_USUARIO_PA, string XID_TIPO_FUNCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_SELECT_RECORD_HORA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("In_Id_Tipo_Funcion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TIPO_FUNCION, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Hora_Ano_Previo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Hora_Presente_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Hora_Totales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_RECORD_HORA o_Genm_Record_Hora = new T_GENM_RECORD_HORA();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Hora_Acumulado_Ano_Previo = new T_GENM_RECORD_HORA();
                        o_Genm_Hora_Acumulado_Ano_Previo.XID_TIPO_TRIPULACION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_TRIPULACION"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Hora_Acumulado_Ano_Previo.DESC_TIPO_TRIPULACION = DataUtil.ObjectToString(dr["DESC_TIPO_TRIPULACION"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.HORAS = DataUtil.ObjectToString(dr["HORAS"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.IFR = DataUtil.ObjectToString(dr["IFR"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.DIURNO = DataUtil.ObjectToString(dr["DIURNO"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.NOCTURNO = DataUtil.ObjectToString(dr["NOCTURNO"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.INSTRUCTOR = DataUtil.ObjectToString(dr["INSTRUCTOR"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.INTERNAC = DataUtil.ObjectToString(dr["INTERNAC"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.REFORZADA = DataUtil.ObjectToString(dr["REFORZADA"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.H_MAS_R = DataUtil.ObjectToString(dr["H_MAS_R"]);
                        o_Genm_Hora_Acumulado_Ano_Previo.FUNCION = DataUtil.ObjectToString(dr["FUNCION"]);
                        o_Genm_Record_Hora.List_Hora_Acumulado_Ano_Previo.Add(o_Genm_Hora_Acumulado_Ano_Previo);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        var o_Genm_Hora_Acumulado_Presente_Ano = new T_GENM_RECORD_HORA();
                        o_Genm_Hora_Acumulado_Presente_Ano.XID_HORA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_TRIPULACION"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Hora_Acumulado_Presente_Ano.DESC_TIPO_TRIPULACION = DataUtil.ObjectToString(dr["DESC_TIPO_TRIPULACION"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.DESC_TIPO_AERONAVE_MODELO = DataUtil.ObjectToString(dr["DESC_TIPO_AERONAVE_MODELO"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.DESC_MES = DataUtil.ObjectToString(dr["DESC_MES"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.HORAS = DataUtil.ObjectToString(dr["HORAS"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.IFR = DataUtil.ObjectToString(dr["IFR"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.DIURNO = DataUtil.ObjectToString(dr["DIURNO"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.NOCTURNO = DataUtil.ObjectToString(dr["NOCTURNO"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.INSTRUCTOR = DataUtil.ObjectToString(dr["INSTRUCTOR"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.INTERNAC = DataUtil.ObjectToString(dr["INTERNAC"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.REFORZADA = DataUtil.ObjectToString(dr["REFORZADA"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.ACUMULADO_MES = DataUtil.ObjectToString(dr["ACUMULADO_MES"]);
                        o_Genm_Hora_Acumulado_Presente_Ano.ACUMULADO_ANO = DataUtil.ObjectToString(dr["ACUMULADO_ANO"]);
                        o_Genm_Record_Hora.List_Hora_Acumulado_Presente_Ano.Add(o_Genm_Hora_Acumulado_Presente_Ano);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        var o_Genm_Hora_Totales_Generales = new T_GENM_RECORD_HORA();
                        o_Genm_Hora_Totales_Generales.XID_TIPO_TRIPULACION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_TRIPULACION"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Hora_Totales_Generales.DESC_TIPO_TRIPULACION = DataUtil.ObjectToString(dr["DESC_TIPO_TRIPULACION"]);
                        o_Genm_Hora_Totales_Generales.HORAS = DataUtil.ObjectToString(dr["HORAS"]);
                        o_Genm_Hora_Totales_Generales.IFR = DataUtil.ObjectToString(dr["IFR"]);
                        o_Genm_Hora_Totales_Generales.DIURNO = DataUtil.ObjectToString(dr["DIURNO"]);
                        o_Genm_Hora_Totales_Generales.NOCTURNO = DataUtil.ObjectToString(dr["NOCTURNO"]);
                        o_Genm_Hora_Totales_Generales.INSTRUCTOR = DataUtil.ObjectToString(dr["INSTRUCTOR"]);
                        o_Genm_Hora_Totales_Generales.INTERNAC = DataUtil.ObjectToString(dr["INTERNAC"]);
                        o_Genm_Hora_Totales_Generales.REFORZADA = DataUtil.ObjectToString(dr["REFORZADA"]);
                        o_Genm_Hora_Totales_Generales.H_MAS_R = DataUtil.ObjectToString(dr["H_MAS_R"]);
                        o_Genm_Hora_Totales_Generales.FUNCION = DataUtil.ObjectToString(dr["FUNCION"]);
                        o_Genm_Record_Hora.List_Hora_Totales_Generales.Add(o_Genm_Hora_Totales_Generales);
                    }

                    cn.Close();

                    return o_Genm_Record_Hora;
                }
            }
        }

        public List<T_GENM_RESERVA_EXAMEN_PVE> prd_Select_Reserva_Examen_Pve(string XID_USUARIO_PA, string XSTART_DATE, string XEND_DATE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_SELECT_RESERVA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("In_Start_Date", OracleDbType.Varchar2, ParameterDirection.Input).Value = XSTART_DATE;
                    cmd.Parameters.Add("In_End_Date", OracleDbType.Varchar2, ParameterDirection.Input).Value = XEND_DATE;
                    cmd.Parameters.Add("Out_Cur_Reserva_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESERVA_EXAMEN_PVE> l_Genm_Reserva_Examen_Pve = new List<T_GENM_RESERVA_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE();
                        o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RESERVA_EXAMEN_PVE"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Reserva_Examen_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Reserva_Examen_Pve.XID_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_PVE"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EXAMEN_PVE"]);
                        o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Reserva_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Reserva_Examen_Pve.DESC_TIPO_EXAMEN_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_EXAMEN_PVE"]);
                        o_Genm_Reserva_Examen_Pve.DESC_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_EVALUACION_PVE"]);
                        o_Genm_Reserva_Examen_Pve.DESC_ESTADO_TRAMITE_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Reserva_Examen_Pve.Add(o_Genm_Reserva_Examen_Pve);
                    }

                    cn.Close();

                    return l_Genm_Reserva_Examen_Pve;
                }
            }
        }

        public T_GENM_RES_EVAL_EXAMEN prd_Get_Res_Eval_Examen(string XID_USUARIO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_GET_RES_EVAL_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Res_Eval_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_RES_EVAL_EXAMEN o_Genm_Res_Eval_Examen = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Res_Eval_Examen = new T_GENM_RES_EVAL_EXAMEN();
                        o_Genm_Res_Eval_Examen.DES_LOCAL_MEDICO = DataUtil.ObjectToString(dr["DES_LOCAL_MEDICO"]);
                        o_Genm_Res_Eval_Examen.NUM_HISTORIA_CLINICA = DataUtil.ObjectToString(dr["NUM_HISTORIA_CLINICA"]);
                        o_Genm_Res_Eval_Examen.XDES_NACIONALIDAD = DataUtil.ObjectToString(dr["PAC_NACIONALIDAD"]);
                        o_Genm_Res_Eval_Examen.PAC_FEC_NAC = DataUtil.ObjectToString(dr["PAC_FEC_NAC"]);
                        o_Genm_Res_Eval_Examen.PAC_PESO = DataUtil.ObjectToString(dr["PAC_PESO"]);
                        o_Genm_Res_Eval_Examen.PAC_TALLA = DataUtil.ObjectToString(dr["PAC_TALLA"]);
                        o_Genm_Res_Eval_Examen.PAC_GRUPO_SANGUINEO = DataUtil.ObjectToString(dr["PAC_GRUPO_SANGUINEO"]);
                        o_Genm_Res_Eval_Examen.DESC_TIPO_CLASE = DataUtil.ObjectToString(dr["DESC_TIPO_CLASE"]);
                        o_Genm_Res_Eval_Examen.DESC_RESULTADO_EVALUACION = DataUtil.ObjectToString(dr["DESC_RESULTADO_EVALUACION"]);
                        o_Genm_Res_Eval_Examen.DESC_TIPO_MOTIVO_EVA_LIC = DataUtil.ObjectToString(dr["DES_TIP_MOT_EVA_LIC"]);
                        o_Genm_Res_Eval_Examen.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Res_Eval_Examen.XFECHA_VENCIMIENTO = DataUtil.ObjectToString(dr["FECHA_VENCIMIENTO"]);
                        o_Genm_Res_Eval_Examen.OBS_EVALUACION = DataUtil.ObjectToString(dr["OBS_EVALUACION"]);
                        o_Genm_Res_Eval_Examen.DESC_MEDICO_EVALUADOR = DataUtil.ObjectToString(dr["DESC_MEDICO_EVALUADOR"]);
                        o_Genm_Res_Eval_Examen.CARGO_MEDICO = DataUtil.ObjectToString(dr["CARGO_MEDICO"]);
                        o_Genm_Res_Eval_Examen.FIRMA_DOC = DataUtil.ObjectToBase64String(dr["FIRMA_DOC"]);
                        o_Genm_Res_Eval_Examen.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RECHAZADO"]));
                    }

                    cn.Close();

                    return o_Genm_Res_Eval_Examen;
                }
            }
        }

        public List<T_GEND_VINCULO_LABORAL_PJ_PA> prd_Select_Vinculo_Laboral(string XID_USUARIO_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_APP_MOVIL_DGAC.PRD_GET_VINCULO_LABORAL_PJ_PA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_USUARIO_PA, ConfigHelper.GetSetting("EncryptedText"));
                    cmd.Parameters.Add("Out_Cur_Vinculo_Laboral_Pj_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_VINCULO_LABORAL_PJ_PA> l_Gend_Vinculo_Laboral_Pj_Pa = new List<T_GEND_VINCULO_LABORAL_PJ_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Gend_Vinculo_Laboral_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
                        o_Gend_Vinculo_Laboral_PJ_PA.XID_VINCULO_LABORAL_PJ_PA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VINCULO_LABORAL_PJ_PA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Gend_Vinculo_Laboral_PJ_PA.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONAL_AERONAUTICO"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Gend_Vinculo_Laboral_PJ_PA.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Gend_Vinculo_Laboral_PJ_PA.XID_TIPO_FUNCION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_FUNCION"]), ConfigHelper.GetSetting("EncryptedText"));
                        o_Gend_Vinculo_Laboral_PJ_PA.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        o_Gend_Vinculo_Laboral_PJ_PA.DESCRIPCION_FUNCION = DataUtil.ObjectToString(dr["DESC_TIPO_FUNCION"]);
                        o_Gend_Vinculo_Laboral_PJ_PA.XFECHA_INICIO = DataUtil.ObjectToString(dr["FECHA_INICIO"]);
                        o_Gend_Vinculo_Laboral_PJ_PA.XFECHA_TERMINO = DataUtil.ObjectToString(dr["FECHA_TERMINO"]);
                        o_Gend_Vinculo_Laboral_PJ_PA.FLG_CONTRATO_INDETERMINADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_CONTRATO_INDETERMINADO"]));
                        o_Gend_Vinculo_Laboral_PJ_PA.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Vinculo_Laboral_Pj_Pa.Add(o_Gend_Vinculo_Laboral_PJ_PA);
                    }

                    cn.Close();

                    return l_Gend_Vinculo_Laboral_Pj_Pa;
                }
            }
        }
    }
}
