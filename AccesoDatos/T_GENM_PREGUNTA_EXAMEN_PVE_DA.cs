using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PREGUNTA_EXAMEN_PVE_DA : BaseConexion
    {
        public T_GENM_PREGUNTA_EXAMEN_PVE prd_Get_Pregunta_Examen_Pve(string XID_PREGUNTA_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_PREGUNTA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pregunta_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_PREGUNTA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Pregunta_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Pregunta_Examen_Pve = new T_GENM_PREGUNTA_EXAMEN_PVE();
                        o_Genm_Pregunta_Examen_Pve.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Pregunta_Examen_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Pregunta_Examen_Pve.XID_ESTRUCTURA_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Pregunta_Examen_Pve.ENUNCIADO = DataUtil.ObjectToString(dr["ENUNCIADO"]);
                        o_Genm_Pregunta_Examen_Pve.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Genm_Pregunta_Examen_Pve.FLG_AUDIO_ENUNCIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_AUDIO_ENUNCIADO"]));
                        o_Genm_Pregunta_Examen_Pve.AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["AUDIO_ENUNCIADO"]);
                        o_Genm_Pregunta_Examen_Pve.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        o_Genm_Pregunta_Examen_Pve.MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["MULTIMEDIA_ENUNCIADO"]);
                        o_Genm_Pregunta_Examen_Pve.FLG_MULTIMEDIA_ENUNCIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_MULTIMEDIA_ENUNCIADO"]));
                        o_Genm_Pregunta_Examen_Pve.ID_TIPO_ARCHIVO_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_ARCHIVO_PVE"]);
                        o_Genm_Pregunta_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Pregunta_Examen_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Pregunta_Examen_Pve(T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_PREGUNTA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Version_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Pregunta_Examen_Pve.XID_VERSION_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estructura_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Pregunta_Examen_Pve.XID_ESTRUCTURA_PREGUNTA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Formato_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.ID_FORMATO_PREGUNTA_PVE;
                    cmd.Parameters.Add("In_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.ENUNCIADO;
                    cmd.Parameters.Add("In_Url_Audio_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.URL_AUDIO_ENUNCIADO;
                    cmd.Parameters.Add("In_Url_Multimedia_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.URL_MULTIMEDIA_ENUNCIADO;
                    cmd.Parameters.Add("In_Xml_Parte_Pregunta_Examen", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Pregunta_Examen_Pve.List_Parte_Pregunta_Examen, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Pregunta_Examen_Pve(T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_PREGUNTA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pregunta_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Pregunta_Examen_Pve.XID_PREGUNTA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Version_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Pregunta_Examen_Pve.XID_VERSION_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estructura_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Pregunta_Examen_Pve.XID_ESTRUCTURA_PREGUNTA_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Formato_Pregunta_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.ID_FORMATO_PREGUNTA_PVE;
                    cmd.Parameters.Add("In_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Genm_Pregunta_Examen_Pve.ENUNCIADO);
                    cmd.Parameters.Add("In_Url_Audio_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.URL_AUDIO_ENUNCIADO;
                    cmd.Parameters.Add("In_Url_Multimedia_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.URL_MULTIMEDIA_ENUNCIADO;
                    cmd.Parameters.Add("In_Xml_Parte_Pregunta_Examen", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(o_Genm_Pregunta_Examen_Pve.List_Parte_Pregunta_Examen, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Pregunta_Examen_Pve.FEC_ACT;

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
    }
}
