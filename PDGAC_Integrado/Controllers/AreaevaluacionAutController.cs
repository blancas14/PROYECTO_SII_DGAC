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
    public class AreaevaluacionAutController : Controller
    {
        //
        // GET: /AreaevaluacionAut/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_PV_AREA_EVALUACION o_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();

            return View(o_T_MAE_AREA_EVALUACION_AUT);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAreaEvaluacionAUT(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_PV_AREA_EVALUACION> l_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Pagina_Area_Evaluacion(objDescripcion, page, pageSize);

            pageSize = l_MAE_AREA_EVALUACION_AUT.Count == 0 ? 0 : l_MAE_AREA_EVALUACION_AUT[0].TotalVirtual;

            return Json(new { l_MAE_AREA_EVALUACION_AUT = l_MAE_AREA_EVALUACION_AUT, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AreaEvaluacionAut(string Index = "")
        {
            T_MAE_PV_AREA_EVALUACION o_MAE_AREA_EVALUACION_AUT = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                o_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = Index;
                o_MAE_AREA_EVALUACION_AUT.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION();
                o_MAE_AREA_EVALUACION_AUT.XID_PV_AREA_EVALUACION = Index;
                o_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Detalle_Area_Evaluacion(o_MAE_AREA_EVALUACION_AUT);

            }

            return PartialView("_AreaevaluacionAut", o_MAE_AREA_EVALUACION_AUT);
        }

        public bool ValidaSaveAreaEvaluacioAUT(T_MAE_PV_AREA_EVALUACION oAreaEvaluacioAUT)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oAreaEvaluacioAUT.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveAreaEvaluacionAut(T_MAE_PV_AREA_EVALUACION oAreaEvaluacioAUT)
        {

            var valido = ValidaSaveAreaEvaluacioAUT(oAreaEvaluacioAUT);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oAreaEvaluacioAUT.FEC_REG = DateTime.Now;
                    oAreaEvaluacioAUT.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oAreaEvaluacioAUT.XID_PV_AREA_EVALUACION).Trim().Equals(string.Empty))
                    {
                        oAreaEvaluacioAUT.FEC_REG = Variables.FechaHoy;
                        oAreaEvaluacioAUT.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAreaEvaluacioAUT.FLG_ESTADO = true;
                        result = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Insertar_Area_Evaluacion(oAreaEvaluacioAUT);
                    }
                    else
                    {
                        oAreaEvaluacioAUT.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAreaEvaluacioAUT.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Actualiza_Area_Evaluacion(oAreaEvaluacioAUT);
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
