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
    public class TipoFuncionController : baseController
    {
        //
        // GET: /TipoFuncion/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_FUNCION o_T_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();

            return View(o_T_MAE_TIPO_FUNCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoFuncion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_FUNCION> l_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION_LN().prd_sel_pag_tipo_funcion(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_FUNCION.Count == 0 ? 0 : l_MAE_TIPO_FUNCION[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_FUNCION = l_MAE_TIPO_FUNCION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoFuncion(string Index = "")
        {
            T_MAE_TIPO_FUNCION o_MAE_TIPO_FUNCION = null;

            ViewBag.listaFuncion = new T_MAE_FUNCION_LN().prd_Tipo_funcion();
            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();
                o_MAE_TIPO_FUNCION.XID_TIPO_FUNCION = Index;
                o_MAE_TIPO_FUNCION.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION();
                o_MAE_TIPO_FUNCION.XID_TIPO_FUNCION = Index;
                o_MAE_TIPO_FUNCION = new T_MAE_TIPO_FUNCION_LN().prd_det_tipo_funcion(o_MAE_TIPO_FUNCION);

            }

            return PartialView("_TipoFuncion", o_MAE_TIPO_FUNCION);
        }

        public bool ValidaSaveTipoFuncion(T_MAE_TIPO_FUNCION oTipoFuncion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoFuncion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoFuncion(T_MAE_TIPO_FUNCION objTipoFuncion)
        {

            var valido = ValidaSaveTipoFuncion(objTipoFuncion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objTipoFuncion.FEC_REG = DateTime.Now;
                    objTipoFuncion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objTipoFuncion.XID_TIPO_FUNCION).Trim().Equals(string.Empty))
                    {
                        objTipoFuncion.FEC_REG = Variables.FechaHoy;
                        objTipoFuncion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipoFuncion.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_FUNCION_LN().prd_inserta_tipo_funcion(objTipoFuncion);
                    }
                    else
                    {
                        objTipoFuncion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipoFuncion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_FUNCION_LN().prd_actualiza_tipo_funcion(objTipoFuncion);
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
