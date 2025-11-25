using DocumentFormat.OpenXml.Bibliography;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PvePrepararExamenController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchPrepararExamen(T_GENM_EXAMEN_TEORICO_PVE p_Genm_Examen_Teorico_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE_LN().prd_Search_Preparar_Examen(p_Genm_Examen_Teorico_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Examen_Teorico_Pve);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectUsuarioPve(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Usuario_Pve = new List<T_GENM_USUARIO_PVE>();

            if (!String.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Usuario_Pve = new T_GENM_USUARIO_PVE_LN().prd_Select_Usuario_Pve(NOMBRE_COMPLETO);
            }

            return JsonData(l_Genm_Usuario_Pve);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult EmitirReporteExamen(string XID_EXAMEN_TEORICO_PVE = "", int RESPUESTA = 0)
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE) || RESPUESTA <= 0)
            {
                return HttpNotFound();
            }

            var o_Genm_Examen_Teorico_Pve = new T_GENM_EXAMEN_TEORICO_PVE() { XID_EXAMEN_TEORICO_PVE = XID_EXAMEN_TEORICO_PVE };

            ViewBag.Respuesta = RESPUESTA;

            return PartialView("_EmitirReporteExamen", o_Genm_Examen_Teorico_Pve);
        }

        [HttpGet]
        public ActionResult DownloadRespuestasCorrectas(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptExamenTeoricoPve.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EXAMEN_TEORICO_PVE", Str_Value = CShrapEncryption.DecryptString(XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey) });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_RESPUESTA", Str_Value = "1" });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            return File(beReporte.REPORTE, "application/pdf");
        }

        [HttpGet]
        public ActionResult DownloadRespuestasIncorrectas(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptExamenTeoricoPve.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EXAMEN_TEORICO_PVE", Str_Value = CShrapEncryption.DecryptString(XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey) });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_RESPUESTA", Str_Value = "2" });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            return File(beReporte.REPORTE, "application/pdf");
        }

        [HttpGet]
        public ActionResult DownloadSinRespuestas(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptExamenTeoricoPve.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EXAMEN_TEORICO_PVE", Str_Value = CShrapEncryption.DecryptString(XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey) });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_RESPUESTA", Str_Value = "3" });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            return File(beReporte.REPORTE, "application/pdf");
        }

        [HttpGet]
        public ActionResult DownloadTodasRespuestas(string XID_EXAMEN_TEORICO_PVE = "")
        {
            if (String.IsNullOrEmpty(XID_EXAMEN_TEORICO_PVE))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "PVE_DGAC/RptExamenTeoricoPve.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EXAMEN_TEORICO_PVE", Str_Value = CShrapEncryption.DecryptString(XID_EXAMEN_TEORICO_PVE, VariablesWeb.AuthKey) });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_RESPUESTA", Str_Value = "4" });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            return File(beReporte.REPORTE, "application/pdf");
        }
    }
}
