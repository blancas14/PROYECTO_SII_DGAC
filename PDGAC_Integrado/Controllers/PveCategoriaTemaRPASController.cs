using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PveCategoriaTemaRPASController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelCategoriaRPASPve = new T_MAE_CATEGORIA_RPAS_PVE_LN().prd_Select_Categoria_RPAS_Pve();
            ViewBag.SelTemaRPASPve = new T_MAE_TEMA_RPAS_PVE_LN().prd_Select_Tema_RPAS_Pve();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCategoriaTemaRPAS(T_GEND_CATEGORIA_TEMA_RPAS p_Gend_Categoria_Tema_RPAS, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Gend_Categoria_Tema_RPAS = new T_GEND_CATEGORIA_TEMA_RPAS_LN().prd_Search_Categoria_Tema_RPAS(p_Gend_Categoria_Tema_RPAS, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Gend_Categoria_Tema_RPAS);
        }

        [HttpGet]
        public ActionResult CategoriaTemaRPAS(string XID_CATEGORIA_TEMA_RPAS = "")
        {
            T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS = null;

            if (string.IsNullOrEmpty(XID_CATEGORIA_TEMA_RPAS))
            {
                o_Gend_Categoria_Tema_RPAS = new T_GEND_CATEGORIA_TEMA_RPAS();
            }
            else
            {
                o_Gend_Categoria_Tema_RPAS = new T_GEND_CATEGORIA_TEMA_RPAS_LN().prd_Get_Categoria_Tema_RPAS(XID_CATEGORIA_TEMA_RPAS);
                
            }

            ViewBag.SelCategoriaRPASPve = new T_MAE_CATEGORIA_RPAS_PVE_LN().prd_Select_Categoria_RPAS_Pve();
            ViewBag.SelTemaRPASPve = new T_MAE_TEMA_RPAS_PVE_LN().prd_Select_Tema_RPAS_Pve();

            return PartialView("_CategoriaTemaRPAS", o_Gend_Categoria_Tema_RPAS);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCategoriaTemaRPAS(T_GEND_CATEGORIA_TEMA_RPAS o_Gend_Categoria_Tema_RPAS)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Gend_Categoria_Tema_RPAS.XID_CATEGORIA_TEMA_RPAS))
                    {
                        o_Gend_Categoria_Tema_RPAS.FEC_REG = Variables.FechaHoy;
                        o_Gend_Categoria_Tema_RPAS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_CATEGORIA_TEMA_RPAS_LN().prd_Insert_Categoria_Tema_RPAS(o_Gend_Categoria_Tema_RPAS);
                    }
                    else
                    {
                        o_Gend_Categoria_Tema_RPAS.FEC_ACT = Variables.FechaHoy;
                        o_Gend_Categoria_Tema_RPAS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_CATEGORIA_TEMA_RPAS_LN().prd_Update_Categoria_Tema_RPAS(o_Gend_Categoria_Tema_RPAS);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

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
