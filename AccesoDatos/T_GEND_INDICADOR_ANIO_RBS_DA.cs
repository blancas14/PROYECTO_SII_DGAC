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
using System.Xml.Linq;

namespace AccesoDatos
{
    public class T_GEND_INDICADOR_ANIO_RBS_DA : BaseConexion
    {
        public T_GEND_INDICADOR_ANIO_RBS prd_get_indicador_rbs(string Id_Vigilancia_RBS, int Id_Indicador_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_indicador_rbs", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Id_Vigilancia_Rbs_Ant", OracleDbType.Int32, 100).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Indicador_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Indicador_RBS);
                    cmd.Parameters.Add("Out_Cur_Indicador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Current_Ano", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado_Ant", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Current_Preceding", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_INDICADOR_ANIO_RBS o_Indicador = new T_GEND_INDICADOR_ANIO_RBS();
                    o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS = new T_GENM_RESULT_INDICADOR_RBS();
                    o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT = new T_GENM_RESULT_INDICADOR_RBS();

                    o_Indicador.XID_VIGILANCIA_RBS_PRE = CShrapEncryption.EncryptString(cmd.Parameters[0].Value.ToString().Trim(), VariablesWeb.AuthKey);


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_INDICADOR_RBS> l_Indicador = new List<T_MAE_INDICADOR_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_INDICADOR_RBS o_Data = new T_MAE_INDICADOR_RBS();
                        o_Data.ID_INDICADOR_RBS = DataUtil.ObjectToIntTryParse(dr["ID_INDICADOR_RBS"]);
                        o_Data.XID_INDICADOR_RBS = CShrapEncryption.EncryptString(dr["ID_INDICADOR_RBS"].ToString(), VariablesWeb.AuthKey);
                        o_Data.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Indicador.Add(o_Data);
                    }
                    o_Indicador.l_T_MAE_INDICADOR_RBS = l_Indicador;

                    List<T_GEND_INDICADOR_ANIO_RBS> l_Indicador_RBS = new List<T_GEND_INDICADOR_ANIO_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_INDICADOR_ANIO_RBS o_Data = new T_GEND_INDICADOR_ANIO_RBS();
                        o_Data.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.ID_INDICADOR_ANIO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_INDICADOR_ANIO_RBS"]);
                        o_Data.ID_INDICADOR_RBS = DataUtil.ObjectToIntTryParse(dr["ID_INDICADOR_RBS"]);
                        o_Data.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Data.CANT_REALIZADOS = DataUtil.ObjectToIntTryParse(dr["CANT_REALIZADOS"]);
                        o_Data.CANT_RECHAZADOS = DataUtil.ObjectToIntTryParse(dr["CANT_RECHAZADOS"]);
                        o_Data.INCIDENTE_RATE = DataUtil.ObjectToDecimal(dr["INCIDENTE_RATE"]).ToString("0.00");
                        l_Indicador_RBS.Add(o_Data);
                    }
                    o_Indicador.l_T_GEND_INDICADOR_ANIO_RBS = l_Indicador_RBS;

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS.PROMEDIO = DataUtil.ObjectToDecimal(dr["PROMEDIO"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS.DESVIACION = DataUtil.ObjectToDecimal(dr["DESVIACION"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS.AVE_1SD = DataUtil.ObjectToDecimal(dr["AVE_1SD"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS.AVE_2SD = DataUtil.ObjectToDecimal(dr["AVE_2SD"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS.AVE_3SD = DataUtil.ObjectToDecimal(dr["AVE_3SD"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS.TARGET_LINE = DataUtil.ObjectToDecimal(dr["TARGET_LINE"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS.NIVEL = DataUtil.ObjectToStringTryParse(dr["NIVEL"]);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT.PROMEDIO = DataUtil.ObjectToDecimal(dr["PROMEDIO"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT.DESVIACION = DataUtil.ObjectToDecimal(dr["DESVIACION"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT.AVE_1SD = DataUtil.ObjectToDecimal(dr["AVE_1SD"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT.AVE_2SD = DataUtil.ObjectToDecimal(dr["AVE_2SD"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT.AVE_3SD = DataUtil.ObjectToDecimal(dr["AVE_3SD"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT.TARGET_LINE = DataUtil.ObjectToDecimal(dr["TARGET_LINE"]).ToString("0.00");
                        o_Indicador.o_T_GENM_RESULT_INDICADOR_RBS_ANT.NIVEL = DataUtil.ObjectToStringTryParse(dr["NIVEL"]);
                    }

                    List<T_GEND_INDICADOR_ANIO_RBS> l_Indicador_RBS_Pre = new List<T_GEND_INDICADOR_ANIO_RBS>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GEND_INDICADOR_ANIO_RBS o_Data = new T_GEND_INDICADOR_ANIO_RBS();
                        o_Data.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        o_Data.ID_INDICADOR_ANIO_RBS = DataUtil.ObjectToIntTryParse(dr["ID_INDICADOR_ANIO_RBS"]);
                        o_Data.ID_INDICADOR_RBS = DataUtil.ObjectToIntTryParse(dr["ID_INDICADOR_RBS"]);
                        o_Data.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Data.CANT_REALIZADOS = DataUtil.ObjectToIntTryParse(dr["CANT_REALIZADOS"]);
                        o_Data.CANT_RECHAZADOS = DataUtil.ObjectToIntTryParse(dr["CANT_RECHAZADOS"]);
                        o_Data.INCIDENTE_RATE = DataUtil.ObjectToDecimal(dr["INCIDENTE_RATE"]).ToString("0.00");
                        l_Indicador_RBS_Pre.Add(o_Data);
                    }
                    o_Indicador.l_T_GEND_INDICADOR_ANIO_RBS_PRE = l_Indicador_RBS_Pre;

                    cn.Close();
                    return o_Indicador;
                }
            }
        }

        public Dictionary<string, object> prd_insertar_indicador_rbs(T_GENM_RESULT_INDICADOR_RBS o_GENM_RESULT_INDICADOR_RBS, XElement xEleResultadoIndicador, XElement xEleIndicador)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_insertar_indicador_rbs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_GENM_RESULT_INDICADOR_RBS.ID_VIGILANCIA_RBS);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_GENM_RESULT_INDICADOR_RBS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RESULT_INDICADOR_RBS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_GENM_RESULT_INDICADOR_RBS.FEC_REG;
                    cmd.Parameters.Add("In_Xml_Result_Indicador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleResultadoIndicador.ToString();
                    cmd.Parameters.Add("In_Xml_Indicador", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleIndicador.ToString();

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

        public T_GEND_INDICADOR_ANIO_RBS prd_grafico_indicador_rbs(string Id_Vigilancia_RBS, int Id_Indicador_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_grafico_indicador_rbs", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Vigilancia_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Vigilancia_RBS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Indicador_RBS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Indicador_RBS);
                    cmd.Parameters.Add("Out_Current_Year", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Precedent_Year", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Resultado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GEND_INDICADOR_ANIO_RBS o_Indicador = new T_GEND_INDICADOR_ANIO_RBS();
                   
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GEND_INDICADOR_ANIO_RBS> l_Indicador_Current_Anio_RBS = new List<T_GEND_INDICADOR_ANIO_RBS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_INDICADOR_ANIO_RBS o_Data = new T_GEND_INDICADOR_ANIO_RBS();
                        o_Data.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Data.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Data.INCIDENTE_RATE = DataUtil.ObjectToDecimal(dr["INCIDENTE_RATE"]).ToString("0.00");
                        o_Data.PROMEDIO = DataUtil.ObjectToDecimal(dr["PROMEDIO"]).ToString("0.00");
                        o_Data.TARGET_LINE = DataUtil.ObjectToDecimal(dr["TARGET_LINE"]).ToString("0.00");
                        o_Data.AVE_1SD = DataUtil.ObjectToDecimal(dr["AVE_1SD"]).ToString("0.00");
                        o_Data.AVE_2SD = DataUtil.ObjectToDecimal(dr["AVE_2SD"]).ToString("0.00");
                        o_Data.AVE_3SD = DataUtil.ObjectToDecimal(dr["AVE_3SD"]).ToString("0.00");
                        l_Indicador_Current_Anio_RBS.Add(o_Data);
                    }
                    o_Indicador.l_T_GEND_INDICADOR_ANIO_RBS = l_Indicador_Current_Anio_RBS;

                    
                    List<T_GEND_INDICADOR_ANIO_RBS> l_Indicador_Preceding_Anio_RBS = new List<T_GEND_INDICADOR_ANIO_RBS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_INDICADOR_ANIO_RBS o_Data = new T_GEND_INDICADOR_ANIO_RBS();
                        o_Data.DESC_MES = DataUtil.ObjectToStringTryParse(dr["DESC_MES"]);
                        o_Data.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Data.INCIDENTE_RATE = DataUtil.ObjectToDecimal(dr["INCIDENTE_RATE"]).ToString("0.00");
                        o_Data.PROMEDIO = DataUtil.ObjectToDecimal(dr["PROMEDIO"]).ToString("0.00");
                        l_Indicador_Preceding_Anio_RBS.Add(o_Data);
                    }
                    o_Indicador.l_T_GEND_INDICADOR_ANIO_RBS_PRE = l_Indicador_Preceding_Anio_RBS;

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        o_Indicador.PROMEDIO = DataUtil.ObjectToDecimal(dr["PROMEDIO"]).ToString("0.00");
                        o_Indicador.TARGET_LINE = DataUtil.ObjectToDecimal(dr["TARGET_LINE"]).ToString("0.00");
                    }

                    cn.Close();
                    return o_Indicador;
                }
            }
        }
    }
}
