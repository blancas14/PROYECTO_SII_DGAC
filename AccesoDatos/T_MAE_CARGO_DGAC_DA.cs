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
    public class T_MAE_CARGO_DGAC_DA : BaseConexion
    {
        public List<T_MAE_CARGO_DGAC> PRD_PAG_CARGO_DGAC(T_MAE_CARGO_DGAC p_Mae_Cargo_DGAC, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_PAG_CARGO_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Cargo_DGAC.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Cargo_DGAC.FLG_ESTADO);
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARGO_DGAC> l_MAE_CARGO_DGAC = new List<T_MAE_CARGO_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARGO_DGAC o_T_MAE_CARGO_DGAC = new T_MAE_CARGO_DGAC();
                        o_T_MAE_CARGO_DGAC.XID_CARGO_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CARGO_DGAC"]), VariablesWeb.AuthKey);
                        o_T_MAE_CARGO_DGAC.ID_CARGO_DGAC = DataUtil.ObjectToInt32(dr["ID_CARGO_DGAC"]);
                        o_T_MAE_CARGO_DGAC.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_T_MAE_CARGO_DGAC.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_T_MAE_CARGO_DGAC.TotalVirtual = DataUtil.ObjectToInt(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_MAE_CARGO_DGAC.Add(o_T_MAE_CARGO_DGAC);
                    }

                    cn.Close();
                    return l_MAE_CARGO_DGAC;
                }
            }
        }

        public T_MAE_CARGO_DGAC PRD_DET_CARGO_DGAC(T_MAE_CARGO_DGAC o_MAE_CARGO_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_DET_CARGO_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cargo_Dgac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_CARGO_DGAC.XID_CARGO_DGAC.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Cargo_Dgac", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_MAE_CARGO_DGAC obj_TMAE_CARGO_DGAC = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TMAE_CARGO_DGAC = new T_MAE_CARGO_DGAC();
                        obj_TMAE_CARGO_DGAC.ID_CARGO_DGAC = 0;
                        obj_TMAE_CARGO_DGAC.XID_CARGO_DGAC = CShrapEncryption.EncryptString(dr["ID_CARGO_DGAC"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TMAE_CARGO_DGAC.ID_TIPO_CARGO_DGAC = DataUtil.ObjectToInt(dr["ID_TIPO_CARGO_DGAC"]);
                        obj_TMAE_CARGO_DGAC.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        obj_TMAE_CARGO_DGAC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                    }

                    cn.Close();
                    return obj_TMAE_CARGO_DGAC;

                }
            }
        }

        public Dictionary<string, object> PRD_INSERT_CARGO_DGAC(T_MAE_CARGO_DGAC o_TMAE_CARGO_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_INSERT_CARGO_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Tipo_Cargo_Dgac", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.ID_TIPO_CARGO_DGAC;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_CARGO_DGAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> PRD_UPDATE_CARGO_DGAC(T_MAE_CARGO_DGAC o_TMAE_CARGO_DGAC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_UPDATE_CARGO_DGAC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Cargo_Dgac", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TMAE_CARGO_DGAC.XID_CARGO_DGAC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Cargo_Dgac", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.ID_TIPO_CARGO_DGAC;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TMAE_CARGO_DGAC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TMAE_CARGO_DGAC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_MAE_CARGO_DGAC> PRD_SEL_CARGO_DGAC()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERSONAL_DGAC.PRD_SEL_CARGO_DGAC", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Cargo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CARGO_DGAC> l_MAE_CARGO_DGAC = new List<T_MAE_CARGO_DGAC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CARGO_DGAC o_T_MAE_CARGO_DGAC = new T_MAE_CARGO_DGAC();
                        o_T_MAE_CARGO_DGAC.XID_CARGO_DGAC = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CARGO_DGAC"]), VariablesWeb.AuthKey);
                        o_T_MAE_CARGO_DGAC.ID_CARGO_DGAC = DataUtil.ObjectToInt(dr["ID_CARGO_DGAC"]);
                        o_T_MAE_CARGO_DGAC.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_T_MAE_CARGO_DGAC.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_MAE_CARGO_DGAC.Add(o_T_MAE_CARGO_DGAC);
                    }

                    cn.Close();
                    return l_MAE_CARGO_DGAC;
                }
            }
        }
    }
}
