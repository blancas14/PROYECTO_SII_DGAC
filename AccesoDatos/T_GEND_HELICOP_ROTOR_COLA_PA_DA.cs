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
    public class T_GEND_HELICOP_ROTOR_COLA_PA_DA : BaseConexion
    {

        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GEND_HELICOP_ROTOR_COLA_PA> prd_select_heli_rot_col_pa(string XAERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_heli_rot_col_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Helicoprotorcolapa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_HELICOP_ROTOR_COLA_PA> l_Genm_Helicop_Rotor_Cola_PA = new List<T_GEND_HELICOP_ROTOR_COLA_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GEND_HELICOP_ROTOR_COLA_PA o_Genm_Helicop_Rotor_Cola_PA = new T_GEND_HELICOP_ROTOR_COLA_PA();
                        o_Genm_Helicop_Rotor_Cola_PA.XHELICOP_ROTOR_COLA_PA = CShrapEncryption.EncryptString(dr["ID_HELICOP_ROTOR_COLA_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicop_Rotor_Cola_PA.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Helicop_Rotor_Cola_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Helicop_Rotor_Cola_PA.TSN = Convert.ToInt32(dr["TSN"].ToString());
                        o_Genm_Helicop_Rotor_Cola_PA.TBO = Convert.ToInt32(dr["TBO"].ToString());
                        o_Genm_Helicop_Rotor_Cola_PA.TSO = Convert.ToInt32(dr["TSO"].ToString());
                        o_Genm_Helicop_Rotor_Cola_PA.VIDA_LIMITE_HORAS = dr["VIDA_LIMITE_HORAS"].ToString();
                        o_Genm_Helicop_Rotor_Cola_PA.REMANENTE_HORAS = dr["REMANENTE_HORAS"].ToString();
                        o_Genm_Helicop_Rotor_Cola_PA.XPOS_HC_ROTOR_COLA_PA = CShrapEncryption.EncryptString(dr["ID_POS_HC_ROTOR_COLA_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Helicop_Rotor_Cola_PA.CSN = Convert.ToInt32(dr["CSN"].ToString());
                        o_Genm_Helicop_Rotor_Cola_PA.FECHA_LIMITE_SN = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SN"]);
                        o_Genm_Helicop_Rotor_Cola_PA.CBO = Convert.ToInt32(dr["CBO"].ToString());
                        o_Genm_Helicop_Rotor_Cola_PA.FECHA_LIMITE_BO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_BO"]);
                        o_Genm_Helicop_Rotor_Cola_PA.CSO = Convert.ToInt32(dr["CSO"].ToString());
                        o_Genm_Helicop_Rotor_Cola_PA.FECHA_LIMITE_SO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SO"]);
                        o_Genm_Helicop_Rotor_Cola_PA.VIDA_LIMITE_CICLO = dr["VIDA_LIMITE_CICLO"].ToString();
                        o_Genm_Helicop_Rotor_Cola_PA.FECHA_VIDA_LIMITE = DataUtil.DateToStrDMY(dr["FECHA_VIDA_LIMITE"]);
                        o_Genm_Helicop_Rotor_Cola_PA.REMANENTE_CICLO = dr["REMANENTE_CICLO"].ToString();
                        o_Genm_Helicop_Rotor_Cola_PA.ID_HELICOP_ROTOR_COLA_PA = 0;
                        l_Genm_Helicop_Rotor_Cola_PA.Add(o_Genm_Helicop_Rotor_Cola_PA);
                    }

                    
                    cn.Close();
                    return l_Genm_Helicop_Rotor_Cola_PA;
                }
            }
        }
        
        public Dictionary<string, object> prd_inserta_heli_rot_col_pa(T_GEND_HELICOP_ROTOR_COLA_PA o_TGEND_HELICOPROTORCOLAPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_heli_rot_col_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_HELICOPROTORCOLAPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.NUMERO_PARTE.ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Char, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.NUMERO_SERIE.ToUpper();
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.TSO;
                    cmd.Parameters.Add("In_Vidalimite_Horas", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Remanente_Horas", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.REMANENTE_HORAS;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_HELICOPROTORCOLAPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idposhcrotorcolapa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_HELICOPROTORCOLAPA.XPOS_HC_ROTOR_COLA_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_VidaLimite_Ciclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_Remanente_Ciclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.REMANENTE_CICLO;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[23].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[24].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_heli_rot_col_pa(T_GEND_HELICOP_ROTOR_COLA_PA o_TGEND_HELICOPROTORCOLAPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_heli_rot_col_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGEND_HELICOPROTORCOLAPA.FLG_ESTADO).ToString();

                    cmd.Parameters.Add("In_Id_Helicoprotorcolapa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_HELICOPROTORCOLAPA.XHELICOP_ROTOR_COLA_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Parte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.NUMERO_PARTE.ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Char, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.NUMERO_SERIE.ToUpper();
                    cmd.Parameters.Add("In_TSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.TSN;
                    cmd.Parameters.Add("In_TBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.TBO;
                    cmd.Parameters.Add("In_TSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.TSO;
                    cmd.Parameters.Add("In_Vidalimite_Horas", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Remanente_Horas", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.REMANENTE_HORAS;
                    cmd.Parameters.Add("In_Idaeronavepa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_HELICOPROTORCOLAPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Idposhcrotorcolapa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGEND_HELICOPROTORCOLAPA.XPOS_HC_ROTOR_COLA_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_CSN", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_SN", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_CBO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_BO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_CSO", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_SO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_VidaLimite_Ciclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_FechaVidaLimite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGEND_HELICOPROTORCOLAPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_Remanente_Ciclo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGEND_HELICOPROTORCOLAPA.REMANENTE_CICLO;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[24].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[25].Value.ToString().Trim());

                    return result;

                }
            }
        }


    }
}
