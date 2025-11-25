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
    public class TipoActividadAutorizacionController : Controller
    {
        //
        // GET: /TipoActividadAutorizacion/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoActividad(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_ACTIVIDAD_AUTORIZAC> l_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_sel_pag_tipo_actividad(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_ACTIVIDAD.Count == 0 ? 0 : l_MAE_TIPO_ACTIVIDAD[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_ACTIVIDAD = l_MAE_TIPO_ACTIVIDAD, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoActividadAutorizacion(string Index = "")
        {
            T_MAE_TIPO_ACTIVIDAD_AUTORIZAC o_MAE_TIPO_ACTIVIDAD = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC();
                o_MAE_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC = Index;
                o_MAE_TIPO_ACTIVIDAD.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC();
                o_MAE_TIPO_ACTIVIDAD.XID_TIPO_ACTIVIDAD_AUTORIZAC = Index;
                o_MAE_TIPO_ACTIVIDAD = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_det_tipo_actividad(o_MAE_TIPO_ACTIVIDAD);

            }

            return PartialView("_EditarTipoActividad", o_MAE_TIPO_ACTIVIDAD);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoActividad(T_MAE_TIPO_ACTIVIDAD_AUTORIZAC objTipoActividad)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoActividad.FEC_REG = DateTime.Now;
                objTipoActividad.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoActividad.XID_TIPO_ACTIVIDAD_AUTORIZAC).Trim().Equals(string.Empty))
                {
                    objTipoActividad.FEC_REG = Variables.FechaHoy;
                    objTipoActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoActividad.FLG_ESTADO = true;
                    result = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_inserta_tipo_actividad(objTipoActividad);
                }
                else
                {
                    objTipoActividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoActividad.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_ACTIVIDAD_AUTORIZAC_LN().prd_act_tipo_actividad(objTipoActividad);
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
