using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_EVIDENCIA_OACI_DA : BaseConexion
    {
        public List<T_MAE_EVIDENCIA_OACI> prd_Search_Evidencia_Oaci(T_MAE_EVIDENCIA_OACI p_Mae_Evidencia_Oaci, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SEARCH_EVIDENCIA_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Evidencia_Oaci.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Evidencia_Oaci.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Evidencia_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_EVIDENCIA_OACI> l_Mae_Evidencia_Oaci = new List<T_MAE_EVIDENCIA_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_EVIDENCIA_OACI o_Mae_Evidencia_Oaci = new T_MAE_EVIDENCIA_OACI();
                        o_Mae_Evidencia_Oaci.XID_EVIDENCIA_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVIDENCIA_OACI"]), VariablesWeb.AuthKey);
                        o_Mae_Evidencia_Oaci.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Evidencia_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Evidencia_Oaci.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
                        l_Mae_Evidencia_Oaci.Add(o_Mae_Evidencia_Oaci);
                    }

                    cn.Close();

                    return l_Mae_Evidencia_Oaci;
                }
            }
        }

        public T_MAE_EVIDENCIA_OACI prd_Get_Evidencia_Oaci(string XID_EVIDENCIA_OACI)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_GET_EVIDENCIA_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evidencia_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EVIDENCIA_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evidencia_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_EVIDENCIA_OACI o_Mae_Evidencia_Oaci = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Evidencia_Oaci = new T_MAE_EVIDENCIA_OACI();
                        o_Mae_Evidencia_Oaci.XID_EVIDENCIA_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVIDENCIA_OACI"]), VariablesWeb.AuthKey);
                        o_Mae_Evidencia_Oaci.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Evidencia_Oaci.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Evidencia_Oaci;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Evidencia_Oaci(T_MAE_EVIDENCIA_OACI o_Mae_Evidencia_Oaci)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_INSERT_EVIDENCIA_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Mae_Evidencia_Oaci.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Evidencia_Oaci.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Evidencia_Oaci.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Evidencia_Oaci(T_MAE_EVIDENCIA_OACI o_Mae_Evidencia_Oaci)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_UPDATE_EVIDENCIA_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evidencia_Oaci", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Evidencia_Oaci.XID_EVIDENCIA_OACI, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Mae_Evidencia_Oaci.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Evidencia_Oaci.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Evidencia_Oaci.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Evidencia_Oaci.FEC_ACT;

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

        public List<T_MAE_EVIDENCIA_OACI> prd_Select_Evidencia_Oaci()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INFORME_OACI_V2.PRD_SELECT_EVIDENCIA_OACI", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Evidencia_Oaci", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_EVIDENCIA_OACI> l_Mae_Evidencia_Oaci = new List<T_MAE_EVIDENCIA_OACI>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_EVIDENCIA_OACI o_Mae_Evidencia_Oaci = new T_MAE_EVIDENCIA_OACI();
                        o_Mae_Evidencia_Oaci.XID_EVIDENCIA_OACI = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVIDENCIA_OACI"]), VariablesWeb.AuthKey);
                        o_Mae_Evidencia_Oaci.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Evidencia_Oaci.Add(o_Mae_Evidencia_Oaci);
                    }

                    cn.Close();

                    return l_Mae_Evidencia_Oaci;
                }
            }
        }
    }
}
