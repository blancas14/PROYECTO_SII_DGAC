using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ConsultaBandejaInspectorPAController : baseController
    {
        //
        // GET: /ConsultaBandejaInspector/
        

        [UserSystemAttribute]
        public ActionResult Index(string txtRazonSocial = "", string txtMatricula = "", string txtSerie = "", string filtro_Tipo_Aeronave = "", string filtro_Tipo_Servicio = "", string filtro_Inspeccion = "", string btnBuscar = "")
        {


            List<T_GENM_DATOS_INSPECCION_PA> l_GENM_CONSULBANDEJAINSPECTOR = new List<T_GENM_DATOS_INSPECCION_PA>();
            //Lista el Tipo de Aeronave
            ComboTipoAeronavePA();
            //Lista el Tipo de Servicio de la Aeronave
            ComboTipoServicioPA();
            //Lista el Tipo de Registro de Inspeccion
            ComboInspeccion();
            //Lista la Razon Social
            ComboRazonSocialPA();


            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaConsultaInspector", l_GENM_CONSULBANDEJAINSPECTOR);
            }
            else
            {
                return View(l_GENM_CONSULBANDEJAINSPECTOR);
            }
        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaInspector(string objtxtRazonSocial, string objtxtMatricula, string objtxtSerie, string objfiltro_Tipo_Aeronave, string objfiltro_Tipo_Servicio, string objfiltro_Inspeccion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_DATOS_INSPECCION_PA> l_GENM_CONSULBANDEJAINSPECTOR = new T_GENM_DATOS_INSPECCION_PA_LN().prd_select_bandeja_inspectores(objtxtRazonSocial, objtxtMatricula, objtxtSerie, objfiltro_Tipo_Aeronave, objfiltro_Tipo_Servicio, objfiltro_Inspeccion, page, pageSize);

            pageSize = l_GENM_CONSULBANDEJAINSPECTOR.Count == 0 ? 0 : l_GENM_CONSULBANDEJAINSPECTOR[0].TotalVirtual;
            
            return Json(new { l_GENM_CONSULBANDEJAINSPECTOR = l_GENM_CONSULBANDEJAINSPECTOR, pageSize = pageSize });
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
        
        private void ComboEstadoAeronave()
        {
            List<T_MAE_ESTADO_AERONAVE_PA> estadoaeronave = new T_MAE_ESTADO_AERONAVE_PA_LN().prd_select_estado_aeronave_pa();
            ViewBag.ListaEstadoAeronave = estadoaeronave;
        }

        private void ComboEstadoInspeccion()
        {
            List<T_MAE_ESTADO_INSPECCION_PA> estadoinspeccion = new T_MAE_ESTADO_INSPECCION_PA_LN().prd_select_est_inspec_pa();
            ViewBag.ListaEstadoInspeccion = estadoinspeccion;
        }

        private void ComboLugarTramo()
        {
            List<T_MAE_LUGAR_TRAMO> lugartramo = new T_MAE_LUGAR_TRAMO_LN().prd_select_lugar_tramo();
            ViewBag.ListaLugarTramo = lugartramo;
        }

        private void ComboInspeccion()
        {
           
            ViewBag.ListaInspeccion = new List<T_GENM_DATOS_INSPECCION_PA> { 
                new T_GENM_DATOS_INSPECCION_PA { XINSPECCION = "0", XDESCRIPINSPECCION = "PENDIENTE" }, 
                new T_GENM_DATOS_INSPECCION_PA { XINSPECCION = "1", XDESCRIPINSPECCION = "RESUELTO" } 
            };
        }

        [UserSystemAttribute]
        public ActionResult ListaInspecciones(string XDATO = "", string XESTADO = "", string XASIGNACION = "", string XAERONAVEPA = "", string XCONTAREGISTRO = "", string XASIGINSPECTORES = "", string XAERONAVEPABANDEJA = "", string XPERSONAJURIDICA = "")
        {
                        
            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(XAERONAVEPA);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_GENM_DATOS_AERONAVE[0].NUMERO_SERIE;
            ViewData["XRAZONSOCIAL_"] = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_GENM_DATOS_AERONAVE[0].XFABRIMODEL;

            ViewData["XAERONAVEPA_"] = XAERONAVEPA;
            ViewData["XCONTAREGISTRO_"] = XCONTAREGISTRO;
            ViewData["XASIINSPECTS_"] = XASIGNACION;
            ViewData["XINSPECTORES_"] = XASIGINSPECTORES;
            ViewData["XESTADOINS_"] = XESTADO;
            ViewData["XAERONAVEBANDEJAPA_"] = XAERONAVEPABANDEJA;
            ViewData["XPERSONAJURIDICA_"] = XPERSONAJURIDICA;
            

            List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DATOS_INSPECCION = new T_GENM_DATOS_INSPECCION_PA_LN().prd_select_dat_inspec_pa(XCONTAREGISTRO);


            if (l_GENM_DATOS_INSPECCION.Count == 0)
            {
                l_GENM_DATOS_INSPECCION = new T_GENM_DATOS_INSPECCION_PA_LN().prd_select_dat_inspec_pa(XCONTAREGISTRO);
            }
            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaInspecciones", l_GENM_DATOS_INSPECCION);
            }
            else
            {
                return View(l_GENM_DATOS_INSPECCION);
            }

            
        }

                
        [UserSystemAttribute]
        public ActionResult DatosInspecciones(string XDATOINSPECCIONES = "", string XESTADO = "", string XASIGNACION = "")
        {
            T_GENM_DATOS_INSPECCION_PA o_TGENM_DATOSINSPECCIONPA = null;

            ComboEstadoAeronave();
            ComboEstadoInspeccion();
            ComboLugarTramo();

            ViewBag.ListaSituacionAeronave = new T_MAE_SITUACION_AERONAVE_PA_LN().prd_sel_situac_aeronave_pa();
            ViewBag.ListaAerodromo = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();


            List<T_GEND_ASIG_INSPECTOR_PA> l_GEND_ASIG_INSPECTOR_PA = new T_GEND_ASIG_INSPECTOR_PA_LN().prd_select_inspect_asignados(XASIGNACION);

            ViewData["XESTADO_"] = XESTADO;

            int Id_Peru = (int)UtilFactoria.EnumPaises.Peru;
            string pais_ = CShrapEncryption.EncryptString(Id_Peru.ToString(), VariablesWeb.AuthKey);

            ViewData["XPAIS_"] = pais_;
            ViewData["XASIGINSPECCION_"] = XASIGNACION;

            if (l_GEND_ASIG_INSPECTOR_PA.Count == 2)
            {
                ViewData["XNOMBREINSPECTORUNO_"] = l_GEND_ASIG_INSPECTOR_PA[0].XNOMBRES;
                ViewData["XNOMBREINSPECTORDOS_"] = l_GEND_ASIG_INSPECTOR_PA[1].XNOMBRES;
            }
            else
            {
                ViewData["XNOMBREINSPECTORUNO_"] = l_GEND_ASIG_INSPECTOR_PA[0].XNOMBRES;
            }

            if (XDATOINSPECCIONES.Trim().Equals(string.Empty))            
            {
                o_TGENM_DATOSINSPECCIONPA = new T_GENM_DATOS_INSPECCION_PA();
                o_TGENM_DATOSINSPECCIONPA.XDATOSINSPECCIONPA = XDATOINSPECCIONES;
                o_TGENM_DATOSINSPECCIONPA.FECHA_INICIO_INSPEC = DateTime.Now;
                o_TGENM_DATOSINSPECCIONPA.FECHA_FIN_INSPEC = DateTime.Now;
                o_TGENM_DATOSINSPECCIONPA.FECHA_INSCRIPCION = DateTime.Now.ToString();
                o_TGENM_DATOSINSPECCIONPA.FECHA_INFORME = DateTime.Now;
                o_TGENM_DATOSINSPECCIONPA.FECHA_INSPECCION = DateTime.Now;
                o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_OTOR = DateTime.Now;
                o_TGENM_DATOSINSPECCIONPA.FECHA_CERT_VENC = DateTime.Now;

            }
            else
            {
               

                o_TGENM_DATOSINSPECCIONPA = new T_GENM_DATOS_INSPECCION_PA();
                o_TGENM_DATOSINSPECCIONPA.XDATOSINSPECCIONPA = XDATOINSPECCIONES;
                o_TGENM_DATOSINSPECCIONPA = new T_GENM_DATOS_INSPECCION_PA_LN().prd_detalle_dat_inspec_pa(o_TGENM_DATOSINSPECCIONPA);
            }
            
            
            if (Request.IsAjaxRequest())
            {
                return PartialView("_DatosInspecciones", o_TGENM_DATOSINSPECCIONPA);
            }

            return View(o_TGENM_DATOSINSPECCIONPA);
            
        }

        [UserSystemAttribute]
        public JsonResult ListarDatosInspecciones(string objContaregistro)
        {

            List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DATOS_INSPECCION = new T_GENM_DATOS_INSPECCION_PA_LN().prd_select_dat_inspec_pa( objContaregistro);
            return Json(new { l_GENM_DATOS_INSPECCION = l_GENM_DATOS_INSPECCION });
        }

       
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistraDatosInspeccion(T_GENM_DATOS_INSPECCION_PA objDatosInspeccion, string objPersonaJuridica)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                string varEstadoInspeccion = CShrapEncryption.DecryptString(objDatosInspeccion.XESTADOINSPECCIONPA, VariablesWeb.AuthKey);

                objDatosInspeccion.FEC_REG = DateTime.Now;
                objDatosInspeccion.FEC_ACT = DateTime.Now;
                objDatosInspeccion.FLG_ESTADO = true;

                objDatosInspeccion.FEC_REG = Variables.FechaHoy;
                objDatosInspeccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                if (varEstadoInspeccion == "4")
                {
                    result = new T_GENM_DATOS_INSPECCION_PA_LN().prd_inserta_dato_obs_inspec_pa(objDatosInspeccion);
                    
                    if (!(bool)result["flag"] == false)
                    {
                        objDatosInspeccion.FEC_ACT = Variables.FechaHoy;
                        objDatosInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    
                        result = new T_GENM_DATOS_INSPECCION_PA_LN().prd_devolver_aeronave(objDatosInspeccion);


                        CCorreo mail = new CCorreo();
                        StringBuilder MailBody = new StringBuilder();
                        MailBody.Append(MailDevolverAeronave(objPersonaJuridica).ToString());
                        mail.EnviarCorreo("isoto@mtc.gob.pe", "DEVOLUCION DE REGISTROS DE AERONAVE", MailBody, "", "", "");


                    }
                    else
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                   
                    
                }
                else {
 
                    result = new T_GENM_DATOS_INSPECCION_PA_LN().prd_inserta_dato_inspec_pa(objDatosInspeccion);
                }

                if (varEstadoInspeccion == "1")
                {
                    result = new T_GENM_DATOS_INSPECCION_PA_LN().prd_actualiza_certificado_aero(objDatosInspeccion);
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

        public string MailDevolverAeronave(string objPersonaJuridica)
        {
            List<T_GENM_DATOS_INSPECCION_PA> l_GENM_DEVOLVER_AERONAVE = new List<T_GENM_DATOS_INSPECCION_PA>();
            StringBuilder correoHtml = new StringBuilder();

            l_GENM_DEVOLVER_AERONAVE = new T_GENM_DATOS_INSPECCION_PA_LN().prd_select_devolver_aeronavepa(objPersonaJuridica);

            if (l_GENM_DEVOLVER_AERONAVE.Count == 0)
            {
                correoHtml.Append("No hay Devoluciuones");
            }
            else
            {
                
                correoHtml.Append("<h2>HISTORICO DE REGISTRO DE AERONAVE DEVUELTAS: </h2><br>");
                correoHtml.Append("<br>");

                correoHtml.Append("<table border='1'>");
                correoHtml.Append("<thead>");
                correoHtml.Append("<tr>");
                correoHtml.Append("<td><strong>RAZON SOCIAL</strong></td>");
                correoHtml.Append("<td><strong>NRO REGISTROS</strong></td>");
                correoHtml.Append("</tr>");
                correoHtml.Append("</thead>");

                correoHtml.Append("<tbody>");

                foreach (T_GENM_DATOS_INSPECCION_PA objDevolverAeronave in l_GENM_DEVOLVER_AERONAVE)
                {
                    correoHtml.Append("<tr>");
                    correoHtml.Append("<td>" + objDevolverAeronave.XRAZONSOCIAL.ToString().Trim() + "</td>");
                    correoHtml.Append("<td>" + objDevolverAeronave.XCOUNT + "</td>");
                    correoHtml.Append("</tr>");
                }

                correoHtml.Append("</tbody>");
                correoHtml.Append("</table>");
            }
            return correoHtml.ToString().Trim();
        }
        


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult DevolverAeronavePA(List<T_GENM_DATOS_INSPECCION_PA> objDevolverAeronave)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                foreach (T_GENM_DATOS_INSPECCION_PA OBDEVOLVERAERONAVE in objDevolverAeronave)
                {
                    OBDEVOLVERAERONAVE.FEC_ACT = DateTime.Now;
                    OBDEVOLVERAERONAVE.FEC_REG = DateTime.Now;
                  
                    OBDEVOLVERAERONAVE.FEC_REG = Variables.FechaHoy;
                    OBDEVOLVERAERONAVE.FEC_ACT = Variables.FechaHoy;
                    OBDEVOLVERAERONAVE.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBDEVOLVERAERONAVE.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                  

                    result = new T_GENM_DATOS_INSPECCION_PA_LN().prd_devolver_aeronave(OBDEVOLVERAERONAVE);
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

        public JsonResult cargaPeru()
        {
            List<T_GENM_PAIS> l_Peru = new T_GENM_PAIS_LN().prd_select_pais();

            return Json(new { l_Peru = l_Peru }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult cargaPaises()
        {
            List<T_GENM_PAIS> l_Pais = new T_GENM_PAIS_LN().prd_select_difer_pais_pe();

            return Json(new { l_Pais = l_Pais }, JsonRequestBehavior.AllowGet);
        }

    }
}
