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
    public class T_GENM_CAMBIO_MOTOR_PA_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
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
                    cmd.Parameters.Add("In_Id_Motor_Pa", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Motor.XMOTOR_AERONAVE_PA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Numero_serie_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.NUMERO_SERIE_ANTERIOR.ToString();
                    cmd.Parameters.Add("In_Id_Numero_serie_Nuevo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.NUMERO_SERIE_NUEVO.ToString();
                    cmd.Parameters.Add("In_Documento_Cambio", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.DOCUMENTO_CAMBIO.ToString();
                    cmd.Parameters.Add("In_Fecha_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Motor.FECHA_DOCUMENTO;
                    cmd.Parameters.Add("In_Fecha_Cambio_Motor", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Motor.FECHA_CAMBIO_MOTOR;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Motor.OBSERVACION.ToString();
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

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[14].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[15].Value.ToString().Trim());

                    return result;

                }
            }
        }


        public List<T_GENM_CAMBIO_MOTOR_PA> prd_select_cambio_motor(T_GENM_CAMBIO_MOTOR_PA o_genm_cambio_aeronave, string fec_ini, string fec_fin)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_cambio_motor", cn))
                {
                    cmd.BindByName = true;
                    fec_ini = fec_ini.Equals(string.Empty) == true ? "0" : fec_ini.ToString().Trim();
                    fec_fin = fec_fin.Equals(string.Empty) == true ? "0" : fec_fin.ToString().Trim();
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_genm_cambio_aeronave.XCONTREGISTRO, VariablesWeb.AuthKey)); ;
                    cmd.Parameters.Add("In_Serie_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_genm_cambio_aeronave.NUMERO_SERIE_ANTERIOR;
                    cmd.Parameters.Add("In_Serie_Nuevo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_genm_cambio_aeronave.NUMERO_SERIE_NUEVO.Trim();
                    cmd.Parameters.Add("In_Fec_Vigencia_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = fec_ini;
                    cmd.Parameters.Add("In_Fec_Vigencia_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = fec_fin;
                    cmd.Parameters.Add("In_Item", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_genm_cambio_aeronave.XITEM, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Cambio_Motor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CAMBIO_MOTOR_PA> l_Genm_Motor_Aeronave_PA = new List<T_GENM_CAMBIO_MOTOR_PA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CAMBIO_MOTOR_PA o_Genm_Motor_Aeronave_PA = new T_GENM_CAMBIO_MOTOR_PA();
                        o_Genm_Motor_Aeronave_PA.XAERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XMOTOR_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MOTOR_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.XCAMBIO_MOTOR_PA = CShrapEncryption.EncryptString(dr["ID_CAMBIO_MOTOR_PA"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE_ANTERIOR = dr["NUMERO_SERIE_ANTERIOR"].ToString();
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE_NUEVO = dr["NUMERO_SERIE_NUEVO"].ToString();
                        o_Genm_Motor_Aeronave_PA.DOCUMENTO_CAMBIO = dr["DOCUMENTO_CAMBIO"].ToString();
                        o_Genm_Motor_Aeronave_PA.XFECHA_CAMBIO_MOTOR = dr["FECHA_CAMBIO_MOTOR"].ToString();
                        o_Genm_Motor_Aeronave_PA.XFECHA_DOCUMENTO = dr["FECHA_DOCUMENTO"].ToString();
                        o_Genm_Motor_Aeronave_PA.OBSERVACION = dr["OBSERVACION"].ToString();
                        o_Genm_Motor_Aeronave_PA.XCONTREGISTRO = CShrapEncryption.EncryptString(dr["CONTREGISTRO"].ToString(), VariablesWeb.AuthKey); 
                        o_Genm_Motor_Aeronave_PA.MATRICULA = dr["MATRICULA"].ToString().Trim();
                        l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Aeronave_PA;
                }
            }
        }

        public List<T_GENM_MOTOR_AERONAVE_PA> prd_select_motor_aero_pa(string XAERONAVE_PA, string numero_serie)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_select_lista_motor", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_Pa", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Serie", OracleDbType.Varchar2, ParameterDirection.Input).Value = numero_serie;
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
                        o_Genm_Motor_Aeronave_PA.FECHA_LIMITE_SN = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SN"]);
                        o_Genm_Motor_Aeronave_PA.FECHA_LIMITE_BO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_BO"]);
                        o_Genm_Motor_Aeronave_PA.FECHA_LIMITE_SO = DataUtil.DateToStrDMY(dr["FECHA_LIMITE_SO"]);
                        o_Genm_Motor_Aeronave_PA.VIDA_LIMITE_HORAS = dr["VIDA_LIMITE_HORAS"].ToString();
                        o_Genm_Motor_Aeronave_PA.VIDA_LIMITE_CICLO = dr["VIDA_LIMITE_CICLO"].ToString();
                        o_Genm_Motor_Aeronave_PA.FECHA_VIDA_LIMITE = DataUtil.DateToStrDMY(dr["FECHA_VIDA_LIMITE"]);
                        o_Genm_Motor_Aeronave_PA.IDENTIFICADOR_DISCO_LIMITANTE = CShrapEncryption.SplitConcatStrEncrypt(dr["IDENTIFICADOR_DISCO_LIMITANTE"].ToString().Trim(), ",", VariablesWeb.AuthKey);
                        
                        o_Genm_Motor_Aeronave_PA.NUMERO_SERIE = dr["NUMERO_SERIE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_FABRICANTE = dr["DESCRIPCION_FABRICANTE"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_MODELO = dr["DESCRIPCION_MODELO"].ToString();
                        o_Genm_Motor_Aeronave_PA.DESCRIPCION_POSICION = dr["DESCRIPCION_POSICION"].ToString();
                        o_Genm_Motor_Aeronave_PA.NUMERO_PARTE = dr["NUMERO_PARTE"].ToString();
                        o_Genm_Motor_Aeronave_PA.XITEM = CShrapEncryption.EncryptString(dr["ITEM"].ToString(), VariablesWeb.AuthKey);
                        o_Genm_Motor_Aeronave_PA.ID_MOTOR_AERONAVE_PA = 0;
                        l_Genm_Motor_Aeronave_PA.Add(o_Genm_Motor_Aeronave_PA);
                    }

                    cn.Close();
                    return l_Genm_Motor_Aeronave_PA;
                }
            }
        }

        /*Permite insertar los cambios del motor*/
        public Dictionary<string, object> prd_inserta_cambios_motores(T_GENM_CAMBIO_MOTOR_PA o_TGENM_CAMBIOMOTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PARQUE_AEREO.prd_inserta_cambios_motores", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Aeronave_PA", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOMOTOR.XAERONAVE_PA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Contregistro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOMOTOR.XCONTREGISTRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Numero_Serie_Anterior", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.NUMERO_SERIE_ANTERIOR.ToUpper();
                    cmd.Parameters.Add("In_Numero_Serie_Nuevo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.NUMERO_SERIE_NUEVO.ToUpper();
                    cmd.Parameters.Add("In_Documento_Cambio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_CAMBIOMOTOR.DOCUMENTO_CAMBIO).ToUpper();
                    cmd.Parameters.Add("In_Fecha_Documento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.FECHA_DOCUMENTO;
                    cmd.Parameters.Add("In_Fecha_Cambio_Motor", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.FECHA_CAMBIO_MOTOR;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_TGENM_CAMBIOMOTOR.OBSERVACION).ToUpper();

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_CAMBIOMOTOR.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Aeronave_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Persona_Juridica", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Motor_Aeronave_PA", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Contregistro", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Item", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_CAMBIOMOTOR.XITEM, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Matricula", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_CAMBIOMOTOR.MATRICULA.ToUpper();

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[13].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[14].Value.ToString().Trim());
                    result.Add("Id_Aeronave_PA", cmd.Parameters[15].Value.ToString().Trim());
                    result.Add("Id_Persona_Juridica", cmd.Parameters[16].Value.ToString().Trim());
                    result.Add("Id_Motor_Aeronave_PA", cmd.Parameters[17].Value.ToString().Trim());
                    result.Add("Id_Contregistro", cmd.Parameters[18].Value.ToString().Trim());

                    return result;

                }
            }
        }

    }
}
