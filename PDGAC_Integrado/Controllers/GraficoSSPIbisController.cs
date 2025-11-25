using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class GraficoSSPIbisController : baseController
    {
        //
        // GET: /GraficoSSPIbis/

        public ActionResult Index()
        {
            BEDashboardSSP o_Data = new BEDashboardSSP();
            o_Data = new T_GENM_DASHBOARD_SSP_LN().prd_rpt_filtro_ibis();

            return View(o_Data);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGeneralSucesoIbis(BEDashboardSSP objData)
        {
            var Aux_Resultado = new T_GENM_DASHBOARD_SSP_LN().prd_rpt_general_ibis(objData);

            Aux_Resultado.l_Objeto_Tamano_Ave = new List<object>();
            Aux_Resultado.l_Nombre_Tamano_Ave = new object[0];
            List<object> l_Cantidad = new List<object>();
            foreach(var itemTamanoAve in Aux_Resultado.l_T_Mae_Tamano_Ave)
            {
                var total = Aux_Resultado.l_Suceso.Where(p => p.DESC_TAMANO_AVE == itemTamanoAve.DESCRIPCION).Count();
                l_Cantidad.Add(total);
            }
            Aux_Resultado.l_Objeto_Tamano_Ave.Add(new { name = "TAMAÑO AVE", data = l_Cantidad });
            Aux_Resultado.l_Nombre_Tamano_Ave = Aux_Resultado.l_T_Mae_Tamano_Ave.Select(o => o.DESCRIPCION).ToArray();


            Aux_Resultado.l_Objeto_Ave_Observada = new List<object>();
            Aux_Resultado.l_Nombre_Ave_Observada = new object[0];
            l_Cantidad = new List<object>();
            foreach (var itemAveObservada in Aux_Resultado.l_T_Mae_Ave_Observada)
            {
                var total = Aux_Resultado.l_Suceso.Where(p => p.DESC_AVE_OBSERVADA == itemAveObservada.DESCRIPCION).Count();
                l_Cantidad.Add(total);
            }
            Aux_Resultado.l_Objeto_Ave_Observada.Add(new { name = "AVE OBSERVADA", data = l_Cantidad });
            Aux_Resultado.l_Nombre_Ave_Observada = Aux_Resultado.l_T_Mae_Ave_Observada.Select(o => o.DESCRIPCION).ToArray();


            Aux_Resultado.l_Objeto_Ave_Golpeada = new List<object>();
            Aux_Resultado.l_Nombre_Ave_Golpeada = new object[0];
            l_Cantidad = new List<object>();
            foreach (var itemAveGolpeada in Aux_Resultado.l_T_Mae_Ave_Golpeada)
            {
                var total = Aux_Resultado.l_Suceso.Where(p => p.DESC_AVE_GOLPEADA == itemAveGolpeada.DESCRIPCION).Count();
                l_Cantidad.Add(total);
            }
            Aux_Resultado.l_Objeto_Ave_Golpeada.Add(new { name = "AVE GOLPEADA", data = l_Cantidad });
            Aux_Resultado.l_Nombre_Ave_Golpeada = Aux_Resultado.l_T_Mae_Ave_Golpeada.Select(o => o.DESCRIPCION).ToArray();


            Aux_Resultado.l_Objeto_Especie_Ave = new List<object>();
            Aux_Resultado.l_Nombre_Especie_Ave = new object[0];
            l_Cantidad = new List<object>();
            foreach (var itemEspecieAve in Aux_Resultado.l_T_Mae_Especie_Ave)
            {
                var total = Aux_Resultado.l_Suceso.Where(p => p.DESC_ESPECIE_AVE == itemEspecieAve.NOMBRE_COMUN).Count();
                l_Cantidad.Add(total);
            }
            Aux_Resultado.l_Objeto_Especie_Ave.Add(new { name = "ESPECIE AVE", data = l_Cantidad });
            Aux_Resultado.l_Nombre_Especie_Ave = Aux_Resultado.l_T_Mae_Especie_Ave.Select(o => o.NOMBRE_COMUN).ToArray();


            Aux_Resultado.TOTAL = Aux_Resultado.l_Suceso.Count();

            BEDashboardSSP o_Data1 = new BEDashboardSSP();
            o_Data1.l_Objeto_Tamano_Ave = Aux_Resultado.l_Objeto_Tamano_Ave;
            o_Data1.l_Nombre_Tamano_Ave = Aux_Resultado.l_Nombre_Tamano_Ave;
            o_Data1.l_Objeto_Ave_Observada = Aux_Resultado.l_Objeto_Ave_Observada;
            o_Data1.l_Nombre_Ave_Observada = Aux_Resultado.l_Nombre_Ave_Observada;
            o_Data1.l_Objeto_Ave_Golpeada = Aux_Resultado.l_Objeto_Ave_Golpeada;
            o_Data1.l_Nombre_Ave_Golpeada = Aux_Resultado.l_Nombre_Ave_Golpeada;
            o_Data1.l_Objeto_Especie_Ave = Aux_Resultado.l_Objeto_Especie_Ave;
            o_Data1.l_Nombre_Especie_Ave = Aux_Resultado.l_Nombre_Especie_Ave;
            o_Data1.TOTAL = Aux_Resultado.TOTAL;

            return JsonData(o_Data1);
        }

    }
}
