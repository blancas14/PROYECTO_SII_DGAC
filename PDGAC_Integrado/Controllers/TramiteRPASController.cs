using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web.Mvc;
using UtilesMVC;
using UtilFactoria;
using UtilFactoria.Log;

namespace PDGAC_Integrado.Controllers
{
    public class TramiteRPASController : Controller
    {
        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(TramiteRPASController));

        public ActionResult RegistroRPAS(string token)
        {
            try
            {
                if (String.IsNullOrEmpty(token)) 
                    return HttpNotFound();

                var o_Genm_Transaccion_Rpas = new T_GENM_TRANSACCION_RPAS_LN().prd_Select_Transaccion_Rpas(token);

                if (o_Genm_Transaccion_Rpas == null) 
                    return HttpNotFound();

                o_Genm_Transaccion_Rpas.URL_MPV = ConfigurationManager.AppSettings["UrlMPV"];

                ViewBag.SelPais = new T_GENM_TRANSACCION_RPAS_LN().prd_Select_Pais();
                ViewBag.SelTipoMotorRpas = new T_GENM_TRANSACCION_RPAS_LN().prd_Select_Tipo_Motor_Rpas();
                ViewBag.SelMarcaRpas = new T_GENM_TRANSACCION_RPAS_LN().prd_Select_Marca_Rpas();
                
                return View(o_Genm_Transaccion_Rpas);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);

                return HttpNotFound();
            }
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectModeloRpas(string XID_MARCA_RPAS)
        {
            var l_Mae_Modelo_Rpas = new List<T_MAE_MODELO_RPAS>();

            if (!String.IsNullOrEmpty(XID_MARCA_RPAS))
            {
                l_Mae_Modelo_Rpas = new T_GENM_TRANSACCION_RPAS_LN().prd_Select_Modelo_Rpas(XID_MARCA_RPAS);
            }

            return Json(l_Mae_Modelo_Rpas, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveTransaccionRPAS(T_GENM_TRANSACCION_RPAS o_Genm_Transaccion_Rpas)
        {
            var result = new Dictionary<string, object>();
            var resultCorreo = new Dictionary<string, object>();
            var errors = new List<string>();

            try
            {
                if (ModelState.IsValid)
                {
                    var urlFotoAeronave = "";
                    var urlManOperacion = "";
                    var urlFotoParacaidas = "";

                    if (!Utiles.SaveFileBase(o_Genm_Transaccion_Rpas.XURL_FOTO_AERONAVE, "CarpetaTramiteRPAS", out urlFotoAeronave))
                    {
                        errors.Add("Hubo un error al subir la foto del número de serie del RPAS.");

                        return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
                    }

                    if (o_Genm_Transaccion_Rpas.XID_MODELO_RPAS == null)
                    {
                        if (!Utiles.SaveFileBase(o_Genm_Transaccion_Rpas.XURL_MAN_OPERACION, "CarpetaTramiteRPAS", out urlManOperacion))
                        {
                            errors.Add("Hubo un error al subir el Manual de operación del RPAS.");

                            return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    if (o_Genm_Transaccion_Rpas.FLG_PARACAIDAS)
                    {
                        if (!Utiles.SaveFileBase(o_Genm_Transaccion_Rpas.XURL_FOTO_PARACAIDAS, "CarpetaTramiteRPAS", out urlFotoParacaidas))
                        {
                            errors.Add("Hubo un error al subir la foto del paracaídas del RPAS.");

                            return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
                        }
                    }

                    o_Genm_Transaccion_Rpas.URL_FOTO_AERONAVE = urlFotoAeronave;
                    o_Genm_Transaccion_Rpas.URL_MAN_OPERACION = urlManOperacion;
                    o_Genm_Transaccion_Rpas.URL_FOTO_PARACAIDAS = urlFotoParacaidas;

                    result = new T_GENM_TRANSACCION_RPAS_LN().prd_Update_Transaccion_Rpas(o_Genm_Transaccion_Rpas);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        errors.Add(result["message"].ToString());

                        return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"], CORREO = result["correo"] }, JsonRequestBehavior.AllowGet);
                }

                errors.AddRange(ModelState.Values.SelectMany(o => o.Errors).Select(o => o.ErrorMessage));

                return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);

                var message = ConfigurationManager.AppSettings["Environment"] == "dev" ? ex.Message : "Ocurrio un error al realizar el registro";

                errors.Add(message);

                return Json(new { Rpta = false, Errors = errors }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult ConsultaCertificadoRpas(string XNUMERO_REGISTRO = "")
        {
            try
            {
                if (String.IsNullOrEmpty(XNUMERO_REGISTRO))
                {
                    return HttpNotFound();
                }

                var o_Genm_Registro_Rpas = new T_GENM_REGISTRO_RPAS_LN().prd_Get_Registro_Rpas_Por_Numero(XNUMERO_REGISTRO);

                if (o_Genm_Registro_Rpas == null)
                {
                    return HttpNotFound();
                }

                BEReporte beReporte = new BEReporte();

                beReporte.NOMBRE_REPORTE = "Licencias/RptTarjetaRegistroRpas.rdl";

                List<BEParameter> lBeParameter = new List<BEParameter>();
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_REGISTRO_RPAS", Str_Value = CShrapEncryption.DecryptString(o_Genm_Registro_Rpas.XID_REGISTRO_RPAS, ConfigurationManager.AppSettings["EncryptedText"]) });
                lBeParameter.Add(new BEParameter() { str_Nombre = "IN_NUMERO_REGISTRO", Str_Value = CShrapEncryption.EncryptString(o_Genm_Registro_Rpas.NUMERO_REGISTRO, ConfigurationManager.AppSettings["EncryptedText"]) });

                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lBeParameter, beReporte.NOMBRE_REPORTE);

                return File(beReporte.REPORTE, "application/pdf", string.Format("RptTarjetaRegistroRpas{0}.pdf", o_Genm_Registro_Rpas.NUMERO_REGISTRO));
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);

                return HttpNotFound();
            }
        }
    }
}
