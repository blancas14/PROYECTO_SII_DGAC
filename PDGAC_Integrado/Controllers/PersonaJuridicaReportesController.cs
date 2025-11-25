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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PersonaJuridicaReportesController : baseController
    {
        //
        // GET: /PersonaJuridicaReportes/

        [UserSystem]
        [HttpGet]
        public ActionResult Index()
        {
            BEReportePersonaJuridica o_BEPersonaJuridica = new BEReportePersonaJuridica();
            o_BEPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_prepara_reporte_pj();

            string tipo = "AUTORIZACION";
            List<T_MAE_ESTADO_AUTO_CERT> l_Estado_Autorizacion = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);

            o_BEPersonaJuridica.T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_cert();
            o_BEPersonaJuridica.l_Estado_Autorizacion = l_Estado_Autorizacion;


            return View(o_BEPersonaJuridica);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcel(string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Certificaciones y Autorizaciones.xls");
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

            /*int Id_Plan_Vigilancia_DS = 1101;
            string Id_Persona_Juridica = "2,3,4,5,6,7,186,241";
            int Id_Estado_Plan_Vigilancia_DS = 881;*/

            ViewBag.file = new T_GENM_PERSONA_JURIDICA_LN().rptPersonaJuridica(Id_Persona_Juridica).ToString();
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReportePersonaJuridica(string Id_Persona_Juridica)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "Empresas/RptEmpresas.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = Id_Persona_Juridica });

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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetRapCert(string Id_Giro)
        {
            try
            {
                List<T_GENM_RAP> l_T_GENM_RAP = new List<T_GENM_RAP>();
                l_T_GENM_RAP = new T_GENM_RAP_LN().prd_sel_gir_rap_cert(Id_Giro);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_RAP = l_T_GENM_RAP
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonaJuridicaCert(string Id_Giro, string Id_Rap)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_per_cert(Id_Giro, Id_Rap);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = l_T_GENM_PERSONA_JURIDICA
                });
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarToExcelCertificacion(string Id_Giro, string Id_Rap, string Id_Persona_Juridica)
        {

            string resultado = new T_GENM_PERSONA_JURIDICA_LN().prd_Get_Rpt_Certificacion(Id_Giro, Id_Rap, Id_Persona_Juridica).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportarToExcelCertificacion(string Id_Giro, string Id_Rap, string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Empresas Certificadas.xls");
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


            ViewBag.file = new T_GENM_PERSONA_JURIDICA_LN().prd_Get_Rpt_Certificacion(Id_Giro, Id_Rap, Id_Persona_Juridica).ToString();
            return View();
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerReporteAutorizacion(string Id_Persona_Juridica, string Id_Estado)
        {
            bool flag = true;
            string message = "";
            string [] Estado= Id_Estado.Split(',');
            string rptEstado = "";
            foreach (var new_estado in Estado)
            {
                rptEstado = rptEstado + ',' + CShrapEncryption.DecryptString(new_estado.ToString(), VariablesWeb.AuthKey);      
            }

            rptEstado = rptEstado.Substring(1);


            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "Empresas/RptAutEmpresas.rdl";
                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONAJURIDICA", Str_Value = Id_Persona_Juridica });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_ESTADO_AUT", Str_Value = rptEstado });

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
