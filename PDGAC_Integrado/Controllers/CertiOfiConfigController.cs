using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class CertiOfiConfigController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchConfiguracionCertiOfi(int NumPag = 0, int CantRegxPag = 10)
        {
            var lAuxConfiguracionCertiOfi = new T_AUX_CONFIGURACION_CERTI_OFI_LN().prd_search_configuracion_certi_ofi(NumPag, CantRegxPag);

            return JsonDataKendoGrid(lAuxConfiguracionCertiOfi);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ConfigCertiOfi(string XID_CONFIGURACION_CERTI_OFI)
        {
            if (String.IsNullOrEmpty(XID_CONFIGURACION_CERTI_OFI))
            {
                return HttpNotFound();
            }

            var oAuxConfiguracionCertiOfi = new T_AUX_CONFIGURACION_CERTI_OFI_LN().prd_get_configuracion_certi_ofi(XID_CONFIGURACION_CERTI_OFI);

            return PartialView("_ConfigCertiOfi", oAuxConfiguracionCertiOfi);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveConfiguracionCertiOfi(T_AUX_CONFIGURACION_CERTI_OFI oAuxConfiguracionCertiOfi)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_AUX_CONFIGURACION_CERTI_OFI>(oAuxConfiguracionCertiOfi);

                if (valido)
                {
                    if (!string.IsNullOrEmpty(oAuxConfiguracionCertiOfi.XID_CONFIGURACION_CERTI_OFI))
                    {
                        if (oAuxConfiguracionCertiOfi.NOMBRE == "URL_FIRMA")
                        {
                            var urlFirmaCertiOfi = String.Empty;

                            if (!Utiles.SaveFileBase(oAuxConfiguracionCertiOfi.ADJUNTO_CONFIG_CERTI_OFI, "CarpetaCertificacionOficiales", out urlFirmaCertiOfi))
                            {
                                lista.Add("*", "Se ha producido un error al subir los archivos.");

                                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                            }
                            oAuxConfiguracionCertiOfi.DESCRIPCION = urlFirmaCertiOfi ?? oAuxConfiguracionCertiOfi.DESCRIPCION;
                        }
                        
                        oAuxConfiguracionCertiOfi.FEC_ACT = Variables.FechaHoy;
                        oAuxConfiguracionCertiOfi.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_AUX_CONFIGURACION_CERTI_OFI_LN().prd_update_configuracion_certi_ofi(oAuxConfiguracionCertiOfi);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = valido, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AllowAnonymous]
        public ActionResult DownloadFirmaCertiOfi()
        {
            var oAuxConfiguracionCertiOfi = new T_AUX_CONFIGURACION_CERTI_OFI_LN().prd_select_configuracion_certi_ofi().FirstOrDefault(m => m.NOMBRE == "URL_FIRMA");

            if (oAuxConfiguracionCertiOfi == null || String.IsNullOrEmpty(oAuxConfiguracionCertiOfi.DESCRIPCION))
            {
                return HttpNotFound();
            }

            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var dirName = ConfigurationManager.AppSettings["CarpetaCertificacionOficiales"];

            var contentType = GetMimeType(Path.GetExtension(oAuxConfiguracionCertiOfi.DESCRIPCION));
            var path = Path.Combine(@"\\" + serverName, dirName, oAuxConfiguracionCertiOfi.DESCRIPCION);

            return File(path, contentType);
        }
    }
}
