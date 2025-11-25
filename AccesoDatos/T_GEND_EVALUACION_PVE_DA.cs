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
    public class T_GEND_EVALUACION_PVE_DA : BaseConexion
    {
        public List<T_GEND_EVALUACION_PVE> prd_Search_Evaluacion_Pve(T_GEND_EVALUACION_PVE p_Gend_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SEARCH_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = p_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Evaluacion_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Cod_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Evaluacion_Pve.COD_EVALUACION;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EVALUACION_PVE> l_Gend_Evaluacion_Pve = new List<T_GEND_EVALUACION_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE();
                        o_Gend_Evaluacion_Pve.XID_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EXAMEN_PVE"]); 
                        o_Gend_Evaluacion_Pve.COD_EVALUACION = DataUtil.ObjectToString(dr["COD_EVALUACION"]);
                        o_Gend_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Evaluacion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Evaluacion_Pve.Add(o_Gend_Evaluacion_Pve);
                    }

                    cn.Close();

                    return l_Gend_Evaluacion_Pve;
                }
            }
        }

        public List<T_GEND_EVALUACION_PVE> prd_Search_Banco_Evaluacion_Pve(T_GEND_EVALUACION_PVE p_Gend_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SEARCH_BANK_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = p_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Evaluacion_Pve.DESCRIPCION;
                    cmd.Parameters.Add("In_Cod_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Gend_Evaluacion_Pve.COD_EVALUACION;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EVALUACION_PVE> l_Gend_Evaluacion_Pve = new List<T_GEND_EVALUACION_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE();
                        o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EXAMEN_PVE"]);
                        o_Gend_Evaluacion_Pve.COD_EVALUACION = DataUtil.ObjectToString(dr["COD_EVALUACION"]);
                        o_Gend_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Evaluacion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Evaluacion_Pve.Add(o_Gend_Evaluacion_Pve);
                    }

                    cn.Close();

                    return l_Gend_Evaluacion_Pve;
                }
            }
        }

        public T_GEND_EVALUACION_PVE prd_Get_Evaluacion_Pve(string XID_EVALUACION_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_GET_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Gend_Evaluacion_Pve = new T_GEND_EVALUACION_PVE();
                        o_Gend_Evaluacion_Pve.XID_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EXAMEN_PVE"]);
                        o_Gend_Evaluacion_Pve.COD_EVALUACION = DataUtil.ObjectToString(dr["COD_EVALUACION"]);
                        o_Gend_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Gend_Evaluacion_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Gend_Evaluacion_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_INSERT_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Cod_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.COD_EVALUACION;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_UPDATE_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Gend_Evaluacion_Pve.XID_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.FEC_ACT;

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

        public Dictionary<string, object> prd_MoveAll_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_MOVEALL_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_RemoveAll_Evaluacion_Pve(T_GEND_EVALUACION_PVE o_Gend_Evaluacion_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_REMOVEALL_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Gend_Evaluacion_Pve.FEC_ACT;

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

        public List<T_GEND_EVALUACION_PVE> prd_Select_Evaluacion_Pve(int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_EVALUACION_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EVALUACION_PVE> l_Mae_Evaluacion_Pve = new List<T_GEND_EVALUACION_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_EVALUACION_PVE o_Mae_Evaluacion_Pve = new T_GEND_EVALUACION_PVE();
                        o_Mae_Evaluacion_Pve.XID_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Evaluacion_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Evaluacion_Pve.Add(o_Mae_Evaluacion_Pve);
                    }

                    cn.Close();

                    return l_Mae_Evaluacion_Pve;
                }
            }
        }
    }
}
