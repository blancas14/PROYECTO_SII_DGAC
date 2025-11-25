using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class HTramiteOnlineController : baseController
    {

        [UserSystem]
        public ActionResult Index()
        {
            ViewBag.FechaInicio = "01/01/" + DateTime.Now.Year.ToString();
            ViewBag.FechaFin = DateTime.Now.ToString("dd/MM/yyyy");

            ViewBag.ListaTipoTramite = new T_MAE_TIPO_TRAMITE_ONLINE_LN().Prd_SelPag_TipoTramite();

            return View();
        }

        public ActionResult ListarHTramitePagoOnline(T_GEND_CONCEPTO_PAGO_ONLINE o_GEND_CONCEPTO_PAGO_ONLINE, int page = 0, int pageSize = 10)
        {
            string _Fecha_Inicio = "";
            string _Fecha_Hasta = "";
            if (o_GEND_CONCEPTO_PAGO_ONLINE.RANGO_FECHA != null)
            {
                var _Rango_Fecha = o_GEND_CONCEPTO_PAGO_ONLINE.RANGO_FECHA.Trim().Split('-');
                 _Fecha_Inicio = _Rango_Fecha[0].ToString().Trim();
                 _Fecha_Hasta = _Rango_Fecha[1].ToString().Trim();
            }
            else {
                 _Fecha_Inicio = "01/01/" + DateTime.Now.Year.ToString();
                 _Fecha_Hasta = DateTime.Now.ToString("dd/MM/yyyy");
            }
            

            List<T_GEND_CONCEPTO_PAGO_ONLINE> l_GEND_CONCEPTO_PAGO_ONLINE = new T_GEND_CONCEPTO_PAGO_ONLINE_LN().prd_pag_hatencion_online(page, pageSize, o_GEND_CONCEPTO_PAGO_ONLINE.NUMERO_DOCUMENTO, o_GEND_CONCEPTO_PAGO_ONLINE.PERSONAL_AERONAUTICO,o_GEND_CONCEPTO_PAGO_ONLINE.XID_TIPO_TRAMITE_ONLINE,o_GEND_CONCEPTO_PAGO_ONLINE.XID_TIPO_LICENCIA, _Fecha_Inicio, _Fecha_Hasta, o_GEND_CONCEPTO_PAGO_ONLINE.FLG_ALL_RANGE);

            pageSize = l_GEND_CONCEPTO_PAGO_ONLINE.Count == 0 ? 0 : l_GEND_CONCEPTO_PAGO_ONLINE[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_CONCEPTO_PAGO_ONLINE }, JsonRequestBehavior.AllowGet);
        }

        [AllowAnonymous]
        [HttpPost]
        public JsonResult SelectLicencia(string objOption)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> errores = new Dictionary<string, object>();
            List<T_MAE_TIPO_LICENCIA> l_MAE_TIPO_LICENCIA = null;
            bool rpta = true;
            try
            {
                l_MAE_TIPO_LICENCIA = new T_MAE_TIPO_LICENCIA_LN().prd_ListaTipoLicenciaTOnline(objOption);
                rpta = true;
            }
            catch (Exception e)
            {
                lista.Add("*", e.Message.ToString());
                rpta = false;
                errores = lista;
                
            }

            return Json(new { l_MAE_TIPO_LICENCIA = l_MAE_TIPO_LICENCIA, rpta = rpta, errores = errores });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportHTramiteOnline(string NRO_DOCUMENTO, string NOMBRE_COMPLETO, string XID_TIPO_TRAMITE_ONLINE, string XID_TIPO_LICENCIA, string RANGO_FECHA, bool flg_all_Range)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Atenciones Tramite Online.xls");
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

            string _Fecha_Inicio = "";
            string _Fecha_Hasta = "";
            
            var _Rango_Fecha = RANGO_FECHA.Trim().Split('-');
            _Fecha_Inicio = _Rango_Fecha[0].ToString().Trim();
            _Fecha_Hasta = _Rango_Fecha[1].ToString().Trim();

            ViewBag.file = new T_GEND_CONCEPTO_PAGO_ONLINE_LN().prd_Get_Report_Export(NRO_DOCUMENTO, NOMBRE_COMPLETO, XID_TIPO_TRAMITE_ONLINE, XID_TIPO_LICENCIA, _Fecha_Inicio, _Fecha_Hasta, flg_all_Range);

            return View();
        }

        [UserSystem]
        public ActionResult IndicadoresHTramite()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteHTramite()
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "Tramite_Online/Rpt_Cab_TlicenciasDGAC.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_DESC_ANIO", Str_Value = DateTime.Now.Year.ToString() });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_DESC_MES", Str_Value = "0" });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosStringCliente(lParameter, beReporte.NOMBRE_REPORTE,1,1,1);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

    }
}
