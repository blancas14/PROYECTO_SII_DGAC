using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PV_EMISION_PERMIS_VUELO_DA : BaseConexion
    {
        public Dictionary<string, object> Prd_Insert_Emision_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_INSERT_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_PV_EMISION_PERMIS_VUELO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CORRELATIVO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey) );
                    cmd.Parameters.Add("In_Cont_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_EMISION_PERMIS_VUELO_PV.XCONT_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Permiso_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_INICIO);
                    cmd.Parameters.Add("In_Fec_Permiso_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_FIN);
                    cmd.Parameters.Add("In_Tipo_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.TIPO_CODIGO);
                    cmd.Parameters.Add("In_Anio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.ANO);      
                    cmd.Parameters.Add("In_Observacion_Emision", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.OBSERVACION_EMISION).ToUpper();
                    cmd.Parameters.Add("In_Correo_Para", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA);
                    cmd.Parameters.Add("In_Correo_CC", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC);
                    cmd.Parameters.Add("In_Comentario_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.COMENTARIOS_ADICIONALES_CORREO).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_EMISION_PERMIS_VUELO_PV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_EMISION_PERMIS_VUELO_PV.FEC_REG);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("ID_PV_EMISION_PERMISO_VUELO", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("CORRELATIVO", cmd.Parameters[3].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Insert_Actualizacion_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_INSERT_ACTUALIZACION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_PV_EMISION_PERMIS_VUELO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CORRELATIVO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Cont_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_GENM_EMISION_PERMIS_VUELO_PV.XCONT_SOLICITUD_PERMISO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Permiso_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_INICIO);
                    cmd.Parameters.Add("In_Fec_Permiso_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_FIN);
                    cmd.Parameters.Add("In_Tipo_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.TIPO_CODIGO);
                    cmd.Parameters.Add("In_Correlativo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO);
                    cmd.Parameters.Add("In_Observacion_Emision", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.OBSERVACION_EMISION);
                    cmd.Parameters.Add("In_Correo_Para", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA);
                    cmd.Parameters.Add("In_Correo_CC", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC);
                    cmd.Parameters.Add("In_Comentario_Correo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullString(o_GENM_EMISION_PERMIS_VUELO_PV.COMENTARIOS_ADICIONALES_CORREO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_GENM_EMISION_PERMIS_VUELO_PV.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(o_GENM_EMISION_PERMIS_VUELO_PV.FEC_REG);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("ID_PV_EMISION_PERMISO_VUELO", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("CORRELATIVO", cmd.Parameters[3].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GENM_PV_EMISION_PERMIS_VUELO Prd_Obtener_Emision_PVI(T_GENM_PV_EMISION_PERMIS_VUELO obj_GENM_EMISION_PERMIS_VUELO_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_GET_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Pv_Emision_Permis_Vuelo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(obj_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_EmisionPermisVueloPv", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_EMISION_PERMIS_VUELO_PV = new T_GENM_PV_EMISION_PERMIS_VUELO();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_GENM_EMISION_PERMIS_VUELO_PV.OUT_FLG_RESULT = cmd.Parameters[0].Value.ToString().Trim();
                    o_GENM_EMISION_PERMIS_VUELO_PV.OUT_MESSAGE = cmd.Parameters[1].Value.ToString().Trim();

                    if (o_GENM_EMISION_PERMIS_VUELO_PV.OUT_FLG_RESULT == "1")
                    {
                        foreach (DataRow dr in ds.Tables[0].Rows)
                        {
                            o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_EMISION_PERMIS_VUELO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                            o_GENM_EMISION_PERMIS_VUELO_PV.TIPO_CODIGO = dr["TIPO_CODIGO"].ToString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO = dr["CORRELATIVO"].ToString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_EMISION = DataUtil.ObjectToDateTime(dr["FECHA_EMISION"]).ToShortDateString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_INICIO"]).ToShortDateString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.FECHA_PERMISO_FIN = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_FIN"]).ToShortDateString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.OBSERVACION_EMISION = dr["OBSERVACION_EMISION"].ToString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION = DataUtil.ObjectStringToBoolean(dr["FLG_ACTUALIZACION"].ToString());
                            o_GENM_EMISION_PERMIS_VUELO_PV.NUM_ACTUALIZACION = DataUtil.ObjectToInt32(dr["NUM_ACTUALIZACION"].ToString());
                            o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_PARA = dr["CORREO_PARA"].ToString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.CORREO_CC = dr["CORREO_CC"].ToString();
                            o_GENM_EMISION_PERMIS_VUELO_PV.COMENTARIOS_ADICIONALES_CORREO = dr["COMENTARIO_CORREO"].ToString();
                        }

                        cn.Close();

                        return o_GENM_EMISION_PERMIS_VUELO_PV;
                    }
                    else
                    {
                        cn.Close();
                        return o_GENM_EMISION_PERMIS_VUELO_PV;
                    }
                }
            }
        }

        public Dictionary<string, object> Prd_Remove_Emision_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_T_GENM_EMISION_PERMIS_VUELO_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_REMOVE_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Emision_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Correlativo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_GENM_EMISION_PERMIS_VUELO_PV.CORRELATIVO;
                    cmd.Parameters.Add("In_Actualizacion", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.BoolToString(o_T_GENM_EMISION_PERMIS_VUELO_PV.FLG_ACTUALIZACION);                  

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

        public Dictionary<string, object> Prd_Remove_Solicitud_Y_Permiso_Admin_PV(string ID_PV_SOLICITUD_PERMISO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_REMOVE_SOL_Y_PV_ADMIN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Solicitud_Permiso", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(ID_PV_SOLICITUD_PERMISO);
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public Dictionary<string, object> Prd_Remove_Solo_Emision_PV(T_GENM_PV_EMISION_PERMIS_VUELO o_T_GENM_EMISION_PERMIS_VUELO_PV)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_PERMISO_VUELO.PRD_REMOVE_SOLO_EMISION_PV", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Emision_Permiso_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_GENM_EMISION_PERMIS_VUELO_PV.XID_PV_EMISION_PERMIS_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[1].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[2].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public List<BETramitePVN> PRD_LISTA_BANDEJA_TRAMITE_PVI(string FECHA_TRAMITE, /*string TIPO_AUTORIZACION, string NRO_TRAMITE, string RAZON_SOCIAL, string SOLICITANTE, string OPERADOR, */int page = 0, int pageSize = 10, int TipoAmbito = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PERMISO_VUELO_AUT.PRD_LISTA_BANDEJA_TRAMITE_PVI", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Bandeja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_FechaTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(FECHA_TRAMITE);
                    //cmd.Parameters.Add("In_TipoAutorizacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NullString(TIPO_AUTORIZACION).Length == 0 ? 0 : DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(TIPO_AUTORIZACION, VariablesWeb.AuthKey));
                    //cmd.Parameters.Add("In_NroTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(NRO_TRAMITE);
                    //cmd.Parameters.Add("In_Razon_Social", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(RAZON_SOCIAL);
                    //cmd.Parameters.Add("In_Solicitante", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(SOLICITANTE);
                    //cmd.Parameters.Add("In_Operador", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(OPERADOR);
                    cmd.Parameters.Add("In_Id_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(TipoAmbito);
                    cmd.Parameters.Add("In_Id_Usuario", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = pageSize;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<BETramitePVN> l_BETramitePVN = new List<BETramitePVN>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        BETramitePVN o_BETramitePVN = new BETramitePVN();
                        o_BETramitePVN.XID_PV_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SOLICITUD_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.XCONT_SOLICITUD_PERMISO = CShrapEncryption.EncryptString(dr["CONT_SOL_PERMIS_INTERNACI"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.STR_FEC_TRAMITE = dr["FECHA_SOLICITUD"].ToString();
                        o_BETramitePVN.STR_EXPEDIENTE_TUPA = dr["EXPEDIENTE_TUPA"].ToString();
                        o_BETramitePVN.DESC_AMBITO = dr["DESC_AMBITO"].ToString();
                        o_BETramitePVN.DESC_AUTORIZACION = dr["DESC_AUTORIZACION"].ToString();
                        o_BETramitePVN.DESC_ACTIVIDAD = dr["MOTIVO_VUELO"].ToString().Trim().Replace(":", "").Replace(",", ", ");
                        o_BETramitePVN.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        o_BETramitePVN.TotalVirtual = Convert.ToInt32(cmd.Parameters[1].Value.ToString().Trim());

                        o_BETramitePVN.FLG_DERIVADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_DERIVADO"].ToString().Trim()));

                        o_BETramitePVN.PASO_PERMISO = Convert.ToInt32(dr["PASO_PERMISO"].ToString().Trim());
                        o_BETramitePVN.XID_PV_SITUACION_PERMISO = CShrapEncryption.EncryptString(dr["ID_PV_SITUACION_PERMISO"].ToString(), VariablesWeb.AuthKey);
                        o_BETramitePVN.DESC_SITUACION_ESP = dr["DESC_SITUACION_ESP"].ToString().Trim();
                        o_BETramitePVN.DESC_SITUACION_ENG = dr["DESC_SITUACION_ENG"].ToString().Trim();
                        o_BETramitePVN.COLOR = dr["COLOR"].ToString().Trim();

                        o_BETramitePVN.FULL_NAME_SOLICITANTE = DataUtil.NullStringUpper(dr["SOLICITANTE"]);
                        o_BETramitePVN.RAZON_SOCIAL_OPERADOR = DataUtil.NullStringUpper(dr["OPERADOR"]);

                        l_BETramitePVN.Add(o_BETramitePVN);
                    }

                    return l_BETramitePVN;
                }
            }
        }

        public T_GENM_PV_EMISION_PERMIS_VUELO Prd_Get_Datos(int Id_Pv_Emision_Permis_Vuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_GET_DATOS", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Pv_Emision_Permis_Vuelo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(Id_Pv_Emision_Permis_Vuelo);
                    cmd.Parameters.Add("Out_Cur_Usuario_Siidgac", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Pais", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Anio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Permiso_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Info_Vuelo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aeronave", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tripulante", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    T_GENM_PV_EMISION_PERMIS_VUELO o_GENM_PV_EMISION_PERMIS_VUELO = new T_GENM_PV_EMISION_PERMIS_VUELO();
                    List<T_GEND_PV_INFORMACION_VUELO> l_GEND_PV_INFORMACION_VUELO = new List<T_GEND_PV_INFORMACION_VUELO>();
                    List<T_GEND_PV_AERONAVE> l_GEND_PV_AERONAVE = new List<T_GEND_PV_AERONAVE>();
                    List<T_GEND_PV_TRIPULANTE> l_GEND_PV_TRIPULANTE = new List<T_GEND_PV_TRIPULANTE>();

                    List<T_GENM_USUARIO> l_GENM_USUARIO = new List<T_GENM_USUARIO>();
                    List<T_GENM_PAIS> l_GENM_PAIS = new List<T_GENM_PAIS>();
                    List<T_MAE_ANO> l_MAE_ANO = new List<T_MAE_ANO>();


                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_GENM_USUARIO = new T_GENM_USUARIO();
                        o_GENM_USUARIO.XUSUARIO = CShrapEncryption.EncryptString(dr["ID_PV_USUARIO_PREVALID"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_USUARIO.LOGIN = dr["LOGIN"].ToString();
                        l_GENM_USUARIO.Add(o_GENM_USUARIO);
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PAIS o_GENM_PAIS = new T_GENM_PAIS();
                        o_GENM_PAIS.XPAIS = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PAIS.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_GENM_PAIS.Add(o_GENM_PAIS);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ANO o_MAE_ANO = new T_MAE_ANO();
                        o_MAE_ANO.XANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString(), VariablesWeb.AuthKey);
                        o_MAE_ANO.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        o_MAE_ANO.DESCRIPCION = dr["DESCRIPCION"].ToString();
                        l_MAE_ANO.Add(o_MAE_ANO);
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        o_GENM_PV_EMISION_PERMIS_VUELO.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_EMISION_PERMIS_VUELO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_EMISION_PERMIS_VUELO.TIPO_CODIGO = dr["TIPO_CODIGO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.NUMERACION = dr["NUMERACION"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PV_USUARIO_PREVALID = CShrapEncryption.EncryptString(dr["ID_PV_USUARIO_PREVALID"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL = dr["DO_NOMBRE_RAZON_SOCIAL"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PAIS = CShrapEncryption.EncryptString(dr["DO_ID_PAIS"].ToString(), VariablesWeb.AuthKey);
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.DOMICILIO = dr["DO_DOMICILIO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.TELEFONO = dr["DO_TELEFONO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.EMAIL = dr["DO_EMAIL"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.NOMBRE_RAZON_SOCIAL = dr["DS_NOMBRE_RAZON_SOCIAL"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.FBO = dr["DS_FBO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.CARGO = dr["DS_CARGO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.TELEFONO = dr["DS_TELEFONO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.EMAIL = dr["DS_EMAIL"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.NOMBRE_RAZON_SOCIAL = dr["DF_NOMBRE_RAZON_SOCIAL"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.DOMICILIO = dr["DF_DOMICILIO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.TELEFONO = dr["DF_TELEFONO"].ToString();
                        o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.EMAIL = dr["DF_EMAIL"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GEND_PV_INFORMACION_VUELO o_GEND_PV_INFORMACION_VUELO = new T_GEND_PV_INFORMACION_VUELO();
                        o_GEND_PV_INFORMACION_VUELO.ORIGEN = dr["ORIGEN"].ToString();
                        o_GEND_PV_INFORMACION_VUELO.DESTINO = dr["DESTINO"].ToString();
                        o_GEND_PV_INFORMACION_VUELO.RUTA_PLANIFICADA = dr["RUTA_PLANIFICADA"].ToString();
                        o_GEND_PV_INFORMACION_VUELO.FECHA_ENTRADA = dr["FECHA_ENTRADA"].ToString();
                        o_GEND_PV_INFORMACION_VUELO.FECHA_SALIDA = dr["FECHA_SALIDA"].ToString();
                        l_GEND_PV_INFORMACION_VUELO.Add(o_GEND_PV_INFORMACION_VUELO);
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GEND_PV_AERONAVE o_GEND_PV_AERONAVE = new T_GEND_PV_AERONAVE();
                        o_GEND_PV_AERONAVE.ID_FABRICANTE_PA = DataUtil.ObjectToInt32(dr["ID_FABRICANTE_PA"]);
                        o_GEND_PV_AERONAVE.XID_FABRICANTE_PA = CShrapEncryption.EncryptString(dr["ID_FABRICANTE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_AERONAVE.FABRICANTE = dr["FABRICANTE"].ToString();
                        o_GEND_PV_AERONAVE.ID_MODELO_TIPO_AERONAVE_PA = DataUtil.ObjectToInt32(dr["ID_MODELO_TIPO_AERONAVE_PA"]);
                        o_GEND_PV_AERONAVE.XID_MODELO_TIPO_AERONAVE_PA = CShrapEncryption.EncryptString(dr["ID_MODELO_TIPO_AERONAVE_PA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_AERONAVE.TIPO_AERONAVE = dr["TIPO_AERONAVE"].ToString();
                        o_GEND_PV_AERONAVE.MATRICULA = dr["MATRICULA"].ToString();
                        o_GEND_PV_AERONAVE.PESO_BASICO_VACIO = dr["PESO_BASICO_VACIO"].ToString();
                        o_GEND_PV_AERONAVE.CALLSIGN = dr["CALLSIGN"].ToString();
                        o_GEND_PV_AERONAVE.NUMERO_VUELO = dr["NUMERO_VUELO"].ToString();
                        l_GEND_PV_AERONAVE.Add(o_GEND_PV_AERONAVE);
                    }
                    
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GEND_PV_TRIPULANTE o_GEND_PV_TRIPULANTE = new T_GEND_PV_TRIPULANTE();
                        o_GEND_PV_TRIPULANTE.ID_PAIS_EMISION = DataUtil.ObjectToInt32(dr["ID_PAIS_EMISION"]);
                        o_GEND_PV_TRIPULANTE.XID_PAIS_EMISION = CShrapEncryption.EncryptString(dr["ID_PAIS_EMISION"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_TRIPULANTE.PAIS_EMISION = dr["PAIS_EMISION"].ToString();
                        o_GEND_PV_TRIPULANTE.ID_TIPO_LICENCIA = DataUtil.ObjectToInt32(dr["ID_TIPO_LICENCIA"]);
                        o_GEND_PV_TRIPULANTE.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(dr["ID_TIPO_LICENCIA"].ToString(), VariablesWeb.AuthKey);
                        o_GEND_PV_TRIPULANTE.TIPO_LICENCIA = dr["TIPO_LICENCIA"].ToString();
                        o_GEND_PV_TRIPULANTE.NUMERO_LICENCIA = dr["NUMERO_LICENCIA"].ToString();
                        o_GEND_PV_TRIPULANTE.NOMBRE_COMPLETO = dr["NOMBRE_COMPLETO"].ToString();
                        o_GEND_PV_TRIPULANTE.NOMBRE = dr["NOMBRE"].ToString();
                        o_GEND_PV_TRIPULANTE.APELLIDO_PATERNO = dr["APELLIDO_PATERNO"].ToString();
                        o_GEND_PV_TRIPULANTE.APELLIDO_MATERNO = dr["APELLIDO_MATERNO"].ToString();
                        l_GEND_PV_TRIPULANTE.Add(o_GEND_PV_TRIPULANTE);
                    }

                    cn.Close();

                    o_GENM_PV_EMISION_PERMIS_VUELO.L_MAE_ANO = l_MAE_ANO;
                    o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_INFORMACION_VUELO = l_GEND_PV_INFORMACION_VUELO;
                    o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_AERONAVE = l_GEND_PV_AERONAVE;
                    o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_TRIPULANTE = l_GEND_PV_TRIPULANTE;
                    o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.L_GENM_PV_USUARIO_PREVALID = l_GENM_USUARIO;
                    o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.L_GENM_PAIS = l_GENM_PAIS;
                    o_GENM_PV_EMISION_PERMIS_VUELO.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_TRIPULANTE.L_GENM_PAIS_EMISION = l_GENM_PAIS;

                    return o_GENM_PV_EMISION_PERMIS_VUELO;
                }
            }
        }

        public Dictionary<string, object> Prd_Insertar_Emision_Permiso_Admin(T_GENM_PV_EMISION_PERMIS_VUELO oPvEmisionPermisoVuelo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_INSERT_PERMISO_VUELO_ADMIN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("OUT_FLG_RESULT", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_MESSAGE", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_ID_PV_SOLICITUD_PERMISO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CONT_SOLICITUD_PERMISO", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Actualizacion", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(oPvEmisionPermisoVuelo.FLG_ACTUALIZACION).ToString();
                    cmd.Parameters.Add("In_Tipo_Codigo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.TIPO_CODIGO.ToUpper());
                    cmd.Parameters.Add("In_Numeracion", OracleDbType.Varchar2, ParameterDirection.Input).Value = (oPvEmisionPermisoVuelo.FLG_ACTUALIZACION) ? oPvEmisionPermisoVuelo.NUMERACION : (oPvEmisionPermisoVuelo.NUMERACION != null) ? DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.NUMERACION) : null;
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oPvEmisionPermisoVuelo.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fecha_Permiso_Inicio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_INICIO);
                    cmd.Parameters.Add("In_Fecha_Permiso_Fin", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.FECHA_PERMISO_FIN);
                    cmd.Parameters.Add("In_Cant_Dias_Operacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.CANT_DIAS_OPERACION);
                    cmd.Parameters.Add("In_Id_Pv_Tipo_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.XID_PV_TIPO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Permiso_Ambito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.XID_PV_PERMISO_AMBITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Pv_Mot_Vue_X_Per_Amb", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.XID_PV_MOT_VUE_X_PER_AMB, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Dat_Ope_Nombre_Razon", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.NOMBRE_RAZON_SOCIAL).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Id_Pais", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PAIS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Dat_Ope_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.DOMICILIO).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.TELEFONO).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Email", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.EMAIL).ToUpper();
                    cmd.Parameters.Add("In_Dat_Ope_Id_Usuario_Siidgac", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_OPERADOR.XID_PV_USUARIO_PREVALID, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Dat_Sol_Nombre_Razon", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.NOMBRE_RAZON_SOCIAL).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Fbo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.FBO != null ? oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.FBO.ToUpper() : "");
                    cmd.Parameters.Add("In_Dat_Sol_Cargo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.CARGO).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.TELEFONO).ToUpper();
                    cmd.Parameters.Add("In_Dat_Sol_Email", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_SOLICITANTE.EMAIL).ToUpper();
                    cmd.Parameters.Add("In_Fac_Nombre_Razon", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.NOMBRE_RAZON_SOCIAL).ToUpper();
                    cmd.Parameters.Add("In_Fac_Domicilio", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.DOMICILIO).ToUpper();
                    cmd.Parameters.Add("In_Fac_Telefono", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.TELEFONO).ToUpper();
                    cmd.Parameters.Add("In_Fac_Email", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.O_GEND_PV_DATOS_FACTURACION.EMAIL).ToUpper();
                    cmd.Parameters.Add("In_Xml_Info_Vuelo", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_INFORMACION_VUELO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Aeronave", OracleDbType.XmlType, ParameterDirection.Input).Value = DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_AERONAVE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Xml_Tripulante", OracleDbType.XmlType, ParameterDirection.Input).Value = (oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_TRIPULANTE.Count != 0) ? DataUtil.ObjectToXElement(CShrapEncryption.DecryptEnumerable(oPvEmisionPermisoVuelo.O_GENM_PV_SOLICITUD_PERMISO.L_GEND_PV_TRIPULANTE, VariablesWeb.AuthKey)) : null;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = oPvEmisionPermisoVuelo.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DataUtil.ObjectToDateTimeNull(oPvEmisionPermisoVuelo.FEC_REG);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();
                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[0].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[1].Value.ToString().Trim());
                    result.Add("OUT_ID_PV_SOLICITUD_PERMISO", cmd.Parameters[2].Value.ToString().Trim());
                    result.Add("OUT_CONT_SOLICITUD_PERMISO", cmd.Parameters[3].Value.ToString().Trim());
                    return result;
                }
            }
        }

        public List<T_GENM_PV_EMISION_PERMIS_VUELO> Prd_Pag_Emision_Permiso_Admin(string In_Correlativo, string In_Operador_Nombre_Razon, int page = 1, int pageSize = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PV_EMISION_ADMIN.PRD_PAG_PERMISO_VUELO_ADMIN", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Correlativo", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Correlativo).ToUpper();
                    cmd.Parameters.Add("In_Operador_Nombre_Razon", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(In_Operador_Nombre_Razon).ToUpper();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = page;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = pageSize;              

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    List<T_GENM_PV_EMISION_PERMIS_VUELO> l_Permiso_Vuelo = new List<T_GENM_PV_EMISION_PERMIS_VUELO>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string num_act = (DataUtil.ObjectToStringTryParse(dr["NUM_ACTUALIZACION"]) == "0") ? "" : "." +DataUtil.ObjectToStringTryParse(dr["NUM_ACTUALIZACION"]);
                        T_GENM_PV_EMISION_PERMIS_VUELO o_Permiso_Vuelo = new T_GENM_PV_EMISION_PERMIS_VUELO();
                        o_Permiso_Vuelo.XID_PV_EMISION_PERMIS_VUELO = CShrapEncryption.EncryptString(dr["ID_PV_EMISION_PERMIS_VUELO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Permiso_Vuelo.CORRELATIVO = DataUtil.ObjectToStringTryParse(dr["CORRELATIVO"]) + num_act;
                        o_Permiso_Vuelo.NOMBRE_RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["NOMBRE_RAZON_SOCIAL"]);
                        o_Permiso_Vuelo.FECHA_EMISION = DataUtil.ObjectToDateTime(dr["FECHA_EMISION"]).ToShortDateString();
                        o_Permiso_Vuelo.FECHA_PERMISO_INICIO = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_INICIO"]).ToShortDateString();
                        o_Permiso_Vuelo.FECHA_PERMISO_FIN = DataUtil.ObjectToDateTime(dr["FECHA_PERMISO_FIN"]).ToShortDateString();
                        o_Permiso_Vuelo.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        l_Permiso_Vuelo.Add(o_Permiso_Vuelo);
                    }

                    cn.Close();
                    return l_Permiso_Vuelo;
                }
            }
        }
    }
}
