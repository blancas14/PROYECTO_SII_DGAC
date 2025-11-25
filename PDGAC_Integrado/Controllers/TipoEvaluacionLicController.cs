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
    public class TipoEvaluacionLicController : Controller
    {
        //
        // GET: /TipoEvaluacionLic/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult TipoEvaluacionLic(string Index = "")
        {
            T_MAE_TIPO_EVALUACION_LIC o_MAE_TIPO_EVALUACION_LIC = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_EVALUACION_LIC();
                o_MAE_TIPO_EVALUACION_LIC.FLG_ESTADO = true;
                o_MAE_TIPO_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = Index;
            }
            else
            {
                o_MAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_EVALUACION_LIC();
                o_MAE_TIPO_EVALUACION_LIC.XID_TIPO_EVALUACION_LIC = Index;
                o_MAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_det_tipo_evaluacion(o_MAE_TIPO_EVALUACION_LIC);

            }

            return PartialView("_EditarTipoEvaluacion", o_MAE_TIPO_EVALUACION_LIC);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoEvaluacion(T_MAE_TIPO_EVALUACION_LIC objTipoEvaluacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoEvaluacion.FEC_REG = DateTime.Now;
                objTipoEvaluacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoEvaluacion.XID_TIPO_EVALUACION_LIC).Trim().Equals(string.Empty))
                {
                    objTipoEvaluacion.FEC_REG = Variables.FechaHoy;
                    objTipoEvaluacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoEvaluacion.FLG_ESTADO = true;
                    result = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_inserta_tipo_evaluacion(objTipoEvaluacion);
                }
                else
                {
                    objTipoEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoEvaluacion.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_actual_tipo_evaluacion(objTipoEvaluacion);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoEvaluacion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_EVALUACION_LIC> l_MAE_TIPO_EVALUACION_LIC = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_sel_pag_tipo_evaluaion(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_EVALUACION_LIC.Count == 0 ? 0 : l_MAE_TIPO_EVALUACION_LIC[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_EVALUACION_LIC = l_MAE_TIPO_EVALUACION_LIC, pageSize = pageSize });
        }
    }
}
