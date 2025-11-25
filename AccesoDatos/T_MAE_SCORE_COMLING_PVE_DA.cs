using AccesoDatos.Base;
using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_MAE_SCORE_COMLING_PVE_DA : BaseConexion
    {
        public List<T_MAE_SCORE_COMLING_PVE> prd_Search_Score_Comling_Pve(T_MAE_SCORE_COMLING_PVE p_Mae_Score_Comling_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SEARCH_SCORE_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Score_Comling_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Score_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Score_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SCORE_COMLING_PVE> l_Mae_Score_Comling_Pve = new List<T_MAE_SCORE_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve = new T_MAE_SCORE_COMLING_PVE();
                        o_Mae_Score_Comling_Pve.XID_SCORE_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SCORE_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Score_Comling_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Score_Comling_Pve.RANGO_MIN = DataUtil.ObjectToInt(dr["RANGO_MIN"]);
                        o_Mae_Score_Comling_Pve.RANGO_MAX = DataUtil.ObjectToInt(dr["RANGO_MAX"]);
                        o_Mae_Score_Comling_Pve.COLOR_FONDO = DataUtil.ObjectToString(dr["COLOR_FONDO"]);
                        o_Mae_Score_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Score_Comling_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Mae_Score_Comling_Pve.Add(o_Mae_Score_Comling_Pve);
                    }

                    cn.Close();

                    return l_Mae_Score_Comling_Pve;
                }
            }
        }

        public T_MAE_SCORE_COMLING_PVE prd_Get_Score_Comling_Pve(string XID_SCORE_COMLING_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_GET_SCORE_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Score_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_SCORE_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Score_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Score_Comling_Pve = new T_MAE_SCORE_COMLING_PVE();
                        o_Mae_Score_Comling_Pve.XID_SCORE_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SCORE_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Score_Comling_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Score_Comling_Pve.RANGO_MIN = DataUtil.ObjectToInt(dr["RANGO_MIN"]);
                        o_Mae_Score_Comling_Pve.RANGO_MAX = DataUtil.ObjectToInt(dr["RANGO_MAX"]);
                        o_Mae_Score_Comling_Pve.COLOR_FONDO = DataUtil.ObjectToString(dr["COLOR_FONDO"]);
                        o_Mae_Score_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Score_Comling_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Score_Comling_Pve(T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_INSERT_SCORE_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Rango_Min", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.RANGO_MIN;
                    cmd.Parameters.Add("In_Rango_Max", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.RANGO_MAX;
                    cmd.Parameters.Add("In_Color_Fondo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Score_Comling_Pve.COLOR_FONDO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Score_Comling_Pve(T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_UPDATE_SCORE_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Score_Comling_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Score_Comling_Pve.XID_SCORE_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Rango_Min", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.RANGO_MIN;
                    cmd.Parameters.Add("In_Rango_Max", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.RANGO_MAX;
                    cmd.Parameters.Add("In_Color_Fondo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Score_Comling_Pve.COLOR_FONDO);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Score_Comling_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Score_Comling_Pve.FEC_ACT;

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

        public List<T_MAE_SCORE_COMLING_PVE> prd_Select_Score_Comling_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ESTRUCTURA_EXAMEN_PVE.PRD_SELECT_SCORE_COMLING_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Score_Comling_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_SCORE_COMLING_PVE> l_Mae_Score_Comling_Pve = new List<T_MAE_SCORE_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_SCORE_COMLING_PVE o_Mae_Score_Comling_Pve = new T_MAE_SCORE_COMLING_PVE();
                        o_Mae_Score_Comling_Pve.XID_SCORE_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SCORE_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Score_Comling_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Score_Comling_Pve.Add(o_Mae_Score_Comling_Pve);
                    }

                    cn.Close();

                    return l_Mae_Score_Comling_Pve;
                }
            }
        }
    }
}
