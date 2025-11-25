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
    public class ColorOjoController : Controller
    {
        //
        // GET: /ColorOjo/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_COLOR_OJO o_T_MAE_COLOR_OJO = new T_MAE_COLOR_OJO();

            return View(o_T_MAE_COLOR_OJO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarColorOjo(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_COLOR_OJO> l_MAE_COLOR_OJO = new T_MAE_COLOR_OJO_LN().prd_sel_pag_color_ojo(objDescripcion, page, pageSize);

            pageSize = l_MAE_COLOR_OJO.Count == 0 ? 0 : l_MAE_COLOR_OJO[0].TotalVirtual;

            return Json(new { l_MAE_COLOR_OJO = l_MAE_COLOR_OJO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ColorOjo(string Index = "")
        {
            T_MAE_COLOR_OJO o_MAE_COLOR_OJO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                o_MAE_COLOR_OJO.XID_COLOR_OJO = Index;
                o_MAE_COLOR_OJO.FLG_ESTADO = true;
                o_MAE_COLOR_OJO.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO();
                o_MAE_COLOR_OJO.XID_COLOR_OJO = Index;
                o_MAE_COLOR_OJO = new T_MAE_COLOR_OJO_LN().prd_det_color_ojo(o_MAE_COLOR_OJO);

            }

            return PartialView("_ColorOjo", o_MAE_COLOR_OJO);
        }

        public bool ValidaSaveColorOjo(T_MAE_COLOR_OJO oColorOjo)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oColorOjo.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveColorOjo(T_MAE_COLOR_OJO objColorOjo)
        {

            var valido = ValidaSaveColorOjo(objColorOjo);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objColorOjo.FEC_REG = DateTime.Now;
                    objColorOjo.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objColorOjo.XID_COLOR_OJO).Trim().Equals(string.Empty))
                    {
                        objColorOjo.FEC_REG = Variables.FechaHoy;
                        objColorOjo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objColorOjo.FLG_ESTADO = true;
                        result = new T_MAE_COLOR_OJO_LN().prd_inserta_color_ojo(objColorOjo);
                    }
                    else
                    {
                        objColorOjo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objColorOjo.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_COLOR_OJO_LN().prd_actualiza_color_ojo(objColorOjo);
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
