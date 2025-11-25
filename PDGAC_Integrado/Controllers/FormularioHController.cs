using Entidades;
using LogicaNegocios;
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
    public class FormularioHController : Controller
    {
        //
        // GET: /FormularioH/

        public ActionResult Index()
        {
            BEReporteParqueAereo o_BEParqueAereo = new BEReporteParqueAereo();
            o_BEParqueAereo.T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano().OrderByDescending(p => p.DESCRIPCION).ToList();
            o_BEParqueAereo.T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes().OrderBy(p => p.ID_MES).ToList();
            return View(o_BEParqueAereo);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelRPT1(string Id_Situacion, string Id_Anio, string Id_Mes)
        {

            string resultado = "correcto";

            resultado = new T_GENM_AERONAVE_PA_LN().Prd_FormatoH_1(Id_Situacion, Id_Anio, Id_Mes).ToString();
            return Json(new { resultado = resultado });
        }

        [UserSystemAttribute]
        public ActionResult ListaAeronaves(string str1, string str2, string str3, string str4, string str5)
        {
            List<BEConsultaInfoAeronavePA> L_BE_COnsulta = new T_GENM_AERONAVE_PA_LN().Prd_ListaFormatoH_1(str1, str2, str3, str4, str5);
            ViewBag.ModeloAeronave =  L_BE_COnsulta.First().DESC_FABRICANTE+" "+L_BE_COnsulta.First().DESC_MODELO;

            return PartialView("_ListaAeronaves", L_BE_COnsulta);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelRPT1(string Id_Situacion, string Id_Anio, string Id_Mes)
        {
            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=FormularioH-Parte_1.xls");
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

            ViewBag.file = new T_GENM_AERONAVE_PA_LN().Prd_FormatoH_1(Id_Situacion, Id_Anio, Id_Mes).ToString();
            return View();
        }

        [UserSystemAttribute]
        public ActionResult PrintReportPart1(string Id_Situacion = "", string Id_Anio = "", string Id_Mes="")
        {
            T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
            o_Aeronave.XID_SITUACION = Id_Situacion;
            o_Aeronave.XANO = Id_Anio;
            o_Aeronave.XMES = Id_Mes;
            return PartialView("_PrintReport1", o_Aeronave);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteOACI_1(string Id_Situacion, string Id_Ano, string Id_Mes)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/RptFormatoH_OACI.rdl";
                beReporte.RUTA_REPORTE = "";
                Id_Mes = CShrapEncryption.DecryptString(Id_Mes.ToString(), VariablesWeb.AuthKey);
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SITUACION", Str_Value = Id_Situacion });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO", Str_Value = Id_Ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = Id_Mes });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        public ActionResult PrintReportPart2(string Id_Situacion = "", string Id_Anio = "", string Id_Mes = "")
        {
            T_GENM_AERONAVE_PA o_Aeronave = new T_GENM_AERONAVE_PA();
            o_Aeronave.XID_SITUACION = Id_Situacion;
            o_Aeronave.XANO = Id_Anio;
            o_Aeronave.XMES = Id_Mes;
            return PartialView("_PrintReport2", o_Aeronave);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteOACI_2(string Id_Situacion, string Id_Ano, string Id_Mes)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "Parqueaereo/RptFormatoH_OACI_2.rdl";
                beReporte.RUTA_REPORTE = "";
                Id_Mes = CShrapEncryption.DecryptString(Id_Mes.ToString(), VariablesWeb.AuthKey);
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SITUACION", Str_Value = Id_Situacion });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO", Str_Value = Id_Ano });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = Id_Mes });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteH1(string Id_Situacion, string Id_Anio, string Id_Mes)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "Parqueaereo/RptFormatoH_OACI.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SITUACION", Str_Value = Id_Situacion });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO", Str_Value = Id_Anio });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = CShrapEncryption.DecryptString(Id_Mes,VariablesWeb.AuthKey) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteH2(string Id_Situacion, string Id_Anio, string Id_Mes)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "Parqueaereo/RptFormatoH_OACI_2.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_SITUACION", Str_Value = Id_Situacion });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ANIO", Str_Value = Id_Anio });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_MES", Str_Value = CShrapEncryption.DecryptString( Id_Mes,VariablesWeb.AuthKey) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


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
