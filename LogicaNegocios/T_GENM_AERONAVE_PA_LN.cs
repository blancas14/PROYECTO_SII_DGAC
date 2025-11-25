using AccesoDatos;
using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilesWeb;
using UtilFactoria;



namespace LogicaNegocios
{
    public class T_GENM_AERONAVE_PA_LN
    {
        public Dictionary<string, object> prd_inserta_aeronave_pa(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_inserta_aeronave_pa(o_TGENM_AERONAVEPA);
        }
        public Dictionary<string, object> prd_inserta_aeronave_pa_i(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_inserta_aeronave_pa_i(o_TGENM_AERONAVEPA);
        }
        
        public Dictionary<string, object> prd_actualiza_aeronave_pa(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_actualiza_aeronave_pa(o_TGENM_AERONAVEPA);
        }
        public T_GENM_AERONAVE_PA prd_select_registro_aero_pa(T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_select_registro_aero_pa(o_T_Genm_Aeronave_PA);
        }
        public T_GENM_AERONAVE_PA prd_select_registro_aero_i_pa(T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_select_registro_aero_i_pa(o_T_Genm_Aeronave_PA);
        }
        public List<T_GENM_AERONAVE_PA> prd_select_cambios_aeronavepa(string txtMatricula, string txtRazonSocial)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_select_cambios_aeronavepa(txtMatricula, txtRazonSocial);
        }
        public List<T_GENM_AERONAVE_PA> prd_sel_dato_cambio_aeronave(string XAERONAVEPA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_sel_dato_cambio_aeronave(XAERONAVEPA);
        }
        public List<T_GENM_AERONAVE_PA> prd_sel_dato_aer_contregistro(string XCONTREGISTRO)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_sel_dato_aer_contregistro(XCONTREGISTRO);
        }
        public List<T_GENM_AERONAVE_PA> prd_sel_cambio_aeronave_pa(string txtMatricula, string txtRazonSocial, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_sel_cambio_aeronave_pa(txtMatricula, txtRazonSocial, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_actualiza_aeronave_pa_i(T_GENM_AERONAVE_PA o_TGENM_AERONAVEPA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_actualiza_aeronave_pa_i(o_TGENM_AERONAVEPA);
        }

        public List<BEConsultaInfoAeronavePA> prdListaInformacion(string MATRICULA)
        {
            return new T_GENM_AERONAVE_PA_DA().prdListaInformacion(MATRICULA);
        }

        public StringBuilder InformacionAeronaveIntranet(string MATRICULA)
        {
            StringBuilder strTableGeneral = new StringBuilder();
            StringBuilder StrTableAeronave = new StringBuilder();

            string XID_PERSONA_JURIDICA = "";

            List<BEConsultaInfoAeronavePA> l_TGEM_Info_Aeronave = new T_GENM_AERONAVE_PA_DA().InformacionAeronaveIntranet(MATRICULA);
            int cant_coincidencias = l_TGEM_Info_Aeronave.Count();

            strTableGeneral.Append("<div class='col-md-12'>");          



            if (cant_coincidencias > 0)
            {
                foreach (BEConsultaInfoAeronavePA Obj_BEConsultaInfoAeronavePA in l_TGEM_Info_Aeronave)
                {

                    XID_PERSONA_JURIDICA = Obj_BEConsultaInfoAeronavePA.XID_PERSONA_JURIDICA;

                    StrTableAeronave.Append("<div class='table-responsive'>");
                    StrTableAeronave.Append("<table border='1' class='table table-striped table-bordered table-hover table-condensed dt-responsive' id='grid_Consulta'>");
                    StrTableAeronave.Append("<thead>");
                    StrTableAeronave.Append ("<tr style='background-color: #D8D8D8;'>");
                    StrTableAeronave.Append("<th colspan='6' class='text-center'><b>.:: INFORMACIÓN BASICA DE LA AERONAVE ::.</b></th>");
                    StrTableAeronave.Append("</tr>");
                    StrTableAeronave.Append("</thead>");

                    StrTableAeronave.Append("<tbody>");


                    StrTableAeronave.Append("<tr>");                    
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>MATRÍCULA :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.MATRICULA + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>PAÍS :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.DESC_PAIS + "</td>");                    
                    StrTableAeronave.Append("</tr>");


                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>AÑO FABRICACIÓN :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.ANO_FABRICACION + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>FABRICANTE :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.DESC_FABRICANTE + "</td>");
                    StrTableAeronave.Append("</tr>");
                    

                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>MODELO :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.DESC_MODELO + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>NÚMERO DE SERIE :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.NUMERO_SERIE + "</td>");                    
                    StrTableAeronave.Append("</tr>");


                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>SITUACION DE LA AERONAVE :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.DESC_SITUACION + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>SERVICIO :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.DESC_SERVICIO + "</td>");
                    StrTableAeronave.Append("</tr>");

                    
                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>CATEGORIA DE LA AERONAVE :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.DESC_CATEGORIA + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>PESO BASICO VACIO :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.PESO_BASICO_VACIO + "</td>");
                    StrTableAeronave.Append("</tr>");


                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>FECHA EMISION CERTIFICADO :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.STR_FECHA_CERT_OTOR + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>FECHA VENCIMIENTO CERTIFICADO :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.STR_FECHA_CERT_VENC + "</td>");
                    StrTableAeronave.Append("</tr>");


                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>FECHA VIGENCIA SUNARP :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.STR_FECHA_VIG_SUNARP + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'></label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + "</td>");
                    StrTableAeronave.Append("</tr>");

          
                    StrTableAeronave.Append("</tbody>");            
                    StrTableAeronave.Append("</table>");

                    StrTableAeronave.Append("</div>");

                }

                foreach (BEConsultaInfoAeronavePA Obj_BEConsultaInfoAeronavePA in l_TGEM_Info_Aeronave)
                {

                    XID_PERSONA_JURIDICA = Obj_BEConsultaInfoAeronavePA.XID_PERSONA_JURIDICA;

                    StrTableAeronave.Append("<div class='table-responsive'>");

                    StrTableAeronave.Append("<table border='1' class='table table-striped table-bordered table-hover table-condensed dt-responsive' id='grid_Consulta'>");
                    StrTableAeronave.Append("<thead>");
                    StrTableAeronave.Append("<tr style='background-color: #D8D8D8;'>");
                    StrTableAeronave.Append("<th colspan='6' class='text-center'><b>.:: INFORMACIÓN DE LA EMPRESA ::.</b></th>");
                    StrTableAeronave.Append("</tr>");
                    StrTableAeronave.Append("</thead>");

                    StrTableAeronave.Append("<tbody>");


                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>RAZON SOCIAL :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.RAZON_SOCIAL + "</td>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>TELEFONO :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.TELEFONO_EMPRESA + "</td>");
                    StrTableAeronave.Append("</tr>");


                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td class='text-left' width='20%'>");
                    StrTableAeronave.Append("<label class='control-label'>DIRECCIÓN :</label>");
                    StrTableAeronave.Append("</td>");
                    StrTableAeronave.Append("<td colspan='6' class='text-left' width='30%'>" + Obj_BEConsultaInfoAeronavePA.DIRECCION_EMPRESA + "</td>");                    
                    StrTableAeronave.Append("</tr>");


                    StrTableAeronave.Append("</tbody>");
                    StrTableAeronave.Append("</table>");

                    StrTableAeronave.Append("</div>");

                }


                List<T_GENM_CONTACTO> l_GENM_Contacto = new T_GENM_CONTACTO_LN().prd_pagina_Contacto_Rep_Legales(XID_PERSONA_JURIDICA);
                int cant_Contactos = l_GENM_Contacto.Count();


                StrTableAeronave.Append("<div class='table-responsive'>");

                StrTableAeronave.Append("<table border='1' class='table table-striped table-bordered table-hover table-condensed dt-responsive' id='grid_Consulta'>");
                StrTableAeronave.Append("<thead>");
                StrTableAeronave.Append("<tr style='background-color: #D8D8D8;'>");
                StrTableAeronave.Append("<th colspan='6' class='text-center'><b>.:: INFORMACIÓN DE CONTACTOS DE LA EMPRESA ::.</b></th>");
                StrTableAeronave.Append("</tr>");
                StrTableAeronave.Append("</thead>");

                if (cant_Contactos > 0)
                {

                    StrTableAeronave.Append("<tr class='tr_hover'>");
                    StrTableAeronave.Append("<td width='20px;' style='width=20px;' class='text-center'><label class='control-label'>N°</label></td>");
                    StrTableAeronave.Append("<td width='300px;' style='width=300px;' class='text-center'><label class='control-label'>NOMBRE</label></td>");
                    StrTableAeronave.Append("<td width='300px;' style='width=300px;' class='text-center'><label class='control-label'>CARGO</label></td>");
                    StrTableAeronave.Append("<td width='350px;' style='width=350px;' class='text-center'><label class='control-label'>DIRECCION</label></td>");
                    StrTableAeronave.Append("<td width='250px;' style='width=250px;' class='text-center'><label class='control-label'>CORREO</label></td>");
                    StrTableAeronave.Append("<td width='150px;' style='width=150px;' class='text-center'><label class='control-label'>TELEFONOS</label></td>");
                    StrTableAeronave.Append("</tr>");

                    StrTableAeronave.Append("<tbody>");

                    int cont = 0;

                    foreach (T_GENM_CONTACTO Obj_T_GENM_CONTACTO in l_GENM_Contacto)
                    {
                        cont++;
                        StrTableAeronave.Append("<tr class='tr_hover'>");
                        StrTableAeronave.Append("<td width='20px;' style='width=20px;' class='text-center'>" + cont.ToString() + "</td>");
                        StrTableAeronave.Append("<td width='300px;' style='width=300px;' class='text-left'>" + Obj_T_GENM_CONTACTO.APELLIDOS.ToString().Trim() + ", " + Obj_T_GENM_CONTACTO.NOMBRES.ToString().Trim() + "</td>");
                        StrTableAeronave.Append("<td width='300px;' style='width=300px;' class='text-left'>" + Obj_T_GENM_CONTACTO.CARGO_DESCRIPCION.ToString() + "</td>");
                        StrTableAeronave.Append("<td width='350px;' style='width=350px;' class='text-left'>" + Obj_T_GENM_CONTACTO.DIRECCION.ToString() + "</td>");
                        StrTableAeronave.Append("<td width='250px;' style='width=250px;' class='text-left'>" + Obj_T_GENM_CONTACTO.CORREO.ToString() + "</td>");
                        StrTableAeronave.Append("<td width='150px;' style='width=150px;' class='text-left'>" + Obj_T_GENM_CONTACTO.TELEFONO.ToString().Trim() + " / " + Obj_T_GENM_CONTACTO.TELEFONO_ADICIONAL.ToString().Trim() + "</td>");
                        StrTableAeronave.Append("</tr>");
                    }

                    StrTableAeronave.Append("</tbody>");
                    

                }
                else
                {
                    StrTableAeronave.Append("<tbody>");
                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td colspan=6 class='text-center' width='100%'><font color='red' ><label class='control-label'>NO EXISTEN REPRESENTANTE LEGAL Y GERENTE GENERAL PARA LA EMPRESA</label></font></td>");
                    StrTableAeronave.Append("</tr>");
                    StrTableAeronave.Append("</tbody>");
                }

                StrTableAeronave.Append("</table>");
                StrTableAeronave.Append("</div>");


                List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_REPORTE_RAI_LN().prd_pagina_Inspectores(XID_PERSONA_JURIDICA);
                int cant_inspectores = l_GENM_TIPO_INSPECTOR_EMP_DS.Count();


                StrTableAeronave.Append("<div class='table-responsive'>");
                StrTableAeronave.Append("<table border='1' class='table table-striped table-bordered table-hover table-condensed dt-responsive' id='grid_inspectores'>");
                StrTableAeronave.Append("<thead>");
                StrTableAeronave.Append("<tr style='background-color: #D8D8D8;'>");
                StrTableAeronave.Append("<th colspan='5' class='text-center'><b>.:: LISTADO DE INSPECTORES RESPONSABLES ::.</b></th>");
                StrTableAeronave.Append("</tr>");
                StrTableAeronave.Append("</thead>");

                

                if (cant_inspectores > 0)
                {
                    StrTableAeronave.Append("<tr class='tr_hover'>");
                    StrTableAeronave.Append("<td class='text-center'><label class='control-label'>GIRO</label></td>");
                    StrTableAeronave.Append("<td class='text-center'><label class='control-label'>HABILITACION</label></td>");
                    StrTableAeronave.Append("<td class='text-center'><label class='control-label'>INSPECTOR</label></td>");
                    StrTableAeronave.Append("<td class='text-center'><label class='control-label'>CARGO</label></td>");
                    StrTableAeronave.Append("</tr>");
                    StrTableAeronave.Append("<tbody>");

                    foreach (T_GENM_TIPO_INSPECTOR_EMP_DS Obj_INSPECTOR_EMP_DS in l_GENM_TIPO_INSPECTOR_EMP_DS)
                    {


                        StrTableAeronave.Append("<tr class='tr_hover'>");
                        StrTableAeronave.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XID_GIRO.ToString().Trim().ToUpper() + "</td>");
                        StrTableAeronave.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XID_HABILITACION.ToString().Trim().ToUpper() + "</td>");
                        StrTableAeronave.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XNOMBREINSPECTOR.ToString().Trim().ToUpper() + "</td>");
                        StrTableAeronave.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XTIPOINSPECTOR.ToString().Trim().ToUpper() + "</td>");
                        StrTableAeronave.Append("</tr>");
                    }

                    StrTableAeronave.Append("</tbody>");
                }
                else
                {
                    StrTableAeronave.Append("<tbody>");
                    StrTableAeronave.Append("<tr>");
                    StrTableAeronave.Append("<td colspan=4 class='text-center' width='100%'><font color='red' ><label class='control-label'>NO EXISTEN INSPECTORES VIGENTES</label></font></td>");
                    StrTableAeronave.Append("</tr>");
                    StrTableAeronave.Append("</tbody>");
                }

                StrTableAeronave.Append("</table>");
                StrTableAeronave.Append("</div>");


            }
            else
            {
                StrTableAeronave.Append("<div class='table-responsive'>");
                StrTableAeronave.Append("<table border='1' class='table table-striped table-bordered table-hover table-condensed dt-responsive' id='grid_Consulta'>");
                StrTableAeronave.Append("<thead>");
                StrTableAeronave.Append("<tr style='background-color: #D8D8D8;'>");
                StrTableAeronave.Append("<th class='text-center'><b>.:: INFORMACIÓN BASICA DE LA AERONAVE ::.</b></th>");
                StrTableAeronave.Append("</tr>");
                StrTableAeronave.Append("</thead>");
                
                StrTableAeronave.Append("<tbody>");
                StrTableAeronave.Append("<tr>");
                StrTableAeronave.Append("<td class='text-center' width='100%'><font color='red' ><label class='control-label'>NO EXISTE LA AERONAVE</label></font></td>");
                StrTableAeronave.Append("</tr>");
                StrTableAeronave.Append("</tbody>");
            }
            



            
            strTableGeneral.Append(StrTableAeronave.ToString());

            strTableGeneral.Append("</div>");

            return strTableGeneral;
        }

        public Dictionary<string, object> prd_MigraAeronave(string matricula="")
        {
            return new T_GENM_AERONAVE_PA_DA().prd_MigraAeronave(matricula);
        }

        public Dictionary<string, object> prd_actualiza_IdJuridico(string matricula="", string ruc="")
        {
            return new T_GENM_AERONAVE_PA_DA().prd_actualiza_IdJuridico(matricula, ruc);
        }

        public StringBuilder rpt_ConsultaInformacionAeronave (string Str_Matricula)
        {
            StringBuilder strTableHeaderPA = new StringBuilder();
            StringBuilder strTableHeaderPV = new StringBuilder();
            StringBuilder strTableBodyPA = new StringBuilder();
            StringBuilder strTableBodyPA2 = new StringBuilder();
            StringBuilder strTableBodyPV = new StringBuilder();
            StringBuilder strTableBodyContacto = new StringBuilder();
            StringBuilder strTableHeadContacto = new StringBuilder();
            

            StringBuilder strTablePA = new StringBuilder();

            StringBuilder strTableGeneral = new StringBuilder();


            BEConsultaInfoAeronavePA obj_ConsultaDatosAeronave = new BEConsultaInfoAeronavePA();
            List<BEConsultaInfoAeronavePA> l_TGEM_Info_Aeronave = new T_GENM_AERONAVE_PA_DA().prdConsultaInformacionAeronave(Str_Matricula);

            int cant_coincidencias = l_TGEM_Info_Aeronave.Count();
            int cant_inspectores = 0;
            string XID_PERSONA_JURIDICA = "";

            string Value_Inspector="";

            int cant_contacto = 0;
            int cont = 0;

            //Inicio div 1
            strTableGeneral.Append("<div class='col-md-12'>");
           // strTableGeneral.Append("<div class='form-group' style='padding:0px 3px 0px 3px;' >");
            strTableGeneral.Append("<fieldset class='dhhBorder'>");
            strTableGeneral.Append("<legend class='dhhBorder'><strong>Parque Aereo</strong></legend>");
            strTableGeneral.Append("<div class='col-md-6' align='center' >");
            strTableGeneral.Append("<div class='form-group' >");
            //Inicio Contenido Div 1


            strTableHeaderPA.Append("<table border='1'  id='grid_Consulta' class='tableContent'> ");
            strTableHeaderPA.Append("<thead>");
            strTableHeaderPA.Append("<tr style='background-color: #D8D8D8;'>");
            strTableHeaderPA.Append("<th colspan='2' class='text-center'><b>.:: INFORMACIÓN BÁSICA DE LA AERONAVE ::.</b></th>");
            strTableHeaderPA.Append("</tr>");
            strTableHeaderPA.Append("</thead>");
            strTablePA.Append(strTableHeaderPA.ToString());

            if (cant_coincidencias > 0)
            {

                foreach (BEConsultaInfoAeronavePA Obj_BEConsultaInfoAeronavePA in l_TGEM_Info_Aeronave)
                {

                    obj_ConsultaDatosAeronave=Obj_BEConsultaInfoAeronavePA;

                    XID_PERSONA_JURIDICA = Obj_BEConsultaInfoAeronavePA.XID_PERSONA_JURIDICA;

                    strTableBodyPA.Clear();
                    strTableBodyPA.Append(strTablePA.ToString());
                    strTableBodyPA.Append("<tbody>");
                    strTableBodyPA.Append("<tr class='tr_hover'>");
                    strTableBodyPA.Append("<td class='text-left' width='150px'><strong>&nbsp;MATRÍCULA</strong></td>");
                    strTableBodyPA.Append("<td class='text-left' width='300px'>" + Obj_BEConsultaInfoAeronavePA.MATRICULA.ToString() + "</td>");
                    strTableBodyPA.Append("</tr>");

                    strTableBodyPA.Append("<tr class='tr_hover'>");
                    strTableBodyPA.Append("<td class='text-left' width='150px'><strong>&nbsp;FABRICANTE</strong></td>");
                    strTableBodyPA.Append("<td class='text-left' width='300px'>" + Obj_BEConsultaInfoAeronavePA.DESC_FABRICANTE.ToString() + "</td>");
                    strTableBodyPA.Append("</tr>");

                    strTableBodyPA.Append("<tr class='tr_hover'>");
                    strTableBodyPA.Append("<td class='text-left' width='150px'><strong>&nbsp;MODELO</strong></td>");
                    strTableBodyPA.Append("<td class='text-left' width='300px'>" + Obj_BEConsultaInfoAeronavePA.DESC_MODELO.ToString() + "</td>");
                    strTableBodyPA.Append("</tr>");

                    strTableBodyPA.Append("<tr class='tr_hover'>");
                    strTableBodyPA.Append("<td class='text-left' width='150px'><strong>&nbsp;RAZÓN SOCIAL</strong></td>");
                    strTableBodyPA.Append("<td class='text-left' width='300px'>" + Obj_BEConsultaInfoAeronavePA.RAZON_SOCIAL.ToString() + "</td>");
                    strTableBodyPA.Append("</tr>");

                    strTableBodyPA.Append("<tr class='tr_hover'>");
                    strTableBodyPA.Append("<td class='text-left' width='150px'><strong>&nbsp;RAP</strong></td>");
                    strTableBodyPA.Append("<td class='text-left' width='300px'>" + Obj_BEConsultaInfoAeronavePA.RAP.ToString() + "</td>");
                    strTableBodyPA.Append("</tr>");

                    strTableBodyPA.Append("</tbody>");
                    strTableBodyPA.Append("</table>");


                    strTableBodyPA.Append("</div>");


                    strTableGeneral.Append(strTableBodyPA.ToString());
                }

            }
            else
            {
                strTableGeneral.Append(strTablePA.ToString());

                strTableGeneral.Append("<tbody>");
                strTableGeneral.Append("<tr>");
                strTableGeneral.Append("<td class='text-center' width='100%'><font color='red' ><label class='control-label'>NO SE ENCONTRARON COINCIDENCIAS</label></font></td>");
                strTableGeneral.Append("</tr>");
                strTableGeneral.Append("</tbody>");
                strTableGeneral.Append("</table>");
                strTableGeneral.Append("</div>");

            }

            //Fin Contenido Div 1
            strTableGeneral.Append("</div>");

            strTableGeneral.Append("<div class='col-md-6' align='center' style='overflow: auto; >");
            strTableGeneral.Append("<div class='form-group' >");
            
            strTableBodyPA2.Append("<table border='1'  id='grid_Consulta2' class='tableContent'> ");
            strTableBodyPA2.Append("<thead>");
            strTableBodyPA2.Append("<tr style='background-color: #D8D8D8;'>");
            strTableBodyPA2.Append("<th colspan='4' class='text-center'><b>.:: DATOS GENERAL ::.</b></th>");
            strTableBodyPA2.Append("</tr>");
            strTableBodyPA2.Append("</thead>");
            strTableBodyPA2.Append("<tbody>");

            strTableBodyPA2.Append("<tr class='tr_hover'>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;N° SERIE</strong></td>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.NUMERO_SERIE.ToString() + "</td>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;AÑO FAB.</strong></td>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.FECHA_FABRICACION.ToString() + "</td>");
            strTableBodyPA2.Append("</tr>");
            strTableBodyPA2.Append("<tr class='tr_hover'>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;TIPO SERV.</strong></td>");
            strTableBodyPA2.Append("<td colspan=3 class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.DESC_TIPO_SERVICIO.ToString() + "</td>");
            strTableBodyPA2.Append("</tr>");

            strTableBodyPA2.Append("<tr style='background-color: #D8D8D8;'>");
            strTableBodyPA2.Append("<th colspan='4' class='text-center'><b>.:: ACUMULADO HORAS TOTALES ::.</b></th>");
            strTableBodyPA2.Append("</tr>");
            strTableBodyPA2.Append("<tr class='tr_hover'>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;HORAS</strong></td>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.THORAS.ToString() + "</td>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;CICLOS</strong></td>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.TCICLOS.ToString() + "</td>");
            strTableBodyPA2.Append("</tr>");

            strTableBodyPA2.Append("<tr style='background-color: #D8D8D8;'>");
            strTableBodyPA2.Append("<th colspan='4' class='text-center'><b>.:: DATOS DEL SOLICITANTE ::.</b></th>");
            strTableBodyPA2.Append("</tr>");
            strTableBodyPA2.Append("<tr class='tr_hover'>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;NOMBRE</strong></td>");
            strTableBodyPA2.Append("<td colspan=3 class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.NOMBRES.ToString() + "</td>");
            strTableBodyPA2.Append("</tr>");
            strTableBodyPA2.Append("<tr class='tr_hover'>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;CARGO</strong></td>");
            strTableBodyPA2.Append("<td colspan=3 class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.DESCRIPCION_CARGO.ToString() + "</td>");
            strTableBodyPA2.Append("</tr>");
            strTableBodyPA2.Append("<tr class='tr_hover'>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;CORREO</strong></td>");
            strTableBodyPA2.Append("<td colspan=3 class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.CORREO.ToString() + "</td>");
            strTableBodyPA2.Append("</tr>");
            strTableBodyPA2.Append("<tr class='tr_hover'>");
            strTableBodyPA2.Append("<td class='text-left' width='120px'><strong>&nbsp;TELEFONO</strong></td>");
            strTableBodyPA2.Append("<td colspan=3 class='text-left' width='120px'>" + obj_ConsultaDatosAeronave.TELEFONO.ToString() + "</td>");
            strTableBodyPA2.Append("</tr>");


            strTableBodyPA2.Append("</tbody>");
            strTableBodyPA2.Append("</table>");

            strTableGeneral.Append(strTableBodyPA2.ToString());

            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</div>");

            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</fieldset>");
            strTableGeneral.Append("</div>");
            //Fin div 1

            //Inicio div 3
            strTableGeneral.Append("<div class='col-md-12'>");

            strTableGeneral.Append("<fieldset class='dhhBorder'>");
            strTableGeneral.Append("<legend class='dhhBorder'><strong>Plan de Vigilancia</strong></legend>");
            strTableGeneral.Append("<div class='col-md-12' align='center' style=' overflow: auto; '>");
            strTableGeneral.Append("<div class='form-group'>");
            //Inicio Contenido div 3

            List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_GENM_TIPO_INSPECTOR_EMP_DS = new T_GENM_REPORTE_RAI_LN().prd_pagina_Inspectores(XID_PERSONA_JURIDICA);
            cant_inspectores = l_GENM_TIPO_INSPECTOR_EMP_DS.Count();

            strTableHeaderPV.Append("<table border='1'  id='grid_Inspectores' class='tableContent'> ");
            strTableHeaderPV.Append("<thead>");
            strTableHeaderPV.Append("<tr style='background-color: #D8D8D8;'>");
            strTableHeaderPV.Append("<th colspan='5' class='text-center'><b>.:: LISTADO DE INSPECTORES RESPONSABLES ::.</b></th>");
            strTableHeaderPV.Append("</tr>");
            strTableHeaderPV.Append("</thead>");

            strTableHeaderPV.Append("<tr style='background-color: #D8D8D8;'>");
            strTableHeaderPV.Append("<td class='text-center'><a class='offsite' ><input style='height:15px; width:15px;'  type='checkbox'  id='ChbxInspectorAll' /> </a></td>");
            strTableHeaderPV.Append("<td class='text-center'>GIRO</td>");
            strTableHeaderPV.Append("<td class='text-center'>HABILITACION</td>");
            strTableHeaderPV.Append("<td class='text-center'>INSPECTOR</td>");
            strTableHeaderPV.Append("<td class='text-center'>CARGO</td>");
            strTableHeaderPV.Append("</tr>");

            if (cant_inspectores > 0)
            {
                strTableBodyPV.Append("<tbody>");

                foreach (T_GENM_TIPO_INSPECTOR_EMP_DS Obj_INSPECTOR_EMP_DS in l_GENM_TIPO_INSPECTOR_EMP_DS)
                {
                    Value_Inspector = Obj_INSPECTOR_EMP_DS.ID_GIRO.ToString() + "|" +
                                    Obj_INSPECTOR_EMP_DS.ID_HABILITACION + "|" +
                                    Obj_INSPECTOR_EMP_DS.ID_PERSONA_JURIDICA + "|" +
                                    Obj_INSPECTOR_EMP_DS.XINSPECTOR + "|" +
                                    Obj_INSPECTOR_EMP_DS.XID_TIPO_INSPECTOR;

                    strTableBodyPV.Append("<tr class='tr_hover'>");
                    strTableBodyPV.Append("<td class='text-center'> <input  style='height:15px; width:15px;' type='checkbox' name='chkInspector[]' id='chkInspector[]'  value=" + Value_Inspector + " /></td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XID_GIRO.ToString() + "</td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XID_HABILITACION.ToString() + "</td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XNOMBREINSPECTOR.ToString() + "</td>");
                    strTableBodyPV.Append("<td class='text-left'>" + Obj_INSPECTOR_EMP_DS.XTIPOINSPECTOR.ToString() + "</td>");
                    strTableBodyPV.Append("</tr>");
                }

                strTableBodyPV.Append("</tbody>");
            }
            else
            {
                strTableBodyPV.Append("<tbody>");
                strTableBodyPV.Append("<tr>");
                strTableBodyPV.Append("<td colspan=5 class='text-center' width='100%'><font color='red' ><label class='control-label'>NO EXISTEN INSPECTORES VIGENTES</label></font></td>");
                strTableBodyPV.Append("</tr>");
                strTableBodyPV.Append("</tbody>");
            }

            strTableHeaderPV.Append(strTableBodyPV.ToString());
            strTableHeaderPV.Append("</table>");

            strTableGeneral.Append(strTableHeaderPV.ToString());

            //Fin Contenido div 3
            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</fieldset>");

            strTableGeneral.Append("</div>");
            //Fin div 3

            //inicio div 4

            List<T_GENM_CONTACTO> l_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(XID_PERSONA_JURIDICA,"","",1,999);
            cant_contacto = l_GENM_CONTACTO.Count();

            strTableGeneral.Append("<h4><u>Contactos:</u></h4>");

            strTableGeneral.Append("<div class='col-md-12' style='padding-bottom:15px;'>");
            strTableGeneral.Append("<div align='center' style='height: 300px; overflow: auto; '>");

            strTableHeadContacto.Append("<table border='1'  id='grid_Inspectores' class='tableContent'>");

            strTableHeadContacto.Append("<tr style='background-color: #D8D8D8;'>");
            strTableHeadContacto.Append("<td width='20px;' style='width=20px;' class='text-center'>N°</td>");
            strTableHeadContacto.Append("<td width='300px;' style='width=300px;' class='text-center'>NOMBRE</td>");
            strTableHeadContacto.Append("<td width='300px;' style='width=300px;' class='text-center'>CARGO</td>");
            strTableHeadContacto.Append("<td width='350px;' style='width=350px;' class='text-center'>DIRECCION</td>");
            strTableHeadContacto.Append("<td width='250px;' style='width=250px;' class='text-center'>CORREO</td>");
            strTableHeadContacto.Append("<td width='150px;' style='width=150px;' class='text-center'>TELEFONOS </td>");
            strTableHeadContacto.Append("</tr>");

            strTableGeneral.Append(strTableHeadContacto.ToString());

            if (cant_contacto > 0)
            {
                cont = 0;
                strTableBodyContacto.Append("<tbody>");
                foreach (T_GENM_CONTACTO Obj_T_GENM_CONTACTO in l_GENM_CONTACTO)
                {
                    cont++;
                    strTableBodyContacto.Append("<tr class='tr_hover'>");
                    strTableBodyContacto.Append("<td width='20px;' style='width=20px;' class='text-center'>" + cont.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='300px;' style='width=300px;' class='text-left'>" + Obj_T_GENM_CONTACTO.APELLIDOS.ToString().Trim() + ", " + Obj_T_GENM_CONTACTO.NOMBRES.ToString().Trim() + "</td>");
                    strTableBodyContacto.Append("<td width='300px;' style='width=300px;' class='text-left'>" + Obj_T_GENM_CONTACTO.CARGO_DESCRIPCION.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='350px;' style='width=350px;' class='text-left'>" + Obj_T_GENM_CONTACTO.DIRECCION.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='250px;' style='width=250px;' class='text-left'>" + Obj_T_GENM_CONTACTO.CORREO.ToString() + "</td>");
                    strTableBodyContacto.Append("<td width='150px;' style='width=150px;' class='text-left'>" + Obj_T_GENM_CONTACTO.TELEFONO.ToString().Trim() + " / " + Obj_T_GENM_CONTACTO.TELEFONO_ADICIONAL.ToString().Trim() + "</td>");
                    strTableBodyContacto.Append("</tr>");
                }
                strTableBodyContacto.Append("</tbody>");
            }
            else
            {
                strTableBodyContacto.Append("<tbody>");
                strTableBodyContacto.Append("<tr>");
                strTableBodyContacto.Append("<td colspan=6 class='text-center' width='100%'><font color='red' ><label class='control-label'>NO HAY CONTACTOS REGISTRADOS</label></font></td>");
                strTableBodyContacto.Append("</tr>");
                strTableBodyContacto.Append("</tbody>");

            }


            strTableBodyContacto.Append("</table>");

            strTableGeneral.Append(strTableBodyContacto.ToString());
            
            strTableGeneral.Append("</div>");
            strTableGeneral.Append("</div>");



            return strTableGeneral;
        }

        public BEConsultaInfoAeronavePA prdConsultaHInformacionAeronave(string XID_AERONAVE_PA)
        {
            return new T_GENM_AERONAVE_PA_DA().prdConsultaHInformacionAeronave(XID_AERONAVE_PA);
        }

        public List<BEAutocomplete> prd_list_matricula_pj(string Filtro, string Id_Persona_Juridica)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_list_matricula_pj(Filtro, Id_Persona_Juridica);
        }

        public List<BEConsultaInfoAeronavePA> prd_get_datos_aeronave_pj(string MATRICULA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_get_datos_aeronave_pj(MATRICULA);
        }

        public List<T_GENM_AERONAVE_PA> prd_list_matricula_pjExtranet(string Filtro, string Id_Persona_Juridica)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_list_matricula_pjExtranet(Filtro, Id_Persona_Juridica);
        }

        public StringBuilder rpt_ExportInformacionAeronave(string XI_AERONAVE_PA)
        {
            StringBuilder strhtml = new StringBuilder();

            List<BEConsultaInfoAeronavePA> l_TGEM_Info_Aeronave = new T_GENM_AERONAVE_PA_DA().prd_Export_Datos_aeronave_pj(XI_AERONAVE_PA);

            int cont = 0;
            string color = "";
    
            strhtml.Append("<div align='left'>");
            strhtml.Append("<img src='http://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png' height='60px;'>");
            strhtml.Append("<div>");

            strhtml.Append("</div>");

            strhtml.Append("<div>");
            strhtml.Append("<br>");
            strhtml.Append("<br>");
            strhtml.Append("<div style='text-align:center;'>");
            strhtml.Append("<h2><u>LISTADO DE MATRICULAS</u></h2>");
            strhtml.Append("</div>");
            
            strhtml.Append("<br>");
            strhtml.Append("<br>");
            strhtml.Append("<div>");
            strhtml.Append("<table>");
            strhtml.Append("<tr style='background-color:#D6DBDF'>");
            strhtml.Append("<td>MATRICULA</td>");
            strhtml.Append("<td>N° DE SERIE</td>");
            strhtml.Append("<td>F. FABRICACION</td>");
            strhtml.Append("<td>SITUACION</td>");
            strhtml.Append("<td>SERVICIO</td>");
            strhtml.Append("<td>ESTADO</td>");
            strhtml.Append("<td>FABRICANTE</td>");
            strhtml.Append("<td>MODELO</td>");
            strhtml.Append("<td>PESO BASICO VACIO</td>");
            strhtml.Append("<td>F. OTORGAMIENTO cERTIFICADO</td>");
            strhtml.Append("<td>F. VENCIMIENTO CERTIFICADO</td>");
            strhtml.Append("<td>F. VENCIMIENTO PESO BAL.</td>");
            strhtml.Append("<td>F. VENCIMIENTO COMP. MAG.</td>");
            strhtml.Append("<td>F. VENCIMIENTO VELOCIMETRO</td>");
            strhtml.Append("<td>F. VENCIMIENTO ESTATICA</td>");
            strhtml.Append("<td>F. VENCIMIENTO ATC</td>");
            strhtml.Append("<td>DOC. SUNARP</td>");
            strhtml.Append("<td>F. VIGENCIA SUNARP</td>");
            strhtml.Append("</tr>");

            foreach (BEConsultaInfoAeronavePA obj_ConsultaDatosAeronave in l_TGEM_Info_Aeronave)
            {
                cont++;

                var resto = cont % 2;

                if (resto > 0)
                {
                    color = "#E9F7EF";
                }
                else{
                    color = "white";
                }
                strhtml.Append("<tr style='background-color:" + color + "'>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.MATRICULA + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.NUMERO_SERIE + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.ANO_FABRICACION + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.DESC_SITUACION + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.DESC_SERVICIO + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.DESC_ESTADO + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.DESC_FABRICANTE + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.DESC_MODELO + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.XPESO_BASICO_VACIO + " " + obj_ConsultaDatosAeronave.UNI_MEDIDA_PESO_BSICO_VACIO + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.STR_FECHA_CERT_OTOR + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.STR_FECHA_CERT_VENC + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.STR_FECHA_VENC_PESO_BAL + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.STR_FECHA_VENC_COMP_MAG + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.FEC_VENC_VELOCIMETRO + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.FEC_VENC_ESTATICA + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.FEC_VENC_ATC + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.DESC_DOC_SUNARP + "</td>");
                strhtml.Append("<td>" + obj_ConsultaDatosAeronave.STR_FECHA_VIG_SUNARP + "</td>");
                strhtml.Append("</tr>");
            }


            strhtml.Append("</table>");
            strhtml.Append("</div>");

            strhtml.Append("</div>");


            return strhtml;
        }


        public T_GENM_AERONAVE_PA prd_sel_parque_aero_extranet(T_GENM_AERONAVE_PA o_T_Genm_Aeronave_PA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_sel_parque_aero_extranet(o_T_Genm_Aeronave_PA);
        }


        /*REPORTE OACI - FORMATO H*/
        /*REPORTE 1*/
        public StringBuilder Prd_FormatoH_1(string Id_Situacion, string Id_Anio, string Id_Mes)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();
            StringBuilder strTableCabeza = new StringBuilder();

            StringBuilder strTable = new StringBuilder();


            List<BEConsultaInfoAeronavePA> obj_Aeronaves = new T_GENM_AERONAVE_PA_DA().Prd_FormatoH_1(Id_Situacion, Id_Anio, Id_Mes);

            List<string> obj_modelos = obj_Aeronaves.Select(p => p.STR_CLAVE_MODELO).Distinct().ToList();

            List<BEParameter> BE_Modelo = new List<BEParameter>();

            foreach (var item in obj_modelos)
            {
                BEParameter o_Parameter = new BEParameter();
                o_Parameter.Str_Value = item;
                o_Parameter.str_Nombre = obj_Aeronaves.Where(p => p.STR_CLAVE_MODELO == item).First().DESC_FABRICANTE.ToString() + ' ' +
                                         obj_Aeronaves.Where(p => p.STR_CLAVE_MODELO == item).First().DESC_MODELO.ToString();

                BE_Modelo.Add(o_Parameter);
            }

            BE_Modelo = BE_Modelo.OrderBy(p => p.str_Nombre).ToList();


            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<body>");

            strTableHeader.Append("<h2 style='font-family: Algerian;text-align: center;'>");
            strTableHeader.Append("CANTIDAD DE AERONAVES GRANDES DE CADA TIPO </h2><h4 style='font-family: Algerian; text-align: center;'> AÑO :" + Id_Anio.ToString());
            strTableHeader.Append("</h4>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div style='font-family: Arial Narrow'>");

            strTableCabeza.Append("<tr style='background-color:#D0E5D4' >");
            strTableCabeza.Append("<td rowspan=3 style='width:20px;text-align: center;'><b>N°</b></td>");
            strTableCabeza.Append("<td rowspan=2 style='width:230px;text-align: center;'><b>CATEGORIA DE <br> AERONAVE</b></td>");
            strTableCabeza.Append("<td colspan=2 style='width:180px;text-align: center;'><b>CANTIDAD DE AERONAVES</b></td>");
            strTableCabeza.Append("<td rowspan=2 style='width:40px;text-align: center;'><b>TOTAL</b></td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#D0E5D4' >");
            strTableCabeza.Append("<td style='width:90px;text-align: center;'>Explotadores de Transporte<br>aereo comercial</td>");
            strTableCabeza.Append("<td style='width:90px;text-align: center;'>Demas Explotadores</td>");
            strTableCabeza.Append("</tr>");

            strTableCabeza.Append("<tr style='background-color:#D0E5D4' >");
            strTableCabeza.Append("<td style='width:230px;text-align: center;'><b>A</b></td>");
            strTableCabeza.Append("<td style='width:90px;text-align: center;'><b>B</b></td>");
            strTableCabeza.Append("<td style='width:90px;text-align: center;'><b>C</b></td>");
            strTableCabeza.Append("<td style='width:40px;text-align: center;'><b>D</b></td>");
            strTableCabeza.Append("</tr>");


            strTable.Append("<table border=1 style='width:840px;' style='font-size:11px;'>");

            strTable.Append(strTableCabeza.ToString());

            int cont = 0;

            foreach (BEParameter BE in BE_Modelo)
            {
                cont++;
                strTableBody.Append("<tr class='tr_hover'>");
                strTableBody.Append("<td style='width:20px;text-align: center;'>" + cont.ToString() + "</a></td>");
                strTableBody.Append("<td style='width:230px;text-align: left;'>&nbsp;" + BE.str_Nombre + "</td>");
                
                /*EXPLOTADOR*/
                string explotador = "";
                if(obj_Aeronaves.Where(p=>p.STR_CLAVE_MODELO == BE.Str_Value && p.ID_TIPO_AERONAVE_PA==42).Count()>0)
                    explotador = "<b><a href=# onClick = ViewAeronaves(" + "'" + BE.Str_Value + "'," + "'42'" + ",'" + Id_Anio + "'" + ",'" + CShrapEncryption.DecryptString(Id_Mes.ToString(), VariablesWeb.AuthKey) + "'" + ",'" + Id_Situacion + "'" + ");>" + obj_Aeronaves.Where(p => p.STR_CLAVE_MODELO == BE.Str_Value && p.ID_TIPO_AERONAVE_PA == 42).Count().ToString() + "</b></a>";
                else
                    explotador=obj_Aeronaves.Where(p=>p.STR_CLAVE_MODELO == BE.Str_Value && p.ID_TIPO_AERONAVE_PA==42).Count().ToString();

                strTableBody.Append("<td style='width:90px;text-align: center;'>" + explotador.ToString() + "</td>");

                /*NO EXPLOTADOR*/
                string no_explotador = "";
                if (obj_Aeronaves.Where(p => p.STR_CLAVE_MODELO == BE.Str_Value && p.ID_TIPO_AERONAVE_PA == 999).Count() > 0)
                    no_explotador = "<b><a href=# onClick = ViewAeronaves(" + "'" + BE.Str_Value + "'," + "'999'" + ",'" + Id_Anio + "'" + ",'" + CShrapEncryption.DecryptString(Id_Mes.ToString(), VariablesWeb.AuthKey) + "'" + ",'" + Id_Situacion + "'" + ");>" + obj_Aeronaves.Where(p => p.STR_CLAVE_MODELO == BE.Str_Value && p.ID_TIPO_AERONAVE_PA == 999).Count().ToString() + "</b></a>";
                else
                    no_explotador = obj_Aeronaves.Where(p => p.STR_CLAVE_MODELO == BE.Str_Value && p.ID_TIPO_AERONAVE_PA == 999).Count().ToString();

                strTableBody.Append("<td style='width:90px;text-align: center;'>" + no_explotador.ToString() + "</td>");
                strTableBody.Append("<td style='width:40px;text-align: center;'>" + obj_Aeronaves.Where(p => p.STR_CLAVE_MODELO == BE.Str_Value).Count().ToString() + " </td>");
                strTableBody.Append("</tr>");
            }

            strTableBody.Append("<tr class='tr_hover'>");
            strTableBody.Append("<td colspan=2 style='width:250px;text-align: center;'><b><h4>TOTAL</h4></b></td>");
            strTableBody.Append("<td style='width:90px;text-align: center;'>" + obj_Aeronaves.Where(p => p.ID_TIPO_AERONAVE_PA == 42).Count().ToString() + "</td>");
            strTableBody.Append("<td style='width:90px;text-align: center;'>" + obj_Aeronaves.Where(p => p.ID_TIPO_AERONAVE_PA == 999).Count().ToString() + "</td>");
            strTableBody.Append("<td style='width:40px;text-align: center;'>" + obj_Aeronaves.Count().ToString() + " </td>");
            strTableBody.Append("</tr>");
            
            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");


            strTable.Append("</div>");

            strTable.Append("</body>");
            strTable.Append("</html>");


            return strTable;
        }

        public List<BEConsultaInfoAeronavePA> Prd_ListaFormatoH_1(string str1, string str2, string str3, string str4, string str5)
        {
            var array = str1.Split('-');

            string fabricante= DataUtil.NullString(array[0]);
            string modelo = DataUtil.NullString(array[1]);

            return new T_GENM_AERONAVE_PA_DA().Prd_ListaFormatoH_1(fabricante, modelo,str2, str3, str4, str5);
        }

        public List<T_GENM_AERONAVE_PA> prd_sel_matricula_ids()
        {
            return new T_GENM_AERONAVE_PA_DA().prd_sel_matricula_ids();
        }

        public List<BEConsultaInfoAeronavePA> prdListaDetalleAeronave(string XID_AERONAVE_PA)
        {
            return new T_GENM_AERONAVE_PA_DA().prdListaDetalleAeronave(XID_AERONAVE_PA);
        }

        public T_GENM_AERONAVE_PA prd_get_datos_aeronave(string MATRICULA)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_get_datos_aeronave(MATRICULA);
        }

        public T_GENM_AERONAVE_PA prd_listar_matricula(string Id_Aeronave)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_listar_matricula(Id_Aeronave);
        }

        public T_GENM_AERONAVE_PA prd_listar_matricula_snsp(string Id_Aeronave)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_listar_matricula_snsp(Id_Aeronave);
        }

        public List<T_GENM_AERONAVE_PA> prd_lista_matricula_nav(string Id_PJ)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_lista_matricula_nav(Id_PJ);
        }
        public T_GENM_AERONAVE_PA prd_get_name_matricula(string Index)
        {
            return new T_GENM_AERONAVE_PA_DA().prd_get_name_matricula(Index);
        }
        public T_GENM_AERONAVE_PA Prd_Obtener_Info_Aeronave(string MATRICULA)
        {
            return new T_GENM_AERONAVE_PA_DA().Prd_Obtener_Info_Aeronave(MATRICULA);
        }
    }
}
