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
    public class T_GENM_SOLICITANTE_EVALUACION_DA : BaseConexion
    {
        public List<T_GENM_SOLICITANTE_EVALUACION> prd_listar_solicitud_eval(int PAGE, int PAGESIZE, string NOMBRE_COMPLETO, string NRO_DOCUMENTO )
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_listar_solicitud_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_NRO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = NRO_DOCUMENTO ?? "";
                    cmd.Parameters.Add("IN_NOMBRE_COMPLETO", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO ?? "";
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("OUT_CUR_CONCEPTO_PAGO_ONLINE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SOLICITANTE_EVALUACION> l_GENM_SOLICITANTE_EVALUACION = new List<T_GENM_SOLICITANTE_EVALUACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SOLICITANTE_EVALUACION o_GENM_SOLICITANTE_EVALUACION = new T_GENM_SOLICITANTE_EVALUACION();
                        o_GENM_SOLICITANTE_EVALUACION.XID_EVAL_PRACTICA_ONLINE = CShrapEncryption.EncryptString(dr["ID_EVAL_PRACTICA_ONLINE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SOLICITANTE_EVALUACION.XID_SOLICITANTE_EVALUACION = CShrapEncryption.EncryptString(dr["ID_SOLICITANTE_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SOLICITANTE_EVALUACION.NOMBRE_SOLICITANTE = dr["NOMBRE_SOLICITANTE"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.DESC_TDOCUMENTO = dr["DESC_TIPO_DOCU"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.NUM_DOCUMENTO = dr["NUM_DOCUMENTO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.XFECH_SOLICITUD = dr["FEC_SOLICITUD"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.CORREO = dr["CORREO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.ID_ESTADO_SOLICITUD_EVAL = Convert.ToInt32(dr["ID_ESTADO_SOLICITUD_EVAL"].ToString().Trim());
                        o_GENM_SOLICITANTE_EVALUACION.DESC_TRAMITE = dr["DESC_TRAMITE"].ToString().Trim() + " - " + dr["DESC_LICENCIA"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.CORREO = dr["CORREO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.FLG_TRAMITE = dr["FLG_TRAMITE"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.FLG_DERIVADO = dr["FLG_DERIVADO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.FLG_PROGRAMADO = dr["FLG_PROGRAMADO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.FLG_INSPECCIONADO = dr["FLG_INSPECCIONADO"].ToString().Trim();                        
                        o_GENM_SOLICITANTE_EVALUACION.ID_SITUACION_EVAL_PRACTICA = DataUtil.ObjectToIntTryParse(dr["ID_SITUACION_EVAL_PRACTICA"]);
                        o_GENM_SOLICITANTE_EVALUACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                        l_GENM_SOLICITANTE_EVALUACION.Add(o_GENM_SOLICITANTE_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_SOLICITANTE_EVALUACION;
                }
            }
        }

        public List<T_GENM_SOLICITANTE_EVALUACION> prd_listar_derivados_eval(int PAGE, int PAGESIZE, string NOMBRE_COMPLETO, string NRO_DOCUMENTO, int Id_Coordinacion_Tecnica, int Id_Cargo, int Id_Inspector)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_PRACTICA.prd_listar_derivados_eval", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("IN_CT", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("IN_CARGO", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Cargo;
                    cmd.Parameters.Add("IN_INSPECTOR", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Inspector;
                    cmd.Parameters.Add("IN_NRO_DOCUMENTO", OracleDbType.Varchar2, ParameterDirection.Input).Value = NRO_DOCUMENTO ?? "";
                    cmd.Parameters.Add("IN_NOMBRE_COMPLETO", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO ?? "";
                    cmd.Parameters.Add("IN_PAGE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGE;
                    cmd.Parameters.Add("IN_PAGESIZE", OracleDbType.Varchar2, ParameterDirection.Input).Value = PAGESIZE;
                    cmd.Parameters.Add("OUT_CUR_CONCEPTO_PAGO_ONLINE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_VAR_TOTAL", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_SOLICITANTE_EVALUACION> l_GENM_SOLICITANTE_EVALUACION = new List<T_GENM_SOLICITANTE_EVALUACION>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_SOLICITANTE_EVALUACION o_GENM_SOLICITANTE_EVALUACION = new T_GENM_SOLICITANTE_EVALUACION();
                        o_GENM_SOLICITANTE_EVALUACION.XID_EVAL_PRACTICA_ONLINE = CShrapEncryption.EncryptString(dr["ID_EVAL_PRACTICA_ONLINE"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SOLICITANTE_EVALUACION.XID_SOLICITANTE_EVALUACION = CShrapEncryption.EncryptString(dr["ID_SOLICITANTE_EVALUACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_GENM_SOLICITANTE_EVALUACION.NOMBRE_SOLICITANTE = dr["NOMBRE_SOLICITANTE"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.DESC_TDOCUMENTO = dr["DESC_TIPO_DOCU"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.NUM_DOCUMENTO = dr["NUM_DOCUMENTO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.XFECH_SOLICITUD = dr["FEC_SOLICITUD"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.CORREO = dr["CORREO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.ID_ESTADO_SOLICITUD_EVAL = Convert.ToInt32(dr["ID_ESTADO_SOLICITUD_EVAL"].ToString().Trim());
                        o_GENM_SOLICITANTE_EVALUACION.DESC_TRAMITE = dr["DESC_TRAMITE"].ToString().Trim() + " - " + dr["DESC_LICENCIA"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.CORREO = dr["CORREO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.FLG_TRAMITE = dr["FLG_TRAMITE"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.FLG_PROGRAMADO = dr["FLG_PROGRAMADO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.FLG_INSPECCIONADO = dr["FLG_INSPECCIONADO"].ToString().Trim();
                        o_GENM_SOLICITANTE_EVALUACION.ID_SITUACION_EVAL_PRACTICA = Convert.ToInt32(dr["ID_SITUACION_EVAL_PRACTICA"].ToString().Trim());
                        o_GENM_SOLICITANTE_EVALUACION.TotalVirtual = Convert.ToInt32(cmd.Parameters[8].Value.ToString().Trim());
                        l_GENM_SOLICITANTE_EVALUACION.Add(o_GENM_SOLICITANTE_EVALUACION);
                    }

                    cn.Close();
                    return l_GENM_SOLICITANTE_EVALUACION;
                }
            }
        }

    }
}
