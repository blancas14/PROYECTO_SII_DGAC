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
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ConsultaBandejaEmpresaPAController : baseController
    {
        //
        // GET: /ConsultaBandejaEmpresa/
                
        [UserSystemAttribute]
        public ActionResult Index()
        {

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            ViewData["XPERSONA_JURIDICA_"] = oT_Genm_Usuario.XPERSONA_JURIDICA;

            string Id_Externo = Convert.ToString((int)UtilFactoria.EnumOrigenUsuario.Externo);
            ViewData["XEXTERNO_"] = CShrapEncryption.EncryptString(Id_Externo.Trim(), VariablesWeb.AuthKey).ToString();

            string ID_EST_REG_AERONAVE = Convert.ToString((int)UtilFactoria.EnumEstadoRegistroAeronave.COMPLETO_ENVIADO);
            ViewData["XEST_REG_AERONAVE_"] = CShrapEncryption.EncryptString(ID_EST_REG_AERONAVE.Trim(), VariablesWeb.AuthKey).ToString();

            List<T_GENM_BANDEJA> l_GENM_CONSULBANDEJAEMPRESA = new List<T_GENM_BANDEJA>();
            //Lista el Tipo de Aeronave
            ComboTipoAeronavePA();
            //Lista el Tipo de Servicio de la Aeronave
            ComboTipoServicioPA();
            //Lista el Estado de la Aeronave
            ComboEstadoAeronavePA();

            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_empresas_nacional().Where(p => p.XPERSONAJURIDICA == oT_Genm_Usuario.XPERSONA_JURIDICA).ToList();
            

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


    }
}
