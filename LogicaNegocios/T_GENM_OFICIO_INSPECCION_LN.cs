using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_OFICIO_INSPECCION_LN
    {
        public T_GENM_OFICIO_INSPECCION prd_sel_det_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_sel_det_oficio_inspec(o_TGENM_OFICIO_INSPECCION);
        }
        public Dictionary<string, object> prd_inserta_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_inserta_oficio_inspec(o_TGENM_OFICIO_INSPECCION);
        }
        public Dictionary<string, object> prd_inserta_oficio_inspec_Base(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_inserta_oficio_inspec_base(o_TGENM_OFICIO_INSPECCION);
        }
        public Dictionary<string, object> prd_actualiza_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_actualiza_oficio_inspec(o_TGENM_OFICIO_INSPECCION);
        }
        public string prd_dato_Id_Oficio(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_dato_Id_Oficio(inspeccion);
        }
        public string prd_dato_Id_Oficio_Reite(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_dato_Id_Oficio_Reite(inspeccion);
        }
        public string prd_dato_Numero_Oficio(string oficio_inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_dato_Numero_Oficio(oficio_inspeccion);
        }
        public List<T_GEND_OFICIO_DISCREPANCIA> prd_lista_discre_reite(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_lista_discre_reite(inspeccion);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_sel_pag_ver_oficios(string XID_INSPECCION, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_sel_pag_ver_oficios(XID_INSPECCION, NumPag, CantRegxPag);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_select_numero_oficio(string XINSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_select_numero_oficio(XINSPECCION);
        }
        public Dictionary<string, object> prd_inserta_ofi_Inspeccion_Base(T_GEND_OFICIO_INSPECCION_BASE o_TGEND_OFICIO_INSPECCION_BASE)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_inserta_ofi_Inspeccion_Base(o_TGEND_OFICIO_INSPECCION_BASE);
        }
        public List<T_GEND_OFICIO_DISCREPANCIA> prd_detalle_Discrepancias_Base(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_detalle_Discrepancias_Base(inspeccion);
        }
        public string prd_dato_Id_Oficio_Base(string inspeccion_base)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_dato_Id_Oficio_Base(inspeccion_base);
        }
        public string prd_dato_Id_cordinacion_tec(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_dato_Id_cordinacion_tec(inspeccion);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_sel_pag_ver_ofi_base(string XID_INSPECCION_BASE, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_sel_pag_ver_ofi_base(XID_INSPECCION_BASE, NumPag, CantRegxPag);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_select_numero_oficio_base(string XINSPECCION_BASE)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_select_numero_oficio_base(XINSPECCION_BASE);
        }
        public string prd_dato_sigla_coordinacion(int In_Anio, string In_Id_Coordinacion_Tecnica)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_dato_sigla_coordinacion(In_Anio, In_Id_Coordinacion_Tecnica);
        }
        public string prd_oficio_direccion(string In_Id_Persona_Juridica)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_oficio_direccion(In_Id_Persona_Juridica);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_sel_firma_ds( string In_Id_Coordinacion_Tecnica, int In_Id_Inspector, int In_Id_Director_DSA)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_sel_firma_ds(In_Id_Coordinacion_Tecnica, In_Id_Inspector, In_Id_Director_DSA);
        }

        public List<T_GENM_CARGO> prd_sel_cargo_firma_ds(string In_Id_Coordinacion_Tecnica, int In_Id_CargoDSA, int In_Id_CargoAvsec, int In_Id_Inspector, int In_Id_IPM, int In_Id_IPO, int In_Id_Cargo_AVSEC)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_sel_cargo_firma_ds(In_Id_Coordinacion_Tecnica, In_Id_CargoDSA, In_Id_CargoAvsec, In_Id_Inspector, In_Id_IPM, In_Id_IPO, In_Id_Cargo_AVSEC);
        }
        public string prd_sel_inspecciones_avsec(string XID_OFICO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_sel_inspecciones_avsec(XID_OFICO_INSPECCION);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_sel_ver_oficios_avsec(string XID_INSPECCION, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_sel_ver_oficios_avsec(XID_INSPECCION, NumPag, CantRegxPag);
        }
        public string prd_dato_Id_Ofi_Reite_Avse(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_dato_Id_Ofi_Reite_Avse(inspeccion);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_select_num_oficio_avsec(string XINSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_select_num_oficio_avsec(XINSPECCION);
        }
        public List<T_GEND_OFICIO_DISCREPANCIA> prd_list_dis_reite_avsec(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_list_dis_reite_avsec(inspeccion);
        }
        public T_GENM_OFICIO_INSPECCION prd_rpt_oficio_plan_vigilancia(string XID_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);
        }
        public T_GENM_OFICIO_INSPECCION prd_rpt_PV_Oficio_AVSEC(string XID_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_rpt_PV_Oficio_AVSEC(XID_OFICIO_INSPECCION);
        }

        public StringBuilder prd_rpt_oficio_pv(string XID_OFICIO_INSPECCION, int Id_Coordinacion_Tecnica)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strCabecera = new StringBuilder();
            StringBuilder strPie = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();
            StringBuilder strBodyFirst = new StringBuilder();
            StringBuilder strBodySecond = new StringBuilder();
            StringBuilder strBodyThrid = new StringBuilder();

            StringBuilder strTableBegin = new StringBuilder();
            StringBuilder strTableEnd = new StringBuilder();

            StringBuilder strTableReapeat = new StringBuilder();

            StringBuilder printTable = new StringBuilder();


            T_GENM_OFICIO_INSPECCION T_Genm_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_DA().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);

            int partes;

            partes = T_Genm_Oficio_Inspeccion.l_GENM_DISCREPANCIA.Count();

            var Htmlrepeat = String.Concat(Enumerable.Repeat("<tr><td style='padding-bottom: 12px'></td></tr>", 55));

            strTableReapeat.Append("<table id='bfirst' width='100%'  border='0'>");
            strTableReapeat.Append("<tbody>");
            strTableReapeat.Append(Htmlrepeat);
            strTableReapeat.Append("</tbody>");
            strTableReapeat.Append("</table>");

            strTableBegin.Append("<div id='divRptOficio' style='position: absolute;font-weight: 300; border-style: solid; padding:5px 5px 0 5px; '>");
            strTableBegin.Append("<link href='/Content/EstilosOficio.css' rel='stylesheet' />");


            strCabecera.Append("<table width='100%'  border='0'>");
            strCabecera.Append("<tbody>");

            strCabecera.Append("<tr>");
            strCabecera.Append("<td align='center' style='padding: 20px 12px 0 0;'><img src='/Content/images/logo_aereo_mtc.png' height='63' width='621'></td>");
            strCabecera.Append("</tr>");

            strCabecera.Append("<tr>");
            strCabecera.Append("<td class='fruti8' align='center' style='padding: 11px 12px 0 0;'>" + '"' + T_Genm_Oficio_Inspeccion.DESC_DECENIO + '"' + "</td>");
            strCabecera.Append("</tr>");

            strCabecera.Append("</tbody>");
            strCabecera.Append("</table>");


            strBodyFirst.Append("<table id='bfirst' width='100%'  border='0'>");
            strBodyFirst.Append("<tbody>");

            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td style='padding-bottom: 10px' class='fruti11'>" + T_Genm_Oficio_Inspeccion.XFECHA_OFICIO + "</td>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td style='padding-bottom: 12px' class='fruti12'><b><u>" + T_Genm_Oficio_Inspeccion.SIGLAS_OFICIO + "</u></b></td>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td class='fruti11'>" + T_Genm_Oficio_Inspeccion.DESCRIPCION_ACRONIMO + "</td>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td class='fruti11'><b>" + T_Genm_Oficio_Inspeccion.NOMBRE_COMPLETO_CONTACTO + "</b></td>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td class='fruti11'>" + T_Genm_Oficio_Inspeccion.DESCRIPCION_CARGO_CONTACTO + "</td>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td class='fruti11'><b>" + T_Genm_Oficio_Inspeccion.RAZON_SOCIAL + "</b></td>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td class='fruti11'>" + T_Genm_Oficio_Inspeccion.DIRECCION_OFICIO + "</td>");
            strBodyFirst.Append("</tr>");
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td class='fruti11'><u>Presente</u></td>");
            strBodyFirst.Append("</tr>");

            
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td class='fruti11'>" + "Asunto:      " + T_Genm_Oficio_Inspeccion.DESCRIPCION_TIPO_INSPECCION + "</td>");
            strBodyFirst.Append("</tr>");

            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td style='padding-bottom: 10px' class='fruti11'>" + "Ref:" + T_Genm_Oficio_Inspeccion.XREFERENCIA + "</td>");
            strBodyFirst.Append("</tr>");

            
            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td style='padding-bottom: 10px' class='fruti11'>De mimayor consideración:</td>");
            strBodyFirst.Append("</tr>");

            

            strBodyFirst.Append("<tr>");
            strBodyFirst.Append("<td style='padding-bottom: 10px' class='fruti11'>" + T_Genm_Oficio_Inspeccion.CUERPO + "</td>");
            strBodyFirst.Append("</tr>");

            strBodySecond.Append("<tr>");
            strBodySecond.Append("<td style='padding: 0 43px 0 50px;'>");
            strBodySecond.Append("<ul style='list-style-type: decimal;'>");
            foreach (T_GENM_DISCREPANCIA objDiscrepancia in T_Genm_Oficio_Inspeccion.l_GENM_DISCREPANCIA)
            {
                strBodySecond.Append("<li class='fruti11' style='padding: 0 0 0 5px;'>");
                strBodySecond.Append(objDiscrepancia.OBSERVACION_DISC + "." + "<br/>" + objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO + "<br/>" + "Fecha Vencimiento: " + objDiscrepancia.XFECHA_VENCIMIENTO);
                strBodySecond.Append("</li>");
                strBodySecond.Append("<br/>");
            }
            strBodySecond.Append("</ul>");
            strBodySecond.Append("</td>");
            strBodySecond.Append("</tr>");

            
            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td style='padding-bottom: 10px' class='fruti11'>" + T_Genm_Oficio_Inspeccion.CONCLUSION_1 + "</td>");
            strBodyThrid.Append("</tr>");

            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td style='padding-bottom: 10px' class='fruti11'>" + T_Genm_Oficio_Inspeccion.CONCLUSION_2 + "</td>");
            strBodyThrid.Append("</tr>");


            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td style='padding-bottom: 50px' class='fruti11'>" + T_Genm_Oficio_Inspeccion.CONCLUSION_3 + "</td>");
            strBodyThrid.Append("</tr>");


            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td class='fruti11'><b>" + T_Genm_Oficio_Inspeccion.XNOMBRECOMPLETO + "</b></td>");
            strBodyThrid.Append("</tr>");
            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td style='padding-bottom: 10px' class='fruti11'>" + T_Genm_Oficio_Inspeccion.CARGO_FIRMA_2 + "</td>");
            strBodyThrid.Append("</tr>");


            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td class='fruti8'>" + T_Genm_Oficio_Inspeccion.ABREV_NOMBRE + "</td>");
            strBodyThrid.Append("</tr>");
            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td style='padding-bottom: 10px' class='fruti8'>" + T_Genm_Oficio_Inspeccion.ABREV_FECHA + "</td>");
            strBodyThrid.Append("</tr>");


            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td class='fruti8'>" + T_Genm_Oficio_Inspeccion.COPIA + "</td>");
            strBodyThrid.Append("</tr>");
            strBodyThrid.Append("<tr>");
            strBodyThrid.Append("<td class='fruti8'>" + T_Genm_Oficio_Inspeccion.ABREV_COORDI + "</td>");
            strBodyThrid.Append("</tr>");

            strBodyFirst.Append(strBodySecond.ToString());
            strBodyFirst.Append(strBodyThrid.ToString());

            strBodyFirst.Append("</tbody>");
            strBodyFirst.Append("</table>");


            

            strPie.Append("<table width='100%'  border='0'>");
            strPie.Append("<tbody>");
            strPie.Append("<tr>");

                strPie.Append("<td style='padding: 100px 40px 0 0;'>");


                strPie.Append("<table style='float: right; text-align : right;'>");
                strPie.Append("<tr>");
                strPie.Append("<td class='fruti8'>Jirón Zorritos 1203<br>Lima, Lima 01 Perú<br>(511)615-7800</td>");                
                strPie.Append("</tr>");
                strPie.Append("</table>");

                strPie.Append("<table style='float: right; text-align : center;'>");
                strPie.Append("<tr>");
                strPie.Append("<td height='40' style='background-color: black;'></td>");
                strPie.Append("</tr>");
                strPie.Append("</table>");

                strPie.Append("<table style='float: right; text-align : center;'>");
                strPie.Append("<tr>");
                strPie.Append("<td class='fruti8's><u>www.mtc.gob.pe</u></td>");
                strPie.Append("</tr>");
                strPie.Append("</table>");

                strPie.Append("</td>");
            
            strPie.Append("</tr>");
            strPie.Append("</tbody>");            
            strPie.Append("</table>");

            

            strTableEnd.Append("</div>");



            strTable.Append(strTableBegin.ToString());
            strTable.Append(strCabecera.ToString());
            strTable.Append(strBodyFirst.ToString());
            strTable.Append(strPie.ToString());
            strTable.Append(strTableEnd.ToString());


            printTable.Append("<div id='divRptOficio' style='position: absolute;font-weight: 300; border-style: solid; padding:5px 5px 0 5px; '>");
            printTable.Append("<link href='/Content/EstilosOficio.css' rel='stylesheet' />");
            for (int i = 1; i <= 2; i++)
            {
                //printTable.Append(strTable.ToString());
                printTable.Append(strCabecera.ToString());
                printTable.Append(strTableReapeat.ToString());
                printTable.Append(strPie.ToString());
                
                
            }
            printTable.Append("</div>");

            return printTable;
            //return strTable;
        }

        public T_GENM_OFICIO_INSPECCION prd_rpt_PV_Oficio_BASE(string XID_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_rpt_PV_Oficio_BASE(XID_OFICIO_INSPECCION);
        }

        public string prd_fecha_Oficio_Base(string inspeccion_base)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_fecha_Oficio_Base(inspeccion_base);
        }

        public Dictionary<string, object> prd_actualiza_fech_discrep(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_actualiza_fech_discrep(o_TGENM_OFICIO_INSPECCION);
        }

        public Dictionary<string, object> prd_actualiza_nro_doc_discrep(string Id_Oficio_Inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_actualiza_nro_doc_discrep(Id_Oficio_Inspeccion);
        }

        public string prd_get_Numero_Oficio_PV(string inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_get_Numero_Oficio_PV(inspeccion);
        }

        public T_GENM_OFICIO_INSPECCION prd_get_datos_oficio(string Id_Actividad)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_get_datos_oficio(Id_Actividad);
        }

        public Dictionary<string, object> prd_inserta_oficio_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_inserta_oficio_lista(o_TGENM_OFICIO_INSPECCION, xReferenciaOficio, xOficioDiscrepancia);
        }

        public Dictionary<string, object> prd_actualiza_oficio_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_actualiza_oficio_lista(o_TGENM_OFICIO_INSPECCION, xReferenciaOficio, xOficioDiscrepancia);
        }

        public T_GENM_OFICIO_INSPECCION prd_detalle_oficio_inspec(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_detalle_oficio_inspec(o_TGENM_OFICIO_INSPECCION);
        }

        public Dictionary<string, object> prd_inserta_oficio_base_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_inserta_oficio_base_lista(o_TGENM_OFICIO_INSPECCION, xReferenciaOficio);
        }

        public Dictionary<string, object> prd_update_oficio_base_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_update_oficio_base_lista(o_TGENM_OFICIO_INSPECCION, xReferenciaOficio);
        }

        public Dictionary<string, object> prd_update_flg_oficio(T_GENM_OFICIO_INSPECCION o_Genm_Oficio_Inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_update_flg_oficio(o_Genm_Oficio_Inspeccion);
        }

        public Dictionary<string, object> prd_inserta_ofi_avsec_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia, string Var_Dato_Inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_inserta_ofi_avsec_lista(o_TGENM_OFICIO_INSPECCION, xReferenciaOficio, xOficioDiscrepancia, Var_Dato_Inspeccion);
        }

        public Dictionary<string, object> prd_actualiza_ofi_avsec_lista(T_GENM_OFICIO_INSPECCION o_TGENM_OFICIO_INSPECCION, XElement xReferenciaOficio, XElement xOficioDiscrepancia, string Var_Dato_Inspeccion)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_actualiza_ofi_avsec_lista(o_TGENM_OFICIO_INSPECCION, xReferenciaOficio, xOficioDiscrepancia, Var_Dato_Inspeccion);
        }
        public T_GENM_OFICIO_INSPECCION prd_get_oficio_no_prog(int Id_Coordinacion_Tecnica, string In_Anio, int In_Id_Persona_Juridica, int In_Id_Ciudad)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_get_oficio_no_prog(Id_Coordinacion_Tecnica, In_Anio, In_Id_Persona_Juridica, In_Id_Ciudad);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_pag_oficio_avsec(int Id_CT, int Id_Ano, int Id_Oficio, int Id_Persona_Juridica, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_pag_oficio_avsec(Id_CT, Id_Ano, Id_Oficio, Id_Persona_Juridica, NumPag, CantRegxPag);
        }
        public List<T_GENM_OFICIO_INSPECCION> prd_get_nro_oficio(int Id_Persona_Juridica, int Id_Ano)
        {
            return new T_GENM_OFICIO_INSPECCION_DA().prd_get_nro_oficio(Id_Persona_Juridica, Id_Ano);
        }

    }
}
