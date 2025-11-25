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
    [UserSystem]
    public class VinculoLaboralController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_cb_tipo_documento();

            return View();
        }

        public JsonResult ListarPersonalAeronautico(string objTipoDocumento, string objNumeroDocumento, string objApellidos, string objNombres, int page = 0, int pagesize = 10)
        {
            List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_pag_personal_aeronautico(objTipoDocumento, objNumeroDocumento, objApellidos, objNombres, page, pagesize);

            pagesize = l_GENM_PERSONAL_AERONAUTICO.Count == 0 ? 0 : l_GENM_PERSONAL_AERONAUTICO[0].TotalVirtual;

            return Json(new { l_GENM_PERSONAL_AERONAUTICO = l_GENM_PERSONAL_AERONAUTICO, pageSize = pagesize });
        }

        //
        // GET: /VinculoLaboral/
        public ActionResult IndexVinculoLaboral(string XID_PERSONAL_AERONAUTICO)
        {
            T_GEND_VINCULO_LABORAL_PJ_PA T_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
            T_GENM_PERSONAL_AERONAUTICO T_GENM_PERSONAL = new T_GENM_PERSONAL_AERONAUTICO();

            T_GENM_PERSONAL = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);
            T_VINCULO_LABORAL_PJ_PA.TITULO = "Vínculo Laboral: " + T_GENM_PERSONAL.NOMBRE_COMPLETO + " (CÓDIGO: " + T_GENM_PERSONAL.ID_PERSONAL_AERONAUTICO + ")";
            T_VINCULO_LABORAL_PJ_PA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;

            return View(T_VINCULO_LABORAL_PJ_PA);
        }

        public ActionResult VinculoLaboral(string Id_Personal_Aeronautico = "",string Index = "")
        {
            T_GEND_VINCULO_LABORAL_PJ_PA o_GEND_VINCULO_LABORAL_PJ_PA = null;

            ViewBag.listaEmpresa = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_select_Persona_Juridica();
            ViewBag.listaFuncion = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {                      
                o_GEND_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
                o_GEND_VINCULO_LABORAL_PJ_PA.FLG_ESTADO = true;
                o_GEND_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA = Index;
                o_GEND_VINCULO_LABORAL_PJ_PA.XID_PERSONAL_AERONAUTICO = Id_Personal_Aeronautico;
            }
            else
            {
                o_GEND_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
                o_GEND_VINCULO_LABORAL_PJ_PA.XID_VINCULO_LABORAL_PJ_PA = Index;
                o_GEND_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_det_Vinculo_Laboral(o_GEND_VINCULO_LABORAL_PJ_PA);

            }

            return PartialView("EditarVinculoLaboral", o_GEND_VINCULO_LABORAL_PJ_PA);
        }

        [HttpPost]
        public JsonResult SaveVinculoLaboral(T_GEND_VINCULO_LABORAL_PJ_PA objVinculoLaboral)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objVinculoLaboral.FEC_REG = DateTime.Now;
                objVinculoLaboral.FEC_ACT = DateTime.Now;
                objVinculoLaboral.FLG_ESTADO = true;

                if (DataUtil.NullString(objVinculoLaboral.XID_VINCULO_LABORAL_PJ_PA).Trim().Equals(string.Empty))
                {                    
                    objVinculoLaboral.FEC_REG = Variables.FechaHoy;
                    objVinculoLaboral.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_inserta_Vinculo_Laboral(objVinculoLaboral);
                }
                else
                {
                    objVinculoLaboral.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objVinculoLaboral.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_act_Vinculo_Laboral(objVinculoLaboral);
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

        [HttpPost]
        public JsonResult ListarVincunloLaboral(string objId_Personal_Aeronautico, int page = 0, int pageSize = 10)
        {
            List<T_GEND_VINCULO_LABORAL_PJ_PA> l_GEND_PERSONAL_AERONAUTICO = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_sel_pag_Vinculo_Laboral(objId_Personal_Aeronautico, page, pageSize);

            pageSize = l_GEND_PERSONAL_AERONAUTICO.Count == 0 ? 0 : l_GEND_PERSONAL_AERONAUTICO[0].TotalVirtual;

            return Json(new { l_GEND_PERSONAL_AERONAUTICO = l_GEND_PERSONAL_AERONAUTICO, pageSize = pageSize });
        }

        [HttpPost]
        public JsonResult ListarVincunloLaboral_Licencia(string objId_Personal_Aeronautico, int page = 0, int pageSize = 10)
        {
            List<T_GEND_VINCULO_LABORAL_PJ_PA> l_GEND_PERSONAL_AERONAUTICO = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_sel_pag_Vinculo_Laboral_Licencia(objId_Personal_Aeronautico, page, pageSize);

            pageSize = l_GEND_PERSONAL_AERONAUTICO.Count == 0 ? 0 : l_GEND_PERSONAL_AERONAUTICO[0].TotalVirtual;

            return Json(new { l_GEND_PERSONAL_AERONAUTICO = l_GEND_PERSONAL_AERONAUTICO, pageSize = pageSize });
        }

        /**
         * Extranet DGAC
         */

        [AjaxOnly]
        public JsonResult TestConnection()
        {
            return Json(DateTime.Now.ToString(), JsonRequestBehavior.AllowGet);
        }

        public ActionResult VinculoLaboralPorEmpresa() 
        {
            T_GEND_VINCULO_LABORAL_PJ_PA obj_PERSONA_JURIDICA = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_det_vinculo_laboral(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);

            return View(obj_PERSONA_JURIDICA);
        }

        [HttpPost]
        public JsonResult ListarVincunloLaboralExtranet(T_GEND_VINCULO_LABORAL_PJ_PA oT_Genm_Vinculo_Laboral, int page = 0, int pageSize = 10)
        {
            List<T_GEND_VINCULO_LABORAL_PJ_PA> T_Genm_Vinculo_Laboral = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_pagina_vinculo_laboral(oT_Genm_Vinculo_Laboral, page, pageSize);

            int Total = T_Genm_Vinculo_Laboral.Count == 0 ? 0 : T_Genm_Vinculo_Laboral[0].TotalVirtual;

            return Json(new { T_Genm_Vinculo_Laboral = T_Genm_Vinculo_Laboral, Total = Total });
        }

        public JsonResult EliminarVinculoLaboral(string Id_Vinculo_Laboral)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_VINCULO_LABORAL_PJ_PA objVinculoLaboral = new T_GEND_VINCULO_LABORAL_PJ_PA();

                objVinculoLaboral.XID_VINCULO_LABORAL_PJ_PA = Id_Vinculo_Laboral;
                objVinculoLaboral.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objVinculoLaboral.FEC_ACT = Variables.FechaHoy;

                result = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_EliminarVinculoLaboral(objVinculoLaboral);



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

        public ActionResult ResumenVinculoLaboral(string XID_PERSONAL_AERONAUTICO)
        {
            T_GEND_VINCULO_LABORAL_PJ_PA T_VINCULO_LABORAL_PJ_PA = new T_GEND_VINCULO_LABORAL_PJ_PA();
            T_GENM_PERSONAL_AERONAUTICO T_GENM_PERSONAL = new T_GENM_PERSONAL_AERONAUTICO();

            T_GENM_PERSONAL = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);
            T_VINCULO_LABORAL_PJ_PA.TITULO = "Vínculo Laboral: " + T_GENM_PERSONAL.NOMBRE_COMPLETO + " (CÓDIGO: " + T_GENM_PERSONAL.ID_PERSONAL_AERONAUTICO + ")";
            T_VINCULO_LABORAL_PJ_PA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;

            return View(T_VINCULO_LABORAL_PJ_PA);
        }
    }
}
