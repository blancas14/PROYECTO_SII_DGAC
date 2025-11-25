using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.Log;
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class InspectorDGACController : baseController
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(InspectorDGACController));

        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchInspectorDGAC(T_GENM_INSPECTOR_DGAC p_Genm_Inspector_DGAC, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Inspector_DGAC = new T_GENM_INSPECTOR_DGAC_LN().prd_Search_Inspector_DGAC(p_Genm_Inspector_DGAC, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Inspector_DGAC);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_INSPECTOR_DGAC = "")
        {
            T_GENM_INSPECTOR_DGAC o_Gend_Inspector_DGAC = null;

            if (string.IsNullOrEmpty(XID_INSPECTOR_DGAC))
            {
                return HttpNotFound();
            }

            o_Gend_Inspector_DGAC = new T_GENM_INSPECTOR_DGAC_LN().prd_Get_Inspector_DGAC(XID_INSPECTOR_DGAC);

            return PartialView("_Details", o_Gend_Inspector_DGAC);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult InspectorDGAC(string XID_INSPECTOR_DGAC = "")
        {
            T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC = null;

            if (string.IsNullOrEmpty(XID_INSPECTOR_DGAC))
            {
                o_Genm_Inspector_DGAC = new T_GENM_INSPECTOR_DGAC();

                ViewBag.SelCoordinacionTecnica = new List<T_GENM_COORDINACION_TECNICA>();
            }
            else
            {
                o_Genm_Inspector_DGAC = new T_GENM_INSPECTOR_DGAC_LN().prd_Get_Inspector_DGAC(XID_INSPECTOR_DGAC);

                ViewBag.SelCoordinacionTecnica = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(Convert.ToInt32(CShrapEncryption.DecryptString(o_Genm_Inspector_DGAC.XID_DIRECCION_MTC, VariablesWeb.AuthKey)));
            }

            ViewBag.SelDireccionMtc = new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();
            
            return PartialView("_InspectorDGAC", o_Genm_Inspector_DGAC);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectPersonaNatural(string NOMBRE_COMPLETO = "")
        {
            var l_Genm_Persona_Natural = new List<T_GENM_PERSONA_NATURAL>();

            if (!string.IsNullOrEmpty(NOMBRE_COMPLETO))
            {
                l_Genm_Persona_Natural = new T_GENM_TRABAJADOR_LN().prd_get_personas(NOMBRE_COMPLETO);
            }

            return JsonData(l_Genm_Persona_Natural);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectCoordinacionTecnica(string XID_DIRECCION_MTC = "")
        {
            var l_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

            if (!string.IsNullOrEmpty(XID_DIRECCION_MTC))
            {
                l_Genm_Coordinacion_Tecnica = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(Convert.ToInt32(CShrapEncryption.DecryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey)));
            }

            return JsonData(l_Genm_Coordinacion_Tecnica);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveInspectorDGAC(T_GENM_INSPECTOR_DGAC o_Genm_Inspector_DGAC)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Genm_Inspector_DGAC.XID_INSPECTOR_DGAC))
                    {
                        o_Genm_Inspector_DGAC.FEC_REG = Variables.FechaHoy;
                        o_Genm_Inspector_DGAC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_INSPECTOR_DGAC_LN().prd_Insert_Inspector_DGAC(o_Genm_Inspector_DGAC);
                    }
                    else
                    {
                        o_Genm_Inspector_DGAC.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Inspector_DGAC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_INSPECTOR_DGAC_LN().prd_Update_Inspector_DGAC(o_Genm_Inspector_DGAC);
                    }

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
        public ActionResult EmitInspectorCard(string XID_INSPECTOR_DGAC = "")
        {
            if (string.IsNullOrEmpty(XID_INSPECTOR_DGAC))
            {
                return HttpNotFound();
            }

            var o_Gend_Inspector_DGAC = new T_GENM_INSPECTOR_DGAC_LN().prd_Get_Inspector_DGAC(XID_INSPECTOR_DGAC);
            var o_Genm_Firma_DG = new T_GENM_INSPECTOR_DGAC_LN().prd_Get_Firma_DG();
            var o_Genm_Firma_CPO = new T_GENM_INSPECTOR_DGAC_LN().prd_Get_Firma_CPO();

            var o_Gend_Inspector_Card = new T_GEND_INSPECTOR_CARD()
            {
                XID_INSPECTOR_DGAC = XID_INSPECTOR_DGAC,
                APELLIDO_PATERNO = o_Gend_Inspector_DGAC.APELLIDO_PATERNO,
                APELLIDO_MATERNO = o_Gend_Inspector_DGAC.APELLIDO_MATERNO,
                NOMBRES = o_Gend_Inspector_DGAC.NOMBRES,
                NOMBRE_COMPLETO = o_Gend_Inspector_DGAC.NOMBRE_COMPLETO,
                TIPO_DOCUMENTO = o_Gend_Inspector_DGAC.DESC_TIPO_DOCUMENTO,
                NUMERO_DOCUMENTO = o_Gend_Inspector_DGAC.NUMERO_DOCUMENTO,
                COORDINACION_TECNICA = o_Gend_Inspector_DGAC.DESC_COORDINACION_TECNICA,
                DIRECCION_MTC = o_Gend_Inspector_DGAC.DESC_DIRECCION_MTC,
                NUMERO_RESOLUCION = o_Gend_Inspector_DGAC.NUMERO_RESOLUCION,
                DIRECTOR = o_Genm_Firma_DG.PERSONA_NATURAL,
                CARGO_DIRECTOR = o_Genm_Firma_DG.CARGO,
                DNI_DIRECTOR = o_Genm_Firma_DG.NUMERO_DOCUMENTO,
                URL_FIRMA_DIRECTOR = o_Genm_Firma_DG.URL_FIRMA,
                CPO = o_Genm_Firma_CPO.PERSONA_NATURAL,
                CARGO_CPO = o_Genm_Firma_CPO.CARGO,
                DNI_CPO = o_Genm_Firma_DG.NUMERO_DOCUMENTO,
                URL_FIRMA_CPO = o_Genm_Firma_CPO.URL_FIRMA,
                URL_FOTOGRAFIA = o_Gend_Inspector_DGAC.URL_FOTOGRAFIA
            };

            ViewBag.SelTramiteInspectorCard = new T_MAE_TRAMITE_INSPECTOR_CARD_LN().prd_Select_Tramite_Inspector_Card();

            return PartialView("_EmitInspectorCard", o_Gend_Inspector_Card);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxEmitInspectorCard(T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var fileNameFotografia = string.Empty;

                    if (!Utiles.SaveFileBase(o_Gend_Inspector_Card.XURL_FOTOGRAFIA, "CarpetaFotosPersonalAeronautico", out fileNameFotografia))
                    {
                        lista.Add("*", "Se ha producido un error al subir los archivos.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    o_Gend_Inspector_Card.COD_INSPECTOR_CARD = new T_GENM_INSPECTOR_DGAC_LN().prd_Get_Cod_Inspector_Card();

                    var fileNameImageQR = string.Empty;

                    var encryptText = Url.Action(
                        "ConsultaCarnet",
                        "InspectorDGAC",
                        new { XCOD_INSPECTOR_CARD = CShrapEncryption.EncryptString(Convert.ToString(o_Gend_Inspector_Card.COD_INSPECTOR_CARD), ConfigurationManager.AppSettings["EncryptedText"]) },
                        Request.Url.Scheme
                        );

                    if (!Utiles.SaveImageQR(encryptText, "CarpetaFotosPersonalAeronautico", out fileNameImageQR)) 
                    {
                        lista.Add("*", "Se ha producido un error al subir los archivos.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    o_Gend_Inspector_Card.URL_FOTOGRAFIA = fileNameFotografia.OrDefault(o_Gend_Inspector_Card.URL_FOTOGRAFIA);
                    o_Gend_Inspector_Card.URL_IMAGEN_QR = fileNameImageQR;
                    o_Gend_Inspector_Card.FEC_REG = Variables.FechaHoy;
                    o_Gend_Inspector_Card.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_INSPECTOR_DGAC_LN().prd_Insert_Inspector_Card(o_Gend_Inspector_Card);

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

        //[HttpPost]
        //[AjaxOnly]
        //public ActionResult RptCargoInspectorDGAC(V_RPT_CARGO_INSPECTOR_DGAC v_Rpt_Cargo_Inspector_DGAC)
        //{
        //    BEReporte beReporte = new BEReporte();

        //    beReporte.NOMBRE_REPORTE = v_Rpt_Cargo_Inspector_DGAC.TIPO_CARGO_INSPECTOR_DGAC == (int)EnumTipoCargoInspectorDGAC.Entrega
        //        ? "Licencias/RptCargoEntregaInspectorDGAC.rdl"
        //        : "Licencias/RptCargoDevolucionInspectorDGAC.rdl";
        //    beReporte.RUTA_REPORTE = "";

        //    List<BEParameter> lBeParameter = new List<BEParameter>();
        //    lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECTOR_DGAC", Str_Value = CShrapEncryption.DecryptString(v_Rpt_Cargo_Inspector_DGAC.XID_INSPECTOR_DGAC, VariablesWeb.AuthKey) });

        //    beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

        //    return Json(new { Rpta = true, Message = beReporte.REPORT_VIEW }, JsonRequestBehavior.AllowGet);
        //}

        [HttpGet]
        [AllowAnonymous]
        public ActionResult ConsultaCarnet(string XCOD_INSPECTOR_CARD = "")
        {
            T_GEND_INSPECTOR_CARD o_Gend_Inspector_Card = null;

            try
            {
                if (!string.IsNullOrEmpty(XCOD_INSPECTOR_CARD))
                {
                    o_Gend_Inspector_Card = new T_GENM_INSPECTOR_DGAC_LN().prd_Get_Inspector_Card_X_Codigo(XCOD_INSPECTOR_CARD);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
            }

            return View(o_Gend_Inspector_Card);
        }
    }
}
