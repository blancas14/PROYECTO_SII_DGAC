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
    public class T_GEND_SOLICITUD_RPAS_LN
    {
        public List<T_GEND_SOLICITUD_RPAS> PRD_PAGINA_SOLICITUD_RPAS(T_GEND_SOLICITUD_RPAS solicitud, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_PAGINA_SOLICITUD_RPAS(solicitud,NumPag,CantRegxPag);
        }
        public List<T_GEND_SOLICITUD_RPAS> PRD_SELECT_SOLICITUD_POR_MES(string _ano, string _mes)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_SELECT_SOLICITUD_POR_MES(_ano, _mes);
        }
        public T_GEND_SOLICITUD_RPAS PRD_DETALLE_SOLICITUD_RPAS(string XID_SOLICITUD_RPAS)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_DETALLE_SOLICITUD_RPAS(XID_SOLICITUD_RPAS);
        }
        public T_GEND_SOLICITUD_RPAS PRD_MSOLICITUD_RPAS(string XCONT_SOLICITUD)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_MSOLICITUD_RPAS(XCONT_SOLICITUD);
        }
        public Dictionary<string, object> PRD_CREATE_LISTA_EVA_RPAS(T_GEND_SOLICITUD_RPAS o_GEND_SOLICITUD_RPAS)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_CREATE_LISTA_EVA_RPAS(o_GEND_SOLICITUD_RPAS);
        }
        public T_GENM_INFORME_LISTA_EVA_RPAS PRD_SELECT_LISTA_EVA_RPAS(string XID_SOLICITUD, int ID_INFORME_LISTA_EVA_RPAS)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_SELECT_LISTA_EVA_RPAS(XID_SOLICITUD, ID_INFORME_LISTA_EVA_RPAS);
        }
        public Dictionary<string, object> PRD_SAVE_CHANGUE_CHECK_LIST (XElement xEleItem, T_GENM_INFORME_LISTA_EVA_RPAS objInforme)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_SAVE_CHANGUE_CHECK_LIST(xEleItem, objInforme);
        }
        public Dictionary<string, object> PRD_EMITE_INFORME_RPAS(T_GENM_INFORME_LISTA_EVA_RPAS objInforme)
        {
            return new T_GEND_SOLICITUD_RPAS_DA().PRD_EMITE_INFORME_RPAS(objInforme);
        }

        public StringBuilder PRD_PAGINA_XLS_SOLICITUD_RPAS(T_GEND_SOLICITUD_RPAS solicitud)
        {
            StringBuilder strTableHeader = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strTableFooter = new StringBuilder();
            StringBuilder strTable = new StringBuilder();

            List <T_GEND_SOLICITUD_RPAS> lSolicitud = new T_GEND_SOLICITUD_RPAS_DA().PRD_PAGINA_XLS_SOLICITUD_RPAS(solicitud);

            strTable.Append("<html>");
            strTable.Append("<head>");
            strTable.Append("<title>Parque Aereo Nacional</title>");
            strTable.Append("</head>");
            strTable.Append("<style>table {border: 1px solid #000000;}td {border-color: #E6E6E6;}</style>");
            strTable.Append("<body>");

            strTable.Append("<h2 style='font-family: Arial Narrow;text-align: center;'>");
            strTable.Append("CUADRO ESTADISTICO DE BANDEJA DE SOLICITUDES <br> SOLICITUDES RPAS </h2><h4 style='font-family: Arial Narrow; text-align: center;'> Fecha :" + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss tt"));



            strTable.Append("<div style='font-family: Arial Narrow'");
            strTable.Append("<table style='width:1070px;' style='font-size:11px;'>");
            strTableHeader.Append("<tr style='background-color:#E0F8F7' >");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>","EXPEDIENTE");
            strTableHeader.AppendFormat("<td style='width:120px;text-align: center; '><b>{0}</b></td>","F. SOLICITUD");
            strTableHeader.AppendFormat("<td style='width:100px;text-align:center; '><b>{0}</b></td>","T. DOCUMENTO");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>","N° DOCUMENTO");
            strTableHeader.AppendFormat("<td style='width:250px;text-align: center; '><b>{0}</b></td>","SOLICITANTE");
            strTableHeader.AppendFormat("<td style='width:250px;text-align: center; '><b>{0}</b></td>","TIPO DE ACTIVIDAD");
            strTableHeader.AppendFormat("<td style='width:120px;text-align: center; '><b>{0}</b></td>","ESTADO SOLICITUD");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>","N° INFORME");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>","FECHA INFORME");
            strTableHeader.AppendFormat("<td style='width:90px;text-align: center; '><b>{0}</b></td>","ESTADO DEL INFORME");
            strTableHeader.AppendFormat("<td style='width:250px;text-align: center; '><b>{0}</b></td>","OBSERVACION");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>","N° OFICIO");
            strTableHeader.AppendFormat("<td style='width:80px;text-align: center; '><b>{0}</b></td>","FECHA OFICIO");
            strTableHeader.Append("</tr>");

            strTable.Append(strTableHeader.ToString());

            foreach (var item in lSolicitud)
            {
                strTableBody.Append("<tr>");
                strTableBody.AppendFormat("<td style='width:50px;text-align: center; '><b>{0}</b></td>", item.STR_EXPEDIENTE);
                strTableBody.AppendFormat("<td style='width:70px;text-align: center; '><b>{0}</b></td>", item.STR_FEC_SOLICITUD);
                strTableBody.AppendFormat("<td style='width:150px;text-align:center; '><b>{0}</b></td>", item.DESC_TIPO_DOCUMENTO);
                strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.NUMERO_DOC);
                strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.NOM_SOLICITANTE);
                strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.DESC_TIPO_ACTIVIDAD);
                strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.DESC_ESTADO);

                if (item.DESC_INFORME.Length>0)
                {
                    var _desc_informe = "N° " + item.DESC_INFORME + "-" + item.DESC_ANIO_INF;
                    strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", _desc_informe);
                }
                else
                    strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.DESC_INFORME);

                strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.FEC_APROBADO_LISTA);
                if (item.FLG_SATISFACTORIO)
                    strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.FLG_SATISFACTORIO == true && item.DESC_INFORME.Length > 0 ? "SATISFACTORIO" : "");
                else
                    strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.FLG_SATISFACTORIO == false && item.DESC_INFORME.Length > 0 ? "INSATISFACTORIO" : "");
                strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.OBS_INFORME);

                if (item.DESC_INFORME.Length > 0)
                {
                    var _desc_oficio = "N° " + item.DESC_OFICIO + "-" + item.DESC_ANIO_OFI;
                    strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", _desc_oficio);
                }
                else
                    strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.DESC_OFICIO);


                strTableBody.AppendFormat("<td style='width:60px;text-align: center; '><b>{0}</b></td>", item.FEC_EMISON_OFICIO);
                strTableBody.Append("</tr>");
            }

            strTable.Append(strTableBody.ToString());

            strTable.Append("</table>");
            strTable.Append("</div>");
            strTable.Append("</body>");
            strTable.Append("</html>");

            return strTable;
        }
    }
}
