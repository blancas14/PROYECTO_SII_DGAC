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
    public class T_GENM_VERSION_EXAMEN_PVE_DA : BaseConexion
    {
        public List<T_GENM_VERSION_EXAMEN_PVE> prd_Search_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE p_Genm_Version_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_VERSION_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Examen_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Genm_Version_Examen_Pve.XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Version_Examen_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("Out_Cur_Version_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_VERSION_EXAMEN_PVE> l_Genm_Version_Examen_Pve = new List<T_GENM_VERSION_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve = new T_GENM_VERSION_EXAMEN_PVE();
                        o_Genm_Version_Examen_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Version_Examen_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Version_Examen_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Version_Examen_Pve.FLG_VALIDADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_VALIDADO"]));
                        o_Genm_Version_Examen_Pve.FLG_ALEATORIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ALEATORIO"]));
                        o_Genm_Version_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Version_Examen_Pve.Add(o_Genm_Version_Examen_Pve);
                    }

                    cn.Close();

                    return l_Genm_Version_Examen_Pve;
                }
            }
        }

        public T_GENM_VERSION_EXAMEN_PVE prd_Get_Version_Examen_Pve(string XID_VERSION_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_VERSION_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Version_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_VERSION_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Version_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pregunta_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve = null;
                    List<T_GENM_PREGUNTA_EXAMEN_PVE> l_Genm_Pregunta_Examen_Pve = new List<T_GENM_PREGUNTA_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PREGUNTA_EXAMEN_PVE o_Genm_Pregunta_Examen_Pve = new T_GENM_PREGUNTA_EXAMEN_PVE();
                        o_Genm_Pregunta_Examen_Pve.XID_PREGUNTA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PREGUNTA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Pregunta_Examen_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Pregunta_Examen_Pve.XID_ESTRUCTURA_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Pregunta_Examen_Pve.ENUNCIADO = DataUtil.ObjectToString(dr["ENUNCIADO"]);
                        //o_Genm_Pregunta_Examen_Pve.PROBLEMATICA = DataUtil.ObjectToString(dr["PROBLEMATICA"]);
                        //o_Genm_Pregunta_Examen_Pve.URL_AUDIO_ENUNCIADO = DataUtil.ObjectToString(dr["URL_AUDIO_ENUNCIADO"]);
                        //o_Genm_Pregunta_Examen_Pve.URL_AUDIO_PROBLEMATICA = DataUtil.ObjectToString(dr["URL_AUDIO_PROBLEMATICA"]);
                        //o_Genm_Pregunta_Examen_Pve.URL_IMAGEN_1 = DataUtil.ObjectToString(dr["URL_IMAGEN_1"]);
                        //o_Genm_Pregunta_Examen_Pve.URL_IMAGEN_2 = DataUtil.ObjectToString(dr["URL_IMAGEN_2"]);
                        //o_Genm_Pregunta_Examen_Pve.URL_IMAGEN_3 = DataUtil.ObjectToString(dr["URL_IMAGEN_3"]);
                        //o_Genm_Pregunta_Examen_Pve.URL_IMAGEN_4 = DataUtil.ObjectToString(dr["URL_IMAGEN_4"]);
                        //o_Genm_Pregunta_Examen_Pve.TIEMPO_PREPARACION = DataUtil.ObjectToInt(dr["TIEMPO_PREPARACION"]);
                        //o_Genm_Pregunta_Examen_Pve.TIEMPO_RESPUESTA = DataUtil.ObjectToInt(dr["TIEMPO_RESPUESTA"]);
                        o_Genm_Pregunta_Examen_Pve.DESC_FORMATO_PREGUNTA = DataUtil.ObjectToString(dr["DESC_FORMATO_PREGUNTA"]);
                        o_Genm_Pregunta_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Pregunta_Examen_Pve.Add(o_Genm_Pregunta_Examen_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Version_Examen_Pve = new T_GENM_VERSION_EXAMEN_PVE();
                        o_Genm_Version_Examen_Pve.XID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Version_Examen_Pve.XID_EXAMEN_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Version_Examen_Pve.XID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Version_Examen_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Version_Examen_Pve.FLG_VALIDADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_VALIDADO"]));
                        o_Genm_Version_Examen_Pve.FLG_ALEATORIO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ALEATORIO"]));
                        o_Genm_Version_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Version_Examen_Pve.Lista_Genm_Pregunta_Examen_Pve = l_Genm_Pregunta_Examen_Pve;
                    }

                    cn.Close();

                    return o_Genm_Version_Examen_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_VERSION_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Examen_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Version_Examen_Pve.XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Version_Examen_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Version_Examen_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_VERSION_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Version_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Version_Examen_Pve.XID_VERSION_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Version_Examen_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Version_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Version_Examen_Pve.FEC_ACT;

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

        public Dictionary<string, object> prd_Lock_Version_Examen_Pve(T_GENM_VERSION_EXAMEN_PVE o_Genm_Version_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_LOCK_VERSION_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Version_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Version_Examen_Pve.XID_VERSION_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Version_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Version_Examen_Pve.FEC_ACT;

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
