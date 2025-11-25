using AccesoDatos.Base;
using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_CALIBRACION_TEST_PVE_DA : BaseConexion
    {
        public T_GENM_CALIBRACION_TEST_PVE prd_Get_Calibracion_Test_Pve(string XID_CALIBRACION_TEST_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIBRACION_COMLING_PVE.PRD_GET_CALIBRACION_TEST_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Calibracion_Test_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CALIBRACION_TEST_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Calibracion_Test_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CALIBRACION_TEST_PVE o_Genm_Calibracion_Test_Pve = null;
                    
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Calibracion_Test_Pve = new T_GENM_CALIBRACION_TEST_PVE();
                        o_Genm_Calibracion_Test_Pve.XID_CALIBRACION_TEST_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CALIBRACION_TEST_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calibracion_Test_Pve.XID_EXAMEN_CALIBRACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_CALIBRACION_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calibracion_Test_Pve.XID_EVALUADOR_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUADOR_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calibracion_Test_Pve.XID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calibracion_Test_Pve.XFECHA_HORA_INICIAL = DataUtil.ObjectToString(dr["FECHA_HORA_INICIAL"]);
                        o_Genm_Calibracion_Test_Pve.XFECHA_HORA_FINAL = DataUtil.ObjectToString(dr["FECHA_HORA_FINAL"]);
                        o_Genm_Calibracion_Test_Pve.PUNTAJE_MAXIMO = DataUtil.ObjectToInt(dr["PUNTAJE_MAXIMO"]);
                        o_Genm_Calibracion_Test_Pve.PUNTAJE_FINAL = DataUtil.ObjectToInt(dr["PUNTAJE_FINAL"]);
                        o_Genm_Calibracion_Test_Pve.FLG_APROBADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_APROBADO"]));
                        o_Genm_Calibracion_Test_Pve.TITULO = DataUtil.ObjectToString(dr["TITULO"]);
                        o_Genm_Calibracion_Test_Pve.CONTENIDO = DataUtil.ObjectToString(dr["CONTENIDO"]);
                        o_Genm_Calibracion_Test_Pve.NRO_TOTAL_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_TOTAL_PREGUNTA"]);
                        o_Genm_Calibracion_Test_Pve.NRO_MAX_INTENTO = DataUtil.ObjectToInt(dr["NRO_MAX_INTENTO"]);
                        o_Genm_Calibracion_Test_Pve.NOTA_APROBATORIA = DataUtil.ObjectToInt(dr["NOTA_APROBATORIA"]);
                        o_Genm_Calibracion_Test_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calibracion_Test_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calibracion_Test_Pve.XID_RATING_FORM_PVE = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_RATING_FORM_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calibracion_Test_Pve.FLG_BLOQUEADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_BLOQUEADO"]));
                        o_Genm_Calibracion_Test_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));

                        o_Genm_Calibracion_Test_Pve.NOMBRES_APELLIDOS = DataUtil.ObjectToString(dr["NOMBRES_APELLIDOS"]);
                        o_Genm_Calibracion_Test_Pve.TIPO_EVALUADOR = DataUtil.ObjectToString(dr["TIPO_EVALUADOR"]);
                        o_Genm_Calibracion_Test_Pve.TIPO_EVALUADOR = DataUtil.ObjectToString(dr["TIPO_EVALUADOR"]);
                        o_Genm_Calibracion_Test_Pve.PORCENTAJE_OBTENIDO = DataUtil.ObjectToString(dr["PORCENTAJE_OBTENIDO"]);
                        o_Genm_Calibracion_Test_Pve.SITUACION_TEST = DataUtil.ObjectToString(dr["SITUACION_TEST"]);
                        o_Genm_Calibracion_Test_Pve.NRO_INTENTO = DataUtil.ObjectToInt(dr["NRO_INTENTO"]);
                    }

                    cn.Close();

                    return o_Genm_Calibracion_Test_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Calibracion_Test_Pve(T_GENM_CALIBRACION_TEST_PVE o_Genm_Calibracion_Test_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIBRACION_COMLING_PVE.PRD_INS_CALIBRACION_TEST_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Calibracion_Test_Pve", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evaluacion_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Calibracion_Test_Pve.XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Evaluador_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Calibracion_Test_Pve.XID_EVALUADOR_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Calibracion_Test_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Calibracion_Test_Pve.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("XID_CALIBRACION_TEST_PVE", CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(cmd.Parameters[2].Value), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public T_GEND_PREG_EXAM_CALIBRACION prd_Get_Preg_Exam_Calibracion(string XID_CALIBRACION_TEST_PVE, int NRO_PREGUNTA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIBRACION_COMLING_PVE.PRD_GET_PREG_EXAM_CALIBRACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Calibracion_Test_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CALIBRACION_TEST_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Nro_Pregunta", OracleDbType.Int32, ParameterDirection.Input).Value = NRO_PREGUNTA; 
                    cmd.Parameters.Add("Out_Cur_Calibracion_Test_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_PREG_EXAM_CALIBRACION o_Gend_Preg_Exam_Calibracion = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Preg_Exam_Calibracion = new T_GEND_PREG_EXAM_CALIBRACION();
                        o_Gend_Preg_Exam_Calibracion.XID_PREG_EXAM_CALIBRACION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREG_EXAM_CALIBRACION"]), VariablesWeb.AuthKey);
                        o_Gend_Preg_Exam_Calibracion.XID_BANCO_PREG_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_BANCO_PREG_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Preg_Exam_Calibracion.XID_CALIBRACION_TEST_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CALIBRACION_TEST_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Preg_Exam_Calibracion.NRO_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA"]);
                        o_Gend_Preg_Exam_Calibracion.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Gend_Preg_Exam_Calibracion.PREGUNTA_1 = DataUtil.ObjectToString(dr["PREGUNTA_1"]);
                        o_Gend_Preg_Exam_Calibracion.PREGUNTA_2 = DataUtil.ObjectToString(dr["PREGUNTA_2"]);
                        o_Gend_Preg_Exam_Calibracion.PREGUNTA_3 = DataUtil.ObjectToString(dr["PREGUNTA_3"]);
                        o_Gend_Preg_Exam_Calibracion.PREGUNTA_4 = DataUtil.ObjectToString(dr["PREGUNTA_4"]);
                        o_Gend_Preg_Exam_Calibracion.XML_OPCION_01 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_1"]));
                        o_Gend_Preg_Exam_Calibracion.XML_OPCION_02 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_2"]));
                        o_Gend_Preg_Exam_Calibracion.XML_OPCION_03 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_3"]));
                        o_Gend_Preg_Exam_Calibracion.XML_OPCION_04 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_4"]));
                        o_Gend_Preg_Exam_Calibracion.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Gend_Preg_Exam_Calibracion.NRO_TOTAL_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_TOTAL_PREGUNTA"]);
                        o_Gend_Preg_Exam_Calibracion.FLG_ULTIMA_PREGUNTA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ULTIMA_PREGUNTA"]));
                        o_Gend_Preg_Exam_Calibracion.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Preg_Exam_Calibracion;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Preg_Exam_Calibracion(T_GEND_PREG_EXAM_CALIBRACION o_Gend_Preg_Exam_Calibracion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIBRACION_COMLING_PVE.PRD_UPD_PREG_EXAM_CALIBRACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Preg_Exam_Calibracion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Preg_Exam_Calibracion.XID_PREG_EXAM_CALIBRACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Calibracion_Test_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Preg_Exam_Calibracion.XID_CALIBRACION_TEST_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Evaluador_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Preg_Exam_Calibracion.XID_EVALUADOR_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Xml_Rpta_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(o_Gend_Preg_Exam_Calibracion.XML_RPTA_1);
                    cmd.Parameters.Add("In_Xml_Rpta_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(o_Gend_Preg_Exam_Calibracion.XML_RPTA_2);
                    cmd.Parameters.Add("In_Xml_Rpta_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(o_Gend_Preg_Exam_Calibracion.XML_RPTA_3);
                    cmd.Parameters.Add("In_Xml_Rpta_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(o_Gend_Preg_Exam_Calibracion.XML_RPTA_4);
                    cmd.Parameters.Add("In_Flg_Ultima_Pregunta", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Gend_Preg_Exam_Calibracion.FLG_ULTIMA_PREGUNTA);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Preg_Exam_Calibracion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Preg_Exam_Calibracion.FEC_ACT;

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
