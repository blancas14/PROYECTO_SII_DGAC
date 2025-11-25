using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class DiscrepCritiCoordiController : baseController
    {
        //
        // GET: /DiscrepanciaCriticidadCoordinacion/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GEND_DISCREP_CRI_COORDI_DS o_T_GEND_DISCREP_CRI_COORDI_DS = new T_GEND_DISCREP_CRI_COORDI_DS();
                        
            ViewBag.Listacoordinaiontecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();
            ViewBag.ListaCriticidad = new T_MAE_DISCREP_CRITICIDAD_DS_LN().prd_sel_discrep_criticidad_ds();

            return View(o_T_GEND_DISCREP_CRI_COORDI_DS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarDiscrepCritiCoordi(string objCoordinacionTecnica, string objCriticidad, int page = 0, int pageSize = 10)
        {
            List<T_GEND_DISCREP_CRI_COORDI_DS> l_T_GEND_DISCREP_CRI_COORDI_DS = new T_GEND_DISCREP_CRI_COORDI_DS_LN().prd_sel_pag_criti_coordi_ds(objCoordinacionTecnica, objCriticidad, page, pageSize);
            pageSize = l_T_GEND_DISCREP_CRI_COORDI_DS.Count == 0 ? 0 : l_T_GEND_DISCREP_CRI_COORDI_DS[0].TotalVirtual;

            return Json(new { l_T_GEND_DISCREP_CRI_COORDI_DS = l_T_GEND_DISCREP_CRI_COORDI_DS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult DiscrepCritiCoordi(string Index = "")
        {
            T_GEND_DISCREP_CRI_COORDI_DS o_GEND_DISCREP_CRI_COORDI_DS = null;

            ViewBag.Listacoordinaiontecnica = new T_GENM_COORDINACION_TECNICA_LN().prd_select_coordinacion2();
            ViewBag.ListaCriticidad = new T_MAE_DISCREP_CRITICIDAD_DS_LN().prd_sel_discrep_criticidad_ds();


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GEND_DISCREP_CRI_COORDI_DS = new T_GEND_DISCREP_CRI_COORDI_DS();
                o_GEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRI_COORDI_DS = Index;
            }
            else
            {
                o_GEND_DISCREP_CRI_COORDI_DS = new T_GEND_DISCREP_CRI_COORDI_DS();
                o_GEND_DISCREP_CRI_COORDI_DS.XID_DISCREP_CRI_COORDI_DS = Index;
                o_GEND_DISCREP_CRI_COORDI_DS = new T_GEND_DISCREP_CRI_COORDI_DS_LN().prd_select_criti_coordi_ds(o_GEND_DISCREP_CRI_COORDI_DS);

            }

            return PartialView("DiscrepCritiCoordi", o_GEND_DISCREP_CRI_COORDI_DS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDiscrepCritiCoordi(T_GEND_DISCREP_CRI_COORDI_DS objDiscrepCriCoordi)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objDiscrepCriCoordi.FEC_REG = DateTime.Now;
                objDiscrepCriCoordi.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDiscrepCriCoordi.XID_DISCREP_CRI_COORDI_DS).Trim().Equals(string.Empty))
                {
                    objDiscrepCriCoordi.FEC_REG = Variables.FechaHoy;
                    objDiscrepCriCoordi.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_DISCREP_CRI_COORDI_DS_LN().prd_inserta_criti_coordi_ds(objDiscrepCriCoordi);
                }
                else
                {
                    objDiscrepCriCoordi.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDiscrepCriCoordi.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISCREP_CRI_COORDI_DS_LN().prd_actua_criti_coordi_ds(objDiscrepCriCoordi);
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
