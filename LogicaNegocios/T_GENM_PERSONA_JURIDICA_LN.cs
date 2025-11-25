using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    //Persona Juridica LN
    public class T_GENM_PERSONA_JURIDICA_LN
    {
        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_persona_juridica(string Filtro_Razon_Social, string Filtro_Ruc, int NumPag, int CantRegxPag)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_pagina_persona_juridica(Filtro_Razon_Social, Filtro_Ruc, NumPag, CantRegxPag);
        }
        public T_GENM_PERSONA_JURIDICA prd_detalle_persona_juridica(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_detalle_persona_juridica(o_TMAE_PERSONAJURIDICA);
        }
        public Dictionary<string, object> prd_inserta_persona_juridica(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_inserta_persona_juridica(o_TMAE_PERSONAJURIDICA);
        }
        public Dictionary<string, object> prd_actualiza_persona_juridica(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_actualiza_persona_juridica(o_TMAE_PERSONAJURIDICA);
        }
        //public List<T_GENM_PERSONA_JURIDICA> prd_pagina_persona_juridica(int Filtro_Coordinacion_Tecnica, int Filtro_Giro, string Filtro_Razon_Social, string Filtro_Ruc, string Filtro_Certificado, int NumPag, int CantRegxPag)
        //{
        //    return new T_GENM_PERSONA_JURIDICA_DA().prd_pagina_persona_juridica(Filtro_Coordinacion_Tecnica, Filtro_Giro, Filtro_Razon_Social, Filtro_Ruc, Filtro_Certificado, NumPag, CantRegxPag);
        //}
        public List<T_GENM_PERSONA_JURIDICA> prd_select_persona_juridica(string XPERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_select_persona_juridica(XPERSONAJURIDICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_det_persona_juridica(string XPERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_det_persona_juridica(XPERSONAJURIDICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certificada()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_juridica_certificada();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certificadas(string XTIPOINSPECTOR)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_juridica_certificadas(XTIPOINSPECTOR);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_navegacion(string XTIPOINSPECTOR, int Id_Coordinacion_navegacion)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_juridica_navegacion(XTIPOINSPECTOR, Id_Coordinacion_navegacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certi_auto(string XTIPOINSPECTOR, int Id_Coordinacion_aerodromo)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_juridica_certi_auto(XTIPOINSPECTOR, Id_Coordinacion_aerodromo);
        }
        public string prd_sel_perjuri_tip_inspec_ds(string IDTIPOINSPECTOR)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_perjuri_tip_inspec_ds(IDTIPOINSPECTOR);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_pag_razon_social(string txtRazonSocial, string txtRuc, int NumPag = 1, int CantRegxPag = 10 )
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_select_pag_razon_social(txtRazonSocial, txtRuc, NumPag, CantRegxPag);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_razon_social()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_select_razon_social();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_razon_social_pa()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_select_razon_social_pa();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_empresas_nacional()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_select_empresas_nacional();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pjuridica(string XPERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pjuridica(XPERSONAJURIDICA);
        }
        public BEReportePersonaJuridica prd_select_prepara_reporte_pj()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_select_prepara_reporte_pj();
        }

        public StringBuilder rptPersonaJuridica(string Id_Persona_Juridica)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFoot = new StringBuilder();

            T_GENM_PERSONA_JURIDICA T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_DA().prd_select_reporte_general_pj(Id_Persona_Juridica);

            strTable.Append("<table border='1'>");

            strTable.Append("<thead>");

            foreach (T_GENM_PERSONA_JURIDICA objPersonaJur in T_Genm_Persona_Juridica.T_Genm_Persona_Juridica)
            {
                if (T_Genm_Persona_Juridica.ListaCertificacion.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA).Count() > 0 ||
                    T_Genm_Persona_Juridica.ListaAutorizacion.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA).Count() > 0 ||
                    T_Genm_Persona_Juridica.ListaContacto.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA).Count() > 0)
                {
                    strTableHeader.Append("<tr>");

                    strTableHeader.Append("<th colspan = '3' width='200px' style='background-color: #3079C6;text-align: center;'>");
                    strTableHeader.Append("<h5 style='color:#FFFFFF'>");
                    strTableHeader.Append("EMPRESA : " + objPersonaJur.RAZON_SOCIAL);
                    strTableHeader.Append("</h5>");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("<th colspan = '1' width='50px' style='background-color: #3079C6;text-align: center;'>");
                    strTableHeader.Append("<h5 style='color:#FFFFFF'>");
                    strTableHeader.Append("RUC : " + objPersonaJur.RUC);
                    strTableHeader.Append("</h5>");
                    strTableHeader.Append("</th>");

                    strTableHeader.Append("</tr>");
                    



                    if (T_Genm_Persona_Juridica.ListaContacto.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA).Count() > 0)
                    {

                        strTableHeader.Append("<tr>");
                        strTableHeader.Append("<th colspan = '4' style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Contactos");
                        strTableHeader.Append("</th>");
                        strTableHeader.Append("</tr>");


                        strTableHeader.Append("<tr>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Apellidos y Nombres");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Cargo");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Correo");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Telefono");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("</tr>");

                        foreach (T_GENM_CONTACTO obj in T_Genm_Persona_Juridica.ListaContacto.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA))
                        {

                            strTableHeader.Append("<tr>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.APELLIDOS+ " " + obj.NOMBRES);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.CARGO_DESCRIPCION);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.CORREO);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.TELEFONO);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("</tr>");

                        }


                    }


                    if (T_Genm_Persona_Juridica.ListaAutorizacion.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA).Count() > 0)
                    {
                        strTableHeader.Append("<tr>");
                        strTableHeader.Append("<th colspan = '4' style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Autorización");
                        strTableHeader.Append("</th>");
                        strTableHeader.Append("</tr>");

                        strTableHeader.Append("<tr>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Autorización");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("tipo de Autorización");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Estado");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Resolucion Directorial");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("</tr>");

                        foreach (T_GENM_AUTORIZACION obj in T_Genm_Persona_Juridica.ListaAutorizacion.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA))
                        {

                            strTableHeader.Append("<tr>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.TIPO_AUTORIZACION_ORIGEN);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.TIPO_AUTORIZACION);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.TIPO_ESTADO);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.RESOLUCION_DIRECTORIAL);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("</tr>");

                        }
                        
                    }


                    if (T_Genm_Persona_Juridica.ListaCertificacion.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA).Count() > 0)
                    {

                        strTableHeader.Append("<tr>");
                        strTableHeader.Append("<th colspan = '4' style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Certificación");
                        strTableHeader.Append("</th>");
                        strTableHeader.Append("</tr>");


                        strTableHeader.Append("<tr>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Giro");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Estado de Certificación");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Nro. de Certificado");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("<th style='background-color: #9BC2E6;text-align: center;'>");
                        strTableHeader.Append("Nombre Base Principal");
                        strTableHeader.Append("</th>");

                        strTableHeader.Append("</tr>");

                        foreach (T_GENM_CERTIFICACION obj in T_Genm_Persona_Juridica.ListaCertificacion.Where(p => p.ID_PERSONA_JURIDICA == objPersonaJur.ID_PERSONA_JURIDICA))
                        {

                            strTableHeader.Append("<tr>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.TIPO_GIRO);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.TIPO_ESTADO_CERT);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.NRO_CERTIFICADO);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("<td>");
                            strTableHeader.Append(obj.NOMBRE_BASE_PRINCIPAL);
                            strTableHeader.Append("</td>");

                            strTableHeader.Append("</tr>");

                        }


                    }


                    //strTableHeader.Append("<tr>");
                    //strTableHeader.Append("<th colspan = '4'>");
                    //strTableHeader.Append(" ");
                    //strTableHeader.Append("</th>");
                    //strTableHeader.Append("</tr>");

                }
            }
            strTable.Append(strTableHeader.ToString());

            strTable.Append("</thead>");

            strTableBody.Append("<tbody>");

            strTableBody.Append("</tbody>");


            strTableFoot.Append("</table>");

            strTable.Append(strTableBody.ToString());
            strTable.Append(strTableFoot.ToString());

            return strTable;
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_coord_tecnica(int In_Coordinacion_Tecnica)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_air_ope_coord_tecnica(In_Coordinacion_Tecnica);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_insp(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_air_ope_cord_tec_insp(In_Coordinacion_Tecnica, In_Id_Inspector, In_Ano);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_jur_pv_cumpli(int In_Id_Plan_Vigilancia, int In_Id_Giro, int In_Id_Habilitacion, int Id_Inspector)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_per_jur_pv_cumpli(In_Id_Plan_Vigilancia, In_Id_Giro, In_Id_Habilitacion, Id_Inspector);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_air_ope_cord_tec_inter(int In_Coordinacion_Tecnica)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_air_ope_cord_tec_inter(In_Coordinacion_Tecnica);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_nac_inter(string XTIPOINSPECTOR)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_juridica_nac_inter(XTIPOINSPECTOR);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_airope_cortec_ins_int(int In_Coordinacion_Tecnica, string In_Id_Inspector, string In_Ano)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_airope_cortec_ins_int(In_Coordinacion_Tecnica, In_Id_Inspector, In_Ano);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_jur_vig_baja(string Id_Plan_Vigilancia)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_per_jur_vig_baja(Id_Plan_Vigilancia);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_per_cert(string Id_Giro, string Id_Rap)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_per_cert(Id_Giro, Id_Rap);
        }

        public StringBuilder prd_Get_Rpt_Certificacion(string Id_Giro, string Id_Rap, string Id_Persona_Juridica)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();
            StringBuilder strTableTotal = new StringBuilder();

            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyBeginEnd = new StringBuilder();

            T_GENM_PERSONA_JURIDICA T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_DA().prd_sel_rpt_cert(Id_Giro, Id_Rap, Id_Persona_Juridica);

            
            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Plan de Vigilancia Anual</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<img src='http://www.codigopostal.gob.pe/images/mtcLogo.png' style='float:left'/>");
            strBodyBegin.Append("<br>");
            strBodyBegin.Append("<br>");

            strBodyBegin.Append("<h4 style='font-family: Calibri;'>");
            strBodyBegin.Append("<strong><h4>LISTADO DE EMPRESAS CERTIFICADAS </h4></strong>");
            strBodyBegin.Append("</h4>");
            strBodyBeginEnd.Append("</body>");
            strBodyBeginEnd.Append("</html>");

            strTableBody.Append("<table border='3' class='table table-striped table-bordered table-hover table-condensed'>");
            strTableBody.Append("<tr>");

            strTableBody.Append("<td width='50px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>ITEM</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='300px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>GIRO</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='300px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>EMPRESA</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='100px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>RUC</strong>");
            strTableBody.Append("</td>");                     

            strTableBody.Append("<td width='120px' style='text-align: center; background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>CERTIFICADO</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='100px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>RAP</strong>");
            strTableBody.Append("</td>");
                        
            strTableBody.Append("<td width='180px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>F. CERTIFICADO</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='180px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>F. CADUCIDAD</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='50px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>FASE</strong>");
            strTableBody.Append("</td>");
            
            strTableBody.Append("<td width='150px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>ESTADO CERT.</strong>");
            strTableBody.Append("</td>");
            
            strTableBody.Append("<td width='200px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>REPRESENTANTE</strong>");
            strTableBody.Append("</td>");
            
            strTableBody.Append("<td width='200px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>NÚMERO DOC.</strong>");
            strTableBody.Append("</td>");

            strTableBody.Append("<td width='200px' style='text-align: center;background-color: #A1C1DE;'>");
            strTableBody.Append("<strong>CARGO</strong>");
            strTableBody.Append("</td>");
            
            strTableBody.Append("</tr>");

            int contador = 0;
            foreach (T_GENM_CERTIFICACION objCertificacion in T_Genm_Persona_Juridica.ListaCertificacion)
            {
                contador = contador + 1;
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='text-align: center;'>" + contador + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.XGIRO + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.XPERSONA_JURIDICA + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.RUC + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.NRO_CERTIFICADO + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.XRAP + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.XFECHA_CERTIFICADO + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.XFECHA_CADUCIDAD + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.FASE + "</td>");
                strTableBody.Append("<td style='text-align: center;'>" + objCertificacion.XESTADO_CERTIFICACION + "</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<table border='2' class='table table-striped table-bordered table-hover table-condensed'>");
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='padding-bottom  : 10px; text-align: center; background-color: #EEEFB9; '>");
                strTableBody.Append("<font>" + objCertificacion.CONTACTO + "");
                strTableBody.Append("</td>");
                strTableBody.Append("</tr>");
                strTableBody.Append("</table>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<table border='2' class='table table-striped table-bordered table-hover table-condensed'>");
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='padding-bottom  : 10px; text-align: center; background-color: #EEEFB9; '>");
                strTableBody.Append("<font>" + objCertificacion.TIP_DOCU + " - " + objCertificacion.DNI + "");
                strTableBody.Append("</td>");
                strTableBody.Append("</tr>");
                strTableBody.Append("</table>");
                strTableBody.Append("</td>");

                strTableBody.Append("<td>");
                strTableBody.Append("<table border='2' class='table table-striped table-bordered table-hover table-condensed'>");
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='padding-bottom  : 10px; text-align: center; background-color: #EEEFB9; '>");
                strTableBody.Append("<font>" + objCertificacion.CARGO + "");
                strTableBody.Append("</td>");
                strTableBody.Append("</tr>");
                strTableBody.Append("</table>");
                strTableBody.Append("</td>");

                

                strTableBody.Append("</tr>");
            }


            strTableBody.Append("</table>");


            strTableTotal.Append(strBodyBegin.ToString());
            strTableTotal.Append(strTableBody.ToString());
            strTableTotal.Append(strBodyBeginEnd.ToString());
            

            return strTableTotal;
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_jur_insp(string Id_Plan_Vigilancia)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_per_jur_insp(Id_Plan_Vigilancia);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_avs_pv_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Giro, string Id_Habilitacion)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_per_avs_pv_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Giro, Id_Habilitacion);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_tp_acti_insp(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_per_tp_acti_insp(Id_Plan_Vigilancia, Id_Tipo_Actividad);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_juri_nav_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_per_juri_nav_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_per_juri_aero_ds(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_per_juri_aero_ds(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro, Id_Habilitacion);
        }

        public Dictionary<string, object> prd_inserta_persona_juridicaCert(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_inserta_persona_juridicaCert(o_TMAE_PERSONAJURIDICA);
        }


        public T_GENM_PERSONA_JURIDICA prd_detalle_persona_juridicaCert(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_detalle_persona_juridicaCert(o_TMAE_PERSONAJURIDICA);
        }

        public Dictionary<string, object> prd_inserta_historico_Per_Cert(T_GENM_PERSONA_JURIDICA o_TMAE_PERSONAJURIDICA)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_inserta_historico_Per_Cert(o_TMAE_PERSONAJURIDICA);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_emp_base()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_emp_base();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_sel_list_juridicas()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_list_juridicas();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_nav_prog_pv(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_nav_prog_pv(Id_Plan_Vigilancia, Id_Mes, Id_Giro);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_rpt_pj_discrepancia(string Id_Plan_Vigilancia)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_rpt_pj_discrepancia(Id_Plan_Vigilancia);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_sel_juridica_certificada_extranet()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_sel_juridica_certificada_extranet();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_EmpresasXcontacto(string Id_Persona)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_EmpresasXcontacto(Id_Persona);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_nav_discrepancia(string Id_Plan_Vigilancia)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_pj_nav_discrepancia(Id_Plan_Vigilancia);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_aerodro_discrepancia(string Id_Plan_Vigilancia)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_pj_aerodro_discrepancia(Id_Plan_Vigilancia);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_EmpresasContactoPJ()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_EmpresasContactoPJ();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_certi_autorizada()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_pj_certi_autorizada();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_ic(string Id_Plan_Vigilancia, string Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_ic(Id_Plan_Vigilancia, Id_Giro);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_giro_pj(string Id_Coordinacion_Tecnica, string Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_giro_pj(Id_Coordinacion_Tecnica, Id_Giro);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pj_certificado_ids()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_pj_certificado_ids();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_avsec(int Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_avsec(Id_Giro);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_aoc_avsec(int Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_aoc_avsec(Id_Giro);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_auto_avsec(int Id_Tipo_Autorizacion)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_auto_avsec(Id_Tipo_Autorizacion);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_nav_avsec()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_nav_avsec();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_masivo(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, int Id_Estado_Planificado, int Id_Estado_Programado)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_empresa_masivo(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Planificado, Id_Estado_Programado);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_aprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_empresa_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Aprobado, Id_Estado_Programado);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_emp_pj_ds(int Id_Inspector)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_emp_pj_ds(Id_Inspector);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_razon_social_ide(string Id_Persona_Natural)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_razon_social_ide(Id_Persona_Natural);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_pj_user_avsec()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_pj_user_avsec();
        }
        public T_GENM_PERSONA_JURIDICA PRD_DOWNLOAD_FORMAT_OPERACION(string XPERSONAJURIDICA, string XFORMATO)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().PRD_DOWNLOAD_FORMAT_OPERACION(XPERSONAJURIDICA, XFORMATO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_pagina_empresa_aeronautica(T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA, int page, int pageSize)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_pagina_empresa_aeronautica(o_GENM_PERSONA_JURIDICA, page, pageSize);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_auto_avsec_noti(int Id_Tipo_Autorizacion)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_auto_avsec_noti(Id_Tipo_Autorizacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_nav_avsec_noti()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_nav_avsec_noti();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_aoc_avsec_noti(int Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_aoc_avsec_noti(Id_Giro);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_giro_pj_avsec_noti(int Id_Giro)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_giro_pj_avsec_noti(Id_Giro);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_user_pj()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_user_pj();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_emp_ciudad_aprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Ciudad, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_emp_ciudad_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Ciudad, Id_Estado_Aprobado, Id_Estado_Programado);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_ssp()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_ssp();
        }
        public BEReporteSSP prd_rpt_persona_juridica(int Index)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_rpt_persona_juridica(Index);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresas_ide(int Id_Giro, int Id_Habilitacion)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_listar_empresas_ide(Id_Giro, Id_Habilitacion);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_pv(string Id_Plan_Vigilancia)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_pv(Id_Plan_Vigilancia);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_avs()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_listar_empresa_avs();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_listar_empresa_vuelo()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_listar_empresa_vuelo();
        }

        //EMPRESAS DRPA

        public StringBuilder prd_export_empresa_aeronautica_DRPA(T_GENM_PERSONA_JURIDICA solicitud)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();
            StringBuilder strTable = new StringBuilder();

            List<T_GENM_PERSONA_JURIDICA> lEmpresas = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_empresa_aeronautica(solicitud, 1, 99999);

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Listado de Empresas Certificadas y/o Autorizadas</title>");
            strTable.Append("</head>");
            strTable.Append("<style>table {border: 1px solid #000000;}td {border-color: #E6E6E6;}</style>");
            strTable.Append("<body>");

            strTable.Append("<h2 style='font-family: Arial Narrow;text-align: center;'>");
            strTable.Append("LISTADO DE EMPRESAS CERTIFICADAS Y/O AUTORIZADAS </h2><h4 style='font-family: Arial Narrow; text-align: center;'> Fecha :" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss tt"));



            strTable.Append("<div style='font-family: Arial Narrow'");
            strTable.Append("<table style='width:1070px;' style='font-size:11px;'>");
            strTableHeader.Append("<tr style='background-color:#E0F8F7' >");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>", "ID");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>","RUC");
            strTableHeader.AppendFormat("<td style='width:300px;text-align: center; '><b>{0}</b></td>","RAZÓN SOCIAL");
            strTableHeader.AppendFormat("<td style='width:300px;text-align:center; '><b>{0}</b></td>","NOMBRE COMERCIAL");
            
            strTableHeader.Append("</tr>");

            strTable.Append(strTableHeader.ToString());

            foreach (var item in lEmpresas)
            {
                strTableBody.Append("<tr>");
                strTableBody.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>", item.ID_PERSONA_JURIDICA);
                strTableBody.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>", item.RUC);
                strTableBody.AppendFormat("<td style='width:300px;'><b>{0}</b></td>", item.RAZON_SOCIAL);
                strTableBody.AppendFormat("<td style='width:300px;'><b>{0}</b></td>", item.NOMBRE_COMERCIAL);
                strTableBody.Append("</tr>");
            }

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");
            strTable.Append("</div>");
            strTable.Append("</body>");
            strTable.Append("</html>");

            return strTable;
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_aga()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_aga();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_cert_auto()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_cert_auto();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_prevalidacion()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_prevalidacion();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_informe_persona_juridica()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_informe_persona_juridica();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_lista_pj_medico()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_lista_pj_medico();
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_get_pj_nac_inter(int Id_CT)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_pj_nac_inter(Id_CT);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_select_razon_social_portal()
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_select_razon_social_portal();
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_discusion(int Id_Temporada)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_empresa_discusion(Id_Temporada);
        }
        public List<T_GENM_PERSONA_JURIDICA> prd_get_empresa_asig_slot(int Id_Temporada)
        {
            return new T_GENM_PERSONA_JURIDICA_DA().prd_get_empresa_asig_slot(Id_Temporada);
        }
    }
}