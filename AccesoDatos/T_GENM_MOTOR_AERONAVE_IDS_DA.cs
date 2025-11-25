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
    public class T_GENM_MOTOR_AERONAVE_IDS_DA : BaseConexion
    {
        public List<T_GENM_MOTOR_AERONAVE_IDS> prd_select_motor_aero_pa(string XAERONAVE_PA)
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

                    List<T_GENM_MOTOR_AERONAVE_IDS> l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_IDS o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_IDS();
                        o_Genm_Motor_Aeronave_PA.XID_MOTOR_AERONAVE_IDS = "";
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();                                                
                        o_Genm_Motor_Aeronave_PA.ID_POSICION_MOTOR_PA = Convert.ToInt32(dr["ID_POSICION_MOTOR_PA"].ToString());
                        o_Genm_Motor_Aeronave_PA.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.TSN_HORA = 0;
                        o_Genm_Motor_Aeronave_PA.TSN_MINUTO = 0;
                        o_Genm_Motor_Aeronave_PA.TSN_CICLOS = 0;
                        o_Genm_Motor_Aeronave_PA.TSO_HORA = 0;
                        o_Genm_Motor_Aeronave_PA.TSO_MINUTO = 0;
                        o_Genm_Motor_Aeronave_PA.TSO_CICLOS = 0;
                        l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Aeronave_PA;
                }
            }
        }

        public Dictionary<string, object> prd_inserta_motor_aero_ids(T_GENM_MOTOR_AERONAVE_IDS o_T_GENM_MOTOR_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_inserta_motor_aero_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Posicion_Motor_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.ID_POSICION_MOTOR_PA);
                    cmd.Parameters.Add("In_Id_Fabricante_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Modelo_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_MODELO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSN_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSN_CICLOS);
                    cmd.Parameters.Add("In_TSO_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSO_HORA);
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSO_MINUTO);
                    cmd.Parameters.Add("In_TSO_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSO_CICLOS);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.FEC_REG;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_MOTOR_AERONAVE_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public List<T_GENM_MOTOR_AERONAVE_IDS> prd_select_motor_aero_ids(string Index)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_select_motor_aero_ids", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Motor_Aero_IDS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_MOTOR_AERONAVE_IDS> l_Genm_Motor_Aeronave_PA = new List<T_GENM_MOTOR_AERONAVE_IDS>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_MOTOR_AERONAVE_IDS o_Genm_Motor_Aeronave_PA = new T_GENM_MOTOR_AERONAVE_IDS();                        
                        o_Genm_Motor_Aeronave_PA.XID_MOTOR_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_MOTOR_AERONAVE_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XID_AERONAVE_IDS = CShrapEncryption.EncryptString(dr["ID_AERONAVE_IDS"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Motor_Aeronave_PA.ID_POSICION_MOTOR_PA = Convert.ToInt32(dr["ID_POSICION_MOTOR_PA"].ToString());
                        o_Genm_Motor_Aeronave_PA.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XID_MODELO_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.TSN_HORA = Convert.ToInt32(dr["TSN_HORA"].ToString());
                        o_Genm_Motor_Aeronave_PA.TSN_MINUTO = Convert.ToInt32(dr["TSN_MINUTO"].ToString());
                        o_Genm_Motor_Aeronave_PA.TSN_CICLOS = Convert.ToInt32(dr["TSN_CICLOS"].ToString());
                        o_Genm_Motor_Aeronave_PA.TSO_HORA = Convert.ToInt32(dr["TSO_HORA"].ToString());
                        o_Genm_Motor_Aeronave_PA.TSO_MINUTO = Convert.ToInt32(dr["TSO_MINUTO"].ToString());
                        o_Genm_Motor_Aeronave_PA.TSO_CICLOS = Convert.ToInt32(dr["TSO_CICLOS"].ToString());
                        l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Aeronave_PA;
                }
            }
        }

        public Dictionary<string, object> prd_update_motor_aero_ids(T_GENM_MOTOR_AERONAVE_IDS o_T_GENM_MOTOR_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_update_motor_aero_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Motor_Aero_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_MOTOR_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aeronave_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.NUMERO_SERIE.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Posicion_Motor_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.ID_POSICION_MOTOR_PA);
                    cmd.Parameters.Add("In_Id_Fabricante_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Modelo_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_MODELO_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_TSN_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSN_HORA);
                    cmd.Parameters.Add("In_TSN_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSN_MINUTO);
                    cmd.Parameters.Add("In_TSN_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSN_CICLOS);
                    cmd.Parameters.Add("In_TSO_Hora", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSO_HORA);
                    cmd.Parameters.Add("In_TSO_Minuto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSO_MINUTO);
                    cmd.Parameters.Add("In_TSO_Ciclo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_T_GENM_MOTOR_AERONAVE_IDS.TSO_CICLOS);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_GENM_MOTOR_AERONAVE_IDS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[16].Value.ToString().Trim());
                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_delete_motor_aero_ids(T_GENM_MOTOR_AERONAVE_IDS o_T_GENM_MOTOR_AERONAVE_IDS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_IDS.prd_delete_motor_aero_ids", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Motor_Aero_IDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_MOTOR_AERONAVE_IDS.XID_MOTOR_AERONAVE_IDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_MOTOR_AERONAVE_IDS.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[3].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[4].Value.ToString().Trim());
                    return result;

                }
            }
        }


    }
}
