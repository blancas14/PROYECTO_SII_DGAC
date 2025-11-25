using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EstadoSolicitudAutController : Controller
    {
        //
        // GET: /EstadoSolicitudAut/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_PV_SITUACION_PERMISO o_MAE_SITUACION_PERMISO_AUT = new T_MAE_PV_SITUACION_PERMISO();
            return View(o_MAE_SITUACION_PERMISO_AUT);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoSituacion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_PV_SITUACION_PERMISO> l_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Pagina_Situacion_Permiso(objDescripcion, page, pageSize);

            pageSize = l_MAE_PV_SITUACION_PERMISO.Count == 0 ? 0 : l_MAE_PV_SITUACION_PERMISO[0].TotalVirtual;

            return Json(new { l_MAE_PV_SITUACION_PERMISO = l_MAE_PV_SITUACION_PERMISO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoEstado(string Index = "")
        {
            T_MAE_PV_SITUACION_PERMISO o_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO();
            o_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO = Index;
            o_MAE_PV_SITUACION_PERMISO = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Detalle_Situacion_Permiso(o_MAE_PV_SITUACION_PERMISO.XID_PV_SITUACION_PERMISO);
            return PartialView("_EstadoSolicitud", o_MAE_PV_SITUACION_PERMISO);
        }

        [UserSystemAttribute]
        public JsonResult SaveSituacionPermiso(T_MAE_PV_SITUACION_PERMISO objSituacionPermiso)
        {
            var valido = ValidaSaveEstadoSolicitud(objSituacionPermiso);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    objSituacionPermiso.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSituacionPermiso.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_PV_SITUACION_PERMISO_LN().Prd_Actualiza_Situacion_Permiso(objSituacionPermiso);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                catch (Exception ex)
                {
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        private bool ValidaSaveEstadoSolicitud(T_MAE_PV_SITUACION_PERMISO objSituacioPermiso)
        {
            ModelState.Clear();
            //declaramos las variables
            string color = objSituacioPermiso.COLOR;

            //evaluamaos mensajes de salida segun Condicion
            if (color == null)
                ModelState.AddModelError("COLOR", "Debe seleccionar un color");

            return ModelState.IsValid;
        }
    }
}
