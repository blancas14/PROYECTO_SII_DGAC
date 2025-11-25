using Entidades;
using Entidades.Base;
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
    public class ExtranetController : baseController
    {
        //
        // GET: /Extranet/

        [UserSystem]
        public ActionResult PersonalAeronauticoExtranet()
        {
            var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_buscar_per_aer_pj(Id_Empresa);

            if (VariablesWeb.oT_Genm_Personal != null)
            {
                o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = VariablesWeb.oT_Genm_Personal.APELLIDOS;
                o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Personal.NOMBRE_COMPLETO;
                o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.NUMERO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.ID_TIPO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Personal.ID_PERSONA_JURIDICA;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = VariablesWeb.oT_Genm_Personal.ID_TIPO_FUNCION;
            }

            o_GENM_PERSONAL_AERONAUTICO.XRAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Empresa.Trim(), VariablesWeb.AuthKey));
            o_GENM_PERSONAL_AERONAUTICO.FLG_VIGENTE = true;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        [UserSystem]
        public ActionResult PerAeronauticoExtranet()
        {
            var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_buscar_per_aer_pj(Id_Empresa);

            if (VariablesWeb.oT_Genm_Personal != null)
            {
                o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = VariablesWeb.oT_Genm_Personal.APELLIDOS;
                o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Personal.NOMBRE_COMPLETO;
                o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.NUMERO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.ID_TIPO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Personal.ID_PERSONA_JURIDICA;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = VariablesWeb.oT_Genm_Personal.ID_TIPO_FUNCION;
            }

            o_GENM_PERSONAL_AERONAUTICO.XRAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Empresa.Trim(), VariablesWeb.AuthKey));

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        [UserSystem]
        public ActionResult ListarPersonalAeronautico(T_GENM_PERSONAL_AERONAUTICO oGenmPersonalAeronautico, int page = 0, int pageSize = 10)
        {
            oGenmPersonalAeronautico.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_JURIDICA;

            var totalVirtual = 0;
            var lGenmPersonalAeronautico = new T_GENM_EXTRANET_LN().prd_pagina_personal_aeronautico(oGenmPersonalAeronautico, page, pageSize);

            if (lGenmPersonalAeronautico.Any()) totalVirtual = lGenmPersonalAeronautico.First().TotalVirtual;

            return Json(new { pageSize = totalVirtual, lGenmPersonalAeronautico = lGenmPersonalAeronautico }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult ConsultaLicenciasHabilitaciones(string XID_PERSONAL_AERONAUTICO, string XNUMERO_DOCUMENTO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_EXTRANET_LN().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            o_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = XNUMERO_DOCUMENTO;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        [UserSystem]
        public ActionResult ConsultaLicenciaPersonal(string XID_PERSONAL_AERONAUTICO, string XNUMERO_DOCUMENTO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_EXTRANET_LN().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            o_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = XNUMERO_DOCUMENTO;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }
        [UserSystem]
        public ActionResult ListadoCursos(string XID_PERSONAL_AERONAUTICO)
        {
            //var o_GENM_PERSONAL_AERONAUTICO = new 

            return View();
        }

        [UserSystem]
        public ActionResult VinculoLaboralExtranet(string XID_PERSONAL_AERONAUTICO)
        {
            var oGenmPersonalAeronautico = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);

            return View(oGenmPersonalAeronautico);
        }

        [UserSystem]
        public ActionResult AeronaveIndex()
        {
            var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            T_GENM_AERONAVE_PA o_T_GENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            o_T_GENM_AERONAVE_PA.XRAZONSOCIAL =  VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            o_T_GENM_AERONAVE_PA.listaMatricula = new T_GENM_AERONAVE_PA_LN().prd_list_matricula_pjExtranet("", Id_Empresa);
            o_T_GENM_AERONAVE_PA.XPERSONAJURIDICA = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey);

            return View(o_T_GENM_AERONAVE_PA);
        }
        /*
        [UserSystem]
        public JsonResult ListarContratos(T_GEND_VINCULO_LABORAL_PJ_PA oGendVinculoLaboral, int page = 0, int pageSize = 10)
        {
            oGendVinculoLaboral.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_JURIDICA;

            var totalVirtual = 0;
            var lGendVinculoLaboral = new T_GENM_EXTRANET_LN().prd_sel_pag_vinculo_laboral(oGendVinculoLaboral, page, pageSize);

            if (lGendVinculoLaboral.Any()) totalVirtual = lGendVinculoLaboral.First().TotalVirtual;

            return Json(new { pageSize = totalVirtual, lGendVinculoLaboral = lGendVinculoLaboral }, JsonRequestBehavior.AllowGet);
        }
        */
        [UserSystem]
        [HttpGet]
        public JsonResult ListaMatricula(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

                l_Autocomplete = new T_GENM_AERONAVE_PA_LN().prd_list_matricula_pj(Filtro, Id_Empresa);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult ListarInformacion(string MATRICULA = "")
        {
            List<BEConsultaInfoAeronavePA> List_ConsultaInformacion = new List<BEConsultaInfoAeronavePA>();

            List_ConsultaInformacion = new T_GENM_AERONAVE_PA_LN().prd_get_datos_aeronave_pj(MATRICULA);

            return PartialView("_ListaInformacion", List_ConsultaInformacion);
        }

        [HttpGet]
        [UserSystem]
        public ActionResult VctoEvaHab()
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();

            var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
            int Id_Persona_Juridica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Empresa.Trim(), VariablesWeb.AuthKey));

            o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            o_GENM_PERSONA_JURIDICA.l_TIPO_AERONAVE_MODELO = new T_GENM_HORA_LN().prd_tipo_aeronave(Id_Persona_Juridica);
            o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Id_Persona_Juridica;


            return View(o_GENM_PERSONA_JURIDICA);
        }

        [HttpGet]
        [UserSystem]
        public ActionResult rptVctoEvaHab(int ID_PERSONA_JURIDICA, int ID_TIPO_AERONAVE_MODELO)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptVctoEvaHab.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = ID_PERSONA_JURIDICA.ToString() });
            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_TIPO_AERONAVE_MODELO", Str_Value = ID_TIPO_AERONAVE_MODELO.ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        [UserSystem]
        public ActionResult EvaluacLic()
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
            var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
            int Id_Persona_Juridica = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Empresa.Trim(), VariablesWeb.AuthKey));

            o_GENM_PERSONA_JURIDICA.RAZON_SOCIAL = VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL;
            o_GENM_PERSONA_JURIDICA.ID_PERSONA_JURIDICA = Id_Persona_Juridica;

            return View(o_GENM_PERSONA_JURIDICA);
        }

        [HttpGet]
        public ActionResult rptEvaluacLic(int ID_PERSONA_JURIDICA)
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "Licencias/rptEvaluacLic.rdl";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_PERSONA_JURIDICA", Str_Value = ID_PERSONA_JURIDICA.ToString() });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return Json(beReporte, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult ExportToExcelAeronave(string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Listado de Matriculas.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");
            var Id_Empresa = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;
            ViewBag.file = new T_GENM_AERONAVE_PA_LN().rpt_ExportInformacionAeronave(Id_Empresa).ToString();
            return View();
        }

        [UserSystem]
        [HttpGet]
        public ActionResult NotificacionContratoPA(string XID_PERSONAL_AERONAUTICO)
        {
            string XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            var oRepresentanteLegal = new T_GENM_CONTACTO_LN().prd_pagina_Contacto_Rep_Legales(XPERSONA_JURIDICA).FirstOrDefault();
            var oPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_det_persona_juridica(XPERSONA_JURIDICA).FirstOrDefault();
            var oPersonalAeronautico = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_editar_personal_aeronautico(XID_PERSONAL_AERONAUTICO);
            var lLicencias = new T_GENM_LICENCIA_LN().prd_select_Licencia(XID_PERSONAL_AERONAUTICO);
            var lTipoFunciones = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();

            ViewBag.RepresentanteLegal = oRepresentanteLegal;
            ViewBag.PersonaJuridica = oPersonaJuridica;
            ViewBag.PersonalAeronautico = oPersonalAeronautico;
            ViewBag.Licencias = lLicencias;
            ViewBag.TipoFunciones = lTipoFunciones;

            var notificacionContratoPA = new NotificacionContratoPA();
            notificacionContratoPA.XID_CONTACTO = oRepresentanteLegal == null ? "" : oRepresentanteLegal.XCONTACTO;
            notificacionContratoPA.XID_PERSONA_JURIDICA = oPersonaJuridica == null ? "" : oPersonaJuridica.XPERSONAJURIDICA;
            notificacionContratoPA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            notificacionContratoPA.FECHA_TERMINO = null;

            return View(notificacionContratoPA);
        }
        /*
        [UserSystem]
        [HttpPost]
        public ActionResult NotificacionContratoPA(NotificacionContratoPA notificacionContratoPA)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            if (ModelState.IsValid)
            {
                notificacionContratoPA.FEC_REG = Variables.FechaHoy;
                notificacionContratoPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                notificacionContratoPA.FECHA_CONTRATO = Variables.FechaHoy;

                result = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_inserta_notificacion_contrato(notificacionContratoPA);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    ModelState.AddModelError("rpta", result["message"].ToString());

                    return View(notificacionContratoPA);
                }

                return RedirectToAction("VinculoLaboralExtranet", new { XID_PERSONAL_AERONAUTICO = notificacionContratoPA.XID_PERSONAL_AERONAUTICO });
            }

            string XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            var oRepresentanteLegal = new T_GENM_CONTACTO_LN().prd_pagina_Contacto_Rep_Legales(XPERSONA_JURIDICA).FirstOrDefault();
            var oPersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_det_persona_juridica(XPERSONA_JURIDICA).FirstOrDefault();
            var oPersonalAeronautico = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_editar_personal_aeronautico(notificacionContratoPA.XID_PERSONAL_AERONAUTICO);
            var lLicencias = new T_GENM_LICENCIA_LN().prd_select_Licencia(notificacionContratoPA.XID_PERSONAL_AERONAUTICO);
            var lTipoFunciones = new T_MAE_TIPO_FUNCION_LN().prd_select_tipo_funcion();

            ViewBag.RepresentanteLegal = oRepresentanteLegal;
            ViewBag.PersonaJuridica = oPersonaJuridica;
            ViewBag.PersonalAeronautico = oPersonalAeronautico;
            ViewBag.Licencias = lLicencias;
            ViewBag.TipoFunciones = lTipoFunciones;

            return View(notificacionContratoPA);
        }
        */
        [UserSystem]
        public ActionResult Contactos()
        {
            string XPERSONA_JURIDICA = VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA;

            var contactos = new T_GENM_CONTACTO_LN().prd_lista_contacto_emp(XPERSONA_JURIDICA, "%%");

            return PartialView(contactos);
        }
    }
}
