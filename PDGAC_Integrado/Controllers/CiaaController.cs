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
    public class CiaaController : baseController
    {
        //
        // GET: /Ciaa/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_buscar_personal_aeronautico();

            if (VariablesWeb.oT_Genm_Personal != null)
            {
                o_GENM_PERSONAL_AERONAUTICO.APELLIDOS = VariablesWeb.oT_Genm_Personal.APELLIDOS;
                o_GENM_PERSONAL_AERONAUTICO.NOMBRE_COMPLETO = VariablesWeb.oT_Genm_Personal.NOMBRE_COMPLETO;
                o_GENM_PERSONAL_AERONAUTICO.NUMERO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.NUMERO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_DOCUMENTO = VariablesWeb.oT_Genm_Personal.ID_TIPO_DOCUMENTO;
                o_GENM_PERSONAL_AERONAUTICO.ID_PERSONA_JURIDICA = VariablesWeb.oT_Genm_Personal.ID_PERSONA_JURIDICA;
                o_GENM_PERSONAL_AERONAUTICO.ID_TIPO_FUNCION = VariablesWeb.oT_Genm_Personal.ID_TIPO_FUNCION;
            }

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }

        [UserSystem]
        public ActionResult ListarPersonalAeronautico(T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO, int page = 0, int pageSize = 10)
        {
            Session["oT_Genm_Personal"] = o_GENM_PERSONAL_AERONAUTICO;

            List<T_GENM_PERSONAL_AERONAUTICO> l_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_pagina_personal_aeronautico(o_GENM_PERSONAL_AERONAUTICO, page, pageSize);

            pageSize = l_GENM_PERSONAL_AERONAUTICO.Count == 0 ? 0 : l_GENM_PERSONAL_AERONAUTICO[0].TotalVirtual;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_PERSONAL_AERONAUTICO }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult IndexExpediente(string XID_PERSONAL_AERONAUTICO)
        {
            T_GENM_EXPEDIENTE_LICENCIA o_TGENM_EXPEDIENTE_LICENCIA = new T_GENM_EXPEDIENTE_LICENCIA();
            T_GENM_PERSONAL_AERONAUTICO T_GENM_PERSONAL = new T_GENM_PERSONAL_AERONAUTICO();
            T_GENM_PERSONAL = new T_GEND_VINCULO_LABORAL_PJ_PA_LN().prd_dato_personal_Aeronautico(XID_PERSONAL_AERONAUTICO);
            o_TGENM_EXPEDIENTE_LICENCIA.TITULO = "Expediente: " + T_GENM_PERSONAL.NOMBRE_COMPLETO + " (CÓDIGO: " + T_GENM_PERSONAL.ID_PERSONAL_AERONAUTICO + ")";

            o_TGENM_EXPEDIENTE_LICENCIA.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            return View(o_TGENM_EXPEDIENTE_LICENCIA);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarLicencia(string objId_Personal_Aeronautico)
        {
            List<T_GENM_LICENCIA> l_GENM_LICENCIA = new T_GENM_LICENCIA_LN().prd_sel_pag_licencia(objId_Personal_Aeronautico);

            return Json(new { l_GENM_LICENCIA = l_GENM_LICENCIA });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarTipoExpediente(string objId_Licencia)
        {
            List<T_MAE_TIPO_EXPEDIENTE_LIC> l_GENM_TIPO_EXPEDIENTE_LIC = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_select_expediente_licencia(objId_Licencia);
            return Json(new { l_GENM_TIPO_EXPEDIENTE_LIC = l_GENM_TIPO_EXPEDIENTE_LIC });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarExpediente(string objId_Licencia, string objId_Tipo_Expediente, int page = 0, int pageSize = 10)
        {
            objId_Tipo_Expediente = objId_Tipo_Expediente.Equals("0") == true ? CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey) : objId_Tipo_Expediente;
            List<T_GENM_EXPEDIENTE_LICENCIA> l_GENM_EXPEDIENTE_LICENCIA = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_sel_pag_Expediente(objId_Licencia, objId_Tipo_Expediente, page, pageSize);

            pageSize = l_GENM_EXPEDIENTE_LICENCIA.Count == 0 ? 0 : l_GENM_EXPEDIENTE_LICENCIA[0].TotalVirtual;

            return Json(new { l_GENM_EXPEDIENTE_LICENCIA = l_GENM_EXPEDIENTE_LICENCIA, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string XID_EXPEDIENTE_LICENCIA)
        {
            T_GENM_EXPEDIENTE_LICENCIA o_Expediente = new T_GENM_EXPEDIENTE_LICENCIA();
            o_Expediente = new T_GENM_EXPEDIENTE_LICENCIA_LN().prd_detalle_Expediente(XID_EXPEDIENTE_LICENCIA);



            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaLicencias"];
            string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaExpedientesLic"];

            //string extension = Path.GetExtension(Archivo.FileName).ToLower();

            string Ruta_Documento =
                  @"\\" + server
                + @"\" + carpeta
                + @"\" + Expediente;


            Ruta_Documento = Ruta_Documento + @"\" + o_Expediente.NOMBRE_ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_Expediente.NOMBRE_ARCHIVO);
            return File(Ruta_Documento, contentType);
        }

        [UserSystem]
        public ActionResult ConsultaLicenciasHabilitaciones(string XID_PERSONAL_AERONAUTICO, string XNUMERO_DOCUMENTO)
        {
            T_GENM_PERSONAL_AERONAUTICO o_GENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_sel_rpt_licencia_hab(XID_PERSONAL_AERONAUTICO);
            o_GENM_PERSONAL_AERONAUTICO.XID_PERSONAL_AERONAUTICO = XID_PERSONAL_AERONAUTICO;
            o_GENM_PERSONAL_AERONAUTICO.XNUMERO_DOCUMENTO = XNUMERO_DOCUMENTO;

            return View(o_GENM_PERSONAL_AERONAUTICO);
        }


    }
}
