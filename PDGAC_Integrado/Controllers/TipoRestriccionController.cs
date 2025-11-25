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
    public class TipoRestriccionController : Controller
    {
        //
        // GET: /TipoRestriccion/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult TipoRestriccion(string Index = "")
        {
            T_MAE_TIPO_RESTRICCION o_MAE_TIPO_RESTRICCION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION();
                o_MAE_TIPO_RESTRICCION.FLG_ESTADO = true;
                o_MAE_TIPO_RESTRICCION.XID_TIPO_RESTRICCION = Index;
            }
            else
            {
                o_MAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION();
                o_MAE_TIPO_RESTRICCION.XID_TIPO_RESTRICCION = Index;
                o_MAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION_LN().prd_det_tipo_restriccion(o_MAE_TIPO_RESTRICCION);

            }

            return PartialView("_EditarTipoRestriccion", o_MAE_TIPO_RESTRICCION);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoRestriccion(T_MAE_TIPO_RESTRICCION objTipoRestriccion)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoRestriccion.FEC_REG = DateTime.Now;
                objTipoRestriccion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoRestriccion.XID_TIPO_RESTRICCION).Trim().Equals(string.Empty))
                {
                    objTipoRestriccion.FEC_REG = Variables.FechaHoy;
                    objTipoRestriccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoRestriccion.FLG_ESTADO = true;
                    result = new T_MAE_TIPO_RESTRICCION_LN().prd_inserta_tipo_restriccion(objTipoRestriccion);
                }
                else
                {
                    objTipoRestriccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoRestriccion.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TIPO_RESTRICCION_LN().prd_actual_tipo_restriccion(objTipoRestriccion);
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
        public JsonResult ListarTipoRestriccion(string objDescripcion_esp, string objDescripcion_ing, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_RESTRICCION> l_MAE_TIPO_RESTRICCION = new T_MAE_TIPO_RESTRICCION_LN().prd_sel_pag_tipo_restriccion(objDescripcion_esp, objDescripcion_ing, page, pageSize);

            pageSize = l_MAE_TIPO_RESTRICCION.Count == 0 ? 0 : l_MAE_TIPO_RESTRICCION[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_RESTRICCION = l_MAE_TIPO_RESTRICCION, pageSize = pageSize });
        }

    }
}
