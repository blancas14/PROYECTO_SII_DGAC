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
    [UserSystemAttribute]
    public class TipoModalidadController : Controller
    {
        public ActionResult Index()
        {
            T_GENM_TIPO_MODALIDAD o_T_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD();

            return View(o_T_GENM_TIPO_MODALIDAD);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Listar_TipoModalidad(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_TIPO_MODALIDAD> l_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_SEL_PAG_TIPO_MODALIDAD(objDescripcion, page, pageSize);

            pageSize = l_GENM_TIPO_MODALIDAD.Count == 0 ? 0 : l_GENM_TIPO_MODALIDAD[0].TotalVirtual;

            return Json(new { l_GENM_TIPO_MODALIDAD = l_GENM_TIPO_MODALIDAD, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoModalidad(string Index = "")
        {
            T_GENM_TIPO_MODALIDAD o_GENM_TIPO_MODALIDAD = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD();
                o_GENM_TIPO_MODALIDAD.XID_TIPO_MODALIDAD = Index;
                o_GENM_TIPO_MODALIDAD.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD();
                o_GENM_TIPO_MODALIDAD.XID_TIPO_MODALIDAD = Index;
                o_GENM_TIPO_MODALIDAD = new T_GENM_TIPO_MODALIDAD_LN().PRD_DET_TIPO_MODALIDAD(o_GENM_TIPO_MODALIDAD);

            }

            return PartialView("_TipoModalidad", o_GENM_TIPO_MODALIDAD);
        }

        public bool ValidaSaveTipoModalidad(T_GENM_TIPO_MODALIDAD oTipoModalidad)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoModalidad.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoModalidad(T_GENM_TIPO_MODALIDAD oTipoModalidad)
        {

            var valido = ValidaSaveTipoModalidad(oTipoModalidad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoModalidad.FEC_REG = DateTime.Now;
                    oTipoModalidad.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoModalidad.XID_TIPO_MODALIDAD).Trim().Equals(string.Empty))
                    {
                        oTipoModalidad.FEC_REG = Variables.FechaHoy;
                        oTipoModalidad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoModalidad.FLG_ESTADO = true;
                        result = new T_GENM_TIPO_MODALIDAD_LN().PRD_INSERT_TIPO_MODALIDAD(oTipoModalidad);
                    }
                    else
                    {
                        oTipoModalidad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoModalidad.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_TIPO_MODALIDAD_LN().PRD_UPDATE_TIPO_MODALIDAD(oTipoModalidad);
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
