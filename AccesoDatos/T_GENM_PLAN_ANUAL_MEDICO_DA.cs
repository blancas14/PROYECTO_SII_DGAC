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
    public class T_GENM_PLAN_ANUAL_MEDICO_DA : BaseConexion
    {
        public T_GENM_PLAN_ANUAL_MEDICO prd_get_data_plan_anual(T_GENM_PLAN_ANUAL_MEDICO o_Plan_Anual)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_data_plan_anual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Plan_Anual.XID_PLAN_MEDICO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Anual.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Plan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Medico", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_ANUAL_MEDICO Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Plan_Anual.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(dr["ID_PLAN_MEDICO"].ToString(), VariablesWeb.AuthKey);
                        Plan_Anual.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        Plan_Anual.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        Plan_Anual.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString(), VariablesWeb.AuthKey);
                        Plan_Anual.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]);
                        Plan_Anual.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
                        o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Convert.ToInt32(dr["ID_PERSONA_JURIDICA"].ToString().Trim());
                        o_TGENM_PERSONA_JURIDICA.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        l_GENM_PERSONA_JURIDICA.Add(o_TGENM_PERSONA_JURIDICA);
                    }
                    Plan_Anual.l_T_Genm_Persona_Juridica = l_GENM_PERSONA_JURIDICA;

                    List<T_MAE_EST_PLAN_ANUAL_MEDICO> l_Estado_Anual = new List<T_MAE_EST_PLAN_ANUAL_MEDICO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_EST_PLAN_ANUAL_MEDICO o_ESTADO_ANUAL = new T_MAE_EST_PLAN_ANUAL_MEDICO();
                        o_ESTADO_ANUAL.ID_EST_PLAN_ANUAL_MEDICO = DataUtil.ObjectToIntTryParse(dr["ID_EST_PLAN_ANUAL_MEDICO"]);
                        o_ESTADO_ANUAL.XID_EST_PLAN_ANUAL_MEDICO = CShrapEncryption.EncryptString(dr["ID_EST_PLAN_ANUAL_MEDICO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ESTADO_ANUAL.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Estado_Anual.Add(o_ESTADO_ANUAL);
                    }
                    Plan_Anual.l_T_Mae_Estado_Plan_Anual_Medico = l_Estado_Anual;

                    List<T_GENM_PERSONA_NATURAL> l_Persona = new List<T_GENM_PERSONA_NATURAL>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();
                        o_Persona.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_Persona.XPERSONANATURAL = CShrapEncryption.EncryptString(dr["ID_PERSONA_NATURAL"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Persona.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_MEDICO"]);
                        l_Persona.Add(o_Persona);
                    }
                    Plan_Anual.l_T_Genm_Persona_Natural = l_Persona;

                    cn.Close();

                    return Plan_Anual;
                }
            }
        }

        public StringBuilder prd_get_plan_anual_medico(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_get_plan_anual_medico", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual.XID_PLAN_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual.ID_AERODROMO;
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Anual_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual.ID_EST_PLAN_ANUAL_MEDICO;
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("Out_Cur_Plan_Anual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Anual.CANT_INSPECCION = DataUtil.ObjectToIntTryParse(cmd.Parameters[0].Value.ToString());
                    

                    List<T_GENM_PLAN_ANUAL_MEDICO> l_T_Genm_Plan_Medico= new List<T_GENM_PLAN_ANUAL_MEDICO>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_ANUAL_MEDICO obj_T_Genm_Plan_Medico = new T_GENM_PLAN_ANUAL_MEDICO();
                        obj_T_Genm_Plan_Medico.ID_PLAN_ANUAL_MEDICO = 0;
                        obj_T_Genm_Plan_Medico.XID_PLAN_ANUAL_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_ANUAL_MEDICO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_MEDICO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_EST_PLAN_ANUAL_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_EST_PLAN_ANUAL_MEDICO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        obj_T_Genm_Plan_Medico.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        obj_T_Genm_Plan_Medico.XID_TIPO_INSPECCION_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION_MEDICO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.XID_AERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Medico.ASIGNADO = 0;
                        l_T_Genm_Plan_Medico.Add(obj_T_Genm_Plan_Medico);
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Anual.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_INSPECCION_MEDICO> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION_MEDICO>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION_MEDICO o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION_MEDICO();
                        o_T_Mae_Tipo_Inspeccion.XID_TIPO_INSPECCION_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION_MEDICO"]), VariablesWeb.AuthKey);                                                                        
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Inspeccion.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Anual.l_T_Mae_Tipo_Inspeccion_Medico = l_T_Mae_Tipo_Inspeccion;
                                       

                    StringBuilder StrHtml = new StringBuilder();
                    int ContadoTotal = 0;

                    StrHtml.Append("<div class='table-responsive' >");
                    StrHtml.Append("<input type='hidden' id='hdCantidadPorAprobar' value='" + o_T_Genm_Plan_Anual.CANT_INSPECCION.ToString().Trim() + "' />");
                    StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                    StrHtml.Append("<thead>");
                    StrHtml.Append("<tr>");
                    StrHtml.Append("<th>Meses</th>");

                    foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Anual.l_T_Mae_Mes)
                    {
                        StrHtml.Append("<th data-month='" + o_T_Mae_Mes.XMES + "' > " + o_T_Mae_Mes.DESCRIPCION.ToUpper() + " </th>");
                    }
                    StrHtml.Append("<th>Total</th>");
                    StrHtml.Append("</tr>");
                    StrHtml.Append("</thead>");
                    StrHtml.Append("<tbody>");

                    foreach (T_MAE_TIPO_INSPECCION_MEDICO o_T_Mae_Tipo_Inspeccion in o_T_Genm_Plan_Anual.l_T_Mae_Tipo_Inspeccion_Medico)
                    {
                        string[] ArrayIndexTipoInspeccion = o_T_Mae_Tipo_Inspeccion.XID_TIPO_INSPECCION_MEDICO.Split('^');

                        StrHtml.Append("<tr>");
                        StrHtml.Append("<td style=' background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'>" + o_T_Mae_Tipo_Inspeccion.DESCRIPCION + "</td>");

                        int contador = 0;
                        foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Anual.l_T_Mae_Mes)
                        {
                            int total = l_T_Genm_Plan_Medico.Where(item => item.XID_TIPO_INSPECCION_MEDICO == ArrayIndexTipoInspeccion[0]
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0).Count();
                            StrHtml.Append("<td " + (total > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " class='objectDataProgramado' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XID_TIPO_INSPECCION_MEDICO + "' > "
                                                      + "<div class='input-group inputNumber' style='display:none;width: 80px;'>"
                                                      + "<input data-empresa='" + o_T_Genm_Plan_Anual.XID_PERSONA_JURIDICA
                                                            + "' data-giro='" + o_T_Genm_Plan_Anual.XID_GIRO
                                                            + "' data-habilitacion='" + o_T_Genm_Plan_Anual.XID_HABILITACION
                                                            + "' data-aerodromo='" + o_T_Genm_Plan_Anual.ID_AERODROMO
                                                            + "' data-month='" + o_T_Mae_Mes.XMES
                                                            + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XID_TIPO_INSPECCION_MEDICO
                                                            + "' style='width:56px;' type='number' min='0' max='99' class='form-control inputInspecciones' value='" + total.ToString() + "' />"

                                                      + "<div class='input-group-btn '>"
                                                      + "<button type='button' style='width: 31px;' class='btn btn-default InspeccionesProgramadasMes'"
                                                            + "  data-month='" + o_T_Mae_Mes.XMES
                                                            + "'  data-empresa='" + o_T_Genm_Plan_Anual.XID_PERSONA_JURIDICA
                                                            + "' data-giro='" + o_T_Genm_Plan_Anual.XID_GIRO
                                                            + "' data-habilitacion='" + o_T_Genm_Plan_Anual.XID_HABILITACION
                                                            + "' data-aerodromo='" + o_T_Genm_Plan_Anual.ID_AERODROMO
                                                            + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XID_TIPO_INSPECCION_MEDICO
                                                            + "'><i class='glyphicon glyphicon-search'></i></button>"
                                                      + "</div></div>"
                                                      + "<div class='divDetail'>" + total.ToString() + "</div> </td>");
                            contador = contador + total;

                            l_T_Genm_Plan_Medico.Where(item => item.XID_TIPO_INSPECCION_MEDICO == ArrayIndexTipoInspeccion[0]
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0
                                                                                    )
                                                       .ToList()
                                                       .ForEach(item => item.ASIGNADO = 1);


                        }

                        StrHtml.Append("<td " + (contador > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " >" + contador.ToString() + "</td>");
                        ContadoTotal = ContadoTotal + contador;

                        //if (flgCoordinador)
                        //{
                        //    StrHtml.Append("<td>"
                        //                    + (contador > 0 ? "<span data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XID_TIPO_INSPECCION_MEDICO + "' class='glyphicon glyphicon-remove-circle btnDesaprobacionMasivaInspeccion'></span>" : "")
                        //                    + "</td>");
                        //}

                        StrHtml.Append("</tr>");
                    }

                    StrHtml.Append("<tr>");
                    StrHtml.Append("<td colspan='13'></td>");

                    StrHtml.Append("<td> " + ContadoTotal + " </td>");
                    StrHtml.Append("</tr>");

                    StrHtml.Append("</tbody>");
                    StrHtml.Append("</table>");

                    return StrHtml;
                }
            }
        }

        public Dictionary<string, object> prd_reg_plan_anual_cont_ds(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS, int Cantidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_reg_plan_anual_cont_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Est_Plan_Anual_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_EST_PLAN_ANUAL_MEDICO);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_TIPO_INSPECCION_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = string.Empty;
                    cmd.Parameters.Add("In_Id_Plan_Anual_Reprogramado", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Anual_PS.FLG_PLANIFICADO).ToString();
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Anual_PS.FLG_CUMPLIDO).ToString();
                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = Cantidad;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Anual_PS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.FEC_REG;
                    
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

        public Dictionary<string, object> prd_reg_plan_anual_ds(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_reg_plan_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_MES);
                    cmd.Parameters.Add("In_Id_Est_Plan_Anual_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_EST_PLAN_ANUAL_MEDICO);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_TIPO_INSPECCION_MEDICO);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_PERSONA_NATURAL);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = string.Empty;
                    cmd.Parameters.Add("In_Id_Plan_Anual_Reprogramado", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Anual_PS.FLG_PLANIFICADO).ToString();
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Anual_PS.FLG_CUMPLIDO).ToString();
                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.CANT_INSPECCION;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Anual_PS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.FEC_REG;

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

        public List<T_GENM_PLAN_ANUAL_MEDICO> prd_lista_plan_anual_mes_ds(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Medico, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_lista_plan_anual_mes_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Medico.XID_PLAN_MEDICO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Medico.XID_PLAN_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Medico.XID_GIRO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Medico.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Medico.XID_HABILITACION.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Medico.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Medico.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Medico.XID_PERSONA_JURIDICA.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Medico.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Medico.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Medico.XID_MES.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Medico.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Medico.XID_TIPO_INSPECCION_MEDICO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Medico.XID_TIPO_INSPECCION_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Anual", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Medico.ID_EST_PLAN_ANUAL_MEDICO);
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PLAN_ANUAL_MEDICO> l_T_Genm_Plan_Anual_Medico = new List<T_GENM_PLAN_ANUAL_MEDICO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Medico = new T_GENM_PLAN_ANUAL_MEDICO();
                        o_T_Genm_Plan_Medico.TotalVirtual = Convert.ToInt32(cmd.Parameters[0].Value.ToString().Trim());
                        o_T_Genm_Plan_Medico.ID_PLAN_ANUAL_MEDICO = 0;
                        o_T_Genm_Plan_Medico.XID_PLAN_ANUAL_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_ANUAL_MEDICO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Medico.XID_PLAN_MEDICO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_MEDICO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Medico.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_T_Genm_Plan_Medico.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MES"]);
                        o_T_Genm_Plan_Medico.DESCRIPCION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]);
                        o_T_Genm_Plan_Medico.DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESTADO"]);
                        o_T_Genm_Plan_Medico.OBSERVACION = DataUtil.ObjectToStringTryParse(dr["OBSERVACION"]);
                        o_T_Genm_Plan_Medico.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_T_Genm_Plan_Medico.ESTADO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["ESTADO_INSPECCION"]);

                        l_T_Genm_Plan_Anual_Medico.Add(o_T_Genm_Plan_Medico);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Anual_Medico;
                }
            }
        }

        public Dictionary<string, object> prd_act_estado_plan_anual(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_act_estado_plan_anual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Anual_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_ANUAL_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_ESTADO_PLAN);
                    cmd.Parameters.Add("In_Id_Est_Plan_Anual_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_EST_PLAN_ANUAL_MEDICO);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_MES);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Anual_PS.OBSERVACION).ToUpper();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.FEC_REG;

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

        public Dictionary<string, object> prd_aprueba_plan_masivo(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_aprueba_plan_masivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_MEDICO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Est_Plan_Anual_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_EST_PLAN_ANUAL_MEDICO);
                    cmd.Parameters.Add("In_Id_Estado_Plan", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Anual_PS.ID_ESTADO_PLAN);
                    cmd.Parameters.Add("In_Id_Plan_Anual_Medico", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_PLAN_ANUAL_MEDICO;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.FEC_ACT;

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

        public List<T_GENM_USUARIO> prd_send_correo(T_GENM_PLAN_ANUAL_MEDICO o_T_Genm_Plan_Anual_Medico)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION_MEDICO.prd_send_correo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Persona_Natural", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_Medico.ID_PERSONA_NATURAL;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_Medico.ID_CARGO;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_USUARIO o_T_Genm_Usuario = new T_GENM_USUARIO();
                        o_T_Genm_Usuario.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_NATURAL"]);
                        o_T_Genm_Usuario.ID_CARGO = DataUtil.ObjectToIntTryParse(dr["ID_CARGO"]);
                        o_T_Genm_Usuario.LOGIN = dr["LOGIN"].ToString();
                        l_T_Genm_Usuario.Add(o_T_Genm_Usuario);
                    }

                    cn.Close();
                    return l_T_Genm_Usuario;
                }
            }
        }

    }
}
