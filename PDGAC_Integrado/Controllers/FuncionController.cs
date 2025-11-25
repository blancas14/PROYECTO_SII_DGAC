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
    public class FuncionController : Controller
    {

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_FUNCION o_T_MAE_FUNCION = new T_MAE_FUNCION();

            return View(o_T_MAE_FUNCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarFuncion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_FUNCION> l_MAE_FUNCION = new T_MAE_FUNCION_LN().prd_sel_pag_tipo_funcion(objDescripcion, page, pageSize);

            pageSize = l_MAE_FUNCION.Count == 0 ? 0 : l_MAE_FUNCION[0].TotalVirtual;

            return Json(new { l_MAE_FUNCION = l_MAE_FUNCION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Funcion(string Index = "")
        {
            T_MAE_FUNCION o_MAE_FUNCION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_FUNCION = new T_MAE_FUNCION();
                o_MAE_FUNCION.XID_FUNCION = Index;
                o_MAE_FUNCION.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_FUNCION = new T_MAE_FUNCION();
                o_MAE_FUNCION.XID_FUNCION = Index;
                o_MAE_FUNCION = new T_MAE_FUNCION_LN().prd_det_funcion(o_MAE_FUNCION);

            }

            return PartialView("_Funcion", o_MAE_FUNCION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveFuncion(T_MAE_FUNCION objFuncion)
        {

            var valido = ValidaSaveFuncion(objFuncion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objFuncion.FEC_REG = DateTime.Now;
                    objFuncion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objFuncion.XID_FUNCION).Trim().Equals(string.Empty))
                    {
                        objFuncion.FEC_REG = Variables.FechaHoy;
                        objFuncion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objFuncion.FLG_ESTADO = true;
                        result = new T_MAE_FUNCION_LN().prd_inserta_funcion(objFuncion);
                    }
                    else
                    {
                        objFuncion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objFuncion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_FUNCION_LN().prd_actualiza_funcion(objFuncion);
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

        public bool ValidaSaveFuncion(T_MAE_FUNCION oFuncion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oFuncion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (oFuncion.DESCRIPCION == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            if (oFuncion.SIGLA == null)
            {
                ModelState.AddModelError("SIGLA", "Debe Ingresar una Sigla");
            }
            
            return ModelState.IsValid;
        }

    }
}
