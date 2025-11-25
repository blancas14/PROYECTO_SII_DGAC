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
    public class TipoMotorRpasController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchTipoMotorRpas(T_MAE_TIPO_MOTOR_RPAS p_Mae_Tipo_Motor_Rpas, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Tipo_Motor_Rpas = new T_MAE_TIPO_MOTOR_RPAS_LN().prd_Search_Tipo_Motor_Rpas(p_Mae_Tipo_Motor_Rpas, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Tipo_Motor_Rpas);
        }

        [HttpGet]
        public ActionResult TipoMotorRpas(string XID_TIPO_MOTOR_RPAS = "")
        {
            T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas = null;

            if (string.IsNullOrEmpty(XID_TIPO_MOTOR_RPAS))
            {
                o_Mae_Tipo_Motor_Rpas = new T_MAE_TIPO_MOTOR_RPAS();
            }
            else
            {
                o_Mae_Tipo_Motor_Rpas = new T_MAE_TIPO_MOTOR_RPAS_LN().prd_Get_Tipo_Motor_Rpas(XID_TIPO_MOTOR_RPAS);
            }

            return PartialView("_TipoMotorRpas", o_Mae_Tipo_Motor_Rpas);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveTipoMotorRpas(T_MAE_TIPO_MOTOR_RPAS o_Mae_Tipo_Motor_Rpas)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Mae_Tipo_Motor_Rpas.XID_TIPO_MOTOR_RPAS))
                    {
                        o_Mae_Tipo_Motor_Rpas.FEC_REG = Variables.FechaHoy;
                        o_Mae_Tipo_Motor_Rpas.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_TIPO_MOTOR_RPAS_LN().prd_Insert_Tipo_Motor_Rpas(o_Mae_Tipo_Motor_Rpas);
                    }
                    else
                    {
                        o_Mae_Tipo_Motor_Rpas.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Tipo_Motor_Rpas.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_TIPO_MOTOR_RPAS_LN().prd_Update_Tipo_Motor_Rpas(o_Mae_Tipo_Motor_Rpas);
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
