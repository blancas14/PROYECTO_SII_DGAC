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
    public class T_MAE_TURNO_EXAMEN_PVE_DA : BaseConexion
    {
        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Search_Turno_Examen_Pve(T_MAE_TURNO_EXAMEN_PVE p_Mae_Turno_Examen_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SEARCH_TURNO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = p_Mae_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Turno_Examen_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Turno_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TURNO_EXAMEN_PVE> l_Mae_Turno_Examen_Pve = new List<T_MAE_TURNO_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE();
                        o_Mae_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EXAMEN_PVE"]);
                        o_Mae_Turno_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Mae_Turno_Examen_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Mae_Turno_Examen_Pve.TIEMPO_TOTAL = DataUtil.ObjectToInt(dr["TIEMPO_TOTAL"]);
                        o_Mae_Turno_Examen_Pve.CAPACIDAD = DataUtil.ObjectToInt(dr["CAPACIDAD"]);
                        o_Mae_Turno_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Turno_Examen_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Mae_Turno_Examen_Pve.Add(o_Mae_Turno_Examen_Pve);
                    }

                    cn.Close();

                    return l_Mae_Turno_Examen_Pve;
                }
            }
        }

        public T_MAE_TURNO_EXAMEN_PVE prd_Get_Turno_Examen_Pve(string XID_TURNO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_GET_TURNO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Turno_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_TURNO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Turno_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE();
                        o_Mae_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_TIPO_EXAMEN_PVE"]);
                        o_Mae_Turno_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Mae_Turno_Examen_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Mae_Turno_Examen_Pve.TIEMPO_TOTAL = DataUtil.ObjectToInt(dr["TIEMPO_TOTAL"]);
                        o_Mae_Turno_Examen_Pve.CAPACIDAD = DataUtil.ObjectToInt(dr["CAPACIDAD"]);
                        o_Mae_Turno_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Turno_Examen_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Turno_Examen_Pve(T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_INSERT_TURNO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Hora_Inicial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.HORA_INICIAL;
                    cmd.Parameters.Add("In_Tiempo_Total", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.TIEMPO_TOTAL;
                    cmd.Parameters.Add("In_Capacidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.CAPACIDAD;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Turno_Examen_Pve(T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_UPDATE_TURNO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Turno_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Hora_Inicial", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.HORA_INICIAL;
                    cmd.Parameters.Add("In_Tiempo_Total", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.TIEMPO_TOTAL;
                    cmd.Parameters.Add("In_Capacidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.CAPACIDAD;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Turno_Examen_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Turno_Examen_Pve.FEC_ACT;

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

        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Select_Turno_Examen_Pve(int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_TURNO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("Out_Cur_Turno_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TURNO_EXAMEN_PVE> l_Mae_Turno_Examen_Pve = new List<T_MAE_TURNO_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE();
                        o_Mae_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Turno_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Mae_Turno_Examen_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Mae_Turno_Examen_Pve.TIEMPO_TOTAL = DataUtil.ObjectToInt(dr["TIEMPO_TOTAL"]);
                        o_Mae_Turno_Examen_Pve.CAPACIDAD = DataUtil.ObjectToInt(dr["CAPACIDAD"]);
                        o_Mae_Turno_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Mae_Turno_Examen_Pve.Add(o_Mae_Turno_Examen_Pve);
                    }

                    cn.Close();

                    return l_Mae_Turno_Examen_Pve;
                }
            }
        }

        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Listar_Turno_Examen_Pve(int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_TURNO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("Out_Cur_Turno_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TURNO_EXAMEN_PVE> l_Mae_Turno_Examen_Pve = new List<T_MAE_TURNO_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE();
                        o_Mae_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Turno_Examen_Pve.ID_TURNO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_TURNO_EXAMEN_PVE"]);
                        o_Mae_Turno_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Mae_Turno_Examen_Pve.HORA_FINAL = DataUtil.ObjectToString(dr["HORA_FINAL"]);
                        o_Mae_Turno_Examen_Pve.TIEMPO_TOTAL = DataUtil.ObjectToInt(dr["TIEMPO_TOTAL"]);
                        o_Mae_Turno_Examen_Pve.CAPACIDAD = DataUtil.ObjectToInt(dr["CAPACIDAD"]);
                        o_Mae_Turno_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Turno_Examen_Pve.DESCRIPCION = o_Mae_Turno_Examen_Pve.HORA_INICIAL + " - " + o_Mae_Turno_Examen_Pve.HORA_FINAL + " | Capacidad: " + o_Mae_Turno_Examen_Pve.CAPACIDAD;
                        l_Mae_Turno_Examen_Pve.Add(o_Mae_Turno_Examen_Pve);
                    }

                    cn.Close();

                    return l_Mae_Turno_Examen_Pve;
                }
            }
        }

    }
}
