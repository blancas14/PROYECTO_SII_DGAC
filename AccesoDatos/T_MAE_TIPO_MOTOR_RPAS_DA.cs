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
    public class T_MAE_TIPO_MOTOR_RPAS_DA : BaseConexion
    {
        public List<T_MAE_TIPO_MOTOR_RPAS> prd_Search_Tipo_Motor_Rpas(T_MAE_TIPO_MOTOR_RPAS p_Mae_Tipo_Motor_Rpas, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_SEARCH_TIPO_MOTOR_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Tipo_Motor_Rpas.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Tipo_Motor_Rpas.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Tipo_Motor_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_MOTOR_RPAS> l_Mae_Tipo_Motor_Rpas = new List<T_MAE_TIPO_MOTOR_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas = new T_MAE_TIPO_MOTOR_RPAS();
                        o_Mae_Tipo_Motor_Rpas.XID_TIPO_MOTOR_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_MOTOR_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Tipo_Motor_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Tipo_Motor_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Tipo_Motor_Rpas.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Mae_Tipo_Motor_Rpas.Add(o_Mae_Tipo_Motor_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Motor_Rpas;
                }
            }
        }

        public T_MAE_TIPO_MOTOR_RPAS prd_Get_Tipo_Motor_Rpas(string XID_TIPO_MOTOR_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_GET_TIPO_MOTOR_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Motor_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_TIPO_MOTOR_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Tipo_Motor_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Tipo_Motor_Rpas = new T_MAE_TIPO_MOTOR_RPAS();
                        o_Mae_Tipo_Motor_Rpas.XID_TIPO_MOTOR_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_MOTOR_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Tipo_Motor_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Tipo_Motor_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Tipo_Motor_Rpas;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Tipo_Motor_Rpas(T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_INSERT_TIPO_MOTOR_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Tipo_Motor_Rpas.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Tipo_Motor_Rpas.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Tipo_Motor_Rpas.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Tipo_Motor_Rpas(T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_UPDATE_TIPO_MOTOR_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Motor_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Tipo_Motor_Rpas.XID_TIPO_MOTOR_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Tipo_Motor_Rpas.DESCRIPCION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Tipo_Motor_Rpas.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Tipo_Motor_Rpas.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Tipo_Motor_Rpas.FEC_ACT;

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

        public List<T_MAE_TIPO_MOTOR_RPAS> prd_Select_Tipo_Motor_Rpas()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_SELECT_TIPO_MOTOR_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Tipo_Motor_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TIPO_MOTOR_RPAS> l_Mae_Tipo_Motor_Rpas = new List<T_MAE_TIPO_MOTOR_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas = new T_MAE_TIPO_MOTOR_RPAS();
                        o_Mae_Tipo_Motor_Rpas.XID_TIPO_MOTOR_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_MOTOR_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Tipo_Motor_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Tipo_Motor_Rpas.Add(o_Mae_Tipo_Motor_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Tipo_Motor_Rpas;
                }
            }
        }
    }
}
