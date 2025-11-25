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
    public class CargoTrabajadorController : baseController
    {
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        [HttpGet]
        public JsonResult ListarCargo(T_MAE_CARGO_DGAC p_Mae_Cargo_DGAC, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Mae_Cargo_Dgac = new T_MAE_CARGO_DGAC_LN().PRD_PAG_CARGO_DGAC(p_Mae_Cargo_DGAC, NumPag, CantRegxPag);

            return JsonDataKendoGrid(l_Mae_Cargo_Dgac);
        }

        [UserSystem]
        public ActionResult CargoTrabajador(string XID_CARGO_DGAC = "")
        {
            T_MAE_CARGO_DGAC o_Mae_Cargo_DGAC = null;

            if (string.IsNullOrEmpty(XID_CARGO_DGAC))
            {
                o_Mae_Cargo_DGAC = new T_MAE_CARGO_DGAC();
            }
            else
            {
                o_Mae_Cargo_DGAC = new T_MAE_CARGO_DGAC_LN().PRD_DET_CARGO_DGAC(new T_MAE_CARGO_DGAC { XID_CARGO_DGAC  = XID_CARGO_DGAC });
            }

            return PartialView("_CargoTrabajador", o_Mae_Cargo_DGAC);
        }

        private bool ValidaSaveCargo(T_MAE_CARGO_DGAC objCargo)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objCargo.DESCRIPCION;

            //evaluamos mensajes de salida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripción");
            }

            return ModelState.IsValid;
        }

        [UserSystem]
        public JsonResult SaveCargoTrabajador(T_MAE_CARGO_DGAC o_Mae_Cargo_Dgac)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ValidaSaveCargo(o_Mae_Cargo_Dgac))
                {
                    if (string.IsNullOrEmpty(o_Mae_Cargo_Dgac.XID_CARGO_DGAC))
                    {
                        o_Mae_Cargo_Dgac.FEC_REG = Variables.FechaHoy;
                        o_Mae_Cargo_Dgac.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Mae_Cargo_Dgac.FLG_ESTADO = true;

                        result = new T_MAE_CARGO_DGAC_LN().PRD_INSERT_CARGO_DGAC(o_Mae_Cargo_Dgac);
                    }
                    else
                    {
                        o_Mae_Cargo_Dgac.FEC_ACT = Variables.FechaHoy;
                        o_Mae_Cargo_Dgac.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_MAE_CARGO_DGAC_LN().PRD_UPDATE_CARGO_DGAC(o_Mae_Cargo_Dgac);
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

        [UserSystem]
        [HttpPost]
        public JsonResult ListarCargoFull(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_CARGO_DGAC> l_MAE_CARGO_DGAC = new T_MAE_CARGO_DGAC_LN().PRD_SEL_CARGO_DGAC();

            pageSize = l_MAE_CARGO_DGAC.Count == 0 ? 0 : l_MAE_CARGO_DGAC[0].TotalVirtual;

            return Json(new { l_MAE_CARGO_DGAC = l_MAE_CARGO_DGAC, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult ActividadCargo(string XID_CARGO_DGAC = "")
        {
            if (string.IsNullOrEmpty(XID_CARGO_DGAC))
            {
                return HttpNotFound();
            }

            var o_Mae_Cargo_DGAC = new T_MAE_CARGO_DGAC_LN().PRD_DET_CARGO_DGAC(new T_MAE_CARGO_DGAC { XID_CARGO_DGAC = XID_CARGO_DGAC });

            if (o_Mae_Cargo_DGAC == null)
            {
                return HttpNotFound();
            }

            ViewBag.ObjCargoDGAC = o_Mae_Cargo_DGAC;

            return PartialView("_ActividadCargo");
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult ListarActividadCargo(T_GEND_ACTIVIDAD_CARGO p_Gend_Actividad_Cargo)
        {
            var l_Gend_Actividad_Cargo = new T_GEND_ACTIVIDAD_CARGO_LN().prd_Search_Actividad_Cargo(p_Gend_Actividad_Cargo);

            return JsonData(l_Gend_Actividad_Cargo);
        }

        [UserSystem]
        public JsonResult SaveActividadCargo(T_GEND_ACTIVIDAD_CARGO o_Gend_Actividad_Cargo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Gend_Actividad_Cargo.XID_ACTIVIDAD_CARGO))
                    {
                        o_Gend_Actividad_Cargo.FEC_REG = Variables.FechaHoy;
                        o_Gend_Actividad_Cargo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_ACTIVIDAD_CARGO_LN().prd_Insert_Actividad_Cargo(o_Gend_Actividad_Cargo);
                    }
                    else
                    {
                        o_Gend_Actividad_Cargo.FEC_ACT = Variables.FechaHoy;
                        o_Gend_Actividad_Cargo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_ACTIVIDAD_CARGO_LN().prd_Update_Actividad_Cargo(o_Gend_Actividad_Cargo);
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
        public ActionResult OrdenarActividadCargo(List<T_GEND_ACTIVIDAD_CARGO> l_Gend_Actividad_Cargo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                foreach (var o_Mae_Estructura_Parte_Pve in l_Gend_Actividad_Cargo)
                {
                    o_Mae_Estructura_Parte_Pve.FEC_ACT = Variables.FechaHoy;
                    o_Mae_Estructura_Parte_Pve.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                }

                result = new T_GEND_ACTIVIDAD_CARGO_LN().prd_Order_Actividad_Cargo(l_Gend_Actividad_Cargo);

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
