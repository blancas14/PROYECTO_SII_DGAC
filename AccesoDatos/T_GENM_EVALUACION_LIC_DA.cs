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
    public class T_GENM_EVALUACION_LIC_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_eval_lic(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_inserta_eval_lic", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_PERSONAL_AERONAUTICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_VENCIMIENTO;
                    cmd.Parameters.Add("In_Fecha_Prox_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PROX_EVALUACION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EVALUACION_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FEC_REG;
                    cmd.Parameters.Add("In_Id_Licencia_Eva_Med", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_LICENCIA_EVA_MED.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Evaluacion_Lic", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[9].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[10].Value.ToString().Trim());
                    result.Add("Id_Evaluacion_Lic", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_eval_lic(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_actualiza_eval_lic", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_EVALUACION_LIC.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_PERSONAL_AERONAUTICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_VENCIMIENTO;
                    cmd.Parameters.Add("In_Fecha_Prox_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PROX_EVALUACION;                    
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FEC_ACT;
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

        public T_GENM_EVALUACION_LIC prd_det_evaluacion_lic(T_GENM_EVALUACION_LIC o_T_GENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_det_evaluacion_lic", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_Id_Evaluacion_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_EVALUACION_LIC.XID_EVALUACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_EVALUACION_LIC.ID_EVALUACION_LIC = 0;
                        o_T_GENM_EVALUACION_LIC.XID_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.DES_TIPO_LICENCIA = dr["DES_TIPO_LICENCIA"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.DES_TIPO_EVALUACION = dr["DES_TIPO_EVALUACION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.NUMERO_CERTIFICADO = dr["NUMERO_CERTIFICADO"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.FECHA_EXPEDICION = DataUtil.ObjectToDateTime(dr["FECHA_EXPEDICION"]);
                        o_T_GENM_EVALUACION_LIC.FECHA_PROX_EVALUACION = DataUtil.ObjectToDateTime(dr["FECHA_PROX_EVALUACION"]);
                        o_T_GENM_EVALUACION_LIC.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTime(dr["FECHA_VENCIMIENTO"]);
                    }

                    cn.Close();
                    return o_T_GENM_EVALUACION_LIC;

                }
            }
        }

        public List<T_GENM_EVALUACION_LIC> prd_sel_pag_Evaluacion(string Id_Licencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_sel_pag_Evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(Id_Licencia.ToString(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_EVALUACION_LIC> l_GENM_EVALUACION_LIC = new List<T_GENM_EVALUACION_LIC>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        int NUMERO_CERTIFICADO = Convert.ToInt32(dr["NUMERO_CERTIFICADO"]);

                        T_GENM_EVALUACION_LIC o_T_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC();
                        o_T_GENM_EVALUACION_LIC.XID_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.ID_TIPO_EVALUACION_LIC = Convert.ToInt32(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_EXPEDICION = dr["FECHA_EXPEDICION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_PRORROGA = dr["FECHA_PRORROGA"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XFECHA_PROX_EVALUACION = dr["FECHA_PROX_EVALUACION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_T_GENM_EVALUACION_LIC.FLG_HISTORICO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_HISTORICO"].ToString().Trim()));
                        o_T_GENM_EVALUACION_LIC.FLG_SUSPENCION = Convert.ToBoolean(Convert.ToInt16(dr["FLG_SUSPENCION"].ToString().Trim()));
                        o_T_GENM_EVALUACION_LIC.NUMERO_CERTIFICADO = NUMERO_CERTIFICADO == 0 ? Variables.ValorFalso : CShrapEncryption.EncryptString(NUMERO_CERTIFICADO.ToString(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.FLG_CERTIFICADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_CERTIFICADO"].ToString().Trim()));
                        o_T_GENM_EVALUACION_LIC.FLG_BTN_ACTIVO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_BTN_ACTIVO"].ToString().Trim()));
                        l_GENM_EVALUACION_LIC.Add(o_T_GENM_EVALUACION_LIC);
                    }

                    cn.Close();
                    return l_GENM_EVALUACION_LIC;

                }
            }
        }

        public Dictionary<string, object> prd_inserta_evaluacion(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_evaluacion", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Evalucion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_LICENCIA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_PERSONAL_AERONAUTICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_VENCIMIENTO;
                    cmd.Parameters.Add("In_Fecha_Prox_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PROX_EVALUACION;
                    cmd.Parameters.Add("In_Fecha_Prorroga", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PRORROGA;                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_EVALUACION_LIC.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FEC_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[10].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[11].Value.ToString().Trim());

                    return result;

                }
            }
        }
        public T_GENM_EVALUACION_LIC prd_det_Evaluacion(T_GENM_EVALUACION_LIC o_T_GENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_det_Evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_GENM_EVALUACION_LIC.XID_EVALUACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Evaluacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_GENM_EVALUACION_LIC.ID_EVALUACION_LIC = 0;
                        o_T_GENM_EVALUACION_LIC.XID_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.ID_TIPO_EVALUACION_LIC = Convert.ToInt32(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.XID_PERSONAL_AERONAUTICO = CShrapEncryption.EncryptString(dr["ID_PERSONAL_AERONAUTICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_EVALUACION_LIC.TIPO_EVALUACION = dr["TIPO_EVALUACION"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.FECHA_EXPEDICION = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_EXPEDICION"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.FECHA_PROX_EVALUACION = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_PROX_EVALUACION"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_VENCIMIENTO"].ToString().Trim());
                        o_T_GENM_EVALUACION_LIC.FECHA_PRORROGA = DataUtil.ObjectToDateTimeNullVacio(dr["FECHA_PRORROGA"].ToString().Trim()); 
                        o_T_GENM_EVALUACION_LIC.XFLG_PRORROGA = dr["FLG_PRORROGA"].ToString().Trim();
                        o_T_GENM_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_EVALUACION_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return o_T_GENM_EVALUACION_LIC;

                }
            }
        }

        public Dictionary<string, object> prd_act_Evaluacion(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_act_Evaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_EVALUACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Expedicion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_EXPEDICION;
                    cmd.Parameters.Add("In_Fecha_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_VENCIMIENTO;
                    cmd.Parameters.Add("In_Fecha_Prox_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PROX_EVALUACION;
                    cmd.Parameters.Add("In_Fecha_Prorroga", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PRORROGA;                    
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[7].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[8].Value.ToString().Trim());
                    return result;

                }
            }
        }
        public Dictionary<string, object> prd_his_fecha_prorroga(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_his_fecha_prorroga", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_EVALUACION_LIC.XID_EVALUACION_LIC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Fecha_Prorroga", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_PRORROGA;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FEC_ACT;
                    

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

        public Dictionary<string, object> prd_inserta_evaluacion_wcf(T_GENM_EVALUACION_LIC o_TGENM_EVALUACION_LIC)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_LICENCIA_HABILITACION_LIC.prd_inserta_evaluacion_wcf", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Evalucion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_EVALUACION_LIC.ID_TIPO_EVALUACION_LIC);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_EVALUACION_LIC.ID_TIPO_LICENCIA);
                    cmd.Parameters.Add("In_Id_Personal_Aeronautico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(o_TGENM_EVALUACION_LIC.ID_PERSONAL_AERONAUTICO);
                    cmd.Parameters.Add("In_Fecha_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_EVALUACION_LIC.FECHA_EVALUACION;
                    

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
