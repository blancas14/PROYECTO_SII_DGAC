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
    public class TipoInfractorController : Controller
    {
        //
        // GET: /TipoInfractor/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_INFRACTOR o_T_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();

            return View(o_T_MAE_TIPO_INFRACTOR);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoInfractor(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_INFRACTOR> l_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR_LN().prd_sel_pag_tipo_infractor(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_INFRACTOR.Count == 0 ? 0 : l_MAE_TIPO_INFRACTOR[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_INFRACTOR = l_MAE_TIPO_INFRACTOR, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoInfractor(string Index = "")
        {
            T_MAE_TIPO_INFRACTOR o_MAE_TIPO_INFRACTOR = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                o_MAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR = Index;
                o_MAE_TIPO_INFRACTOR.FLG_ESTADO = true;
                o_MAE_TIPO_INFRACTOR.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR();
                o_MAE_TIPO_INFRACTOR.XID_TIPO_INFRACTOR = Index;
                o_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR_LN().prd_det_tipo_infractor(o_MAE_TIPO_INFRACTOR);

            }

            return PartialView("_Tipoinfractor", o_MAE_TIPO_INFRACTOR);
        }

        public bool ValidaSaveTipoInfractor(T_MAE_TIPO_INFRACTOR oTipoInfractor)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoInfractor.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoInfractor(T_MAE_TIPO_INFRACTOR oTipoInfractor)
        {

            var valido = ValidaSaveTipoInfractor(oTipoInfractor);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoInfractor.FEC_REG = DateTime.Now;
                    oTipoInfractor.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoInfractor.XID_TIPO_INFRACTOR).Trim().Equals(string.Empty))
                    {
                        oTipoInfractor.FEC_REG = Variables.FechaHoy;
                        oTipoInfractor.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoInfractor.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_INFRACTOR_LN().prd_inserta_tipo_infractor(oTipoInfractor);
                    }
                    else
                    {
                        oTipoInfractor.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoInfractor.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_INFRACTOR_LN().prd_actualiza_tipo_infractor(oTipoInfractor);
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
