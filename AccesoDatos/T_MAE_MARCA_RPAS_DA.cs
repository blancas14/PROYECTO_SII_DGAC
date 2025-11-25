using Entidades.Helpers;
using Entidades;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AccesoDatos.Base;
using UtilFactoria;
using UtilesWeb;

namespace AccesoDatos
{
    public class T_MAE_MARCA_RPAS_DA : BaseConexion
    {
        public List<T_MAE_MARCA_RPAS> prd_Search_Marca_Rpas(T_MAE_MARCA_RPAS p_Mae_Marca_Rpas, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_SEARCH_MARCA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Marca_Rpas.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Marca_Rpas.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Marca_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MARCA_RPAS> l_Mae_Marca_Rpas = new List<T_MAE_MARCA_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MARCA_RPAS o_Mae_Marca_Rpas = new T_MAE_MARCA_RPAS();
                        o_Mae_Marca_Rpas.XID_MARCA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCA_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Marca_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Marca_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Marca_Rpas.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Mae_Marca_Rpas.Add(o_Mae_Marca_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Marca_Rpas;
                }
            }
        }

        public T_MAE_MARCA_RPAS prd_Get_Marca_Rpas(string XID_MARCA_RPAS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_GET_MARCA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MARCA_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Marca_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_MARCA_RPAS o_Mae_Marca_Rpas = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Marca_Rpas = new T_MAE_MARCA_RPAS();
                        o_Mae_Marca_Rpas.XID_MARCA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCA_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Marca_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Marca_Rpas.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Marca_Rpas;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Marca_Rpas(T_MAE_MARCA_RPAS o_Mae_Marca_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_INSERT_MARCA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Marca_Rpas.DESCRIPCION);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marca_Rpas.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Marca_Rpas.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Marca_Rpas(T_MAE_MARCA_RPAS o_Mae_Marca_Rpas)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_UPDATE_MARCA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Marca_Rpas", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Marca_Rpas.XID_MARCA_RPAS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Mae_Marca_Rpas.DESCRIPCION);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Marca_Rpas.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marca_Rpas.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Marca_Rpas.FEC_ACT;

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

        public List<T_MAE_MARCA_RPAS> prd_Select_Marca_Rpas()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_MANTOS_RPAS.PRD_SELECT_MARCA_RPAS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Marca_Rpas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MARCA_RPAS> l_Mae_Marca_Rpas = new List<T_MAE_MARCA_RPAS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MARCA_RPAS o_Mae_Marca_Rpas = new T_MAE_MARCA_RPAS();
                        o_Mae_Marca_Rpas.XID_MARCA_RPAS = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCA_RPAS"]), VariablesWeb.AuthKey);
                        o_Mae_Marca_Rpas.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Marca_Rpas.Add(o_Mae_Marca_Rpas);
                    }

                    cn.Close();

                    return l_Mae_Marca_Rpas;
                }
            }
        }
    }
}
