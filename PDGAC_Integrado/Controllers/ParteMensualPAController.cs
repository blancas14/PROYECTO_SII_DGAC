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

namespace PDGAC_Integrado.Controllers
{
    public class ParteMensualPAController : baseController
    {
        //
        // GET: /ParteMensualPA/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_BANDEJA o_Bandeja = new T_GENM_BANDEJA();

            return View(o_Bandeja);
        }

        [UserSystemAttribute]
        public ActionResult CargarDatosAeronave(string objtxtMatricula, string objtxtSerie)
        {
            T_GENM_BANDEJA o_Bandeja = new T_GENM_BANDEJA();
            o_Bandeja = new T_GENM_BANDEJA_LN().prd_get_datos_parte_mensual(objtxtMatricula, objtxtSerie);

            return PartialView("CargarDatosAeronave", o_Bandeja);
        }

        [UserSystemAttribute]
        public ActionResult ListaDatosParteAeronave(string Index)
        {
            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);
            l_T_Genm_Aeronave_PA[0].XAERONAVE_PA = Index;

            List<T_GENM_PARTE_AERONAVE_PA> l_T_MAE_ANO = new List<T_GENM_PARTE_AERONAVE_PA>();

            l_T_MAE_ANO = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();

            ViewBag.ListaSituacion = new T_MAE_SITUACION_AERONAVE_PA_LN().prd_sel_situac_aeronave_pa();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();
            ViewBag.ListaAno = l_T_MAE_ANO.Where(p => Convert.ToInt32(p.XDESANO) <= Convert.ToInt32(DateTime.Now.Year));

            if (Request.IsAjaxRequest())
            {
                return PartialView("ListaDatosParteAeronave", l_T_Genm_Aeronave_PA[0]);
            }

            return View(l_T_Genm_Aeronave_PA);
        }

        [UserSystemAttribute]
        public ActionResult ParteMotor(string Index = "", string Xindex = "", string Item = "")
        {
            T_GENM_PARTE_MOTOR_PA o_TGENM_PARTEMOTORPA = new T_GENM_PARTE_MOTOR_PA();
            List<T_GENM_PARTE_AERONAVE_PA> l_ano = new List<T_GENM_PARTE_AERONAVE_PA>();

            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Xindex);
            ViewData["XMATRICULA_"] = l_T_Genm_Aeronave_PA[0].MATRICULA;
            ViewData["XRAZONSOCIAL_"] = l_T_Genm_Aeronave_PA[0].XRAZONSOCIAL;
            ViewData["XCONTREGISTRO"] = l_T_Genm_Aeronave_PA[0].XCONTREGISTRO;

            ViewData["XAERONAVEPA_"] = Xindex;

            ViewData["XIDMOTORAERONAVE"] = Index;
            ViewData["XITEM_"] = Item;

            ViewBag.ListaSituacion = new T_MAE_SITUACION_MOTOR_PA_LN().prd_sel_situac_motor_pa();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();

            l_ano = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();

            ViewBag.ListaAno = l_ano.Where(p => Convert.ToInt16(p.XDESANO) <= DateTime.Now.Year);


            ViewBag.ListaSerie = new T_GENM_MOTOR_AERONAVE_PA_LN().prd_select_HSeries(l_T_Genm_Aeronave_PA[0].XCONTREGISTRO, Item);


            return PartialView("ParteMotor", o_TGENM_PARTEMOTORPA);

        }

        [UserSystemAttribute]
        public ActionResult ParteHelice(string Index = "", string Xindex = "", string Item = "")
        {
            T_GENM_PARTE_HELICES_PA o_TGENM_PARTEHELICEPA = new T_GENM_PARTE_HELICES_PA();

            List<T_GENM_AERONAVE_PA> l_T_Genm_Aeronave_PA = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Xindex);
            ViewData["XMATRICULA_"] = l_T_Genm_Aeronave_PA[0].MATRICULA;
            ViewData["XRAZONSOCIAL_"] = l_T_Genm_Aeronave_PA[0].XRAZONSOCIAL;
            ViewData["XCONTREGISTRO"] = l_T_Genm_Aeronave_PA[0].XCONTREGISTRO;

            ViewData["XAERONAVEPA_"] = Xindex;

            ViewData["XIDHELICEAERONAVE"] = Index;
            ViewData["XITEM_"] = Item;

            ViewBag.ListaSituacion = new T_MAE_SITUACION_HELICE_PA_LN().prd_sel_situac_helice_pa();
            ViewBag.ListaMes = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_mes();
            ViewBag.ListaAno = new T_GENM_PARTE_AERONAVE_PA_LN().prd_select_ano();

            return PartialView("ParteHelice", o_TGENM_PARTEHELICEPA);

        }

        [UserSystemAttribute]
        public ActionResult CambioMotor(string Index = "", string Xindex = "", string Item = "", string Serie = "")
        {
            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Xindex);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_GENM_DATOS_AERONAVE[0].NUMERO_SERIE;
            ViewData["CONTREGISTRO"] = l_GENM_DATOS_AERONAVE[0].XCONTREGISTRO;
            ViewData["XSITUACIONBANDEJA"] = l_GENM_DATOS_AERONAVE[0].SITUACION_BANDEJA;
            ViewData["XRAZONSOCIAL_"] = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_GENM_DATOS_AERONAVE[0].XFABRIMODEL;

            ViewData["XAERONAVEPA_"] = Xindex;

            ViewData["XMOTOR_AERONAVE_PA_"] = Index;
            ViewData["XITEM_"] = Item;

            ViewData["SERIE_ACTUAL_"] = Serie;

            return PartialView();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaCambioMotores(T_GENM_CAMBIO_MOTOR_PA aeronave, string fec_ini, string fec_fin)
        {
            if (aeronave.NUMERO_SERIE_ANTERIOR == null)
                aeronave.NUMERO_SERIE_ANTERIOR = "0";
            if (aeronave.NUMERO_SERIE_NUEVO == null)
                aeronave.NUMERO_SERIE_NUEVO = "0";
            if (fec_ini == null)
                fec_ini = "0";
            if (fec_fin == null)
                fec_fin = "0";

            List<T_GENM_CAMBIO_MOTOR_PA> l_CambioMotor = new T_GENM_CAMBIO_MOTOR_PA_LN().prd_select_cambio_motor(aeronave, fec_ini, fec_fin);
            return Json(new { l_CambioMotor = l_CambioMotor }, JsonRequestBehavior.AllowGet);
        }
        
        [UserSystemAttribute]
        public ActionResult CambioHelice(string XHELICES = "", string XCONTREGISTRO = "", string Item = "")
        {
            T_GENM_CAMBIO_HELICE_PA o_TGENM_CAMBIOHELICEPA = null;

            List<T_GENM_HELICES_PA> l_Genm_Helices_PA = new T_GENM_HELICES_PA_LN().prd_detalle_helice_aeronave_pa(XHELICES);
            ViewData["XHELICES_"] = l_Genm_Helices_PA[0].XHELICES_PA;
            ViewData["XCONTREGISTRO_"] = XCONTREGISTRO;
            ViewData["XITEM_"] = Item;

            ViewData["XSITUACIONBANDEJA_"] = 2;
            ViewData["XAERONAVEPA_"] = l_Genm_Helices_PA[0].XAERONAVE_PA;

            return PartialView("CambioHelice", o_TGENM_CAMBIOHELICEPA);

        }

        [UserSystemAttribute]
        public ActionResult CambioMatricula(string XAERONAVEPA = "", string INDEXCAMBIO = "")
        {
            T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA = null;

            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(XAERONAVEPA);

            ViewBag.Listatipocambio = new T_MAE_TIPO_CAMBIO_PA_LN().prd_select_tipo_cambio();

            ViewBag.Listatipocambiomatricula = new T_MAE_TIPO_CAMBIO_MATRICULA_PA_LN().prd_sel_tip_cambio_matricula();

            ViewData["XAERONAVEPA_"] = XAERONAVEPA;
            ViewData["XCONTREGISTRO_"] = l_GENM_DATOS_AERONAVE[0].XCONTREGISTRO;

            if (DataUtil.NullString(INDEXCAMBIO).Trim().Equals(string.Empty))
            {
                ViewBag.MatriculaAnterior = l_GENM_DATOS_AERONAVE[0].MATRICULA;


                o_TGENM_CAMBIOMATRICULAPA = new T_GENM_CAMBIO_MATRICULA_PA();
                o_TGENM_CAMBIOMATRICULAPA.XCAMBIO_MATRICULA_PA = INDEXCAMBIO;
                //o_TGENM_CAMBIOMATRICULAPA.FECHA_VIGENCIA = DateTime.Now;
                o_TGENM_CAMBIOMATRICULAPA.FECHA_EXPEDICION = DateTime.Now;

            }
            else
            {
                o_TGENM_CAMBIOMATRICULAPA = new T_GENM_CAMBIO_MATRICULA_PA();
                o_TGENM_CAMBIOMATRICULAPA.XCAMBIO_MATRICULA_PA = INDEXCAMBIO;
                o_TGENM_CAMBIOMATRICULAPA = new T_GENM_CAMBIO_MATRICULA_PA_LN().prd_detalle_cambio_matricula(o_TGENM_CAMBIOMATRICULAPA);

                ViewBag.MatriculaAnterior = o_TGENM_CAMBIOMATRICULAPA.MATRICULA_ANTERIOR;

            }


            return PartialView("CambioMatricula", o_TGENM_CAMBIOMATRICULAPA);

        }

        [UserSystemAttribute]
        public ActionResult CambioPropietario(string XPERSONAJURIDICA = "", string XAERONAVEPA = "", string INDEXCAMBIO = "")
        {
            T_GENM_CAMBIO_PROPIETARIO_PA o_TGENM_CAMBIOPROPIETARIOPA = null;

            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(XAERONAVEPA);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XPERSONAJURIDICA_"] = XPERSONAJURIDICA;

            ViewData["XAERONAVEPA_"] = XAERONAVEPA;
            ViewData["XCONTREGISTRO_"] = l_GENM_DATOS_AERONAVE[0].XCONTREGISTRO;

            ViewBag.Listatipocambio = new T_MAE_TIPO_CAMBIO_PA_LN().prd_select_tipo_cambio();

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


            return PartialView("CambioPropietario", o_TGENM_CAMBIOPROPIETARIOPA);

        }

    }
}
