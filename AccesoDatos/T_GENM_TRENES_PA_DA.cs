using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_TRENES_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar los trenes de la aeronave*/
        public List<T_GENM_TRENES_PA> prd_select_trenes_pa(string XAERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_trenes_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Trenes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_TRENES_PA> l_Genm_Trenes_PA = new List<T_GENM_TRENES_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_TRENES_PA o_Genm_Trenes_PA = new T_GENM_TRENES_PA();
                        o_Genm_Trenes_PA.XTRENES_PA = CShrapEncryption.EncryptString(dr["ID_TRENES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Trenes_PA.XTIPO_TRENES_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_TRENES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Trenes_PA.XPOSICION_TRENES_PA = CShrapEncryption.EncryptString(dr["ID_POSICION_TRENES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Trenes_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Trenes_PA.TSN = Convert.ToInt32(dr["TSN"].ToString());
                        o_Genm_Trenes_PA.CSN = Convert.ToInt32(dr["CSN"].ToString());
                        o_Genm_Trenes_PA.FECHA_LIMITE_SN = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SN"]);
                        o_Genm_Trenes_PA.TBO = Convert.ToInt32(dr["TBO"].ToString());
                        o_Genm_Trenes_PA.CBO = Convert.ToInt32(dr["CBO"].ToString());
                        o_Genm_Trenes_PA.FECHA_LIMITE_BO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_BO"]);
                        o_Genm_Trenes_PA.TSO = Convert.ToInt32(dr["TSO"].ToString());
                        o_Genm_Trenes_PA.CSO = Convert.ToInt32(dr["CSO"].ToString());
                        o_Genm_Trenes_PA.FECHA_LIMITE_SO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SO"]);
                        o_Genm_Trenes_PA.VIDA_LIMITE_HORAS = DataUtil.ObjectToInt32(dr["VIDA_LIMITE_HORAS"].ToString());
                        o_Genm_Trenes_PA.VIDA_LIMITE_CICLO = dr["VIDA_LIMITE_CICLO"].ToString();
                        o_Genm_Trenes_PA.FECHA_ULTIMO_OH = DataUtil.DateToStrDMY(dr["FECHA_ULTIMO_OH"]);
                        o_Genm_Trenes_PA.FECHA_VIDA_LIMITE = DataUtil.DateToStrDMY(dr["FECHA_VIDA_LIMITE"]);
                        o_Genm_Trenes_PA.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Trenes_PA.REMANENTE_HORAS = DataUtil.ObjectToInt32(dr["REMANENTE_HORAS"].ToString());
                        o_Genm_Trenes_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Trenes_PA.DESCRIPCION_TIPO = dr["DESCRIPCION_TIPO"].ToString();
                        o_Genm_Trenes_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Trenes_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Trenes_PA.REMANENTE_CICLO = DataUtil.ObjectToInt32(dr["REMANENTE_CICLO"].ToString());
                        o_Genm_Trenes_PA.REMANENTE_DIAS = DataUtil.ObjectToInt32(dr["REMANENTE_DIAS"].ToString());
                        o_Genm_Trenes_PA.VIDA_LIMITE_MINUTO = DataUtil.ObjectToInt32(dr["VIDA_LIMITE_MINUTO"]);
                        o_Genm_Trenes_PA.TSN_MINUTO = DataUtil.ObjectToInt32(dr["TSN_MINUTO"]);
                        o_Genm_Trenes_PA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"]);
                        o_Genm_Trenes_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"]);
                        o_Genm_Trenes_PA.REMANENTE_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_MINUTO"]);
                        o_Genm_Trenes_PA.FECHA_TURNM = DataUtil.DateToStrDMY(dr["FECHA_TURNM"]);
                        o_Genm_Trenes_PA.FECHA_CURM = DataUtil.DateToStrDMY(dr["FECHA_CURM"]);
                        o_Genm_Trenes_PA.FECHA_FABRICACION_TRENES = DataUtil.DateToStrDMY(dr["FECHA_FABRICACION_TRENES"]);
                        o_Genm_Trenes_PA.ID_TRENES_PA = 0;
                        l_Genm_Trenes_PA.Add(o_Genm_Trenes_PA);
                    }

                    cn.Close();
                    return l_Genm_Trenes_PA;
                }
            }
        }
        /*Permite insertar los trenes de la aeronave*/
        public Dictionary<string, object> prd_inserta_trenes_pa(T_GENM_TRENES_PA o_TGENM_TRENESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_trenes_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_TRENESPA.NUMERO_SERIE.ToUpper());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TRENESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TRENESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TRENESPA.FEC_ACT;
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.TSO;

                    cmd.Parameters.Add("In_VidalimiteHoras", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TRENESPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Fech_Ulti_OH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_RemanenteHoras", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_HORAS);
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numeroparte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TRENESPA.NUMERO_PARTE;
                    cmd.Parameters.Add("In_Idpostrenespa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XPOSICION_TRENES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_Tipotrenespa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XTIPO_TRENES_PA, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_RemanenteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_CICLO);
                    cmd.Parameters.Add("In_VidaLimiteCiclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TRENESPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_MINUTO);
                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_TURNM);
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_CURM);
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Trenes", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_FABRICACION_TRENES);


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[26].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[27].Value.ToString().Trim());

                    return result;

                }
            }
        }
        /*Permite actualizar los trenes de la aeronave*/
        public Dictionary<string, object> prd_actualiza_trenes_pa(T_GENM_TRENES_PA o_TGENM_TRENESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_trenes_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdTrenesPA", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XTRENES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_TRENESPA.NUMERO_SERIE.ToUpper());
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_TRENESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TRENESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_TRENESPA.FEC_ACT;
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.TSO;

                    cmd.Parameters.Add("In_VidalimiteHoras", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TRENESPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Fech_Ulti_OH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_RemanenteHoras", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_HORAS);
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numeroparte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TRENESPA.NUMERO_PARTE;
                    cmd.Parameters.Add("In_Idpostrenespa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XPOSICION_TRENES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_TRENESPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_Tipotrenespa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XTIPO_TRENES_PA, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_RemanenteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_CICLO);
                    cmd.Parameters.Add("In_VidaLimiteCiclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_TRENESPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_TRENESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_TRENESPA.REMANENTE_MINUTO);
                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_TURNM);
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_CURM);
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Trenes", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_TRENESPA.FECHA_FABRICACION_TRENES);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[27].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[28].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}
