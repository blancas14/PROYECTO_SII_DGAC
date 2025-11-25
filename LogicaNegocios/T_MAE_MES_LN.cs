using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_MES_LN
    {
        public List<T_MAE_MES> prd_select_mes()
        {
            return new T_MAE_MES_DA().prd_select_mes();
        }
        public List<T_MAE_MES> prd_select_mes_pv(int Id_Inspector, string In_Id_Plan_Vigilancia)
        {
            return new T_MAE_MES_DA().prd_select_mes_pv(Id_Inspector, In_Id_Plan_Vigilancia);
        }
        public List<T_MAE_MES> prd_get_Mes_Plan_Vig(string Id_Plan_Vigilancia, string Id_Coordinacion_Tecnica)
        {
            return new T_MAE_MES_DA().prd_get_Mes_Plan_Vig(Id_Plan_Vigilancia, Id_Coordinacion_Tecnica);
        }
        public List<T_MAE_MES> prd_get_mes_actividad(string Id_Plan_Vigilancia)
        {
            return new T_MAE_MES_DA().prd_get_mes_actividad(Id_Plan_Vigilancia);
        }
        public List<T_MAE_MES> prd_get_Meses_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            return new T_MAE_MES_DA().prd_get_Meses_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad);
        }
        public List<T_MAE_MES> prd_get_mes_nav_cumpl_pv(string Id_Plan_Vigilancia, string Id_Tipo_Actividad)
        {
            return new T_MAE_MES_DA().prd_get_mes_nav_cumpl_pv(Id_Plan_Vigilancia, Id_Tipo_Actividad);
        }
        public List<T_MAE_MES> prd_get_mes_nav_prog_pv(string Id_Plan_Vigilancia)
        {
            return new T_MAE_MES_DA().prd_get_mes_nav_prog_pv(Id_Plan_Vigilancia);
        }
        public StringBuilder getFChartsMes()
        {
            StringBuilder fcharts = new StringBuilder();
            StringBuilder xmldata = new StringBuilder();

            xmldata.Append(@"""<chart caption='Titulo' subcaption='Subtitulo' xaxisname='Mes' yaxisname='Cantidad' numberprefix='$' palettecolors='#008ee4' bgalpha='0' borderalpha='20' canvasborderalpha='0' theme='fint' useplotgradientcolor='0' plotborderalpha='10' placevaluesinside='1' rotatevalues='1' valuefontcolor='#ffffff' captionpadding='20' showaxislines='1' axislinealpha='25' divlinealpha='10'>");

            List<T_MAE_MES> l_t_mes = new List<T_MAE_MES>();

            l_t_mes = new T_MAE_MES_DA().prd_get_mes_cant();

            foreach (var obj in l_t_mes)
            {
                xmldata.Append(@"<set label='" + obj.DESCRIPCION + "' value='" + obj.ID_MES + "' />");
            }

            xmldata.Append(@"</chart>""");

            fcharts.AppendLine(@"<script type=""text/javascript"">");
            fcharts.AppendLine(@"FusionCharts.ready(function () {");
            fcharts.AppendLine(@"var myChart = new FusionCharts({");
            fcharts.AppendLine(@"""type"": ""column2d"",");
            fcharts.AppendLine(@"""renderAt"": ""chartContainer"",");
            fcharts.AppendLine(@"""width"": ""1200"",");
            fcharts.AppendLine(@"""height"": ""500"",");
            fcharts.AppendLine(@"""dataFormat"": ""xml"",");
            fcharts.AppendLine(@"""dataSource"": " + xmldata.ToString() + "");
            fcharts.AppendLine(@"});");
            fcharts.AppendLine(@"myChart.render();");
            fcharts.AppendLine(@"});");
            fcharts.AppendLine(@"</script>");


            return fcharts;
        }

        public List<T_MAE_MES> prd_get_mes_planifica(string Id_Plan_Vigilancia)
        {
            return new T_MAE_MES_DA().prd_get_mes_planifica(Id_Plan_Vigilancia);
        }
    }
}
