using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class EstadoActividadDSController : baseController
    {
        //
        // GET: /EstadoActividadDS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_ESTADO_ACTIVIDAD_DS o_T_MAE_ESTADO_ACTIVIDAD_DS = new T_MAE_ESTADO_ACTIVIDAD_DS();

            return View(o_T_MAE_ESTADO_ACTIVIDAD_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEstadoActividadDS(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADO_ACTIVIDAD_DS> l_MAE_ESTADO_ACTIVIDAD_DS = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_sel_pag_est_actividad_ds(objDescripcion, page, pageSize);

            pageSize = l_MAE_ESTADO_ACTIVIDAD_DS.Count == 0 ? 0 : l_MAE_ESTADO_ACTIVIDAD_DS[0].TotalVirtual;

            return Json(new { l_MAE_ESTADO_ACTIVIDAD_DS = l_MAE_ESTADO_ACTIVIDAD_DS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EstadoActividadDS(string Index = "")
        {
            T_MAE_ESTADO_ACTIVIDAD_DS o_MAE_ESTADO_ACTIVIDAD_DS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_ESTADO_ACTIVIDAD_DS = new T_MAE_ESTADO_ACTIVIDAD_DS();
                o_MAE_ESTADO_ACTIVIDAD_DS.XESTADO_ACTIVIDAD_DS = Index;
            }
            else
            {
                o_MAE_ESTADO_ACTIVIDAD_DS = new T_MAE_ESTADO_ACTIVIDAD_DS();
                o_MAE_ESTADO_ACTIVIDAD_DS.XESTADO_ACTIVIDAD_DS = Index;
                o_MAE_ESTADO_ACTIVIDAD_DS = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_det_est_actividad_ds(o_MAE_ESTADO_ACTIVIDAD_DS);

            }

            return PartialView("_EstadoActividadDS", o_MAE_ESTADO_ACTIVIDAD_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEstadoActividadDS(T_MAE_ESTADO_ACTIVIDAD_DS objEstadoActividadDS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objEstadoActividadDS.FEC_REG = DateTime.Now;
                objEstadoActividadDS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEstadoActividadDS.XESTADO_ACTIVIDAD_DS).Trim().Equals(string.Empty))
                {
                    objEstadoActividadDS.FEC_REG = Variables.FechaHoy;
                    objEstadoActividadDS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_inserta_est_actividad_ds(objEstadoActividadDS);
                }
                else
                {
                    objEstadoActividadDS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstadoActividadDS.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_actual_est_actividad_ds(objEstadoActividadDS);
                }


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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
