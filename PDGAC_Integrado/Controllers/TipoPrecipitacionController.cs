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
    public class TipoPrecipitacionController : baseController
    {
        //
        // GET: /TipoPrecipitacion/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_PRECIPITACION o_Precipitacion = new T_MAE_TIPO_PRECIPITACION();
            return View(o_Precipitacion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaPrecipitacion(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_PRECIPITACION> l_Lista_Precipitacion = new T_MAE_TIPO_PRECIPITACION_LN().prd_pag_tipo_precipitacion(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Precipitacion.Count == 0 ? 0 : l_Lista_Precipitacion[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Precipitacion, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult Precipitacion(string Index = "")
        {
            T_MAE_TIPO_PRECIPITACION o_Precipitacion = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Precipitacion = new T_MAE_TIPO_PRECIPITACION();
                o_Precipitacion.XID_TIPO_PRECIPITACION = Index;
                o_Precipitacion.FLG_ESTADO = true;
            }
            else
            {
                o_Precipitacion = new T_MAE_TIPO_PRECIPITACION();
                o_Precipitacion.XID_TIPO_PRECIPITACION = Index;
                o_Precipitacion = new T_MAE_TIPO_PRECIPITACION_LN().prd_det_tipo_precipitacion(o_Precipitacion);
            }

            return PartialView(o_Precipitacion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePrecipitacion(T_MAE_TIPO_PRECIPITACION objPrecipitacion)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objPrecipitacion.FEC_REG = DateTime.Now;
                objPrecipitacion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objPrecipitacion.XID_TIPO_PRECIPITACION).Trim().Equals(string.Empty))
                {
                    objPrecipitacion.FEC_REG = Variables.FechaHoy;
                    objPrecipitacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_TIPO_PRECIPITACION_LN().prd_inserta_tipo_precipita(objPrecipitacion);
                }
                else
                {
                    objPrecipitacion.FEC_ACT = Variables.FechaHoy;
                    objPrecipitacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_TIPO_PRECIPITACION_LN().prd_actualiza_tipo_precipita(objPrecipitacion);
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

    }
}
