using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Spreadsheet;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveDashboardExamTeoricoController : baseController
    {
        public ActionResult Index()
        {
            ViewBag.SelAno = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Select_Ano();
            ViewBag.SelMes = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Select_Mes();
            ViewBag.SelEscuela = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Select_Escuela();
            ViewBag.SelCategoria = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Select_Categoria();

            return View();
        }


        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchResultado(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            var l_Aux_Resultado = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Search_Resultado(o_Aux_Dashboard_Exam_Teorico_Pve);

            return JsonData(l_Aux_Resultado);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchNoExamen(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            var l_Aux_Resultado = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Search_No_Examen(o_Aux_Dashboard_Exam_Teorico_Pve);
            
            var l_Temp_Resultado = new List<object>();

            var x = l_Aux_Resultado.Where(o => o.FLG_APROBADO).ToList();
            var y = l_Aux_Resultado.Where(o => !o.FLG_APROBADO).ToList();

            l_Temp_Resultado.Add(new { name = "APROBADO", data = l_Aux_Resultado.Where(o => o.FLG_APROBADO).Select(o => o.VALOR)});
            l_Temp_Resultado.Add(new { name = "DESAPROBADO", data = l_Aux_Resultado.Where(o => !o.FLG_APROBADO).Select(o => o.VALOR) });
            
            return JsonData(l_Temp_Resultado);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGetTotal(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            var o_Aux_Resultado = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Get_Total(o_Aux_Dashboard_Exam_Teorico_Pve);

            return JsonData(o_Aux_Resultado);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchEscuela(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            var l_Aux_Resultado = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Search_Escuela(o_Aux_Dashboard_Exam_Teorico_Pve);

            return JsonData(l_Aux_Resultado);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCategoria(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve)
        {
            var l_Aux_Resultado = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Search_Categoria(o_Aux_Dashboard_Exam_Teorico_Pve);

            return JsonData(l_Aux_Resultado);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchExamenTeorico(T_AUX_DASHBOARD_EXAM_TEORICO_PVE o_Aux_Dashboard_Exam_Teorico_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Examen_Teorico_Pve = new T_AUX_DASHBOARD_EXAM_TEORICO_PVE_LN().prd_Search_Examen_Teorico(o_Aux_Dashboard_Exam_Teorico_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Examen_Teorico_Pve);
        }
    }
}
