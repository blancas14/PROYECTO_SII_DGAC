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
    public class AsociarEvalMedicaController : baseController
    {
        //
        // GET: /AsociarEvalMedica/
        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }
                
        [UserSystem]
        public ActionResult AsociarEvalMedica(string Id_Licencia = "", string Id_Personal_Aeronautico = "", string Id_Tipo_Licencia = "")
        {
            int Tipo_Licencia = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Tipo_Licencia.ToString().Trim(), VariablesWeb.AuthKey));
            
            T_MAE_TIPO_LICENCIA l_Mae_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
            l_Mae_Tipo_Licencia.XID_TIPO_LICENCIA = Id_Tipo_Licencia;
            l_Mae_Tipo_Licencia = new T_MAE_TIPO_LICENCIA_LN().prd_det_tipo_Licencia(l_Mae_Tipo_Licencia);

            T_GENM_PERSONAL_AERONAUTICO l_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO();
            l_Personal_Aeronautico.XID_PERSONAL_AERONAUTICO = Id_Personal_Aeronautico;
            l_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_valida_persona_aeronautico(l_Personal_Aeronautico.XID_PERSONAL_AERONAUTICO);
            
            T_GENM_RES_EVAL_EXAMEN l_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();

            l_T_GENM_RES_EVAL_EXAMEN.XNUMERO_DOCUMENTO = l_Personal_Aeronautico.NUMERO_DOCUMENTO.ToString().Trim();
            l_T_GENM_RES_EVAL_EXAMEN.XID_TIPO_LICENCIA = Id_Tipo_Licencia;
            l_T_GENM_RES_EVAL_EXAMEN.XID_LICENCIA = Id_Licencia;
            ViewData["XDESTIPLICENCIA"] = l_Mae_Tipo_Licencia.DESCRIPCION_ESPANOL;
            ViewBag.ListaTipoTramite = new T_MAE_TRAMITE_EVALUACION_LN().prd_sel_tramite_eval();

            string Id_Sin_Asociar = Convert.ToString((int)UtilFactoria.EnumEvalMedica.SinAsociar);
            string Id_Asociado = Convert.ToString((int)UtilFactoria.EnumEvalMedica.Asociado);
            

           /* if (Tipo_Licencia == (int)EnumTipoLicencia.Id_Piloto_Comercial_Avión || Tipo_Licencia == (int)EnumTipoLicencia.Id_Piloto_Tla_Avion )
            {*/
                ViewData["XSINASOCIADO"] = CShrapEncryption.EncryptString(Id_Sin_Asociar.Trim(), VariablesWeb.AuthKey).ToString();
                ViewData["XASOCIADO"] = CShrapEncryption.EncryptString(Id_Asociado.Trim(), VariablesWeb.AuthKey).ToString();            
                
                return PartialView("AsociarEvalOtraLicencia", l_T_GENM_RES_EVAL_EXAMEN);
            /*}
            else
            {
                ViewData["XSINASOCIADO"] = CShrapEncryption.EncryptString(Id_Sin_Asociar.Trim(), VariablesWeb.AuthKey).ToString();                
                
                return PartialView("AsociarEvaluacion", l_T_GENM_RES_EVAL_EXAMEN);
            }*/
            
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarEvalMedAsociarLic(string objNumeroDoc , string objTipoLicencia)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_MED_LIC = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_pag_eval_med_aso_lic(objNumeroDoc, objTipoLicencia);

            return Json(new { l_GENM_RES_EVAL_MED_LIC = l_GENM_RES_EVAL_MED_LIC });
        }

        
        [UserSystem]
        [HttpPost]
        public JsonResult ListarEvalAsociarLic(string objNumeroDoc, string objTipoLicencia)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_LICENCIA = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_pag_eval_aso_lic(objNumeroDoc, objTipoLicencia);

            return Json(new { l_GENM_RES_EVAL_LICENCIA = l_GENM_RES_EVAL_LICENCIA });
        }

        [UserSystem]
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
                //beReporte = System.Convert.ToBase64String(beReporte.REPORTE),
                beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveAsociarEvalMedica (T_GEND_LICENCIA_EVA_MED objAsociaLincenciaEvalMed, T_GENM_EVALUACION_LIC objEvaluacionLic)
        {
            Dictionary<string, object> resultliceva = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultevalic = new Dictionary<string, object>();

            try
            {
                if (!DataUtil.NullString(objAsociaLincenciaEvalMed.XID_LICENCIA).Trim().Equals(string.Empty))
                {
                    objAsociaLincenciaEvalMed.FEC_REG = DateTime.Now;
                    objAsociaLincenciaEvalMed.FEC_REG = Variables.FechaHoy;
                    objAsociaLincenciaEvalMed.FLG_ESTADO = true;
                    objAsociaLincenciaEvalMed.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    resultliceva = new T_GEND_LICENCIA_EVA_MED_LN().prd_inserta_licen_eval_med(objAsociaLincenciaEvalMed);

                    if (!Convert.ToBoolean(resultliceva["flag"]))
                    {
                        lista.Add("*", resultliceva["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        objEvaluacionLic.FEC_REG = DateTime.Now;
                        objEvaluacionLic.FEC_REG = Variables.FechaHoy;
                        objEvaluacionLic.FECHA_EXPEDICION = DateTime.Now;
                        objEvaluacionLic.FECHA_EXPEDICION = Variables.FechaHoy;
                        objEvaluacionLic.FECHA_PROX_EVALUACION = DateTime.Now;
                        objEvaluacionLic.FECHA_PROX_EVALUACION = Variables.FechaHoy;
                        objEvaluacionLic.FLG_ESTADO = true;
                        objEvaluacionLic.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objEvaluacionLic.XID_LICENCIA_EVA_MED = CShrapEncryption.EncryptString(resultliceva["Id_Licencia_Eva_Med"].ToString(), VariablesWeb.AuthKey);
                      
                        resultevalic = new T_GENM_EVALUACION_LIC_LN().prd_inserta_eval_lic(objEvaluacionLic);

                        if (!Convert.ToBoolean(resultevalic["flag"]))
                        {
                            lista.Add("*", resultevalic["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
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
                Id_Evaluacion_Lic = CShrapEncryption.EncryptString(resultevalic["Id_Evaluacion_Lic"].ToString().Trim(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult AsociarEvalPandemia(string Id_Licencia = "", string Id_Personal_Aeronautico = "", string Id_Tipo_Licencia = "")
        {
            int Tipo_Licencia = Convert.ToInt32(CShrapEncryption.DecryptString(Id_Tipo_Licencia.ToString().Trim(), VariablesWeb.AuthKey));

            T_MAE_TIPO_LICENCIA l_Mae_Tipo_Licencia = new T_MAE_TIPO_LICENCIA();
            l_Mae_Tipo_Licencia.XID_TIPO_LICENCIA = Id_Tipo_Licencia;
            l_Mae_Tipo_Licencia = new T_MAE_TIPO_LICENCIA_LN().prd_det_tipo_Licencia(l_Mae_Tipo_Licencia);

            T_GENM_PERSONAL_AERONAUTICO l_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO();
            l_Personal_Aeronautico.XID_PERSONAL_AERONAUTICO = Id_Personal_Aeronautico;
            l_Personal_Aeronautico = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_valida_persona_aeronautico(l_Personal_Aeronautico.XID_PERSONAL_AERONAUTICO);

            T_GENM_RES_EVAL_EXAMEN l_T_GENM_RES_EVAL_EXAMEN = new T_GENM_RES_EVAL_EXAMEN();

            l_T_GENM_RES_EVAL_EXAMEN.XNUMERO_DOCUMENTO = l_Personal_Aeronautico.NUMERO_DOCUMENTO.ToString().Trim();
            l_T_GENM_RES_EVAL_EXAMEN.XID_TIPO_LICENCIA = Id_Tipo_Licencia;
            l_T_GENM_RES_EVAL_EXAMEN.XID_LICENCIA = Id_Licencia;
            ViewData["XDESTIPLICENCIA"] = l_Mae_Tipo_Licencia.DESCRIPCION_ESPANOL;
            ViewBag.ListaTipoTramite = new T_MAE_TRAMITE_EVALUACION_LN().prd_sel_tramite_eval();

            string Id_Sin_Asociar = Convert.ToString((int)UtilFactoria.EnumEvalMedica.SinAsociar);
            string Id_Asociado = Convert.ToString((int)UtilFactoria.EnumEvalMedica.Asociado);

            ViewData["XSINASOCIADO"] = CShrapEncryption.EncryptString(Id_Sin_Asociar.Trim(), VariablesWeb.AuthKey).ToString();
            ViewData["XASOCIADO"] = CShrapEncryption.EncryptString(Id_Asociado.Trim(), VariablesWeb.AuthKey).ToString();

            return PartialView("AsociarEvalPandemia", l_T_GENM_RES_EVAL_EXAMEN);
            
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarEvalPorPandemia(string objNumeroDoc)
        {
            List<T_GENM_RES_EVAL_EXAMEN> l_GENM_RES_EVAL_MED_LIC = new T_GENM_RES_EVAL_EXAMEN_LN().prd_sel_apto_pandemia(objNumeroDoc);

            return Json(new { l_GENM_RES_EVAL_MED_LIC = l_GENM_RES_EVAL_MED_LIC });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveAsociarEvalPandemia(T_GEND_LICENCIA_EVA_MED objAsociaLincenciaEvalMed)
        {
            Dictionary<string, object> resultliceva = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultevalic = new Dictionary<string, object>();

            try
            {
                if (!DataUtil.NullString(objAsociaLincenciaEvalMed.XID_LICENCIA).Trim().Equals(string.Empty))
                {
                    objAsociaLincenciaEvalMed.FEC_REG = DateTime.Now;
                    objAsociaLincenciaEvalMed.FEC_REG = Variables.FechaHoy;
                    objAsociaLincenciaEvalMed.FLG_ESTADO = true;
                    objAsociaLincenciaEvalMed.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    resultliceva = new T_GEND_LICENCIA_EVA_MED_LN().prd_inserta_licen_pandemia(objAsociaLincenciaEvalMed);

                    if (!Convert.ToBoolean(resultliceva["flag"]))
                    {
                        lista.Add("*", resultliceva["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
