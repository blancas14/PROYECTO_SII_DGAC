using AccesoDatos.Base;
using Entidades;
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
    public class T_MAE_ESTRUCTURA_PARTE_PVE_DA: BaseConexion
    {
        public List<T_MAE_ESTRUCTURA_PARTE_PVE> prd_Search_Estructura_Parte_Pve(T_MAE_ESTRUCTURA_PARTE_PVE p_Mae_Estructura_Parte_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_ESTRUCTURA_PART_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Estructura_Parte_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("Out_Cur_Estructura_Parte_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estructura_Seccion_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estructura_Preg_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTRUCTURA_PARTE_PVE> l_Mae_Estructura_Parte_Pve = new List<T_MAE_ESTRUCTURA_PARTE_PVE>();
                    List<T_MAE_ESTRUCTURA_SECCION_PVE> l_Mae_Estructura_Seccion_Pve = new List<T_MAE_ESTRUCTURA_SECCION_PVE>();
                    List<T_MAE_ESTRUCTURA_PREGUNTA_PVE> l_Mae_Estructura_Pregunta_Pve = new List<T_MAE_ESTRUCTURA_PREGUNTA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        var o_Mae_Estructura_Pregunta_Pve = new T_MAE_ESTRUCTURA_PREGUNTA_PVE();
                        o_Mae_Estructura_Pregunta_Pve.XID_ESTRUCTURA_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Pregunta_Pve.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Pregunta_Pve.NRO_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA"]);
                        o_Mae_Estructura_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Estructura_Pregunta_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Mae_Estructura_Pregunta_Pve.Add(o_Mae_Estructura_Pregunta_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        var o_Mae_Estructura_Seccion_Pve = new T_MAE_ESTRUCTURA_SECCION_PVE();
                        o_Mae_Estructura_Seccion_Pve.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Seccion_Pve.XID_ESTRUCTURA_PARTE_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PARTE_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Seccion_Pve.NRO_SECCION = DataUtil.ObjectToInt(dr["NRO_SECCION"]);
                        o_Mae_Estructura_Seccion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        //o_Mae_Estructura_Seccion_Pve.ENUNCIADO = DataUtil.ObjectToString(dr["ENUNCIADO"]);
                        //o_Mae_Estructura_Seccion_Pve.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        //o_Mae_Estructura_Seccion_Pve.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Mae_Estructura_Seccion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Estructura_Seccion_Pve.List_Estructura_Pregunta_Pve = l_Mae_Estructura_Pregunta_Pve.Where(x => x.XID_ESTRUCTURA_SECCION_PVE == o_Mae_Estructura_Seccion_Pve.XID_ESTRUCTURA_SECCION_PVE).ToList();
                        l_Mae_Estructura_Seccion_Pve.Add(o_Mae_Estructura_Seccion_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE();
                        o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_PARTE_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PARTE_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Parte_Pve.NRO_PARTE = DataUtil.ObjectToInt(dr["NRO_PARTE"]);
                        o_Mae_Estructura_Parte_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        //o_Mae_Estructura_Parte_Pve.ENUNCIADO = DataUtil.ObjectToString(dr["ENUNCIADO"]);
                        //o_Mae_Estructura_Parte_Pve.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        //o_Mae_Estructura_Parte_Pve.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Mae_Estructura_Parte_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Estructura_Parte_Pve.List_Estructura_Seccion_Pve = l_Mae_Estructura_Seccion_Pve.Where(x => x.XID_ESTRUCTURA_PARTE_PVE == o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_PARTE_PVE).ToList();
                        l_Mae_Estructura_Parte_Pve.Add(o_Mae_Estructura_Parte_Pve);
                    }

                    cn.Close();

                    return l_Mae_Estructura_Parte_Pve;
                }
            }
        }

        public T_MAE_ESTRUCTURA_PARTE_PVE prd_Get_Estructura_Parte_Pve(string XID_ESTRUCTURA_PARTE_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_ESTRUCTURA_PART_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estructura_Parte_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_ESTRUCTURA_PARTE_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Estructura_Parte_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE();
                        o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_PARTE_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PARTE_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Parte_Pve.NRO_PARTE = DataUtil.ObjectToInt(dr["NRO_PARTE"]);
                        o_Mae_Estructura_Parte_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Estructura_Parte_Pve.ENUNCIADO = DataUtil.ObjectToString(dr["ENUNCIADO"]);
                        o_Mae_Estructura_Parte_Pve.URL_MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["URL_MULTIMEDIA_ENUNCIADO"]);
                        o_Mae_Estructura_Parte_Pve.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        o_Mae_Estructura_Parte_Pve.FLG_MULTIMEDIA_ENUNCIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_MULTIMEDIA_ENUNCIADO"]));
                        o_Mae_Estructura_Parte_Pve.FLG_AUDIO_ENUNCIADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_AUDIO_ENUNCIADO"]));
                        o_Mae_Estructura_Parte_Pve.ID_TIPO_ARCHIVO_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_ARCHIVO_PVE"]);
                        o_Mae_Estructura_Parte_Pve.MULTIMEDIA_ENUNCIADO = DataUtil.ObjectToString(dr["MULTIMEDIA_ENUNCIADO"]);
                        o_Mae_Estructura_Parte_Pve.AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["AUDIO_ENUNCIADO"]);
                        o_Mae_Estructura_Parte_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Estructura_Parte_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Estructura_Parte_Pve(T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_ESTRUCTURA_PART_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.ENUNCIADO;
                    cmd.Parameters.Add("In_Url_Multimedia_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.URL_MULTIMEDIA_ENUNCIADO;
                    cmd.Parameters.Add("In_Url_Audio_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.URL_AUDIO_ENUNCIADO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Estructura_Parte_Pve(T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_ESTRUCTURA_PART_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estructura_Parte_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_PARTE_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.ENUNCIADO;
                    cmd.Parameters.Add("In_Url_Multimedia_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.URL_MULTIMEDIA_ENUNCIADO;
                    cmd.Parameters.Add("In_Url_Audio_Enunciado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.URL_AUDIO_ENUNCIADO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Estructura_Parte_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Estructura_Parte_Pve.FEC_ACT;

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

        public List<T_MAE_ESTRUCTURA_PARTE_PVE> prd_Select_Estructura_Parte_Pve(string XID_ESTRUCTURA_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SELECT_ESTRUCTURA_PART_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estructura_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_ESTRUCTURA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Estructura_Parte_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estructura_Seccion_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estructura_Preg_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ESTRUCTURA_PARTE_PVE> l_Mae_Estructura_Parte_Pve = new List<T_MAE_ESTRUCTURA_PARTE_PVE>();
                    List<T_MAE_ESTRUCTURA_SECCION_PVE> l_Mae_Estructura_Seccion_Pve = new List<T_MAE_ESTRUCTURA_SECCION_PVE>();
                    List<T_MAE_ESTRUCTURA_PREGUNTA_PVE> l_Mae_Estructura_Pregunta_Pve = new List<T_MAE_ESTRUCTURA_PREGUNTA_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ESTRUCTURA_PREGUNTA_PVE o_Mae_Estructura_Pregunta_Pve = new T_MAE_ESTRUCTURA_PREGUNTA_PVE();
                        o_Mae_Estructura_Pregunta_Pve.XID_ESTRUCTURA_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Pregunta_Pve.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Pregunta_Pve.NRO_PREGUNTA = DataUtil.ObjectToInt(dr["NRO_PREGUNTA"]);
                        o_Mae_Estructura_Pregunta_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Estructura_Pregunta_Pve.ID_FORMATO_PREGUNTA_PVE = DataUtil.ObjectToInt(dr["ID_FORMATO_PREGUNTA_PVE"]);
                        o_Mae_Estructura_Pregunta_Pve.DESC_FORMATO_PREGUNTA = DataUtil.ObjectToString(dr["DESC_FORMATO_PREGUNTA"]);
                        o_Mae_Estructura_Pregunta_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Mae_Estructura_Pregunta_Pve.Add(o_Mae_Estructura_Pregunta_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ESTRUCTURA_SECCION_PVE o_Mae_Estructura_Seccion_Pve = new T_MAE_ESTRUCTURA_SECCION_PVE();
                        o_Mae_Estructura_Seccion_Pve.XID_ESTRUCTURA_SECCION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_SECCION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Seccion_Pve.XID_ESTRUCTURA_PARTE_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PARTE_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Seccion_Pve.NRO_SECCION = DataUtil.ObjectToInt(dr["NRO_SECCION"]);
                        o_Mae_Estructura_Seccion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Estructura_Seccion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Estructura_Seccion_Pve.List_Estructura_Pregunta_Pve = l_Mae_Estructura_Pregunta_Pve.Where(x => x.XID_ESTRUCTURA_SECCION_PVE == o_Mae_Estructura_Seccion_Pve.XID_ESTRUCTURA_SECCION_PVE).ToList();
                        l_Mae_Estructura_Seccion_Pve.Add(o_Mae_Estructura_Seccion_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ESTRUCTURA_PARTE_PVE o_Mae_Estructura_Parte_Pve = new T_MAE_ESTRUCTURA_PARTE_PVE();
                        o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_PARTE_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PARTE_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Estructura_Parte_Pve.NRO_PARTE = DataUtil.ObjectToInt(dr["NRO_PARTE"]);
                        o_Mae_Estructura_Parte_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Estructura_Parte_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Estructura_Parte_Pve.List_Estructura_Seccion_Pve = l_Mae_Estructura_Seccion_Pve.Where(x => x.XID_ESTRUCTURA_PARTE_PVE == o_Mae_Estructura_Parte_Pve.XID_ESTRUCTURA_PARTE_PVE).ToList();
                        l_Mae_Estructura_Parte_Pve.Add(o_Mae_Estructura_Parte_Pve);
                    }

                    cn.Close();

                    return l_Mae_Estructura_Parte_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Order_Estructura_Parte_Pve(List<T_MAE_ESTRUCTURA_PARTE_PVE> l_Mae_Estructura_Parte_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_ORDER_ESTRUCTURA_PARTE_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Xml_Estructura_Parte_Pve", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(l_Mae_Estructura_Parte_Pve, VariablesWeb.AuthKey));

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
