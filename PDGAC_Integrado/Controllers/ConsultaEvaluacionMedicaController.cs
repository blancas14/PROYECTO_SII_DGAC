using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class ConsultaEvaluacionMedicaController : baseController
    {
        //
        // GET: /ConsultaEvaluacionMedica/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_PACIENTE o_T_GENM_PACIENTE = new T_GENM_PACIENTE();

            ViewBag.ListaTipDocEval = new T_MAE_TIPO_DOCUMENTO_LN().prd_select_tipo_docu_eval();

            return View(o_T_GENM_PACIENTE);
        }

        [UserSystem]
        public JsonResult ListarPaciente(string objTipoDocumento, string objNumeroDocumento, string objApellidos, string objNombres, int page = 0, int pagesize = 10)
        {
            List<T_GENM_PACIENTE> l_GENM_PACEINTE = new T_GENM_PACIENTE_LN().prd_sel_pag_paciente(objTipoDocumento, objNumeroDocumento, objApellidos, objNombres, page, pagesize);

            pagesize = l_GENM_PACEINTE.Count == 0 ? 0 : l_GENM_PACEINTE[0].TotalVirtual;

            return Json(new { l_GENM_PACEINTE = l_GENM_PACEINTE, pageSize = pagesize });
        }

        [UserSystem]
        public ActionResult EvaluacionMedica( string Index = "" )
        {
            T_GENM_PACIENTE l_T_GENM_PACIENTE = new T_GENM_PACIENTE();
            l_T_GENM_PACIENTE = new T_GENM_PACIENTE_LN().prd_select_detalle_paciente(Index);

            T_GENM_RES_EVAL_EXAMEN o_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();

            string Id_Sin_Asociar = Convert.ToString((int)UtilFactoria.EnumEvalMedica.SinAsociar);
            ViewData["XSINASOCIADO"] = CShrapEncryption.EncryptString(Id_Sin_Asociar.Trim(), VariablesWeb.AuthKey).ToString();

            o_T_GENM_RES_EVAL_EXAMEN.XID_PACIENTE = Index;
            o_T_GENM_RES_EVAL_EXAMEN.XNOMBRE_COMPLETO = l_T_GENM_PACIENTE.NOMBRE_COMPLETO;
            o_T_GENM_RES_EVAL_EXAMEN.XNUMERO_DOCUMENTO = l_T_GENM_PACIENTE.PAC_NUMERO_DOCUMENTO;
            o_T_GENM_RES_EVAL_EXAMEN.XDES_TIPO_DCOUMENTO = l_T_GENM_PACIENTE.DES_TIPO_DOCUMENTO;
            o_T_GENM_RES_EVAL_EXAMEN.XDES_NACIONALIDAD = l_T_GENM_PACIENTE.PAC_NACIONALIDAD;

            return PartialView("EvaluacionMedica", o_T_GENM_RES_EVAL_EXAMEN);
        }

        [UserSystem]
        public JsonResult ListarEvaluacionMedica(string objPaciente, int page = 0, int pagesize = 3)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_EVALUACION_MEDICA = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_pag_evaluacion_medica(objPaciente, page, pagesize);

            pagesize = l_GENM_EVALUACION_MEDICA.Count == 0 ? 0 : l_GENM_EVALUACION_MEDICA[0].TotalVirtual;

            return Json(new { l_GENM_EVALUACION_MEDICA = l_GENM_EVALUACION_MEDICA, pageSize = pagesize });
        }

        [UserSystem]
        public ActionResult RechazarEvaluacion(string XEVAL_EXAM = "")
        {
           
            T_GENM_RES_EVAL_EXAMEN o_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();

            if (!DataUtil.NullString(XEVAL_EXAM).Trim().Equals(string.Empty))
            {
                o_GENM_RES_EVAL_EXAMEN.XID_RES_EVAL_EXAMEN = XEVAL_EXAM;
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

    }
}
