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
    public class TipoOcurrenciaController : Controller
    {
        //
        // GET: /TipoOcurrencia/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_OCURRENCIA_RAI o_T_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI();
            return View(o_T_MAE_TIPO_OCURRENCIA_RAI);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoOcurrencia(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_OCURRENCIA_RAI> l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_sel_pag_TipoOcurrecia(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_OCURRENCIA_RAI.Count == 0 ? 0 : l_MAE_TIPO_OCURRENCIA_RAI[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_OCURRENCIA_RAI = l_MAE_TIPO_OCURRENCIA_RAI, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoOcurrencia(string Index = "")
        {
            T_MAE_TIPO_OCURRENCIA_RAI l_MAE_TIPO_OCURRENCIA_RAI = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI();
                l_MAE_TIPO_OCURRENCIA_RAI.XID_TIPO_OCURRENCIA_RAI = Index;
                l_MAE_TIPO_OCURRENCIA_RAI.FLG_ESTADO = true;
                l_MAE_TIPO_OCURRENCIA_RAI.FLG_EDITAR = true;
            }
            else
            {
                l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI();
                l_MAE_TIPO_OCURRENCIA_RAI.XID_TIPO_OCURRENCIA_RAI = Index;
                l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_det_TipoOcurrencia(l_MAE_TIPO_OCURRENCIA_RAI);

            }

            return PartialView("_TipoOcurrencia", l_MAE_TIPO_OCURRENCIA_RAI);
        }

        public bool ValidaSaveTipoOcurrencia(T_MAE_TIPO_OCURRENCIA_RAI oTipoOcurrencia)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoOcurrencia.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipoOcurrencia(T_MAE_TIPO_OCURRENCIA_RAI oTipoOcurrencia)
        {

            var valido = ValidaSaveTipoOcurrencia(oTipoOcurrencia);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoOcurrencia.FEC_REG = DateTime.Now;
                    oTipoOcurrencia.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoOcurrencia.XID_TIPO_OCURRENCIA_RAI).Trim().Equals(string.Empty))
                    {
                        oTipoOcurrencia.FEC_REG = Variables.FechaHoy;
                        oTipoOcurrencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoOcurrencia.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_inserta_TipoOcurrencia(oTipoOcurrencia);
                    }
                    else
                    {
                        oTipoOcurrencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoOcurrencia.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_actualiza_TipoOcurrencia(oTipoOcurrencia);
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

        [UserSystemAttribute]
        public ActionResult AddTipoOcurrencia(string Index = "")
        {
            T_MAE_TIPO_OCURRENCIA_RAI l_MAE_TIPO_OCURRENCIA_RAI = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI();
                l_MAE_TIPO_OCURRENCIA_RAI.XID_TIPO_OCURRENCIA_RAI = Index;
                l_MAE_TIPO_OCURRENCIA_RAI.FLG_ESTADO = true;
                l_MAE_TIPO_OCURRENCIA_RAI.FLG_EDITAR = true;
            }
            else
            {
                l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI();
                l_MAE_TIPO_OCURRENCIA_RAI.XID_TIPO_OCURRENCIA_RAI = Index;
                l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_det_TipoOcurrencia(l_MAE_TIPO_OCURRENCIA_RAI);

            }

            return PartialView("AddTipoOcurrencia", l_MAE_TIPO_OCURRENCIA_RAI);
        }

        public JsonResult SaveAddTipoOcurrencia(T_MAE_TIPO_OCURRENCIA_RAI oTipoOcurrencia)
        {

            var valido = ValidaSaveTipoOcurrencia(oTipoOcurrencia);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oTipoOcurrencia.FEC_REG = DateTime.Now;
                    oTipoOcurrencia.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oTipoOcurrencia.XID_TIPO_OCURRENCIA_RAI).Trim().Equals(string.Empty))
                    {
                        oTipoOcurrencia.FEC_REG = Variables.FechaHoy;
                        oTipoOcurrencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oTipoOcurrencia.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_inserta_TipoOcurrencia(oTipoOcurrencia);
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
                
        public JsonResult GetTiposOcurrencia()
        {
            List<T_MAE_TIPO_OCURRENCIA_RAI> l_MAE_TIPO_OCURRENCIA_RAI = new T_MAE_TIPO_OCURRENCIA_RAI_LN().prd_sel_pag_TipoOcurrecia("", 1, int.MaxValue).Where(p => p.FLG_ESTADO == true).ToList();

            return Json(new { l_MAE_TIPO_OCURRENCIA_RAI = l_MAE_TIPO_OCURRENCIA_RAI }, JsonRequestBehavior.AllowGet);
        }


    }
}
