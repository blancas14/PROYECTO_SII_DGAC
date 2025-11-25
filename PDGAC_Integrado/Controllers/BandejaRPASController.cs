using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class BandejaRPASController : baseController
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(BandejaRPASController));

        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelTipoPersona = new T_MAE_TIPO_PERSONA_LN().prd_Select_Tipo_Persona();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchRegistroRpas(T_GENM_REGISTRO_RPAS p_Genm_Registro_Rpas, int NumPag = 0, int CantRegxPag = 10)
        {
           var l_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS_LN().prd_Search_Registro_Rpas(p_Genm_Registro_Rpas, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Registro_Rpas);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_REGISTRO_RPAS = "")
        {
            if (String.IsNullOrEmpty(XID_REGISTRO_RPAS))
            {
                return HttpNotFound();
            }

            var o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS_LN().prd_Get_Registro_Rpas(XID_REGISTRO_RPAS);

            return PartialView("_Details", o_Genm_Registro_Rpas);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSendRegistroRpas(T_GENM_REGISTRO_RPAS o_Genm_Registro_Rpas)
        {
            var result = new Dictionary<string, object>();
            var resultCorreo = new Dictionary<string, object>();
            var errors = new List<string>();

            try
            {
                result = new T_GENM_REGISTRO_RPAS_LN().prd_Send_Registro_Rpas(o_Genm_Registro_Rpas);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    errors.Add(result["message"].ToString());

                    return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
                }

                #region REPORTE
                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "Licencias/RptTarjetaRegistroRpas.rdl";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_REGISTRO_RPAS", Str_Value = CShrapEncryption.DecryptString(o_Genm_Registro_Rpas.XID_REGISTRO_RPAS, VariablesWeb.AuthKey) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_NUMERO_REGISTRO", Str_Value = CShrapEncryption.EncryptString(o_Genm_Registro_Rpas.NUMERO_REGISTRO, ConfigurationManager.AppSettings["EncryptedText"]) });

                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);
                #endregion

                #region CORREO
                StringBuilder MailBody = new StringBuilder();

                MailBody.Append("<p>Estimado, buen día,</p>");
                MailBody.Append("<p>Dirijo el presente correo a fin de hacer llegar el documento de \"Registro de RPAS: Nº " + o_Genm_Registro_Rpas.NUMERO_REGISTRO + "\", la cual contiene la siguiente información técnica del equipo registrado en nuestra base de datos, que se adjunta.</p>");
                MailBody.Append("El presente registro ha sido otorgado en base a la Norma Técnica Complementaria NTC: 001-2015 “Requisitos para las Operaciones de Sistemas de Aeronaves Pilotadas a Distancia”, debiendo su representada cumplir con lo establecido en el “punto 8 literal c” de la referida NTC, para realizar operaciones (usos) diferentes a la práctica Aero deportiva o recreativa.");

                CCorreo mail = new CCorreo();
                mail.EnviarArchivoAdjunto(o_Genm_Registro_Rpas.CORREO, "", "CERTIFICADO DE REGISTRO DE RPAS", MailBody, "CERTIFICADO DE REGISTRO DE RPAS.pdf", "", "", beReporte.REPORTE);
                #endregion

                o_Genm_Registro_Rpas.FEC_ACT = Variables.FechaHoy;
                o_Genm_Registro_Rpas.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);

                var message = ConfigurationManager.AppSettings["Environment"] == "dev" ? ex.Message : "Ocurrio un error al realizar el registro";

                errors.Add(message);

                return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDisableRegistroRpas(string XID_REGISTRO_RPAS = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS();
                o_Genm_Registro_Rpas.XID_REGISTRO_RPAS = XID_REGISTRO_RPAS;
                o_Genm_Registro_Rpas.FEC_ACT = Variables.FechaHoy;
                o_Genm_Registro_Rpas.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_REGISTRO_RPAS_LN().prd_Disable_Registro_Rpas(o_Genm_Registro_Rpas);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public ActionResult DownloadCertificadoRpas(string XID_REGISTRO_RPAS = "")
        {
            if (String.IsNullOrEmpty(XID_REGISTRO_RPAS))
            {
                return HttpNotFound();
            }

            var o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS_LN().prd_Get_Registro_Rpas(XID_REGISTRO_RPAS);

            if (o_Genm_Registro_Rpas == null)
            {
                return HttpNotFound();
            }

            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/RptTarjetaRegistroRpas.rdl";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_REGISTRO_RPAS", Str_Value = CShrapEncryption.DecryptString(o_Genm_Registro_Rpas.XID_REGISTRO_RPAS, VariablesWeb.AuthKey) });
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_NUMERO_REGISTRO", Str_Value = CShrapEncryption.EncryptString(o_Genm_Registro_Rpas.NUMERO_REGISTRO, ConfigurationManager.AppSettings["EncryptedText"]) });

            beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

            return File(beReporte.REPORTE, "application/pdf", string.Format("RptTarjetaRegistroRpas{0}.pdf", o_Genm_Registro_Rpas.NUMERO_REGISTRO));
        }
    }
}
