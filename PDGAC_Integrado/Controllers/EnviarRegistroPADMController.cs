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
    public class EnviarRegistroPADMController : baseController
    {
        //
        // GET: /EnviarRegistroPADM/

        [UserSystemAttribute]
        public ActionResult Index()
        {

            //ViewData["XRAZON_SOCIAL_"] = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;

            //T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            List<T_GENM_BANDEJA> l_GENM_REGISTROPA = new List<T_GENM_BANDEJA>();

            ViewBag.ListaPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social_pa();

            return View(l_GENM_REGISTROPA);


            /*
            ViewBag.IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;
            if (ViewBag.IDPERSONAJURIDICA == null)
            {
                return RedirectToAction("Index", "SeleccionarEmpresaPA");
            }

            List<T_GENM_BANDEJA> l_GENM_REGISTROPA = new T_GENM_BANDEJA_LN().prd_select_registro_pa(rdbEnvio);

            if (l_GENM_REGISTROPA.Count == 0)
            {
                l_GENM_REGISTROPA = new T_GENM_BANDEJA_LN().prd_select_registro_pa(rdbEnvio);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaRegistroPA", l_GENM_REGISTROPA);
            }
            else
            {
                return View(l_GENM_REGISTROPA);
            }
             * */
        }

        public JsonResult ListaRegistroPA(string objrdbEnvio, string objRazonSocial, string objMatricula)
        {
            List<T_GENM_BANDEJA> l_GENM_REGISTROPA = new T_GENM_BANDEJA_LN().prd_select_registro_padm(objrdbEnvio, objRazonSocial, objMatricula);
            return Json(new { l_GENM_REGISTROPA = l_GENM_REGISTROPA });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroPA(List<T_GEND_AERONAVE_PA_BANDEJA> objBandeja, string Persona_Juridica)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                foreach (T_GEND_AERONAVE_PA_BANDEJA OBBANDEJA in objBandeja)
                {
                    OBBANDEJA.FEC_ACT = DateTime.Now;
                    OBBANDEJA.FEC_REG = DateTime.Now;
                    // OBBANDEJA.FEC_RECEPCIONADO = DateTime.Now;

                    OBBANDEJA.FEC_REG = Variables.FechaHoy;
                    OBBANDEJA.FEC_ACT = Variables.FechaHoy;
                    OBBANDEJA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBBANDEJA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBBANDEJA.FLG_ESTADO = true;
                    //OBBANDEJA.ID_USUARIO_ORIGEN = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBBANDEJA.ID_USUARIO_ENVIO = 4;
                    //OBBANDEJA.FEC_RECEPCIONADO = Variables.FechaHoy;

                    result = new T_GEND_AERONAVE_PA_BANDEJA_LN().prd_inserta_bandeja_envio(OBBANDEJA);

                    if (DataUtil.NullString(Persona_Juridica).Trim().Equals(string.Empty))
                    {
                        Persona_Juridica = result["In_XID_PersonaJuridica"].ToString();
                    }

                    //new T_GEND_AERONAVE_PA_BANDEJA_LN().prd_reg_aeronave_cambios_pa(OBBANDEJA, VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA);
                    new T_GEND_AERONAVE_PA_BANDEJA_LN().prd_reg_aeronave_cambios_pa(OBBANDEJA, Persona_Juridica);
                }

                CCorreo mail = new CCorreo();

                if (!objBandeja[0].XID_AERONAVE_PA_BANDEJA.Equals(0))
                {
                    StringBuilder MailBody = new StringBuilder();
                    MailBody.Append(MailCoordinadorTecnico());
                    mail.EnviarCorreo("jrojasp@mtc.gob.pe", "REGISTROS DE AERONAVE", MailBody, "", "", "");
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

        public string MailCoordinadorTecnico()
        {
            List<T_GENM_BANDEJA> lBandeja = new List<T_GENM_BANDEJA>();
            StringBuilder correoHtml = new StringBuilder();

            lBandeja = new T_GENM_BANDEJA_LN().prd_select_informacion_ct();

            if (lBandeja.Count == 0)
            {
                correoHtml.Append("No hay historicos registrados");
            }
            else
            {
                //string detalleAerolinea = objBandeja[0].XID_AEROLINEA.Trim().ToUpper();
                //historicoHtml.Append("<h2>HISTORICO DE VUELOS SELECCIONADOS: " + detalleAerolinea + "</h2><br>");
                correoHtml.Append("<h2>HISTORICO DE REGISTRO DE AERONAVE: </h2><br>");
                correoHtml.Append("<br>");

                correoHtml.Append("<table border='1'>");
                correoHtml.Append("<thead>");
                correoHtml.Append("<tr>");
                correoHtml.Append("<td><strong>RAZON SOCIAL</strong></td>");
                correoHtml.Append("<td><strong>NRO REGISTROS</strong></td>");
                correoHtml.Append("</tr>");
                correoHtml.Append("</thead>");

                correoHtml.Append("<tbody>");

                foreach (T_GENM_BANDEJA objBandejas in lBandeja)
                {
                    correoHtml.Append("<tr>");
                    correoHtml.Append("<td>" + objBandejas.XRAZONSOCIAL.ToString().Trim() + "</td>");
                    correoHtml.Append("<td>" + objBandejas.XCOUNT + "</td>");
                    correoHtml.Append("</tr>");
                }

                correoHtml.Append("</tbody>");
                correoHtml.Append("</table>");
            }
            return correoHtml.ToString().Trim();
        }

    }
}
