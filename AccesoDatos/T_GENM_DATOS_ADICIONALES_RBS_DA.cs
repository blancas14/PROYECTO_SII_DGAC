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
    public class T_GENM_DATOS_ADICIONALES_RBS_DA : BaseConexion
    {
        public T_GENM_DATOS_ADICIONALES_RBS prd_get_datos_adicional_rbs(string Id_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_datos_adicional_rbs", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Razon_Social", OracleDbType.Varchar2, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Nro_Certificado", OracleDbType.Varchar2, 250).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Complejidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Clasificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Tamano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Tipo_Documento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Data_Certificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Data_Complejidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_DATOS_ADICIONALES_RBS o_Data_Main = new T_GENM_DATOS_ADICIONALES_RBS();


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_Data_Main.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(cmd.Parameters[0].Value.ToString().Trim());
                    o_Data_Main.NRO_CERTIFICADO = DataUtil.ObjectToStringTryParse(cmd.Parameters[1].Value.ToString().Trim());

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Data_Main.ID_DATOS_ADICIONALES_RBS = DataUtil.ObjectToIntTryParse(dr["ID_DATOS_ADICIONALES_RBS"]);
                        o_Data_Main.XID_DATOS_ADICIONALES_RBS = CShrapEncryption.EncryptString(dr["ID_DATOS_ADICIONALES_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data_Main.ID_TIPO_TAMANO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_TAMANO"]);
                        o_Data_Main.ID_TIPO_CLASIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CLASIFICACION"]);
                        o_Data_Main.FECHA_CERT_I = DataUtil.ObjectToDateTimeNull(dr["FECHA_CERT_I"]);
                        o_Data_Main.ID_TIPO_DOC_GERENTE = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOC_GERENTE"]);
                        o_Data_Main.XID_TIPO_DOC_GERENTE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_GERENTE"].ToString(), VariablesWeb.AuthKey);
                        o_Data_Main.NUMERO_DOC_GERENTE = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOC_GERENTE"]);
                        o_Data_Main.NOMBRE_GERENTE_RES = DataUtil.ObjectToStringTryParse(dr["NOMBRE_GERENTE_RES"]);
                        o_Data_Main.FECHA_CONTRATO_GER = DataUtil.ObjectToDateTimeNull(dr["FECHA_CONTRATO_GER"]);
                        o_Data_Main.ID_TIPO_DOC_SMS = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOC_SMS"]);
                        o_Data_Main.XID_TIPO_DOC_SMS = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_SMS"].ToString(), VariablesWeb.AuthKey);
                        o_Data_Main.NUMERO_DOC_SMS = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOC_SMS"]);
                        o_Data_Main.NOMBRE_RES_SMS = DataUtil.ObjectToStringTryParse(dr["NOMBRE_RES_SMS"]);
                        o_Data_Main.FECHA_CONTRATO_SMS = DataUtil.ObjectToDateTimeNull(dr["FECHA_CONTRATO_SMS"]);
                        o_Data_Main.ID_TIPO_DOC_QA = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOC_QA"]);
                        o_Data_Main.XID_TIPO_DOC_QA = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_QA"].ToString(), VariablesWeb.AuthKey);
                        o_Data_Main.NUMERO_DOC_QA = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOC_QA"]);
                        o_Data_Main.NOMBRE_RES_QA = DataUtil.ObjectToStringTryParse(dr["NOMBRE_RES_QA"]);
                        o_Data_Main.FECHA_CONTRATO_QA = DataUtil.ObjectToDateTimeNull(dr["FECHA_CONTRATO_QA"]);
                        o_Data_Main.ID_TIPO_DOC_SI = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOC_SI"]);
                        o_Data_Main.XID_TIPO_DOC_SI = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_SI"].ToString(), VariablesWeb.AuthKey);
                        o_Data_Main.NUMERO_DOC_SI = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOC_SI"]);
                        o_Data_Main.NOMBRE_RES_SI = DataUtil.ObjectToStringTryParse(dr["NOMBRE_RES_SI"]);
                        o_Data_Main.FECHA_CONTRATO_SI = DataUtil.ObjectToDateTimeNull(dr["FECHA_CONTRATO_SI"]);
                        o_Data_Main.ID_TIPO_DOC_SM = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOC_SM"]);
                        o_Data_Main.XID_TIPO_DOC_SM = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_SM"].ToString(), VariablesWeb.AuthKey);
                        o_Data_Main.NUMERO_DOC_SM = DataUtil.ObjectToStringTryParse(dr["NUMERO_DOC_SM"]);
                        o_Data_Main.NOMBRE_RES_SM = DataUtil.ObjectToStringTryParse(dr["NOMBRE_RES_SM"]);
                        o_Data_Main.FECHA_CONTRATO_SM = DataUtil.ObjectToDateTimeNull(dr["FECHA_CONTRATO_SM"]);
                        o_Data_Main.FECHA_ULTIMA_INSP = DataUtil.ObjectToDateTimeNull(dr["FECHA_ULTIMA_INSP"]);
                        o_Data_Main.FECHA_APLICABLE = DataUtil.ObjectToDateTimeNull(dr["FECHA_APLICABLE"]);
                        o_Data_Main.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                    }


                    List<T_GENM_COMPLEJIDAD_PSA> l_Complejidad = new List<T_GENM_COMPLEJIDAD_PSA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_COMPLEJIDAD_PSA o_Data = new T_GENM_COMPLEJIDAD_PSA();
                        o_Data.ID_COMPLEJIDAD_PSA = DataUtil.ObjectToIntTryParse(dr["ID_COMPLEJIDAD_PSA"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Complejidad.Add(o_Data);
                    }
                    o_Data_Main.l_T_GENM_COMPLEJIDAD_PSA = l_Complejidad;

                    List<T_GENM_CERTIFICACION_ISO> l_Certificacion = new List<T_GENM_CERTIFICACION_ISO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_CERTIFICACION_ISO o_Data = new T_GENM_CERTIFICACION_ISO();
                        o_Data.ID_CERTIFICACION_ISO = DataUtil.ObjectToIntTryParse(dr["ID_CERTIFICACION_ISO"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Certificacion.Add(o_Data);
                    }
                    o_Data_Main.l_T_GENM_CERTIFICACION_ISO = l_Certificacion;

                    List<T_MAE_TIPO_CLASIFICACION> l_Tipo_Clasificacion = new List<T_MAE_TIPO_CLASIFICACION>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_CLASIFICACION o_Data = new T_MAE_TIPO_CLASIFICACION();
                        o_Data.ID_TIPO_CLASIFICACION = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_CLASIFICACION"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Clasificacion.Add(o_Data);
                    }
                    o_Data_Main.l_T_MAE_TIPO_CLASIFICACION = l_Tipo_Clasificacion;

                    List<T_MAE_TIPO_TAMANO> l_Tipo_Tamano = new List<T_MAE_TIPO_TAMANO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_TAMANO o_Data = new T_MAE_TIPO_TAMANO();
                        o_Data.ID_TIPO_TAMANO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_TAMANO"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Tamano.Add(o_Data);
                    }
                    o_Data_Main.l_T_MAE_TIPO_TAMANO = l_Tipo_Tamano;

                    List<T_MAE_TIPO_DOCUMENTO> l_Tipo_Documento = new List<T_MAE_TIPO_DOCUMENTO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_Data = new T_MAE_TIPO_DOCUMENTO();
                        o_Data.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                        o_Data.ID_TIPO_DOCUMENTO = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_DOCUMENTO"]);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Tipo_Documento.Add(o_Data);
                    }
                    o_Data_Main.l_T_MAE_TIPO_DOCUMENTO = l_Tipo_Documento;

                    List<string> l_Data_Certificacion = new List<string>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        l_Data_Certificacion.Add(DataUtil.ObjectToStringTryParse(dr["ID_CERTIFICACION_ISO"]));
                    }
                    o_Data_Main.l_T_GENM_CERTIFICACION_ISO_Idx = l_Data_Certificacion;

                    List<string> l_Data_Complejidad = new List<string>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        l_Data_Complejidad.Add(DataUtil.ObjectToStringTryParse(dr["ID_COMPLEJIDAD_PSA"]));
                    }
                    o_Data_Main.l_T_GENM_COMPLEJIDAD_PSA_Idx = l_Data_Complejidad;

                    cn.Close();
                    return o_Data_Main;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_data_adicional_rbs(T_GENM_DATOS_ADICIONALES_RBS o_Data)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_inserta_data_adicional_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Datos_Adicional", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_Rbs", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_VIGILANCIA_RBS);
                    cmd.Parameters.Add("In_Id_Datos_Adicionales", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_DATOS_ADICIONALES_RBS);
                    cmd.Parameters.Add("In_Fecha_Cert_I", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_CERT_I).Date;
                    cmd.Parameters.Add("In_Id_Tipo_Clasificacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_TIPO_CLASIFICACION);
                    cmd.Parameters.Add("In_Id_Tipo_Tamano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_TIPO_TAMANO);
                    cmd.Parameters.Add("In_Id_Certificacion_Iso", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.XID_CERTIFICACION_ISO);
                    cmd.Parameters.Add("In_Id_Complejidad_Psa", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.XID_COMPLEJIDAD_PSA);

                    cmd.Parameters.Add("In_Id_Tipo_Doc_Gerente", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_TIPO_DOC_GERENTE);
                    cmd.Parameters.Add("In_Numero_Doc_Gerente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NUMERO_DOC_GERENTE);
                    cmd.Parameters.Add("In_Nombre_Gerente_Res", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NOMBRE_GERENTE_RES);
                    cmd.Parameters.Add("In_Fecha_Contrato_Ger", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_CONTRATO_GER).Date;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_SMS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_TIPO_DOC_SMS);
                    cmd.Parameters.Add("In_Numero_Doc_SMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NUMERO_DOC_SMS);
                    cmd.Parameters.Add("In_Nombre_Res_SMS", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NOMBRE_RES_SMS);
                    cmd.Parameters.Add("In_Fecha_Contrato_SMS", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_CONTRATO_SMS).Date;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_QA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_TIPO_DOC_QA);
                    cmd.Parameters.Add("In_Numero_Doc_QA", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NUMERO_DOC_QA);
                    cmd.Parameters.Add("In_Nombre_Res_QA", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NOMBRE_RES_QA);
                    cmd.Parameters.Add("In_Fecha_Contrato_QA", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_CONTRATO_QA).Date;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_SI", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_TIPO_DOC_SI);
                    cmd.Parameters.Add("In_Numero_Doc_SI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NUMERO_DOC_SI);
                    cmd.Parameters.Add("In_Nombre_Res_SI", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NOMBRE_RES_SI);
                    cmd.Parameters.Add("In_Fecha_Contrato_SI", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_CONTRATO_SI).Date;

                    cmd.Parameters.Add("In_Id_Tipo_Doc_SM", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Data.ID_TIPO_DOC_SM);
                    cmd.Parameters.Add("In_Numero_Doc_SM", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NUMERO_DOC_SM);
                    cmd.Parameters.Add("In_Nombre_Res_SM", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.NOMBRE_RES_SM);
                    cmd.Parameters.Add("In_Fecha_Contrato_SM", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_CONTRATO_SM).Date;

                    cmd.Parameters.Add("In_Fecha_Ultima_Insp", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_ULTIMA_INSP).Date;
                    cmd.Parameters.Add("In_Fecha_Aplicable", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTime(o_Data.FECHA_APLICABLE).Date;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_Data.OBSERVACION);
                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Data.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Data.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Data.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("Out_Id_Datos", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;

                }
            }
        }

    }
}
