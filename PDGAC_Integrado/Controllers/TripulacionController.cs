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
    public class TripulacionController : Controller
    {
        //
        // GET: /Tripulacion/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TRIPULACION o_T_MAE_TRIPULACION = new T_MAE_TRIPULACION();

            return View(o_T_MAE_TRIPULACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTripulacion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TRIPULACION> l_MAE_TRIPULACION = new T_MAE_TRIPULACION_LN().prd_sel_pag_tripulacion(objDescripcion, page, pageSize);

            pageSize = l_MAE_TRIPULACION.Count == 0 ? 0 : l_MAE_TRIPULACION[0].TotalVirtual;

            return Json(new { l_MAE_TRIPULACION = l_MAE_TRIPULACION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Tripulacion(string Index = "")
        {
            T_MAE_TRIPULACION o_MAE_TRIPULACION = null;
            ViewBag.listaTipoFuncion = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TRIPULACION = new T_MAE_TRIPULACION();
                o_MAE_TRIPULACION.XID_TRIPULACION = Index;
                o_MAE_TRIPULACION.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TRIPULACION = new T_MAE_TRIPULACION();
                o_MAE_TRIPULACION.XID_TRIPULACION = Index;
                o_MAE_TRIPULACION = new T_MAE_TRIPULACION_LN().prd_det_Tripulacion(o_MAE_TRIPULACION);

            }

            return PartialView("_Tripulacion", o_MAE_TRIPULACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTripulacion(T_MAE_TRIPULACION objTripulacion)
        {

            //var valido = ValidaSaveFuncion(objFuncion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            //if (valido)
            //{
                try
                {
                    objTripulacion.FEC_REG = DateTime.Now;
                    objTripulacion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objTripulacion.XID_TRIPULACION).Trim().Equals(string.Empty))
                    {
                        objTripulacion.FEC_REG = Variables.FechaHoy;
                        objTripulacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTripulacion.FLG_ESTADO = true;
                        result = new T_MAE_TRIPULACION_LN().prd_inserta_Tripulacion(objTripulacion);
                    }
                    else
                    {
                        objTripulacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTripulacion.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TRIPULACION_LN().prd_actualiza_Tripulacion(objTripulacion);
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

            //}
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }



    }
}
