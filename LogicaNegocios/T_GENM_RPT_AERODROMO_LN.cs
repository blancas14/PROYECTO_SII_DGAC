using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_RPT_AERODROMO_LN
    {
        public List<T_GENM_RPT_AERODROMO> prd_select_rpt_aerodromo()
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_select_rpt_aerodromo();
        }
        public BEReporteAerodromo prd_rpt_1(string Id_Ambito, string Id_Ano, int Id_Origen, string Id_Ciudad)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_1(Id_Ambito, Id_Ano, Id_Origen, Id_Ciudad);
        }
        public List<BEReporteAerodromo> prd_rpt_2(string Id_Ano, string Id_Tipo_Operacion, string Id_Ciudad, int Id_Ruta, int Id_Ambito, string Id_Departamento_Nac)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_2(Id_Ano, Id_Tipo_Operacion, Id_Ciudad, Id_Ruta, Id_Ambito, Id_Departamento_Nac);
        }
        public BEReporteAerodromo prd_rpt_3(string Id_Ano, string Id_Tipo_Operacion, string Id_Ciudad, int Id_Ruta, int Id_Ambito, string Id_Departamento_Nac)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_3(Id_Ano, Id_Tipo_Operacion, Id_Ciudad, Id_Ruta, Id_Ambito, Id_Departamento_Nac);
        }
        public List<BEReporteAerodromo> prd_export_rpt_1(string Id_Ano, int Id_Ambito, string Id_Tipo_Operacion, int Id_Ruta_Nac, string Id_Ciudad_Nac, string Id_Depart_Nac)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_export_rpt_1(Id_Ano, Id_Ambito, Id_Tipo_Operacion, Id_Ruta_Nac, Id_Ciudad_Nac, Id_Depart_Nac);
        }
        public List<BEReporteAerodromo> prd_export_rpt_2(int Id_Ano)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_export_rpt_2(Id_Ano);
        }
        public List<BEReporteAerodromo> prd_rpt_4()
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_4();
        }
        public List<BEReporteAerodromo> prd_rpt_5(string Id_Ano, int Id_Tipo_Operacion)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_5(Id_Ano, Id_Tipo_Operacion);
        }
        public BEReporteAerodromo prd_rpt_filtro()
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_filtro();
        }
        public List<T_MAE_AERODROMO> prd_get_OACI(string Id_Ano, int Id_Tipo_Operacion, int Id_Departamento, int Id_Origen)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_get_OACI(Id_Ano, Id_Tipo_Operacion, Id_Departamento, Id_Origen);
        }
        public List<BEReporteAerodromo> prd_get_continente(string Id_Ano, string Id_Tipo_Operacion)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_get_continente(Id_Ano, Id_Tipo_Operacion);
        }
        public List<BEReporteAerodromo> prd_get_pais(string Id_Ano, string Id_Tipo_Operacion, string Continente)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_get_pais(Id_Ano, Id_Tipo_Operacion, Continente);
        }
        public List<BEReporteAerodromo> prd_rpt_1_int(string Id_Ano, int Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Origen_Int, string Id_Ciudad)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_1_int(Id_Ano, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Origen_Int, Id_Ciudad);
        }
        public List<T_GENM_CIUDAD> prd_get_ciudad_int(string Id_Ano, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_get_ciudad_int(Id_Ano, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta);
        }
        public List<BEReporteAerodromo> prd_export_rpt_1_int(string Id_Ano, int Id_Ambito, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta_Int, string Id_Ciudad_Int)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_export_rpt_1_int(Id_Ano, Id_Ambito, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta_Int, Id_Ciudad_Int);
        }
        public List<BEReporteAerodromo> prd_get_ciudad_nac(string Id_Ano, string Id_Tipo_Operacion, int Id_Ruta, int Id_Ambito, string Id_Departamento)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_get_ciudad_nac(Id_Ano, Id_Tipo_Operacion, Id_Ruta, Id_Ambito, Id_Departamento);
        }
        public BEReporteAerodromo prd_rpt_3_int(string Id_Ano, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta_Int, string Id_Ciudad_Int, int Id_Ambito)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_3_int(Id_Ano, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta_Int, Id_Ciudad_Int, Id_Ambito);
        }
        public List<BEReporteAerodromo> prd_rpt_2_int(string Id_Ano, string Id_Tipo_Operacion, string Id_Continente, string Id_Pais, int Id_Ruta_Int, string Id_Ciudad_Int, int Id_Ambito)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_rpt_2_int(Id_Ano, Id_Tipo_Operacion, Id_Continente, Id_Pais, Id_Ruta_Int, Id_Ciudad_Int, Id_Ambito);
        }
        public List<T_MAE_ANO> prd_get_anio(string Id_Ambito, int Id_Flg)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_get_anio(Id_Ambito, Id_Flg);
        }
        public List<BEReporteAerodromo> prd_get_depart_nac(string Id_Ano, string Id_Tipo_Operacion, int Id_Ruta, int Id_Ambito)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_get_depart_nac(Id_Ano, Id_Tipo_Operacion, Id_Ruta, Id_Ambito);
        }
        public List<BEReporteAerodromo> prd_select_all_ciudad(string Id_Ambito, string Id_Ano, int Id_Origen)
        {
            return new T_GENM_RPT_AERODROMO_DA().prd_select_all_ciudad(Id_Ambito, Id_Ano, Id_Origen);
        }

        public StringBuilder rptEstadistico(string Id_Ambito, string Id_Ano, int Id_Origen, string Id_Ciudad)
        {
            StringBuilder strTableTotal = new StringBuilder();            
            StringBuilder strTable = new StringBuilder();
            StringBuilder strTableBody = new StringBuilder();
            StringBuilder strBodyBegin = new StringBuilder();
            StringBuilder strBodyEnd = new StringBuilder();

            string name_excel = Id_Ambito == "1" ? "- Nacional" : Id_Ambito == "2" ? "- Internacional" : "- Nac - Inter";

            string Origen = Id_Origen == 1 ? "ORIGEN" : Id_Origen == 2 ? "DESTINO" : "ORIGEN - DESTINO";

            BEReporteAerodromo o_Reporte_Aerodromo = new T_GENM_RPT_AERODROMO_DA().prd_rpt_1(Id_Ambito, Id_Ano, Id_Origen, Id_Ciudad);

            strBodyBegin.Append("<div class='col-md-12' align='center' style='overflow: auto;'>");
            strBodyBegin.Append("<div class='form-group'>");
            strBodyBegin.Append("<div align='center'>");
            strBodyBegin.Append("<b style='font-size: 16pt'>Vuelos Realizados Anualmente Por Ciudad " + name_excel + "</b>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("</p></p>");
            strBodyBegin.Append("<table border='1' id='grid_Insp_PorDeaprobar' class='tableContent'>");

            strBodyBegin.Append("<tr style='background-color: #D8D8D8;'>");            
            strBodyBegin.Append("<th class='text-center'>AÑO</td>");
            strBodyBegin.Append("<th class='text-center'>" + Origen + "</td>");
            strBodyBegin.Append("<th class='text-center'>VUELOS REALIZADOS</td>");
            strBodyBegin.Append("</tr>");

            strTable.Append(strBodyBegin.ToString());

            int anio = 0;

            foreach (BEReporteAerodromo obj in o_Reporte_Aerodromo.l_T_Rpt_Ano)
            {
               
                strTableBody.Append("<tr class='tr_hover'>");
                strTableBody.Append("<td class='text-center'>" + obj.DESC_ANIO.ToString() + "</td>");
                strTableBody.Append("<td class='text-center'>" + obj.CIUDAD.ToString() + "</td>");
                strTableBody.Append("<td class='text-right'>" + obj.VUEL_REALI.ToString() + "</td>");
                strTableBody.Append("</tr>");

                anio = anio + obj.VUEL_REALI;
            }

            strTableBody.Append("<tr class='tr_hover'>");
            strTableBody.Append("<td colspan = '2' class='text-right'><b>Total</b></td>");
            strTableBody.Append("<td class='text-right'><b>" + anio + "</b></td>");
            strTableBody.Append("</tr>");

            strTable.Append(strTableBody.ToString());

            strBodyEnd.Append("</table>");
            strBodyEnd.Append("</div>");

            strTable.Append(strBodyEnd.ToString());
            
            strTable.Append("</div>");

            strTableTotal.Append(strTable.ToString());

            strBodyBegin.Clear();
            strTableBody.Clear();
            strTable.Clear();

            strTableTotal.Append("^");

            strBodyBegin.Append("<div class='col-md-12' align='center' style='overflow: auto;'>");
            strBodyBegin.Append("<div class='form-group'>");
            strBodyBegin.Append("<div align='center'>");
            strBodyBegin.Append("<b style='font-size: 16pt'>Vuelos Realizados Mensualmente Por Ciudad " + name_excel + "</b>");
            strBodyBegin.Append("</div>");
            strBodyBegin.Append("</p></p>");
            strBodyBegin.Append("<table border='1' id='grid_Insp_PorDeaprobar' class='tableContent'>");

            strBodyBegin.Append("<tr style='background-color: #D8D8D8;'>");
            strBodyBegin.Append("<th class='text-center'>AÑO</td>");
            strBodyBegin.Append("<th class='text-center'>MES</td>");
            strBodyBegin.Append("<th class='text-center'>" + Origen + "</td>");
            strBodyBegin.Append("<th class='text-center'>VUELOS REALIZADOS</td>");
            strBodyBegin.Append("</tr>");

            strTable.Append(strBodyBegin.ToString());

            int mes = 0;

            foreach (BEReporteAerodromo obj in o_Reporte_Aerodromo.l_T_Rpt_Ano_Mes)
            {

                strTableBody.Append("<tr class='tr_hover'>");
                strTableBody.Append("<td class='text-center'>" + obj.DESC_ANIO.ToString() + "</td>");
                strTableBody.Append("<td class='text-center'>" + obj.DESC_MES.ToString() + "</td>");
                strTableBody.Append("<td class='text-center'>" + obj.CIUDAD.ToString() + "</td>");
                strTableBody.Append("<td class='text-right'>" + obj.VUEL_REALI.ToString() + "</td>");
                strTableBody.Append("</tr>");

                mes = mes + obj.VUEL_REALI;
            }

            strTableBody.Append("<tr class='tr_hover'>");
            strTableBody.Append("<td colspan = '3' class='text-right'><b>Total</b></td>");
            strTableBody.Append("<td class='text-right'><b>" + mes + "</b></td>");
            strTableBody.Append("</tr>");

            strTable.Append(strTableBody.ToString());

            strBodyEnd.Append("</table>");
            strBodyEnd.Append("</div>");

            strTable.Append(strBodyEnd.ToString());

            strTable.Append("</div>");

            strTableTotal.Append(strTable.ToString());

            return strTableTotal;

        }
    }
}
