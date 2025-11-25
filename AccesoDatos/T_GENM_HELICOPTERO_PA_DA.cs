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
    public class T_GENM_HELICOPTERO_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        
        public List<T_GEND_HELICE_HELICOP_PA> prd_select_helice_helicop_pa(string XHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_helice_helicop_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdHelicopteroPA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XHELICOPTEROPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Helice_Helicop", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_HELICE_HELICOP_PA> l_Genm_Helicoptero_PA = new List<T_GEND_HELICE_HELICOP_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_HELICE_HELICOP_PA o_Genm_Helicoptero_PA = new T_GEND_HELICE_HELICOP_PA();
                        o_Genm_Helicoptero_PA.XHELICE_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_HELICE_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XHELICOPTERO_PA = CShrapEncryption.EncryptString(dr["ID_HELICOPTERO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XPOS_HELICE_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_POS_HELICE_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.CONTADOR = Convert.ToInt32(dr["CONTADOR"].ToString());
                        o_Genm_Helicoptero_PA.DETALLE_ESTADO = dr["FLG_ESTADO"].ToString() == "1" ? "ACTIVO" : "INACTIVO";
                        o_Genm_Helicoptero_PA.DETALLE = "HELICE Nº " + dr["CONTADOR"].ToString().Trim();
                        o_Genm_Helicoptero_PA.NRO_PALAS = Convert.ToInt32(dr["NRO_PALAS"].ToString());
                        o_Genm_Helicoptero_PA.DETALLE_POSICION = dr["DETALLE_POSICION"].ToString().Trim();
                        l_Genm_Helicoptero_PA.Add(o_Genm_Helicoptero_PA);
                    }

                    cn.Close();
                    return l_Genm_Helicoptero_PA;
                }
            }
        }
        public T_GEND_HELICE_HELICOP_PA prd_sel_helice_helicop_pa(string XHELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_helice_helicop_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdHeliceHelicop", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XHELICOPTEROPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Helice_Helicop", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_HELICE_HELICOP_PA> l_Genm_Helicoptero_PA = new List<T_GEND_HELICE_HELICOP_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    T_GEND_HELICE_HELICOP_PA o_Genm_Helicoptero_PA = new T_GEND_HELICE_HELICOP_PA();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        
                        o_Genm_Helicoptero_PA.XHELICE_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_HELICE_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XHELICOPTERO_PA = CShrapEncryption.EncryptString(dr["ID_HELICOPTERO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XPOS_HELICE_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_POS_HELICE_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.CONTADOR = Convert.ToInt32(dr["CONTADOR"].ToString());
                        o_Genm_Helicoptero_PA.DETALLE = "HELICE Nº " + dr["CONTADOR"].ToString().Trim();
                        o_Genm_Helicoptero_PA.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_Genm_Helicoptero_PA.NRO_PALAS = Convert.ToInt32(dr["NRO_PALAS"].ToString());
                        l_Genm_Helicoptero_PA.Add(o_Genm_Helicoptero_PA);
                    }

                    cn.Close();
                    return o_Genm_Helicoptero_PA;
                }
            }
        }

        public List<T_MAE_POS_HELICE_HELICOP_PA> prd_select_pos_helice_helic_pa()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_pos_helice_helic_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Helice_Helicop", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_POS_HELICE_HELICOP_PA> l_Genm_Helicoptero_PA = new List<T_MAE_POS_HELICE_HELICOP_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_POS_HELICE_HELICOP_PA o_Genm_Helicoptero_PA = new T_MAE_POS_HELICE_HELICOP_PA();
                        o_Genm_Helicoptero_PA.XPOS_HELICE_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_POS_HELICE_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_Genm_Helicoptero_PA.Add(o_Genm_Helicoptero_PA);
                    }

                    cn.Close();
                    return l_Genm_Helicoptero_PA;
                }
            }
        }


        public List<T_GENM_HELICOPTERO_PA> prd_select_helicoptero_pa(string XAERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_helicoptero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdAeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Helicop", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_HELICOPTERO_PA> l_Genm_Helicoptero_PA = new List<T_GENM_HELICOPTERO_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_HELICOPTERO_PA o_Genm_Helicoptero_PA = new T_GENM_HELICOPTERO_PA();
                        o_Genm_Helicoptero_PA.XHELICOPTERO_PA = CShrapEncryption.EncryptString(dr["ID_HELICOPTERO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XPOSICION_HELICOPTERO_PA = CShrapEncryption.EncryptString(dr["ID_POSICION_HELICOPTERO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XTIPO_HELICOPTERO_PA = CShrapEncryption.EncryptString(dr["ID_TIPO_HELICOPTERO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.TSN = Convert.ToInt32(dr["TSN"].ToString());
                        o_Genm_Helicoptero_PA.CSN = Convert.ToInt32(dr["CSN"].ToString());
                        o_Genm_Helicoptero_PA.FECHA_LIMITE_SN = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SN"]);
                        o_Genm_Helicoptero_PA.TBO = Convert.ToInt32(dr["TBO"].ToString());
                        o_Genm_Helicoptero_PA.CBO = Convert.ToInt32(dr["CBO"].ToString());
                        o_Genm_Helicoptero_PA.FECHA_LIMITE_BO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_BO"]);
                        o_Genm_Helicoptero_PA.TSO = Convert.ToInt32(dr["TSO"].ToString());
                        o_Genm_Helicoptero_PA.CSO = Convert.ToInt32(dr["CSO"].ToString());
                        o_Genm_Helicoptero_PA.FECHA_LIMITE_SO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SO"]);
                        o_Genm_Helicoptero_PA.VIDA_LIMITE_HORAS = dr["VIDA_LIMITE_HORAS"].ToString();
                        o_Genm_Helicoptero_PA.VIDA_LIMITE_CICLO = dr["VIDA_LIMITE_CICLO"].ToString();
                        o_Genm_Helicoptero_PA.FECHA_ULTIMO_OH = DataUtil.DateToStrDMY(dr["FECHA_ULTIMO_OH"]);
                        o_Genm_Helicoptero_PA.FECHA_VIDA_LIMITE = DataUtil.DateToStrDMY(dr["FECHA_VIDA_LIMITE"]);
                        o_Genm_Helicoptero_PA.REMANENTE_HORAS = DataUtil.ObjectToInt32(dr["REMANENTE_HORAS"].ToString());
                        o_Genm_Helicoptero_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helicoptero_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Helicoptero_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Helicoptero_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Helicoptero_PA.DESCRIPCION_TIPO = dr["DESCRIPCION_TIPO"].ToString();
                        o_Genm_Helicoptero_PA.REMANENTE_CICLO = DataUtil.ObjectToInt32(dr["REMANENTE_CICLO"].ToString());
                        o_Genm_Helicoptero_PA.REMANENTE_DIAS = DataUtil.ObjectToInt32(dr["REMANENTE_DIAS"].ToString());
                        o_Genm_Helicoptero_PA.ID_HELICOPTERO_PA = 0;
                        o_Genm_Helicoptero_PA.VIDA_LIMITE_MINUTO = DataUtil.ObjectToInt32(dr["VIDA_LIMITE_MINUTO"].ToString());
                        o_Genm_Helicoptero_PA.TSN_MINUTO = DataUtil.ObjectToInt32(dr["TSN_MINUTO"].ToString());
                        o_Genm_Helicoptero_PA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"].ToString());
                        o_Genm_Helicoptero_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"].ToString());
                        o_Genm_Helicoptero_PA.REMANENTE_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_MINUTO"].ToString());
                        o_Genm_Helicoptero_PA.FECHA_TURNM = DataUtil.DateToStrDMY(dr["FECHA_TURNM"]);
                        o_Genm_Helicoptero_PA.FECHA_CURM = DataUtil.DateToStrDMY(dr["FECHA_CURM"]);
                        o_Genm_Helicoptero_PA.FECHA_FABRICACION_HELICOP = DataUtil.DateToStrDMY(dr["FECHA_FABRICACION_HELICOP"]);
                        o_Genm_Helicoptero_PA.ID_POSICION_HELICOPTERO_PA = Convert.ToInt32(dr["ID_POSICION_HELICOPTERO_PA"].ToString().Trim());
                        o_Genm_Helicoptero_PA.ID_TIPO_HELICOPTERO_PA = Convert.ToInt32(dr["ID_TIPO_HELICOPTERO_PA"].ToString().Trim());
                        l_Genm_Helicoptero_PA.Add(o_Genm_Helicoptero_PA);
                    }

                    cn.Close();
                    return l_Genm_Helicoptero_PA;
                }
            }
        }


        public Dictionary<string, object> prd_act_helice_helicop_pa(T_GEND_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_act_helice_helicop_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICOPTEROPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_IdHelicopteroPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XHELICOPTERO_PA, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_IdPosHeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOS_HELICE_HELICOP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdPosHeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_HELICOPTEROPA.XPOS_HELICE_HELICOP_PA).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOS_HELICE_HELICOP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdHeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XHELICE_HELICOP_PA, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_NroPalas", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NRO_PALAS;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public Dictionary<string, object> prd_insert_helice_helicop_pa(T_GEND_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_insert_helice_helicop_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICOPTEROPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_IdHelicopteroPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XHELICOPTERO_PA, VariablesWeb.AuthKey);
                    //cmd.Parameters.Add("In_IdPosHeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOS_HELICE_HELICOP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_IdPosHeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_HELICOPTEROPA.XPOS_HELICE_HELICOP_PA).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOS_HELICE_HELICOP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_NroPalas", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NRO_PALAS;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_IdHeliceHelicop", OracleDbType.Int32, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());
                    result.Add("IdHeliceHelicop", cmd.Parameters[10].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public Dictionary<string, object> prd_inserta_pala_helice_pa(T_GEND_PALA_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_pala_helice_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICOPTEROPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_RemanenteCiclos", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_CICLOS;
                    cmd.Parameters.Add("In_FechaInformacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FECHA_INFORMACION;
                    cmd.Parameters.Add("In_Numeroparte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NUMERO_PARTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_VidaLimiteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_CICLOS;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSO;
                    cmd.Parameters.Add("In_FechUltiOH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_RemanenteHoras", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_HORAS;
                    cmd.Parameters.Add("In_NumeroSerie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_VidaUtil", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.VIDA_UTIL);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CSO;
                    cmd.Parameters.Add("In_VidalimiteHoras", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSN;
                    cmd.Parameters.Add("In_IdPosPalaHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_POS_PALA_HELICOP_PA;
                    cmd.Parameters.Add("In_HeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XHELICE_HELICOP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contador", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CONTADOR;
                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_DIAS;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSN_MINUTO;
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSO_MINUTO;
                    cmd.Parameters.Add("In_Remanente_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_MINUTOS;
                    cmd.Parameters.Add("In_Vida_Limite_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_MINUTOS;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[21].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[22].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_actualiza_pala_helice_pa(T_GEND_PALA_HELICE_HELICOP_PA o_TGENM_HELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_pala_helice_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICOPTEROPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_RemanenteCiclos", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_CICLOS;
                    cmd.Parameters.Add("In_FechaInformacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FECHA_INFORMACION;
                    cmd.Parameters.Add("In_Numeroparte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NUMERO_PARTE.Trim().ToUpper();
                    cmd.Parameters.Add("In_VidaLimiteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_CICLOS;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSO;
                    cmd.Parameters.Add("In_FechUltiOH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_RemanenteHoras", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_HORAS;
                    cmd.Parameters.Add("In_NumeroSerie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NUMERO_SERIE.ToUpper();
                    cmd.Parameters.Add("In_VidaUtil", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.VIDA_UTIL);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CSO;
                    cmd.Parameters.Add("In_VidalimiteHoras", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSN;
                    cmd.Parameters.Add("In_IdPosPalaHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_POS_PALA_HELICOP_PA;
                    cmd.Parameters.Add("In_HeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XHELICE_HELICOP_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Contador", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CONTADOR;
                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_DIAS;
                    cmd.Parameters.Add("In_IdPalaHeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPALA_HELICE_HELICOP_PA, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSN_MINUTO;
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSO_MINUTO;
                    cmd.Parameters.Add("In_Remanente_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.REMANENTE_MINUTOS;
                    cmd.Parameters.Add("In_Vida_Limite_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_MINUTOS;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[22].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[23].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GEND_PALA_HELICE_HELICOP_PA> prd_select_pala_helice_pa(string XPALA_HELICE_HELICOP_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_pala_helice_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_HeliceHelicopPA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XPALA_HELICE_HELICOP_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_PalaHelice", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_PALA_HELICE_HELICOP_PA> l_Genm_Helicoptero_PA = new List<T_GEND_PALA_HELICE_HELICOP_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_PALA_HELICE_HELICOP_PA o_Genm_Helicoptero_PA = new T_GEND_PALA_HELICE_HELICOP_PA();
                        o_Genm_Helicoptero_PA.REMANENTE_CICLOS = Convert.ToInt32(dr["REMANENTE_CICLOS"].ToString());
                        o_Genm_Helicoptero_PA.XFECHA_INFORMACION = DataUtil.DateToStrDMY(Convert.ToDateTime(dr["FECHA_INFORMACION"]));
                        o_Genm_Helicoptero_PA.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Helicoptero_PA.VIDA_LIMITE_CICLOS = Convert.ToInt32(dr["VIDA_LIMITE_CICLOS"].ToString());
                        o_Genm_Helicoptero_PA.TSO = Convert.ToInt32(dr["TSO"].ToString());
                        o_Genm_Helicoptero_PA.XFECHA_ULTIMO_OH = DataUtil.DateToStrDMY(dr["FECHA_ULTIMO_OH"]);
                        o_Genm_Helicoptero_PA.REMANENTE_HORAS = Convert.ToInt32(dr["REMANENTE_HORAS"].ToString());
                        o_Genm_Helicoptero_PA.XPALA_HELICE_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_PALA_HELICE_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helicoptero_PA.XVIDA_UTIL = DataUtil.DateToStrDMY(dr["VIDA_UTIL"]);
                        o_Genm_Helicoptero_PA.CSO = Convert.ToInt32(dr["CSO"].ToString());
                        o_Genm_Helicoptero_PA.VIDA_LIMITE_HORAS = Convert.ToInt32(dr["VIDA_LIMITE_HORAS"].ToString());
                        o_Genm_Helicoptero_PA.TSN = Convert.ToInt32(dr["TSN"].ToString());
                        //o_Genm_Helicoptero_PA.XPOS_PALA_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_POS_PALA_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.XPOS_PALA_HELICOP_PA = dr["ID_POS_PALA_HELICOP_PA"].ToString();
                        o_Genm_Helicoptero_PA.XHELICE_HELICOP_PA = CShrapEncryption.EncryptString(dr["ID_HELICE_HELICOP_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicoptero_PA.CONTADOR = Convert.ToInt32(dr["CONTADOR"].ToString());
                        o_Genm_Helicoptero_PA.REMANENTE_DIAS = Convert.ToInt32(dr["REMANENTE_DIAS"].ToString());
                        o_Genm_Helicoptero_PA.DESCRIPCION_PALA = dr["DESCRIPCION_PALA"].ToString();
                        o_Genm_Helicoptero_PA.TSN_MINUTO = DataUtil.ObjectToInt32(dr["TSN_MINUTO"].ToString());
                        o_Genm_Helicoptero_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"].ToString());
                        o_Genm_Helicoptero_PA.REMANENTE_MINUTOS = DataUtil.ObjectToInt32(dr["REMANENTE_MINUTOS"].ToString());
                        o_Genm_Helicoptero_PA.VIDA_LIMITE_MINUTOS = DataUtil.ObjectToInt32(dr["VIDA_LIMITE_MINUTOS"].ToString());

                        l_Genm_Helicoptero_PA.Add(o_Genm_Helicoptero_PA);
                    }

                    cn.Close();
                    return l_Genm_Helicoptero_PA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_helicoptero_pa(T_GENM_HELICOPTERO_PA o_TGENM_HELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_helicoptero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICOPTEROPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XFABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NUMERO_SERIE.ToUpper();
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSO;
                    cmd.Parameters.Add("In_Fech_Ulti_OH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_RemanenteHora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_HORAS);                    
                    //cmd.Parameters.Add("In_Idposhelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOSICION_HELICOPTERO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idposhelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_HELICOPTEROPA.XPOSICION_HELICOPTERO_PA).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOSICION_HELICOPTERO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tipohelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XTIPO_HELICOPTERO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_LIMITE_SO);

                    cmd.Parameters.Add("In_VidaLimiteHoras", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_VidaLimiteCiclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_VIDA_LIMITE);

                    cmd.Parameters.Add("In_RemanenteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_CICLO);
                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_MINUTO);

                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_TURNM);
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_CURM);

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Helicop", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_FABRICACION_HELICOP);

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

        public Dictionary<string, object> prd_actualiza_helicoptero_pa(T_GENM_HELICOPTERO_PA o_TGENM_HELICOPTEROPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_helicoptero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_IdHelicopteroPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XHELICOPTERO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_HELICOPTEROPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_Idfabricantepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XFABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idmodelopa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.TSO;
                    cmd.Parameters.Add("In_Fech_Ulti_OH", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_ULTIMO_OH);
                    cmd.Parameters.Add("In_RemanenteHora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_HORAS);                    
                    //cmd.Parameters.Add("In_Idposhelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOSICION_HELICOPTERO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idposhelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_HELICOPTEROPA.XPOSICION_HELICOPTERO_PA).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XPOSICION_HELICOPTERO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tipohelicopteropa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_HELICOPTEROPA.XTIPO_HELICOPTERO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_LIMITE_SO);

                    cmd.Parameters.Add("In_VidaLimiteHoras", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_VidaLimiteCiclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_HELICOPTEROPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_RemanenteCiclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_CICLO);

                    cmd.Parameters.Add("In_RemanenteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_HELICOPTEROPA.REMANENTE_MINUTO);

                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_TURNM);
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_CURM);


                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Helicop", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_HELICOPTEROPA.FECHA_FABRICACION_HELICOP);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[35].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[36].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
