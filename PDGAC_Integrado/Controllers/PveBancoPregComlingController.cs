using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class PveBancoPregComlingController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchBancoPregComlingPve(T_GENM_BANCO_PREG_COMLING_PVE p_Genm_Banco_Preg_Comling_Pve, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Banco_Preg_Comling_Pve = new T_GENM_BANCO_PREG_COMLING_PVE_LN().prd_Search_Banco_Preg_Comling_Pve(p_Genm_Banco_Preg_Comling_Pve, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Genm_Banco_Preg_Comling_Pve);
        }

        [HttpGet]
        public ActionResult BancoPregComlingPve(string XID_BANCO_PREG_COMLING_PVE = "")
        {
            T_GENM_BANCO_PREG_COMLING_PVE o_Genm_Banco_Preg_Comling_Pve = null;

            if (string.IsNullOrEmpty(XID_BANCO_PREG_COMLING_PVE))
            {
                o_Genm_Banco_Preg_Comling_Pve = new T_GENM_BANCO_PREG_COMLING_PVE();
            }
            else
            {
                o_Genm_Banco_Preg_Comling_Pve = new T_GENM_BANCO_PREG_COMLING_PVE_LN().prd_Get_Banco_Preg_Comling_Pve(XID_BANCO_PREG_COMLING_PVE);
            }

            return PartialView("_BancoPregComlingPve", o_Genm_Banco_Preg_Comling_Pve);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveBancoPregComlingPve(T_GENM_BANCO_PREG_COMLING_PVE o_Genm_Banco_Preg_Comling_Pve)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Genm_Banco_Preg_Comling_Pve.XID_BANCO_PREG_COMLING_PVE))
                    {
                        o_Genm_Banco_Preg_Comling_Pve.FEC_REG = Variables.FechaHoy;
                        o_Genm_Banco_Preg_Comling_Pve.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_BANCO_PREG_COMLING_PVE_LN().prd_Insert_Banco_Preg_Comling_Pve(o_Genm_Banco_Preg_Comling_Pve);
                    }
                    else
                    {
                        o_Genm_Banco_Preg_Comling_Pve.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Banco_Preg_Comling_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_BANCO_PREG_COMLING_PVE_LN().prd_Update_Banco_Preg_Comling_Pve(o_Genm_Banco_Preg_Comling_Pve);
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
