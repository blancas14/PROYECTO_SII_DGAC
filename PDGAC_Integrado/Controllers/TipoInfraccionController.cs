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
    public class TipoInfraccionController : Controller
    {
        //
        // GET: /TipoInfraccion/
        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_TIPO_INFRACCION o_T_MAE_TIPO_INFRACCION = new T_MAE_TIPO_INFRACCION();

            return View(o_T_MAE_TIPO_INFRACCION);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarTipoInfraccion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_INFRACCION> l_MAE_TIPO_INFRACCION = new T_MAE_TIPO_INFRACCION_LN().prd_sel_pag_tipo_infraccion(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_INFRACCION.Count == 0 ? 0 : l_MAE_TIPO_INFRACCION[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_INFRACCION = l_MAE_TIPO_INFRACCION, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult TipoInfraccion(string Index = "")
        {
            T_MAE_TIPO_INFRACCION o_MAE_TIPO_INFRACCION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_INFRACCION = new T_MAE_TIPO_INFRACCION();
                o_MAE_TIPO_INFRACCION.XID_TIPO_INFRACCION = Index;
                o_MAE_TIPO_INFRACCION.FLG_ESTADO = true;
                o_MAE_TIPO_INFRACCION.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_TIPO_INFRACCION = new T_MAE_TIPO_INFRACCION();
                o_MAE_TIPO_INFRACCION.XID_TIPO_INFRACCION = Index;
                o_MAE_TIPO_INFRACCION = new T_MAE_TIPO_INFRACCION_LN().prd_det_tipo_infraccion(o_MAE_TIPO_INFRACCION);

            }

            return PartialView("_TipoInfraccion", o_MAE_TIPO_INFRACCION);
        }


        public bool ValidaSaveTipoInfraccion(T_MAE_TIPO_INFRACCION oTipoInfraccion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoInfraccion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoInfraccion(T_MAE_TIPO_INFRACCION oTipoInfraccion)
        {

            var valido = ValidaSaveTipoInfraccion(oTipoInfraccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoInfraccion.FEC_REG = DateTime.Now;
                    oTipoInfraccion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoInfraccion.XID_TIPO_INFRACCION).Trim().Equals(string.Empty))
                    {
                        oTipoInfraccion.FEC_REG = Variables.FechaHoy;
                        oTipoInfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoInfraccion.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_INFRACCION_LN().prd_inserta_tipo_infrac(oTipoInfraccion);
                    }
                    else
                    {
                        oTipoInfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoInfraccion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_INFRACCION_LN().prd_actualiza_tipo_infrac(oTipoInfraccion);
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
