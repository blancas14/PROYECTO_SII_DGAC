using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;

namespace PDGAC_Integrado.Controllers
{
    public class SeleccionarEmpresaPAController : Controller
    {
        //
        // GET: /SeleccionarEmpresaPA/

        public ActionResult Index()
        {
            List<T_GENM_PERSONA_JURIDICA> l_GENM_EMPRESA = new List<T_GENM_PERSONA_JURIDICA>();
            //Lista la Razón Social
            ComboRazonSocialPA();

            return View(l_GENM_EMPRESA);
        }

        private void ComboRazonSocialPA()
        {
            ViewBag.ListaPersonaJuridica = new T_GENM_BANDEJA_INTER_PA_LN().prd_sel_per_juridica();
        }

        [HttpPost]
        [UserSystemAttribute]
        public JsonResult SelEmpresa(string XEMPRESA, string XRAZONSOCIAL, string XRUC, string XNOMBRE_COMERCIAL, string XDIRECCION)
        {
            VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA = XEMPRESA;

            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_det_persona_juridica(XEMPRESA);


            XRAZONSOCIAL = l_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL.ToString();            
            XRUC = l_GENM_PERSONA_JURIDICA[0].RUC;
            XNOMBRE_COMERCIAL = l_GENM_PERSONA_JURIDICA[0].NOMBRE_COMERCIAL.ToString();
            XDIRECCION = l_GENM_PERSONA_JURIDICA[0].DIRECCION.ToString();
            
            
            VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL = XRAZONSOCIAL;
            VariablesWeb.oT_Genm_Usuario.RUC = XRUC;
            VariablesWeb.oT_Genm_Usuario.NOMBRE_COMERCIAL = XNOMBRE_COMERCIAL;
            VariablesWeb.oT_Genm_Usuario.DIRECCION_COMPLETA = XDIRECCION;
            
           
            return Json(new { l_empresa = XEMPRESA, l_empresa_name = XRAZONSOCIAL, l_empresa_RUC = XRUC, l_empresa_comercial = XNOMBRE_COMERCIAL, l_empresa_direccion = XDIRECCION });
        }
    }
}
