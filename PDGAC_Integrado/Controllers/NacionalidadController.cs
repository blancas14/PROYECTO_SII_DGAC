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
    public class NacionalidadController : Controller
    {
        //
        // GET: /Nacionalidad/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult Nacionalidad(string Index = "")
        {
            T_MAE_NACIONALIDAD o_MAE_NACIONAL = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_NACIONAL = new T_MAE_NACIONALIDAD();
                o_MAE_NACIONAL.FLG_ESTADO = true;
                o_MAE_NACIONAL.XID_NACIONALIDAD = Index;
            }
            else
            {
                o_MAE_NACIONAL = new T_MAE_NACIONALIDAD();
                o_MAE_NACIONAL.XID_NACIONALIDAD = Index;
                o_MAE_NACIONAL = new T_MAE_NACIONALIDAD_LN().prd_det_nacionalidad(o_MAE_NACIONAL);

            }

            return PartialView("_EditarNacionalidad", o_MAE_NACIONAL);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveNacionalidad(T_MAE_NACIONALIDAD objNacionalidad)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objNacionalidad.FEC_REG = DateTime.Now;
                objNacionalidad.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objNacionalidad.XID_NACIONALIDAD).Trim().Equals(string.Empty))
                {
                    objNacionalidad.FEC_REG = Variables.FechaHoy;
                    objNacionalidad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objNacionalidad.FLG_ESTADO = true;
                    result = new T_MAE_NACIONALIDAD_LN().prd_inserta_Nacionalidad(objNacionalidad);
                }
                else
                {
                    objNacionalidad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objNacionalidad.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_NACIONALIDAD_LN().prd_actual_nacionalidad(objNacionalidad);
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
        public JsonResult ListarNacionalidad(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_NACIONALIDAD> l_MAE_NACIONALIDAD = new T_MAE_NACIONALIDAD_LN().prd_sel_pag_nacionalidad(objDescripcion, page, pageSize);

            pageSize = l_MAE_NACIONALIDAD.Count == 0 ? 0 : l_MAE_NACIONALIDAD[0].TotalVirtual;

            return Json(new { l_MAE_NACIONALIDAD = l_MAE_NACIONALIDAD, pageSize = pageSize });
        }

    }
}
