using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ReporteJiacController : Controller
    {
        //
        // GET: /ReporteJiac/

        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReporteJiac o_BEReporteJiac = new BEReporteJiac();

            o_BEReporteJiac.l_Mae_tipo_Infractor = new T_MAE_TIPO_INFRACTOR_LN().prd_sel_pag_tipo_infractor("", 1, 100);

            o_BEReporteJiac.l_Mae_Unidad_Organica = new T_MAE_RUTA_INFRACCION_LN().prd_sel_pag_Item_Infraccion("", 1, 100);

            o_BEReporteJiac.l_Mae_Tramite_Mesa= new T_MAE_TIPO_DOC_TRAMITE_LN().prd_select_tipo_tramite();

            o_BEReporteJiac.lMae_Ano=new T_MAE_ANO_LN().prd_pagina_Ano("");

            string str_fecha = "01/01/" + DateTime.Now.Year.ToString();

            o_BEReporteJiac.FEC_HECHO_INI = Convert.ToDateTime(str_fecha);
            o_BEReporteJiac.FEC_HECHO_FIN = DateTime.Now;

            o_BEReporteJiac.FEC_HECHO_INI_ORIGEN_SOME = Convert.ToDateTime(str_fecha);
            o_BEReporteJiac.FEC_HECHO_FIN_ORIGEN_SOME = DateTime.Now;

            return View(o_BEReporteJiac);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarReportJiacDetail(string id_tipo_infractor, string id_infractor, string cat_infraccion, string flg_aprobado, string fec_hecho_ini, string fec_hecho_fin, string Id_Tram_Mesa, string num_Docu, string I_Ano_Mesa, string num_Exp, string I_Ano_Exp)
        {

            string resultado = new T_GEND_REPORTE_JIAC_LN().prd_Get_Report_Detail1(id_tipo_infractor, id_infractor, cat_infraccion, flg_aprobado, fec_hecho_ini, fec_hecho_fin, Id_Tram_Mesa, num_Docu, I_Ano_Mesa, num_Exp, I_Ano_Exp).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportarReportJiacDetail(string id_tipo_infractor, string id_infractor, string cat_infraccion, string flg_aprobado, string fec_hecho_ini, string fec_hecho_fin, string Id_Tram_Mesa, string num_Docu, string I_Ano_Mesa, string num_Exp, string I_Ano_Exp)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte de Junta de Infracciones.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            ViewBag.file = new T_GEND_REPORTE_JIAC_LN().prd_Get_Report_Detail1(id_tipo_infractor, id_infractor, cat_infraccion, flg_aprobado, fec_hecho_ini, fec_hecho_fin, Id_Tram_Mesa, num_Docu, I_Ano_Mesa, num_Exp, I_Ano_Exp).ToString();


            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarReportJiacSituacion(string id_Unidad_Organica, string id_Unidad_Accion)
        {

            string resultado = new T_GEND_REPORTE_JIAC_LN().prd_Get_Report_Situacion(id_Unidad_Organica, id_Unidad_Accion).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportReportJiacSituacion(string id_Unidad_Organica, string id_Unidad_Accion)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte Situacion Actual - JIAC.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            ViewBag.file = new T_GEND_REPORTE_JIAC_LN().prd_Get_Report_Situacion(id_Unidad_Organica, id_Unidad_Accion).ToString();


            return View();
        }

    }
}
