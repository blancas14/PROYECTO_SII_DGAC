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
using AccesoDatos.Base;

namespace AccesoDatos
{
    public class T_MAE_ARCHIVO_EXAMEN_PVE_DA : BaseConexion
    {
        public List<T_MAE_ARCHIVO_EXAMEN_PVE> prd_Search_Archivo_Examen_Pve(T_MAE_ARCHIVO_EXAMEN_PVE p_Mae_Archivo_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_SEARCH_ARCHIVO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Archivo_Examen_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = p_Mae_Archivo_Examen_Pve.ID_TIPO_ARCHIVO_PVE;
                    cmd.Parameters.Add("In_P_Id_Archivo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.StringToInt(CShrapEncryption.DecryptStringReturnNull(p_Mae_Archivo_Examen_Pve.XID_ARCHIVO_EXAMEN_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Archivo_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_ARCHIVO_EXAMEN_PVE> l_Mae_Archivo_Examen_Pve = new List<T_MAE_ARCHIVO_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE();
                        o_Mae_Archivo_Examen_Pve.XID_ARCHIVO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ARCHIVO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Archivo_Examen_Pve.ID_TIPO_ARCHIVO_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_ARCHIVO_PVE"]);
                        o_Mae_Archivo_Examen_Pve.XP_ID_ARCHIVO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["P_ID_ARCHIVO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Archivo_Examen_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Archivo_Examen_Pve.TAMANO = DataUtil.ObjectToInt(dr["TAMANO"]);
                        o_Mae_Archivo_Examen_Pve.URL_ARCHIVO = DataUtil.ObjectToString(dr["URL_ARCHIVO"]);
                        o_Mae_Archivo_Examen_Pve.DESC_TIPO_ARCHIVO_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_ARCHIVO_PVE"]);
                        o_Mae_Archivo_Examen_Pve.XFEC_REG = DataUtil.ObjectToString(dr["FEC_REG"]);
                        o_Mae_Archivo_Examen_Pve.XFEC_ACT = DataUtil.ObjectToString(dr["FEC_ACT"]);
                        o_Mae_Archivo_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Archivo_Examen_Pve.FLG_FOLDER_PADRE = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_FOLDER_PADRE"]));
                        l_Mae_Archivo_Examen_Pve.Add(o_Mae_Archivo_Examen_Pve);
                    }

                    cn.Close();

                    return l_Mae_Archivo_Examen_Pve;
                }
            }
        }

        public T_MAE_ARCHIVO_EXAMEN_PVE prd_Get_Archivo_Examen_Pve(string XID_ARCHIVO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_GET_ARCHIVO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Archivo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_ARCHIVO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Archivo_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Archivo_Examen_Pve = new T_MAE_ARCHIVO_EXAMEN_PVE();
                        o_Mae_Archivo_Examen_Pve.XID_ARCHIVO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ARCHIVO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Archivo_Examen_Pve.ID_TIPO_ARCHIVO_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_ARCHIVO_PVE"]);
                        o_Mae_Archivo_Examen_Pve.XP_ID_ARCHIVO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["P_ID_ARCHIVO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Archivo_Examen_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Archivo_Examen_Pve.TAMANO = DataUtil.ObjectToInt(dr["TAMANO"]);
                        o_Mae_Archivo_Examen_Pve.URL_ARCHIVO = DataUtil.ObjectToString(dr["URL_ARCHIVO"]);
                        o_Mae_Archivo_Examen_Pve.DESC_TIPO_ARCHIVO_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_ARCHIVO_PVE"]);
                        o_Mae_Archivo_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Archivo_Examen_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Archivo_Examen_Pve(T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_INSERT_ARCHIVO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Archivo_Examen_Pve", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.ID_TIPO_ARCHIVO_PVE;
                    cmd.Parameters.Add("In_P_Id_Archivo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.StringToInt(CShrapEncryption.DecryptStringReturnNull(o_Mae_Archivo_Examen_Pve.XP_ID_ARCHIVO_EXAMEN_PVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Tamano", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.TAMANO;
                    cmd.Parameters.Add("In_Url_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.URL_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.FEC_REG;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("data", CShrapEncryption.EncryptString(DataUtil.ObjectToString(cmd.Parameters[2].Value), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Update_Archivo_Examen_Pve(T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_UPDATE_ARCHIVO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Archivo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Archivo_Examen_Pve.XID_ARCHIVO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.ID_TIPO_ARCHIVO_PVE;
                    cmd.Parameters.Add("In_P_Id_Archivo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Archivo_Examen_Pve.XP_ID_ARCHIVO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Tamano", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.TAMANO;
                    cmd.Parameters.Add("In_Url_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.URL_ARCHIVO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.FEC_ACT;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", DataUtil.StringToBool(DataUtil.ObjectToString(cmd.Parameters[0].Value)));
                    result.Add("message", DataUtil.ObjectToString(cmd.Parameters[1].Value));
                    result.Add("data", o_Mae_Archivo_Examen_Pve.XID_ARCHIVO_EXAMEN_PVE);

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_Delete_Archivo_Examen_Pve(T_MAE_ARCHIVO_EXAMEN_PVE o_Mae_Archivo_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_DELETE_ARCHIVO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Archivo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Archivo_Examen_Pve.XID_ARCHIVO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Archivo_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.ID_TIPO_ARCHIVO_PVE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Archivo_Examen_Pve.FEC_ACT;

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
