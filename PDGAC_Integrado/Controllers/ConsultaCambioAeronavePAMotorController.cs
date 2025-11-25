using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;
using UtilesMVC;
using UtilesWeb;

namespace PDGAC_Integrado.Controllers
{
    public class ConsultaCambioAeronavePAMotorController : Controller
    {
        //
        // GET: /ConsultaCambioAeronavePAMotor/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult ListaCambioMotor(string Index)
        {
            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_GENM_DATOS_AERONAVE[0].NUMERO_SERIE;
            ViewData["CONTREGISTRO"] = l_GENM_DATOS_AERONAVE[0].XCONTREGISTRO;
            ViewData["XSITUACIONBANDEJA"] = l_GENM_DATOS_AERONAVE[0].SITUACION_BANDEJA;
            ViewData["XRAZONSOCIAL_"] = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_GENM_DATOS_AERONAVE[0].XFABRIMODEL; 

            ViewData["XAERONAVEPA_"] = Index;
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCambioMotor(T_GENM_CAMBIO_MOTOR_PA oCambioMotor)
        {
            oCambioMotor.FEC_ACT = DateTime.Now;
            oCambioMotor.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            //if (valido)
            //{
                try
                {

                    oCambioMotor.FEC_REG = Variables.FechaHoy;
                    oCambioMotor.FLG_ESTADO = true;
                    oCambioMotor.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_CAMBIO_MOTOR_PA_LN().prd_inserta_cambios_motores(oCambioMotor);
                    
                }
                catch (Exception ex)
                {
                    //Dictionary<string, object> lista = new Dictionary<string, object>();
                    lista.Add("*", ex.Message);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
            //}

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                newidaeronave = CShrapEncryption.EncryptString(result["Id_Aeronave_PA"].ToString().Trim(), VariablesWeb.AuthKey)
                //url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaMotores(string aeronave)
        {
            string numero_serie = "0";
            List<T_GENM_MOTOR_AERONAVE_PA> l_Motor = new T_GENM_CAMBIO_MOTOR_PA_LN().prd_select_motor_aero_pa(aeronave, numero_serie);
            return Json(new { l_Motor = l_Motor }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaMotoresBusqueda(string aeronave, string numero_serie)
        {
            if (numero_serie.Trim() == "")
                numero_serie = "0";
            List<T_GENM_MOTOR_AERONAVE_PA> l_Motor = new T_GENM_CAMBIO_MOTOR_PA_LN().prd_select_motor_aero_pa(aeronave, numero_serie);
            return Json(new { l_Motor = l_Motor }, JsonRequestBehavior.AllowGet);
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
    }
}
