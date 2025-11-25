using AccesoDatos.Base;
using Entidades;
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
    public class T_GENM_RESPUESTA_REUNION_DA : BaseConexion
    {
        public Dictionary<string, object> prd_inserta_Atencion(T_GENM_RESPUESTA_REUNION objRespuesta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_inserta_Atencion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_DesignacionReunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32( CShrapEncryption.DecryptString(objRespuesta.XID_DESIGNACION_REUNION,VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TipoDocTramite", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NumDocTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(objRespuesta.NUM_DOC_TRAMITE).ToString();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = objRespuesta.FEC_OFICIO;
                    cmd.Parameters.Add("In_ResumenRespuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = objRespuesta.RESUMEN_RESPUESTA == null ? "" : objRespuesta.RESUMEN_RESPUESTA.ToString().ToUpper();

                    cmd.Parameters.Add("In_Id_Estado_Respuesta", OracleDbType.Int32, ParameterDirection.Input).Value = objRespuesta.XID_ESTADO_RESPUESTA_REUNION.Trim().Length==0?"0": CShrapEncryption.DecryptString(objRespuesta.XID_ESTADO_RESPUESTA_REUNION,VariablesWeb.AuthKey);
                    
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objRespuesta.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objRespuesta.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objRespuesta.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objRespuesta.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objRespuesta.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[12].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[13].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_Id_Cert_Reu_Insp(T_GENM_RESPUESTA_REUNION objRespuesta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_Id_Cert_Reu_Insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Designacion_Reunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_DESIGNACION_REUNION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Id_Certif_Reuniones", OracleDbType.Int32, ParameterDirection.Output); 
                    cmd.Parameters.Add("Out_Id_Inspector", OracleDbType.Int32, ParameterDirection.Output);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("XID_Certif_Reuniones", CShrapEncryption.EncryptString(cmd.Parameters[1].Value.ToString().Trim(), VariablesWeb.AuthKey));
                    result.Add("XID_Inspector", CShrapEncryption.EncryptString(cmd.Parameters[2].Value.ToString().Trim(), VariablesWeb.AuthKey));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_actualiza_Atencion(T_GENM_RESPUESTA_REUNION objRespuesta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_actualiza_Atencion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_RespuestaReunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_RESPUESTA_REUNION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_DesignacionReunion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_DESIGNACION_REUNION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_TipoDocTramite", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_NumDocTramite", OracleDbType.Varchar2, ParameterDirection.Input).Value = Convert.ToInt16(objRespuesta.NUM_DOC_TRAMITE).ToString();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Fec_Oficio", OracleDbType.Date, ParameterDirection.Input).Value = objRespuesta.FEC_OFICIO;
                    cmd.Parameters.Add("In_ResumenRespuesta", OracleDbType.Varchar2, ParameterDirection.Input).Value = objRespuesta.RESUMEN_RESPUESTA == null ? "" : objRespuesta.RESUMEN_RESPUESTA.ToString().ToUpper();

                    cmd.Parameters.Add("In_Id_Estado_Respuesta", OracleDbType.Int32, ParameterDirection.Input).Value = objRespuesta.XID_ESTADO_RESPUESTA_REUNION.Trim().Length == 0 ? "0" : CShrapEncryption.DecryptString(objRespuesta.XID_ESTADO_RESPUESTA_REUNION, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(objRespuesta.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = objRespuesta.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = objRespuesta.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = objRespuesta.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = objRespuesta.FEC_ACT;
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

        public T_GENM_RESPUESTA_REUNION prd_det_atencion(string xid_designacion_reunion, string xid_proceso_certificacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.prd_SelectAtencion", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Designacion_Reunion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_designacion_reunion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_ProcesoCertificacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_proceso_certificacion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_atencion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESPUESTA_REUNION obj_TGENM_RESPUESTA_REUNION = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_TGENM_RESPUESTA_REUNION = new T_GENM_RESPUESTA_REUNION();
                        obj_TGENM_RESPUESTA_REUNION.ID_RESPUESTA_REUNION = Convert.ToInt32(dr["ID_RESPUESTA_REUNION"].ToString());
                        obj_TGENM_RESPUESTA_REUNION.XID_RESPUESTA_REUNION = CShrapEncryption.EncryptString(dr["ID_RESPUESTA_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_RESPUESTA_REUNION.XID_DESIGNACION_REUNION = CShrapEncryption.EncryptString(dr["ID_DESIGNACION_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_RESPUESTA_REUNION.XID_TIPO_DOC_TRAMITE = CShrapEncryption.EncryptString(dr["ID_TIPO_DOC_TRAMITE"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_RESPUESTA_REUNION.NUM_DOC_TRAMITE = dr["NUM_DOC_TRAMITE"].ToString().Trim();
                        obj_TGENM_RESPUESTA_REUNION.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_TGENM_RESPUESTA_REUNION.FEC_OFICIO = Convert.ToDateTime(dr["FEC_OFICIO"].ToString().Trim());
                        obj_TGENM_RESPUESTA_REUNION.RESUMEN_RESPUESTA = dr["RESUMEN_RESPUESTA"].ToString().Trim();
                        obj_TGENM_RESPUESTA_REUNION.ORDEN = dr["ORDEN"].ToString().Trim();
                        obj_TGENM_RESPUESTA_REUNION.XID_ESTADO_RESPUESTA_REUNION = CShrapEncryption.EncryptString(dr["ID_ESTADO_RESPUESTA_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                    }

                    cn.Close();
                    return obj_TGENM_RESPUESTA_REUNION;

                }
            }
        }

        public T_GENM_RESPUESTA_REUNION prd_select_fase_actual_cert(string xid_respuesta_reunion, string xid_hdesignacion_respuesta)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CERTIFICACIONES.PRD_SELECT_FASE_ACTUAL_CERT", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    if (xid_respuesta_reunion != "")
                        cmd.Parameters.Add("In_Id_Respuesta_Reunion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_respuesta_reunion, VariablesWeb.AuthKey);
                    else
                        cmd.Parameters.Add("In_Id_Respuesta_Reunion", OracleDbType.Int32, ParameterDirection.Input).Value = null;

                    if (xid_hdesignacion_respuesta != "")
                        cmd.Parameters.Add("In_Id_Hdesignacion_Respuesta", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(xid_hdesignacion_respuesta, VariablesWeb.AuthKey);
                    else
                        cmd.Parameters.Add("In_Id_Hdesignacion_Respuesta", OracleDbType.Int32, ParameterDirection.Input).Value = null;

                    cmd.Parameters.Add("Out_Cur_Respuesta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_RESPUESTA_REUNION obj_Genm_Respuesta_Reunion = null;

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        obj_Genm_Respuesta_Reunion = new T_GENM_RESPUESTA_REUNION();
                        obj_Genm_Respuesta_Reunion.XID_RESPUESTA_REUNION = CShrapEncryption.EncryptString(dr["ID_RESPUESTA_REUNION"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Respuesta_Reunion.XID_DESIGNACION_REUNION = CShrapEncryption.EncryptString(dr["ID_HDESIGNACION_RESPUESTA"].ToString().Trim(), VariablesWeb.AuthKey);
                        obj_Genm_Respuesta_Reunion.ORDEN = dr["FASE"].ToString().Trim();
                        obj_Genm_Respuesta_Reunion.NRO_CERTIFICADO = dr["NRO_CERTIFICADO"].ToString().Trim();
                    }

                    cn.Close();
                    return obj_Genm_Respuesta_Reunion;
                }
            }
        }
    }
}
