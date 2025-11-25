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
    public class T_MAE_CATEGORIA_RPAS_PVE_DA : BaseConexion
    {
        public List<T_MAE_CATEGORIA_RPAS_PVE> prd_Search_Categoria_RPAS_Pve(T_MAE_CATEGORIA_RPAS_PVE p_Mae_Categoria_RPAS_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_SEARCH_CATEGORIA_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Cod_Categoria_RPAS", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Categoria_RPAS_Pve.COD_CATEGORIA_RPAS;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Categoria_RPAS_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Categoria_RPAS_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Categoria_RPAS_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_RPAS_PVE> l_Mae_Categoria_RPAS_Pve = new List<T_MAE_CATEGORIA_RPAS_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_RPAS_PVE o_Mae_Categoria_RPAS_Pve = new T_MAE_CATEGORIA_RPAS_PVE();
                        o_Mae_Categoria_RPAS_Pve.XID_CATEGORIA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Categoria_RPAS_Pve.COD_CATEGORIA_RPAS = DataUtil.ObjectToString(dr["COD_CATEGORIA_RPAS"]);
                        o_Mae_Categoria_RPAS_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Categoria_RPAS_Pve.NOTA_APROBATORIA = DataUtil.ObjectToInt(dr["NOTA_APROBATORIA"]);
                        o_Mae_Categoria_RPAS_Pve.ANOTACION = DataUtil.ObjectToString(dr["ANOTACION"]);
                        o_Mae_Categoria_RPAS_Pve.TIEMPO_TOTAL = DataUtil.ObjectToInt(dr["TIEMPO_TOTAL"]);
                        o_Mae_Categoria_RPAS_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Categoria_RPAS_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[6].Value));
                        l_Mae_Categoria_RPAS_Pve.Add(o_Mae_Categoria_RPAS_Pve);
                    }

                    cn.Close();

                    return l_Mae_Categoria_RPAS_Pve;
                }
            }
        }

        public T_MAE_CATEGORIA_RPAS_PVE prd_Get_Categoria_RPAS_Pve(string XID_CATEGORIA_RPAS_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_GET_CATEGORIA_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Categoria_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_CATEGORIA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Categoria_RPAS_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_CATEGORIA_RPAS_PVE o_Mae_Categoria_RPAS_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Categoria_RPAS_Pve = new T_MAE_CATEGORIA_RPAS_PVE();
                        o_Mae_Categoria_RPAS_Pve.XID_CATEGORIA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Categoria_RPAS_Pve.COD_CATEGORIA_RPAS = DataUtil.ObjectToString(dr["COD_CATEGORIA_RPAS"]);
                        o_Mae_Categoria_RPAS_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Categoria_RPAS_Pve.NOTA_APROBATORIA = DataUtil.ObjectToInt(dr["NOTA_APROBATORIA"]);
                        o_Mae_Categoria_RPAS_Pve.ANOTACION = DataUtil.ObjectToString(dr["ANOTACION"]);
                        o_Mae_Categoria_RPAS_Pve.TIEMPO_TOTAL = DataUtil.ObjectToInt(dr["TIEMPO_TOTAL"]);
                        o_Mae_Categoria_RPAS_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Categoria_RPAS_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Categoria_RPAS_Pve(T_MAE_CATEGORIA_RPAS_PVE o_Mae_Categoria_RPAS_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_INSERT_CATEGORIA_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Mae_Categoria_RPAS_Pve.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Nota_Aprobatoria", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.NOTA_APROBATORIA;
                    cmd.Parameters.Add("in_Anotacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.ANOTACION;
                    cmd.Parameters.Add("In_Tiempo_Total", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.TIEMPO_TOTAL;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Categoria_RPAS_Pve(T_MAE_CATEGORIA_RPAS_PVE o_Mae_Categoria_RPAS_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_UPDATE_CATEGORIA_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Categoria_RPAS_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Categoria_RPAS_Pve.XID_CATEGORIA_RPAS_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Mae_Categoria_RPAS_Pve.DESCRIPCION).ToUpper();
                    cmd.Parameters.Add("In_Nota_Aprobatoria", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.NOTA_APROBATORIA;
                    cmd.Parameters.Add("in_Anotacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.ANOTACION;
                    cmd.Parameters.Add("In_Tiempo_Total", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.TIEMPO_TOTAL;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Categoria_RPAS_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Categoria_RPAS_Pve.FEC_ACT;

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

        public List<T_MAE_CATEGORIA_RPAS_PVE> prd_Select_Categoria_RPAS_Pve()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_BANCO_PREGUNTA_RPAS_PVE.PRD_SELECT_CATEGORIA_RPAS_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Categoria_RPAS_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CATEGORIA_RPAS_PVE> l_Mae_Categoria_RPAS_Pve = new List<T_MAE_CATEGORIA_RPAS_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CATEGORIA_RPAS_PVE o_Mae_Categoria_RPAS_Pve = new T_MAE_CATEGORIA_RPAS_PVE();
                        o_Mae_Categoria_RPAS_Pve.XID_CATEGORIA_RPAS_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CATEGORIA_RPAS_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Categoria_RPAS_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Categoria_RPAS_Pve.Add(o_Mae_Categoria_RPAS_Pve);
                    }

                    cn.Close();

                    return l_Mae_Categoria_RPAS_Pve;
                }
            }
        }
    }
}
