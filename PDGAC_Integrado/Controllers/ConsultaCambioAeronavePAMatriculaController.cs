using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class ConsultaCambioAeronavePAMatriculaController : Controller
    {
        //
        // GET: /ConsultaCambioAeronavePAMatricula/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult ListaCambioMatricula(string Index = "")
        {
            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(Index);
            ViewData["XMATRICULA_"] = l_GENM_DATOS_AERONAVE[0].MATRICULA;
            ViewData["XNUMEROSERIE_"] = l_GENM_DATOS_AERONAVE[0].NUMERO_SERIE;
            ViewData["XRAZONSOCIAL_"] = l_GENM_DATOS_AERONAVE[0].XRAZONSOCIAL;
            ViewData["XFABRIMODEL_"] = l_GENM_DATOS_AERONAVE[0].XFABRIMODEL;            
            ViewData["XCONREGISTRO_"] = l_GENM_DATOS_AERONAVE[0].XCONTREGISTRO;
            ViewData["XSITUACIONBANDEJA_"] = l_GENM_DATOS_AERONAVE[0].SITUACION_BANDEJA;
            
            ViewData["XAERONAVEPA_"] = Index;

            ComboTipoCambio();
            ComboTipoCambioMatricula();

            return View();
        }

        private void ComboTipoCambio()
        {

            List<T_MAE_TIPO_CAMBIO_PA> tipocambio = new T_MAE_TIPO_CAMBIO_PA_LN().prd_select_tipo_cambio();

            ViewBag.Listatipocambio = tipocambio;
        }

        private void ComboTipoCambioMatricula()
        {

            List<T_MAE_TIPO_CAMBIO_MATRICULA_PA> tipocambiomatricula = new T_MAE_TIPO_CAMBIO_MATRICULA_PA_LN().prd_sel_tip_cambio_matricula();

            ViewBag.Listatipocambiomatricula = tipocambiomatricula;
        }

        [UserSystemAttribute]
        public JsonResult ListarDataMatriculaPA(string objContRegistro, string objMatriculaAnt, string objMatriculaAct, string objProMotivo, string objModalidad, string objFechaDesde, string objFechaHasta, int page = 0, int pageSize = 10)
        {

            List<T_GENM_CAMBIO_MATRICULA_PA> l_GENM_CAMBIOMATRICULA = new T_GENM_CAMBIO_MATRICULA_PA_LN().prd_sel_pag_cambio_matricula(objContRegistro, objMatriculaAnt, objMatriculaAct, objProMotivo, objModalidad, objFechaDesde, objFechaHasta, page, pageSize);

            pageSize = l_GENM_CAMBIOMATRICULA.Count == 0 ? 0 : l_GENM_CAMBIOMATRICULA[0].TotalVirtual;

            return Json(new { l_GENM_CAMBIOMATRICULA = l_GENM_CAMBIOMATRICULA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Matricula(string XAERONAVEPA = "", string INDEXCAMBIO = "")
        {
            T_GENM_CAMBIO_MATRICULA_PA o_TGENM_CAMBIOMATRICULAPA = null;

            List<T_GENM_AERONAVE_PA> l_GENM_DATOS_AERONAVE = new T_GENM_AERONAVE_PA_LN().prd_sel_dato_cambio_aeronave(XAERONAVEPA);
           

            ComboTipoCambio();
            ComboTipoCambioMatricula();
            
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
            

            return PartialView("_Matricula", o_TGENM_CAMBIOMATRICULAPA);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroCambioMatricula(T_GENM_CAMBIO_MATRICULA_PA objCambioMatricula)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objCambioMatricula.FEC_REG = DateTime.Now;
                objCambioMatricula.FEC_ACT = DateTime.Now;

             
                if (DataUtil.NullString(objCambioMatricula.XCAMBIO_MATRICULA_PA).Trim().Equals(string.Empty))
                {
                    objCambioMatricula.FEC_REG = Variables.FechaHoy;
                    objCambioMatricula.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCambioMatricula.FLG_ESTADO = true;
                    result = new T_GENM_CAMBIO_MATRICULA_PA_LN().prd_inserta_cambio_matricula(objCambioMatricula);
                }
                else
                {
                    objCambioMatricula.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCambioMatricula.FEC_ACT = Variables.FechaHoy;                    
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
                serienew = objCambioMatricula.MATRICULA_NUEVA.ToUpper(),
                newidaeronave = CShrapEncryption.EncryptString(result["Id_Aeronave_PA"].ToString().Trim(), VariablesWeb.AuthKey)                
            }, JsonRequestBehavior.AllowGet);
        }


    }
}
