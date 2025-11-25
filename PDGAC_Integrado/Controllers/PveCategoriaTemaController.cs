using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveCategoriaTemaController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelCategoriaPve = new T_MAE_CATEGORIA_PVE_LN().prd_Select_Categoria_Pve();
            ViewBag.SelTemaPve = new T_MAE_TEMA_PVE_LN().prd_Select_Tema_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCategoriaTema(T_GEND_CATEGORIA_TEMA p_Gend_Categoria_Tema, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Gend_Categoria_Tema = new T_GEND_CATEGORIA_TEMA_LN().prd_Search_Categoria_Tema(p_Gend_Categoria_Tema, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Gend_Categoria_Tema);
        }

        [HttpGet]
        public ActionResult CategoriaTema(string XID_CATEGORIA_TEMA = "")
        {
            T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema = null;

            if (String.IsNullOrEmpty(XID_CATEGORIA_TEMA))
            {
                o_Gend_Categoria_Tema = new T_GEND_CATEGORIA_TEMA();
            }
            else
            {
                o_Gend_Categoria_Tema = new T_GEND_CATEGORIA_TEMA_LN().prd_Get_Categoria_Tema(XID_CATEGORIA_TEMA);
            }

            ViewBag.SelCategoriaPve = new T_MAE_CATEGORIA_PVE_LN().prd_Select_Categoria_Pve();

            return PartialView("_CategoriaTema", o_Gend_Categoria_Tema);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGetTemaPve(string XID_CATEGORIA_PVE)
        {
            var l_Genm_Tema_Pve = new T_GEND_CATEGORIA_TEMA_LN().prd_Select_Categoria_Tema_Disponible(XID_CATEGORIA_PVE);

            return Json(new { Rpta = true, Data = l_Genm_Tema_Pve }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCategoriaTema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_GEND_CATEGORIA_TEMA>(o_Gend_Categoria_Tema);

                if (valido)
                {
                    if (String.IsNullOrEmpty(o_Gend_Categoria_Tema.XID_CATEGORIA_TEMA))
                    {
                        o_Gend_Categoria_Tema.FEC_REG = Variables.FechaHoy;
                        o_Gend_Categoria_Tema.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_CATEGORIA_TEMA_LN().prd_Insert_Categoria_Tema(o_Gend_Categoria_Tema);
                    }
                    else
                    {
                        o_Gend_Categoria_Tema.FEC_ACT = Variables.FechaHoy;
                        o_Gend_Categoria_Tema.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_CATEGORIA_TEMA_LN().prd_Update_Categoria_Tema(o_Gend_Categoria_Tema);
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

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDeleteCategoriaTema(T_GEND_CATEGORIA_TEMA o_Gend_Categoria_Tema)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (!string.IsNullOrEmpty(o_Gend_Categoria_Tema.XID_CATEGORIA_TEMA))
                {
                    o_Gend_Categoria_Tema.FEC_ACT = Variables.FechaHoy;
                    o_Gend_Categoria_Tema.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_CATEGORIA_TEMA_LN().prd_Delete_Categoria_Tema(o_Gend_Categoria_Tema);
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
