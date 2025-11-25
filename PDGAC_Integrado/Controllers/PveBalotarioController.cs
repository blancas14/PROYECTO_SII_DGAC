using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveBalotarioController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelEncabezadoPve = new T_MAE_ENCABEZADO_PVE_LN().prd_Select_Encabezado_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCategoriaEncabezado(T_GEND_CATEGORIA_ENCABEZADO p_Mae_Categoria_Encabezado , int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Categoria_Encabezado = new T_GEND_CATEGORIA_ENCABEZADO_LN().prd_Search_Categoria_Encabezado(p_Mae_Categoria_Encabezado, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Categoria_Encabezado);
        }

        [HttpGet]
        public ActionResult CategoriaEncabezado(string XID_CATEGORIA_ENCABEZADO = "")
        {
            T_GEND_CATEGORIA_ENCABEZADO o_Gend_Categoria_Encabezado = null;

            if (String.IsNullOrEmpty(XID_CATEGORIA_ENCABEZADO))
            {
                o_Gend_Categoria_Encabezado = new T_GEND_CATEGORIA_ENCABEZADO();
            }
            else
            {
                o_Gend_Categoria_Encabezado = new T_GEND_CATEGORIA_ENCABEZADO_LN().prd_Get_Categoria_Encabezado(XID_CATEGORIA_ENCABEZADO);
            }

            ViewBag.SelEncabezadoPve = new T_MAE_ENCABEZADO_PVE_LN().prd_Select_Encabezado_Pve();
            
            return PartialView("_CategoriaEncabezado", o_Gend_Categoria_Encabezado);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectCategoriaPve()
        {
            var l_Mae_Categoria_Pve = new T_GEND_CATEGORIA_ENCABEZADO_LN().prd_Select_Categoria_Encabezado_Disponible();

            return JsonData(l_Mae_Categoria_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCategoriaEncabezado(T_GEND_CATEGORIA_ENCABEZADO o_Mae_Categoria_Encabezado)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_GEND_CATEGORIA_ENCABEZADO>(o_Mae_Categoria_Encabezado);

                if (valido)
                {
                    var fileNameImagenFigura = String.Empty;

                    if (!Utiles.SaveFileBase(o_Mae_Categoria_Encabezado.XURL_IMAGEN_FIGURA, "CarpetaBalotario", out fileNameImagenFigura))
                    {
                        lista.Add("XIMAGEN_CATEGORIA_ENCABEZADO", "Se ha producido un error al subir el archivo.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    if (String.IsNullOrEmpty(o_Mae_Categoria_Encabezado.XID_CATEGORIA_ENCABEZADO))
                    {
                        o_Mae_Categoria_Encabezado.URL_IMAGEN_FIGURA = fileNameImagenFigura;
                        o_Mae_Categoria_Encabezado.FEC_REG = Variables.FechaHoy;
                        o_Mae_Categoria_Encabezado.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_CATEGORIA_ENCABEZADO_LN().prd_Insert_Categoria_Encabezado(o_Mae_Categoria_Encabezado);
                    }
                    else
                    {
                        if (o_Mae_Categoria_Encabezado.FLG_REMOVER_IMAGENES)
                        {
                            Utiles.DeleteFileBase(o_Mae_Categoria_Encabezado.URL_IMAGEN_FIGURA, "CarpetaBalotario");
                            o_Mae_Categoria_Encabezado.URL_IMAGEN_FIGURA = String.Empty;
                        }
                        else if (!String.IsNullOrEmpty(fileNameImagenFigura))
                        {
                            o_Mae_Categoria_Encabezado.URL_IMAGEN_FIGURA = fileNameImagenFigura;
                        }

                        o_Mae_Categoria_Encabezado.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Categoria_Encabezado.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_CATEGORIA_ENCABEZADO_LN().prd_Update_Categoria_Encabezado(o_Mae_Categoria_Encabezado);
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

        [UserSystem]
        public ActionResult DownloadImagenFigura(string XID_CATEGORIA_ENCABEZADO)
        {
            if (String.IsNullOrEmpty(XID_CATEGORIA_ENCABEZADO))
            {
                return HttpNotFound();
            }

            var o_Gend_Categoria_Encabezado = new T_GEND_CATEGORIA_ENCABEZADO_LN().prd_Get_Categoria_Encabezado(XID_CATEGORIA_ENCABEZADO);

            if (o_Gend_Categoria_Encabezado == null)
            {
                return HttpNotFound();
            }

            var serverName = ConfigurationManager.AppSettings["ServidorArchivos"];
            var dirName = ConfigurationManager.AppSettings["CarpetaBalotario"];

            var path = Path.Combine(@"\\" + serverName, dirName, o_Gend_Categoria_Encabezado.URL_IMAGEN_FIGURA);

            if (!System.IO.File.Exists(path))
            {
                return HttpNotFound();
            }

            o_Gend_Categoria_Encabezado.COD_CATEGORIA += Path.GetExtension(o_Gend_Categoria_Encabezado.URL_IMAGEN_FIGURA);

            return File(path, "application/pdf", o_Gend_Categoria_Encabezado.COD_CATEGORIA);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDeleteCategoriaEncabezado(T_GEND_CATEGORIA_ENCABEZADO o_Mae_Categoria_Encabezado)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (!string.IsNullOrEmpty(o_Mae_Categoria_Encabezado.XID_CATEGORIA_ENCABEZADO))
                {
                    o_Mae_Categoria_Encabezado.FEC_ACT = Variables.FechaHoy;
                    o_Mae_Categoria_Encabezado.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_CATEGORIA_ENCABEZADO_LN().prd_Delete_Categoria_Encabezado(o_Mae_Categoria_Encabezado);
                }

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
    }
}
