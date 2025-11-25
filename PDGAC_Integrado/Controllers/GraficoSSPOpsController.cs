using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class GraficoSSPOpsController : baseController
    {
        //
        // GET: /GraficoSSPOps/

        public ActionResult Index()
        {
            BEDashboardSSP o_Data = new BEDashboardSSP();
            o_Data = new T_GENM_DASHBOARD_SSP_LN().prd_rpt_filtro_ops();

            return View(o_Data);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGeneralSucesoOps(BEDashboardSSP objData)
        {
            var Aux_Resultado = new T_GENM_DASHBOARD_SSP_LN().prd_rpt_general_ops(objData);

            Aux_Resultado.l_Objeto_Fase_Vuelo = new List<object>();
            Aux_Resultado.l_Nombre_Fase_Vuelo = new object[0];

            var groupedFaseVuelo = Aux_Resultado.l_Suceso
            .GroupBy(x => x.DESC_FASE_VUELO)
            .Select(g => new
            {
                DESC_FASE_VUELO = g.Key,
                CANTIDAD = g.Count()
            })
            .OrderByDescending(g => g.CANTIDAD)
            .ToList();

            Aux_Resultado.l_Objeto_Fase_Vuelo.Add(new
            {
                name = "FASE VUELO",
                data = groupedFaseVuelo.Select(o => o.CANTIDAD).ToList()
            });
            Aux_Resultado.l_Nombre_Fase_Vuelo = groupedFaseVuelo.Select(o => o.DESC_FASE_VUELO).ToArray();

            Aux_Resultado.l_Objeto_Tipo_Servicio = new List<object>();
            Aux_Resultado.l_Nombre_Tipo_Servicio = new object[0];

            var groupedTipoServicio = Aux_Resultado.l_Suceso
            .GroupBy(x => x.DESC_TIPO_SERVICIO)
            .Select(g => new
            {
                DESC_TIPO_SERVICIO = g.Key,
                CANTIDAD = g.Select(y => y.ID_SUCESO_NO).Distinct().Count()
            })
            .OrderByDescending(g => g.CANTIDAD)
            .ToList();

            Aux_Resultado.l_Objeto_Tipo_Servicio.Add(new
            {
                name = "TIPO SERVICIO",
                data = groupedTipoServicio.Select(o => o.CANTIDAD).ToList()
            });
            Aux_Resultado.l_Nombre_Tipo_Servicio = groupedTipoServicio.Select(o => o.DESC_TIPO_SERVICIO).ToArray();

            Aux_Resultado.l_Objeto_Ano = new List<object>();
            Aux_Resultado.l_Nombres_Ano = new object[0];

            var lgroupedAnio = Aux_Resultado.l_Suceso
            .GroupBy(x => new { x.DESC_ANIO, x.COLOR })
            .Select(g => new
            {
                DESC_ANIO = g.Key.DESC_ANIO,
                COLOR = g.Key.COLOR                
            })
            .OrderByDescending(g => g.DESC_ANIO)
            .ToList();

            var lgroupedTitulo = Aux_Resultado.l_Suceso
            .GroupBy(x => new { x.ID_TITULO_SUCESO_NO, x.DESC_TITULO})
            .Select(g => new
            {
                ID_TITULO_SUCESO_NO = g.Key.ID_TITULO_SUCESO_NO,
                DESC_TITULO = g.Key.DESC_TITULO
            })
            .OrderByDescending(g => g.DESC_TITULO)
            .ToList();

            foreach (var item in lgroupedAnio)
            {
                var lobjeto = new List<object>();
                foreach (var item2 in lgroupedTitulo)
                {
                    int total = Aux_Resultado.l_Suceso.Where(p => p.DESC_ANIO == item.DESC_ANIO
                                                   && p.ID_TITULO_SUCESO_NO == item2.ID_TITULO_SUCESO_NO)
                        .Select(p => p.ID_SUCESO_NO)
                        .Distinct()
                        .Count();

                    lobjeto.Add(total);
                }
                Aux_Resultado.l_Objeto_Ano.Add(new { name = item.DESC_ANIO, data = lobjeto, color = item.COLOR });
            }
            
            Aux_Resultado.l_Nombres_Ano = lgroupedTitulo.Select(o => o.DESC_TITULO).ToArray();

            Aux_Resultado.TOTAL = Aux_Resultado.l_Suceso.Select(p => p.ID_SUCESO_NO)
                        .Distinct()
                        .Count();
            
            
            BEDashboardSSP o_Data1 = new BEDashboardSSP();
            o_Data1.l_Objeto_Fase_Vuelo = Aux_Resultado.l_Objeto_Fase_Vuelo;
            o_Data1.l_Nombre_Fase_Vuelo = Aux_Resultado.l_Nombre_Fase_Vuelo;
            o_Data1.l_Objeto_Tipo_Servicio = Aux_Resultado.l_Objeto_Tipo_Servicio;
            o_Data1.l_Nombre_Tipo_Servicio = Aux_Resultado.l_Nombre_Tipo_Servicio;
            o_Data1.l_Objeto_Ano = Aux_Resultado.l_Objeto_Ano;
            o_Data1.l_Nombres_Ano = Aux_Resultado.l_Nombres_Ano;
            o_Data1.TOTAL = Aux_Resultado.TOTAL;

            return JsonData(o_Data1);
        }

    }
}
