using Entidades;
using Entidades.Base;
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
    public class AsignaInspectorPAController : baseController
    {
        //
        // GET: /AsignaInspectorPA/
        
        [UserSystemAttribute]
        public ActionResult Index()
        {


            List<T_GENM_BANDEJA> l_GENM_ASIGINSPECTPA = new List<T_GENM_BANDEJA>();
            //Lista la Razón Social
            ComboRazonSocialPA();
            //Lista el Tipo de la Aeronave
            ComboTipoAeronavePA();
            //Lista el Tipo Servicio de la Aeronave
            ComboTipoServicioPA();
            //Lista el Tipo de Asignación la Aeronave
            ComboTipoAsignacion();
            return View(l_GENM_ASIGINSPECTPA);
            /*
            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaAsignaInspectorPA", l_GENM_ASIGINSPECTPA);
            }
            else
            {
                return View(l_GENM_ASIGINSPECTPA);
            }
             * */
        }

        [UserSystemAttribute]
        public JsonResult ListarAsigInspector(string objtxtRazonSocial, string objtxtMatricula, string objtxtSerie, string objfiltro_Tipo_Aeronave, string objfiltro_Tipo_Servicio, string objfiltro_Tipo_Asignacion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_BANDEJA> l_GENM_ASIGINSPECTPA = new T_GENM_BANDEJA_LN().prd_select_asigna_inspectores(objtxtRazonSocial, objtxtMatricula, objtxtSerie, objfiltro_Tipo_Aeronave, objfiltro_Tipo_Servicio, objfiltro_Tipo_Asignacion, page, pageSize);

            pageSize = l_GENM_ASIGINSPECTPA.Count == 0 ? 0 : l_GENM_ASIGINSPECTPA[0].TotalVirtual; 
            
            return Json(new { l_GENM_ASIGINSPECTPA = l_GENM_ASIGINSPECTPA, pageSize = pageSize });
        }
                
        private void ComboRazonSocialPA()
        {
            ViewBag.ListaPersonaJuridica = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_per_juridica();
        }
        private void ComboTipoAeronavePA()
        {
            List<T_MAE_TIPO_AERONAVE_PA> tipoaeronavepa = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();
            ViewBag.Listatipoaeronavepa = tipoaeronavepa;
        }
        
        private void ComboTipoServicioPA()
        {
            List<T_MAE_TIPO_SERVICIO_PA> tiposerviciopa = new T_MAE_TIPO_SERVICIO_PA_LN().prd_select_tipo_servicio_pa();
            ViewBag.Listatiposerviciopa = tiposerviciopa;
        }
        
        private void ComboTipoAsignacion()
        {
            List<T_MAE_TIPO_ASIGNACION> tipoasignacion = new T_MAE_TIPO_ASIGNACION_LN().prd_select_tipo_asignacion();
            ViewBag.Listatipoasignacion = tipoasignacion;
        }

        [UserSystemAttribute]
        public ActionResult Inspector(string IDASIGNAINSPECTOR = "")
        {
            return PartialView("Inspector", "");         
        }
        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAsignaInspectorPA(List<T_GENM_ASIG_INSPECCION_PA> objAsigInspeccion, List<T_GEND_ASIG_INSPECTOR_PA> objAsigInspector)
        {

            Dictionary<string, object> listaInspeccion = new Dictionary<string, object>();
            Dictionary<string, object> listaInspector = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                foreach (T_GENM_ASIG_INSPECCION_PA OBASIGINSPECCION in objAsigInspeccion)
                {
                    OBASIGINSPECCION.FEC_ACT = DateTime.Now;
                    OBASIGINSPECCION.FEC_REG = DateTime.Now;
                    OBASIGINSPECCION.FECHA_ASIGNACION = DateTime.Now;

                    OBASIGINSPECCION.FEC_REG = Variables.FechaHoy;
                    OBASIGINSPECCION.FEC_ACT = Variables.FechaHoy;
                    OBASIGINSPECCION.FECHA_ASIGNACION = Variables.FechaHoy;
                    OBASIGINSPECCION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBASIGINSPECCION.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    OBASIGINSPECCION.FLG_ESTADO = true;

                    listaInspeccion = new T_GENM_ASIG_INSPECCION_PA_LN().prd_inserta_asigna_inspeccion(OBASIGINSPECCION);
                   

                    foreach (T_GEND_ASIG_INSPECTOR_PA OBASIGINSPECTORPA in objAsigInspector)
                    {                        
                        OBASIGINSPECTORPA.FEC_ACT = DateTime.Now;
                        OBASIGINSPECTORPA.FEC_REG = DateTime.Now;

                        OBASIGINSPECTORPA.FEC_REG = Variables.FechaHoy;
                        OBASIGINSPECTORPA.FEC_ACT = Variables.FechaHoy;
                        OBASIGINSPECTORPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        OBASIGINSPECTORPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        OBASIGINSPECTORPA.FLG_ESTADO = true;
                        OBASIGINSPECTORPA.XIDASIGINSPECCIONPA = CShrapEncryption.EncryptString(listaInspeccion["Id_Asigna_Inspeccion"].ToString(), VariablesWeb.AuthKey);
                        
                        listaInspector = new T_GEND_ASIG_INSPECTOR_PA_LN().prd_inserta_asig_inspector(OBASIGINSPECTORPA);
                    }

                    
                    
                   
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

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarNewInspectores(string criterio)
        {
            string message = "";
                        
            criterio = "%" + criterio + "%";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_INSPECTOR_LN().prd_lista_inspectores(criterio);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ReasignarInspeccion(List<T_GENM_ASIG_INSPECCION_PA> objReasignarInspeccion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                foreach (T_GENM_ASIG_INSPECCION_PA OBREASIGNARINSPECCION in objReasignarInspeccion)
                {

                    result = new T_GENM_ASIG_INSPECCION_PA_LN().prd_reasignar_inspeccion(OBREASIGNARINSPECCION);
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
