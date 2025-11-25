using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class MenuV2Controller : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchMenu(T_GENM_MENU p_Genm_Menu)
        {
            var l_Genm_Menu = new ListtoTreeConverter().ToTree(new T_GENM_MENU_V2_LN().prd_Search_Menu(p_Genm_Menu).Cast<BETreeView>().ToList(), null);

            return JsonData(l_Genm_Menu);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Menu(string XID_MENU = "", string XID_MENU_ORIGEN = "")
        {
            T_GENM_MENU o_Genm_Menu = null;
            
            if (String.IsNullOrEmpty(XID_MENU))
            {
                o_Genm_Menu = new T_GENM_MENU() { XID_MENU_ORIGEN  = XID_MENU_ORIGEN };
            }
            else
            {
                o_Genm_Menu = new T_GENM_MENU_V2_LN().prd_Get_Menu(XID_MENU);
            }

            if (!String.IsNullOrEmpty(o_Genm_Menu.XID_MENU_ORIGEN))
            {
                ViewBag.ObjMenuOrigen = new T_GENM_MENU_V2_LN().prd_Get_Menu(o_Genm_Menu.XID_MENU_ORIGEN);
            }

            return PartialView("_Menu", o_Genm_Menu);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveMenu(T_GENM_MENU o_Genm_Menu)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (String.IsNullOrEmpty(o_Genm_Menu.XID_MENU))
                    {
                        o_Genm_Menu.FEC_REG = Variables.FechaHoy;
                        o_Genm_Menu.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_MENU_V2_LN().prd_Insert_Menu(o_Genm_Menu);
                    }
                    else
                    {
                        o_Genm_Menu.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Menu.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_MENU_V2_LN().prd_Update_Menu(o_Genm_Menu);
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


        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxMoveMenu(T_GENM_MENU o_Genm_Menu)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Genm_Menu.FEC_REG = Variables.FechaHoy;
                o_Genm_Menu.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_MENU_V2_LN().prd_Move_Menu(o_Genm_Menu);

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

