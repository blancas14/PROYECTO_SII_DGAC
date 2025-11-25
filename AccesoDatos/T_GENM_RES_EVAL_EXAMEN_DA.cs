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
    public class T_GENM_RES_EVAL_EXAMEN_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_sinasoc(string numerodocumento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_eval_med_sinasoc", cn))
                {
                    string XNUMERODOC = numerodocumento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(numerodocumento.ToString().Trim(), VariablesWeb.AuthKey);
                     
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = XNUMERODOC;
                    cmd.Parameters.Add("Out_Cur_Eval_Med_Sin_Asoc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = CShrapEncryption.EncryptString(dr["ID_RES_EVAL_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XID_NRO_EVAL_FICHA = CShrapEncryption.EncryptString(dr["ID_NRO_EVAL_FICHA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_MOT_EVA_LIC = dr["DES_TIP_MOT_EVA_LIC"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_CLASE = dr["DES_TIP_CLASE"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_RESUL_EVAL = dr["DES_RESUL_EVAL"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA = dr["FECHA_CARGA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XHORA_CARGA = dr["HORA_CARGA"].ToString().Trim();                       
                        l_GENM_RES_EVAL_EXAMEN.Add(o_T_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public T_GENM_RES_EVAL_EXAMEN prd_sel_nombre_paciente(string NUMERODOCUMENTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_nombre_paciente", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(NUMERODOCUMENTO.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Eval_Paciente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RES_EVAL_EXAMEN o_TGENM_RES_EVAL_EXAMEN = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TGENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_TGENM_RES_EVAL_EXAMEN.XNOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_TGENM_RES_EVAL_EXAMEN.XNUMERO_DOCUMENTO = CShrapEncryption.EncryptString(dr["NUMERO_DOCUMENTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_RES_EVAL_EXAMEN.ID_TIPO_DOCUMETO = DataUtil.ObjectToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_TGENM_RES_EVAL_EXAMEN.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToInt32(dr["ID_PERSONAL_AERONAUTICO"]);

                    }

                    cn.Close();

                    return o_TGENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_rechazada(string numerodocumento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_eval_med_rechazada", cn))
                {
                    string XNUMERODOC = numerodocumento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(numerodocumento.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = XNUMERODOC;
                    cmd.Parameters.Add("Out_Cur_Eval_Med_Rechazada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = CShrapEncryption.EncryptString(dr["ID_RES_EVAL_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XID_NRO_EVAL_FICHA = CShrapEncryption.EncryptString(dr["ID_NRO_EVAL_FICHA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_MOT_EVA_LIC = dr["DES_TIP_MOT_EVA_LIC"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_CLASE = dr["DES_TIP_CLASE"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_RESUL_EVAL = dr["DES_RESUL_EVAL"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDESCRIPCION_SITUACION_ESTADO = dr["DESCRIPCION_SITUACION_ESTADO"].ToString().Trim();                        
                        l_GENM_RES_EVAL_EXAMEN.Add(o_T_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_asociada(string numerodocumento)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_eval_med_asociada", cn))
                {
                    string XNUMERODOC = numerodocumento.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(numerodocumento.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = XNUMERODOC;
                    cmd.Parameters.Add("Out_Cur_Eval_Med_Asociada", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XNRO_LICENCIA = dr["NRO_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XNRO_LEGAJO = dr["NRO_LEGAJO"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();                                                
                        l_GENM_RES_EVAL_EXAMEN.Add(o_T_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_asoc_det(string numerolicencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_eval_med_asoc_det", cn))
                {
                   
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(numerolicencia.ToString().Trim(), VariablesWeb.AuthKey); 
                    cmd.Parameters.Add("Out_Cur_Eval_Med_Asoc_Det", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_LICENCIA = CShrapEncryption.EncryptString(dr["ID_LICENCIA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XID_NRO_EVAL_FICHA = CShrapEncryption.EncryptString(dr["ID_NRO_EVAL_FICHA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XNRO_LICENCIA = dr["NRO_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XNRO_LEGAJO = dr["NRO_LEGAJO"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_MOT_EVA_LIC = dr["DES_TIP_MOT_EVA_LIC"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_CLASE = dr["DES_TIP_CLASE"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_RESUL_EVAL = dr["DES_RESUL_EVAL"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XESTADO_EVAL = dr["ESTADO_EVAL"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XNUMERO_CERTIFICADO = CShrapEncryption.EncryptString(dr["NUMERO_CERTIFICADO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["ESTADO"].ToString().Trim()));
                        l_GENM_RES_EVAL_EXAMEN.Add(o_T_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public Dictionary<string, object> prd_rechaza_eval_medica(T_GENM_RES_EVAL_EXAMEN o_TGENMRESEVALEXAMEN_DISCREPANCIA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_rechaza_eval_medica", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Res_Eval_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENMRESEVALEXAMEN_DISCREPANCIA.XID_RES_EVAL_EXAMEN.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Desc_Situa_Est", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENMRESEVALEXAMEN_DISCREPANCIA.DESCRIPCION_SITUACION_ESTADO.Trim().ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENMRESEVALEXAMEN_DISCREPANCIA.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENMRESEVALEXAMEN_DISCREPANCIA.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[4].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[5].Value.ToString().Trim());


                    return result;

                }
            }
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_med_aso_lic(string objNumeroDoc, string objTipoLicencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_eval_med_aso_lic", cn))
                {
                    string XNUMERODOC = objNumeroDoc.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objNumeroDoc.ToString().Trim(), VariablesWeb.AuthKey);
                    string XTIPOLICENCIA = objTipoLicencia.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objTipoLicencia.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = XNUMERODOC;
                    cmd.Parameters.Add("In_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(XTIPOLICENCIA);
                    cmd.Parameters.Add("Out_Cur_Eval_Med_Asoc_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = CShrapEncryption.EncryptString(dr["ID_RES_EVAL_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XID_NRO_EVAL_FICHA = CShrapEncryption.EncryptString(dr["ID_NRO_EVAL_FICHA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_MOT_EVA_LIC = dr["DES_TIP_MOT_EVA_LIC"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_CLASE = dr["DES_TIP_CLASE"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_RESUL_EVAL = dr["DES_RESUL_EVAL"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA = dr["FECHA_CARGA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString().Trim();                        
                        o_T_GENM_RES_EVAL_EXAMEN.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XFLG_EVALUACION = dr["FEC_EVALUACION"].ToString().Trim();
                        l_GENM_RES_EVAL_EXAMEN.Add(o_T_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public Dictionary<string, object> prd_insert_res_eval_exam(T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_insert_res_eval_exam", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Eval_Nro_Ficha", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.EVAL_NRO_FICHA;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("In_Flg_Evaluacion", OracleDbType.Char, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.FLG_EVALUACION;
                    cmd.Parameters.Add("In_Id_Tipo_Motivo_Eva_Lic", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_TIPO_MOTIVO_EVA_LIC;
                    cmd.Parameters.Add("In_Id_Tipo_Clase", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_TIPO_CLASE;
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_TIPO_LICENCIA;
                    cmd.Parameters.Add("In_Id_Restriccion_Medica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_RESTRICCION_MEDICA;
                    cmd.Parameters.Add("In_Num_Historia_Clinica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.NUM_HISTORIA_CLINICA.ToUpper();
                    cmd.Parameters.Add("In_Fec_Evaluacion", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.FEC_EVALUACION;
                    cmd.Parameters.Add("In_Obs_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.OBS_EVALUACION.ToUpper();
                    cmd.Parameters.Add("In_Obs_Alergia", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.OBS_ALERGIA.ToUpper();
                    cmd.Parameters.Add("In_Obs_Sanidad", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.OBS_SANIDAD.ToUpper();
                    cmd.Parameters.Add("In_Pac_Talla", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.PAC_TALLA;
                    cmd.Parameters.Add("In_Pac_Peso", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.PAC_PESO;
                    cmd.Parameters.Add("In_Id_Medico_Evaluador", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_MEDICO_EVALUADOR;
                    cmd.Parameters.Add("In_Fec_Vencimiento", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.FEC_VENCIMIENTO;
                    cmd.Parameters.Add("In_Id_Paciente", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_PACIENTE;
                    cmd.Parameters.Add("In_Id_Resultado_Evaluacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_RESULTADO_EVALUACION;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_GENM_RES_EVAL_EXAMEN.ID_USUARIO_REG;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_X_Code", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_T_GENM_RES_EVAL_EXAMEN.XCODIGO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[20].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[21].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_evaluacion_medica(string txtPaciente, int NumPag = 1, int CantRegxPag = 3)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_evaluacion_medica", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Paciente", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(txtPaciente.ToString().Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Evaluacion_Medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = CShrapEncryption.EncryptString(dr["ID_RES_EVAL_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_RES_EVAL_EXAMEN.XID_NRO_EVAL_FICHA = CShrapEncryption.EncryptString(dr["ID_NRO_EVAL_FICHA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();
                        o_GENM_RES_EVAL_EXAMEN.XDES_TIP_MOT_EVA_LIC = dr["DES_TIP_MOT_EVA_LIC"].ToString().Trim();
                        o_GENM_RES_EVAL_EXAMEN.XDES_TIP_CLASE = dr["DES_TIP_CLASE"].ToString().Trim();
                        o_GENM_RES_EVAL_EXAMEN.XDES_RESUL_EVAL = dr["DES_RESUL_EVAL"].ToString().Trim();
                        o_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA = dr["FECHA_CARGA"].ToString().Trim();
                        o_GENM_RES_EVAL_EXAMEN.XFECHA_EVALUACION = dr["FEC_EVALUACION"].ToString().Trim();
                        o_GENM_RES_EVAL_EXAMEN.XHORA_CARGA = dr["HORA_CARGA"].ToString().Trim();
                        o_GENM_RES_EVAL_EXAMEN.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_GENM_RES_EVAL_EXAMEN.Add(o_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_pag_eval_aso_lic(string objNumeroDoc, string objTipoLicencia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_eval_aso_lic", cn))
                {
                    string XNUMERODOC = objNumeroDoc.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objNumeroDoc.ToString().Trim(), VariablesWeb.AuthKey);
                    string XTIPOLICENCIA = objTipoLicencia.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objTipoLicencia.ToString().Trim(), VariablesWeb.AuthKey);

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = XNUMERODOC;
                    cmd.Parameters.Add("In_Tipo_Licencia", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt32(XTIPOLICENCIA);
                    cmd.Parameters.Add("Out_Cur_Eval_Asoc_Lic", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = CShrapEncryption.EncryptString(dr["ID_RES_EVAL_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XID_NRO_EVAL_FICHA = CShrapEncryption.EncryptString(dr["ID_NRO_EVAL_FICHA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_MOT_EVA_LIC = dr["DES_TIP_MOT_EVA_LIC"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_CLASE = dr["DES_TIP_CLASE"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_RESUL_EVAL = dr["DES_RESUL_EVAL"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA = dr["FECHA_CARGA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XFECHA_VENCIMIENTO = dr["FECHA_VENCIMIENTO"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_TIPO_MOTIVO_EVA_LIC = CShrapEncryption.EncryptString(dr["ID_TIPO_MOTIVO_EVA_LIC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XFLG_EVALUACION = dr["FEC_EVALUACION"].ToString().Trim();
                        l_GENM_RES_EVAL_EXAMEN.Add(o_T_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public StringBuilder prd_mail_eval_medica_rechazada(string ID_RES_EVAL_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_mail_eval_medica_rechazada", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Res_Eval_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(ID_RES_EVAL_EXAMEN.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Rechazados_Eval_Medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RES_EVAL_EXAMEN obj_T_Genm_Res_Eval_Examen = new T_GENM_RES_EVAL_EXAMEN();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_T_Genm_Res_Eval_Examen.ID_RES_EVAL_EXAMEN = 0;
                        obj_T_Genm_Res_Eval_Examen.DES_LOCAL_MEDICO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper(); ;
                        obj_T_Genm_Res_Eval_Examen.DESCRIPCION_SITUACION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_SITUACION_ESTADO"]).Trim().ToUpper();
                        obj_T_Genm_Res_Eval_Examen.NUM_HISTORIA_CLINICA = DataUtil.ObjectToStringTryParse(dr["NUM_HISTORIA_CLINICA"]).Trim().ToUpper();
                        obj_T_Genm_Res_Eval_Examen.NOMBRE_PACIENTE = DataUtil.ObjectToStringTryParse(dr["NOM_PACIENTE"]).Trim().ToUpper();                       
                    }

                    StringBuilder MailBody = new StringBuilder();

                    MailBody.Append("Centro Médico : " + obj_T_Genm_Res_Eval_Examen.DES_LOCAL_MEDICO);
                    MailBody.Append("<br>");
                    MailBody.Append("<br>- Paciente : " + obj_T_Genm_Res_Eval_Examen.NOMBRE_PACIENTE);
                    MailBody.Append("<br>- Observación : " + obj_T_Genm_Res_Eval_Examen.DESCRIPCION_SITUACION_ESTADO);
                    MailBody.Append("<br>- Número Historia Clínica : " + obj_T_Genm_Res_Eval_Examen.NUM_HISTORIA_CLINICA);
                    MailBody.Append("<br>");

                    cn.Close();
                    return MailBody;
                }
            }
        }

        public T_GENM_RES_EVAL_EXAMEN prd_detalle_res_eval_examen(int ID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.SP_DETALLE_RES_EVAL_EXM", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_TIPO_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_LOCAL_MEDICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_MOTIVO_EVA_LIC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_TIPO_CLASE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_RESULTADO_EVALUACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = ID_PERSONA_JURIDICA;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                    o_GENM_RES_EVAL_EXAMEN.ID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA;
                    o_GENM_RES_EVAL_EXAMEN.l_MAE_TIPO_DOCUMENTO = new List<T_MAE_TIPO_DOCUMENTO>();
                    o_GENM_RES_EVAL_EXAMEN.l_MAE_LOCAL_MEDICO = new List<T_MAE_LOCAL_MEDICO>();
                    o_GENM_RES_EVAL_EXAMEN.l_MAE_TIPO_MOTIVO_EVA_LIC = new List<T_MAE_TIPO_MOTIVO_EVA_LIC>();
                    o_GENM_RES_EVAL_EXAMEN.l_MAE_TIPO_CLASE = new List<T_MAE_TIPO_CLASE>();
                    o_GENM_RES_EVAL_EXAMEN.l_MAE_RESULTADO_EVALUACION = new List<T_MAE_RESULTADO_EVALUACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TIPO_DOCUMENTO o_MAE_TIPO_DOCUMENTO = new T_MAE_TIPO_DOCUMENTO();
                        o_MAE_TIPO_DOCUMENTO.ID_TIPO_DOCUMENTO = Convert.ToInt32(dr["ID_TIPO_DOCUMENTO"]);
                        o_MAE_TIPO_DOCUMENTO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_RES_EVAL_EXAMEN.l_MAE_TIPO_DOCUMENTO.Add(o_MAE_TIPO_DOCUMENTO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_LOCAL_MEDICO o_MAE_LOCAL_MEDICO = new T_MAE_LOCAL_MEDICO();
                        o_MAE_LOCAL_MEDICO.ID_LOCAL_MEDICO = Convert.ToInt32(dr["ID_LOCAL_MEDICO"]);
                        o_MAE_LOCAL_MEDICO.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_RES_EVAL_EXAMEN.l_MAE_LOCAL_MEDICO.Add(o_MAE_LOCAL_MEDICO);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_MOTIVO_EVA_LIC o_MAE_TIPO_MOTIVO_EVA_LIC = new T_MAE_TIPO_MOTIVO_EVA_LIC();
                        o_MAE_TIPO_MOTIVO_EVA_LIC.ID_TIPO_MOTIVO_EVA_LIC = Convert.ToInt32(dr["ID_TIPO_MOTIVO_EVA_LIC"]);
                        o_MAE_TIPO_MOTIVO_EVA_LIC.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_RES_EVAL_EXAMEN.l_MAE_TIPO_MOTIVO_EVA_LIC.Add(o_MAE_TIPO_MOTIVO_EVA_LIC);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                        o_MAE_TIPO_CLASE.ID_TIPO_CLASE = Convert.ToInt32(dr["ID_TIPO_CLASE"]);
                        o_MAE_TIPO_CLASE.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_RES_EVAL_EXAMEN.l_MAE_TIPO_CLASE.Add(o_MAE_TIPO_CLASE);
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_RESULTADO_EVALUACION o_MAE_RESULTADO_EVALUACION = new T_MAE_RESULTADO_EVALUACION();
                        o_MAE_RESULTADO_EVALUACION.ID_RESULTADO_EVALUACION = Convert.ToInt32(dr["ID_RESULTADO_EVALUACION"]);
                        o_MAE_RESULTADO_EVALUACION.DESCRIPCION = dr["DESCRIPCION"].ToString();

                        o_GENM_RES_EVAL_EXAMEN.l_MAE_RESULTADO_EVALUACION.Add(o_MAE_RESULTADO_EVALUACION);
                    }

                    cn.Close();

                    return o_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        public List<T_GENM_PACIENTE> prd_pacientes_evaluados(T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.SP_PACIENTES_EVALUADOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_PACIENTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("IN_ID_LOCAL_MEDICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("IN_PAC_APELLIDO_PATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_RES_EVAL_EXAMEN.PAC_APELLIDO_PATERNO);
                    cmd.Parameters.Add("IN_PAC_APELLIDO_MATERNO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_RES_EVAL_EXAMEN.PAC_APELLIDO_MATERNO);
                    cmd.Parameters.Add("IN_PAC_NOMBRES", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_RES_EVAL_EXAMEN.PAC_NOMBRES);
                    cmd.Parameters.Add("IN_ID_TIPO_DOCUMENTO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_TIPO_DOCUMENTO;
                    cmd.Parameters.Add("IN_NUMERO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_GENM_RES_EVAL_EXAMEN.XNUMERO_DOCUMENTO);
                    cmd.Parameters.Add("IN_FEC_EVALUACION", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_RES_EVAL_EXAMEN.XFEC_EVALUACION);
                    cmd.Parameters.Add("IN_FEC_VENCIMIENTO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_RES_EVAL_EXAMEN.XFEC_EVALUACION);
                    cmd.Parameters.Add("IN_FEC_REG", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA);
                    cmd.Parameters.Add("IN_ID_TIPO_MOTIVO_EVA_LIC", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_TIPO_MOTIVO_EVA_LIC;
                    cmd.Parameters.Add("IN_ID_TIPO_CLASE", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_TIPO_CLASE;
                    cmd.Parameters.Add("IN_IMC", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.IMC;
                    cmd.Parameters.Add("IN_ID_RESULTADO_EVALUACION", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_RESULTADO_EVALUACION;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PACIENTE> l_GENM_PACIENTE = new List<T_GENM_PACIENTE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PACIENTE o_GENM_PACIENTE = new T_GENM_PACIENTE();
                        o_GENM_PACIENTE.ID_PACIENTE = Convert.ToInt32(dr["ID_PACIENTE"]);
                        o_GENM_PACIENTE.PAC_APELLIDO_PATERNO = dr["PAC_APELLIDO_PATERNO"].ToString();
                        o_GENM_PACIENTE.PAC_APELLIDO_MATERNO = dr["PAC_APELLIDO_MATERNO"].ToString();
                        o_GENM_PACIENTE.PAC_NOMBRES = dr["PAC_NOMBRES"].ToString();
                        o_GENM_PACIENTE.XFECHA_NACIMIENTO = DataUtil.DateToStrDMY(dr["PAC_FEC_NAC"]);
                        o_GENM_PACIENTE.PAC_LUGAR_NAC = dr["PAC_LUGAR_NAC"].ToString();
                        o_GENM_PACIENTE.PAC_NACIONALIDAD = dr["PAC_NACIONALIDAD"].ToString();
                        o_GENM_PACIENTE.DES_TIPO_DOCUMENTO = dr["DESC_TIPO_DOCUMENTO"].ToString();
                        o_GENM_PACIENTE.PAC_NUMERO_DOCUMENTO = dr["PAC_NUMERO_DOCUMENTO"].ToString();
                        o_GENM_PACIENTE.PAC_DIRECCION = dr["PAC_DIRECCION"].ToString();
                        o_GENM_PACIENTE.PAC_TELEFONO = dr["PAC_TELEFONO"].ToString();
                        o_GENM_PACIENTE.PAC_CELULAR = dr["PAC_CELULAR"].ToString();
                        o_GENM_PACIENTE.PAC_GRUPO_SANGUINEO = dr["PAC_GRUPO_SANGUINEO"].ToString();
                        o_GENM_PACIENTE.DESC_COLOR_CABELLO = dr["DESC_COLOR_CABELLO"].ToString();
                        o_GENM_PACIENTE.DESC_TIPO_FISICO = dr["DESC_TIPO_FISICO"].ToString();
                        o_GENM_PACIENTE.DESC_COLOR_OJOS = dr["DESC_COLOR_OJOS"].ToString();
                        o_GENM_PACIENTE.DESC_TIPO_GENERO = dr["DESC_TIPO_GENERO"].ToString();
                        //o_GENM_PACIENTE.XFECHA_CARGA = DataUtil.DateToStrDMY(dr["FEC_REG"]);
                        o_GENM_PACIENTE.TotalVirtual = Convert.ToInt32(cmd.Parameters[17].Value.ToString().Trim());
                        
                        l_GENM_PACIENTE.Add(o_GENM_PACIENTE);
                    }

                    cn.Close();

                    return l_GENM_PACIENTE;
                }
            }
        }

        public List<T_GENM_RES_EVAL_EXAMEN> prd_consulta_evaluacion(T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.SP_CONSULTA_EVALUACION", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_RES_EVAL_EXAMEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_PERSONA_JURIDICA", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("IN_ID_LOCAL_MEDICO", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("IN_FEC_EVALUACION", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_RES_EVAL_EXAMEN.XFEC_EVALUACION);
                    cmd.Parameters.Add("IN_FEC_VENCIMIENTO", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_RES_EVAL_EXAMEN.XFEC_EVALUACION);
                    cmd.Parameters.Add("IN_FEC_REG", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA);
                    cmd.Parameters.Add("IN_ID_TIPO_MOTIVO_EVA_LIC", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_TIPO_MOTIVO_EVA_LIC;
                    cmd.Parameters.Add("IN_ID_TIPO_CLASE", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_TIPO_CLASE;
                    cmd.Parameters.Add("IN_IMC", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.IMC;
                    cmd.Parameters.Add("IN_ID_RESULTADO_EVALUACION", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_RESULTADO_EVALUACION;
                    cmd.Parameters.Add("IN_ID_PACIENTE", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_RES_EVAL_EXAMEN.ID_PACIENTE;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN obj_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        obj_GENM_RES_EVAL_EXAMEN.ID_RES_EVAL_EXAMEN = Convert.ToInt32(dr["ID_RES_EVAL_EXAMEN"]);
                        obj_GENM_RES_EVAL_EXAMEN.NUM_HISTORIA_CLINICA = dr["NUM_HISTORIA_CLINICA"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.XFEC_EVALUACION = DataUtil.DateToStrDMY(dr["FEC_EVALUACION"]);
                        obj_GENM_RES_EVAL_EXAMEN.XFEC_VENCIMIENTO = DataUtil.DateToStrDMY(dr["FEC_VENCIMIENTO"]);
                        obj_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA = DataUtil.DateToStrDMY(dr["FEC_REG"]);
                        obj_GENM_RES_EVAL_EXAMEN.EVAL_NRO_FICHA = dr["EVAL_NRO_FICHA"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.ID_LOCAL_MEDICO = Convert.ToInt32(dr["ID_LOCAL_MEDICO"]);
                        obj_GENM_RES_EVAL_EXAMEN.FLG_EVALUACION = dr["FLG_EVALUACION"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.PAC_TALLA = dr["PAC_TALLA"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.PAC_PESO = dr["PAC_PESO"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.OBS_SANIDAD = dr["OBS_SANIDAD"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.OBS_ALERGIA = dr["OBS_ALERGIA"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.OBS_EVALUACION = dr["OBS_EVALUACION"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.DESC_TIPO_LICENCIA = dr["DESC_TIPO_LICENCIA"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.DESC_RESTRICCION_MEDICA = dr["DESC_RESTRICCION_MEDICA"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.DESC_MEDICO_EVALUADOR = dr["DESC_MEDICO_EVALUADOR"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.DESC_TIPO_CENTRO_MEDICO = dr["DESC_TIPO_CENTRO_MEDICO"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.DESC_RESULTADO_EVALUACION = dr["DESC_RESULTADO_EVALUACION"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.DESC_TIPO_CLASE = dr["DESC_TIPO_CLASE"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.DESC_TIPO_MOTIVO_EVA_LIC = dr["DESC_TIPO_MOTIVO_EVA_LIC"].ToString();
                        obj_GENM_RES_EVAL_EXAMEN.MASA_CORPORAL = CalcularIMC(obj_GENM_RES_EVAL_EXAMEN.PAC_TALLA, obj_GENM_RES_EVAL_EXAMEN.PAC_PESO);

                        l_GENM_RES_EVAL_EXAMEN.Add(obj_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();

                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }

        private double CalcularIMC(string PAC_TALLA, string PAC_PESO) 
        {
            double IMC = 0.00;

            try 
	        {
                double TALLA = Convert.ToDouble(PAC_TALLA);
                double PESO = Convert.ToDouble(PAC_PESO);

                IMC = PESO / (TALLA * TALLA);
	        }
	        catch (Exception)
	        {
	        }

            return IMC;
        }

        public List<T_GENM_RESULTADO_EXAMEN> prd_consulta_examen(int ID_LOCAL_MEDICO, string EVAL_NRO_FICHA, string FLG_EVALUACION)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.SP_CONSULTA_EXAMEN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("OUT_CUR_RESULTADO_EXAMEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("IN_ID_LOCAL_MEDICO", OracleDbType.Int32, ParameterDirection.Input).Value = ID_LOCAL_MEDICO;
                    cmd.Parameters.Add("IN_EVAL_NRO_FICHA", OracleDbType.Varchar2, ParameterDirection.Input).Value = EVAL_NRO_FICHA;
                    cmd.Parameters.Add("IN_FLG_EVALUACION", OracleDbType.Varchar2, ParameterDirection.Input).Value = FLG_EVALUACION;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESULTADO_EXAMEN> l_GENM_RESULTADO_EXAMEN = new List<T_GENM_RESULTADO_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESULTADO_EXAMEN o_GENM_RESULTADO_EXAMEN = new T_GENM_RESULTADO_EXAMEN();
                        o_GENM_RESULTADO_EXAMEN.OBS_EXAMEN = dr["OBS_EXAMEN"].ToString();
                        o_GENM_RESULTADO_EXAMEN.DESC_LOCAL_MEDICO = dr["DESC_LOCAL_MEDICO"].ToString();
                        o_GENM_RESULTADO_EXAMEN.DESC_TIPO_EXAMEN_MEDICO = dr["DESC_TIPO_EXAMEN_MEDICO"].ToString();
                        o_GENM_RESULTADO_EXAMEN.DESC_TIPO_RESULTADO_EXAMEN = dr["DESC_TIPO_RESULTADO_EXAMEN"].ToString();
                        o_GENM_RESULTADO_EXAMEN.DESC_TIPO_CONTROL_MEDICO = dr["DESC_TIPO_CONTROL_MEDICO"].ToString();
                        
                        l_GENM_RESULTADO_EXAMEN.Add(o_GENM_RESULTADO_EXAMEN);
                    }

                    cn.Close();

                    return l_GENM_RESULTADO_EXAMEN;
                }
            }
        }
        public List<T_GENM_RES_EVAL_EXAMEN> prd_sel_apto_pandemia(string objNumeroDoc)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_apto_pandemia", cn))
                {
                    string XNUMERODOC = objNumeroDoc.Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(objNumeroDoc.ToString().Trim(), VariablesWeb.AuthKey);
                    
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Numero_Documento", OracleDbType.Varchar2, ParameterDirection.Input).Value = XNUMERODOC;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new List<T_GENM_RES_EVAL_EXAMEN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();
                        o_T_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = CShrapEncryption.EncryptString(dr["ID_RES_EVAL_EXAMEN"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XID_NRO_EVAL_FICHA = CShrapEncryption.EncryptString(dr["ID_NRO_EVAL_FICHA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_LICENCIA = dr["DES_TIP_LICENCIA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_MOT_EVA_LIC = dr["DES_TIP_MOT_EVA_LIC"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_TIP_CLASE = dr["DES_TIP_CLASE"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XDES_RESUL_EVAL = dr["DES_RESUL_EVAL"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XFECHA_CARGA = dr["FECHA_CARGA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XHORA_CARGA = dr["HORA_CARGA"].ToString().Trim();
                        o_T_GENM_RES_EVAL_EXAMEN.XFECHA_VENCIMIENTO = dr["FEC_VENCIMIENTO"].ToString();
                        l_GENM_RES_EVAL_EXAMEN.Add(o_T_GENM_RES_EVAL_EXAMEN);
                    }

                    cn.Close();
                    return l_GENM_RES_EVAL_EXAMEN;
                }
            }
        }
    }
}
