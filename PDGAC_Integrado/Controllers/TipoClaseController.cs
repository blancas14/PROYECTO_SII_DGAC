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
    public class TipoClaseController : Controller
    {
        //
        // GET: /TipoClase/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoCLase(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_CLASE> l_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE_LN().prd_sel_pag_tipo_clase(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_CLASE.Count == 0 ? 0 : l_MAE_TIPO_CLASE[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_CLASE = l_MAE_TIPO_CLASE, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoClase(string Index = "")
        {
            T_MAE_TIPO_CLASE o_MAE_TIPO_CLASE = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                o_MAE_TIPO_CLASE.XID_TIPO_CLASE = Index;
                o_MAE_TIPO_CLASE.FLG_ESTADO = true;
                o_MAE_TIPO_CLASE.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE();
                o_MAE_TIPO_CLASE.XID_TIPO_CLASE = Index;
                o_MAE_TIPO_CLASE = new T_MAE_TIPO_CLASE_LN().prd_det_tipo_clase(o_MAE_TIPO_CLASE);

            }

            return PartialView("_EditarTipoClase", o_MAE_TIPO_CLASE);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoClase(T_MAE_TIPO_CLASE objTipoClase)
        {

            

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
                try
                {
                    objTipoClase.FEC_REG = DateTime.Now;
                    objTipoClase.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objTipoClase.XID_TIPO_CLASE).Trim().Equals(string.Empty))
                    {
                        objTipoClase.FEC_REG = Variables.FechaHoy;
                        objTipoClase.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipoClase.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_CLASE_LN().prd_inserta_tipo_clase(objTipoClase);
                    }
                    else
                    {
                        objTipoClase.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipoClase.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_CLASE_LN().prd_actualiza_Tipo_clase(objTipoClase);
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
