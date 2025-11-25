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
    public class AreaRestrictivaController : Controller
    {
        //
        // GET: /AreaRestrictiva/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_AREA_RESTRICTIVA_RAI o_MAE_AREA_RESTRICTIVA_RAI = new T_MAE_AREA_RESTRICTIVA_RAI();
            return View(o_MAE_AREA_RESTRICTIVA_RAI);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAreaRestrictiva(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_AREA_RESTRICTIVA_RAI> l_AREA_RESTRICTIVA_RAI = new T_MAE_AREA_RESTRICTIVA_RAI_LN().prd_sel_pag_AreaRestrictiva(objDescripcion, page, pageSize);

            pageSize = l_AREA_RESTRICTIVA_RAI.Count == 0 ? 0 : l_AREA_RESTRICTIVA_RAI[0].TotalVirtual;

            return Json(new { l_AREA_RESTRICTIVA_RAI = l_AREA_RESTRICTIVA_RAI, pageSize = pageSize });
        }


        [UserSystemAttribute]
        public ActionResult AreaRestrictiva(string Index = "")
        {
            T_MAE_AREA_RESTRICTIVA_RAI l_MAE_AREA_RESTRICTIVA_RAI = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_MAE_AREA_RESTRICTIVA_RAI = new T_MAE_AREA_RESTRICTIVA_RAI();
                l_MAE_AREA_RESTRICTIVA_RAI.XID_AREA_RESTRICTIVA_RAI = Index;
                l_MAE_AREA_RESTRICTIVA_RAI.FLG_ESTADO = true;
                l_MAE_AREA_RESTRICTIVA_RAI.FLG_EDITAR = true;
                l_MAE_AREA_RESTRICTIVA_RAI.l_T_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA_LN().prd_select_ct_rai();
            }
            else
            {
                l_MAE_AREA_RESTRICTIVA_RAI = new T_MAE_AREA_RESTRICTIVA_RAI();
                l_MAE_AREA_RESTRICTIVA_RAI.XID_AREA_RESTRICTIVA_RAI = Index;
                l_MAE_AREA_RESTRICTIVA_RAI = new T_MAE_AREA_RESTRICTIVA_RAI_LN().prd_det_AreaRestrictiva(l_MAE_AREA_RESTRICTIVA_RAI);
                l_MAE_AREA_RESTRICTIVA_RAI.l_T_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA_LN().prd_select_ct_rai();
            }

            return PartialView("_AreaRestrictiva", l_MAE_AREA_RESTRICTIVA_RAI);
        }

        public bool ValidaSaveAreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI oAreaRestrictiva)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oAreaRestrictiva.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveAreaRestrictiva(T_MAE_AREA_RESTRICTIVA_RAI oAreaRestrictiva)
        {

            var valido = ValidaSaveAreaRestrictiva(oAreaRestrictiva);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oAreaRestrictiva.FEC_REG = DateTime.Now;
                    oAreaRestrictiva.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oAreaRestrictiva.XID_AREA_RESTRICTIVA_RAI).Trim().Equals(string.Empty))
                    {
                        oAreaRestrictiva.FEC_REG = Variables.FechaHoy;
                        oAreaRestrictiva.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAreaRestrictiva.FLG_ESTADO = true;
                        result = new T_MAE_AREA_RESTRICTIVA_RAI_LN().prd_inserta_AreaRestrictiva(oAreaRestrictiva);
                    }
                    else
                    {
                        oAreaRestrictiva.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAreaRestrictiva.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_AREA_RESTRICTIVA_RAI_LN().prd_actualiza_AreaRestrictiva(oAreaRestrictiva);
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
