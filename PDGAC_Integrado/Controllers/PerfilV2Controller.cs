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
    [UserSystem]
    public class PerfilV2Controller : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchPerfil(T_GENM_PERFIL p_Genm_Perfil, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Perfil = new T_GENM_PERFIL_V2_LN().prd_Search_Perfil(p_Genm_Perfil, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Perfil);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Perfil(string XID_PERFIL = "")
        {
            T_GENM_PERFIL o_Genm_Perfil = null;

            if (String.IsNullOrEmpty(XID_PERFIL))
            {
                o_Genm_Perfil = new T_GENM_PERFIL();
            }
            else
            {
                o_Genm_Perfil = new T_GENM_PERFIL_V2_LN().prd_Get_Perfil(XID_PERFIL);
            }

            ViewBag.SelControllerName = GetControllerNames().Select(str => new BEParameter { Str_Value = str, str_Nombre = str.Substring(0, str.Length - 10) }).OrderBy(o => o.str_Nombre);

            return PartialView("_Perfil", o_Genm_Perfil);
        }


        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectMenu(string XID_PERFIL = "")
        {
            var l_Genm_Menu = new ListtoTreeConverter().ToTree(new T_GENM_PERFIL_V2_LN().prd_Select_Menu(XID_PERFIL).Cast<BETreeView>().ToList(), null);

            return JsonData(l_Genm_Menu);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectPerfilUrl(string XID_PERFIL = "")
        {
            var l_Gend_Perfil_Url = new T_GENM_PERFIL_V2_LN().prd_Select_Perfil_Url(XID_PERFIL);
            
            return JsonData(l_Gend_Perfil_Url);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectControllerAction(string CONTROLLER_NAME = "")
        {
            var l_Temp_Controller_Action = new List<BEParameter>();

            if (!String.IsNullOrEmpty(CONTROLLER_NAME))
            {
                l_Temp_Controller_Action = GetActionNames(CONTROLLER_NAME).Select(str => new BEParameter { Str_Value = str, str_Nombre = str }).ToList();
            }

            return JsonData(l_Temp_Controller_Action);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSavePerfil(T_GENM_PERFIL o_Genm_Perfil)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (String.IsNullOrEmpty(o_Genm_Perfil.XID_PERFIL))
                    {
                        o_Genm_Perfil.FEC_REG = Variables.FechaHoy;
                        o_Genm_Perfil.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_PERFIL_V2_LN().prd_Insert_Perfil(o_Genm_Perfil);
                    }
                    else
                    {
                        o_Genm_Perfil.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Perfil.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_PERFIL_V2_LN().prd_Update_Perfil(o_Genm_Perfil);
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

