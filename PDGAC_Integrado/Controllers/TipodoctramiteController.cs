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
    public class TipodoctramiteController : Controller
    {
        //
        // GET: /Tipodoctramite/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_DOC_TRAMITE o_T_MAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE();
            
            return View(o_T_MAE_TIPO_DOC_TRAMITE);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoDocTramite(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_DOC_TRAMITE> l_MAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_DOC_TRAMITE.Count == 0 ? 0 : l_MAE_TIPO_DOC_TRAMITE[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_DOC_TRAMITE = l_MAE_TIPO_DOC_TRAMITE, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoTramite(string Index = "")
        {
            T_MAE_TIPO_DOC_TRAMITE o_MAE_TIPO_DOC_TRAMITE = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE();
                o_MAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE = Index;
                o_MAE_TIPO_DOC_TRAMITE.FLG_ESTADO = true;
                o_MAE_TIPO_DOC_TRAMITE.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE();
                o_MAE_TIPO_DOC_TRAMITE.XID_TIPO_DOC_TRAMITE = Index;
                o_MAE_TIPO_DOC_TRAMITE = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_det_Tipo_Doc_Tramite(o_MAE_TIPO_DOC_TRAMITE);

            }

            return PartialView("_TipoDocTramite", o_MAE_TIPO_DOC_TRAMITE);
        }

        public bool ValidaSaveTipodocTramite(T_MAE_TIPO_DOC_TRAMITE oTipoDocTramite)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oTipoDocTramite.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveTipodocTramite(T_MAE_TIPO_DOC_TRAMITE objTipodocTramite)
        {

            var valido = ValidaSaveTipodocTramite(objTipodocTramite);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objTipodocTramite.FEC_REG = DateTime.Now;
                    objTipodocTramite.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objTipodocTramite.XID_TIPO_DOC_TRAMITE).Trim().Equals(string.Empty))
                    {
                        objTipodocTramite.FEC_REG = Variables.FechaHoy;
                        objTipodocTramite.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipodocTramite.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_inserta_Tipo_Doc_Tramite(objTipodocTramite);
                    }
                    else
                    {
                        objTipodocTramite.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipodocTramite.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_actualiza_Tipo_Doc_Tramite(objTipodocTramite);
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
