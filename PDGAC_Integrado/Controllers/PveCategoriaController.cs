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
    public class PveCategoriaController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchCategoriaPve(T_MAE_CATEGORIA_PVE p_Mae_Categoria_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Categoria_Pve = new T_MAE_CATEGORIA_PVE_LN().prd_Search_Categoria_Pve(p_Mae_Categoria_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Categoria_Pve);
        }

        [HttpGet]
        public ActionResult CategoriaPve(string XID_CATEGORIA_PVE = "")
        {
            T_MAE_CATEGORIA_PVE o_Mae_Categoria_Pve = null;

            if (String.IsNullOrEmpty(XID_CATEGORIA_PVE))
            {
                o_Mae_Categoria_Pve = new T_MAE_CATEGORIA_PVE();
            }
            else
            {
                o_Mae_Categoria_Pve = new T_MAE_CATEGORIA_PVE_LN().prd_Get_Categoria_Pve(XID_CATEGORIA_PVE);
            }

            return PartialView("_CategoriaPve", o_Mae_Categoria_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveCategoriaPve(T_MAE_CATEGORIA_PVE o_Mae_Categoria_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                var valido = TryUpdateModel<T_MAE_CATEGORIA_PVE>(o_Mae_Categoria_Pve);

                if (valido)
                {
                    if (String.IsNullOrEmpty(o_Mae_Categoria_Pve.XID_CATEGORIA_PVE))
                    {
                        o_Mae_Categoria_Pve.FEC_REG = Variables.FechaHoy;
                        o_Mae_Categoria_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_CATEGORIA_PVE_LN().prd_Insert_Categoria_Pve(o_Mae_Categoria_Pve);
                    }
                    else
                    {
                        o_Mae_Categoria_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Categoria_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_CATEGORIA_PVE_LN().prd_Update_Categoria_Pve(o_Mae_Categoria_Pve);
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
    }
}
