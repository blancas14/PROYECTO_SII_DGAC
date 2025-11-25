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
    public class ConsultaCambioAeronavePAController : baseController
    {
        //
        // GET: /ConsultaCambioAeronavePA/

       /* public ActionResult Index()
        {
            return View();
        }
        */
        [UserSystemAttribute]
        public ActionResult ConsultaCambioAeronavePA()
        {
            ComboRazonSocialPA();
            return View();
            
        }

        private void ComboRazonSocialPA()
        {
            ViewBag.ListaPersonaJuridica = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_per_juridica();
        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaCambioAeronavePA(string objMatricula, string objRazonSocial, int page = 0, int pageSize = 10)
        {

            List<T_GENM_AERONAVE_PA> l_GENM_CAMBIO_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_cambio_aeronave_pa(objMatricula, objRazonSocial, page, pageSize);

            pageSize = l_GENM_CAMBIO_AERONAVE.Count == 0 ? 0 : l_GENM_CAMBIO_AERONAVE[0].TotalVirtual;
            
            return Json(new { l_GENM_CAMBIO_AERONAVE = l_GENM_CAMBIO_AERONAVE, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ListaCambioPropietario(string Index = "")
        {
            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_GENM_DATOS_AERONAVE[0].NUMERO_SERIE;
            ViewData["XRAZONSOCIAL_"] = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_GENM_DATOS_AERONAVE[0].XFABRIMODEL;
            ViewData["XPERSONAJURIDICA_"] = l_GENM_DATOS_AERONAVE[0].XPERSONAJURIDICA;
            ViewData["XCONREGISTRO_"] = l_GENM_DATOS_AERONAVE[0].XCONTREGISTRO;
            ViewData["XSITUACIONBANDEJA_"] = l_GENM_DATOS_AERONAVE[0].SITUACION_BANDEJA;
            ViewData["XAERONAVEPA_"] = Index;

            ComboTipoCambio();
            
            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarDataPropietarioPA(string objContRegistro, string objPropietarioAnt, string objPropietarioAct, string objProMotivo, string objFechaDesde, string objFechaHasta, int page = 0, int pageSize = 10)
        {

            List<T_GENM_CAMBIO_PROPIETARIO_PA> l_GENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA_LN().prd_sel_pag_cambio_propietario(objContRegistro, objPropietarioAnt, objPropietarioAct, objProMotivo, objFechaDesde, objFechaHasta, page, pageSize);

            pageSize = l_GENM_CAMBIOPROPIETARIOPA.Count == 0 ? 0 : l_GENM_CAMBIOPROPIETARIOPA[0].TotalVirtual;

            return Json(new { l_GENM_CAMBIOPROPIETARIOPA = l_GENM_CAMBIOPROPIETARIOPA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Propietario(string XPERSONAJURIDICA = "", string XAERONAVEPA = "", string INDEXCAMBIO = "")
        {
            T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA = null;

            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(XAERONAVEPA);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;            
            ViewData["XPERSONAJURIDICA_"] = XPERSONAJURIDICA;
                        
            ComboTipoCambio();

            if (DataUtil.NullString(INDEXCAMBIO).Trim().Equals(string.Empty))
            {
                ViewBag.RazonSocial = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
                ViewBag.Listatipopersonajuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_persona_juridica(XPERSONAJURIDICA); 
                
                o_TGENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA();
                o_TGENM_CAMBIOPROPIETARIOPA.XCAMBIOPROPIETARIOPA = INDEXCAMBIO;
                //o_TGENM_CAMBIOPROPIETARIOPA.FECHA_VIGENCIA = DateTime.Now;
                o_TGENM_CAMBIOPROPIETARIOPA.FECHA_EXPEDICION = DateTime.Now.ToString();

            }
            else
            {
                o_TGENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA();
                o_TGENM_CAMBIOPROPIETARIOPA.XCAMBIOPROPIETARIOPA = INDEXCAMBIO;
                o_TGENM_CAMBIOPROPIETARIOPA = new T_GENM_CAMBIO_PROPIETARIO_PA_LN().prd_detalle_cambio_propietario(o_TGENM_CAMBIOPROPIETARIOPA);

                
                ViewBag.RazonSocial = o_TGENM_CAMBIOPROPIETARIOPA.XRAZON_ANTERIOR;
                ViewBag.Listatipopersonajuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_det_persona_juridica(o_TGENM_CAMBIOPROPIETARIOPA.XPERSONAJURIDICANUEVA); 
            }


            return PartialView("_Propietario", o_TGENM_CAMBIOPROPIETARIOPA);
            
        }
        
        private void ComboPersonaJuridica(string XPERSONAJURIDICA)
        {
            
            List<T_GENM_PERSONA_JURIDICA> tipopersonajuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_persona_juridica(XPERSONAJURIDICA);

            ViewBag.Listatipopersonajuridica = tipopersonajuridica;
        }

        [UserSystemAttribute]
        public JsonResult cargaPersonaJuridica(string objPersonaJuridica)
        {
            List<T_GENM_PERSONA_JURIDICA> l_Tipopersonajuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_persona_juridica(objPersonaJuridica);

            return Json(new { l_Tipopersonajuridica = l_Tipopersonajuridica }, JsonRequestBehavior.AllowGet);
        }

        private void ComboTipoCambio()
        {

            List<T_MAE_TIPO_CAMBIO_PA> tipocambio = new T_MAE_TIPO_CAMBIO_PA_LN().prd_select_tipo_cambio();

            ViewBag.Listatipocambio = tipocambio;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroCambioPropietario(T_GENM_CAMBIO_PROPIETARIO_PA objCambioPropietario)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objCambioPropietario.FEC_REG = DateTime.Now;
                objCambioPropietario.FEC_ACT = DateTime.Now;
                                
                if (DataUtil.NullString(objCambioPropietario.XCAMBIOPROPIETARIOPA).Trim().Equals(string.Empty))
                {
                    objCambioPropietario.FEC_REG = Variables.FechaHoy;
                    objCambioPropietario.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCambioPropietario.FLG_ESTADO = true;
                    result = new T_GENM_CAMBIO_PROPIETARIO_PA_LN().prd_inserta_cambio_propietario(objCambioPropietario);
                }
                else
                {
                    objCambioPropietario.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCambioPropietario.FEC_ACT = Variables.FechaHoy;
                    objCambioPropietario.FLG_ESTADO = true;
                    result = new T_GENM_CAMBIO_PROPIETARIO_PA_LN().prd_actua_camb_propietario_pa(objCambioPropietario);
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
                newidaeronave = CShrapEncryption.EncryptString(result["Id_Aeronave_PA"].ToString().Trim(), VariablesWeb.AuthKey)                
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public ActionResult ListaCambioHelice(string Index = "")
        {
            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_GENM_DATOS_AERONAVE[0].NUMERO_SERIE;
            ViewData["XRAZONSOCIAL_"] = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_GENM_DATOS_AERONAVE[0].XFABRIMODEL;
            ViewData["XPERSONAJURIDICA_"] = l_GENM_DATOS_AERONAVE[0].XPERSONAJURIDICA;
            ViewData["XCONREGISTRO_"] = l_GENM_DATOS_AERONAVE[0].XCONTREGISTRO;
            ViewData["XSITUACIONBANDEJA_"] = l_GENM_DATOS_AERONAVE[0].SITUACION_BANDEJA;

            ViewData["XAERONAVEPA_"] = Index;

            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarHelicesPA(string objAeronave, int page = 0, int pageSize = 10)
        {

            List<T_GENM_HELICES_PA> l_GENM_HELICESPA = new T_GENM_HELICES_PA_LN().prd_sel_pag_helices_pa(objAeronave, page, pageSize);

            pageSize = l_GENM_HELICESPA.Count == 0 ? 0 : l_GENM_HELICESPA[0].TotalVirtual;

            return Json(new { l_GENM_HELICESPA = l_GENM_HELICESPA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult HeliceSerie(string XHELICES = "", string XCONTREGISTRO = "", string Item = "")
        {
            T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA = null;

            List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new T_GENM_HELICES_PA_LN().prd_detalle_helice_aeronave_pa(XHELICES);
            ViewData["XHELICES_"] = l_Genm_Helices_PA[0].XHELICES_PA;
            ViewData["XCONTREGISTRO_"] = XCONTREGISTRO;
            ViewData["XITEM_"] = Item;
            return PartialView("_HeliceSerie", o_TGENM_CAMBIOHELICEPA);

        }

        [UserSystemAttribute]
        public JsonResult ListarDataHelicePA(string objRegistro, string objITEM, string objSerieeAnt, string objSerieAct, string objFechaDesde, string objFechaHasta, int page = 0, int pageSize = 10)
        {

            List<T_GENM_CAMBIO_HELICE_PA> l_GENM_CAMBIOHELICEPA = new T_GENM_CAMBIO_HELICE_PA_LN().prd_sel_pag_cambio_helice(objRegistro, objITEM, objSerieeAnt, objSerieAct, objFechaDesde, objFechaHasta, page, pageSize);

            pageSize = l_GENM_CAMBIOHELICEPA.Count == 0 ? 0 : l_GENM_CAMBIOHELICEPA[0].TotalVirtual;

            return Json(new { l_GENM_CAMBIOHELICEPA = l_GENM_CAMBIOHELICEPA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Helice(string Index = "", string IndexCambio = "")
        {
            T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA = null;

            List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new T_GENM_HELICES_PA_LN().prd_detalle_helice_aeronave_pa(Index);           
            ViewData["XMATRICULA_"] = l_Genm_Helices_PA[0].XMATRICULA;

            
            if (DataUtil.NullString(IndexCambio).Trim().Equals(string.Empty))
            {
                ViewBag.HeliceAnterior = l_Genm_Helices_PA[0].NUMERO_SERIE;

                o_TGENM_CAMBIOHELICEPA = new T_GENM_CAMBIO_HELICE_PA();
                o_TGENM_CAMBIOHELICEPA.XCAMBIOHELICEPA = IndexCambio;
                o_TGENM_CAMBIOHELICEPA.FECHA_DOCUMENTO = DateTime.Now;
                o_TGENM_CAMBIOHELICEPA.FECHA_CAMBIO_HELICE = DateTime.Now;

            }
            else
            {
                o_TGENM_CAMBIOHELICEPA = new T_GENM_CAMBIO_HELICE_PA();
                o_TGENM_CAMBIOHELICEPA.XCAMBIOHELICEPA = IndexCambio;
                o_TGENM_CAMBIOHELICEPA = new T_GENM_CAMBIO_HELICE_PA_LN().prd_detalle_cambio_helice(o_TGENM_CAMBIOHELICEPA);

                ViewBag.HeliceAnterior = o_TGENM_CAMBIOHELICEPA.NUMERO_SERIE_ANTERIOR;
            }


            return PartialView("_Helices", o_TGENM_CAMBIOHELICEPA);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroCambioHelice(T_GENM_CAMBIO_HELICE_PA objCambioHelice)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objCambioHelice.FEC_REG = DateTime.Now;
                objCambioHelice.FEC_ACT = DateTime.Now;
                                
                if (DataUtil.NullString(objCambioHelice.XCAMBIOHELICEPA).Trim().Equals(string.Empty))
                {
                    objCambioHelice.FEC_REG = Variables.FechaHoy;
                    objCambioHelice.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCambioHelice.FLG_ESTADO = true;
                    result = new T_GENM_CAMBIO_HELICE_PA_LN().prd_inserta_cambio_helice(objCambioHelice);
                }
                else
                {
                    objCambioHelice.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCambioHelice.FEC_ACT = Variables.FechaHoy;
                    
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
                newidaeronave = CShrapEncryption.EncryptString(result["Id_Aeronave_PA"].ToString().Trim(), VariablesWeb.AuthKey),
                newcontregistro = CShrapEncryption.EncryptString(result["Id_Contregistro"].ToString().Trim(), VariablesWeb.AuthKey),
                newhelice = CShrapEncryption.EncryptString(result["Id_Helices_PA"].ToString().Trim(), VariablesWeb.AuthKey)                
            }, JsonRequestBehavior.AllowGet);
        }
       
    }
}
