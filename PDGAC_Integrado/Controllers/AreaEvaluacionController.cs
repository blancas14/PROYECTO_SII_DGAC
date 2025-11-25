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
    public class AreaEvaluacionController : Controller
    {
        //
        // GET: /AreaEvaluacion/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_AREA_EVALUACION o_T_MAE_AREA_EVALUACION = new T_MAE_AREA_EVALUACION();

            return View(o_T_MAE_AREA_EVALUACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAreEvaluacion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_AREA_EVALUACION> l_MAE_AREA_EVALUACION = new T_MAE_AREA_EVALUACION_LN().prd_sel_pag_AreaEvaluacion(objDescripcion, page, pageSize);

            pageSize = l_MAE_AREA_EVALUACION.Count == 0 ? 0 : l_MAE_AREA_EVALUACION[0].TotalVirtual;

            return Json(new { l_MAE_AREA_EVALUACION = l_MAE_AREA_EVALUACION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AreaEvaluacion(string Index = "")
        {
            T_MAE_AREA_EVALUACION o_MAE_AREA_EVALUACION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_AREA_EVALUACION = new T_MAE_AREA_EVALUACION();
                o_MAE_AREA_EVALUACION.XID_AREA_EVALUACION = Index;
                o_MAE_AREA_EVALUACION.FLG_ESTADO = true;
                o_MAE_AREA_EVALUACION.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_AREA_EVALUACION = new T_MAE_AREA_EVALUACION();
                o_MAE_AREA_EVALUACION.XID_AREA_EVALUACION = Index;
                o_MAE_AREA_EVALUACION = new T_MAE_AREA_EVALUACION_LN().prd_det_AreaEvaluacion(o_MAE_AREA_EVALUACION);

            }

            return PartialView("_AreaEvaluacion", o_MAE_AREA_EVALUACION);
        }

        public JsonResult SaveAreaEvaluacion(T_MAE_AREA_EVALUACION objAreaEvaluacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (objAreaEvaluacion != null)
            {
                try
                {
                    objAreaEvaluacion.FEC_REG = DateTime.Now;
                    objAreaEvaluacion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objAreaEvaluacion.XID_AREA_EVALUACION).Trim().Equals(string.Empty))
                    {
                        objAreaEvaluacion.FEC_REG = Variables.FechaHoy;
                        objAreaEvaluacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAreaEvaluacion.FLG_ESTADO = true;
                        result = new T_MAE_AREA_EVALUACION_LN().prd_inserta_AreaEvaluacion(objAreaEvaluacion);
                    }
                    else
                    {
                        objAreaEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objAreaEvaluacion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_AREA_EVALUACION_LN().prd_actualiza_AreaEvaluacion(objAreaEvaluacion);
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
