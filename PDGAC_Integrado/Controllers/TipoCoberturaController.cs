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
    public class TipoCoberturaController : Controller
    {
        //
        // GET: /TipoCobertura/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_COBERTURA_SEGURO o_T_MAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO();

            return View(o_T_MAE_TIPO_COBERTURA_SEGURO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoCobertura(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_COBERTURA_SEGURO> l_MAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO_LN().prd_sel_pag_TipoCobertura(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_COBERTURA_SEGURO.Count == 0 ? 0 : l_MAE_TIPO_COBERTURA_SEGURO[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_COBERTURA_SEGURO = l_MAE_TIPO_COBERTURA_SEGURO, pageSize = pageSize });
        }


        [UserSystemAttribute]
        public ActionResult TipoCobertura(string Index = "")
        {
            T_MAE_TIPO_COBERTURA_SEGURO o_MAE_TIPO_COBERTURA_SEGURO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO();
                o_MAE_TIPO_COBERTURA_SEGURO.XTIPO_COBERTURA = Index;
                o_MAE_TIPO_COBERTURA_SEGURO.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO();
                o_MAE_TIPO_COBERTURA_SEGURO.XTIPO_COBERTURA = Index;
                o_MAE_TIPO_COBERTURA_SEGURO = new T_MAE_TIPO_COBERTURA_SEGURO_LN().prd_det_TipoCobertura(o_MAE_TIPO_COBERTURA_SEGURO);

            }

            return PartialView("_TipoCobertura", o_MAE_TIPO_COBERTURA_SEGURO);
        }

        public bool ValidaSaveTipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO oTipoCobertura)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoCobertura.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoCobertura(T_MAE_TIPO_COBERTURA_SEGURO oTipoCobertura)
        {

            var valido = ValidaSaveTipoCobertura(oTipoCobertura);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoCobertura.FEC_REG = DateTime.Now;
                    oTipoCobertura.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoCobertura.XTIPO_COBERTURA).Trim().Equals(string.Empty))
                    {
                        oTipoCobertura.FEC_REG = Variables.FechaHoy;
                        oTipoCobertura.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoCobertura.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_COBERTURA_SEGURO_LN().prd_inserta_TipoCobertura(oTipoCobertura);
                    }
                    else
                    {
                        oTipoCobertura.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoCobertura.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_COBERTURA_SEGURO_LN().prd_actualiza_TipoCobertura(oTipoCobertura);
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
