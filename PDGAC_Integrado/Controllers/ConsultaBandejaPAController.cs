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
    public class ConsultaBandejaPAController : baseController
    {
        //
        // GET: /ConsultaBandeja/

        [UserSystemAttribute]
        public ActionResult Index(string txtRazonSocial = "", string txtMatricula = "", string txtSerie = "", string filtro_Tipo_Aeronave = "", string filtro_Tipo_Servicio = "", string btnBuscar = "")
        {


            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJA = new List<T_GENM_BANDEJA>();
            //Lista la Razón Social
            ComboRazonSocialPA();
            //Lista el Tipo de la Aeronave
            ComboTipoAeronavePA();
            //Lista el Tipo de Servicio de la Aeronave
            ComboTipoServicioPA();
                        
            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaConsultaBandeja", l_GENM_CONSULBANDEJA);
            }
            else
            {
                return View(l_GENM_CONSULBANDEJA);
            }
        }

        [UserSystemAttribute]
        public JsonResult ListarConsultaBandeja(string objtxtRazonSocial, string objtxtMatricula, string objtxtSerie, string objfiltro_Tipo_Aeronave, string objfiltro_Tipo_Servicio, int page = 0, int pageSize = 10)
        {
            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJA = new T_GENM_BANDEJA_LN().prd_select_bandeja_general(objtxtRazonSocial, objtxtMatricula, objtxtSerie, objfiltro_Tipo_Aeronave, objfiltro_Tipo_Servicio, page, pageSize);

            pageSize = l_GENM_CONSULBANDEJA.Count == 0 ? 0 : l_GENM_CONSULBANDEJA[0].TotalVirtual;
            
            return Json(new { l_GENM_CONSULBANDEJA = l_GENM_CONSULBANDEJA, pageSize = pageSize });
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
        private void ComboRazonSocialPA()
        {
            ViewBag.ListaPersonaJuridica = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_per_juridica();
        }

        


    }
}
