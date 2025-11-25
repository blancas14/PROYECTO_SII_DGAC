using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class ModeloRpasController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelMarcaRpas = new T_MAE_MARCA_RPAS_LN().prd_Select_Marca_Rpas();
            ViewBag.SelPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.SelTipoMotorRpas = new T_MAE_TIPO_MOTOR_RPAS_LN().prd_Select_Tipo_Motor_Rpas();

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchModeloRpas(T_MAE_MODELO_RPAS p_Mae_Modelo_Rpas, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Modelo_Rpas = new T_MAE_MODELO_RPAS_LN().prd_Search_Modelo_Rpas(p_Mae_Modelo_Rpas, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Modelo_Rpas);
        }

        [HttpGet]
        public ActionResult ModeloRpas(string XID_MODELO_RPAS = "")
        {
            T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas = null;

            if (string.IsNullOrEmpty(XID_MODELO_RPAS))
            {
                o_Mae_Modelo_Rpas = new T_MAE_MODELO_RPAS();
            }
            else
            {
                o_Mae_Modelo_Rpas = new T_MAE_MODELO_RPAS_LN().prd_Get_Modelo_Rpas(XID_MODELO_RPAS);
            }

            ViewBag.SelMarcaRpas = new T_MAE_MARCA_RPAS_LN().prd_Select_Marca_Rpas();
            ViewBag.SelPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.SelTipoMotorRpas = new T_MAE_TIPO_MOTOR_RPAS_LN().prd_Select_Tipo_Motor_Rpas();

            return PartialView("_ModeloRpas", o_Mae_Modelo_Rpas);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveModeloRpas(T_MAE_MODELO_RPAS o_Mae_Modelo_Rpas)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    var urlManOperacion = "";

                    if (!Utiles.SaveFileBase(o_Mae_Modelo_Rpas.XURL_MAN_OPERACION, "CarpetaTramiteRPAS", out urlManOperacion))
                    {
                        lista.Add("*", "Hubo un error al subir el Manual de operación del RPAS.");

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    o_Mae_Modelo_Rpas.URL_MAN_OPERACION = urlManOperacion.OrDefault(o_Mae_Modelo_Rpas.URL_MAN_OPERACION);

                    if (string.IsNullOrEmpty(o_Mae_Modelo_Rpas.XID_MODELO_RPAS))
                    {
                        o_Mae_Modelo_Rpas.FEC_REG = Variables.FechaHoy;
                        o_Mae_Modelo_Rpas.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_MODELO_RPAS_LN().prd_Insert_Modelo_Rpas(o_Mae_Modelo_Rpas);
                    }
                    else
                    {
                        o_Mae_Modelo_Rpas.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Modelo_Rpas.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_MODELO_RPAS_LN().prd_Update_Modelo_Rpas(o_Mae_Modelo_Rpas);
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
        public ActionResult DownloadManualOperacionRPAS(string URL_MAN_OPERACION = "")
        {
            if (String.IsNullOrEmpty(URL_MAN_OPERACION))
            {
                return HttpNotFound();
            }

            var fileContents = Array.Empty<byte>();
            var contentType = "";

            if (!Utiles.ReadFileBase(URL_MAN_OPERACION, "CarpetaTramiteRPAS", out fileContents, out contentType))
            {
                return HttpNotFound();
            }

            Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

            return File(fileContents, contentType, URL_MAN_OPERACION);
        }
    }
}
