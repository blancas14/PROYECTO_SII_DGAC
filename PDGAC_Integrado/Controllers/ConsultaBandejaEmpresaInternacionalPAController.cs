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
using UtilesWeb;

namespace PDGAC_Integrado.Controllers
{
    public class ConsultaBandejaEmpresaInternacionalPAController : baseController
    {
        //
        // GET: /ConsultaBandejaEmpresa/

        [UserSystemAttribute]
        public ActionResult Index(string txtMatricula = "", string txtSerie = "", string filtro_Tipo_Aeronave = "", string filtro_Tipo_Servicio = "", string filtro_Estado_Aeronave = "", string btnBuscar = "")
        {

            ViewData["XRAZON_SOCIAL_"] = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;

            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

            ComboTipoAeronavePA();

            ComboTipoServicioPA();

            ComboEstadoAeronavePA();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaConsultaBandejaEmpresa", l_GENM_CONSULBANDEJAEMPRESA);
            }
            else
            {
                return View(l_GENM_CONSULBANDEJAEMPRESA);
            }
        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaBandejaEmpresa(string txtMatricula, string txtSerie, string In_TipoAeronave, string XESTADO, int page = 0, int pageSize = 10)
        {
            List<T_GENM_BANDEJA_INTER_PA> l_GENM_CONSULBANDEJAEMPRESA = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_emp_inter_bandeja(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, txtMatricula, In_TipoAeronave, XESTADO, page, pageSize);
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
            List<T_MAE_ESTADO_BANDEJA_INTER_PA> estadoaeronave = new T_MAE_ESTADO_BANDEJA_INTER_PA_LN().prd_select_est_bandeja_inter_pa();
            ViewBag.Listaestadoaeronave = estadoaeronave;
        }

        private void ComboRazonSocialPA()
        {
            ViewBag.ListaPersonaJuridica = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_per_juridica();
        }

        [UserSystemAttribute]
        public ActionResult Bandeja(string txtMatricula = "", string txtSerie = "", string filtro_Tipo_Aeronave = "", string filtro_Tipo_Servicio = "", string filtro_Estado_Aeronave = "", string btnBuscar = "")
        {

            ViewData["XRAZON_SOCIAL_"] = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;

            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new List<T_GENM_BANDEJA>();

            ComboTipoAeronavePA();

            ComboTipoServicioPA();

            ComboEstadoAeronavePA();

            ComboRazonSocialPA();


            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaBandeja(string RazonSocial, string txtMatricula, string txtSerie, string In_TipoAeronave, string XESTADO, int page = 0, int pageSize = 10)
        {
            List<T_GENM_BANDEJA_INTER_PA> l_GENM_CONSULBANDEJAEMPRESA = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_emp_inter_bandeja(RazonSocial, txtMatricula, In_TipoAeronave, XESTADO, page, pageSize);
            try
            {
                pageSize = l_GENM_CONSULBANDEJAEMPRESA[0].TotalVirtual;
            }
            catch
            {
                pageSize = 0;
            }
            return Json(new { l_GENM_CONSULBANDEJAEMPRESA = l_GENM_CONSULBANDEJAEMPRESA, pageSize = DataUtil.ObjectToInt32(pageSize) });
        }
    }
}
