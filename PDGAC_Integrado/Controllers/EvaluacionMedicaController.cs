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
    public class EvaluacionMedicaController : baseController
    {
        //
        // GET: /EvaluacionMedica/
        [UserSystemAttribute]
        public ActionResult Index(string XNUMERO_DOCUMENTO = "")
        {
            //NUMERODOCUMENTO = CShrapEncryption.EncryptString("45609768".ToString().Trim(), VariablesWeb.AuthKey);


            T_GENM_RES_EVAL_EXAMEN l_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_nombre_paciente(XNUMERO_DOCUMENTO);

            string Id_Sin_Asociar = Convert.ToString((int)UtilFactoria.EnumEvalMedica.SinAsociar);
            string Id_Asociado = Convert.ToString((int)UtilFactoria.EnumEvalMedica.Asociado);
            string Id_Rechazada = Convert.ToString((int)UtilFactoria.EnumEvalMedica.Rechazado);

            ViewData["XSINASOCIADO"] = CShrapEncryption.EncryptString(Id_Sin_Asociar.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XASOCIADO"] = CShrapEncryption.EncryptString(Id_Asociado.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XRECHAZADO"] = CShrapEncryption.EncryptString(Id_Rechazada.Trim(), VariablesWeb.AuthKey).ToString();

            if (l_T_GENM_RES_EVAL_EXAMEN == null )
            {
                ViewData["XNUMERO_DOCUMENTO"] = '0';
                return View();
            }
            else {
                ViewData["XNOMBRE_COMPLETO"] = l_T_GENM_RES_EVAL_EXAMEN.XNOMBRE_COMPLETO;
                ViewData["XNUMERO_DOCUMENTO"] = l_T_GENM_RES_EVAL_EXAMEN.XNUMERO_DOCUMENTO;
                ViewData["XPERSONAL_AERONAUTICO"] = l_T_GENM_RES_EVAL_EXAMEN.ID_PERSONAL_AERONAUTICO;
                
                return View(l_T_GENM_RES_EVAL_EXAMEN);
            }

        }

        public ActionResult AsociarEvaluacion()
        {
            return PartialView();
        }
               
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEvalMedSinAsociar(string objNumeroDocumento)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_pag_eval_med_sinasoc(objNumeroDocumento);

            return Json(new { l_GENM_RES_EVAL_EXAMEN = l_GENM_RES_EVAL_EXAMEN  });
        }

        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAsociadas(string objNumeroDocumento)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN_ASOCIADAS = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_pag_eval_med_asociada(objNumeroDocumento);

            return Json(new { l_GENM_RES_EVAL_EXAMEN_ASOCIADAS = l_GENM_RES_EVAL_EXAMEN_ASOCIADAS });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAsociadasDetalle(string objidLicencia)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN_ASOCIADAS_DETALLE = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_pag_eval_med_asoc_det(objidLicencia);

            return Json(new { l_GENM_RES_EVAL_EXAMEN_ASOCIADAS_DETALLE = l_GENM_RES_EVAL_EXAMEN_ASOCIADAS_DETALLE });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEvalMedRechazada(string objNumeroDocumento)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_EXAMEN_RECHAZA = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_pag_eval_med_rechazada(objNumeroDocumento);

            return Json(new { l_GENM_RES_EVAL_EXAMEN_RECHAZA = l_GENM_RES_EVAL_EXAMEN_RECHAZA });
        }
        /*
        [UserSystem]
        [HttpGet]
        public ActionResult VerEvaluacionMedica(string XID_NRO_EVAL_FICHA = "")
        {
            BEReporte beReporte = new BEReporte();


            beReporte.NOMBRE_REPORTE = "Planvigilancia/rptOficioInspeccionBase.rdl";

            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_OFICIO_INSPECCION", Str_Value = CShrapEncryption.DecryptString(XID_NRO_EVAL_FICHA, VariablesWeb.AuthKey) });

            beReporte.REPORTE = ReportLibrary.DescargaArchivos(lParameter, beReporte.NOMBRE_REPORTE);

            return PartialView("VerEvaluacionMedica", beReporte);
        }
        */
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerEvaluacionMedicaRpt(string XID_NRO_EVAL_FICHA = "", string XOPCIONEVALMED = "")
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                int OpcionEvalMed = Convert.ToInt32(CShrapEncryption.DecryptString(XOPCIONEVALMED, VariablesWeb.AuthKey));

                if (OpcionEvalMed == (int)EnumEvalMedica.SinAsociar)
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptEvalMedNoAsoc.rdl";
                }
                else if (OpcionEvalMed == (int)EnumEvalMedica.Asociado)
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptEvalMedAsoc.rdl";
                }
                else
                {
                    beReporte.NOMBRE_REPORTE = "Licencias/rptEvalMedNoAsoc.rdl";
                }


                //beReporte.NOMBRE_REPORTE = "Planvigilancia/rptOficioInspeccionBase.rdl";

                beReporte.RUTA_REPORTE = "";

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_EVAL_NUMERO_FICHA", Str_Value = CShrapEncryption.DecryptString(XID_NRO_EVAL_FICHA, VariablesWeb.AuthKey) });

                beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

                
            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult RechazarEvaluacion(string Index = "")
        {
            T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = Index;
            }

            return PartialView("RechazarEvaluacion", o_GENM_RES_EVAL_EXAMEN); 

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRechazarEvaluacionMedica(T_GENM_RES_EVAL_EXAMEN objRechazarEvaluacion)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {



                objRechazarEvaluacion.FEC_ACT = DateTime.Now;

                if (!DataUtil.NullString(objRechazarEvaluacion.XID_RES_EVAL_EXAMEN).Trim().Equals(string.Empty))
                {
                    objRechazarEvaluacion.FEC_ACT = Variables.FechaHoy;
                    objRechazarEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_RES_EVAL_EXAMEN_LN().prd_rechaza_eval_medica(objRechazarEvaluacion);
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
                else
                {
                    CCorreo mail = new CCorreo();
                    StringBuilder MailBody = new T_GENM_RES_EVAL_EXAMEN_LN().prd_mail_eval_medica_rechazada(objRechazarEvaluacion.XID_RES_EVAL_EXAMEN);
                    // envio de correo al personal de licencias
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_FAP_LN().prd_mail_eval_medico();
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "Evaluación Rechazada", MailBody, "", "", "");
                    // envio de correo al personal del centro medico
                    List<T_GENM_CONTACTO> l_T_Genm_Contacto = new T_GENM_FAP_LN().prd_lista_contacto_emp(objRechazarEvaluacion.XID_RES_EVAL_EXAMEN);
                    mail.EnviarCorreoDS(mail.ContactoSerializado(l_T_Genm_Contacto), "Evaluación Rechazada", MailBody, "", "", "");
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

        [UserSystemAttribute]
        public ActionResult ResumenEvaluacionMedica(string XNUMERO_DOCUMENTO = "")
        {
            //NUMERODOCUMENTO = CShrapEncryption.EncryptString("45609768".ToString().Trim(), VariablesWeb.AuthKey);


            T_GENM_RES_EVAL_EXAMEN l_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_nombre_paciente(XNUMERO_DOCUMENTO);

            string Id_Sin_Asociar = Convert.ToString((int)UtilFactoria.EnumEvalMedica.SinAsociar);
            string Id_Asociado = Convert.ToString((int)UtilFactoria.EnumEvalMedica.Asociado);
            string Id_Rechazada = Convert.ToString((int)UtilFactoria.EnumEvalMedica.Rechazado);

            ViewData["XSINASOCIADO"] = CShrapEncryption.EncryptString(Id_Sin_Asociar.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XASOCIADO"] = CShrapEncryption.EncryptString(Id_Asociado.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XRECHAZADO"] = CShrapEncryption.EncryptString(Id_Rechazada.Trim(), VariablesWeb.AuthKey).ToString();

            if (l_T_GENM_RES_EVAL_EXAMEN == null)
            {
                ViewData["XNUMERO_DOCUMENTO"] = '0';
                return View();
            }
            else
            {
                ViewData["XNOMBRE_COMPLETO"] = l_T_GENM_RES_EVAL_EXAMEN.XNOMBRE_COMPLETO;
                ViewData["XNUMERO_DOCUMENTO"] = l_T_GENM_RES_EVAL_EXAMEN.XNUMERO_DOCUMENTO;
                ViewData["XPERSONAL_AERONAUTICO"] = l_T_GENM_RES_EVAL_EXAMEN.ID_PERSONAL_AERONAUTICO;

                return View(l_T_GENM_RES_EVAL_EXAMEN);
            }

        }
    }
}
