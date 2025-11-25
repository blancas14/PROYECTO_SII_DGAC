using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class FirmaLicController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public JsonResult ListarFirmaLic()
        {
            List<T_GENM_FIRMA_LIC> lista_T_Genm_Firma_Lic = new T_GENM_FIRMA_LIC_LN().prd_select_firma_lic();

            return Json(lista_T_Genm_Firma_Lic, JsonRequestBehavior.AllowGet);
        }

        public ActionResult FirmaLic(int Id_Firma_Lic = 0)
        {
            T_GENM_FIRMA_LIC o_T_GENM_FIRMA_LIC = null;

            if (Id_Firma_Lic == 0)
            {
                o_T_GENM_FIRMA_LIC = new T_GENM_FIRMA_LIC();
            }
            else
            {
                o_T_GENM_FIRMA_LIC = new T_GENM_FIRMA_LIC_LN().prd_det_firma_lic(Id_Firma_Lic);

            }

            ViewBag.listaCargo = new T_GENM_CARGO_LN().prd_select_cargo();
            ViewBag.listaPersonaNatural = new T_GENM_FIRMA_LIC_LN().prd_select_persona_natural();

            return PartialView("_EditarFirmaLic", o_T_GENM_FIRMA_LIC);
        }

        [HttpPost]
        public JsonResult SaveFirmaLic(T_GENM_FIRMA_LIC objFirmaLic, HttpPostedFileBase firma)
        {
            var valido = TryUpdateModel<T_GENM_FIRMA_LIC>(objFirmaLic);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    objFirmaLic.FEC_REG = DateTime.Now;
                    objFirmaLic.FEC_ACT = DateTime.Now;

                    if (objFirmaLic.ID_FIRMA_LIC == 0)
                    {
                        objFirmaLic.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objFirmaLic.URL_FIRMA = SubirImagenFirma(firma, "");

                        result = new T_GENM_FIRMA_LIC_LN().prd_inserta_firma_lic(objFirmaLic);
                    }
                    else
                    {
                        objFirmaLic.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objFirmaLic.URL_FIRMA = SubirImagenFirma(firma, objFirmaLic.URL_FIRMA);

                        result = new T_GENM_FIRMA_LIC_LN().prd_actualiza_firma_lic(objFirmaLic);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        private string SubirImagenFirma(HttpPostedFileBase firma, string url_firma)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_firma_Lic = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmaLic"];

                string Ruta_Firma_Lic = @"\\" + server + @"\" + carpeta_firma_Lic;

                if (!System.IO.Directory.Exists(Ruta_Firma_Lic))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Firma_Lic);
                }

                if (firma != null && firma.ContentLength > 0)
                {
                    if (string.IsNullOrEmpty(url_firma))
                    {
                        url_firma = string.Format("{0}{1}", Guid.NewGuid(), System.IO.Path.GetExtension(firma.FileName));
                    }

                    var fileFirma = System.IO.Path.Combine(Ruta_Firma_Lic, url_firma);

                    if (System.IO.File.Exists(fileFirma))
                    {
                        System.IO.File.Delete(fileFirma);
                    }

                    firma.SaveAs(fileFirma);
                }

                return url_firma;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message + " {No se pudo guardar el archivo.}");
            }
        }

        public ActionResult DescargarImagenFirma(string Url_Firma)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_firma_Lic = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFirmaLic"];

            string Ruta_Firma_Lic = @"\\" + server + @"\" + carpeta_firma_Lic;

            string fileFirma = System.IO.Path.Combine(Ruta_Firma_Lic, Url_Firma);

            if (fileFirma != null && !fileFirma.StartsWith(Ruta_Firma_Lic))
            {
                throw new HttpException(403, "Acceso Denegado");
            }

            if (fileFirma == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            return File(fileFirma, "image/jpeg");
        }
    }
}
