using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GENM_SEGUROS_LN
    {
        public List<T_GENM_SEGUROS> prd_sel_seguros(string txtMatricula, string txtRazonSocial, string tipo_poliza, string fec_fin, int NumPag = 1, int CantRegxPag = 20)
        {
            return new T_GENM_SEGUROS_DA().prd_sel_seguros(txtMatricula, txtRazonSocial, tipo_poliza, fec_fin, NumPag, CantRegxPag);
        }
        public Dictionary<string, object> prd_inserta_seguros(T_GENM_SEGUROS oSeguros)
        {
            return new T_GENM_SEGUROS_DA().prd_inserta_seguros(oSeguros);
        }
        public T_GENM_SEGUROS prd_detalle_seguros(T_GENM_SEGUROS O_genm_Seguros)
        {
            return new T_GENM_SEGUROS_DA().prd_detalle_seguros(O_genm_Seguros);
        }

        public StringBuilder prd_sel_segurosRPT(string txtMatricula, string txtRazonSocial, string tipo_poliza, string fec_fin, int NumPag = 1, int CantRegxPag = 20)
        {
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            List<T_GENM_SEGUROS> l_GENM_SEGUROS =  new T_GENM_SEGUROS_DA().prd_sel_seguros(txtMatricula, txtRazonSocial, tipo_poliza, fec_fin, 1, 999999999);


            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Seguros Aereos</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");

            strBodyBegin.Append("<div class='col-md-2' align=left;>");
            strBodyBegin.Append("<img src='" + Variables.LogoMTC_xs + "' height='45px;'>");
            strBodyBegin.Append("</div>");

            strBodyBegin.Append("<div class='col-md-12' style='font-family: Arial-Narrow;text-align: center;'>");
            strBodyBegin.Append("<p><h2><strong>SEGUROS AEREOS</strong></h2>");
            strBodyBegin.Append("Fecha: " + DateTime.Now.Date.ToString("dd/MM/yyyy") + " " + DateTime.Now.ToString("HH:mm:ss"));
            strBodyBegin.Append("</p>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("</div>");

            strTable.Append(strBodyBegin.ToString());

            strBodyEnd.Append("</body>");
            strBodyEnd.Append("</html>");
            strBodyEnd.Append("<br>");
            strBodyEnd.Append("<br>");
            strTable.Append(strBodyEnd.ToString());

            strTable.Append("<div>");
            strTable.Append("<table border=2  width=' 1170px'>");

            strTableHeader.Append("<tr style='background-color: #202452;text-align: center; color: #FFFFFF;'>");

            strTableHeader.Append("<th style='width:100px;'>N</th>");
            strTableHeader.Append("<th style='width:150px;'>MATRÍUCLA</th>");
            strTableHeader.Append("<th style='width:250px;'>RAZON SOCIAL</th>");
            strTableHeader.Append("<th style='width:200px;'>COMPAÑIA DE SEGURO</th>");
            strTableHeader.Append("<th style='width:200px;'>LIMITE GEOGRÁFICO</th>");
            strTableHeader.Append("<th style='width:120px;'>FECHA INICIO</th>");
            strTableHeader.Append("<th style='width:100px;'>FECHA FIN</th>");
            strTableHeader.Append("<th style='width:150px;'>SITUACIÓN</th>");

            strTableHeader.Append("</tr>");

            strTable.Append(strTableHeader.ToString());

            int cont = 0;
            string color1 = "#DCEECF";
            string color2 = "white";
            string color = "";

            foreach (T_GENM_SEGUROS item in l_GENM_SEGUROS)
            {
                cont++;

                if(cont%2==0)
                    color = color1;
                else
                    color = color2;

                strTableBody.Append("<tr style='background-color: " + color.ToString() + "'>");
                strTableBody.Append("<td>" + cont.ToString() + "</td>");
                strTableBody.Append("<td>" + item.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td>" + item.RAZON_SOCIAL + "</td>");
                strTableBody.Append("<td>" + item.DESCRIPCION_COMPAÑIA + "</td>");
                strTableBody.Append("<td>" + item.LIMITE_GEOGRAFICO + "</td>");
                strTableBody.Append("<td>" + item.XFECHA_INICIO.ToString() + "</td>");
                strTableBody.Append("<td>" + item.XFECHA_FIN_VIGENICIA.ToString() + "</td>");
                strTableBody.Append("<td>" + item.TIPO_VENCIMIENTO_POLIZA + "</td>");
                strTableBody.Append("</tr>");
            }
            

            strTable.Append(strTableBody.ToString());

            strTable.Append("</tbody>");

            strTable.Append("</table>");

            strTable.Append("</div>");

            return strTable;
        }
    }
}
