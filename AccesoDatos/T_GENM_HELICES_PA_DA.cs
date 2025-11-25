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
    public class T_GENM_HELICES_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar la hélice de la aeronave*/
        public List<T_GENM_HELICES_PA> prd_select_helices_pa(string XAERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_helices_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                        o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.XPOSICION_HELICES_PA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.TSN = Convert.ToInt32(dr["TSN"].ToString());
                        o_Genm_Helices_PA.CSN = Convert.ToInt32(dr["CSN"].ToString());
                        o_Genm_Helices_PA.FECHA_LIMITE_SN = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SN"]);
                        o_Genm_Helices_PA.TBO = Convert.ToInt32(dr["TBO"].ToString());
                        o_Genm_Helices_PA.CBO = Convert.ToInt32(dr["CBO"].ToString());
                        o_Genm_Helices_PA.FECHA_LIMITE_BO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_BO"]);
                        o_Genm_Helices_PA.TSO = Convert.ToInt32(dr["TSO"].ToString());
                        o_Genm_Helices_PA.CSO = Convert.ToInt32(dr["CSO"].ToString());
                        o_Genm_Helices_PA.FECHA_LIMITE_SO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SO"]);
                        o_Genm_Helices_PA.VIDA_LIMITE_HORAS = dr["VIDA_LIMITE_HORAS"].ToString();
                        o_Genm_Helices_PA.VIDA_LIMITE_CICLO = dr["VIDA_LIMITE_CICLO"].ToString();
                        o_Genm_Helices_PA.FECHA_VIDA_LIMITE = DataUtil.DateToStrDMY(dr["FECHA_VIDA_LIMITE"]);
                        o_Genm_Helices_PA.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Helices_PA.REMANENTE_HORAS = DataUtil.ObjectToInt32(dr["REMANENTE_HORAS"].ToString());
                        o_Genm_Helices_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Helices_PA.REMANENTE_CICLO = DataUtil.ObjectToInt32(dr["REMANENTE_CICLO"].ToString());
                        o_Genm_Helices_PA.REMANENTE_DIAS = DataUtil.ObjectToInt32(dr["REMANENTE_DIAS"].ToString());
                        o_Genm_Helices_PA.FECHA_ULTIMO_OH = DataUtil.DateToStrDMY(dr["FECHA_ULTIMO_OH"]);
                        o_Genm_Helices_PA.VIDA_LIMITE_MINUTO = DataUtil.ObjectToInt32(dr["VIDA_LIMITE_MINUTO"]);
                        o_Genm_Helices_PA.TSN_MINUTO = DataUtil.ObjectToInt32(dr["TSN_MINUTO"]);
                        o_Genm_Helices_PA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"]);
                        o_Genm_Helices_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"]);
                        o_Genm_Helices_PA.REMANENTE_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_MINUTO"]);
                        o_Genm_Helices_PA.FECHA_TURNM = DataUtil.DateToStrDMY(dr["FECHA_TURNM"]);
                        o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.VIDA_LIMITE_CALENDARIO_HELICE = dr["VIDA_LIMITE_CALEND_HELICE"].ToString();
                        o_Genm_Helices_PA.XUNIDAD_MED_CALEND_HELICE = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MED_CALEND_HELICE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.FECHA_FABRICACION_HELICE = DataUtil.DateToStrDMY(dr["FECHA_FABRICACION_HELICE"]);
                        o_Genm_Helices_PA.ID_POSICION_HELICES_PA = Convert.ToInt32(dr["ID_POSICION_HELICES_PA"].ToString());

                        o_Genm_Helices_PA.ID_HELICES_PA = 0;
                        l_Genm_Helices_PA.Add(o_Genm_Helices_PA);
                    }

                    cn.Close();
                    return l_Genm_Helices_PA;
                }
            }
        }

        /*Permite insertar la hélice de la aeronave*/
        public Dictionary<string, object> prd_inserta_helices_pa(T_GENM_HELICES_PA o_TGENM_HELICESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_helices_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_HELICESPA.NUMERO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICESPA.FEC_ACT;

                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XFABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.TSO;
                    cmd.Parameters.Add("In_Vidalimite_Horas", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_HELICESPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Fech_Ulti_OH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_Remanente_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_CICLO);
                    cmd.Parameters.Add("In_Idposhelicespa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XPOSICION_HELICES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_Numeroparte", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_HELICESPA.NUMERO_PARTE;

                    cmd.Parameters.Add("In_VidaLimite_Ciclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICESPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_RemanenteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_CICLO);

                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_MINUTO);
                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_TURNM);
                    
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Vida_Limite_Calendario", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_HELICESPA.VIDA_LIMITE_CALENDARIO_HELICE;
                    cmd.Parameters.Add("In_Id_Unidad_Medida_Calendario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XUNIDAD_MED_CALEND_HELICE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Helice", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_FABRICACION_HELICE);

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
        /*Permite actualizar la hélice de la aeronave*/
        public Dictionary<string, object> prd_actualiza_helices_pa(T_GENM_HELICES_PA o_TGENM_HELICESPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_helices_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_HelicesPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XHELICES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_HELICESPA.NUMERO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICESPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICESPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICESPA.FEC_ACT;

                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XFABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.TSO;
                    cmd.Parameters.Add("In_Vidalimite_Horas", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICESPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Fech_Ulti_OH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_Remanente_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_HORAS);
                    cmd.Parameters.Add("In_Idposhelicespa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XPOSICION_HELICES_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICESPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_Numeroparte", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_HELICESPA.NUMERO_PARTE;

                    cmd.Parameters.Add("In_VidaLimite_Ciclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICESPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_RemanenteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_CICLO);
                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICESPA.REMANENTE_MINUTO);
                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_TURNM);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Vida_Limite_Calendario", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_HELICESPA.VIDA_LIMITE_CALENDARIO_HELICE;
                    cmd.Parameters.Add("In_Id_Unidad_Medida_Calendario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_TGENM_HELICESPA.XUNIDAD_MED_CALEND_HELICE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Helice", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICESPA.FECHA_FABRICACION_HELICE);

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
        /*Permite listar la hélice de la aeronave por el identificador del hélice de la aeronave*/
        public List<T_GENM_HELICES_PA> prd_detalle_helice_aeronave_pa(string XHELICES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_helice_aeronave_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Helices_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XHELICES, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Detalle_Helice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                        o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);                        
                        o_Genm_Helices_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helices_PA.XMATRICULA = dr["MATRICULA"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Helices_PA.TSN = Convert.ToInt32(dr["TSN"].ToString());
                        o_Genm_Helices_PA.TBO = Convert.ToInt32(dr["TBO"].ToString());                        
                        o_Genm_Helices_PA.TSO = Convert.ToInt32(dr["TSO"].ToString());
                        o_Genm_Helices_PA.TSN_MINUTO = DataUtil.ObjectToInt32(dr["TSN_MINUTO"]);
                        o_Genm_Helices_PA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"]);
                        o_Genm_Helices_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"]);
                        o_Genm_Helices_PA.REMANENTE_HORAS = DataUtil.ObjectToInt32(dr["REMANENTE_HORAS"].ToString());
                        o_Genm_Helices_PA.REMANENTE_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_MINUTO"]);                        
                        o_Genm_Helices_PA.XFECHA_TURNM = dr["XFECHA_TURNM"].ToString().Trim();
                        o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);

                        o_Genm_Helices_PA.DESCRIPCION_INSPECCION = dr["DESCRIPCION_INSPECCION"].ToString().Trim();
                        o_Genm_Helices_PA.XID_SITUACION_HELICE_LAST_PARTE = CShrapEncryption.EncryptString(dr["ID_SIT_LAST_HELICE_PA"].ToString(), VariablesWeb.AuthKey);

                        o_Genm_Helices_PA.XMES = dr["ID_MES"].ToString().Trim();
                        o_Genm_Helices_PA.XANO = dr["ID_ANO"].ToString().Trim();

                        l_Genm_Helices_PA.Add(o_Genm_Helices_PA);
                    }

                    cn.Close();
                    return l_Genm_Helices_PA;
                }
            }
        }
        /*Permite paginar la hélice de la aeronave*/
        public List<T_GENM_HELICES_PA> prd_select_pag_helices_pa(string XAERONAVE_PA, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_pag_helices_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                        o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_Genm_Helices_PA.Add(o_Genm_Helices_PA);
                    }

                    cn.Close();
                    return l_Genm_Helices_PA;
                }
            }
        }

        /*Permite paginar la hélice de la aeronave*/
        public List<T_GENM_HELICES_PA> prd_sel_pag_helices_pa(string XAERONAVE_PA, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_helices_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Helices", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new List<T_GENM_HELICES_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELICES_PA o_Genm_Helices_PA = new T_GENM_HELICES_PA();
                        o_Genm_Helices_PA.XHELICES_PA = CShrapEncryption.EncryptString(dr["ID_HELICES_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Helices_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Helices_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helices_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Helices_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());                        
                        l_Genm_Helices_PA.Add(o_Genm_Helices_PA);
                    }

                    cn.Close();
                    return l_Genm_Helices_PA;
                }
            }
        }


    }
}
