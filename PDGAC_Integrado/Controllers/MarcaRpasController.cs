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
    [UserAuthorize]
    public class MarcaRpasController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchMarcaRpas(T_MAE_MARCA_RPAS p_Mae_Marca_Rpas, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Marca_Rpas = new T_MAE_MARCA_RPAS_LN().prd_Search_Marca_Rpas(p_Mae_Marca_Rpas, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Marca_Rpas);
        }

        [HttpGet]
        public ActionResult MarcaRpas(string XID_MARCA_RPAS = "")
        {
            T_MAE_MARCA_RPAS o_Mae_Marca_Rpas = null;

            if (string.IsNullOrEmpty(XID_MARCA_RPAS))
            {
                o_Mae_Marca_Rpas = new T_MAE_MARCA_RPAS();
            }
            else
            {
                o_Mae_Marca_Rpas = new T_MAE_MARCA_RPAS_LN().prd_Get_Marca_Rpas(XID_MARCA_RPAS);
            }

            return PartialView("_MarcaRpas", o_Mae_Marca_Rpas);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveMarcaRpas(T_MAE_MARCA_RPAS o_Mae_Marca_Rpas)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Mae_Marca_Rpas.XID_MARCA_RPAS))
                    {
                        o_Mae_Marca_Rpas.FEC_REG = Variables.FechaHoy;
                        o_Mae_Marca_Rpas.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_MARCA_RPAS_LN().prd_Insert_Marca_Rpas(o_Mae_Marca_Rpas);
                    }
                    else
                    {
                        o_Mae_Marca_Rpas.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Marca_Rpas.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_MARCA_RPAS_LN().prd_Update_Marca_Rpas(o_Mae_Marca_Rpas);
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
