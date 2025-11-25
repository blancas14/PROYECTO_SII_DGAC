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
    public class T_GENM_EVAL_PRACTICA_ONLINE_DA : BaseConexion
    {
        public T_GENM_EVAL_PRACTICA_ONLINE prd_det_eval_practica_online(T_GENM_EVAL_PRACTICA_ONLINE o_GENM_EVAL_PRACTICA_ONLINE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_det_eval_practica_online", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Evaluacion_Practica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_EVAL_PRACTICA_ONLINE.XID_EVAL_PRACTICA_ONLINE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Eval_Practica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Solicitante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Requisito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_File_Eval_Practica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Concepto_Tupa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    cn.Close();

                    T_GENM_EVAL_PRACTICA_ONLINE o_TGENM_EVAL_PRACTICA_ONLINE = new T_GENM_EVAL_PRACTICA_ONLINE();

                    o_TGENM_EVAL_PRACTICA_ONLINE.OUT_FLG_RESULT = Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim()));
                    o_TGENM_EVAL_PRACTICA_ONLINE.OUT_MESSAGE = cmd.Parameters[2].Value.ToString().Trim();

                    if (o_TGENM_EVAL_PRACTICA_ONLINE.OUT_FLG_RESULT)
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {

                            //DATOS CABECERA DEL PERMISO
                            o_TGENM_EVAL_PRACTICA_ONLINE.ID_EVAL_PRACTICA_ONLINE = Convert.ToInt32(dr["ID_EVAL_PRACTICA_ONLINE"].ToString());
                            o_TGENM_EVAL_PRACTICA_ONLINE.XID_EVAL_PRACTICA_ONLINE = CShrapEncryption.EncryptString(dr["ID_EVAL_PRACTICA_ONLINE"].ToString(), VariablesWeb.AuthKey);
                            o_TGENM_EVAL_PRACTICA_ONLINE.STR_FEC_SOLICITUD = dr["STR_FEC_SOLICITUD"].ToString();
                            o_TGENM_EVAL_PRACTICA_ONLINE.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"].ToString());
                            o_TGENM_EVAL_PRACTICA_ONLINE.OBSERVACION_DESA = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_DESA"].ToString());
                            o_TGENM_EVAL_PRACTICA_ONLINE.DESC_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESC_ESTADO"].ToString());
                            o_TGENM_EVAL_PRACTICA_ONLINE.ID_ESTADO_SOLICITUD_EVAL = Convert.ToInt32(dr["ID_ESTADO_SOLICITUD_EVAL"].ToString());
                            o_TGENM_EVAL_PRACTICA_ONLINE.FLG_PAGO_TUPA = Convert.ToBoolean(Convert.ToInt16(dr["FLG_PAGO_TUPA"].ToString()));

                            //DATOS DEL AMBITO DEL PERMISO
                            T_GENM_CONCEPTO_EVAL_PRACTICA o_T_GENM_CONCEPTO_EVAL_PRACTICA = new T_GENM_CONCEPTO_EVAL_PRACTICA();
                            o_T_GENM_CONCEPTO_EVAL_PRACTICA.XID_TRAMITE_EVAL_PRACTICA = CShrapEncryption.EncryptString(dr["ID_TRAMITE_EVAL_PRACTICA"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_CONCEPTO_EVAL_PRACTICA.ID_TRAMITE_EVAL_PRACTICA = Convert.ToInt32(dr["ID_TRAMITE_EVAL_PRACTICA"].ToString());
                            o_T_GENM_CONCEPTO_EVAL_PRACTICA.DESCRIPCION_TRAMITE = dr["DESC_TRAMITE"].ToString();
                            o_T_GENM_CONCEPTO_EVAL_PRACTICA.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                            o_T_GENM_CONCEPTO_EVAL_PRACTICA.ID_TIPO_LICENCIA = Convert.ToInt32(dr["ID_TIPO_LICENCIA"].ToString());
                            o_T_GENM_CONCEPTO_EVAL_PRACTICA.DESCRIPCION_LICENCIA = dr["DESC_LICENCIA"].ToString();
                            o_TGENM_EVAL_PRACTICA_ONLINE.o_GENM_CONCEPTO_EVAL_PRACTICA = o_T_GENM_CONCEPTO_EVAL_PRACTICA;
                        }


                        foreach (DataRow dr1 in ds.Tables[1].Rows)
                        {
                            //DATOS DEL SOLICITANTE
                            T_GENM_SOLICITANTE_EVALUACION o_GENM_SOLICITANTE_EVALUACION = new T_GENM_SOLICITANTE_EVALUACION();
                            o_GENM_SOLICITANTE_EVALUACION.XID_SOLICITANTE_EVALUACION = CShrapEncryption.EncryptString(dr1["ID_SOLICITANTE_EVALUACION"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_EVALUACION.XID_HPERSONA_JURIDICA = CShrapEncryption.EncryptString(dr1["ID_HPERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_EVALUACION.RAZON_SOCIAL = dr1["RAZON_SOCIAL"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.XID_PAIS = CShrapEncryption.EncryptString(dr1["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_EVALUACION.DESC_PAIS = dr1["DESC_PAIS"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.DIRECCION = dr1["DIRECCION"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.NOMBRE_SOLICITANTE = dr1["NOMBRE_SOLICITANTE"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.APELLIDO_SOLICITANTE = dr1["APELLIDO_SOLICITANTE"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(dr1["ID_TIPO_DOCUMENTO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_EVALUACION.DESC_TDOCUMENTO = dr1["DESC_TDOCUMENTO"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.NUM_DOCUMENTO = dr1["NUM_DOCUMENTO"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.CORREO = dr1["CORREO"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.XID_NACIONALIDAD = CShrapEncryption.EncryptString(dr1["ID_NACIONALIDAD"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_SOLICITANTE_EVALUACION.DESC_NACIONALIDAD = dr1["DESC_NACIONALIDAD"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.NUM_TELEFONO = dr1["NUM_TELEFONO"].ToString();
                            o_GENM_SOLICITANTE_EVALUACION.FLG_PROCEDENCIA = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_PROCEDENCIA"].ToString()));
                            o_GENM_SOLICITANTE_EVALUACION.FLG_PERSONAL = Convert.ToBoolean(Convert.ToInt16(dr1["FLG_PERSONAL"].ToString()));
                            o_GENM_SOLICITANTE_EVALUACION.DIRECCION_SOLI = dr1["DIRECCION_SOLI"].ToString();

                            o_TGENM_EVAL_PRACTICA_ONLINE.o_GENM_SOLICITANTE_EVALUACION = o_GENM_SOLICITANTE_EVALUACION;
                        }

                        List<T_GENM_REQUISITO_EVALUACION> l_GENM_REQUISITO_EVALUACION = new List<T_GENM_REQUISITO_EVALUACION>();
                        foreach (DataRow dr2 in ds.Tables[2].Rows)
                        {
                            T_GENM_REQUISITO_EVALUACION o_GENM_REQUISITO_EVALUACION = new T_GENM_REQUISITO_EVALUACION();
                            o_GENM_REQUISITO_EVALUACION.REQUISITO = dr2["DESC_REQUISITO"].ToString();
                            o_GENM_REQUISITO_EVALUACION.RESULTADO = dr2["RESULTADO"].ToString() == "1" ? "CONFORME" : "POR VALIDAR";
                            o_GENM_REQUISITO_EVALUACION.FLAG_RESULT_TRAMITE = Convert.ToBoolean(Convert.ToInt16(dr2["RESULTADO"].ToString()));
                            l_GENM_REQUISITO_EVALUACION.Add(o_GENM_REQUISITO_EVALUACION);
                        }

                        List<T_GEND_FILE_EVAL_PRACTICA> l_GEND_FILE_EVAL_PRACTICA = new List<T_GEND_FILE_EVAL_PRACTICA>();
                        foreach (DataRow dr3 in ds.Tables[3].Rows)
                        {
                            T_GEND_FILE_EVAL_PRACTICA o_GEND_FILE_PERMISO_AUT = new T_GEND_FILE_EVAL_PRACTICA();
                            o_GEND_FILE_PERMISO_AUT.XID_FILE_EVAL_PRACTICA = CShrapEncryption.EncryptString(dr3["ID_FILE_EVAL_PRACTICA"].ToString(), VariablesWeb.AuthKey);
                            o_GEND_FILE_PERMISO_AUT.NOMBRE_ARCHIVO = dr3["NOMBRE_ARCHIVO"].ToString();
                            o_GEND_FILE_PERMISO_AUT.DESC_FILE = dr3["DESC_FILE"].ToString();
                            l_GEND_FILE_EVAL_PRACTICA.Add(o_GEND_FILE_PERMISO_AUT);
                        }

                        T_GENM_CONCEPTO_TUPA o_GENM_CONCEPTO_TUPA = null;

                        foreach (DataRow dr4 in ds.Tables[4].Rows)
                        {
                            o_GENM_CONCEPTO_TUPA = new T_GENM_CONCEPTO_TUPA();
                            o_GENM_CONCEPTO_TUPA.ID_CONCEPTO_TUPA = Convert.ToInt32(dr4["ID_CONCEPTO_TUPA"].ToString());
                            o_GENM_CONCEPTO_TUPA.DESCRIPCION = dr4["DESCRIPCION"].ToString();
                            o_GENM_CONCEPTO_TUPA.CODIGO_TUPA = dr4["CODIGO_TUPA"].ToString();
                            o_GENM_CONCEPTO_TUPA.CODIGO_TRIBUTO = dr4["CODIGO_TRIBUTO"].ToString();
                            o_GENM_CONCEPTO_TUPA.UIT = Convert.ToDecimal(dr4["UIT"].ToString());
                        }

                        o_TGENM_EVAL_PRACTICA_ONLINE.l_GENM_REQUISITO_EVALUACION = l_GENM_REQUISITO_EVALUACION;
                        o_TGENM_EVAL_PRACTICA_ONLINE.l_GEND_FILE_EVAL_PRACTICA = l_GEND_FILE_EVAL_PRACTICA;
                        o_TGENM_EVAL_PRACTICA_ONLINE.o_GENM_CONCEPTO_TUPA = o_GENM_CONCEPTO_TUPA;

                    }
                    else
                    {
                        o_TGENM_EVAL_PRACTICA_ONLINE = null;
                    }

                    return o_TGENM_EVAL_PRACTICA_ONLINE;
                }
            }
        }

        public Dictionary<string, object> prd_update_est_solicitud(T_GENM_EVAL_PRACTICA_ONLINE o_EVAL_PRACTICA_ONLINE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_update_est_solicitud", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Eval_Practica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_EVAL_PRACTICA_ONLINE.XID_EVAL_PRACTICA_ONLINE.Trim(),VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Solicitud", OracleDbType.Int32, ParameterDirection.Input).Value = o_EVAL_PRACTICA_ONLINE.ID_ESTADO_SOLICITUD_EVAL;
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_EVAL_PRACTICA_ONLINE.OBSERVACION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_EVAL_PRACTICA_ONLINE.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_EVAL_PRACTICA_ONLINE.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 100).Direction = ParameterDirection.Output;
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

        public T_GENM_EVAL_PRACTICA_ONLINE prd_RptConstanciaEvaluacion(T_GENM_EVAL_PRACTICA_ONLINE o_GENM_EVAL_PRACTICA_ONLINE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_RptConstanciaEvaluacion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Eval_Practica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_EVAL_PRACTICA_ONLINE.XID_EVAL_PRACTICA_ONLINE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Contancia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    

                    T_GENM_EVAL_PRACTICA_ONLINE o_TGENM_EVAL_PRACTICA_ONLINE = new T_GENM_EVAL_PRACTICA_ONLINE();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_TGENM_EVAL_PRACTICA_ONLINE.XID_EVAL_PRACTICA_ONLINE = CShrapEncryption.EncryptString(dr["ID_EVAL_PRACTICA_ONLINE"].ToString().Trim(), VariablesWeb.AuthKey); 

                        T_GENM_CONCEPTO_EVAL_PRACTICA o_T_GENM_CONCEPTO_EVAL_PRACTICA = new T_GENM_CONCEPTO_EVAL_PRACTICA();                                                
                        o_T_GENM_CONCEPTO_EVAL_PRACTICA.DESCRIPCION_TRAMITE = dr["DESC_AMBITO"].ToString();
                        o_T_GENM_CONCEPTO_EVAL_PRACTICA.DESCRIPCION_LICENCIA = dr["DESC_AUTORIZACION"].ToString();
                        o_TGENM_EVAL_PRACTICA_ONLINE.o_GENM_CONCEPTO_EVAL_PRACTICA = o_T_GENM_CONCEPTO_EVAL_PRACTICA;

                        T_GENM_SOLICITANTE_EVALUACION o_T_GENM_SOLICITANTE_EVALUACION = new T_GENM_SOLICITANTE_EVALUACION();
                        o_T_GENM_SOLICITANTE_EVALUACION.NOMBRE_SOLICITANTE = dr["NOMBRE_REPRESENTANTE"].ToString();
                        o_T_GENM_SOLICITANTE_EVALUACION.NUM_DOCUMENTO = dr["STR_DOCUMENTO"].ToString();
                        o_T_GENM_SOLICITANTE_EVALUACION.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_GENM_SOLICITANTE_EVALUACION.RUC = dr["RUC"].ToString();
                        o_T_GENM_SOLICITANTE_EVALUACION.FLG_RUC = Convert.ToBoolean(Convert.ToInt16(dr["FLG_RUC"].ToString()));
                        o_TGENM_EVAL_PRACTICA_ONLINE.o_GENM_SOLICITANTE_EVALUACION = o_T_GENM_SOLICITANTE_EVALUACION;

                        T_GEND_CONCEPTO_PAGO_TUPA o_T_GEND_CONCEPTO_PAGO_TUPA = new T_GEND_CONCEPTO_PAGO_TUPA();
                        o_T_GEND_CONCEPTO_PAGO_TUPA.XFECHA_PAGO = dr["STR_FEC_PAGO"].ToString();
                        o_T_GEND_CONCEPTO_PAGO_TUPA.STR_MONTO_PAGO = dr["STR_MONTO_PAGO"].ToString();
                        o_T_GEND_CONCEPTO_PAGO_TUPA.DESCRIPCION_PAGO = dr["DESCRIPCION_PAGO"].ToString();
                        o_T_GEND_CONCEPTO_PAGO_TUPA.STR_EXPEDIENTE_TUPA = dr["STR_EXPEDIENTE_TUPA"].ToString();
                        o_T_GEND_CONCEPTO_PAGO_TUPA.XFECHA_TRAMITE = dr["FEC_TRAMITE"].ToString();
                        o_TGENM_EVAL_PRACTICA_ONLINE.o_GEND_CONCEPTO_PAGO_TUPA = o_T_GEND_CONCEPTO_PAGO_TUPA;
                    }

                    cn.Close();
                    return o_TGENM_EVAL_PRACTICA_ONLINE;
                }
            }
        }

    }
}
