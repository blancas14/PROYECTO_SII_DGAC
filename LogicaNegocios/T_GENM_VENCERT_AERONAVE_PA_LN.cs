using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_GENM_VENCERT_AERONAVE_PA_LN
    {
        public List<T_GENM_VENCERT_AERONAVE_PA> prd_sel_pag_Notificacion(string descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_VENCERT_AERONAVE_PA_DA().prd_sel_pag_Notificacion(descripcion, NumPag, CantRegxPag);
        }

        public T_GENM_VENCERT_AERONAVE_PA prd_det_Notificacion(T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA)
        {
            return new T_GENM_VENCERT_AERONAVE_PA_DA().prd_det_Notificacion(o_GENM_VENCERT_AERONAVE_PA);
        }

        public List<T_GENM_VENCERT_AERONAVE_PA> prd_sel_Notifif_Vencert(string XID_ANO, string XID_MES)
        {
            return new T_GENM_VENCERT_AERONAVE_PA_DA().prd_sel_Notifif_Vencert(XID_ANO, XID_MES);
        }

        public int prd_VenCert_cont(string XID_ANO, string XID_MES)
        {
            return new T_GENM_VENCERT_AERONAVE_PA_DA().prd_VenCert_cont(XID_ANO, XID_MES);
        }
        public List<T_GENM_VENCERT_AERONAVE_PA> prd_sel_pag_NotificacionVenCert(string objano, string objmes, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_VENCERT_AERONAVE_PA_DA().prd_sel_pag_NotificacionVenCert(objano, objmes, NumPag, CantRegxPag);
        }

        public StringBuilder prd_Export_VenCert(string Id_Ano, string Id_Mes ,string str_ano, string str_mes)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();

            StringBuilder strTableGroupHeader = new StringBuilder();
            StringBuilder strTableGroupFooter = new StringBuilder();
            StringBuilder strTable = new StringBuilder();

            List<T_GENM_VENCERT_AERONAVE_PA> l_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA_DA().prd_Export_VenCert(Id_Ano, Id_Mes);

            int cont = 0;
            strBodyBegin.Append("<html>");
            strBodyBegin.Append("<head>");
            strBodyBegin.Append("<title>Parque Aereo</title>");
            strBodyBegin.Append("</head>");
            strBodyBegin.Append("<body>");
            strBodyBegin.Append("<div class='col-md-12' align='left'><img src='http://www.codigopostal.gob.pe/images/mtcLogo.png'/></div><br>");
            strBodyBegin.Append("<h2 style='font-family: Arial Narrow;text-align: center;'>");
            strBodyBegin.Append("<u>VENCIMIENTO DE CERTIFICADO DE AERONAVEGABILIDAD / CONSTACIA DE CONFORMIDAD " + str_mes +" - "+ str_ano + "</u>");
            strBodyBegin.Append("</h2>");

            strBodyEnd.Append("</body>");
            strBodyEnd.Append("</html>");

            strTable.Append(strBodyBegin.ToString());

            strTableHeader.Append("<div>");
            strTableHeader.Append("<table>");

            strTable.Append(strTableHeader.ToString());

            strTableGroupHeader.Append("<tr style='background-color:#B2BABB;'>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>NUM</strong></td>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>MATRICULA</strong></td>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>RAZON SOCIAL</strong></td>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>FECHA DE VENCIMIENTO</strong></td>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>TIPO SERVICIO</strong></td>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>FABRICANTE</strong></td>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>MODELO</strong></td>");
            strTableGroupHeader.Append("<td style='text-align:center;'><strong>OBSERVACIÓN</strong></td>");
            strTableGroupHeader.Append("</tr>");
            strTable.Append(strTableGroupHeader.ToString());

            foreach (T_GENM_VENCERT_AERONAVE_PA obj in l_GENM_VENCERT_AERONAVE_PA)
            {
                cont++;
                strTableBody.Append("<tr>");
                strTableBody.Append("<td style='text-align:center;'>" + cont.ToString() + "</td>");
                strTableBody.Append("<td>" + obj.MATRICULA.ToString() + "</td>");
                strTableBody.Append("<td>" + obj.RAZON_SOCIAL.ToString() + "</td>");
                strTableBody.Append("<td>" + obj.STR_FECHA_CERT_VENC.ToString() + "</td>");
                strTableBody.Append("<td>" + obj.DESC_SERVICIO.ToString() + "</td>");
                strTableBody.Append("<td>" + obj.DESC_FABRICANTE.ToString() + "</td>");
                strTableBody.Append("<td>" + obj.DESC_MODELO.ToString() + "</td>");
                strTableBody.Append("<td>" + obj.STR_APARTIR.ToUpper().ToString() + "</td>");
                strTableBody.Append("</tr>");
                
            }

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");
            strTable.Append("</div>");

            return strTable;
        }




    }
}
