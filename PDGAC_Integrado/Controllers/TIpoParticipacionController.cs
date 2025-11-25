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
    public class TIpoParticipacionController : Controller
    {
        public ActionResult Index()
        {
            T_GENM_TIPO_PARTICIPACION o_T_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION();

            return View(o_T_GENM_TIPO_PARTICIPACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Listar_TipoParticipacion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_TIPO_PARTICIPACION> l_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_SEL_PAG_TIPO_PARTICIPACION(objDescripcion, page, pageSize);

            pageSize = l_GENM_TIPO_PARTICIPACION.Count == 0 ? 0 : l_GENM_TIPO_PARTICIPACION[0].TotalVirtual;

            return Json(new { l_GENM_TIPO_PARTICIPACION = l_GENM_TIPO_PARTICIPACION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoParticipacion(string Index = "")
        {
            T_GENM_TIPO_PARTICIPACION o_GENM_TIPO_PARTICIPACION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION();
                o_GENM_TIPO_PARTICIPACION.XID_TIPO_PARTICIPACION = Index;
                o_GENM_TIPO_PARTICIPACION.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION();
                o_GENM_TIPO_PARTICIPACION.XID_TIPO_PARTICIPACION = Index;
                o_GENM_TIPO_PARTICIPACION = new T_GENM_TIPO_PARTICIPACION_LN().PRD_DET_TIPO_PARTICIPA(o_GENM_TIPO_PARTICIPACION);

            }

            return PartialView("_TipoParticipacion", o_GENM_TIPO_PARTICIPACION);
        }

        public bool ValidaSaveTipoParticipacion(T_GENM_TIPO_PARTICIPACION oParticipacion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oParticipacion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoParticipacion(T_GENM_TIPO_PARTICIPACION oParticipacion)
        {

            var valido = ValidaSaveTipoParticipacion(oParticipacion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oParticipacion.FEC_REG = DateTime.Now;
                    oParticipacion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oParticipacion.XID_TIPO_PARTICIPACION).Trim().Equals(string.Empty))
                    {
                        oParticipacion.FEC_REG = Variables.FechaHoy;
                        oParticipacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oParticipacion.FLG_ESTADO = true;
                        result = new T_GENM_TIPO_PARTICIPACION_LN().PRD_INSERT_TIPO_PARTICIPA(oParticipacion);
                    }
                    else
                    {
                        oParticipacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oParticipacion.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_TIPO_PARTICIPACION_LN().PRD_UPDATE_TIPO_PARTICIPA(oParticipacion);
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
