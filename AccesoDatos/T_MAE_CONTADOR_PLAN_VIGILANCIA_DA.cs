using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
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
    public class T_MAE_CONTADOR_PLAN_VIGILANCIA_DA : BaseConexion
    {
        public List<T_MAE_CONTADOR_PLAN_VIGILANCIA> prd_select_main_pv()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_select_main_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_CONTADOR_PLAN_VIGILANCIA> lMaeContador = new List<T_MAE_CONTADOR_PLAN_VIGILANCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_CONTADOR_PLAN_VIGILANCIA oMaeContador = new T_MAE_CONTADOR_PLAN_VIGILANCIA();
                        oMaeContador.XID_CONTADOR_PLAN_VIGILANCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CONTADOR_PLAN_VIGILANCIA"]), VariablesWeb.AuthKey);
                        oMaeContador.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeContador.ANIO = DataUtil.ObjectToString(dr["ANIO"]);
                        oMaeContador.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["COORDINACION_TECNICA"]);
                        oMaeContador.NUMERO = DataUtil.ObjectToIntTryParse(dr["NUMERO"]);
                        oMaeContador.SIGLAS = DataUtil.ObjectToString(dr["SIGLAS"]);
                        oMaeContador.ABREVIATURA_COORDINACION = DataUtil.ObjectToString(dr["ABREVIATURA_COORDINACION"]);
                        oMaeContador.DESC_CT = DataUtil.ObjectToString(dr["DESC_CT"]);
                        lMaeContador.Add(oMaeContador);
                    }

                    cn.Close();

                    return lMaeContador;
                }
            }
        }

        public T_MAE_CONTADOR_PLAN_VIGILANCIA prd_get_main_pv(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_get_main_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Contador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_MAE_CONTADOR_PLAN_VIGILANCIA oMaeContador = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        oMaeContador = new T_MAE_CONTADOR_PLAN_VIGILANCIA();
                        oMaeContador.XID_CONTADOR_PLAN_VIGILANCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CONTADOR_PLAN_VIGILANCIA"]), VariablesWeb.AuthKey);
                        oMaeContador.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        oMaeContador.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        oMaeContador.ANIO = DataUtil.ObjectToString(dr["ANIO"]);
                        oMaeContador.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(dr["COORDINACION_TECNICA"]);
                        oMaeContador.NUMERO = DataUtil.ObjectToIntTryParse(dr["NUMERO"]);
                        oMaeContador.SIGLAS = DataUtil.ObjectToString(dr["SIGLAS"]);
                        oMaeContador.ABREVIATURA_COORDINACION = DataUtil.ObjectToString(dr["ABREVIATURA_COORDINACION"]);
                    }

                    cn.Close();

                    return oMaeContador;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_main_pv(T_MAE_CONTADOR_PLAN_VIGILANCIA oMaeContador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_inserta_main_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oMaeContador.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.DESCRIPCION;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.ANIO;
                    cmd.Parameters.Add("In_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = oMaeContador.NUMERO;
                    cmd.Parameters.Add("In_Siglas", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.SIGLAS;
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.ABREVIATURA_COORDINACION;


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

        public Dictionary<string, object> prd_actualiza_main_pv(T_MAE_CONTADOR_PLAN_VIGILANCIA oMaeContador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_actualiza_main_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Contador", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oMaeContador.XID_CONTADOR_PLAN_VIGILANCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(oMaeContador.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.DESCRIPCION;
                    cmd.Parameters.Add("In_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.ANIO;
                    cmd.Parameters.Add("In_Numero", OracleDbType.Int32, ParameterDirection.Input).Value = oMaeContador.NUMERO;
                    cmd.Parameters.Add("In_Siglas", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.SIGLAS;
                    cmd.Parameters.Add("In_Abreviatura", OracleDbType.Varchar2, ParameterDirection.Input).Value = oMaeContador.ABREVIATURA_COORDINACION;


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


    }
}
