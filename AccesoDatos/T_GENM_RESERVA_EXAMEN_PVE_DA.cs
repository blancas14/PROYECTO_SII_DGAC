using AccesoDatos.Base;
using Entidades;
using Entidades.Helpers;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_RESERVA_EXAMEN_PVE_DA : BaseConexion
    {
        public List<T_GENM_RESERVA_EXAMEN_PVE> prd_Search_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE p_Genm_Reserva_Examen_Pve, string StartDate, string EndDate)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SEARCH_RESERVA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = p_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(p_Genm_Reserva_Examen_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Tramite_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(p_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(p_Genm_Reserva_Examen_Pve.FLG_ESTADO);
                    cmd.Parameters.Add("In_StartDate", OracleDbType.Varchar2, ParameterDirection.Input).Value = StartDate;
                    cmd.Parameters.Add("In_EndDate", OracleDbType.Varchar2, ParameterDirection.Input).Value = EndDate;
                    cmd.Parameters.Add("Out_Cur_Reserva_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESERVA_EXAMEN_PVE> l_Genm_Reserva_Examen_Pve = new List<T_GENM_RESERVA_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE();
                        o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RESERVA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_EXAMEN_TEORICO_PVE = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_EXAMEN_TEORICO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_EVALUACION_COMLING_PVE = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_EVALUACION_COMLING_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE = DataUtil.ObjectToString(dr["NRO_EXPEDIENTE"]);
                        o_Genm_Reserva_Examen_Pve.DESC_ESTADO_TRAMITE_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.ID_ESTADO_EXAMEN_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_EXAMEN_PVE"]);
                        o_Genm_Reserva_Examen_Pve.FLG_MONITOREO_EXAMEN = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_MONITOREO_EXAMEN"]));
                        o_Genm_Reserva_Examen_Pve.FLG_ANULABLE_RESERVA = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ANULABLE_RESERVA"]));
                        o_Genm_Reserva_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        o_Genm_Reserva_Examen_Pve.title = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Reserva_Examen_Pve.start = DateTime.ParseExact(DataUtil.ObjectToString(dr["FECHA_HORA_INICIAL"]), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                        o_Genm_Reserva_Examen_Pve.end = DateTime.ParseExact(DataUtil.ObjectToString(dr["FECHA_HORA_INICIAL"]), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
                        l_Genm_Reserva_Examen_Pve.Add(o_Genm_Reserva_Examen_Pve);
                    }

                    cn.Close();

                    return l_Genm_Reserva_Examen_Pve;
                }
            }
        }

        public T_GENM_RESERVA_EXAMEN_PVE prd_Get_Reserva_Examen_Pve(string XID_RESERVA_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_GET_RESERVA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Reserva_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(XID_RESERVA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Reserva_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve = null;

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE();
                        o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RESERVA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TRAMITE_TUPA = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_TRAMITE_TUPA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.COD_RESERVA_EXAMEN = DataUtil.ObjectToString(dr["COD_RESERVA_EXAMEN"]);
                        o_Genm_Reserva_Examen_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Reserva_Examen_Pve.FECHA_EVALUACION = DataUtil.ObjectToDateTime(dr["FECHA_EVALUACION"]);
                        o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Reserva_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE = DataUtil.ObjectToString(dr["NRO_EXPEDIENTE"]);
                        o_Genm_Reserva_Examen_Pve.DESC_ESTADO_TRAMITE_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.DESC_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_EVALUACION_PVE"]);
                        o_Genm_Reserva_Examen_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Reserva_Examen_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Reserva_Examen_Pve.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Reserva_Examen_Pve.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        o_Genm_Reserva_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                    }

                    cn.Close();

                    return o_Genm_Reserva_Examen_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Insert_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_INSERT_RESERVA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Usuario_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Reserva_Examen_Pve.XID_USUARIO_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Turno_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Reserva_Examen_Pve.XID_TURNO_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Reserva_Examen_Pve.XID_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Reserva_Examen_Pve.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Licencia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptStringReturnNull(o_Genm_Reserva_Examen_Pve.XID_TIPO_LICENCIA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Tramite_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE;
                    cmd.Parameters.Add("In_Id_Tramite_Tupa", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.NumberReturnNull(o_Genm_Reserva_Examen_Pve.ID_TRAMITE_TUPA);
                    cmd.Parameters.Add("In_Nro_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE);
                    cmd.Parameters.Add("In_Fecha_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION;
                    cmd.Parameters.Add("In_Flg_Usuario_Interno", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.BoolToString(o_Genm_Reserva_Examen_Pve.FLG_USUARIO_INTERNO);
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.FEC_REG;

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

        public Dictionary<string, object> prd_Update_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_UPDATE_RESERVA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Estado_Tramite_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE;
                    cmd.Parameters.Add("In_Id_Tramite_Tupa", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_TRAMITE_TUPA;
                    cmd.Parameters.Add("In_Nro_Expediente", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.FEC_ACT;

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

        public Dictionary<string, object> prd_Cancel_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_CANCEL_RESERVA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Reserva_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Estado_Tramite_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Reserva_Examen_Pve.COMENTARIO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.FEC_ACT;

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

        public List<T_GENM_USUARIO_PVE> prd_Select_Usuario_Pve(string NOMBRE_COMPLETO, int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_USUARIO_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Completo", OracleDbType.Varchar2, ParameterDirection.Input).Value = NOMBRE_COMPLETO;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("Out_Cur_Usuario_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_USUARIO_PVE> l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO_PVE o_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE();
                        o_Genm_Usuario_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Usuario_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Usuario_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Usuario_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        l_Genm_Usuario_Pve.Add(o_Genm_Usuario_Pve);
                    }

                    cn.Close();

                    return l_Genm_Usuario_Pve;
                }
            }
        }

        public List<string> prd_Select_Programacion_Examen_Pve(string StartDate, string EndDate, int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_PROGRAM_EXAM_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_StartDate", OracleDbType.Varchar2, ParameterDirection.Input).Value = StartDate;
                    cmd.Parameters.Add("In_EndDate", OracleDbType.Varchar2, ParameterDirection.Input).Value = EndDate;
                    cmd.Parameters.Add("Out_Cur_Date", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<string> dates = new List<string>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string date = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        dates.Add(date);
                    }

                    cn.Close();

                    return dates;
                }
            }
        }

        public List<T_MAE_TURNO_EXAMEN_PVE> prd_Select_Cupo_Examen_Pve(string XFECHA_EVALUACION, string XID_EVALUACION_PVE, int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_CUPO_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Fecha_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XFECHA_EVALUACION;
                    cmd.Parameters.Add("In_Id_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Turno_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_MAE_TURNO_EXAMEN_PVE> l_Mae_Turno_Examen_Pve = new List<T_MAE_TURNO_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_TURNO_EXAMEN_PVE o_Mae_Turno_Examen_Pve = new T_MAE_TURNO_EXAMEN_PVE();
                        o_Mae_Turno_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Mae_Turno_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Mae_Turno_Examen_Pve.CAPACIDAD = DataUtil.ObjectToInt(dr["CAPACIDAD"]);
                        l_Mae_Turno_Examen_Pve.Add(o_Mae_Turno_Examen_Pve);
                    }

                    cn.Close();

                    return l_Mae_Turno_Examen_Pve;
                }
            }
        }

        public List<T_GENM_RESERVA_EXAMEN_PVE> prd_Select_Reserva_Examen_Pve(string XFECHA_EVALUACION, int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_RESERVA_EXAMEN_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Fecha_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XFECHA_EVALUACION;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("Out_Cur_Reserva_Examen_Pve", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_RESERVA_EXAMEN_PVE> l_Genm_Reserva_Examen_Pve = new List<T_GENM_RESERVA_EXAMEN_PVE>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Genm_Reserva_Examen_Pve = new T_GENM_RESERVA_EXAMEN_PVE();
                        o_Genm_Reserva_Examen_Pve.XID_RESERVA_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_RESERVA_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_USUARIO_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_USUARIO_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TURNO_EXAMEN_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TURNO_EXAMEN_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_EVALUACION_PVE = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EVALUACION_PVE"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.XID_TRAMITE_TUPA = CShrapEncryption.EncryptStringReturnNull(DataUtil.ObjectToString(dr["ID_TRAMITE_TUPA"]), VariablesWeb.AuthKey);
                        o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE = DataUtil.ObjectToInt(dr["ID_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.COD_RESERVA_EXAMEN = DataUtil.ObjectToString(dr["COD_RESERVA_EXAMEN"]);
                        o_Genm_Reserva_Examen_Pve.NOMBRE_COMPLETO = DataUtil.ObjectToString(dr["NOMBRE_COMPLETO"]);
                        o_Genm_Reserva_Examen_Pve.FECHA_EVALUACION = DataUtil.ObjectToDateTime(dr["FECHA_EVALUACION"]);
                        o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION = DataUtil.ObjectToString(dr["FECHA_EVALUACION"]);
                        o_Genm_Reserva_Examen_Pve.HORA_INICIAL = DataUtil.ObjectToString(dr["HORA_INICIAL"]);
                        o_Genm_Reserva_Examen_Pve.NRO_EXPEDIENTE = DataUtil.ObjectToString(dr["NRO_EXPEDIENTE"]);
                        o_Genm_Reserva_Examen_Pve.DESC_ESTADO_TRAMITE_PVE = DataUtil.ObjectToString(dr["DESC_ESTADO_TRAMITE_PVE"]);
                        o_Genm_Reserva_Examen_Pve.DESC_EVALUACION_PVE = DataUtil.ObjectToString(dr["DESC_EVALUACION_PVE"]);
                        o_Genm_Reserva_Examen_Pve.NUMERO_DOCUMENTO = DataUtil.ObjectToString(dr["NUMERO_DOCUMENTO"]);
                        o_Genm_Reserva_Examen_Pve.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToString(dr["DESC_TIPO_DOCUMENTO"]);
                        o_Genm_Reserva_Examen_Pve.CORREO = DataUtil.ObjectToString(dr["CORREO"]);
                        o_Genm_Reserva_Examen_Pve.COMENTARIO = DataUtil.ObjectToString(dr["COMENTARIO"]);
                        o_Genm_Reserva_Examen_Pve.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Genm_Reserva_Examen_Pve.Add(o_Genm_Reserva_Examen_Pve);
                    }

                    cn.Close();

                    return l_Genm_Reserva_Examen_Pve;
                }
            }
        }

        public Dictionary<string, object> prd_Cancel_All_Reserva_Examen_Pve(T_GENM_RESERVA_EXAMEN_PVE o_Genm_Reserva_Examen_Pve)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_CANCEL_ALL_RES_EXAM_PVE", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Fecha_Evaluacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.XFECHA_EVALUACION;
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Estado_Tramite_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_ESTADO_TRAMITE_PVE;
                    cmd.Parameters.Add("In_Comentario", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.NullStringUpper(o_Genm_Reserva_Examen_Pve.COMENTARIO);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_Genm_Reserva_Examen_Pve.FEC_ACT;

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

        public List<T_GENM_PERSONA_JURIDICA> prd_Select_CIAC_AOC()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_GENERAL_PVE.PRD_SELECT_CIAC_AOC", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_PERSONA_JURIDICA> l_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_Genm_Persona_Juridica.RAZON_SOCIAL = DataUtil.ObjectToString(dr["RAZON_SOCIAL"]);
                        l_Genm_Persona_Juridica.Add(o_Genm_Persona_Juridica);
                    }

                    cn.Close();

                    return l_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GEND_EXAMEN_TIPO_LICENCIA> prd_Select_Examen_Tipo_Licencia(string XID_EVALUACION_PVE, int ID_TIPO_EXAMEN_PVE)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_CALENDARIO_PVE.PRD_SELECT_EXAM_TIPO_LICENCIA", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Tipo_Examen_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = ID_TIPO_EXAMEN_PVE;
                    cmd.Parameters.Add("In_Id_Evaluacion_Pve", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_EVALUACION_PVE, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Examen_Tipo_Licencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GEND_EXAMEN_TIPO_LICENCIA> l_Gend_Examen_Tipo_Licencia = new List<T_GEND_EXAMEN_TIPO_LICENCIA>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        var o_Gend_Examen_Tipo_Licencia = new T_GEND_EXAMEN_TIPO_LICENCIA();
                        o_Gend_Examen_Tipo_Licencia.XID_EXAMEN_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_EXAMEN_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Gend_Examen_Tipo_Licencia.XID_TIPO_LICENCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToString(dr["ID_TIPO_LICENCIA"]), VariablesWeb.AuthKey);
                        o_Gend_Examen_Tipo_Licencia.DESC_TIPO_LICENCIA = DataUtil.ObjectToString(dr["DESC_TIPO_LICENCIA"]);
                        o_Gend_Examen_Tipo_Licencia.FLG_ESTADO = DataUtil.StringToBool(DataUtil.ObjectToString(dr["FLG_ESTADO"]));
                        l_Gend_Examen_Tipo_Licencia.Add(o_Gend_Examen_Tipo_Licencia);
                    }

                    cn.Close();

                    return l_Gend_Examen_Tipo_Licencia;
                }
            }
        }
    }
}
