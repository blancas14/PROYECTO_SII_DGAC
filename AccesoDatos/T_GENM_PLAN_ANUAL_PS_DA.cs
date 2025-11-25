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
    public class T_GENM_PLAN_ANUAL_PS_DA : BaseConexion
    {
        public T_GENM_PLAN_ANUAL_PS prd_get_data_plan_anual(T_GENM_PLAN_ANUAL_PS o_Plan_Anual)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_data_plan_anual", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Plan_Anual.XID_PLAN_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_Plan_Anual.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Estado_Plan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Inspector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    T_GENM_PLAN_ANUAL_PS Plan_Prueba_Seguridad = new T_GENM_PLAN_ANUAL_PS();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        Plan_Prueba_Seguridad.XID_PLAN_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_PLAN_PRUEBA_SEGURIDAD"].ToString(), VariablesWeb.AuthKey);
                        Plan_Prueba_Seguridad.ID_COORDINACION_TECNICA = Convert.ToInt32(dr["ID_COORDINACION_TECNICA"]);
                        Plan_Prueba_Seguridad.ID_ANO = Convert.ToInt32(dr["ID_ANO"]);
                        Plan_Prueba_Seguridad.XID_ANO = CShrapEncryption.EncryptString(dr["ID_ANO"].ToString(), VariablesWeb.AuthKey);
                        Plan_Prueba_Seguridad.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]);
                        Plan_Prueba_Seguridad.FLG_ESTADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_ESTADO"]));
                    }

                    List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_CIUDAD o_TGENM_CIUDAD = new T_GENM_CIUDAD();
                        o_TGENM_CIUDAD.ID_CIUDAD = 0;
                        o_TGENM_CIUDAD.XID_CIUDAD = Convert.ToInt32(dr["ID_CIUDAD"].ToString().Trim());
                        o_TGENM_CIUDAD.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_PAIS"].ToString().Trim(), VariablesWeb.AuthKey) +
                                                "^" + CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_TGENM_CIUDAD.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        l_GENM_CIUDAD.Add(o_TGENM_CIUDAD);
                    }
                    Plan_Prueba_Seguridad.l_T_Genm_Ciudad = l_GENM_CIUDAD;

                    List<T_MAE_ESTADO_PRUEBA_SEGURIDAD> l_Estado_Prueba = new List<T_MAE_ESTADO_PRUEBA_SEGURIDAD>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_ESTADO_PRUEBA_SEGURIDAD o_ESTADO_PRUEBA = new T_MAE_ESTADO_PRUEBA_SEGURIDAD();
                        o_ESTADO_PRUEBA.ID_ESTADO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_ESTADO_PRUEBA_SEGURIDAD"]);
                        o_ESTADO_PRUEBA.XID_ESTADO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(dr["ID_ESTADO_PRUEBA_SEGURIDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_ESTADO_PRUEBA.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Estado_Prueba.Add(o_ESTADO_PRUEBA);
                    }
                    Plan_Prueba_Seguridad.l_T_Mae_Estado_Prueba = l_Estado_Prueba;

                    List<T_GENM_INSPECTOR> l_Inspector = new List<T_GENM_INSPECTOR>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_INSPECTOR o_Inspector = new T_GENM_INSPECTOR();
                        o_Inspector.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_Inspector.XIDINSPECTOR = CShrapEncryption.EncryptString(dr["ID_INSPECTOR"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_Inspector.XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        l_Inspector.Add(o_Inspector);
                    }
                    Plan_Prueba_Seguridad.l_T_Genm_Inspector = l_Inspector;

                    cn.Close();

                    return Plan_Prueba_Seguridad;
                }
            }
        }

        public StringBuilder prd_get_plan_anual_ps(T_GENM_PLAN_ANUAL_PS o_Plan_Anual, string PersonaJuridica = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_get_plan_anual_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_Plan_Anual.XID_PLAN_PRUEBA_SEGURIDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Plan_Anual.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Plan_Anual.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_Plan_Anual.XID_HABILITACION;
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Plan_Anual.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_Plan_Anual.XID_CIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_PS", OracleDbType.Int32, ParameterDirection.Input).Value = o_Plan_Anual.ID_ESTADO_PRUEBA_SEGURIDAD;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_Plan_Anual.ID_INSPECTOR;
                    cmd.Parameters.Add("Out_Cur_Plan_Anual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Prueba", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PLAN_ANUAL_PS> l_T_Genm_Plan_Anual_PS = new List<T_GENM_PLAN_ANUAL_PS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_ANUAL_PS obj_T_Genm_Plan_Anual_PS = new T_GENM_PLAN_ANUAL_PS();
                        obj_T_Genm_Plan_Anual_PS.ID_PLAN_ANUAL_PS = 0;
                        obj_T_Genm_Plan_Anual_PS.XID_PLAN_ANUAL_PS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_ANUAL_PS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.XID_PLAN_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_PRUEBA_SEGURIDAD"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);                        
                        obj_T_Genm_Plan_Anual_PS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.XID_ESTADO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PRUEBA_SEGURIDAD"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        obj_T_Genm_Plan_Anual_PS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        obj_T_Genm_Plan_Anual_PS.XID_TIPO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_PRUEBA_SEGURIDAD"]), VariablesWeb.AuthKey);                        
                        obj_T_Genm_Plan_Anual_PS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.XID_CIUDAD = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_CIUDAD"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Anual_PS.ASIGNADO = 0;                        
                        l_T_Genm_Plan_Anual_PS.Add(obj_T_Genm_Plan_Anual_PS);
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_Plan_Anual.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_T_Mae_Tipo_Prueba = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_PRUEBA_SEGURIDAD o_T_Mae_Tipo_Prueba = new T_MAE_TIPO_PRUEBA_SEGURIDAD();
                        o_T_Mae_Tipo_Prueba.XID_TIPO_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_PRUEBA_SEGURIDAD"]), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Prueba.ID_TIPO_PRUEBA_SEGURIDAD = DataUtil.ObjectToIntTryParse(dr["ID_TIPO_PRUEBA_SEGURIDAD"]);
                        o_T_Mae_Tipo_Prueba.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Prueba.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Prueba.ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]);
                        o_T_Mae_Tipo_Prueba.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        l_T_Mae_Tipo_Prueba.Add(o_T_Mae_Tipo_Prueba);
                    }
                    o_Plan_Anual.l_T_Mae_Tipo_Prueba_Seguridad = l_T_Mae_Tipo_Prueba;

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA objPlanRuta = new T_GENM_PERSONA_JURIDICA();
                        objPlanRuta.XPERSONAJURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        objPlanRuta.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]).Trim();
                        l_T_Genm_Persona_Juridica.Add(objPlanRuta);
                    }

                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_GENM_GIRO objPlanRuta = new T_GENM_GIRO();
                        objPlanRuta.XGIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        objPlanRuta.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim();
                        l_T_Genm_Giro.Add(objPlanRuta);
                    }

                    List<T_GENM_HABILITACION> l_T_Genm_Habilitacion = new List<T_GENM_HABILITACION>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_GENM_HABILITACION objPlanRuta = new T_GENM_HABILITACION();
                        objPlanRuta.XHABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        objPlanRuta.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim();
                        l_T_Genm_Habilitacion.Add(objPlanRuta);
                    }

                    StringBuilder StrHtmlTotal = new StringBuilder();
                    StringBuilder StrHtml = new StringBuilder();
                    int ContadoTotal = 0;

                    var objLista = PersonaJuridica.Split(',');

                    foreach (var cantFuerza in objLista)
                    {
                        ContadoTotal = 0;
                        StrHtml.Clear();

                        var arrayCantFuerza = cantFuerza.Split('^');

                        string descripcionRazonSocial = l_T_Genm_Persona_Juridica.Where(p => p.XPERSONAJURIDICA == arrayCantFuerza[0].ToString()).FirstOrDefault().RAZON_SOCIAL;
                        string descripcionGiro = l_T_Genm_Giro.Where(p => p.XGIRO == arrayCantFuerza[1].ToString()).FirstOrDefault().DESCRIPCION;
                        string descripcionHabilitacion = l_T_Genm_Habilitacion.Where(p => p.XHABILITACION == arrayCantFuerza[2].ToString()).FirstOrDefault().DESCRIPCION;

                        StrHtml.Append("<div class='table-responsive' >");                        
                        StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                        StrHtml.Append("<thead>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th colspan='14'>" + descripcionRazonSocial + " GIRO: " + descripcionGiro + " - " + (descripcionHabilitacion.Trim().Equals(string.Empty) ? string.Empty : descripcionHabilitacion) + "</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th>Meses</th>");

                        foreach (T_MAE_MES o_T_Mae_Mes in o_Plan_Anual.l_T_Mae_Mes)
                        {
                            StrHtml.Append("<th data-month='" + o_T_Mae_Mes.XMES + "' > " + o_T_Mae_Mes.DESCRIPCION.ToUpper() + " </th>");
                        }
                        StrHtml.Append("<th>Total</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("</thead>");
                        StrHtml.Append("<tbody>");
                                                
                        foreach (T_MAE_TIPO_PRUEBA_SEGURIDAD o_T_Mae_Tipo_Inspeccion in o_Plan_Anual.l_T_Mae_Tipo_Prueba_Seguridad.Where(p => p.XID_GIRO == arrayCantFuerza[1]))
                        {
                            string[] ArrayIndexTipoInspeccion = o_T_Mae_Tipo_Inspeccion.XID_TIPO_PRUEBA_SEGURIDAD.Split('^');

                            StrHtml.Append("<tr>");
                            StrHtml.Append("<td style=' background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'>" + o_T_Mae_Tipo_Inspeccion.DESCRIPCION + "</td>");

                            int contador = 0;
                            foreach (T_MAE_MES o_T_Mae_Mes in o_Plan_Anual.l_T_Mae_Mes)
                            {
                                int total = l_T_Genm_Plan_Anual_PS.Where(item => item.XID_TIPO_PRUEBA_SEGURIDAD == o_T_Mae_Tipo_Inspeccion.XID_TIPO_PRUEBA_SEGURIDAD
                                    //&& item.XID_GIRO == o_T_Mae_Tipo_Inspeccion.XID_GIRO
                                                                                        && item.XID_GIRO == arrayCantFuerza[1].ToString()
                                                                                        && item.XID_HABILITACION == arrayCantFuerza[2].ToString()
                                                                                        && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                        && item.XID_PERSONA_JURIDICA == arrayCantFuerza[0]
                                                                                        && item.ASIGNADO == 0).Count();
                                StrHtml.Append("<td " + (total > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " class='objectDataProgramado' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XID_TIPO_PRUEBA_SEGURIDAD + "' > "
                                                      + "<div class='input-group inputNumber' style='display:none;width: 80px;'>"
                                                      + "<input data-ciudad='" + o_Plan_Anual.XID_CIUDAD
                                                            + "' data-empresa='" + arrayCantFuerza[0]
                                                            + "' data-giro='" + arrayCantFuerza[1]
                                                            + "' data-habilitacion='" + arrayCantFuerza[2]
                                                            + "' data-month='" + o_T_Mae_Mes.XMES
                                                            + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XID_TIPO_PRUEBA_SEGURIDAD
                                                            + "' style='width:56px;' type='number' min='0' max='99' class='form-control inputInspecciones' value='" + total.ToString() + "' />"

                                                      + "<div class='input-group-btn '>"
                                                      + "<button type='button' style='width: 31px;' class='btn btn-default InspeccionesProgramadasMes'"
                                                            + "  data-month='" + o_T_Mae_Mes.XMES
                                                            + "'  data-empresa='" + arrayCantFuerza[0]
                                                            + "' data-giro='" + arrayCantFuerza[1]
                                                            + "' data-habilitacion='" + arrayCantFuerza[2]
                                                            + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XID_TIPO_PRUEBA_SEGURIDAD
                                                            + "' data-ciudad='" + o_Plan_Anual.XID_CIUDAD
                                                            + "'><i class='glyphicon glyphicon-search'></i></button>"
                                                      + "</div></div>"
                                                      + "<div class='divDetail'>" + total.ToString() + "</div> </td>");
                                contador = contador + total;

                                l_T_Genm_Plan_Anual_PS.Where(item => item.XID_TIPO_PRUEBA_SEGURIDAD == o_T_Mae_Tipo_Inspeccion.XID_TIPO_PRUEBA_SEGURIDAD
                                                                                        && item.XID_GIRO == arrayCantFuerza[1]
                                                                                        && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                        && item.XID_PERSONA_JURIDICA == arrayCantFuerza[0]
                                                                                        && item.XID_HABILITACION == arrayCantFuerza[2]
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
                            //                    + (contador > 0 ? "<span data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                            //                    + "' data-empresa='" + arrayCantFuerza[0]
                            //                    + "' data-giro='" + o_T_Mae_Tipo_Inspeccion.XID_GIRO
                            //                    + "' data-habilitacion='" + arrayCantFuerza[2]
                            //                    + "' data-coordinaciontecgiro-tipinspec='" + o_T_Mae_Tipo_Inspeccion.XID_COORDITECGIRO_TIPINSPEC
                            //                    + "' data-ciudad='" + o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD
                            //                    + "' class='glyphicon glyphicon-remove-circle btnDesaprobacionMasivaInspeccion'></span>" : "")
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

                        StrHtmlTotal.Append(StrHtml.ToString());
                    }

                    cn.Close();

                    return StrHtmlTotal;
                }
            }
        }
        public Dictionary<string, object> prd_reg_plan_ps_cont(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS, int Cantidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_reg_plan_ps_cont", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_CIUDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_TIPO_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_ESTADO_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_INSPECTOR);                    
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.FEC_REG;
                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = Cantidad;
                    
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

        public Dictionary<string, object> prd_insert_plan_masivo_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_insert_plan_masivo_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_PLAN_PRUEBA_SEGURIDAD;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_ANO;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_MES;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Tipo_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_TIPO_PRUEBA_SEGURIDAD;
                    cmd.Parameters.Add("In_Id_Estado_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.FEC_REG;
                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.CANT_INSPECCION;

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
        public List<T_GENM_PLAN_ANUAL_PS> prd_lista_plan_mes_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_lista_plan_mes_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_MES, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_CIUDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_TIPO_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Anual_PS.ID_INSPECTOR;
                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Plan_Anual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PLAN_ANUAL_PS> l_T_Genm_Plan_Anual_PS = new List<T_GENM_PLAN_ANUAL_PS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Anual_PS = new T_GENM_PLAN_ANUAL_PS();
                        o_T_Genm_Plan_Anual_PS.TotalVirtual = Convert.ToInt32(cmd.Parameters[10].Value.ToString().Trim());
                        o_T_Genm_Plan_Anual_PS.ID_PLAN_ANUAL_PS = 0;
                        o_T_Genm_Plan_Anual_PS.XID_PLAN_ANUAL_PS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_ANUAL_PS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Anual_PS.XID_PLAN_PRUEBA_SEGURIDAD = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_PRUEBA_SEGURIDAD"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Anual_PS.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]);
                        o_T_Genm_Plan_Anual_PS.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MES"]);
                        o_T_Genm_Plan_Anual_PS.DESCRIPCION_PRUEBA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_PRUEBA"]);
                        o_T_Genm_Plan_Anual_PS.DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESTADO"]);
                        o_T_Genm_Plan_Anual_PS.NOMBRE_INSPECTOR = DataUtil.ObjectToStringTryParse(dr["NOMBRE_INSPECTOR"]);
                        o_T_Genm_Plan_Anual_PS.DESCRIPCION_PLAN_PRUEBA = DataUtil.ObjectToStringTryParse(dr["ESTADO_PRUEBA"]);

                        l_T_Genm_Plan_Anual_PS.Add(o_T_Genm_Plan_Anual_PS);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Anual_PS;
                }
            }
        }
        public Dictionary<string, object> prd_inserta_reprogramacion_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_reprogramacion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Anual_PS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_ANUAL_PS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_MES);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_COORDINACION_TECNICA);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_CIUDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_TIPO_PRUEBA_SEGURIDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Estado_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD);
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Anual_PS.OBSERVACION).ToUpper();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_INSPECTOR);                    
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

        public Dictionary<string, object> prd_inserta_desaprobacion_ps(T_GENM_PLAN_ANUAL_PS o_T_Genm_Plan_Anual_PS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PRUEBA_SEGURIDAD.prd_inserta_desaprobacion_ps", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Plan_Anual_PS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Anual_PS.XID_PLAN_ANUAL_PS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Prueba_Seguridad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Anual_PS.ID_ESTADO_PRUEBA_SEGURIDAD);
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
        
    }
}
