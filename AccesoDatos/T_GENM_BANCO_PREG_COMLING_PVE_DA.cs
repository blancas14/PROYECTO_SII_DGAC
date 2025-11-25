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
using Entidades.Base;
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GENM_BANCO_PREG_COMLING_PVE_DA: BaseConexion
    {

        public List<T_GENM_BANCO_PREG_COMLING_PVE> prd_Search_Banco_Preg_Comling_Pve(T_GENM_BANCO_PREG_COMLING_PVE p_Genm_Banco_Preg_Comling_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREG_COMLIN_PVE.PRD_SEARCH_BANCO_PREG_CL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();         
                    cmd.Parameters.Add("In_Pregunta_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_1;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Banco_Preg_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Banco_Preg_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_BANCO_PREG_COMLING_PVE> l_Genm_Banco_Preg_Comling_Pve = new List<T_GENM_BANCO_PREG_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_BANCO_PREG_COMLING_PVE o_Genm_Banco_Preg_Comling_Pve = new T_GENM_BANCO_PREG_COMLING_PVE();
                        o_Genm_Banco_Preg_Comling_Pve.XID_BANCO_PREG_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_BANCO_PREG_COMLING_PVE"]), VariablesWeb.AuthKey);                                      
                        o_Genm_Banco_Preg_Comling_Pve.PREGUNTA_1 = DataUtil.ObjectToString(dr["PREGUNTA_1"]);
                        o_Genm_Banco_Preg_Comling_Pve.PREGUNTA_2 = DataUtil.ObjectToString(dr["PREGUNTA_2"]);
                        o_Genm_Banco_Preg_Comling_Pve.PREGUNTA_3 = DataUtil.ObjectToString(dr["PREGUNTA_3"]);
                        o_Genm_Banco_Preg_Comling_Pve.PREGUNTA_4 = DataUtil.ObjectToString(dr["PREGUNTA_4"]);
                        o_Genm_Banco_Preg_Comling_Pve.XML_OPCION_1 = DataUtil.XmlToJson(dr["XML_OPCION_1"]);
                        o_Genm_Banco_Preg_Comling_Pve.XML_OPCION_2 = DataUtil.XmlToJson(dr["XML_OPCION_2"]);
                        o_Genm_Banco_Preg_Comling_Pve.XML_OPCION_3 = DataUtil.XmlToJson(dr["XML_OPCION_3"]);
                        o_Genm_Banco_Preg_Comling_Pve.XML_OPCION_4 = DataUtil.XmlToJson(dr["XML_OPCION_4"]);
                        o_Genm_Banco_Preg_Comling_Pve.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Genm_Banco_Preg_Comling_Pve.PUNTAJE = DataUtil.ObjectToInt(dr["PUNTAJE"]);
                        o_Genm_Banco_Preg_Comling_Pve.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Genm_Banco_Preg_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Banco_Preg_Comling_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Genm_Banco_Preg_Comling_Pve.Add(o_Genm_Banco_Preg_Comling_Pve);
                    }

                    cn.Close();

                    return l_Genm_Banco_Preg_Comling_Pve;
                }
            }
        }

        public T_GENM_BANCO_PREG_COMLING_PVE prd_Get_Banco_Preg_Comling_Pve(string XID_BANCO_PREG_COMLING_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREG_COMLIN_PVE.PRD_GET_BANCO_PREG_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Banco_Preg_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_BANCO_PREG_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Banco_Preg_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);


                    T_GENM_BANCO_PREG_COMLING_PVE o_Genm_Banco_PregComling_Pve = null;
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Banco_PregComling_Pve = new T_GENM_BANCO_PREG_COMLING_PVE();
                        o_Genm_Banco_PregComling_Pve.XID_BANCO_PREG_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_BANCO_PREG_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Banco_PregComling_Pve.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Genm_Banco_PregComling_Pve.AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["AUDIO_ENUNCIADO"]);
                        o_Genm_Banco_PregComling_Pve.PREGUNTA_1 = DataUtil.ObjectToString(dr["PREGUNTA_1"]);
                        o_Genm_Banco_PregComling_Pve.PREGUNTA_2 = DataUtil.ObjectToString(dr["PREGUNTA_2"]);
                        o_Genm_Banco_PregComling_Pve.PREGUNTA_3 = DataUtil.ObjectToString(dr["PREGUNTA_3"]);
                        o_Genm_Banco_PregComling_Pve.PREGUNTA_4 = DataUtil.ObjectToString(dr["PREGUNTA_4"]);
                        o_Genm_Banco_PregComling_Pve.XML_OPCION_01 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_1"]));
                        o_Genm_Banco_PregComling_Pve.XML_OPCION_02 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_2"]));
                        o_Genm_Banco_PregComling_Pve.XML_OPCION_03 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_3"]));
                        o_Genm_Banco_PregComling_Pve.XML_OPCION_04 = DataUtil.XmlToObject<BEXmlOption>(DataUtil.ObjectToString(dr["XML_OPCION_4"]));
                        o_Genm_Banco_PregComling_Pve.PUNTAJE = DataUtil.ObjectToInt(dr["PUNTAJE"]);
                        o_Genm_Banco_PregComling_Pve.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Genm_Banco_PregComling_Pve.FLG_AUDIO_ENUNCIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_AUDIO_ENUNCIADO"]));
                        o_Genm_Banco_PregComling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Banco_PregComling_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Banco_Preg_Comling_Pve(T_GENM_BANCO_PREG_COMLING_PVE p_Genm_Banco_Preg_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREG_COMLIN_PVE.PRD_INSERT_BANCO_PREG_CL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Url_Audio_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.URL_AUDIO_ENUNCIADO;
                    cmd.Parameters.Add("In_Pregunta_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_1;
                    cmd.Parameters.Add("In_Pregunta_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_2;
                    cmd.Parameters.Add("In_Pregunta_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_3;
                    cmd.Parameters.Add("In_Pregunta_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_4;
                    cmd.Parameters.Add("In_Xml_Opcion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_1);
                    cmd.Parameters.Add("In_Xml_Opcion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_2);
                    cmd.Parameters.Add("In_Xml_Opcion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_3);
                    cmd.Parameters.Add("In_Xml_Opcion_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_4);
                    cmd.Parameters.Add("In_Puntaje", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PUNTAJE;
                    cmd.Parameters.Add("In_Tiempo_Respuesta", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.TIEMPO_RESPUESTA;                                        
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.FEC_REG;
                                      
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

        public Dictionary<string, object> prd_Update_Banco_Preg_Comling_Pve(T_GENM_BANCO_PREG_COMLING_PVE p_Genm_Banco_Preg_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREG_COMLIN_PVE.PRD_UPDATE_BANCO_PREG_CL_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Banco_Preg_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Banco_Preg_Comling_Pve.XID_BANCO_PREG_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Url_Audio_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.URL_AUDIO_ENUNCIADO;
                    cmd.Parameters.Add("In_Pregunta_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_1;
                    cmd.Parameters.Add("In_Pregunta_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_2;
                    cmd.Parameters.Add("In_Pregunta_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_3;
                    cmd.Parameters.Add("In_Pregunta_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PREGUNTA_4;
                    cmd.Parameters.Add("In_Xml_Opcion_1", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_1);
                    cmd.Parameters.Add("In_Xml_Opcion_2", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_2);
                    cmd.Parameters.Add("In_Xml_Opcion_3", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_3);
                    cmd.Parameters.Add("In_Xml_Opcion_4", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.JsonToOuterXml(p_Genm_Banco_Preg_Comling_Pve.XML_OPCION_4);
                    cmd.Parameters.Add("In_Puntaje", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.PUNTAJE;
                    cmd.Parameters.Add("In_Tiempo_Respuesta", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.TIEMPO_RESPUESTA;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Banco_Preg_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = p_Genm_Banco_Preg_Comling_Pve.FEC_ACT;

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
