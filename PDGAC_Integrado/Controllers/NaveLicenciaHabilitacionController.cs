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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class NaveLicenciaHabilitacionController : baseController
    {
        //
        // GET: /NaveLicenciaHabilitacion/
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult NaveLicenciaHabilitacion(string Index)
        {

            T_MAE_TIPO_AERONAVE_MODELO o_MAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_sel_tipo_aero_modelo(Index);

            T_GEND_NAVE_LIC_HAB o_T_GEND_NAVE_LIC_HAB = new T_GEND_NAVE_LIC_HAB();
            o_T_GEND_NAVE_LIC_HAB.DES_AERONAVE = o_MAE_TIPO_AERONAVE_MODELO.DESCRIPCION;
            o_T_GEND_NAVE_LIC_HAB.XID_TIPO_AERONAVE_MODELO = Index;

            ViewBag.ListaTipoTripulacion = new T_MAE_TRIPULACION_LN().prd_select_tipo_tripulacion();
            ViewBag.ListaTipoLicencia = new List<T_MAE_TIPO_LICENCIA>();
            ViewBag.ListaTipoHabilitacionLic = new List<T_MAE_TIPO_HABILITACION_LIC>();

            return PartialView("NaveLicenciaHabilitacion", o_T_GEND_NAVE_LIC_HAB);
        }
        
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoLicencia(string Index)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');

                List<T_MAE_TIPO_LICENCIA> l_T_MAE_TIPO_LICENCIA = new List<T_MAE_TIPO_LICENCIA>();

                l_T_MAE_TIPO_LICENCIA = new T_GEND_NAVE_LIC_HAB_LN().prd_sel_tip_fun_tip_lic(ArrayIndex[2]);
                
                return Json(new
                {
                    rpta = true,
                    data = l_T_MAE_TIPO_LICENCIA
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTipoHabilitacion(string Index)
        {
            try
            {
               
                List<T_MAE_TIPO_HABILITACION_LIC> l_T_MAE_TIPO_HABILITACION_LIC = new List<T_MAE_TIPO_HABILITACION_LIC>();

                l_T_MAE_TIPO_HABILITACION_LIC = new T_GEND_NAVE_LIC_HAB_LN().prd_sel_tip_lic_tip_hab(Index);

                return Json(new
                {
                    rpta = true,
                    data = l_T_MAE_TIPO_HABILITACION_LIC
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveNaveLicenciaHabilitacion(T_GEND_NAVE_LIC_HAB objNaveLicHab)
        {            
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {

                string[] ArrayTipoTripulacion = objNaveLicHab.XID_TIPO_TRIPULACION.Split('^');
                objNaveLicHab.XID_TIPO_TRIPULACION = ArrayTipoTripulacion[0];                                

                objNaveLicHab.FEC_REG = Variables.FechaHoy;
                objNaveLicHab.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objNaveLicHab.FLG_ESTADO = true;


                if (DataUtil.NullString(objNaveLicHab.XID_NAVE_LIC_HAB).Trim().Equals(string.Empty))
                {
                    result = new T_GEND_NAVE_LIC_HAB_LN().prd_inserta_nave_lic_hab(objNaveLicHab);
                }
                else
                {
                    //result = new T_GEND_NAVE_LIC_HAB_LN().prd_inserta_docu_discrep_base(objNaveLicHab);
                }
                if (!(bool)result["flag"])
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarNaveLicenciaHabilitacion(string objAeronave_Modelo, int page = 1, int pageSize = 5)
        {
            List<T_GEND_NAVE_LIC_HAB> l_T_GEND_NAVE_LIC_HAB = new T_GEND_NAVE_LIC_HAB_LN().prd_sel_pag_nave_lic_hab(objAeronave_Modelo, page, pageSize);
            pageSize = l_T_GEND_NAVE_LIC_HAB.Count == 0 ? 0 : l_T_GEND_NAVE_LIC_HAB[0].TotalVirtual;

            return Json(new { l_T_GEND_NAVE_LIC_HAB = l_T_GEND_NAVE_LIC_HAB, pageSize = pageSize });
        }
        /*
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult CargarNaveLicenciaHabilitacion(string ObjIdNaveLicenciaHabilitacion)
        {
            List<T_GEND_NAVE_LIC_HAB> l_CargarNaveLicenciaHabilitacion = new T_GEND_NAVE_LIC_HAB_LN().prd_select_docu_discrepancia(ObjIdDocumentoDiscrepancia);

            return Json(new { l_CargarNaveLicenciaHabilitacion = l_CargarNaveLicenciaHabilitacion }, JsonRequestBehavior.AllowGet);
        }
        */
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarNaveLicenciaHabilitacion(T_GEND_NAVE_LIC_HAB objNaveLicHab)
        {
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                                
                objNaveLicHab.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objNaveLicHab.FEC_ACT = Variables.FechaHoy;                
                
                if (!DataUtil.NullString(objNaveLicHab.XID_NAVE_LIC_HAB).Trim().Equals(string.Empty))
                {
                    result = new T_GEND_NAVE_LIC_HAB_LN().prd_actual_flg_nave_lic_hab(objNaveLicHab);
                }
                if (!(bool)result["flag"])
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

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
        
    }
}
