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
using Newtonsoft.Json;
using Entidades.Base;

namespace AccesoDatos
{
    public class T_GEND_PARTE_PREGUNTA_EXAMEN_DA : BaseConexion
    {
        public List<T_GEND_PARTE_PREGUNTA_EXAMEN> prd_Search_Parte_Pregunta_Examen(T_GEND_PARTE_PREGUNTA_EXAMEN p_Gend_Parte_Preg_Exam_Comling)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEA_PARTE_PREGUNTA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pregunta_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Gend_Parte_Preg_Exam_Comling.XID_PREGUNTA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Parte_Pregunta_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PARTE_PREGUNTA_EXAMEN> l_Gend_Parte_Pregunta_Examen = new List<T_GEND_PARTE_PREGUNTA_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PARTE_PREGUNTA_EXAMEN o_Gend_Parte_Pregunta_Examen = new T_GEND_PARTE_PREGUNTA_EXAMEN();
                        o_Gend_Parte_Pregunta_Examen.XID_PARTE_PREGUNTA_EXAMEN = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PARTE_PREGUNTA_EXAMEN"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.XID_ROL_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ROL_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.NRO_PARTE_PREG = DataUtil.ObjectToInt(dr["NRO_PARTE_PREG"]);
                        o_Gend_Parte_Pregunta_Examen.PROBLEMATICA = DataUtil.ObjectToString(dr["PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_AUDIO_PROBLEMATICA = DataUtil.ObjectToString(dr["URL_AUDIO_PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        o_Gend_Parte_Pregunta_Examen.URL_AUDIO_PARTE_PREGUNTA = DataUtil.ObjectToString(dr["URL_AUDIO_PARTE_PREGUNTA"]);
                        o_Gend_Parte_Pregunta_Examen.NRO_REPETICION = DataUtil.ObjectToInt(dr["NRO_REPETICION"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_1 = DataUtil.ObjectToString(dr["URL_IMAGEN_1"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_2 = DataUtil.ObjectToString(dr["URL_IMAGEN_2"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_3 = DataUtil.ObjectToString(dr["URL_IMAGEN_3"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_4 = DataUtil.ObjectToString(dr["URL_IMAGEN_4"]);
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_LECTURA = DataUtil.ObjectToInt(dr["TIEMPO_LECTURA"]);
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_PREPARACION = DataUtil.ObjectToInt(dr["TIEMPO_PREPARACION"]);
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_1 = DataUtil.ObjectToString(dr["IMAGEN_1"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_2 = DataUtil.ObjectToString(dr["IMAGEN_2"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_3 = DataUtil.ObjectToString(dr["IMAGEN_3"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_4 = DataUtil.ObjectToString(dr["IMAGEN_4"]);
                        o_Gend_Parte_Pregunta_Examen.AUDIO_PROBLEMATICA = DataUtil.ObjectToString(dr["AUDIO_PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["MULTIMEDIA_ENUNCIADO"]);
                        o_Gend_Parte_Pregunta_Examen.AUDIO_PARTE_PREGUNTA = DataUtil.ObjectToString(dr["AUDIO_PARTE_PREGUNTA"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_1 = DataUtil.ObjectToString(dr["PREGUNTA_1"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_2 = DataUtil.ObjectToString(dr["PREGUNTA_2"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_3 = DataUtil.ObjectToString(dr["PREGUNTA_3"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_4 = DataUtil.ObjectToString(dr["PREGUNTA_4"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_5 = DataUtil.ObjectToString(dr["PREGUNTA_5"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_6 = DataUtil.ObjectToString(dr["PREGUNTA_6"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_1 = DataUtil.XmlToJson(dr["XML_OPCION_1"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_2 = DataUtil.XmlToJson(dr["XML_OPCION_2"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_3 = DataUtil.XmlToJson(dr["XML_OPCION_3"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_4 = DataUtil.XmlToJson(dr["XML_OPCION_4"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_5 = DataUtil.XmlToJson(dr["XML_OPCION_5"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_6 = DataUtil.XmlToJson(dr["XML_OPCION_6"]);
                        o_Gend_Parte_Pregunta_Examen.ID_TIPO_ARCHIVO_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_ARCHIVO_PVE"]);
                        o_Gend_Parte_Pregunta_Examen.FLG_RPTA_INTERACCION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RPTA_INTERACCION"]));
                        o_Gend_Parte_Pregunta_Examen.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Parte_Pregunta_Examen.Add(o_Gend_Parte_Pregunta_Examen);
                    }

                    cn.Close();

                    return l_Gend_Parte_Pregunta_Examen;
                }
            }
        }

        public List<T_GEND_PARTE_PREGUNTA_EXAMEN> prd_Select_Parte_Pregunta_Examen(string XID_PREGUNTA_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEL_PARTE_PREGUNTA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pregunta_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PREGUNTA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Parte_Pregunta_Examen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PARTE_PREGUNTA_EXAMEN> l_Gend_Parte_Pregunta_Examen = new List<T_GEND_PARTE_PREGUNTA_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PARTE_PREGUNTA_EXAMEN o_Gend_Parte_Pregunta_Examen = new T_GEND_PARTE_PREGUNTA_EXAMEN();
                        o_Gend_Parte_Pregunta_Examen.XID_PARTE_PREGUNTA_EXAMEN = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PARTE_PREGUNTA_EXAMEN"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.XID_ROL_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ROL_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Parte_Pregunta_Examen.NRO_PARTE_PREG = DataUtil.ObjectToInt(dr["NRO_PARTE_PREG"]);
                        o_Gend_Parte_Pregunta_Examen.PROBLEMATICA = DataUtil.ObjectToString(dr["PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_AUDIO_PROBLEMATICA = DataUtil.ObjectToString(dr["URL_AUDIO_PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        o_Gend_Parte_Pregunta_Examen.NRO_REPETICION = DataUtil.ObjectToInt(dr["NRO_REPETICION"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_1 = DataUtil.ObjectToString(dr["URL_IMAGEN_1"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_2 = DataUtil.ObjectToString(dr["URL_IMAGEN_2"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_3 = DataUtil.ObjectToString(dr["URL_IMAGEN_3"]);
                        o_Gend_Parte_Pregunta_Examen.URL_IMAGEN_4 = DataUtil.ObjectToString(dr["URL_IMAGEN_4"]);
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_PREPARACION = DataUtil.ObjectToInt(dr["TIEMPO_PREPARACION"]);
                        o_Gend_Parte_Pregunta_Examen.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_1 = DataUtil.ObjectToString(dr["IMAGEN_1"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_2 = DataUtil.ObjectToString(dr["IMAGEN_2"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_3 = DataUtil.ObjectToString(dr["IMAGEN_3"]);
                        o_Gend_Parte_Pregunta_Examen.IMAGEN_4 = DataUtil.ObjectToString(dr["IMAGEN_4"]);
                        o_Gend_Parte_Pregunta_Examen.AUDIO_PROBLEMATICA = DataUtil.ObjectToString(dr["AUDIO_PROBLEMATICA"]);
                        o_Gend_Parte_Pregunta_Examen.MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["MULTIMEDIA_ENUNCIADO"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_1 = DataUtil.ObjectToString(dr["PREGUNTA_1"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_2 = DataUtil.ObjectToString(dr["PREGUNTA_2"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_3 = DataUtil.ObjectToString(dr["PREGUNTA_3"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_4 = DataUtil.ObjectToString(dr["PREGUNTA_4"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_5 = DataUtil.ObjectToString(dr["PREGUNTA_5"]);
                        o_Gend_Parte_Pregunta_Examen.PREGUNTA_6 = DataUtil.ObjectToString(dr["PREGUNTA_6"]);
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_01 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_1"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_02 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_2"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_03 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_3"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_04 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_4"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_05 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_5"]));
                        o_Gend_Parte_Pregunta_Examen.XML_OPCION_06 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_6"]));
                        o_Gend_Parte_Pregunta_Examen.ID_TIPO_ARCHIVO_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_ARCHIVO_PVE"]);
                        o_Gend_Parte_Pregunta_Examen.FLG_RPTA_INTERACCION = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_RPTA_INTERACCION"]));
                        o_Gend_Parte_Pregunta_Examen.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Parte_Pregunta_Examen.Add(o_Gend_Parte_Pregunta_Examen);
                    }

                    cn.Close();

                    return l_Gend_Parte_Pregunta_Examen;
                }
            }
        }
    }
}
