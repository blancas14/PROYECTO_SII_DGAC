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
    public class T_MAE_MARCADOR_ASISTENCIA_DA : BaseConexion
    {
        public List<T_MAE_MARCADOR_ASISTENCIA> prd_Search_Marcador_Asistencia(T_MAE_MARCADOR_ASISTENCIA p_Mae_Marcador_Asistencia, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_SEARCH_MARCADOR_ASISTENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = p_Mae_Marcador_Asistencia.DESCRIPCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Mae_Marcador_Asistencia.FLG_ESTADO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Marcador_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MARCADOR_ASISTENCIA> l_Mae_Marcador_Asistencia = new List<T_MAE_MARCADOR_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA();
                        o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_ASISTENCIA"]), VariablesWeb.AuthKey);
                        o_Mae_Marcador_Asistencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Marcador_Asistencia.NUMERO = DataUtil.ObjectToInt(dr["NUMERO"]);
                        o_Mae_Marcador_Asistencia.DIRECCION_IP = DataUtil.ObjectToString(dr["DIRECCION_IP"]);
                        o_Mae_Marcador_Asistencia.PUERTO = DataUtil.ObjectToInt(dr["PUERTO"]);
                        o_Mae_Marcador_Asistencia.PASSWORD = DataUtil.ObjectToString(dr["PASSWORD"]);
                        o_Mae_Marcador_Asistencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Mae_Marcador_Asistencia.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[5].Value));
                        l_Mae_Marcador_Asistencia.Add(o_Mae_Marcador_Asistencia);
                    }

                    cn.Close();

                    return l_Mae_Marcador_Asistencia;
                }
            }
        }

        public T_MAE_MARCADOR_ASISTENCIA prd_Get_Marcador_Asistencia(string XID_MARCADOR_ASISTENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_GET_MARCADOR_ASISTENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Marcador_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA();
                        o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_ASISTENCIA"]), VariablesWeb.AuthKey);
                        o_Mae_Marcador_Asistencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Mae_Marcador_Asistencia.NUMERO = DataUtil.ObjectToInt(dr["NUMERO"]);
                        o_Mae_Marcador_Asistencia.DIRECCION_IP = DataUtil.ObjectToString(dr["DIRECCION_IP"]);
                        o_Mae_Marcador_Asistencia.PUERTO = DataUtil.ObjectToInt(dr["PUERTO"]);
                        o_Mae_Marcador_Asistencia.PASSWORD = DataUtil.ObjectToString(dr["PASSWORD"]);
                        o_Mae_Marcador_Asistencia.o_BeDevice.DeviceNumber = DataUtil.ObjectToInt(dr["NUMERO"]);
                        o_Mae_Marcador_Asistencia.o_BeDevice.Ip = DataUtil.ObjectToString(dr["DIRECCION_IP"]);
                        o_Mae_Marcador_Asistencia.o_BeDevice.Port = DataUtil.ObjectToInt(dr["PUERTO"]);
                        o_Mae_Marcador_Asistencia.o_BeDevice.CommKey = 0;
                        o_Mae_Marcador_Asistencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Mae_Marcador_Asistencia;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Marcador_Asistencia(T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_INSERT_MARCADOR_ASISTENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Mae_Marcador_Asistencia.DESCRIPCION);
                    cmd.Parameters.Add("In_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.NUMERO;
                    cmd.Parameters.Add("In_Direccion_Ip", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.DIRECCION_IP;
                    cmd.Parameters.Add("In_Puerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.PUERTO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_Mae_Marcador_Asistencia.PASSWORD);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Marcador_Asistencia(T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_UPDATE_MARCADOR_ASISTENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_Mae_Marcador_Asistencia.DESCRIPCION);
                    cmd.Parameters.Add("In_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.NUMERO;
                    cmd.Parameters.Add("In_Direccion_Ip", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.DIRECCION_IP;
                    cmd.Parameters.Add("In_Puerto", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.PUERTO;
                    cmd.Parameters.Add("In_Password", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.EncryptStrCnn(o_Mae_Marcador_Asistencia.PASSWORD);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Mae_Marcador_Asistencia.FLG_ESTADO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Mae_Marcador_Asistencia.FEC_ACT;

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

        public List<T_MAE_MARCADOR_ASISTENCIA> prd_Select_Marcador_Asistencia()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_SELECT_MARCADOR_ASISTENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Marcador_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_MARCADOR_ASISTENCIA> l_Mae_Marcador_Asistencia = new List<T_MAE_MARCADOR_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MARCADOR_ASISTENCIA o_Mae_Marcador_Asistencia = new T_MAE_MARCADOR_ASISTENCIA();
                        o_Mae_Marcador_Asistencia.XID_MARCADOR_ASISTENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_ASISTENCIA"]), VariablesWeb.AuthKey);
                        o_Mae_Marcador_Asistencia.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        l_Mae_Marcador_Asistencia.Add(o_Mae_Marcador_Asistencia);
                    }

                    cn.Close();

                    return l_Mae_Marcador_Asistencia;
                }
            }
        }
    }
}
