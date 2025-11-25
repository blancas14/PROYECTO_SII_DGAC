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
    public class TVencimientoPolizaController : Controller
    {
        //
        // GET: /TVencimientoPoliza/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_VENCIMIENTO_POLIZA o_T_MAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA();

            return View(o_T_MAE_TIPO_VENCIMIENTO_POLIZA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTVencimientoPoliza(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_VENCIMIENTO_POLIZA> l_MAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA_LN().prd_sel_pag_TipoVencPoliza(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_VENCIMIENTO_POLIZA.Count == 0 ? 0 : l_MAE_TIPO_VENCIMIENTO_POLIZA[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_VENCIMIENTO_POLIZA = l_MAE_TIPO_VENCIMIENTO_POLIZA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TVencimientoPoliza(string Index = "")
        {
            T_MAE_TIPO_VENCIMIENTO_POLIZA o_MAE_TIPO_VENCIMIENTO_POLIZA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA();
                o_MAE_TIPO_VENCIMIENTO_POLIZA.XTIPO_VENCIMIENTO_POLIZA = Index;
                o_MAE_TIPO_VENCIMIENTO_POLIZA.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA();
                o_MAE_TIPO_VENCIMIENTO_POLIZA.XTIPO_VENCIMIENTO_POLIZA = Index;
                o_MAE_TIPO_VENCIMIENTO_POLIZA = new T_MAE_TIPO_VENCIMIENTO_POLIZA_LN().prd_det_TipoVencPoliza(o_MAE_TIPO_VENCIMIENTO_POLIZA);

            }

            return PartialView("_TVencimientoPoliza", o_MAE_TIPO_VENCIMIENTO_POLIZA);
        }

        public bool ValidaSaveTVencimientoPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA oTVencimientoPoliza)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTVencimientoPoliza.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTVencimientoPoliza(T_MAE_TIPO_VENCIMIENTO_POLIZA oTVencimientoPoliza)
        {

            var valido = ValidaSaveTVencimientoPoliza(oTVencimientoPoliza);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTVencimientoPoliza.FEC_REG = DateTime.Now;
                    oTVencimientoPoliza.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTVencimientoPoliza.XTIPO_VENCIMIENTO_POLIZA).Trim().Equals(string.Empty))
                    {
                        oTVencimientoPoliza.FEC_REG = Variables.FechaHoy;
                        oTVencimientoPoliza.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTVencimientoPoliza.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_VENCIMIENTO_POLIZA_LN().prd_inserta_TipoVencPoliza(oTVencimientoPoliza);
                    }
                    else
                    {
                        oTVencimientoPoliza.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTVencimientoPoliza.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_VENCIMIENTO_POLIZA_LN().prd_actualiza_TipoVencPoliza(oTVencimientoPoliza);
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
