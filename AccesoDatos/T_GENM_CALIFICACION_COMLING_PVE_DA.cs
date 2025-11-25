using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using UtilesWeb;
using UtilFactoria;
namespace AccesoDatos
{
    public class T_GENM_CALIFICACION_COMLING_PVE_DA : BaseConexion
    {
        public List<T_GENM_CALIFICACION_COMLING_PVE> prd_Search_Calificacion_Comling_Pve(T_GENM_CALIFICACION_COMLING_PVE p_Genm_Examen_Comling_Pve, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.GET_LIST_USER_TO_CALIFICATE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Cur_Eval_Comling_Preg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_CALIFICACION_COMLING_PVE> l_Genm_Examen_Comling_Pve = new List<T_GENM_CALIFICACION_COMLING_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    cn.Close();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CALIFICACION_COMLING_PVE o_Genm_Examen_Comling_Pve = new T_GENM_CALIFICACION_COMLING_PVE();
                        o_Genm_Examen_Comling_Pve.ID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.COD_EVALUACION_COMLING = DataUtil.ObjectToString(dr["COD_EVALUACION_COMLING"]);
                        o_Genm_Examen_Comling_Pve.FEC_REG = DataUtil.ObjectToString(dr["FEC_REG"]);
                        o_Genm_Examen_Comling_Pve.FLG_REVISADO = DataUtil.ObjectToString(dr["FLG_REVISADO"]);
                        o_Genm_Examen_Comling_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Examen_Comling_Pve.DESC_LENGUAJE_EXAMEN = DataUtil.ObjectToString(dr["DESC_LENGUAJE_EXAMEN"]);
                        o_Genm_Examen_Comling_Pve.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        o_Genm_Examen_Comling_Pve.ID_ESTRUCTURA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_ESTRUCTURA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.ID_VERSION_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_VERSION_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.XID_RATING_FORM_PVE = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_RATING_FORM_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Examen_Comling_Pve.NRO_CALIFICADOR = DataUtil.ObjectToInt32(dr["NRO_CALIFICADOR"]);
                        o_Genm_Examen_Comling_Pve.TotalVirtual = DataUtil.ObjectToInt32(DataUtil.ObjectToString(cmd.Parameters[3].Value));
                        var asignados = GetCalificadoresPorEvaluacion(o_Genm_Examen_Comling_Pve.ID_EVALUACION_COMLING_PVE);
                        o_Genm_Examen_Comling_Pve.USUARIOS_ASIGNADOS = asignados;
                        l_Genm_Examen_Comling_Pve.Add(o_Genm_Examen_Comling_Pve);
                    }

                 

                    return l_Genm_Examen_Comling_Pve;
                }
            }
        }
        public Dictionary<string, object> prod_Insertar_Calificacion(T_GENM_CALIFICACION_RFORM calificacionn)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            using (var conn = new OracleConnection(cadena))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Insertar Cabecera
                        var cmdInsertCabecera = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPSERT_CALIFICACION_RATING", conn)
                        {
                            CommandType = CommandType.StoredProcedure,
                            Transaction = transaction
                        };


                        cmdInsertCabecera.Parameters.Add("P_ID_FORMATO_PREGUNTA_PVE", OracleDbType.Int32).Value = calificacionn.ID_FORMATO_PREGUNTA_PVE;
                        cmdInsertCabecera.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(calificacionn.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                        cmdInsertCabecera.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(calificacionn.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);
                        cmdInsertCabecera.Parameters.Add("P_ID_NRO_PREGUNTA", OracleDbType.Int32).Value = calificacionn.NRO_PREGUNTA;
                        cmdInsertCabecera.Parameters.Add("P_COMENTARIO", OracleDbType.Varchar2).Value = calificacionn.COMENTARIO ?? "";
                        var outParam = new OracleParameter("P_ID_CALIFICACION_RATING", OracleDbType.Int32)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmdInsertCabecera.Parameters.Add(outParam);

                        cmdInsertCabecera.ExecuteNonQuery();
                        int P_ID_CALIFICACION = Convert.ToInt32(outParam.Value.ToString());

                        foreach (var detalle in calificacionn.Respuestas)
                        {
                            var cmdDetalle = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPSERT_RESPUESTA_CRITERIO", conn)
                            {
                                CommandType = CommandType.StoredProcedure,
                                Transaction = transaction
                            };


                            cmdDetalle.Parameters.Add("P_ID_CALIFICACION_RATING", OracleDbType.Int32).Value = P_ID_CALIFICACION;
                            cmdDetalle.Parameters.Add("P_ID_DIM_RATING_FORM", OracleDbType.Varchar2).Value = detalle.ID_DIM_RATING_FORM;
                            cmdDetalle.Parameters.Add("P_ID_CRITERIO_RATING_FORM", OracleDbType.Int32).Value = detalle.ID_CRITERIO_RATING_FORM;
                            cmdDetalle.Parameters.Add("P_TIPO_CONTROL", OracleDbType.Varchar2).Value = detalle.TIPO_CONTROL;
                            cmdDetalle.Parameters.Add("P_VALOR_RESPUESTA", OracleDbType.Varchar2).Value = detalle.VALOR_RESPUESTA ?? "";
                            cmdDetalle.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(calificacionn.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                            cmdDetalle.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(calificacionn.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);

                            cmdDetalle.ExecuteNonQuery();
                        }
                        if (calificacionn.ScoreParcial != null)
                        {
                            foreach (var score in calificacionn.ScoreParcial)
                            {
                                 
                                var cmdScore = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPSERT_SCORE_PARCIAL_PT", conn)
                                {
                                    CommandType = CommandType.StoredProcedure,
                                    Transaction = transaction
                                };

                                cmdScore.Parameters.Add("P_ID_CALIFICACION_RATING", OracleDbType.Int32).Value = P_ID_CALIFICACION;
                                cmdScore.Parameters.Add("P_ID_DIM_EVALUACION_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(score.ID_DIM_EVALUACION_PVE, VariablesWeb.AuthKey);
                                cmdScore.Parameters.Add("P_DESC_DIM_EVALUACION_PVE", OracleDbType.Varchar2).Value = score.DESC_DIM_EVALUACION_PVE;
                                cmdScore.Parameters.Add("P_ID_SCORE_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(score.ID_SCORE_COMLING_PVE, VariablesWeb.AuthKey);
                                cmdScore.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(calificacionn.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                                cmdScore.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(calificacionn.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);

                                cmdScore.ExecuteNonQuery();
                            }
                        }


                        transaction.Commit();

                        result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmdInsertCabecera.Parameters[0].Value.ToString().Trim())));
                        result.Add("message", cmdInsertCabecera.Parameters[1].Value.ToString().Trim());

                        return result;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.Add("flag", false);
                        result.Add("message", ex.Message);
                        return result;
                    }
                }
            }
        }
        public Dictionary<string, object> prod_Insertar_IntraRating(List<T_GENM_RESULTA_INTRA_RATING> IntraRating)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            using (var conn = new OracleConnection(cadena))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {


                        if (IntraRating != null)
                        {
                            foreach (var item in IntraRating)
                            {
                                if (item.ID_DIM_RATING_FORM == null)
                                {
                                    continue;
                                }
                                if (item.ID_CONFIDENCE_SCORE == null)
                                {
                                    continue;
                                }

                                var cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPSERT_RESULTA_INTRA_RATING", conn)
                                {
                                    CommandType = CommandType.StoredProcedure,
                                    Transaction = transaction
                                };

                                cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(item.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                                cmd.Parameters.Add("P_ID_DIM_RATING_FORM", OracleDbType.Varchar2).Value = item.ID_DIM_RATING_FORM;
                                cmd.Parameters.Add("P_ID_DIM_RATING_SCORE", OracleDbType.Varchar2).Value = item.ID_DIM_RATING_SCORE;
                                cmd.Parameters.Add("P_ID_CONFIDENCE_SCORE", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(item.ID_CONFIDENCE_SCORE, VariablesWeb.AuthKey);
                                cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(item.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);


                                cmd.ExecuteNonQuery();
                                cmd.Parameters.Clear();
                            }
                        }


                        transaction.Commit();

                        result.Add("flag", true);
                        result.Add("message", "Se guardó correctamente el regsitro");

                        return result;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.Add("flag", false);
                        result.Add("message", ex.Message);
                        return result;
                    }
                }
            }
        }
        public Dictionary<string, object> prod_Insertar_InterRating(List<T_GENM_RESULTA_INTRA_RATING> IntraRating, List<T_GENM_COMENTARIO_INTER_RATING> comentarios)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            using (var conn = new OracleConnection(cadena))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string msnResultaIR = "" , estadoResultaIR="";
                        string msnComentario = "", estadoComentario="";

                        if (IntraRating != null && IntraRating.Any())
                        {
                            foreach (var item in IntraRating)
                            {
                                if (string.IsNullOrWhiteSpace(item.ID_DIM_RATING_FORM) || string.IsNullOrWhiteSpace(item.ID_CONFIDENCE_SCORE))
                                    continue;

                                var cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPSERT_RESULTA_INTER_RATING", conn)
                                {
                                    CommandType = CommandType.StoredProcedure,
                                    Transaction = transaction
                                };

                                cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(item.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                                cmd.Parameters.Add("P_ID_DIM_RATING_FORM", OracleDbType.Varchar2).Value = item.ID_DIM_RATING_FORM;
                                cmd.Parameters.Add("P_ID_CONFIDENCE_SCORE", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(item.ID_CONFIDENCE_SCORE, VariablesWeb.AuthKey);
                                cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(item.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);
                                
                                var mensajeOut = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 500);
                                mensajeOut.Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(mensajeOut);

                                var estadoOut = new OracleParameter("P_ESTADO", OracleDbType.Varchar2, 1);
                                estadoOut.Direction = ParameterDirection.Output;
                                cmd.Parameters.Add(estadoOut);

                                cmd.ExecuteNonQuery();
                                cmd.Parameters.Clear();

                                msnResultaIR = mensajeOut.Value.ToString();
                                estadoResultaIR = estadoOut.Value.ToString();
                            }
                        }
                        if (comentarios != null && comentarios.Any())
                        {
                            foreach (var comentario in comentarios)
                            {
                                using (var cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPSERT_COMENTARIO_DIM_INTER", conn))
                                {
                                    cmd.CommandType = CommandType.StoredProcedure;
                                    cmd.Transaction = transaction;

                                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(comentario.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                                    cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(comentario.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey); ;
                                    cmd.Parameters.Add("P_ID_DIM_RATING_FORM", OracleDbType.Varchar2).Value = comentario.ID_DIM_RATING_FORM;
                                    cmd.Parameters.Add("P_DESCRIPCION", OracleDbType.Varchar2).Value = comentario.DESCRIPCION;

                                    var mensajeOut = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 500);
                                    mensajeOut.Direction = ParameterDirection.Output;
                                    cmd.Parameters.Add(mensajeOut);

                                    var estadoOut = new OracleParameter("P_ESTADO", OracleDbType.Varchar2, 1);
                                    estadoOut.Direction = ParameterDirection.Output;
                                    cmd.Parameters.Add(estadoOut);

                                    cmd.ExecuteNonQuery();
                                    cmd.Parameters.Clear();

                                    msnComentario= mensajeOut.Value.ToString();
                                    estadoComentario = estadoOut.Value.ToString();

                                }
                            }
                        }
                        if (estadoComentario == "1" || estadoResultaIR == "1")
                        {
                            transaction.Commit();

                            result.Add("flag", true);
                            result.Add("message", "Se guardó correctamente el registro");
                        }
                        else if (estadoResultaIR=="0")
                        {
                            result.Add("flag", false);
                            result.Add("message", msnResultaIR);
                        }
                        else if (estadoComentario == "0")
                        {
                            result.Add("flag", false);
                            result.Add("message", msnComentario);
                        }


                        return result;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        result.Add("flag", false);
                        result.Add("message", ex.Message);
                        return result;
                    }
                }
            }
        }
        public Dictionary<string, object> prod_updateNroCalificador(string XID_EVALUACION_COMLING_PVE, int nroCalificador)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                using (var conn = new OracleConnection(cadena))
                using (var cmd = new OracleCommand("PCK_EVALUACION_COMLING_PVE.SP_UPDATE_NRO_CALIFICADOR", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value =
                        CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_NRO_CALIFICADOR", OracleDbType.Int32).Value = nroCalificador; 
                    var mensajeOut = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 500);
                    mensajeOut.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(mensajeOut);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    result.Add("flag", true);
                    result.Add("message", mensajeOut.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", "Error en base de datos: " + ex.Message);
            }

            return result;
        }

        public Dictionary<string, object> prod_RegistrarAsignacion(T_GENM_CALIFICACION_USUARIO Asignacion)
        {
            var result = new Dictionary<string, object>();

            using (var connection = new OracleConnection(cadena))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                using (var cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPSERT_CALIFICACION_USUARIO", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Transaction = transaction;

                    try
                    {
                                            // Parámetros de entrada
                        cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(Asignacion.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                        cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(Asignacion.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);
                        //cmd.Parameters.Add("P_ORDEN_ASIGNACION", OracleDbType.Int32).Value = Asignacion.ORDEN_ASIGNACION;
                        cmd.Parameters.Add("P_USUARIO_ASIGNADOR", OracleDbType.Varchar2).Value =  CShrapEncryption.DecryptString(Asignacion.USUARIO_ASIGNADOR, VariablesWeb.AuthKey);
                        cmd.Parameters.Add("P_ESTADO", OracleDbType.Varchar2).Value = Asignacion.ESTADO;

                        var pTipoAccion = new OracleParameter("P_TIPO_ACCION", OracleDbType.Varchar2, 20)
                        {
                            Direction = ParameterDirection.Output
                        };
                        var pMensaje = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 200)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(pTipoAccion);
                        cmd.Parameters.Add(pMensaje);

                        // Ejecutar SP
                        cmd.ExecuteNonQuery();
                        transaction.Commit();

                       
                        result.Add("flag", true);
                        result.Add("message", pMensaje.Value?.ToString());
                        result.Add("TipoAccion", pTipoAccion.Value?.ToString());
                    
                    }
                    catch (OracleException ex)
                    {
                        transaction.Rollback();
                     
                        if (ex.Number == 1) // ORA-00001: unique constraint violated
                        {
                             
                            result.Add("flag", false);
                            result.Add("message", "Ya existe una asignación para este calificador en la evaluación seleccionada.");
                        }
                        else
                        {
                            result.Add("flag", false);
                            result.Add("message", "Error inesperado: " + ex.Message);
                        }
                    }
                }
            }

            return result;
        }
        public Dictionary<string, object> prod_EliminarAsignacion(T_GENM_CALIFICACION_USUARIO Asignacion)
        {
            var result = new Dictionary<string, object>();

            using (var connection = new OracleConnection(cadena))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                using (var cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_DELETE_CALIFICACION_USUARIO", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Transaction = transaction;

                    try
                    {
                        // Parámetros de entrada
                        cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value = CShrapEncryption.DecryptString(Asignacion.ID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                        cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(Asignacion.ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);
                        var pMensaje = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 200)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(pMensaje);

                        // Ejecutar SP
                        cmd.ExecuteNonQuery();
                        transaction.Commit();


                        result.Add("flag", true);
                        result.Add("message", pMensaje.Value?.ToString());

                    }
                    catch (OracleException ex)
                    {
                        transaction.Rollback();

                        if (ex.Number == 1) // ORA-00001: unique constraint violated
                        {

                            result.Add("flag", false);
                            result.Add("message", "Ya existe una asignación para este calificador en la evaluación seleccionada.");
                        }
                        else
                        {
                            result.Add("flag", false);
                            result.Add("message", "Error inesperado: " + ex.Message);
                        }
                    }
                }
            }

            return result;
        }


        public List<T_GENM_CALIFICADOR_ASIGNADO> GetCalificadoresPorEvaluacion(string XID_EXAMEN_COMLING_PVE)
        {
            List<T_GENM_CALIFICADOR_ASIGNADO> lista = new List<T_GENM_CALIFICADOR_ASIGNADO>();

            using (var cn = new OracleConnection(cadena))
            using (var cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_GET_CALIFICACION_USUARIO", cn))
            {
                cmd.CommandType = CommandType.StoredProcedure; 
                cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                cmd.Parameters.Add("OUT_CUR_CALIFICADORES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                cn.Open();
                cmd.ExecuteNonQuery();
                OracleDataAdapter da = new OracleDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables.Count > 0)
                {
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CALIFICADOR_ASIGNADO item = new T_GENM_CALIFICADOR_ASIGNADO
                        {
                            ID_CALIFICACION_USUARIO = DataUtil.ObjectToInt32(dr["ID_CALIFICACION_USUARIO"]),
                            ID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey),
                            ID_EVALUADOR_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUADOR_PVE"]), VariablesWeb.AuthKey),
                            NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]),
                            NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]),
                            DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]),
                            DESC_TIPO_EVALUADOR_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_EVALUADOR_PVE"]),
                            ORDEN_ASIGNACION = DataUtil.ObjectToInt32(dr["ORDEN_ASIGNACION"]),
                            USUARIO_ASIGNADOR = DataUtil.ObjectToString(dr["USUARIO_ASIGNADOR"]),
                            ESTADO = DataUtil.ObjectToString(dr["ESTADO"]),
                            FECHA_ASIGNACION = DataUtil.ObjectToDateTime(dr["FECHA_ASIGNACION"]),
                            FECHA_REGISTRO = DataUtil.ObjectToDateTime(dr["FECHA_REGISTRO"])
                        };

                        lista.Add(item);
                    }
                }

                cn.Close();
            }

            return lista;
        }
        public T_GENM_CALIFICACION_RFORM prd_Get_Calificacion_Evaluador_Pve(string XID_EXAMEN_COMLING_PVE, string ID_USUARIO_CALIFICADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {

                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_GET_CALIFIC_CALIFICADOR", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("OUT_CUR_CALIFICACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_CRITERIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_SCORE_PARCIAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CALIFICACION_RFORM o_Genm_Calificacion_Comling_Pve = new T_GENM_CALIFICACION_RFORM();
                    List<T_GENM_CALIFICACION_SCORE_PT> l_Genm_Calificacion_Score_partial = new List<T_GENM_CALIFICACION_SCORE_PT>();
                    List<T_GEND_RESPUESTA_CRITERIO_RT> l_Genm_Calificacion_Criterio_Pve = new List<T_GEND_RESPUESTA_CRITERIO_RT>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Calificacion_Comling_Pve.ID_CALIFICACION_RATING = Convert.ToInt32(dr["ID_CALIFICACION_RATING_FORM"]);
                        o_Genm_Calificacion_Comling_Pve.ID_FORMATO_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_FORMATO_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calificacion_Comling_Pve.ID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calificacion_Comling_Pve.NRO_PREGUNTA = Convert.ToInt32(dr["NRO_PREGUNTA"]);
                        o_Genm_Calificacion_Comling_Pve.ID_USUARIO_CALIFICADOR = dr["ID_USUARIO_CALIFICADOR"].ToString();
                        o_Genm_Calificacion_Comling_Pve.COMENTARIO = dr["COMENTARIO"]?.ToString();
                        o_Genm_Calificacion_Comling_Pve.ESTADO = dr["ESTADO"]?.ToString();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_RESPUESTA_CRITERIO_RT o_Genm_Calificacion_Criterio_Pve = new T_GEND_RESPUESTA_CRITERIO_RT();

                        o_Genm_Calificacion_Criterio_Pve.ID_RESPUESTA_CRITERIO = DataUtil.ObjectToInt32(dr["ID_RESPUESTA_CRITERIO"]);
                        o_Genm_Calificacion_Criterio_Pve.ID_DIM_RATING_FORM = DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]);
                        o_Genm_Calificacion_Criterio_Pve.ID_CRITERIO_RATING_FORM = DataUtil.ObjectToInt32(dr["ID_CRITERIO_RATING_FORM"]);
                        o_Genm_Calificacion_Criterio_Pve.TIPO_CONTROL = DataUtil.ObjectToString(dr["TIPO_CONTROL"]);
                        o_Genm_Calificacion_Criterio_Pve.VALOR_RESPUESTA = DataUtil.ObjectToString(dr["VALOR_RESPUESTA"]);
                        o_Genm_Calificacion_Criterio_Pve.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        l_Genm_Calificacion_Criterio_Pve.Add(o_Genm_Calificacion_Criterio_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_CALIFICACION_SCORE_PT o_Genm_Calificacion_Score_partial = new T_GENM_CALIFICACION_SCORE_PT();

                        o_Genm_Calificacion_Score_partial.ID_SCORE_PARCIAL_RATING = DataUtil.ObjectToInt32(dr["ID_SCORE_PARCIAL_RATING"]);
                        o_Genm_Calificacion_Score_partial.ID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calificacion_Score_partial.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Genm_Calificacion_Score_partial.ID_SCORE_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SCORE_COMLING_PVE"]), VariablesWeb.AuthKey);
                        l_Genm_Calificacion_Score_partial.Add(o_Genm_Calificacion_Score_partial);
                    }

                    o_Genm_Calificacion_Comling_Pve.Respuestas = l_Genm_Calificacion_Criterio_Pve;
                    o_Genm_Calificacion_Comling_Pve.ScoreParcial = l_Genm_Calificacion_Score_partial;
                    cn.Close();

                    return o_Genm_Calificacion_Comling_Pve;
                }
            }
        }

        public T_GENM_CALIFICACION_RFORM prd_Get_Calificacion_Comling_Pve(string XID_EXAMEN_COMLING_PVE, int NRO_PREGUNTA, string ID_USUARIO_CALIFICADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {

                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_GET_CALIFICACION_RATING", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_ID_NRO_PREGUNTA", OracleDbType.Int32).Value = NRO_PREGUNTA;
                    cmd.Parameters.Add("OUT_CUR_CALIFICACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_CRITERIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_CUR_SCORE_PARCIAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CALIFICACION_RFORM o_Genm_Calificacion_Comling_Pve = new T_GENM_CALIFICACION_RFORM();
                    List<T_GENM_CALIFICACION_SCORE_PT> l_Genm_Calificacion_Score_partial = new List<T_GENM_CALIFICACION_SCORE_PT>();
                    List<T_GEND_RESPUESTA_CRITERIO_RT> l_Genm_Calificacion_Criterio_Pve = new List<T_GEND_RESPUESTA_CRITERIO_RT>();
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Calificacion_Comling_Pve.ID_CALIFICACION_RATING = Convert.ToInt32(dr["ID_CALIFICACION_RATING_FORM"]);
                        o_Genm_Calificacion_Comling_Pve.ID_FORMATO_PREGUNTA_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_FORMATO_PREGUNTA_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calificacion_Comling_Pve.ID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calificacion_Comling_Pve.NRO_PREGUNTA = Convert.ToInt32(dr["NRO_PREGUNTA"]);
                        o_Genm_Calificacion_Comling_Pve.ID_USUARIO_CALIFICADOR = dr["ID_USUARIO_CALIFICADOR"].ToString();
                        o_Genm_Calificacion_Comling_Pve.COMENTARIO = dr["COMENTARIO"]?.ToString();
                        o_Genm_Calificacion_Comling_Pve.ESTADO = dr["ESTADO"]?.ToString();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_RESPUESTA_CRITERIO_RT o_Genm_Calificacion_Criterio_Pve = new T_GEND_RESPUESTA_CRITERIO_RT();

                        o_Genm_Calificacion_Criterio_Pve.ID_RESPUESTA_CRITERIO = DataUtil.ObjectToInt32(dr["ID_RESPUESTA_CRITERIO"]);
                        o_Genm_Calificacion_Criterio_Pve.ID_DIM_RATING_FORM = DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]);
                        o_Genm_Calificacion_Criterio_Pve.ID_CRITERIO_RATING_FORM = DataUtil.ObjectToInt32(dr["ID_CRITERIO_RATING_FORM"]);
                        o_Genm_Calificacion_Criterio_Pve.TIPO_CONTROL = DataUtil.ObjectToString(dr["TIPO_CONTROL"]);
                        o_Genm_Calificacion_Criterio_Pve.VALOR_RESPUESTA = DataUtil.ObjectToString(dr["VALOR_RESPUESTA"]);
                        o_Genm_Calificacion_Criterio_Pve.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        l_Genm_Calificacion_Criterio_Pve.Add(o_Genm_Calificacion_Criterio_Pve);
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_CALIFICACION_SCORE_PT o_Genm_Calificacion_Score_partial = new T_GENM_CALIFICACION_SCORE_PT();

                        o_Genm_Calificacion_Score_partial.ID_SCORE_PARCIAL_RATING = DataUtil.ObjectToInt32(dr["ID_SCORE_PARCIAL_RATING"]);
                        o_Genm_Calificacion_Score_partial.ID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        
                        o_Genm_Calificacion_Score_partial.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Genm_Calificacion_Score_partial.ID_SCORE_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SCORE_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calificacion_Score_partial.DESC_SCORE_COMLING_PVE = DataUtil.ObjectToString(dr["DESC_SCORE_COMLING_PVE"]);
                        

                        l_Genm_Calificacion_Score_partial.Add(o_Genm_Calificacion_Score_partial);
                    }

                    o_Genm_Calificacion_Comling_Pve.Respuestas = l_Genm_Calificacion_Criterio_Pve;
                    o_Genm_Calificacion_Comling_Pve.ScoreParcial = l_Genm_Calificacion_Score_partial;
                    cn.Close();

                    return o_Genm_Calificacion_Comling_Pve;
                }
            }
        }
        public T_GENM_CALIFICACION_RFORM prd_Get_Validar_PartialScore_Pve(string XID_EXAMEN_COMLING_PVE, string ID_USUARIO_CALIFICADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {

                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_GET_VALIDATE_PSCORE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2).Value = CShrapEncryption.DecryptString(ID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey); 
                    cmd.Parameters.Add("OUT_CUR_SCORE_PARCIAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_CALIFICACION_RFORM o_Genm_Calificacion_Comling_Pve = new T_GENM_CALIFICACION_RFORM();
                    List<T_GENM_CALIFICACION_SCORE_PT> l_Genm_Calificacion_Score_partial = new List<T_GENM_CALIFICACION_SCORE_PT>(); 
                    DataSet ds = new DataSet();
                    da.Fill(ds);                   
 
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CALIFICACION_SCORE_PT o_Genm_Calificacion_Score_partial = new T_GENM_CALIFICACION_SCORE_PT();

                        o_Genm_Calificacion_Score_partial.ID_SCORE_PARCIAL_RATING = DataUtil.ObjectToInt32(dr["ID_SCORE_PARCIAL_RATING"]);
                        o_Genm_Calificacion_Score_partial.ID_DIM_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_DIM_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Calificacion_Score_partial.DESC_DIM_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_DIM_EVALUACION_PVE"]);
                        o_Genm_Calificacion_Score_partial.ID_SCORE_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_SCORE_COMLING_PVE"]), VariablesWeb.AuthKey);
                        l_Genm_Calificacion_Score_partial.Add(o_Genm_Calificacion_Score_partial);
                    }
                     
                    o_Genm_Calificacion_Comling_Pve.ScoreParcial = l_Genm_Calificacion_Score_partial;
                    cn.Close();

                    return o_Genm_Calificacion_Comling_Pve;
                }
            }
        }
        public List<T_GENM_RESULTA_INTRA_RATING> prd_Search_Resulta_Intra_Rating(string XID_EXAMEN_COMLING_PVE, string XID_USUARIO_CALIFICADOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_GET_RESULTA_INTRA_RATING", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();


                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2, ParameterDirection.Input).Value = string.IsNullOrWhiteSpace(XID_USUARIO_CALIFICADOR)? null: CShrapEncryption.DecryptString(XID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey); ;
                    cmd.Parameters.Add("OUT_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_RESULTA_INTRA_RATING> lista = new List<T_GENM_RESULTA_INTRA_RATING>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESULTA_INTRA_RATING O_resulta_intra_rating = new T_GENM_RESULTA_INTRA_RATING();
                        
                        O_resulta_intra_rating.ID_RESULT_INTRA_RATING = DataUtil.ObjectToInt32(dr["ID_RESULT_INTRA_RATING"]);
                        O_resulta_intra_rating.ID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        O_resulta_intra_rating.ID_DIM_RATING_FORM = DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]);
                        O_resulta_intra_rating.ID_DIM_RATING_SCORE = DataUtil.ObjectToString(dr["ID_DIM_RATING_SCORE"]);
                        O_resulta_intra_rating.ID_CONFIDENCE_SCORE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CONFIDENCE_SOCRE"]), VariablesWeb.AuthKey);
                        O_resulta_intra_rating.ID_USUARIO_CALIFICADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_CALIFICADOR"]), VariablesWeb.AuthKey);
                        O_resulta_intra_rating.DESCRIPCION_CONFI = DataUtil.ObjectToString(dr["DESCRIPCIONCONFI"]);
                        O_resulta_intra_rating.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        O_resulta_intra_rating.DESC_TIPO_EVALUADOR_PVE = DataUtil.ObjectToString(dr["DESC_TIPO_EVALUADOR_PVE"]);
                        O_resulta_intra_rating.ID_TIPO_EVALUADOR_PVE= DataUtil.ObjectToInt32(dr["ID_TIPO_EVALUADOR_PVE"]);
                        lista.Add(O_resulta_intra_rating);
                    }

                    cn.Close();
                    return lista;
                }
            }
        }
        public T_GENM_RE_INTRA_RATING prd_Search_Resulta_Inter_Rating(string XID_EXAMEN_COMLING_PVE, string XID_USUARIO_CALIFICADOR)
        {
            T_GENM_RE_INTRA_RATING Output = new T_GENM_RE_INTRA_RATING();
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_GET_RESULTA_INTER_RATING", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();


                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_EXAMEN_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("OUT_RESULT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("OUT_COMENTARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();

                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_RESULTA_INTRA_RATING> lista = new List<T_GENM_RESULTA_INTRA_RATING>();
                    List<T_GENM_COMENTARIO_INTER_RATING> comentarios = new List<T_GENM_COMENTARIO_INTER_RATING>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESULTA_INTRA_RATING O_resulta_intra_rating = new T_GENM_RESULTA_INTRA_RATING();

                        O_resulta_intra_rating.ID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        O_resulta_intra_rating.ID_DIM_RATING_FORM = DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]);
                        O_resulta_intra_rating.ID_CONFIDENCE_SCORE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_CONFIDENCE_SCORE"]), VariablesWeb.AuthKey);
                        O_resulta_intra_rating.ID_USUARIO_CALIFICADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_CALIFICADOR"]), VariablesWeb.AuthKey);

                        lista.Add(O_resulta_intra_rating);
                    }
                    Output.IntraRating = lista;
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_COMENTARIO_INTER_RATING O_resulta_comentario = new T_GENM_COMENTARIO_INTER_RATING();

                        O_resulta_comentario.ID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        O_resulta_comentario.ID_DIM_RATING_FORM = DataUtil.ObjectToString(dr["ID_DIM_RATING_FORM"]);
                        O_resulta_comentario.DESCRIPCION = DataUtil.ObjectToString(dr["DESCRIPCION"]);
                        O_resulta_comentario.ID_USUARIO_CALIFICADOR = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_CALIFICADOR"]), VariablesWeb.AuthKey);
                        comentarios.Add(O_resulta_comentario); 
                    }
                    Output.comentarios = comentarios;
                    cn.Close();
                    return Output;
                }
            }
        }

        public Dictionary<string, object> prod_update_Conformidad_Evaluador_Interating(string XID_EVALUACION_COMLING_PVE, string XID_CONFORMIDAD_EVALUADOR , string XID_USUARIO_CALIFICADOR)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                using (var conn = new OracleConnection(cadena))
                using (var cmd = new OracleCommand("PCK_CALIFICACION_DGAC_CL.SP_UPD_CONFORMIDAD_INTERRATING", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("P_ID_EVALUACION_COMLING_PVE", OracleDbType.Int32).Value =CShrapEncryption.DecryptString(XID_EVALUACION_COMLING_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("P_ID_CONFORMIDAD", OracleDbType.Varchar2,1).Value = XID_CONFORMIDAD_EVALUADOR;
                    cmd.Parameters.Add("P_ID_USUARIO_CALIFICADOR", OracleDbType.Varchar2,100).Value = CShrapEncryption.DecryptString(XID_USUARIO_CALIFICADOR, VariablesWeb.AuthKey);
                    
                    var mensajeOut = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, 500);
                    mensajeOut.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(mensajeOut);

                    conn.Open();
                    cmd.ExecuteNonQuery();

                    result.Add("flag", true);
                    result.Add("message", mensajeOut.Value.ToString());
                }
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", "Error en base de datos: " + ex.Message);
            }

            return result;
        }

    }
}
