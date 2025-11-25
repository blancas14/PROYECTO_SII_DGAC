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
    public class TipoSancionController : Controller
    {
        //
        // GET: /TipoSancion/
        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_TIPO_SANCION o_T_MAE_TIPO_SANCION = new T_MAE_TIPO_SANCION();

            return View(o_T_MAE_TIPO_SANCION);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarTipoSancion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_SANCION> l_MAE_TIPO_SANCION = new T_MAE_TIPO_SANCION_LN().prd_sel_pag_tipo_sancion(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_SANCION.Count == 0 ? 0 : l_MAE_TIPO_SANCION[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_SANCION = l_MAE_TIPO_SANCION, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult TipoSancion(string Index = "")
        {
            T_MAE_TIPO_SANCION o_MAE_TIPO_SANCION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_SANCION = new T_MAE_TIPO_SANCION();
                o_MAE_TIPO_SANCION.XID_TIPO_SANCION = Index;
                o_MAE_TIPO_SANCION.FLG_ESTADO = true;
                o_MAE_TIPO_SANCION.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_TIPO_SANCION = new T_MAE_TIPO_SANCION();
                o_MAE_TIPO_SANCION.XID_TIPO_SANCION = Index;
                o_MAE_TIPO_SANCION = new T_MAE_TIPO_SANCION_LN().prd_det_tipo_sancion(o_MAE_TIPO_SANCION);

            }

            return PartialView("_TipoSancion", o_MAE_TIPO_SANCION);
        }

        public bool ValidaSaveTipoSancion(T_MAE_TIPO_SANCION oTipoSancion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoSancion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }


        public JsonResult SaveTipoSancion(T_MAE_TIPO_SANCION oTipoSancion)
        {

            var valido = ValidaSaveTipoSancion(oTipoSancion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoSancion.FEC_REG = DateTime.Now;
                    oTipoSancion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoSancion.XID_TIPO_SANCION).Trim().Equals(string.Empty))
                    {
                        oTipoSancion.FEC_REG = Variables.FechaHoy;
                        oTipoSancion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoSancion.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_SANCION_LN().prd_inserta_tipo_sancion(oTipoSancion);
                    }
                    else
                    {
                        oTipoSancion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoSancion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_SANCION_LN().prd_actualiza_tipo_sancion(oTipoSancion);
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
