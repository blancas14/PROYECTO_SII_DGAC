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
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class DashboardRBSController : baseController
    {
        //
        // GET: /DashboardRBS/

        public ActionResult Index()
        {
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();

            int Id_Giro = (int)EnumGiro.Id_OMA;

            o_RBS = new T_GENM_VIGILANCIA_RBS_LN().prd_get_filtro_rbs(Id_Giro);

            return View(o_RBS);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGrafico(T_GENM_VIGILANCIA_RBS objData)
        {
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS_LN().prd_grafico_general_rbs(objData);

            var agrupadoEstado = o_RBS.l_T_Mae_Estado_RBS
                .GroupBy(x => x.NRO_CERTIFICADO)
                .Select(grupo => new
                {
                    NRO_CERTIFICADO = grupo.Key,
                    Series = grupo.Select(x => new
                    {
                        DESCRIPCION = x.DESCRIPCION,
                        TOTAL = x.TOTAL,
                        COLOR = x.COLOR
                    }).ToList()
                }).ToList();

            var agrupadoPeligro = o_RBS.l_T_GENM_PELIGRO_RBS
                .GroupBy(x => x.NRO_CERTIFICADO)
                .Select(g => new
                {
                    NRO_CERTIFICADO = g.Key,
                    Datos = g.Select(x => new
                    {
                        CODIGO = x.CODIGO,
                        TOTAL = x.TOTAL
                    }).ToArray()
                }).ToArray();

            var agrupadoTipoPeligro = o_RBS.l_T_MAE_TIPO_PELIGRO_RBS
                .GroupBy(x => x.NRO_CERTIFICADO)
                .Select(grupo => new
                {
                    NRO_CERTIFICADO = grupo.Key,
                    Series = grupo.Select(x => new
                    {
                        DESCRIPCION = x.DESCRIPCION,
                        TOTAL = x.TOTAL,
                        ABREVIATURA = x.ABREVIATURA
                    }).ToList()
                }).ToList();


            var resultadoTotal = new
            {
                ResultadoEstado = agrupadoEstado,
                ResultadoPeligro = agrupadoPeligro,
                ResultadoTipoPeligro = agrupadoTipoPeligro,
            };

            return JsonData(resultadoTotal);
        }

    }
}
