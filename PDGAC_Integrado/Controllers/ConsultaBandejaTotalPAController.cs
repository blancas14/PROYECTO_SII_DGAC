using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class ConsultaBandejaTotalPAController : baseController
    {
        //
        // GET: /ConsultaBandejaTotalPA/

        [UserSystemAttribute]
        public ActionResult Index()
        {

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            ViewBag.IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;



            //ViewData["XRAZON_SOCIAL_"] = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;

            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new List<T_GENM_BANDEJA>();
            //Lista el Tipo de Aeronave
            ComboTipoAeronavePA();
            //Lista el Tipo de Servicio de la Aeronave
            ComboTipoServicioPA();
            //Lista el Estado de la Aeronave
            ComboEstadoAeronavePA();

            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_empresas_nacional();
            //Lista las Empresas
            //ComboRazonSocialPA();
            /*
            if (ViewBag.IDPERSONAJURIDICA == null)
            {
                ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();
            }
            else
            {
                List<T_GENM_PERSONA_JURIDICA> l_Razon_Social_PA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();
                l_Razon_Social_PA = l_Razon_Social_PA.Where(p => p.XPERSONAJURIDICA == oT_Genm_Usuario.XPERSONA_JURIDICA).ToList();

                ViewBag.ListaPersonaJuridica = l_Razon_Social_PA;
            }
            */

            return View(l_GENM_CONSULBANDEJAEMPRESA);

        }

        [UserSystemAttribute]
        public ActionResult IndexHabilita()
        {

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            ViewBag.IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;



            //ViewData["XRAZON_SOCIAL_"] = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;

            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new List<T_GENM_BANDEJA>();
            //Lista el Tipo de Aeronave
            ComboTipoAeronavePA();
            //Lista el Tipo de Servicio de la Aeronave
            ComboTipoServicioPA();
            //Lista el Estado de la Aeronave
            ComboEstadoAeronavePA();

            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_empresas_nacional();
            //Lista las Empresas
            //ComboRazonSocialPA();
            /*
            if (ViewBag.IDPERSONAJURIDICA == null)
            {
                ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();
            }
            else
            {
                List<T_GENM_PERSONA_JURIDICA> l_Razon_Social_PA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();
                l_Razon_Social_PA = l_Razon_Social_PA.Where(p => p.XPERSONAJURIDICA == oT_Genm_Usuario.XPERSONA_JURIDICA).ToList();

                ViewBag.ListaPersonaJuridica = l_Razon_Social_PA;
            }
            */

            return View(l_GENM_CONSULBANDEJAEMPRESA);

        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaBandejaEmpresa(string objtxtRazonsocial, string objtxtMatricula, string objtxtSerie, string objfiltro_Tipo_Aeronave, string objfiltro_Tipo_Servicio, string objfiltro_Estado_Aeronave, int page = 0, int pageSize = 10)
        {
            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new T_GENM_BANDEJA_LN().prd_select_bandeja_total_pa(objtxtRazonsocial, objtxtMatricula, objtxtSerie, objfiltro_Tipo_Aeronave, objfiltro_Tipo_Servicio, objfiltro_Estado_Aeronave, page, pageSize);

            pageSize = l_GENM_CONSULBANDEJAEMPRESA.Count == 0 ? 0 : l_GENM_CONSULBANDEJAEMPRESA[0].TotalVirtual;

            return Json(new { l_GENM_CONSULBANDEJAEMPRESA = l_GENM_CONSULBANDEJAEMPRESA, pageSize = pageSize });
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

        private void ComboEstadoAeronavePA()
        {
            List<T_MAE_ESTADO_AERONAVE_PA> estadoaeronave = new T_MAE_ESTADO_AERONAVE_PA_LN().prd_select_estado_aeronave_pa();
            ViewBag.Listaestadoaeronave = estadoaeronave;
        }

        public JsonResult VerificaEstadoPA(string xid_estado_aeronave)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string mesage = "";
            try
            {
                int id_estado = Convert.ToInt32(xid_estado_aeronave);
                
                if (id_estado == (int)EnumEstadoMatriculaPA.CompletoEnviado)
                {
                    result["flag"] = 1;
                    mesage = "Esta habilitado para Realizar el cambio";
                }
                else
                {
                    result["flag"] = 0;
                    mesage = "No esta habilitado para Realizar el cambio";
                }

                if (!Convert.ToBoolean(result["flag"]))
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = mesage
                    }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                mesage = ex.Message.ToString();
                return Json(new
                {
                    rpta = false,
                    errores = mesage
                }, JsonRequestBehavior.AllowGet);
            }


            return Json(new
            {
                rpta = true,
                errores = mesage,
                url = Url.Action("IndexHabilita")
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult VerificaEstadoPA2(string xid_estado_aeronave)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            string mesage = "";
            try
            {
                int id_estado = Convert.ToInt32(xid_estado_aeronave);

                if (id_estado == (int)EnumEstadoMatriculaPA.CompletoSinEnviar)
                {
                    result["flag"] = 1;
                    mesage = "Esta habilitado para Realizar el cambio";
                }
                else
                {
                    result["flag"] = 0;
                    mesage = "No esta habilitado para Realizar el cambio";
                }

                if (!Convert.ToBoolean(result["flag"]))
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = mesage
                    }, JsonRequestBehavior.AllowGet);
                }

            }
            catch (Exception ex)
            {
                mesage = ex.Message.ToString();
                return Json(new
                {
                    rpta = false,
                    errores = mesage
                }, JsonRequestBehavior.AllowGet);
            }


            return Json(new
            {
                rpta = true,
                errores = mesage,
                url = Url.Action("IndexHabilita")
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult ChangueEstadoPA(string xid_aeronave_pa, string str_matricula, string xid_estado_aeronave)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            int id_new_estado = (int)EnumEstadoMatriculaPA.CompletoSinEnviar;

            result = new T_GENM_BANDEJA_LN().prd_Changue_estadoPA(xid_aeronave_pa, str_matricula, xid_estado_aeronave, id_new_estado);

            return Json(new
            {
                rpta = true,
                errores = result,
                url = Url.Action("IndexHabilita")
            }, JsonRequestBehavior.AllowGet);

        }

        public JsonResult ChangueEstadoPA2(string xid_aeronave_pa, string str_matricula, string xid_estado_aeronave)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            int id_new_estado = (int)EnumEstadoMatriculaPA.CompletoEnviado;

            result = new T_GENM_BANDEJA_LN().prd_Changue_estadoPA(xid_aeronave_pa, str_matricula, xid_estado_aeronave, id_new_estado);

            return Json(new
            {
                rpta = true,
                errores = result,
                url = Url.Action("IndexHabilita")
            }, JsonRequestBehavior.AllowGet);

        }


    }
}
