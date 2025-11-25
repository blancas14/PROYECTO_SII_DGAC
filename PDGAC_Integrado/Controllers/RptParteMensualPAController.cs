using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace PDGAC_Integrado.Controllers
{
    public class RptParteMensualPAController : Controller
    {
        //
        // GET: /RptParteMensualPA/

        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReporteParqueAereo o_BEParqueAereo = new BEReporteParqueAereo();
            o_BEParqueAereo = new T_GENM_BANDEJA_LN().prd_sel_prepara_rpt_pa_admin();

            //List<T_MAE_ANO> L_TMAE_ANO = new List<T_MAE_ANO>();

            //o_BEParqueAereo.T_Mae_Ano.Where(P => Convert.ToInt16(P.DESCRIPCION) <= DateTime.Now.Year);

            return View(o_BEParqueAereo);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRPT1(string Id_Persona_Juridica,string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {

            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasVueloXAeronaveView(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave).ToString();

            return Json(new { resultado = resultado });

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExporToExcelRPT1(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Estadistico de Horas de Vuelo.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasVueloXAeronave(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRPT2(string Id_Persona_Juridica, string Id_Anio, string Id_TipoAeronave)
        {

            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticoResumenHorasVueloView(Id_Persona_Juridica, Id_Anio, Id_TipoAeronave).ToString();

            return Json(new { resultado = resultado });

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT2(string Id_Persona_Juridica, string Id_Anio, string  Id_TipoAeronave)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Resumen de Cuadro Estadistico de Parte Mensual.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticoResumenHorasVuelo(Id_Persona_Juridica, Id_Anio, Id_TipoAeronave).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRPT3(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {

            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_ParteMensualMotorView(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave).ToString();

            return Json(new { resultado = resultado });

        }


        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT3(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Parte Mensual Motores.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_ParteMensualMotor(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave).ToString();

            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRPT5(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {

            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_ParteMensualHeliceView(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave).ToString();

            return Json(new { resultado = resultado });

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT5(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Parte Mensual Helices.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_ParteMensualHelice(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave).ToString();

            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRPT4(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {

            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_ParteMensualAeronaveView(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave).ToString();

            return Json(new { resultado = resultado });

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExporToExcelRPT4(string Id_Persona_Juridica, string Id_Anio, string Id_Mes, string Str_Matricula, string Id_TipoAeronave)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Parte Mensual de Aeronaves.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_ParteMensualAeronave(Id_Persona_Juridica, Id_Anio, Id_Mes, Str_Matricula, Id_TipoAeronave).ToString();

            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRptHoraMotor(string Id_Persona_Juridica, string Id_Anio)
        {
            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasMotorAeronaveView(Id_Persona_Juridica, Id_Anio).ToString();
            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT7(string Id_Persona_Juridica, string Id_Anio)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Resumen de Cuadro Estadistico de Horas Motor Mensual.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasMotorAeronaveView(Id_Persona_Juridica, Id_Anio).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRptHoraHelice(string Id_Persona_Juridica, string Id_Anio)
        {
            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasHeliceAeronaveView(Id_Persona_Juridica, Id_Anio).ToString();
            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT8(string Id_Persona_Juridica, string Id_Anio)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Resumen de Cuadro Estadistico de Horas Helice Mensual.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasHeliceAeronaveView(Id_Persona_Juridica, Id_Anio).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRPT9(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {

            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasVueloXMotorView(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave).ToString();

            return Json(new { resultado = resultado });

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT9(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Estadistico_Horas_Vuelo_x_Motor.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasVueloXMotorView(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave).ToString();
            return View();
        }

        public JsonResult MostrarToExcelRPT10(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {

            string resultado = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasVueloXHeliceView(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave).ToString();

            return Json(new { resultado = resultado });

        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT10(string Id_Persona_Juridica, string Id_Anio, string Str_Matricula, string Id_TipoAeronave)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Estadistico_Horas_Vuelo_x_Helice.xls");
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

            ViewBag.file = new T_GEND_AERONAVE_PA_BANDEJA_LN().rpt_EstadisticodHorasVueloXHeliceView(Id_Persona_Juridica, Id_Anio, Str_Matricula, Id_TipoAeronave).ToString();
            return View();
        }
    }
}
