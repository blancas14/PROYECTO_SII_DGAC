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
    public class TipoHabilitacionLicController : Controller
    {
        //
        // GET: /TipoHabilitacionLic/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult TipoHabilitacionLic(string Index = " ")
        {
            T_MAE_TIPO_HABILITACION_LIC o_MAE_TIPO_HABILITACION_LIC = null;
            ViewBag.listaEvaluacion = new T_MAE_TIPO_EVALUACION_LIC_LN().prd_sel_tipo_evaluacion_habilitacion();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC();
                o_MAE_TIPO_HABILITACION_LIC.FLG_ESTADO = true;
                o_MAE_TIPO_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC = Index;                
            }
            else
            {
                o_MAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC();
                o_MAE_TIPO_HABILITACION_LIC.XID_TIPO_HABILITACION_LIC = Index;
                o_MAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_det_tipo_habilitacion(o_MAE_TIPO_HABILITACION_LIC);

            }

            return PartialView("_EditarTipoHabilitacion", o_MAE_TIPO_HABILITACION_LIC);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoHabilitacion(T_MAE_TIPO_HABILITACION_LIC objTipoHabilitacion, List<T_GEND_TIP_HABIL_TIP_EVALU_LIC> ObjHabilEvalua)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultHab = new Dictionary<string, object>();

            try
            {

                objTipoHabilitacion.FEC_REG = DateTime.Now;
                objTipoHabilitacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoHabilitacion.XID_TIPO_HABILITACION_LIC).Trim().Equals(string.Empty))
                {
                    objTipoHabilitacion.FEC_REG = Variables.FechaHoy;
                    objTipoHabilitacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoHabilitacion.FLG_ESTADO = true;
                    result = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_inserta_tipo_Habilitacion(objTipoHabilitacion);
                    objTipoHabilitacion.XID_TIPO_HABILITACION_LIC = Convert.ToString(result["id_habilitacion"]);
                }
                else
                {
                    objTipoHabilitacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoHabilitacion.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_actual_tipo_Habilitacion(objTipoHabilitacion);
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

                foreach (T_GEND_TIP_HABIL_TIP_EVALU_LIC o_T_Gend_Tip_Habil_Tip_Evalu_Lic in ObjHabilEvalua)
                {
                    o_T_Gend_Tip_Habil_Tip_Evalu_Lic.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Tip_Habil_Tip_Evalu_Lic.FEC_REG = Variables.FechaHoy;
                    o_T_Gend_Tip_Habil_Tip_Evalu_Lic.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Tip_Habil_Tip_Evalu_Lic.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Tip_Habil_Tip_Evalu_Lic.FLG_ESTADO = true;
                    o_T_Gend_Tip_Habil_Tip_Evalu_Lic.XID_TIPO_HABILITACION_LIC = objTipoHabilitacion.XID_TIPO_HABILITACION_LIC;
                    resultHab = new T_GEND_TIP_HABIL_TIP_EVALU_LIC_LN().prd_inserta_gend_tip_habil_evaluacion(o_T_Gend_Tip_Habil_Tip_Evalu_Lic);
                }

                if (!Convert.ToBoolean(resultHab["flag"]))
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
        public JsonResult ListarTipoHabilitacion(string objDescripcion_esp, string objDescripcion_ing, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_HABILITACION_LIC> l_MAE_TIPO_HABILITACION_LIC = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_sel_pag_tipo_habilitacion(objDescripcion_esp, objDescripcion_ing, page, pageSize);

            pageSize = l_MAE_TIPO_HABILITACION_LIC.Count == 0 ? 0 : l_MAE_TIPO_HABILITACION_LIC[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_HABILITACION_LIC = l_MAE_TIPO_HABILITACION_LIC, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DatosEvaluacion(string Id_habilitacion)
        {
            bool flag = true;
            string message = "";
            string varDato = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                varDato = new T_MAE_TIPO_HABILITACION_LIC_LN().prd_select_gend_tip_hab_eva(Id_habilitacion);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                varDatoRap = varDato
            }, JsonRequestBehavior.AllowGet);

        }
    }
}
