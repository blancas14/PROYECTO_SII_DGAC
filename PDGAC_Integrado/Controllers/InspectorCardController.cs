using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class InspectorCardController : baseController
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(InspectorCardController));

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchInspectorCard(T_GEND_INSPECTOR_CARD p_Gend_Inspector_Card, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD_LN().prd_Search_Inspector_Card(p_Gend_Inspector_Card, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Gend_Inspector_Card);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_INSPECTOR_CARD = "")
        {
            T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = null;

            if (string.IsNullOrEmpty(XID_INSPECTOR_CARD))
            {
                return HttpNotFound();
            }

            o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD_LN().prd_Get_Inspector_Card(XID_INSPECTOR_CARD);

            return PartialView("_Details", o_Gend_Inspector_Card);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult CancelInspectorCard(string XID_INSPECTOR_CARD = "")
        {
            if (string.IsNullOrEmpty(XID_INSPECTOR_CARD))
            {
                return HttpNotFound();
            }

            var o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD_LN().prd_Get_Inspector_Card(XID_INSPECTOR_CARD);

            var v_Cancel_Inspector_Card = new V_CANCEL_INSPECTOR_CARD
            {
                XID_INSPECTOR_CARD = o_Gend_Inspector_Card.XID_INSPECTOR_CARD,
                COD_INSPECTOR_CARD = o_Gend_Inspector_Card.COD_INSPECTOR_CARD,
                NOMBRE_COMPLETO = o_Gend_Inspector_Card.NOMBRE_COMPLETO
            };

            return PartialView("_CancelInspectorCard", v_Cancel_Inspector_Card);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxCancelInspectorCard(V_CANCEL_INSPECTOR_CARD v_Cancel_Inspector_Card)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                    o_Gend_Inspector_Card.XID_INSPECTOR_CARD = v_Cancel_Inspector_Card.XID_INSPECTOR_CARD;
                    o_Gend_Inspector_Card.COMENTARIO = v_Cancel_Inspector_Card.COMENTARIO;
                    o_Gend_Inspector_Card.FEC_ACT = Variables.FechaHoy;
                    o_Gend_Inspector_Card.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_INSPECTOR_CARD_LN().prd_Cancel_Inspector_Card(o_Gend_Inspector_Card);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"]);

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult DevolucionInspectorCard(string XID_INSPECTOR_CARD = "")
        {
            if (string.IsNullOrEmpty(XID_INSPECTOR_CARD))
            {
                return HttpNotFound();
            }

            var o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD_LN().prd_Get_Inspector_Card(XID_INSPECTOR_CARD);

            var v_Devolucion_Inspector_Card = new V_DEVOLUCION_INSPECTOR_CARD
            {
                XID_INSPECTOR_CARD = o_Gend_Inspector_Card.XID_INSPECTOR_CARD,
                COD_INSPECTOR_CARD = o_Gend_Inspector_Card.COD_INSPECTOR_CARD,
                NOMBRE_COMPLETO = o_Gend_Inspector_Card.NOMBRE_COMPLETO
            };

            return PartialView("_DevolucionInspectorCard", v_Devolucion_Inspector_Card);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDevolucionInspectorCard(V_DEVOLUCION_INSPECTOR_CARD v_Devolucion_Inspector_Card)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var filename = string.Empty;

                    if (!Utiles.SaveImageFromBase64(v_Devolucion_Inspector_Card.XURL_FIRMA_DEVOLUCION, "CarpetaFirmasPersonalAeronautico", out filename))
                    {
                        lista.Add("*", "Se ha producido un error al guardar la firma.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                    o_Gend_Inspector_Card.XID_INSPECTOR_CARD = v_Devolucion_Inspector_Card.XID_INSPECTOR_CARD;
                    o_Gend_Inspector_Card.URL_FIRMA_DEVOLUCION = filename;
                    o_Gend_Inspector_Card.FEC_ACT = Variables.FechaHoy;
                    o_Gend_Inspector_Card.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_INSPECTOR_CARD_LN().prd_Devolucion_Inspector_Card(o_Gend_Inspector_Card);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"]);

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult ExportToExcel(T_GEND_INSPECTOR_CARD p_Gend_Inspector_Card)
        {
            ListtoDataTableConverter converter = new ListtoDataTableConverter();
            
            using (var workbook = new XLWorkbook())
            {
                DataTable dt = converter.ToDataTable(new T_GEND_INSPECTOR_CARD_LN().prd_Export_Inspector_Card(p_Gend_Inspector_Card));

                workbook.Worksheets.Add(dt, "F-DGAC-CPO-062");

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Flush();
                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                    return File(stream.ToArray(), GetMimeType("xlsx"), "F-DGAC-CPO-062_" + DateTime.Now.ToString("yyyyMMddTHHmmss") + ".xlsx");
                }
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult RptCargoInspectorCard(string XID_INSPECTOR_CARD)
        {
            if (string.IsNullOrEmpty(XID_INSPECTOR_CARD))
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/RptCargoInspectorCard.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECTOR_CARD", Str_Value = CShrapEncryption.DecryptString(XID_INSPECTOR_CARD, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView("_RptCargoInspectorCard", beReporte);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult RecoverInspectorCard(string XID_INSPECTOR_CARD = "")
        {
            if (string.IsNullOrEmpty(XID_INSPECTOR_CARD))
            {
                return HttpNotFound();
            }

            var o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD_LN().prd_Get_Inspector_Card(XID_INSPECTOR_CARD);

            var v_Recover_Inspector_Card = new V_RECOVER_INSPECTOR_CARD
            {
                XID_INSPECTOR_DGAC = o_Gend_Inspector_Card.XID_INSPECTOR_DGAC,
                XID_INSPECTOR_CARD = o_Gend_Inspector_Card.XID_INSPECTOR_CARD,
                COD_INSPECTOR_CARD = o_Gend_Inspector_Card.COD_INSPECTOR_CARD,
                NOMBRE_COMPLETO = o_Gend_Inspector_Card.NOMBRE_COMPLETO,
                COMENTARIO = o_Gend_Inspector_Card.COMENTARIO
            };

            return PartialView("_RecoverInspectorCard", v_Recover_Inspector_Card);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxRecoverInspectorCard(V_RECOVER_INSPECTOR_CARD v_Recover_Inspector_Card)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD();
                    o_Gend_Inspector_Card.XID_INSPECTOR_CARD = v_Recover_Inspector_Card.XID_INSPECTOR_CARD;
                    o_Gend_Inspector_Card.XID_INSPECTOR_DGAC = v_Recover_Inspector_Card.XID_INSPECTOR_DGAC;
                    o_Gend_Inspector_Card.COMENTARIO = v_Recover_Inspector_Card.COMENTARIO;
                    o_Gend_Inspector_Card.FEC_ACT = Variables.FechaHoy;
                    o_Gend_Inspector_Card.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_INSPECTOR_CARD_LN().prd_Recover_Inspector_Card(o_Gend_Inspector_Card);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"]);

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}
