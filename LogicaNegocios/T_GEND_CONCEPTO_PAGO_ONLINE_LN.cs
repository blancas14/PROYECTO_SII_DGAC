using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GEND_CONCEPTO_PAGO_ONLINE_LN
    {
        public List<T_GEND_CONCEPTO_PAGO_ONLINE> prd_pag_concepto_pago_online(int PAGE, int PAGESIZE, string NRO_DOCUMENTO, string NOMBRE_COMPLETO)
        {
            return new T_GEND_CONCEPTO_PAGO_ONLINE_DA().prd_pag_concepto_pago_online(PAGE, PAGESIZE, NRO_DOCUMENTO, NOMBRE_COMPLETO);
        }

        public Dictionary<string, object> prd_ins_apto_bandeja_online(T_GEND_CONCEPTO_PAGO_ONLINE o_Gend_Concepto_Pago_Online)
        {
            return new T_GEND_CONCEPTO_PAGO_ONLINE_DA().prd_ins_apto_bandeja_online(o_Gend_Concepto_Pago_Online);
        }

        public Dictionary<string, object> prd_ins_apto_lbandeja_online(XElement xEleBandeja)
        {
            return new T_GEND_CONCEPTO_PAGO_ONLINE_DA().prd_ins_apto_lbandeja_online(xEleBandeja);
        }

        public List<T_GEND_CONCEPTO_PAGO_ONLINE> prd_pag_hatencion_online(int PAGE, int PAGESIZE, string NRO_DOCUMENTO, string NOMBRE_COMPLETO,string XID_TIPO_TRAMITE_ONLINE, string XID_TIPO_LICENCIA, string _Fecha_Inicio, string _Fecha_Hasta, bool flg_all_Range)
        {
            return new T_GEND_CONCEPTO_PAGO_ONLINE_DA().prd_pag_hatencion_online(PAGE, PAGESIZE, NRO_DOCUMENTO, NOMBRE_COMPLETO, XID_TIPO_TRAMITE_ONLINE, XID_TIPO_LICENCIA, _Fecha_Inicio, _Fecha_Hasta, flg_all_Range);
        }

        public StringBuilder prd_Get_Report_Export(string NRO_DOCUMENTO, string NOMBRE_COMPLETO, string XID_TIPO_TRAMITE_ONLINE, string XID_TIPO_LICENCIA, string _Fecha_Inicio, string _Fecha_Hasta, bool flg_all_Range)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            StringBuilder strTableGroupHeader = new StringBuilder();
            StringBuilder strTableGroupFooter = new StringBuilder();
            StringBuilder strTable = new StringBuilder();

            //cABECERA
            List<T_GEND_CONCEPTO_PAGO_ONLINE> l_GEND_CONCEPTO_PAGO_ONLINE= new T_GEND_CONCEPTO_PAGO_ONLINE_DA().prd_Export_hatencion_online( NRO_DOCUMENTO,  NOMBRE_COMPLETO,  XID_TIPO_TRAMITE_ONLINE,  XID_TIPO_LICENCIA,  _Fecha_Inicio,  _Fecha_Hasta,  flg_all_Range);

            string color1 = "#E8F1E3";
            string color = "";

            string imagen = Variables.LogoMTC_xs;

            strTableHeader.Append("<div><img src='" + imagen.ToString() + "'></div>");
            strTableHeader.Append("<div style='text-align:center;'>");
            strTableHeader.Append("<br><br>");
            strTableHeader.Append("<h4>LISTADO DE TRÁMITES EN LINEA ATENDIDOS</h4>");
            strTableHeader.Append("<h5>Desde:" + _Fecha_Inicio.Trim() + " -  Hasta: "+_Fecha_Hasta.Trim()+" </h5>");
            strTableHeader.Append("</div>");

            strTable.Append(strTableHeader.ToString());

            strTable.Append("<div>");

            strTable.Append("<table>");

            strTableGroupHeader.Append("<tr style='background-color:#E4E4E5;'>");
            strTableGroupHeader.Append("<td style='text-align:center;'>N°</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>PERSONAL AERONÁUTICO</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>TIPO DE DOCUMENTO</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>NRO. DOCUMENTO</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>TIPO DE TRAMITE</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>TIPO DE LICENCIA</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>NRO. DE LICENCIA</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>F. TRAMITE</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>ENCARGADO</td>");
            strTableGroupHeader.Append("<td style='text-align:center;'>F. ATENCION</td>");
            strTableGroupHeader.Append("</tr>");

            strTable.Append(strTableGroupHeader.ToString());

            int cont = 0;

            foreach (T_GEND_CONCEPTO_PAGO_ONLINE OBJ in l_GEND_CONCEPTO_PAGO_ONLINE)
            {
                cont++;

                if (cont % 2 == 0)
                {
                    color = "white";
                }
                else
                {
                    color = color1;
                }

                strTableBody.Append("<tr style='background-color:" + color.ToString() + "'>");
                strTableBody.Append("<td>" + cont.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.PERSONAL_AERONAUTICO.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.TIPO_DOCUMENTO.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.NUMERO_DOCUMENTO.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.DESCRIPCION_PAGO.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.CODIGO_TRIBUTO.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.NRO_LICENCIA.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.FEC_TRAMITE.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.LOGIN_ATENCION.ToString() + "</td>");
                strTableBody.Append("<td>" + OBJ.FEC_ATENCION.ToString() + "</td>");
                strTableBody.Append("</tr>");
            }
            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");
            strTable.Append("</div>");

            return strTable;

        }

    }
}
