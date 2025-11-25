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
    public class T_GENM_FAP_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();

        public Dictionary<string, object> prd_inserta_fap(T_GENM_FAP o_TGENM_FAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_inserta_fap", cn))
                {
                                       
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Nombre_Fap", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_FAP.NOMBRE_FAP.ToUpper().ToString().Trim();
                    cmd.Parameters.Add("In_Ruta_Archivo", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_TGENM_FAP.RUTA_ARCHIVO.Trim();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_TGENM_FAP.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FAP.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FAP.FEC_REG;                   
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Id_Fap", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_FAP.XID_LOCAL_MEDICO, VariablesWeb.AuthKey));           

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[5].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[6].Value.ToString().Trim());
                    result.Add("Id_Fap", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public Dictionary<string, object> prd_actualiza_fap(T_GENM_FAP o_TGENM_FAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_actualiza_fap", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fap", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_TGENM_FAP.XID_FAP, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Total_Registro", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FAP.TOTAL_REGISTRO;
                    cmd.Parameters.Add("In_Total_Registro_Procesos", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FAP.TOTAL_REGISTRO_PROCESS;
                    cmd.Parameters.Add("In_Total_Error", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FAP.TOTAL_ERROR;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_TGENM_FAP.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_TGENM_FAP.FEC_ACT;
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[6].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[7].Value.ToString().Trim());

                    return result;

                }
            }
        }

        public List<T_GENM_FAP> prd_sel_pag_fap(string local_medico, int NumPag = 1, int CantRegxPag = 10)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_pag_fap", cn))
                {

                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Local_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(local_medico.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Fap", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    List<T_GENM_FAP> l_T_GENM_FAP = new List<T_GENM_FAP>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FAP o_T_GENM_FAP = new T_GENM_FAP();
                        o_T_GENM_FAP.XID_FAP = CShrapEncryption.EncryptString(dr["ID_FAP"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GENM_FAP.NOMBRE_FAP = dr["NOMBRE_FAP"].ToString().Trim();
                        o_T_GENM_FAP.XFECHA = dr["FECHA"].ToString().Trim();
                        o_T_GENM_FAP.XHORA = dr["HORA"].ToString().Trim();
                        o_T_GENM_FAP.TotalVirtual = Convert.ToInt32(cmd.Parameters[4].Value.ToString().Trim());
                        l_T_GENM_FAP.Add(o_T_GENM_FAP);
                    }

                    cn.Close();
                    return l_T_GENM_FAP;
                }
            }
        }

        public StringBuilder prd_sel_procesados_eval_medica(T_GENM_FAP o_TGENM_FAP)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_sel_procesados_eval_medica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fap", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_FAP.XID_FAP, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Procesados_eval_medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Errores_eval_medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();                    
                    da.Fill(ds);

                    List<T_GENM_FAP> l_T_Genm_Fap = new List<T_GENM_FAP>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FAP obj_T_Genm_Fap = new T_GENM_FAP();
                        obj_T_Genm_Fap.ID_FAP = 0;
                        obj_T_Genm_Fap.XID_FAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_FAP"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Fap.NOMBRE_FAP = DataUtil.ObjectToStringTryParse(dr["NOMBRE_FAP"]).Trim().ToUpper();
                        obj_T_Genm_Fap.TOTAL_REGISTRO = DataUtil.ObjectToIntTryParse(dr["TOTAL_REGISTRO"]);
                        obj_T_Genm_Fap.TOTAL_REGISTRO_PROCESS = DataUtil.ObjectToIntTryParse(dr["TOTAL_REGISTRO_PROCESS"]);
                        obj_T_Genm_Fap.TOTAL_ERROR = DataUtil.ObjectToIntTryParse(dr["TOTAL_ERROR"]);
                        l_T_Genm_Fap.Add(obj_T_Genm_Fap);
                    }

                    List<T_GEND_FAP_ERROR> l_T_Gend_Fap_Error = new List<T_GEND_FAP_ERROR>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_FAP_ERROR o_T_Gend_Fap_Error = new T_GEND_FAP_ERROR();
                        o_T_Gend_Fap_Error.XID_FAP_ERROR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_FAP_ERROR"]), VariablesWeb.AuthKey);
                        o_T_Gend_Fap_Error.XID_FAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_FAP"]), VariablesWeb.AuthKey);
                        o_T_Gend_Fap_Error.DESCRIPCION_ERROR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ERROR"]).Trim().ToUpper();
                        o_T_Gend_Fap_Error.NUM_HISTORIA_CLINICA = DataUtil.ObjectToStringTryParse(dr["NUM_HISTORIA_CLINICA"]).Trim().ToUpper();
                        o_T_Gend_Fap_Error.NUM_REGISTRO = DataUtil.ObjectToIntTryParse(dr["NUM_REGISTRO"]);
                        l_T_Gend_Fap_Error.Add(o_T_Gend_Fap_Error);
                    }
                    o_TGENM_FAP.l_T_Gend_Fap_Error = l_T_Gend_Fap_Error;

                    StringBuilder StrHtml = new StringBuilder();
                    
                    StrHtml.Append("<div class='table-responsive' >");                    
                    StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                    StrHtml.Append("<thead>");
                    StrHtml.Append("<tr>");
                    StrHtml.Append("<th colspan='4'>RESULTADOS DEL PROCESO</th>");   
                    StrHtml.Append("</tr>");
                    StrHtml.Append("<tr>");
                    StrHtml.Append("<th>Archivo</th>");                    
                    StrHtml.Append("<th>T. Registros</th>");
                    StrHtml.Append("<th>T. Procesados</th>");
                    StrHtml.Append("<th>T. Errores</th>");
                    StrHtml.Append("</tr>");
                    StrHtml.Append("</thead>");
                    StrHtml.Append("<tbody>");

                    foreach (T_GENM_FAP o_T_Genm_Fap in l_T_Genm_Fap)
                    {                        
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<td>" + o_T_Genm_Fap.NOMBRE_FAP + "</td>");
                        StrHtml.Append("<td>" + o_T_Genm_Fap.TOTAL_REGISTRO + "</td>");
                        StrHtml.Append("<td>" + o_T_Genm_Fap.TOTAL_REGISTRO_PROCESS + "</td>");
                        StrHtml.Append("<td>" + o_T_Genm_Fap.TOTAL_ERROR + "</td>");  
                        StrHtml.Append("</tr>");
                    }

                    StrHtml.Append("</tbody>");
                    StrHtml.Append("</table>");
                    StrHtml.Append("</div>");

                    if (l_T_Gend_Fap_Error.Count > 0)
                    {
                        StrHtml.Append("<div class='table-responsive' >");  
                        StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                        StrHtml.Append("<thead>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th colspan='2'>ERRORES EN EL PROCESO</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th>Número de Registros</th>");
                        StrHtml.Append("<th>Descripción del Error</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("</thead>");
                        StrHtml.Append("<tbody>");

                        foreach (T_GEND_FAP_ERROR o_T_Gend_Fap_Error in o_TGENM_FAP.l_T_Gend_Fap_Error)
                        {
                            StrHtml.Append("<tr>");
                            StrHtml.Append("<td>" + o_T_Gend_Fap_Error.NUM_REGISTRO + "</td>");
                            StrHtml.Append("<td>" + o_T_Gend_Fap_Error.DESCRIPCION_ERROR + "</td>");
                            StrHtml.Append("</tr>");
                        }

                        StrHtml.Append("</tbody>");
                        StrHtml.Append("</table>");
                        StrHtml.Append("</div>");

                    }

                    return StrHtml;
                }
            }
        }


        public StringBuilder prd_mail_evaluacion_medica(T_GENM_FAP o_TGENM_FAP, string nombreLocal)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_mail_evaluacion_medica", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Fap", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_TGENM_FAP.XID_FAP, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("Out_Procesados_eval_medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Errores_eval_medica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_FAP> l_T_Genm_Fap = new List<T_GENM_FAP>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_FAP obj_T_Genm_Fap = new T_GENM_FAP();
                        obj_T_Genm_Fap.ID_FAP = 0;
                        obj_T_Genm_Fap.XID_FAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_FAP"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Fap.NOMBRE_FAP = DataUtil.ObjectToStringTryParse(dr["NOMBRE_FAP"]).Trim().ToUpper();
                        obj_T_Genm_Fap.TOTAL_REGISTRO = DataUtil.ObjectToIntTryParse(dr["TOTAL_REGISTRO"]);
                        obj_T_Genm_Fap.TOTAL_REGISTRO_PROCESS = DataUtil.ObjectToIntTryParse(dr["TOTAL_REGISTRO_PROCESS"]);
                        obj_T_Genm_Fap.TOTAL_ERROR = DataUtil.ObjectToIntTryParse(dr["TOTAL_ERROR"]);
                        obj_T_Genm_Fap.XLOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]).Trim().ToUpper();
                        l_T_Genm_Fap.Add(obj_T_Genm_Fap);
                    }

                    List<T_GEND_FAP_ERROR> l_T_Gend_Fap_Error = new List<T_GEND_FAP_ERROR>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GEND_FAP_ERROR o_T_Gend_Fap_Error = new T_GEND_FAP_ERROR();
                        o_T_Gend_Fap_Error.XID_FAP_ERROR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_FAP_ERROR"]), VariablesWeb.AuthKey);
                        o_T_Gend_Fap_Error.XID_FAP = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_FAP"]), VariablesWeb.AuthKey);
                        o_T_Gend_Fap_Error.DESCRIPCION_ERROR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ERROR"]).Trim().ToUpper();
                        o_T_Gend_Fap_Error.NUM_HISTORIA_CLINICA = DataUtil.ObjectToStringTryParse(dr["NUM_HISTORIA_CLINICA"]).Trim().ToUpper();
                        o_T_Gend_Fap_Error.NUM_REGISTRO = DataUtil.ObjectToIntTryParse(dr["NUM_REGISTRO"]);
                        l_T_Gend_Fap_Error.Add(o_T_Gend_Fap_Error);
                    }
                    o_TGENM_FAP.l_T_Gend_Fap_Error = l_T_Gend_Fap_Error;


                    StringBuilder MailBody = new StringBuilder();

                    MailBody.Append("<table border>");
                    MailBody.Append("<thead>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='5'>REGISTRO DE EVALUACIONES MÉDICAS</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='5'>"+ nombreLocal + "</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='5'>&nbsp;</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='5'>&nbsp;</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='5'>RESULTADOS DEL PROCESO</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th>Nombre del Archivo</th>");
                    MailBody.Append("<th>Total Registros</th>");
                    MailBody.Append("<th>Total Procesados</th>");
                    MailBody.Append("<th>Total Errores</th>");
                    MailBody.Append("<th>Usuario</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("</thead>");
                    MailBody.Append("<tbody>");

                    foreach (T_GENM_FAP o_T_Genm_Fap in l_T_Genm_Fap)
                    {
                        MailBody.Append("<tr>");
                        MailBody.Append("<td>" + o_T_Genm_Fap.NOMBRE_FAP + "</td>");
                        MailBody.Append("<td align='center'>" + o_T_Genm_Fap.TOTAL_REGISTRO + "</td>");
                        MailBody.Append("<td align='center'>" + o_T_Genm_Fap.TOTAL_REGISTRO_PROCESS + "</td>");
                        MailBody.Append("<td align='center'>" + o_T_Genm_Fap.TOTAL_ERROR + "</td>");
                        MailBody.Append("<td align='center'>" + o_T_Genm_Fap.XLOGIN + "</td>");
                        MailBody.Append("</tr>");
                    }

                    MailBody.Append("</tbody>");
                    MailBody.Append("</table>");

                    MailBody.Append("<br>");
                    MailBody.Append("<br>");
                    if (l_T_Gend_Fap_Error.Count > 0)
                    {
                        MailBody.Append("<table >");
                        MailBody.Append("<thead>");
                        MailBody.Append("<tr>");
                        MailBody.Append("<th colspan='3'>ERRORES EN EL PROCESO</th>");
                        MailBody.Append("</tr>");
                        MailBody.Append("<tr>");
                        MailBody.Append("<th>Número de Registros</th>");
                        MailBody.Append("<th>Descripción del Error</th>");
                        MailBody.Append("<th>PACHL</th>");
                        MailBody.Append("</tr>");
                        MailBody.Append("</thead>");
                        MailBody.Append("<tbody>");

                        foreach (T_GEND_FAP_ERROR o_T_Gend_Fap_Error in o_TGENM_FAP.l_T_Gend_Fap_Error)
                        {
                            MailBody.Append("<tr>");
                            MailBody.Append("<td align='center' >" + o_T_Gend_Fap_Error.NUM_REGISTRO + "</td>");
                            MailBody.Append("<td align='center' >" + o_T_Gend_Fap_Error.DESCRIPCION_ERROR + "</td>");
                            MailBody.Append("<td align='center' >" + o_T_Gend_Fap_Error.NUM_HISTORIA_CLINICA + "</td>");
                            MailBody.Append("</tr>");
                        }

                        MailBody.Append("</tbody>");
                        MailBody.Append("</table>");

                    }
                    MailBody.Append("<br>");
                    MailBody.Append("<br>");
                    MailBody.Append("<b>DIRECCIÓN GENERAL DE AERONAÚTICA CIVIL</b>");

                    cn.Close();
                    return MailBody;
                }
            }
        }

        public StringBuilder prd_mail_evaluacion_medica_no_apto(string XCODIGO, string nombreLocal)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_mail_eval_medica_no_apto", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_X_Code", OracleDbType.Varchar2, ParameterDirection.Input).Value = XCODIGO;
                    cmd.Parameters.Add("Out_eval_medica_No_Apto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    var valido = false;
                    StringBuilder MailBody = new StringBuilder();

                    MailBody.Append("<table border=1>");
                    MailBody.Append("<thead>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='7'>REGISTRO DE EVALUACIONES MÉDICAS NO APTO</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='7'>" + nombreLocal + "</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th colspan='7'>RESULTADOS DEL PROCESO</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("<tr>");
                    MailBody.Append("<th>PACIENTE</th>");
                    MailBody.Append("<th>TIPO LICENCIA</th>");
                    MailBody.Append("<th>TIPO EVALUACIÓN</th>");
                    MailBody.Append("<th>CLASE</th>");
                    MailBody.Append("<th>RESULTADO</th>");
                    MailBody.Append("<th>FECHA CARGA</th>");
                    MailBody.Append("</tr>");
                    MailBody.Append("</thead>");
                    MailBody.Append("<tbody>");

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        valido = true;
                        MailBody.Append("<tr>");
                        MailBody.Append("<td>" + DataUtil.ObjectToString(dr["PACIENTE"]) + "</td>");
                        MailBody.Append("<td align='center'>" + DataUtil.ObjectToString(dr["TIPO_LICENCIA"]) + "</td>");
                        MailBody.Append("<td align='center'>" + DataUtil.ObjectToString(dr["TIPO_EVALUACION"]) + "</td>");
                        MailBody.Append("<td align='center'>" + DataUtil.ObjectToString(dr["CLASE"]) + "</td>");
                        MailBody.Append("<td align='center'>" + DataUtil.ObjectToString(dr["RESULTADO"]) + "</td>");
                        MailBody.Append("<td align='center'>" + DataUtil.ObjectToString(dr["FECHA_CARGA"]) + "</td>");
                        MailBody.Append("</tr>");
                    }

                    MailBody.Append("</tbody>");
                    MailBody.Append("</table>");

                    MailBody.Append("<br>");
                    MailBody.Append("<br>");
                    MailBody.Append("<b>DIRECCIÓN GENERAL DE AERONAÚTICA CIVIL</b>");

                    cn.Close();

                    if (!valido)
                    {
                        return new StringBuilder();
                    }

                    return MailBody;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_mail_eval_medico()
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_mail_eval_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("Out_Cur_Email_Eval_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_T_Genm_Usuario = new T_GENM_USUARIO();
                        o_T_Genm_Usuario.LOGIN = dr["LOGIN"].ToString();
                        l_T_Genm_Usuario.Add(o_T_Genm_Usuario);
                    }

                    cn.Close();
                    return l_T_Genm_Usuario;
                }
            }
        }


        public List<T_GENM_CONTACTO> prd_lista_contacto_emp(string XID_RES_EVAL_EXAMEN)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_EVALUACION_MEDICA_LIC.prd_lista_contacto_emp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Res_Eval_Examen", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_RES_EVAL_EXAMEN.ToString().Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Contacto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_CONTACTO> l_T_Genm_Contacto = new List<T_GENM_CONTACTO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_CONTACTO o_T_Genm_Contacto = new T_GENM_CONTACTO();
                        o_T_Genm_Contacto.CORREO = DataUtil.ObjectToString(dr["CORREO"]);

                        l_T_Genm_Contacto.Add(o_T_Genm_Contacto);
                    }

                    cn.Close();

                    return l_T_Genm_Contacto;
                }
            }
        }
    }
}
