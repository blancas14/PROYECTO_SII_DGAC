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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace AccesoDatos
{
    public class T_GENM_PLAN_VIGI_ANUAL_DS_DA : BaseConexion
    {
        //private string cadena = ConfigurationManager.ConnectionStrings["OraCnn"].ToString();
        //
        public StringBuilder prd_sel_plan_vigi_anual_edit_a(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, bool flgCoordinador, int Id_Estado_PorAprobar = 0, string PersonaJuridica = "")
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_vigi_anual_edit_a", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_PorApro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_PorAprobar;
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PersonaJuridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    int CANTIDAD_PORAPROBAR = 0;
                    da.Fill(ds);

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        obj_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.ASIGNADO = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_HELIPUERTO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_CIUDAD"]), VariablesWeb.AuthKey);
                        CANTIDAD_PORAPROBAR = DataUtil.ObjectToIntTryParse(dr["TotalPorAprobar"]);
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(obj_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);

                        o_T_Mae_Tipo_Inspeccion.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);

                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Inspeccion.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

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

                    CANTIDAD_PORAPROBAR = DataUtil.ObjectToInt32(cmd.Parameters[10].Value.ToString());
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
                        StrHtml.Append("<input type='hidden' id='hdCantidadPorAprobar' value='" + CANTIDAD_PORAPROBAR.ToString().Trim() + "' />");
                        StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                        StrHtml.Append("<thead>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th colspan='14'>" + descripcionRazonSocial + " GIRO: " + descripcionGiro + " - " + (descripcionHabilitacion.Trim().Equals(string.Empty) ? string.Empty : descripcionHabilitacion) + "</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<th>Meses</th>");

                        foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                        {
                            StrHtml.Append("<th data-month='" + o_T_Mae_Mes.XMES + "' > " + o_T_Mae_Mes.DESCRIPCION.ToUpper() + " </th>");
                        }
                        StrHtml.Append("<th>Total</th>");
                        StrHtml.Append("</tr>");
                        StrHtml.Append("</thead>");
                        StrHtml.Append("<tbody>");

                        foreach (T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion.Where(p => p.XID_GIRO == arrayCantFuerza[1]))
                        {
                            string[] ArrayIndexTipoInspeccion = o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION.Split('^');

                            StrHtml.Append("<tr>");
                            StrHtml.Append("<td style=' background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'>" + o_T_Mae_Tipo_Inspeccion.DESCRIPCION + "</td>");

                            int contador = 0;
                            foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                            {
                                int total = l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                                                        //&& item.XID_GIRO == o_T_Mae_Tipo_Inspeccion.XID_GIRO
                                                                                        && item.XID_GIRO == arrayCantFuerza[1].ToString()
                                                                                        && item.XID_HABILITACION == arrayCantFuerza[2].ToString()
                                                                                        && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                        && item.XID_PERSONA_JURIDICA == arrayCantFuerza[0]
                                                                                        && item.ASIGNADO == 0).Count();
                                StrHtml.Append("<td " + (total > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " class='objectDataProgramado' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' > "
                                                      + "<div class='input-group inputNumber' style='display:none;width: 80px;'>"
                                                      + "<input data-ciudad='" + o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD 
                                                            + "' data-empresa='" + arrayCantFuerza[0] 
                                                            + "' data-giro='" + arrayCantFuerza[1] 
                                                            + "' data-habilitacion='" + arrayCantFuerza[2] 
                                                            + "' data-month='" + o_T_Mae_Mes.XMES 
                                                            + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                            + "' data-coordinaciontecgiro-tipinspec='" + o_T_Mae_Tipo_Inspeccion.XID_COORDITECGIRO_TIPINSPEC
                                                            + "' data-coordinaciontec-giro ='" + o_T_Mae_Tipo_Inspeccion.XID_COORDINACIONTEC_GIRO 
                                                            + "' style='width:56px;' type='number' min='0' max='99' class='form-control inputInspecciones' value='" + total.ToString() + "' />"

                                                      + "<div class='input-group-btn '>"
                                                      + "<button type='button' style='width: 31px;' class='btn btn-default InspeccionesProgramadasMes'"
                                                            + "  data-month='" + o_T_Mae_Mes.XMES 
                                                            + "'  data-empresa='" + arrayCantFuerza[0]
                                                            + "' data-giro='" + arrayCantFuerza[1]
                                                            + "' data-habilitacion='" + arrayCantFuerza[2] 
                                                            + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                            + "' data-coordinaciontecgiro-tipinspec='" + o_T_Mae_Tipo_Inspeccion.XID_COORDITECGIRO_TIPINSPEC
                                                            + "' data-coordinaciontec-giro ='" + o_T_Mae_Tipo_Inspeccion.XID_COORDINACIONTEC_GIRO 
                                                            + "' data-ciudad='" + o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD 
                                                            + "'><i class='glyphicon glyphicon-search'></i></button>"
                                                      + "</div></div>"
                                                      + "<div class='divDetail'>" + total.ToString() + "</div> </td>");
                                contador = contador + total;

                                l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                                                        && item.XID_GIRO == o_T_Mae_Tipo_Inspeccion.XID_GIRO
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

                            if (flgCoordinador)
                            {
                                StrHtml.Append("<td>"
                                                + (contador > 0 ? "<span data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                + "' data-empresa='" + arrayCantFuerza[0] 
                                                + "' data-giro='" + o_T_Mae_Tipo_Inspeccion.XID_GIRO
                                                + "' data-habilitacion='" + arrayCantFuerza[2] 
                                                + "' data-coordinaciontecgiro-tipinspec='" + o_T_Mae_Tipo_Inspeccion.XID_COORDITECGIRO_TIPINSPEC
                                                + "' data-ciudad='" + o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD 
                                                + "' class='glyphicon glyphicon-remove-circle btnDesaprobacionMasivaInspeccion'></span>" : "")
                                                + "</td>");
                            }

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



                    return StrHtmlTotal;
                }
            }
        }
        //



        public Dictionary<string, object> prd_inserta_InpeccionMasivaAvsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_InpecMasivaAvsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value =o_T_Genm_Plan_Vigi_Anual_DS.XID_MES;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS);
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC).Trim().Equals(string.Empty) ? "0" : o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD;

                    cmd.Parameters.Add("In_Nacionalidad", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL).ToString();

                    

                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.CANT_INSPECCION;    

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[17].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[18].Value.ToString().Trim());

                    return result;
                }
            }
        }


        public Dictionary<string, object> prd_inserta_InpeccionMasivaAvsecCordi(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inserta_InpecMasivaCordi", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();

                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_MES;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS);
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC).Trim().Equals(string.Empty) ? "0" : o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION;
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO;
                    //cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS;
                    //cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_COORDINACION_TECNICA;
                    cmd.Parameters.Add("In_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD;

                    cmd.Parameters.Add("In_Nacionalidad", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL).ToString();



                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.CANT_INSPECCION;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[15].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[16].Value.ToString().Trim());

                    return result;
                }
            }
        }



        //
        public StringBuilder prd_sel_plan_vigi_anual_ds_editable(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, bool flgCoordinador, int Id_Estado_PorAprobar = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_vigi_anual_edit", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_PorApro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_PorAprobar;
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    int CANTIDAD_PORAPROBAR = 0;
                    da.Fill(ds);

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        obj_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.ASIGNADO = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_HELIPUERTO"]), VariablesWeb.AuthKey);
                        CANTIDAD_PORAPROBAR = DataUtil.ObjectToIntTryParse(dr["TotalPorAprobar"]);
                        obj_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"]);
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(obj_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Inspeccion.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_ObjRuta = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS objPlanRuta = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        objPlanRuta.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        objPlanRuta.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]).Trim();
                        l_ObjRuta.Add(objPlanRuta);
                    }

                    CANTIDAD_PORAPROBAR = DataUtil.ObjectToInt32(cmd.Parameters[11].Value.ToString());

                    StringBuilder StrHtml = new StringBuilder();
                    int ContadoTotal = 0;

                    StrHtml.Append("<div class='table-responsive' >");
                    StrHtml.Append("<input type='hidden' id='hdCantidadPorAprobar' value='" + CANTIDAD_PORAPROBAR.ToString().Trim() + "' />");
                    StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                    StrHtml.Append("<thead>");
                    StrHtml.Append("<tr>");
                    StrHtml.Append("<th>Meses</th>");

                    foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                    {
                        StrHtml.Append("<th data-month='" + o_T_Mae_Mes.XMES + "' > " + o_T_Mae_Mes.DESCRIPCION.ToUpper() + " </th>");
                    }
                    StrHtml.Append("<th>Total</th>");
                    StrHtml.Append("</tr>");
                    StrHtml.Append("</thead>");
                    StrHtml.Append("<tbody>");

                    foreach (T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion)
                    {
                        string[] ArrayIndexTipoInspeccion = o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION.Split('^');

                        StrHtml.Append("<tr>");
                        StrHtml.Append("<td style=' background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'>" + o_T_Mae_Tipo_Inspeccion.DESCRIPCION + "</td>");

                        int contador = 0;
                        foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                        {
                            int total = l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == ArrayIndexTipoInspeccion[0]
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0).Count();
                            StrHtml.Append("<td " + (total > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " class='objectDataProgramado' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' > "
                                                  + "<div class='input-group inputNumber' style='display:none;width: 80px;'>"
                                                  + "<input data-aerodromo='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO + "' data-helipuerto='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO + "' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' style='width:56px;' type='number' min='0' max='99' class='form-control inputInspecciones' value='" + total.ToString() + "' />"
                                                  + "<div class='input-group-btn '>"
                                                  + "<button type='button' style='width: 31px;' class='btn btn-default InspeccionesProgramadasMes' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' data-aerodromo='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO + "' data-helipuerto='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO + "' ><i class='glyphicon glyphicon-search'></i></button>"
                                                  + "</div></div>"
                                                  + "<div class='divDetail'>" + total.ToString() + "</div> </td>");
                            contador = contador + total;

                            l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == ArrayIndexTipoInspeccion[0]
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0
                                                                                    )
                                                       .ToList()
                                                       .ForEach(item => item.ASIGNADO = 1);


                        }

                        StrHtml.Append("<td " + (contador > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " >" + contador.ToString() + "</td>");
                        ContadoTotal = ContadoTotal + contador;

                        if (flgCoordinador)
                        {
                            StrHtml.Append("<td>"
                                            + (contador > 0 ? "<span data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' class='glyphicon glyphicon-remove-circle btnDesaprobacionMasivaInspeccion'></span>" : "")
                                            + "</td>");
                        }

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

        public StringBuilder prd_sel_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        obj_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.ASIGNADO = 0;
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(obj_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Inspeccion.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_ObjRuta = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS objPlanRuta = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        objPlanRuta.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        objPlanRuta.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]).Trim();
                        l_ObjRuta.Add(objPlanRuta);
                    }

                    StringBuilder StrHtml = new StringBuilder();

                    StrHtml.Append("<div class='table-responsive' >");
                    StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                    StrHtml.Append("<thead>");
                    StrHtml.Append("<tr>");
                    StrHtml.Append("<th>Meses</th>");

                    foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                    {
                        StrHtml.Append("<th data-month='" + o_T_Mae_Mes.XMES + "' > " + o_T_Mae_Mes.DESCRIPCION.ToUpper() + " </th>");
                    }
                    StrHtml.Append("<th>Total</th>");
                    StrHtml.Append("</tr>");
                    StrHtml.Append("</thead>");
                    StrHtml.Append("<tbody>");

                    foreach (T_GENM_PLAN_VIGI_ANUAL_DS objPlanRuta in l_ObjRuta)
                    {
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<td colspan='14'>" + objPlanRuta.DESCRIPCION_LUGAR + "</td>");
                        StrHtml.Append("</tr>");

                        foreach (T_GENM_PLAN_VIGI_ANUAL_DS objPlanAnual in l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_LUGAR_DS == objPlanRuta.XID_TIPO_LUGAR_DS
                                                                                                                    && item.XID_LUGAR == objPlanRuta.XID_LUGAR
                                                                                                                    && item.XID_DISTRITO == objPlanRuta.XID_DISTRITO
                                                                                                                    && item.ASIGNADO == 0))
                        {
                            T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                            o_T_Mae_Tipo_Inspeccion = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion.First(item => item.XTIPOINSPECCION == objPlanAnual.XID_TIPO_INSPECCION);
                            StrHtml.Append("<tr>");
                            StrHtml.Append("<td style=' background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'>" + o_T_Mae_Tipo_Inspeccion.DESCRIPCION + "</td>");

                            int contador = 0;

                            foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                            {
                                int total = l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                                                        && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                        && item.XID_LUGAR == objPlanRuta.XID_LUGAR
                                                                                        && item.XID_DISTRITO == objPlanRuta.XID_DISTRITO
                                                                                        && item.ASIGNADO == 0).Count();
                                StrHtml.Append("<td " + (total > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " class='InspeccionesProgramadasMes' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' > " + total.ToString() + " </td>");
                                contador = contador + total;

                                l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                                                        && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                        && item.XID_LUGAR == objPlanRuta.XID_LUGAR
                                                                                        && item.XID_DISTRITO == objPlanRuta.XID_DISTRITO
                                                                                        && item.ASIGNADO == 0
                                                                                        )
                                                           .ToList()
                                                           .ForEach(item => item.ASIGNADO = 1);
                            }

                            StrHtml.Append("<td>" + contador.ToString() + "</td>");
                            StrHtml.Append("</tr>");
                        }

                    }
                    StrHtml.Append("</tbody>");
                    StrHtml.Append("</table>");

                    return StrHtml;
                }
            }

        }
        public StringBuilder prd_sel_plan_vigi_anual_ds_inspec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        obj_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.ASIGNADO = 0;
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(obj_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Inspeccion.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_ObjRuta = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS objPlanRuta = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        objPlanRuta.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        objPlanRuta.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]).Trim();
                        l_ObjRuta.Add(objPlanRuta);
                    }

                    StringBuilder StrHtml = new StringBuilder();

                    StrHtml.Append("<div class='table-responsive' >");
                    StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                    StrHtml.Append("<thead>");
                    StrHtml.Append("<tr>");
                    StrHtml.Append("<th>Meses</th>");

                    foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                    {
                        StrHtml.Append("<th data-month='" + o_T_Mae_Mes.XMES + "' > " + o_T_Mae_Mes.DESCRIPCION.ToUpper() + " </th>");
                    }
                    StrHtml.Append("<th>Total</th>");
                    StrHtml.Append("</tr>");
                    StrHtml.Append("</thead>");
                    StrHtml.Append("<tbody>");

                    foreach (T_GENM_PLAN_VIGI_ANUAL_DS objPlanAnual in l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.ASIGNADO == 0))
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion.First(item => item.XTIPOINSPECCION == objPlanAnual.XID_TIPO_INSPECCION);
                        StrHtml.Append("<tr>");
                        StrHtml.Append("<td style=' background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'>" + o_T_Mae_Tipo_Inspeccion.DESCRIPCION + "</td>");

                        int contador = 0;

                        foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                        {
                            int total = l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0).Count();
                            StrHtml.Append("<td " + (total > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " class='InspeccionesProgramadasMes' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' > " + total.ToString() + " </td>");
                            contador = contador + total;

                            l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0
                                                                                    )
                                                       .ToList()
                                                       .ForEach(item => item.ASIGNADO = 1);
                        }

                        StrHtml.Append("<td>" + contador.ToString() + "</td>");
                        StrHtml.Append("</tr>");
                    }

                    //}
                    StrHtml.Append("</tbody>");
                    StrHtml.Append("</table>");

                    return StrHtml;
                }
            }

        }
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_det_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_det_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESTADO"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MES"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_TIPO_INSPE"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"]).Trim() + (DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HABILITACION"]).Trim().Equals(string.Empty) ? string.Empty : "-" + DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_HABILITACION"]).Trim());
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }
        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_plan_vigi_anual_det_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_vigi_anual_det_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigiAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringDepartamento(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringProvincia(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);

                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_REPROGRAMADO"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]);
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_AnualDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_T_Mae_Estado_Plan_Vigi_AnualDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_T_Mae_Estado_Plan_Vigi_AnualDS.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Mae_Estado_Plan_Vigi_AnualDS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Estado_Plan_Vigi_AnualDS.Add(o_T_Mae_Estado_Plan_Vigi_AnualDS);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS = l_T_Mae_Estado_Plan_Vigi_AnualDS;

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_LUGAR_DS> l_T_Mae_Tipo_Lugar_DS = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_T_Mae_Tipo_Lugar_DS = new T_MAE_TIPO_LUGAR_DS();
                        o_T_Mae_Tipo_Lugar_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Lugar_DS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Lugar_DS.Add(o_T_Mae_Tipo_Lugar_DS);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Lugar_DS = l_T_Mae_Tipo_Lugar_DS;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        o_T_Mae_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;

                    List<T_GENM_HELIPUERTO> l_T_Genm_Helipuerto = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_T_Genm_Helipuerto = new T_GENM_HELIPUERTO();
                        o_T_Genm_Helipuerto.XHELIPUERTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HELIPUERTO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Helipuerto.Add(o_T_Genm_Helipuerto);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Helipuerto = l_T_Genm_Helipuerto;

                    List<T_GENM_DEPARTAMENTO> l_T_Genm_Departamento = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_T_Genm_Departamento = new T_GENM_DEPARTAMENTO();
                        o_T_Genm_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Departamento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Departamento.Add(o_T_Genm_Departamento);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Departamento = l_T_Genm_Departamento;

                    List<T_GENM_PROVINCIA> l_T_Genm_Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PROVINCIA o_T_Genm_Provincia = new T_GENM_PROVINCIA();
                        o_T_Genm_Provincia.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PROVINCIA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Provincia.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Provincia.Add(o_T_Genm_Provincia);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Provincia = l_T_Genm_Provincia;

                    List<T_GENM_DISTRITO> l_T_Genm_Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GENM_DISTRITO o_T_Genm_Distrito = new T_GENM_DISTRITO();
                        o_T_Genm_Distrito.XDISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Distrito.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Distrito.Add(o_T_Genm_Distrito);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Distrito = l_T_Genm_Distrito;

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_mail_ct_resp_ds(string XId_Coordinacion_Tecnica, string XId_Perfil)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_ct_resp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XId_Coordinacion_Tecnica, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Perfil", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XId_Perfil, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("Out_Cur_Coordinador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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


        public List<T_GENM_USUARIO> prd_mail_insp_resp_emp_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_insp_resp_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = "1";
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = DateTime.Now;

                    cmd.Parameters.Add("Out_Cur_Inpector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public List<T_GENM_USUARIO> prd_sel_ct_coordi_tecni_ds(int In_Id_Coordinacion_Tecnica, int In_Id_Cargo)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_ct_coordi_tecni_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Cargo;

                    cmd.Parameters.Add("Out_Cur_Coordinadores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public List<T_GENM_USUARIO> prd_mail_insp_res_masi_emp_ds(int In_Id_Coordinacion_Tecnica, string In_Id_Persona_Juridica, string In_Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_insp_res_masi_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(In_Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inpector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> prd_reg_plan_anual_cont_base(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_reg_plan_anual_cont_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS).Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO).ToString();
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO).ToString();
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;

                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = "0";
                    cmd.Parameters.Add("In_Flg_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = string.Empty;
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = 0;

                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = Cantidad;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_valreg_inspec_avsec_mes(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, string XID_INSPECTOR)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_valreg_inspec_avsec_mes", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Per_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_CIudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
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



        public Dictionary<string, object> prd_reg_plan_anual_cont_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_reg_plan_anual_cont_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS).Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO).ToString();
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO).ToString();
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;

                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = "0";
                    cmd.Parameters.Add("In_Flg_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = string.Empty;
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = 0;

                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = Cantidad;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Int32).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_insert_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_insert_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS).Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO).ToString();
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO).ToString();
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO)).ToString();
                    cmd.Parameters.Add("In_Flg_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("Out_Id_Plan_Vigi_Anual", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD, VariablesWeb.AuthKey));
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[24].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[25].Value.ToString().Trim());
                    result.Add("Id", Convert.ToInt32(cmd.Parameters[29].Value.ToString().Trim()));

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_act_estado_plan_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_estado_plan_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Descripcion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO).ToUpper();
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectBooleanToString(o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_act_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL;
                    cmd.Parameters.Add("In_Id_Tipo_lugar_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO;
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO)).ToString();
                    cmd.Parameters.Add("In_Flg_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO);
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[25].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[26].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_aprueba_plan_vigi_anual_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_PorAprobar, int Id_Aprobado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_aprueba_plan_vigi_anual_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_PorApro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_PorAprobar;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_Apro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aprobado;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey));
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_sel_reprogra_plan_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_reprogra_plan_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("Out_Cur_Reprogramaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MES"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESTADO"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = DataUtil.ObjectStringToBoolean(dr["FLG_REPROGRAMADO"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO = (o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO == true) ? "SI" : "NO";
                        o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_REPROGRAMADO"]).ToUpper();
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(o_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_lista_plan_anual_mes_aero(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_lista_plan_anual_mes_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_MES.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Anual", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse((o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse((o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_T_Genm_Plan_Vigi_Anual_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MES"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESTADO"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = DataUtil.ObjectStringToBoolean(dr["FLG_REPROGRAMADO"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO = (o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO == true) ? "SI" : "NO";
                        o_T_Genm_Plan_Vigi_Anual_DS.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.ESTADO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["ESTADO_INSPECCION"]);
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(o_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_lista_plan_anual_mes_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int NumPag, int CantRegxPag)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_lista_plan_anual_mes_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_MES.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                    cmd.Parameters.Add("In_NumPag", OracleDbType.Int32, ParameterDirection.Input).Value = NumPag;
                    cmd.Parameters.Add("In_CantRegxPag", OracleDbType.Int32, ParameterDirection.Input).Value = CantRegxPag;
                    cmd.Parameters.Add("Out_Var_Total", OracleDbType.Int32, 32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Anual", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value =  DataUtil.ObjectToIntTryParse((o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey));

                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_T_Genm_Plan_Vigi_Anual_DS.TotalVirtual = Convert.ToInt32(cmd.Parameters[9].Value.ToString().Trim());
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MES"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ESTADO"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = DataUtil.ObjectStringToBoolean(dr["FLG_REPROGRAMADO"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO = (o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO == true) ? "SI" : "NO";
                        o_T_Genm_Plan_Vigi_Anual_DS.LOGIN = DataUtil.ObjectToStringTryParse(dr["LOGIN"]);
                        o_T_Genm_Plan_Vigi_Anual_DS.ESTADO_INSPECCION = DataUtil.ObjectToStringTryParse(dr["ESTADO_INSPECCION"]);

                        l_T_Genm_Plan_Vigi_Anual_DS.Add(o_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_fil_plan_vigi_insp_mes_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_fil_plan_vigi_insp_mes_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public Dictionary<string, object> prd_act_plan_anual_des_tot_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_Estado_Desaprobado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_plan_anual_des_tot_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL;
                    cmd.Parameters.Add("In_Id_Tipo_lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO;
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO)).ToString();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Desapro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Desaprobado;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_sel_plan_giro_emp_ds(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_giro_emp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result["GIRO"] = dr["DESCRIPCION"].ToString().Trim() + " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        result["RAZON_SOCIAL"] = dr["RAZON_SOCIAL"].ToString();
                    }

                    cn.Close();

                    return result;
                }
            }
        }
        public Dictionary<string, object> prd_aprobar_navaer_masiv_ds(string XID_GIRO, string XID_AERODROMO, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_aprobar_navaer_masiv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);                    
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result["GIRO"] = dr["DESCRIPCION"].ToString().Trim();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        result["RAZON_SOCIAL"] = dr["RAZON_SOCIAL"].ToString() + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim() + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                    }
                    cn.Close();

                    return result;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_emp_giro_por_lugar_avsec_a(string XCIUDAD, string XID_COORDINACION_TECNICA, string In_Id_Persona_Juridica, string In_Id_Giro, string In_Id_Habilitacion)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_emp_giro_por_lugar_avsec_a", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Persona_Juridica;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Giro;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = In_Id_Habilitacion;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }
        /**/
        public List<T_GENM_PERSONA_JURIDICA> prd_emp_giro_por_lugar_avsec(string XCIUDAD, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_emp_giro_por_lugar_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_emp_giro_por_lugar_avsec_Reporte(string XCIUDAD, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_emp_giro_por_lugar_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );
                    }                    

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_empresas_avsec_report(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_empresas_avsec_report", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_empresas_Reporte_Air_Oper(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_empresas_avsec_report", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_INSPECTOR> prd_inpectores_reporte_General(string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_inpectores_reporte_General", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Inspectores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                    l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = 0,
                                XNOMBRECOMPLETO = "TODOS"
                            }
                        );
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Inspector.Add(
                            new T_GENM_INSPECTOR()
                            {
                                ID_INSPECTOR = DataUtil.ObjectToIntTryParse(dr["ID_INSPECTOR"]),
                                XNOMBRECOMPLETO = DataUtil.ObjectToStringTryParse(dr["APELLIDO_PATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["APELLIDO_MATERNO"]) + " " + DataUtil.ObjectToStringTryParse(dr["NOMBRES"])
                            }
                        );
                    }

                    cn.Close();
                    return l_T_Genm_Inspector;
                }
            }
        }



        public List<T_GENM_PERSONA_JURIDICA> prd_gir_lug_avsec_insp(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO, int XIDMES)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_gir_lug_avsec_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_INSPECTOR);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = XIDMES;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_gir_lug_avsec_insp_plan(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_gir_lug_avsec_insp_plan", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XID_INSPECTOR);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }



        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_plan_vig_anu_avse_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_vig_anu_avse_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigiAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO;
                    //cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringDepartamento(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringProvincia(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);

                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_REPROGRAMADO"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]);
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_AnualDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_T_Mae_Estado_Plan_Vigi_AnualDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_T_Mae_Estado_Plan_Vigi_AnualDS.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Mae_Estado_Plan_Vigi_AnualDS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Estado_Plan_Vigi_AnualDS.Add(o_T_Mae_Estado_Plan_Vigi_AnualDS);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS = l_T_Mae_Estado_Plan_Vigi_AnualDS;

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_LUGAR_DS> l_T_Mae_Tipo_Lugar_DS = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_T_Mae_Tipo_Lugar_DS = new T_MAE_TIPO_LUGAR_DS();
                        o_T_Mae_Tipo_Lugar_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Lugar_DS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Lugar_DS.Add(o_T_Mae_Tipo_Lugar_DS);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Lugar_DS = l_T_Mae_Tipo_Lugar_DS;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        o_T_Mae_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;

                    List<T_GENM_HELIPUERTO> l_T_Genm_Helipuerto = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_T_Genm_Helipuerto = new T_GENM_HELIPUERTO();
                        o_T_Genm_Helipuerto.XHELIPUERTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HELIPUERTO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Helipuerto.Add(o_T_Genm_Helipuerto);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Helipuerto = l_T_Genm_Helipuerto;

                    List<T_GENM_DEPARTAMENTO> l_T_Genm_Departamento = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_T_Genm_Departamento = new T_GENM_DEPARTAMENTO();
                        o_T_Genm_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Departamento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Departamento.Add(o_T_Genm_Departamento);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Departamento = l_T_Genm_Departamento;

                    List<T_GENM_PROVINCIA> l_T_Genm_Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PROVINCIA o_T_Genm_Provincia = new T_GENM_PROVINCIA();
                        o_T_Genm_Provincia.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PROVINCIA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Provincia.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Provincia.Add(o_T_Genm_Provincia);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Provincia = l_T_Genm_Provincia;

                    List<T_GENM_DISTRITO> l_T_Genm_Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GENM_DISTRITO o_T_Genm_Distrito = new T_GENM_DISTRITO();
                        o_T_Genm_Distrito.XDISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Distrito.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Distrito.Add(o_T_Genm_Distrito);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Distrito = l_T_Genm_Distrito;

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }


        public List<T_GENM_PERSONA_JURIDICA> prd_emp_gir_x_lug_avsec_insp(string XCIUDAD, string XID_COORDINACION_TECNICA, string XID_INSPECTOR, int DESCRIPCION_ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_INSPECCION.prd_emp_gir_x_lug_avsec_insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = XID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DESCRIPCION_ANO;
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> prd_emp_mes_por_lugar_avsec(string XANIO, string XMES, string XCIUDAD, string XINSPECTOR, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_emp_mes_por_lugar_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Anio", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XANIO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(XMES);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XINSPECTOR.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Genm_PlanVigilancia_DS = new List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE>();


                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        string TIPO_INSPECTOR_EMP = dr["ID_TIPO_INSPECTOR_EMP"].ToString().Trim();
                        string ID_TIPO_INSPECTOR_EMP = TIPO_INSPECTOR_EMP.Equals(string.Empty) == true ? "0" : CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECTOR_EMP"].ToString().Trim(), VariablesWeb.AuthKey);
                        T_GEND_PER_JUR_CIUDA_GIRO_AVSE o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE = new T_GEND_PER_JUR_CIUDA_GIRO_AVSE();
                        o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE.XID_TIPO_INSPECTOR_EMP = ID_TIPO_INSPECTOR_EMP;
                        o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE.XID_GIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE.XID_HABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty);
                        o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(dr["FLG_ESTADO"].ToString().Trim()));
                        l_T_Genm_PlanVigilancia_DS.Add(o_T_GEND_PER_JUR_CIUDA_GIRO_AVSE);
                    }

                    cn.Close();
                    return l_T_Genm_PlanVigilancia_DS;
                }
            }
        }




        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_plaviganu_avse_masivo(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plaviganu_avse_masivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_EstadoPlanVigiAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Departamento", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Provincia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Distrito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO;
                    //cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringDepartamento(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringProvincia(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);

                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = DataUtil.ObjectToStringTryParse(dr["OBSERVACION_REPROGRAMADO"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]);
                    }

                    List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS> l_T_Mae_Estado_Plan_Vigi_AnualDS = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_ESTADO_PLAN_VIGI_ANUALDS o_T_Mae_Estado_Plan_Vigi_AnualDS = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS();
                        o_T_Mae_Estado_Plan_Vigi_AnualDS.XESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        o_T_Mae_Estado_Plan_Vigi_AnualDS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Estado_Plan_Vigi_AnualDS.Add(o_T_Mae_Estado_Plan_Vigi_AnualDS);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS = l_T_Mae_Estado_Plan_Vigi_AnualDS;

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_LUGAR_DS> l_T_Mae_Tipo_Lugar_DS = new List<T_MAE_TIPO_LUGAR_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_MAE_TIPO_LUGAR_DS o_T_Mae_Tipo_Lugar_DS = new T_MAE_TIPO_LUGAR_DS();
                        o_T_Mae_Tipo_Lugar_DS.XTIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Lugar_DS.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Lugar_DS.Add(o_T_Mae_Tipo_Lugar_DS);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Lugar_DS = l_T_Mae_Tipo_Lugar_DS;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                  + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new List<T_MAE_AERODROMO>();
                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_AERODROMO o_T_Mae_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Mae_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        o_T_Mae_Aerodromo.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Aerodromo.Add(o_T_Mae_Aerodromo);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Aerodromo = l_T_Mae_Aerodromo;

                    List<T_GENM_HELIPUERTO> l_T_Genm_Helipuerto = new List<T_GENM_HELIPUERTO>();
                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_HELIPUERTO o_T_Genm_Helipuerto = new T_GENM_HELIPUERTO();
                        o_T_Genm_Helipuerto.XHELIPUERTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HELIPUERTO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Helipuerto.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Helipuerto.Add(o_T_Genm_Helipuerto);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Helipuerto = l_T_Genm_Helipuerto;

                    List<T_GENM_DEPARTAMENTO> l_T_Genm_Departamento = new List<T_GENM_DEPARTAMENTO>();
                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_DEPARTAMENTO o_T_Genm_Departamento = new T_GENM_DEPARTAMENTO();
                        o_T_Genm_Departamento.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DEPARTAMENTO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Departamento.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Departamento.Add(o_T_Genm_Departamento);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Departamento = l_T_Genm_Departamento;

                    List<T_GENM_PROVINCIA> l_T_Genm_Provincia = new List<T_GENM_PROVINCIA>();
                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_PROVINCIA o_T_Genm_Provincia = new T_GENM_PROVINCIA();
                        o_T_Genm_Provincia.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PROVINCIA"]), VariablesWeb.AuthKey);
                        o_T_Genm_Provincia.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Provincia.Add(o_T_Genm_Provincia);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Provincia = l_T_Genm_Provincia;

                    List<T_GENM_DISTRITO> l_T_Genm_Distrito = new List<T_GENM_DISTRITO>();
                    foreach (DataRow dr in ds.Tables[9].Rows)
                    {
                        T_GENM_DISTRITO o_T_Genm_Distrito = new T_GENM_DISTRITO();
                        o_T_Genm_Distrito.XDISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        o_T_Genm_Distrito.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Genm_Distrito.Add(o_T_Genm_Distrito);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Genm_Distrito = l_T_Genm_Distrito;

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public Dictionary<string, object> prd_aprueba_plan_vig_anu_avsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_PorAprobar, int Id_Aprobado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_aprueba_plan_vig_anu_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_PorApro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_PorAprobar;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_Apro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Aprobado;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[8].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[9].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_per_juri_giro_navega(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_per_juri_giro_navega", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_DS", OracleDbType.Int32, ParameterDirection.Input).Value = (o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS.Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_AERODROMO = (DataUtil.ObjectToStringTryParse(dr["OACI"]).Trim().Equals(string.Empty)) ? "SIN AERODROMO" 
                                                                 : (dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim());

                        o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = dr["RAZON_SOCIAL"].ToString().Trim()
                                                                 + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim()
                                                                 + " OACI: " + dr["OACI"].ToString().Trim()
                                                                 + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();                    
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_MES = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_MES"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANO"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_TIPO_INSPE"]).Trim();                        
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_GIRO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_GIRO"]).Trim();
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public Dictionary<string, object> prd_evaluar_avsec_masiv_ds(int ID_CIUDAD, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_evaluar_avsec_masiv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result["CIUDAD"] = dr["DES_CIUDAD"].ToString().Trim();
                    }

                    string vardato = "";
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        vardato += dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty) + ",";
                    }

                    vardato.TrimEnd(',');

                    result["RAZONSOCIAL"] = vardato;
                    
                    cn.Close();

                    return result;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_mail_insp_res_masi_avsec(int In_Id_Coordinacion_Tecnica, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_insp_res_masi_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("Out_Cur_Inpector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> prd_act_plan_anu_desa_tot_avse(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_Estado_Desaprobado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_act_plan_anu_desa_tot_avse", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL;
                    cmd.Parameters.Add("In_Id_Tipo_lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO;
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(DataUtil.ObjectToBoolean(o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO)).ToString();
                    cmd.Parameters.Add("In_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = DataUtil.ObjectToString(o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO).ToUpper().Trim();
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = 0;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Desapro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_Desaprobado;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Varchar2, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_evaluar_avsec_notifi_ds(int ID_CIUDAD, string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_COORDINACION_TECNICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_evaluar_avsec_notifi_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = ID_CIUDAD;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result["CIUDAD"] = dr["DES_CIUDAD"].ToString().Trim();
                    }

                    
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        result["RAZONSOCIAL"] = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty);
                    }

                    
                    cn.Close();

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_sel_noti_insp_to_cord_aero(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_AERODROMO, string XID_HELIPUERTO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_noti_insp_to_cord_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_HELIPUERTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_AeroHelip", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result["GIRO"] = dr["DESCRIPCION"].ToString().Trim() + " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        result["RAZON_SOCIAL"] = dr["RAZON_SOCIAL"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        result["AERODROMO"] = dr["DESCRIPCION"].ToString();
                    }

                    cn.Close();

                    return result;
                }
            }
        }

        public List<T_GENM_USUARIO> prd_sel_usuario_inspector(int In_Id_Coordinacion_Tecnica, int In_Id_Cargo, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_usuario_inspector", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("In_Id_Cargo", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Cargo;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> prd_sel_noti_cord_to_insp_aero(string XID_GIRO, string XID_HABILITACION, string XID_PERSONA_JURIDICA, string XID_AERODROMO, string XID_HELIPUERTO, string XID_PPLAN_VIGILANCIA_DS, string ANO)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_noti_cord_to_insp_aero", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_HABILITACION, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_HELIPUERTO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PPLAN_VIGILANCIA_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(ANO.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_AeroHelip", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    string varDato = "";

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result["GIRO"] = dr["DESCRIPCION"].ToString().Trim() + " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        result["RAZON_SOCIAL"] = dr["RAZON_SOCIAL"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        result["AERODROMO"] = dr["DESCRIPCION"].ToString();
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        varDato = varDato + "," + dr["DESCRIPCION"].ToString();
                    }
                    varDato = varDato.TrimStart(',');
                    varDato = varDato.TrimEnd(',');
                    result["MESES"] = varDato;

                    cn.Close();

                    return result;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_inspeccion_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = new T_GENM_GIRO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = new T_GENM_HABILITACION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = new T_MAE_TIPO_INSPECCION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = o_T_Genm_Plan_Vigilancia_DS;
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = o_T_Genm_Giro;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HABILITACION o_T_Genm_Habilitacion = new T_GENM_HABILITACION();
                        o_T_Genm_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = o_T_Genm_Habilitacion;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = o_T_Genm_Persona_Juridica;
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = o_T_Mae_Tipo_Inspeccion;
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_T_Mae_Tipo_Actividad_DS.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Actividad_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = o_T_Mae_Tipo_Actividad_DS;
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_INSPECCION o_T_Genm_Inspeccion = new T_GENM_INSPECCION();
                        o_T_Genm_Inspeccion.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_T_Genm_Inspeccion.X_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INSPECCION = dr["FECHA_INSPECCION"].ToString().Trim();
                        o_T_Genm_Inspeccion.XMATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Add(o_T_Genm_Inspeccion);
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Aerodromo_Nav(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_inspeccion_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HELIPUERTO);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = new T_GENM_GIRO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = new T_GENM_HABILITACION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = new T_MAE_TIPO_INSPECCION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos = new T_MAE_AERODROMO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto = new T_GENM_HELIPUERTO();
                    o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = o_T_Genm_Plan_Vigilancia_DS;
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = o_T_Genm_Giro;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HABILITACION o_T_Genm_Habilitacion = new T_GENM_HABILITACION();
                        o_T_Genm_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = o_T_Genm_Habilitacion;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = o_T_Genm_Persona_Juridica;
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = o_T_Mae_Tipo_Inspeccion;
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_T_Mae_Tipo_Actividad_DS.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Actividad_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = o_T_Mae_Tipo_Actividad_DS;
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_INSPECCION o_T_Genm_Inspeccion = new T_GENM_INSPECCION();
                        o_T_Genm_Inspeccion.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_T_Genm_Inspeccion.X_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INSPECCION = dr["FECHA_INSPECCION"].ToString().Trim();
                        o_T_Genm_Inspeccion.XMATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Add(o_T_Genm_Inspeccion);
                    }

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_AERODROMO o_T_Genm_Persona_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Genm_Persona_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos = o_T_Genm_Persona_Aerodromo;
                    }

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_HELIPUERTO o_T_Genm_Persona_Helipuerto = new T_GENM_HELIPUERTO();
                        o_T_Genm_Persona_Helipuerto.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto = o_T_Genm_Persona_Helipuerto;
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Aerodromo_Nav_Inspector(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_inspeccion_ds_Instr", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_AERODROMO);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HELIPUERTO);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_INSPECTOR);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;
                    cmd.Parameters.Add("In_Flg_Cumplido_Inspector", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Aerodromo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Helipuerto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = new T_GENM_GIRO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = new T_GENM_HABILITACION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = new T_MAE_TIPO_INSPECCION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos = new T_MAE_AERODROMO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto = new T_GENM_HELIPUERTO();
                    o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = o_T_Genm_Plan_Vigilancia_DS;
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = o_T_Genm_Giro;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HABILITACION o_T_Genm_Habilitacion = new T_GENM_HABILITACION();
                        o_T_Genm_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = o_T_Genm_Habilitacion;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = o_T_Genm_Persona_Juridica;
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = o_T_Mae_Tipo_Inspeccion;
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_T_Mae_Tipo_Actividad_DS.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Actividad_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = o_T_Mae_Tipo_Actividad_DS;
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_INSPECCION o_T_Genm_Inspeccion = new T_GENM_INSPECCION();
                        o_T_Genm_Inspeccion.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_T_Genm_Inspeccion.X_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INSPECCION = dr["FECHA_INSPECCION"].ToString().Trim();
                        o_T_Genm_Inspeccion.XMATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Add(o_T_Genm_Inspeccion);
                    }

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_MAE_AERODROMO o_T_Genm_Persona_Aerodromo = new T_MAE_AERODROMO();
                        o_T_Genm_Persona_Aerodromo.XAERODROMO = CShrapEncryption.EncryptString(dr["ID_AERODROMO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Aerodromo.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosAerodromos = o_T_Genm_Persona_Aerodromo;
                    }

                    foreach (DataRow dr in ds.Tables[8].Rows)
                    {
                        T_GENM_HELIPUERTO o_T_Genm_Persona_Helipuerto = new T_GENM_HELIPUERTO();
                        o_T_Genm_Persona_Helipuerto.XHELIPUERTO = CShrapEncryption.EncryptString(dr["ID_HELIPUERTO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Helipuerto.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHelipuerto = o_T_Genm_Persona_Helipuerto;
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Avsec(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_inspeccion_ds_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = new T_GENM_GIRO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = new T_GENM_HABILITACION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = new T_MAE_TIPO_INSPECCION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosCiudad = new T_GENM_CIUDAD();
                    o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = o_T_Genm_Plan_Vigilancia_DS;
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = o_T_Genm_Giro;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HABILITACION o_T_Genm_Habilitacion = new T_GENM_HABILITACION();
                        o_T_Genm_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = o_T_Genm_Habilitacion;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = o_T_Genm_Persona_Juridica;
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = o_T_Mae_Tipo_Inspeccion;
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_T_Mae_Tipo_Actividad_DS.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Actividad_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = o_T_Mae_Tipo_Actividad_DS;
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_INSPECCION o_T_Genm_Inspeccion = new T_GENM_INSPECCION();
                        o_T_Genm_Inspeccion.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_T_Genm_Inspeccion.X_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INSPECCION = dr["FECHA_INSPECCION"].ToString().Trim();
                        o_T_Genm_Inspeccion.XMATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Add(o_T_Genm_Inspeccion);
                    }

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_CIUDAD o_T_Genm_Persona_Ciudad = new T_GENM_CIUDAD();
                        o_T_Genm_Persona_Ciudad.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Ciudad.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosCiudad = o_T_Genm_Persona_Ciudad;
                    }

                    

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_ds_Avsec_Inspector(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_inspe_ds_Avsec_Insp", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD);
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_INSPECTOR);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;
                    cmd.Parameters.Add("In_Flg_Cumplido_Inspector", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR;
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Ciudad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = new T_GENM_GIRO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = new T_GENM_HABILITACION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = new T_MAE_TIPO_INSPECCION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosCiudad = new T_GENM_CIUDAD();
                    o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = o_T_Genm_Plan_Vigilancia_DS;
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = o_T_Genm_Giro;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HABILITACION o_T_Genm_Habilitacion = new T_GENM_HABILITACION();
                        o_T_Genm_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = o_T_Genm_Habilitacion;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = o_T_Genm_Persona_Juridica;
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = o_T_Mae_Tipo_Inspeccion;
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_T_Mae_Tipo_Actividad_DS.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Actividad_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = o_T_Mae_Tipo_Actividad_DS;
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_INSPECCION o_T_Genm_Inspeccion = new T_GENM_INSPECCION();
                        o_T_Genm_Inspeccion.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_T_Genm_Inspeccion.X_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INSPECCION = dr["FECHA_INSPECCION"].ToString().Trim();
                        o_T_Genm_Inspeccion.XMATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Add(o_T_Genm_Inspeccion);
                    }

                    foreach (DataRow dr in ds.Tables[7].Rows)
                    {
                        T_GENM_CIUDAD o_T_Genm_Persona_Ciudad = new T_GENM_CIUDAD();
                        o_T_Genm_Persona_Ciudad.XCIUDAD = CShrapEncryption.EncryptString(dr["ID_CIUDAD"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Ciudad.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosCiudad = o_T_Genm_Persona_Ciudad;
                    }

                    

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_insp_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_select_inspeccion_insp_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.INSPECTOR_PROGRAMA);
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = new T_GENM_GIRO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = new T_GENM_HABILITACION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = new T_MAE_TIPO_INSPECCION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = o_T_Genm_Plan_Vigilancia_DS;
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = o_T_Genm_Giro;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HABILITACION o_T_Genm_Habilitacion = new T_GENM_HABILITACION();
                        o_T_Genm_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = o_T_Genm_Habilitacion;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = o_T_Genm_Persona_Juridica;
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = o_T_Mae_Tipo_Inspeccion;
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_T_Mae_Tipo_Actividad_DS.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Actividad_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = o_T_Mae_Tipo_Actividad_DS;
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_INSPECCION o_T_Genm_Inspeccion = new T_GENM_INSPECCION();
                        o_T_Genm_Inspeccion.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_T_Genm_Inspeccion.X_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INSPECCION = dr["FECHA_INSPECCION"].ToString().Trim();
                        o_T_Genm_Inspeccion.XMATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Inspeccion.XID_INSPECTOR = Convert.ToInt32(dr["ID_INSPECTOR_PROGRAMA"].ToString().Trim());
                        o_T_Genm_Inspeccion.ID_USUARIO_REG = Convert.ToInt32(dr["ID_INSPECTOR_CUMPLE"].ToString().Trim());
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Add(o_T_Genm_Inspeccion);
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }


        public T_GENM_PLAN_VIGI_ANUAL_DS prd_select_inspeccion_Admin(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_select_inspeccion_ds_admin", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;
                    cmd.Parameters.Add("In_Flg_Condicion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO_INSPECTOR.ToString().Trim();
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_INSPECTOR.ToString().Trim();//INSPECTOR PARTICIPANTE
                    cmd.Parameters.Add("Out_Cur_Plan_Vigilancia_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Habilitacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Tipo_Actividad_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = new T_GENM_GIRO();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = new T_GENM_HABILITACION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = new T_MAE_TIPO_INSPECCION();
                    o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = new T_MAE_TIPO_ACTIVIDAD_DS();
                    o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones = new List<T_GENM_INSPECCION>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(dr["ID_PLAN_VIGILANCIA_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPlanVigilanciaDS = o_T_Genm_Plan_Vigilancia_DS;
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_GENM_GIRO o_T_Genm_Giro = new T_GENM_GIRO();
                        o_T_Genm_Giro.XGIRO = CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Giro.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosGiro = o_T_Genm_Giro;
                    }

                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_GENM_HABILITACION o_T_Genm_Habilitacion = new T_GENM_HABILITACION();
                        o_T_Genm_Habilitacion.XHABILITACION = CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Habilitacion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosHabilitacion = o_T_Genm_Habilitacion;
                    }

                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PERSONA_JURIDICA o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA();
                        o_T_Genm_Persona_Juridica.XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Genm_Persona_Juridica.RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosPersonaJuridica = o_T_Genm_Persona_Juridica;
                    }

                    foreach (DataRow dr in ds.Tables[4].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(dr["ID_TIPO_INSPECCION"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoInspeccion = o_T_Mae_Tipo_Inspeccion;
                    }

                    foreach (DataRow dr in ds.Tables[5].Rows)
                    {
                        T_MAE_TIPO_ACTIVIDAD_DS o_T_Mae_Tipo_Actividad_DS = new T_MAE_TIPO_ACTIVIDAD_DS();
                        o_T_Mae_Tipo_Actividad_DS.XTIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(dr["ID_TIPO_ACTIVIDAD_DS"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Actividad_DS.DESCRIPCION = dr["DESCRIPCION"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.datosTipoActividadDS = o_T_Mae_Tipo_Actividad_DS;
                    }

                    foreach (DataRow dr in ds.Tables[6].Rows)
                    {
                        T_GENM_INSPECCION o_T_Genm_Inspeccion = new T_GENM_INSPECCION();
                        o_T_Genm_Inspeccion.DES_ANIO = dr["DES_ANIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.DES_MES = dr["DES_MES"].ToString().Trim();
                        o_T_Genm_Inspeccion.X_INSPECTOR = dr["NOMBRE_INSPECTOR"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INICIO = dr["FECHA_INICIO"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_FIN = dr["FECHA_FIN"].ToString().Trim();
                        o_T_Genm_Inspeccion.XFECHA_INSPECCION = dr["FECHA_INSPECCION"].ToString().Trim();
                        o_T_Genm_Inspeccion.XMATRICULA = dr["MATRICULA"].ToString().Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.listaInspecciones.Add(o_T_Genm_Inspeccion);
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public Dictionary<string, object> prd_reg_plan_air_cont_base(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_reg_plan_air_cont_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS).Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO).ToString();
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO).ToString();
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;

                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = "0";
                    cmd.Parameters.Add("In_Flg_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = string.Empty;
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = 0;

                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = Cantidad;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public Dictionary<string, object> prd_reg_plan_ope_cont_base(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Cantidad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_reg_plan_ope_cont_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Direccion_Coordinacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Nacional", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL).ToString();
                    cmd.Parameters.Add("In_Id_Tipo_Lugar_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS).Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_AnualDS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO).ToString();
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO).ToString();
                    cmd.Parameters.Add("In_Id_Coorditecgiro_Tipinspec", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinaciontec_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Lugar", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Distrito", OracleDbType.Char, ParameterDirection.Input).Value = DataUtil.ObjectToStringTryParse(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO).Trim().Equals(string.Empty) ? "0" : CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Flg_Estado", OracleDbType.Char, ParameterDirection.Input).Value = Convert.ToInt16(o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO).ToString();
                    cmd.Parameters.Add("In_Id_Usuario_Reg", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                    cmd.Parameters.Add("In_Fec_Reg", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;

                    cmd.Parameters.Add("In_Flg_Reprogramado", OracleDbType.Char, ParameterDirection.Input).Value = "0";
                    cmd.Parameters.Add("In_Flg_Observacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = string.Empty;
                    cmd.Parameters.Add("In_Id_Plan_Vigi_Anual_Rep", OracleDbType.Int32, ParameterDirection.Input).Value = 0;

                    cmd.Parameters.Add("In_Cantidad", OracleDbType.Int32, ParameterDirection.Input).Value = Cantidad;

                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Reg", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cantidad_Borradas", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    cn.Close();

                    Dictionary<string, object> result = new Dictionary<string, object>();

                    result.Add("flag", Convert.ToBoolean(Convert.ToInt16(cmd.Parameters[28].Value.ToString().Trim())));
                    result.Add("message", cmd.Parameters[29].Value.ToString().Trim());

                    return result;
                }
            }
        }

        public int prd_get_tipo_susp_pv(string In_Id_Plan_Vigilancia, string In_Id_Persona_Juridica, string In_Id_Giro, string In_Id_Habilitacion, string In_Id_Mes)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_get_tipo_susp_pv", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Persona_Juridica.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Giro.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Habilitacion.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(In_Id_Mes.Trim(), VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Var_Tipo_Documento", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    int valor = Convert.ToInt32(cmd.Parameters[5].Value.ToString().Trim());
                    /*
                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        aleatorio = dr["ALEATORIO"].ToString().Trim();

                    }
                    */
                    cn.Close();
                    return valor;

                }
            }
        }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_list_insp_x_cumplir_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_list_insp_x_cumplir_ds", cn))
                {



                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_MES;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("Out_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    
                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_T_Genm_Plan_Vigi.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"].ToString());
                        o_T_Genm_Plan_Vigi.XID_ANO = dr["ANIO"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_MES = dr["DES_MES"].ToString();
                        o_T_Genm_Plan_Vigi.XID_GIRO = dr["DES_GIRO"].ToString();
                        o_T_Genm_Plan_Vigi.XID_HABILITACION = dr["DES_HABILITACION"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Plan_Vigi.XID_TIPO_INSPECCION = dr["DES_TIPO_INSPECCION"].ToString();
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(o_T_Genm_Plan_Vigi);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public List<T_GENM_PLAN_VIGI_ANUAL_DS> prd_list_insp_pv_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_list_insp_pv_ds", cn))
                {



                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_MES;
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO;
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION;
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA;
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_INSPECTOR;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("Out_Inspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Flg_Planificado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_PLANIFICADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_T_Genm_Plan_Vigi.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"].ToString());
                        o_T_Genm_Plan_Vigi.XID_ANO = dr["ANIO"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_MES = dr["DES_MES"].ToString();
                        o_T_Genm_Plan_Vigi.XID_GIRO = dr["DES_GIRO"].ToString();
                        o_T_Genm_Plan_Vigi.XID_HABILITACION = dr["DES_HABILITACION"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Plan_Vigi.XID_TIPO_INSPECCION = dr["DES_TIPO_INSPECCION"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_ESTADO = dr["ESTADO_INSPECCION"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_LUGAR = dr["DES_LUGAR"].ToString();
                        o_T_Genm_Plan_Vigi.LOGIN = dr["LOGIN"].ToString();
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(o_T_Genm_Plan_Vigi);
                    }

                    cn.Close();
                    return l_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_emp_discrep_avsec(string Id_Plan_Vigilancia, string Id_Ciudad, string Id_Giro)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_emp_discrep_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad.Trim();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Giro.Trim();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]),                                                   
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString()
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public Dictionary<string, object> prd_aprueba_pv_masiva_ds(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int Id_PorAprobar, int Id_Aprobado)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_aprueba_pv_masiva_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Usuario_Act", OracleDbType.Int32, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                    cmd.Parameters.Add("In_Fec_Act", OracleDbType.Date, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_PorApro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_PorAprobar;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi_Apro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Aprobado;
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

        public List<T_GENM_USUARIO> prd_mail_insp_res_masivo(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_insp_res_masivo", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;                    
                    cmd.Parameters.Add("Out_Cur_Inpector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_mail_inspector_x_ct(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_inspector_x_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_Email", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_ANIO"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_CT"]).Trim();
                        o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = DataUtil.ObjectToStringTryParse(dr["NOMBRE_CT"]).Trim(); 
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_empresas_avsec_ct(string XID_COORDINACION_TECNICA, string Id_Plan_Vigilancia)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_empresas_avsec_ct", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Coodinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                    l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = "0",
                                RAZON_SOCIAL = "TODOS"
                            }
                        );

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Persona_Juridica.Add(
                            new T_GENM_PERSONA_JURIDICA()
                            {
                                XPERSONAJURIDICA = CShrapEncryption.EncryptString(dr["ID_PERSONA_JURIDICA"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_GIRO"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_HABILITACION"].ToString(), VariablesWeb.AuthKey)
                                                    + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString(), VariablesWeb.AuthKey),
                                RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString() + " GIRO: " + dr["DESCRIPCION"].ToString() + ((dr["DESCRIPCION_HABILITACION"].ToString().Trim().Length > 0) ? " - " + dr["DESCRIPCION_HABILITACION"].ToString().Trim() : string.Empty)
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Persona_Juridica;
                }
            }
        }

        public StringBuilder prd_sel_plan_vigi_anual_ds_editable_insp(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, bool flgCoordinador, bool Id_Check_Inspector, int Id_Estado_PorAprobar = 0)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_sel_plan_vigi_anual_edit", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Cur_PlanVigilanciaAnual", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_TipoInspeccion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Lugar", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Estado_Plan_Vigi", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Estado_Plan_PorApro", OracleDbType.Int32, ParameterDirection.Input).Value = Id_Estado_PorAprobar;
                    cmd.Parameters.Add("Out_Cantidad", OracleDbType.Int32).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO, VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Helipuerto", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO, VariablesWeb.AuthKey));

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    int CANTIDAD_PORAPROBAR = 0;
                    da.Fill(ds);

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS obj_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        obj_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGI_ANUAL_DS = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGI_ANUAL_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PLAN_VIGILANCIA_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ANO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DIRECCION_COORDINACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_NACIONAL = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_NACIONAL"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_ESTADO_PLAN_VIGI_ANUALDS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_PLANIFICADO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_PLANIFICADO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.FLG_CUMPLIDO = DataUtil.ObjectToBoolean(Convert.ToInt16(dr["FLG_CUMPLIDO"].ToString()));
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDITECGIRO_TIPINSPEC"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACIONTEC_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_GIRO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_ACTIVIDAD_DS"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_HABILITACION"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_PERSONA_JURIDICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_COORDINACION_TECNICA"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.ASIGNADO = 0;
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_AERODROMO"]), VariablesWeb.AuthKey);
                        obj_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(dr["ID_HELIPUERTO"]), VariablesWeb.AuthKey);
                        CANTIDAD_PORAPROBAR = DataUtil.ObjectToIntTryParse(dr["TotalPorAprobar"]);
                        obj_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = DataUtil.ObjectToIntTryParse(dr["ID_USUARIO_REG"]);
                        l_T_Genm_Plan_Vigi_Anual_DS.Add(obj_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    List<T_MAE_MES> l_T_Mae_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_T_Mae_Mes = new T_MAE_MES();
                        o_T_Mae_Mes.XMES = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_MES"]), VariablesWeb.AuthKey);
                        o_T_Mae_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]).Trim().ToUpper();
                        l_T_Mae_Mes.Add(o_T_Mae_Mes);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes = l_T_Mae_Mes;

                    List<T_MAE_TIPO_INSPECCION> l_T_Mae_Tipo_Inspeccion = new List<T_MAE_TIPO_INSPECCION>();
                    foreach (DataRow dr in ds.Tables[2].Rows)
                    {
                        T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION();
                        o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_INSPECCION"]), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDITECGIRO_TIPINSPEC"].ToString().Trim(), VariablesWeb.AuthKey)
                                                                        + "^" + CShrapEncryption.EncryptString(dr["ID_COORDINACIONTEC_GIRO"].ToString().Trim(), VariablesWeb.AuthKey);
                        o_T_Mae_Tipo_Inspeccion.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_INSPECCION"]).Trim().ToUpper();
                        o_T_Mae_Tipo_Inspeccion.COLOR = DataUtil.ObjectToStringTryParse(dr["COLOR"]).Trim().ToUpper();
                        l_T_Mae_Tipo_Inspeccion.Add(o_T_Mae_Tipo_Inspeccion);
                    }
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion;

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_ObjRuta = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[3].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS objPlanRuta = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        objPlanRuta.XID_TIPO_LUGAR_DS = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_TIPO_LUGAR_DS"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_LUGAR = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_LUGAR"]), VariablesWeb.AuthKey);
                        objPlanRuta.XID_DISTRITO = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(dr["ID_DISTRITO"]), VariablesWeb.AuthKey);
                        objPlanRuta.DESCRIPCION_LUGAR = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION_LUGAR"]).Trim();
                        l_ObjRuta.Add(objPlanRuta);
                    }

                    CANTIDAD_PORAPROBAR = DataUtil.ObjectToInt32(cmd.Parameters[11].Value.ToString());


                    if (Id_Check_Inspector)
                    {
                        l_T_Genm_Plan_Vigi_Anual_DS = l_T_Genm_Plan_Vigi_Anual_DS.Where(p => p.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList();
                    }

                    StringBuilder StrHtml = new StringBuilder();
                    int ContadoTotal = 0;

                    StrHtml.Append("<div class='table-responsive' >");
                    StrHtml.Append("<input type='hidden' id='hdCantidadPorAprobar' value='" + CANTIDAD_PORAPROBAR.ToString().Trim() + "' />");
                    StrHtml.Append("<table class='table table-striped table-bordered table-hover'>");
                    StrHtml.Append("<thead>");
                    StrHtml.Append("<tr>");
                    StrHtml.Append("<th>Meses</th>");

                    foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                    {
                        StrHtml.Append("<th data-month='" + o_T_Mae_Mes.XMES + "' > " + o_T_Mae_Mes.DESCRIPCION.ToUpper() + " </th>");
                    }
                    StrHtml.Append("<th>Total</th>");
                    StrHtml.Append("</tr>");
                    StrHtml.Append("</thead>");
                    StrHtml.Append("<tbody>");

                    foreach (T_MAE_TIPO_INSPECCION o_T_Mae_Tipo_Inspeccion in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion)
                    {
                        string[] ArrayIndexTipoInspeccion = o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION.Split('^');

                        StrHtml.Append("<tr>");
                        StrHtml.Append("<td style=' background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'>" + o_T_Mae_Tipo_Inspeccion.DESCRIPCION + "</td>");

                        int contador = 0;
                        foreach (T_MAE_MES o_T_Mae_Mes in o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes)
                        {
                            int total = l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == ArrayIndexTipoInspeccion[0]
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0).Count();
                            StrHtml.Append("<td " + (total > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " class='objectDataProgramado' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' > "
                                                  + "<div class='input-group inputNumber' style='display:none;width: 80px;'>"
                                                  + "<input data-aerodromo='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO + "' data-helipuerto='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO + "' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' style='width:56px;' type='number' min='0' max='99' class='form-control inputInspecciones' value='" + total.ToString() + "' />"
                                                  + "<div class='input-group-btn '>"
                                                  + "<button type='button' style='width: 31px;' class='btn btn-default InspeccionesProgramadasMes' data-month='" + o_T_Mae_Mes.XMES + "' data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' data-aerodromo='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO + "' data-helipuerto='" + o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO + "' ><i class='glyphicon glyphicon-search'></i></button>"
                                                  + "</div></div>"
                                                  + "<div class='divDetail'>" + total.ToString() + "</div> </td>");
                            contador = contador + total;

                            l_T_Genm_Plan_Vigi_Anual_DS.Where(item => item.XID_TIPO_INSPECCION == ArrayIndexTipoInspeccion[0]
                                                                                    && item.XID_MES == o_T_Mae_Mes.XMES
                                                                                    && item.ASIGNADO == 0
                                                                                    )
                                                       .ToList()
                                                       .ForEach(item => item.ASIGNADO = 1);


                        }

                        StrHtml.Append("<td " + (contador > 0 ? "style='background-color: " + o_T_Mae_Tipo_Inspeccion.COLOR + "'" : "") + " >" + contador.ToString() + "</td>");
                        ContadoTotal = ContadoTotal + contador;

                        if (flgCoordinador)
                        {
                            StrHtml.Append("<td>"
                                            + (contador > 0 ? "<span data-inspeccion ='" + o_T_Mae_Tipo_Inspeccion.XTIPOINSPECCION + "' class='glyphicon glyphicon-remove-circle btnDesaprobacionMasivaInspeccion'></span>" : "")
                                            + "</td>");
                        }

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

        public Dictionary<string, object> prd_inserta_aprobacion_masiva(XElement xEleInspecciones)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_inserta_aprobacion_masiva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();                    
                    cmd.Parameters.Add("In_EleInspeccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInspecciones.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> prd_inserta_desaprueba_masiva(XElement xEleInspecciones)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_inserta_desaprueba_masiva", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleInspeccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInspecciones.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_sel_insp_aerodro_admin(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_sel_insp_aerodro_admin", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PLAN_VIGILANCIA_DS);
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_GIRO);
                    cmd.Parameters.Add("In_Id_Habilitacion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_PERSONA_JURIDICA);
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_INSPECCION);
                    cmd.Parameters.Add("In_Id_Tipo_Actividad_DS", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS);
                    cmd.Parameters.Add("In_Flg_Programado", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_REPROGRAMADO;
                    cmd.Parameters.Add("In_Flg_Cumplido", OracleDbType.Char, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XFLG_CUMPLIDO;                    
                    cmd.Parameters.Add("In_Id_Inspector", OracleDbType.Varchar2, ParameterDirection.Input).Value = o_T_Genm_Plan_Vigi_Anual_DS.XID_INSPECTOR.ToString().Trim();//INSPECTOR PARTICIPANTE
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = DataUtil.ObjectToIntTryParse(o_T_Genm_Plan_Vigi_Anual_DS.ID_AERODROMO);                    
                    cmd.Parameters.Add("Out_Inspecciones_DS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    
                    o_T_Genm_Plan_Vigi_Anual_DS.l_T_Inspecciones_No_Cumplidas = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_T_Genm_Plan_Vigi.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(dr["ID_PLAN_VIGI_ANUAL_DS"].ToString());
                        o_T_Genm_Plan_Vigi.XID_ANO = dr["DESC_ANIO"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_MES = dr["DESC_MES"].ToString();
                        o_T_Genm_Plan_Vigi.XID_GIRO = dr["DESC_GIRO"].ToString();
                        o_T_Genm_Plan_Vigi.XID_HABILITACION = dr["DESC_HABILITACION"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_RAZON_SOCIAL = dr["RAZON_SOCIAL"].ToString();
                        o_T_Genm_Plan_Vigi.XID_TIPO_INSPECCION = dr["DESC_TIPO_INSPECCION"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_ESTADO = dr["ESTADO_INSPECCION"].ToString();
                        o_T_Genm_Plan_Vigi.DESCRIPCION_AERODROMO = dr["DESC_AERODROMO"].ToString();
                        //o_T_Genm_Plan_Vigi.DESCRIPCION_LUGAR = dr["DES_LUGAR"].ToString();
                        o_T_Genm_Plan_Vigi.LOGIN = dr["LOGIN"].ToString();
                        o_T_Genm_Plan_Vigi_Anual_DS.l_T_Inspecciones_No_Cumplidas.Add(o_T_Genm_Plan_Vigi);
                    }

                    cn.Close();
                    return o_T_Genm_Plan_Vigi_Anual_DS;
                }
            }
        }

        public List<T_GENM_GIRO> prd_emp_giro_discrep_avsec(string Id_Plan_Vigilancia, string Id_Ciudad)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_REPORTE_PLAN_VIGILANCIA_DS.prd_emp_giro_discrep_avsec", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Plan_Vigilancia_DS", OracleDbType.Int32, ParameterDirection.Input).Value = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Plan_Vigilancia.Trim(), VariablesWeb.AuthKey));
                    cmd.Parameters.Add("In_Id_Ciudad", OracleDbType.Varchar2, ParameterDirection.Input).Value = Id_Ciudad.Trim();
                    cmd.Parameters.Add("Out_Cur_Empresa", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        l_T_Genm_Giro.Add(
                            new T_GENM_GIRO()
                            {
                                ID_GIRO = DataUtil.ObjectToIntTryParse(dr["ID_GIRO"]),
                                DESCRIPCION = dr["DES_GIRO"].ToString()
                            });
                    }

                    cn.Close();
                    return l_T_Genm_Giro;
                }
            }
        }

        public Dictionary<string, object> prd_desaprueba_masiva_avs(XElement xEleInspecciones)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_RPT_PLAN_VIGILANCIA_DS.prd_desaprueba_masiva_avs", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_EleInspeccion", OracleDbType.XmlType, ParameterDirection.Input).Value = xEleInspecciones.ToString();
                    cmd.Parameters.Add("Out_Flg_Result", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Message", OracleDbType.Varchar2, 2000).Direction = ParameterDirection.Output;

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

        public List<T_GENM_USUARIO> prd_mail_insp_financiera(int In_Id_Coordinacion_Tecnica)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_mail_insp_financiera", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Coordinacion_Tecnica", OracleDbType.Int32, ParameterDirection.Input).Value = In_Id_Coordinacion_Tecnica;
                    cmd.Parameters.Add("Out_Cur_Inpector", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

        public Dictionary<string, object> prd_aprobar_aga_masiv_ds(string XID_GIRO, string XID_AERODROMO, string XID_PERSONA_JURIDICA)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_PLAN_VIGILANCIA_DS.prd_aprobar_aga_masiv_ds", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Giro", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_GIRO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Aerodromo", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_AERODROMO, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("In_Id_Persona_Juridica", OracleDbType.Int32, ParameterDirection.Input).Value = CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA, VariablesWeb.AuthKey);
                    cmd.Parameters.Add("Out_Giro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Persona_Juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);
                    Dictionary<string, object> result = new Dictionary<string, object>();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        result["GIRO"] = dr["DESCRIPCION"].ToString().Trim();
                    }

                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        result["RAZON_SOCIAL"] = dr["RAZON_SOCIAL"].ToString() + " AERODROMO: " + dr["DESCRIPCION_AERODROMO"].ToString().Trim() + " OACI: " + dr["OACI"].ToString().Trim() + " - " + dr["DESCRIPCION_CIUDAD"].ToString().Trim();
                    }
                    cn.Close();

                    return result;
                }
            }
        }

        public T_GENM_PLAN_VIGI_ANUAL_DS prd_get_programacion_base(T_GENM_PLAN_VIGI_ANUAL_DS o_Vigilancia_RBS)
        {
            using (OracleConnection cn = new OracleConnection(cadena))
            {
                using (OracleCommand cmd = new OracleCommand("PCK_VIGILANCIA_RBS.prd_get_programacion_base", cn))
                {
                    cmd.BindByName = true;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    cmd.Parameters.Add("In_Id_Ano", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vigilancia_RBS.ID_ANO;
                    cmd.Parameters.Add("In_Id_Mes", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vigilancia_RBS.ID_MES;
                    cmd.Parameters.Add("In_Id_Tipo_Inspeccion", OracleDbType.Int32, ParameterDirection.Input).Value = o_Vigilancia_RBS.ID_TIPO_INSPECCION;
                    cmd.Parameters.Add("Out_Cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
                    cmd.Parameters.Add("Out_Cur_Mes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    OracleDataAdapter da = new OracleDataAdapter(cmd);

                    T_GENM_PLAN_VIGI_ANUAL_DS o_Datos = new T_GENM_PLAN_VIGI_ANUAL_DS();

                    DataSet ds = new DataSet();
                    da.Fill(ds);

                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_Data_Inspeccion = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();
                    foreach (DataRow dr in ds.Tables[0].Rows)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS o_Data_Inspeccion = new T_GENM_PLAN_VIGI_ANUAL_DS();
                        o_Data_Inspeccion.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Data_Inspeccion.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(dr["RAZON_SOCIAL"]);
                        o_Data_Inspeccion.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(dr["ID_PERSONA_JURIDICA"]);
                        l_Data_Inspeccion.Add(o_Data_Inspeccion);
                    }
                    o_Datos.l_T_GENM_PLAN_VIGI_ANUAL_DS = l_Data_Inspeccion;

                    List<T_MAE_MES> l_Data_Mes = new List<T_MAE_MES>();
                    foreach (DataRow dr in ds.Tables[1].Rows)
                    {
                        T_MAE_MES o_Data_Mes = new T_MAE_MES();
                        o_Data_Mes.ID_MES = DataUtil.ObjectToIntTryParse(dr["ID_MES"]);
                        o_Data_Mes.DESCRIPCION = DataUtil.ObjectToStringTryParse(dr["DESCRIPCION"]);
                        l_Data_Mes.Add(o_Data_Mes);
                    }
                    o_Datos.l_T_Mae_Mes = l_Data_Mes;

                    cn.Close();
                    return o_Datos;

                }
            }
        }

    }
}
