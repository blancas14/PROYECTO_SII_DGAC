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
    public class T_GENM_MOTOR_AERONAVE_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        /*Permite listar el motor de la aeronave*/
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_select_motor_aero_pa(string XAERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_motor_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Motor_Aero_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA();
                        o_Genm_Motor_Aeronave_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XPOSICION_MOTOR_PA = CShrapEncryption.EncryptString(dr["ID_POSICION_MOTOR_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.TSN = Convert.ToInt32(dr["TSN"].ToString());
                        o_Genm_Motor_Aeronave_PA.CSN = Convert.ToInt32(dr["CSN"].ToString());
                        o_Genm_Motor_Aeronave_PA.FECHA_LIMITE_SN = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SN"]);
                        o_Genm_Motor_Aeronave_PA.TBO = Convert.ToInt32(dr["TBO"].ToString());
                        o_Genm_Motor_Aeronave_PA.CBO = Convert.ToInt32(dr["CBO"].ToString());
                        o_Genm_Motor_Aeronave_PA.FECHA_LIMITE_BO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_BO"]);
                        o_Genm_Motor_Aeronave_PA.TSO = Convert.ToInt32(dr["TSO"].ToString());
                        o_Genm_Motor_Aeronave_PA.CSO = Convert.ToInt32(dr["CSO"].ToString());
                        o_Genm_Motor_Aeronave_PA.FECHA_LIMITE_SO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SO"]);
                        o_Genm_Motor_Aeronave_PA.VIDA_LIMITE_HORAS = dr["VIDA_LIMITE_HORAS"].ToString();
                        o_Genm_Motor_Aeronave_PA.VIDA_LIMITE_CICLO = dr["VIDA_LIMITE_CICLO"].ToString();
                        o_Genm_Motor_Aeronave_PA.FECHA_VIDA_LIMITE = DataUtil.DateToStrDMY(dr["FECHA_VIDA_LIMITE"]);
                        o_Genm_Motor_Aeronave_PA.IDENTIFICADOR_DISCO_LIMITANTE = CShrapEncryption.SplitConcatStrEncrypt(dr["IDENTIFICADOR_DISCO_LIMITANTE"].ToString().Trim(), ",", VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.REMANENTE_HORAS = DataUtil.ObjectToInt32(dr["REMANENTE_HORAS"].ToString());
                        o_Genm_Motor_Aeronave_PA.REMANENTE_CICLOS = DataUtil.ObjectToInt32((dr["REMANENTE_CICLOS"].ToString()));
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Motor_Aeronave_PA.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Motor_Aeronave_PA.REMANENTE_DIAS = Convert.ToInt32(DataUtil.ObjectToInt32(dr["REMANENTE_DIAS"].ToString()));
                        o_Genm_Motor_Aeronave_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.ID_MOTOR_AERONAVE_PA = 0;
                        o_Genm_Motor_Aeronave_PA.VIDA_LIMITE_MINUTO = DataUtil.ObjectToInt32(dr["VIDA_LIMITE_MINUTO"].ToString());
                        o_Genm_Motor_Aeronave_PA.TSN_MINUTO = DataUtil.ObjectToInt32(dr["TSN_MINUTO"].ToString());
                        o_Genm_Motor_Aeronave_PA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"].ToString());
                        o_Genm_Motor_Aeronave_PA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"].ToString());
                        o_Genm_Motor_Aeronave_PA.REMANENTE_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_MINUTO"].ToString());
                        o_Genm_Motor_Aeronave_PA.FECHA_TURNM = DataUtil.DateToStrDMY(dr["FECHA_TURNM"]);
                        o_Genm_Motor_Aeronave_PA.FECHA_CURM = DataUtil.DateToStrDMY(dr["FECHA_CURM"]);
                        o_Genm_Motor_Aeronave_PA.VIDA_LIMITE_CALENDARIO = dr["VIDA_LIMITE_CALENDARIO"].ToString();
                        o_Genm_Motor_Aeronave_PA.XUNIDAD_MEDIDA_CALENDARIO = CShrapEncryption.EncryptString(dr["ID_UNIDAD_MEDIDA_CALENDARIO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.FECHA_FABRICACION_MOTOR = DataUtil.DateToStrDMY(dr["FECHA_FABRICACION_MOTOR"]);
                        o_Genm_Motor_Aeronave_PA.ID_POSICION_MOTOR_PA = Convert.ToInt32(dr["ID_POSICION_MOTOR_PA"].ToString());
                        o_Genm_Motor_Aeronave_PA.XID_PROPULSION = (dr["ID_SISTEMA_PROPULSION"].ToString().Trim().Length == 0 || DataUtil.ObjectToIntTryParse(dr["ID_SISTEMA_PROPULSION"]) == 0) ? "" : CShrapEncryption.EncryptString(dr["ID_SISTEMA_PROPULSION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.DESC_PROPULSION = dr["DESCRIPCION_ESPECIFICA"].ToString();


                        l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Aeronave_PA;
                }
            }
        }
        /*Permite insertar el motor de la aeronave*/
        public Dictionary<string, object> prd_inserta_motor_aero_pa(T_GENM_MOTOR_AERONAVE_PA o_TGENM_MOTORAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_motor_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_MOTORAERONAVEPA.NUMERO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_MOTORAERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("In_Fabricante_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XFABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Modelo_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tsn", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.TSN;
                    cmd.Parameters.Add("In_Tbo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.TBO;
                    cmd.Parameters.Add("In_Tso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.TSO;
                    cmd.Parameters.Add("In_Vida_Limite_Horas", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Vida_Limite_Ciclo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_Identif_Disc_Limi", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.IDENTIFICADOR_DISCO_LIMITANTE;
                    cmd.Parameters.Add("In_Remanente_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_HORAS);
                    cmd.Parameters.Add("In_Remanente_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_CICLOS);
                    cmd.Parameters.Add("In_Id_Posicion_Motor_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XPOSICION_MOTOR_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Csn", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_Sn", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_Cso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_So", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_Cbo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_Bo", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_Fecha_Vida_Limite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_NumeroParte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.NUMERO_PARTE.ToUpper().Trim();
                    cmd.Parameters.Add("In_RemanteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_MINUTO);

                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_TURNM);
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_CURM);


                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Motor_Aeronave_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Vida_Limite_Calendario", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_CALENDARIO;
                    cmd.Parameters.Add("In_Id_Unidad_Medida_Calendario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XUNIDAD_MEDIDA_CALENDARIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Motor", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_FABRICACION_MOTOR);

                    cmd.Parameters.Add("In_Id_Propulsion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_MOTORAERONAVEPA.XID_PROPULSION).Trim().Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XID_PROPULSION, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[34].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[35].Value.ToString().Trim());
                    result.Add("Id_Motor_Aeronave", cmd.Parameters[36].Value.ToString().Trim());
                    return result;

                }
            }
        }
        /*Permite actualizar el motor de la aeronave*/
        public Dictionary<string, object> prd_actualiza_motor_aero_pa(T_GENM_MOTOR_AERONAVE_PA o_TGENM_MOTORAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_actualiza_motor_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Motor_Aeronave_PA", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XMOTOR_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_TGENM_MOTORAERONAVEPA.NUMERO_SERIE).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_MOTORAERONAVEPA.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.FEC_ACT;
                    cmd.Parameters.Add("In_Fabricante_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XFABRICANTE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Modelo_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XMODELO_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Tsn", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.TSN;
                    cmd.Parameters.Add("In_Tbo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.TBO;
                    cmd.Parameters.Add("In_Tso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.TSO;
                    cmd.Parameters.Add("In_Vida_Limite_Horas", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_HORAS;
                    cmd.Parameters.Add("In_Vida_Limite_Ciclo", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_CICLO;
                    cmd.Parameters.Add("In_Identif_Disc_Limi", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.IDENTIFICADOR_DISCO_LIMITANTE;
                    cmd.Parameters.Add("In_Remanente_Horas", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_HORAS);
                    cmd.Parameters.Add("In_Remanente_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_CICLOS);
                    cmd.Parameters.Add("In_Id_Posicion_Motor_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XPOSICION_MOTOR_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Csn", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.CSN;
                    cmd.Parameters.Add("In_Fecha_Limite_Sn", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_SN);
                    cmd.Parameters.Add("In_Cso", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.CSO;
                    cmd.Parameters.Add("In_Fecha_Limite_So", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_SO);
                    cmd.Parameters.Add("In_Cbo", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.CBO;
                    cmd.Parameters.Add("In_Fecha_Limite_Bo", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_BO);
                    cmd.Parameters.Add("In_Fecha_Vida_Limite", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_VIDA_LIMITE);
                    cmd.Parameters.Add("In_NumeroParte", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.NUMERO_PARTE.ToUpper().Trim();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_RemanteDias", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_DIAS);

                    cmd.Parameters.Add("In_VidaLimiteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_MINUTO);
                    cmd.Parameters.Add("In_TsnMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.TSN_MINUTO);
                    cmd.Parameters.Add("In_TboMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.TBO_MINUTO);
                    cmd.Parameters.Add("In_TsoMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.TSO_MINUTO);
                    cmd.Parameters.Add("In_RemanenteMinuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_MOTORAERONAVEPA.REMANENTE_MINUTO);

                    cmd.Parameters.Add("In_FechaTurnm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_TURNM);
                    cmd.Parameters.Add("In_FechaCurm", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_CURM);

                    cmd.Parameters.Add("In_Vida_Limite_Calendario", OracleDbType.Char, ParameterDirection.Input).Value = o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_CALENDARIO;
                    cmd.Parameters.Add("In_Id_Unidad_Medida_Calendario", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.StringReturnNull(CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XUNIDAD_MEDIDA_CALENDARIO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Fabricacion_Motor", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.StrToDateDMY(o_TGENM_MOTORAERONAVEPA.FECHA_FABRICACION_MOTOR);

                    cmd.Parameters.Add("In_Id_Propulsion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(o_TGENM_MOTORAERONAVEPA.XID_PROPULSION).Trim().Length == 0 ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XID_PROPULSION, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[27].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[28].Value.ToString().Trim());
                    result.Add("Id_Motor_Aeronave", CShrapEncryption.DecryptString(o_TGENM_MOTORAERONAVEPA.XMOTOR_AERONAVE_PA, VariablesWeb.AuthKey));
                    return result;

                }
            }
        }
        /*Permite obtener los datos del motor*/
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_sel_dato_aeroanve(string XAERONAVEPA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_dato_aeroanve", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVEPA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Datos_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MOTOR_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_PA o_TGENM_DATOSAERONAVE = new T_GENM_MOTOR_AERONAVE_PA();

                        o_TGENM_DATOSAERONAVE.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.NUMERO_SERIE = dr["NUMERO_SERIE_MOTOR"].ToString().Trim();
                        o_TGENM_DATOSAERONAVE.CONTREGISTRO = Convert.ToInt16(dr["CONTREGISTRO"].ToString().Trim());

                        l_GENM_DATOS_AERONAVE.Add(o_TGENM_DATOSAERONAVE);
                    }

                    cn.Close();
                    return l_GENM_DATOS_AERONAVE;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_cambio_motor(T_GENM_CAMBIO_MOTOR_PA o_Genm_Motor)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_cambio_motor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Motor.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Numero_serie_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.NUMERO_SERIE_ANTERIOR.ToString();
                    cmd.Parameters.Add("In_Id_Numero_serie_Nuevo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.NUMERO_SERIE_NUEVO.ToString();
                    cmd.Parameters.Add("In_Documento_Cambio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.DOCUMENTO_CAMBIO.ToString();
                    cmd.Parameters.Add("In_Fecha_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.FECHA_DOCUMENTO;
                    cmd.Parameters.Add("In_Fecha_Cambio_Motor", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Motor.FECHA_CAMBIO_MOTOR;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Motor.OBSERVACION.ToString();
                    cmd.Parameters.Add("In_ContRegistro", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Motor.CONTREGISTRO;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_Genm_Motor.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Motor.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Motor.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Motor.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Motor.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_MOTOR_AERONAVE_PA> prd_detalle_motor_aeronave_pa(string XMOTOR_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_detalle_motor_aeronave_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Motor_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XMOTOR_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Motor_Aeronave_PA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_PA o_TGENM_MOTORAERONAVEPA = new T_GENM_MOTOR_AERONAVE_PA();
                        o_TGENM_MOTORAERONAVEPA.ID_MOTOR_AERONAVE_PA = 0;
                        o_TGENM_MOTORAERONAVEPA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_MOTORAERONAVEPA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_MOTORAERONAVEPA.XPOSICION_MOTOR_PA = CShrapEncryption.EncryptString(dr["ID_POSICION_MOTOR_PA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_MOTORAERONAVEPA.XFABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_MOTORAERONAVEPA.XMODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_MOTORAERONAVEPA.TSN = Convert.ToInt32(DataUtil.ObjectToInt32(dr["TSN"].ToString()));
                        o_TGENM_MOTORAERONAVEPA.CSN = Convert.ToInt32(DataUtil.ObjectToInt32(dr["CSN"].ToString()));
                        o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_SN = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SN"]);
                        o_TGENM_MOTORAERONAVEPA.TBO = Convert.ToInt32(dr["TBO"].ToString());
                        o_TGENM_MOTORAERONAVEPA.CBO = Convert.ToInt32(dr["CBO"].ToString());
                        o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_BO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_BO"]);
                        o_TGENM_MOTORAERONAVEPA.TSO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["TSO"].ToString()));
                        o_TGENM_MOTORAERONAVEPA.CSO = Convert.ToInt32(DataUtil.ObjectToInt32(dr["CSO"].ToString()));
                        o_TGENM_MOTORAERONAVEPA.FECHA_LIMITE_SO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SO"]);
                        o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_HORAS = dr["VIDA_LIMITE_HORAS"].ToString();
                        o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_CICLO = dr["VIDA_LIMITE_CICLO"].ToString();
                        o_TGENM_MOTORAERONAVEPA.FECHA_VIDA_LIMITE = DataUtil.DateToStrDMY(dr["FECHA_VIDA_LIMITE"]);
                        o_TGENM_MOTORAERONAVEPA.IDENTIFICADOR_DISCO_LIMITANTE = CShrapEncryption.SplitConcatStrEncrypt(dr["IDENTIFICADOR_DISCO_LIMITANTE"].ToString().Trim(), ",", VariablesWeb.AuthKey);
                        o_TGENM_MOTORAERONAVEPA.REMANENTE_HORAS = Convert.ToInt32(DataUtil.ObjectToInt32(dr["REMANENTE_HORAS"].ToString()));
                        o_TGENM_MOTORAERONAVEPA.REMANENTE_CICLOS = Convert.ToInt32(DataUtil.ObjectToInt32(dr["REMANENTE_CICLOS"].ToString()));
                        o_TGENM_MOTORAERONAVEPA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_TGENM_MOTORAERONAVEPA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_TGENM_MOTORAERONAVEPA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_TGENM_MOTORAERONAVEPA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_TGENM_MOTORAERONAVEPA.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_TGENM_MOTORAERONAVEPA.DESCRIPCION_SITUACION = dr["DESCRIPCION_SITUACION"].ToString();
                        o_TGENM_MOTORAERONAVEPA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        o_TGENM_MOTORAERONAVEPA.VIDA_LIMITE_MINUTO = DataUtil.ObjectToInt32(dr["VIDA_LIMITE_MINUTO"].ToString());
                        o_TGENM_MOTORAERONAVEPA.TSN_MINUTO = DataUtil.ObjectToInt32(dr["TSN_MINUTO"].ToString());
                        o_TGENM_MOTORAERONAVEPA.TBO_MINUTO = DataUtil.ObjectToInt32(dr["TBO_MINUTO"].ToString());
                        o_TGENM_MOTORAERONAVEPA.TSO_MINUTO = DataUtil.ObjectToInt32(dr["TSO_MINUTO"].ToString());
                        o_TGENM_MOTORAERONAVEPA.REMANENTE_MINUTO = DataUtil.ObjectToInt32(dr["REMANENTE_MINUTO"].ToString());
                        o_TGENM_MOTORAERONAVEPA.XFECHA_TURNM = dr["XFECHA_TURNM"].ToString().Trim();
                        o_TGENM_MOTORAERONAVEPA.XFECHA_CURM = dr["XFECHA_CURM"].ToString().Trim();

                        o_TGENM_MOTORAERONAVEPA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_TGENM_MOTORAERONAVEPA.DESCRIPCION_INSPECCION = dr["DESCRIPCION_INSPECCION"].ToString().Trim();

                        o_TGENM_MOTORAERONAVEPA.XID_SITUACION_MOTOR_LAST_PARTE = CShrapEncryption.EncryptString(dr["ID_SITUACION_MOTOR_PA"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_TGENM_MOTORAERONAVEPA.XMES = dr["ID_MES"].ToString().Trim();
                        o_TGENM_MOTORAERONAVEPA.XANO = dr["ID_ANO"].ToString().Trim();

                        l_Genm_Motor_Aeronave_PA.Add(o_TGENM_MOTORAERONAVEPA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Aeronave_PA;

                }
            }
        }

        /*Permite paginar el motor de la aeronave*/
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_sel_pag_motor_aero_pa(string XAERONAVE_PA, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_pag_motor_aero_pa", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Motor_Aero_Pa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_PA();
                        o_Genm_Motor_Aeronave_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Motor_Aeronave_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());

                        l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Aeronave_PA;
                }
            }
        }


        /*Lista el Historial de series en dicha posicion de la aeronave*/
        public List<T_GENM_MOTOR_AERONAVE_PA> prd_select_HSeries(string contregistro, string item)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_sel_HSeriesPosicion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(contregistro, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Item", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_HSeries", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MOTOR_AERONAVE_PA> l_Genm_Motor_Serie_PA = new List<T_GENM_MOTOR_AERONAVE_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Serie_PA = new T_GENM_MOTOR_AERONAVE_PA();
                        o_Genm_Motor_Serie_PA.XNUMERO_SERIE = CShrapEncryption.EncryptString(dr["NUMERO_SERIE"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Serie_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString().Equals(string.Empty) == true ? "SIN SERIE" : dr["NUMERO_SERIE"].ToString();

                        l_Genm_Motor_Serie_PA.Add(o_Genm_Motor_Serie_PA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Serie_PA;
                }
            }
        }



        public T_GENM_MOTOR_AERONAVE_PA Prd_MSelectMotor(T_GENM_MOTOR_AERONAVE_PA o_GENM_MOTOR_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_MSelect_Motor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_AeronavePA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_MOTOR_AERONAVE_PA.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_MotorPA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_MOTOR_AERONAVE_PA.XMOTOR_AERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_MOTOR_AERONAVE_PA o_Genm_Motor_Serie_PA = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Motor_Serie_PA = new T_GENM_MOTOR_AERONAVE_PA();
                        o_Genm_Motor_Serie_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Serie_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Serie_PA.XID_PROPULSION = CShrapEncryption.EncryptString(dr["ID_SISTEMA_PROPULSION"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Serie_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();

                    }

                    cn.Close();
                    return o_Genm_Motor_Serie_PA;
                }
            }
        }


        public Dictionary<string, object> Prd_UpdatePropulsion(T_GENM_MOTOR_AERONAVE_PA o_MAE_GENM_MOTOR_AERONAVE_PA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_Update_PropulsionPA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_GENM_MOTOR_AERONAVE_PA.XAERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Motor_PA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_GENM_MOTOR_AERONAVE_PA.XMOTOR_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_SistemaPropulsionPA", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_MAE_GENM_MOTOR_AERONAVE_PA.XID_PROPULSION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_MAE_GENM_MOTOR_AERONAVE_PA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_MAE_GENM_MOTOR_AERONAVE_PA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
