using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_LOG_ASISTENCIA_DA : BaseConexion
    {
        public List<T_GENM_LOG_ASISTENCIA> prd_Search_Log_Asistencia(T_GENM_LOG_ASISTENCIA p_Genm_Log_Asistencia, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_SEARCH_LOG_ASISTENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(p_Genm_Log_Asistencia.XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Log_Asistencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_LOG_ASISTENCIA> l_Genm_Log_Asistencia = new List<T_GENM_LOG_ASISTENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_LOG_ASISTENCIA o_Genm_Log_Asistencia = new T_GENM_LOG_ASISTENCIA();
                        o_Genm_Log_Asistencia.XID_LOG_ASISTENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_LOG_ASISTENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Log_Asistencia.XID_MARCADOR_ASISTENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_MARCADOR_ASISTENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Log_Asistencia.ID_MTRABAJADOR = DataUtil.ObjectToInt(dr["ID_MTRABAJADOR"]);
                        o_Genm_Log_Asistencia.XFECHA_TIEMPO = DataUtil.ObjectToString(dr["FECHA_TIEMPO"]);
                        o_Genm_Log_Asistencia.IN_OUT = DataUtil.ObjectToInt(dr["IN_OUT"]);
                        o_Genm_Log_Asistencia.COD_VERIFICACION = DataUtil.ObjectToInt(dr["COD_VERIFICACION"]);
                        o_Genm_Log_Asistencia.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Log_Asistencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Log_Asistencia.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[4].Value));
                        l_Genm_Log_Asistencia.Add(o_Genm_Log_Asistencia);
                    }

                    cn.Close();

                    return l_Genm_Log_Asistencia;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Log_Asistencia(T_GENM_LOG_ASISTENCIA o_Genm_Log_Asistencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_INSERT_LOG_ASISTENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Log_Asistencia.XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_MTrabajador", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Log_Asistencia.ID_MTRABAJADOR;
                    cmd.Parameters.Add("In_Fecha_Tiempo", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Log_Asistencia.FECHA_TIEMPO;
                    cmd.Parameters.Add("In_In_Out", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Log_Asistencia.IN_OUT;
                    cmd.Parameters.Add("In_Cod_Verificacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Log_Asistencia.COD_VERIFICACION;
                    cmd.Parameters.Add("In_Url_Csv", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Log_Asistencia.URL_CSV;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Log_Asistencia.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Log_Asistencia.FEC_REG;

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

        public DateTime prd_Get_Ultimo_Timestamp(string XID_MARCADOR_ASISTENCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_ASISTENCIA.PRD_GET_ULTIMO_TIMESTAMP", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Marcador_Asistencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_MARCADOR_ASISTENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Ultimo_Timestamp", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    return DateTime.ParseExact(DataUtil.ObjectToString(cmd.Parameters[1].Value), "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                }
            }
        }
    }
}
