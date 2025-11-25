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
    public class T_MAE_INSPECTOR_RESOLUCION_DA : BaseConexion
    {
        public List<T_MAE_INSPECTOR_RESOLUCION> prd_Search_Inspector_Resolucion(T_MAE_INSPECTOR_RESOLUCION p_Mae_Inspector_Resolucion, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_SEA_INSPECTOR_RESOLUCION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Inspector_Resolucion.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Inspector_Resolucion.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Inspector_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_INSPECTOR_RESOLUCION> l_Mae_Inspector_Resolucion = new List<T_MAE_INSPECTOR_RESOLUCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion = new T_MAE_INSPECTOR_RESOLUCION();
                        o_Mae_Inspector_Resolucion.XID_INSPECTOR_RESOLUCION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_RESOLUCION"]), VariablesWeb.AuthKey);
                        o_Mae_Inspector_Resolucion.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_Mae_Inspector_Resolucion.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Inspector_Resolucion.DESC_ANO = DataUtil.ObjectToString(dr["DESC_ANO"]);
                        o_Mae_Inspector_Resolucion.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Inspector_Resolucion.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Mae_Inspector_Resolucion.Add(o_Mae_Inspector_Resolucion);
                    }

                    cn.Close();

                    return l_Mae_Inspector_Resolucion;
                }
            }
        }

        public T_MAE_INSPECTOR_RESOLUCION prd_Get_Inspector_Resolucion(string XID_INSPECTOR_RESOLUCION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_GET_INSPECTOR_RESOLUCION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Inspector_Resolucion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_INSPECTOR_RESOLUCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Inspector_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Inspector_Resolucion = new T_MAE_INSPECTOR_RESOLUCION();
                        o_Mae_Inspector_Resolucion.XID_INSPECTOR_RESOLUCION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_RESOLUCION"]), VariablesWeb.AuthKey);
                        o_Mae_Inspector_Resolucion.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_Mae_Inspector_Resolucion.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Inspector_Resolucion.DESC_ANO = DataUtil.ObjectToString(dr["DESC_ANO"]);
                        o_Mae_Inspector_Resolucion.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Inspector_Resolucion;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Inspector_Resolucion(T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_INS_INSPECTOR_RESOLUCION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Inspector_Resolucion.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Inspector_Resolucion.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Inspector_Resolucion.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Inspector_Resolucion.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Inspector_Resolucion(T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_UPD_INSPECTOR_RESOLUCION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Inspector_Resolucion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Inspector_Resolucion.XID_INSPECTOR_RESOLUCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Inspector_Resolucion.DESCRIPCION;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Inspector_Resolucion.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Inspector_Resolucion.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Inspector_Resolucion.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Inspector_Resolucion.FEC_ACT;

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

        public List<T_MAE_INSPECTOR_RESOLUCION> prd_Select_Inspector_Resolucion()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECTOR_DGAC.PRD_SEL_INSPECTOR_RESOLUCION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Inspector_Resolucion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_INSPECTOR_RESOLUCION> l_Mae_Inspector_Resolucion = new List<T_MAE_INSPECTOR_RESOLUCION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INSPECTOR_RESOLUCION o_Mae_Inspector_Resolucion = new T_MAE_INSPECTOR_RESOLUCION();
                        o_Mae_Inspector_Resolucion.XID_INSPECTOR_RESOLUCION = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_INSPECTOR_RESOLUCION"]), VariablesWeb.AuthKey);
                        o_Mae_Inspector_Resolucion.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Inspector_Resolucion.Add(o_Mae_Inspector_Resolucion);
                    }

                    cn.Close();

                    return l_Mae_Inspector_Resolucion;
                }
            }
        }
    }
}
