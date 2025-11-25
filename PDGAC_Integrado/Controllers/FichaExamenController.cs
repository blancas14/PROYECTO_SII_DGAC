using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Configuration;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class FichaExamenController : baseController
    {
        public ActionResult Index()
        {
            int Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
            int Local_Medico = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_LOCAL_MEDICO).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_LOCAL_MEDICO.Trim(), VariablesWeb.AuthKey));
            T_GENM_FICHA_EXAMEN o_Ficha = new T_GENM_FICHA_EXAMEN();
            o_Ficha.XID_PERS_JUR_CENTRO_MED = CShrapEncryption.EncryptString(Id_Empresa.ToString(), VariablesWeb.AuthKey);
            o_Ficha.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(Local_Medico.ToString(), VariablesWeb.AuthKey);
            o_Ficha.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_Ficha = new T_GENM_FICHA_EXAMEN_LN().Prd_Obtener_Perfil_Usuario(o_Ficha);
            o_Ficha = new T_GENM_FICHA_EXAMEN_LN().Prd_Listas_Para_Busqueda(o_Ficha);

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);
            return View(o_Ficha);
        }

        [HttpPost]
        public JsonResult ListaFicha(string In_Xid_Pers_Jur_Centro_Med = "", int In_Id_Centro_Medico = 0, string In_Nombre = "", string In_Apellido_Paterno = "", string In_Apellido_Materno = "", int In_Id_Tipo_Documento = 0, string In_Numero_Documento = "", string In_Fecha_Inicio = "", string In_Fecha_Fin = "", int In_Id_Tipo_Motivo_Eva_Lic = 0, string In_Flg_Apto = "", bool In_Flg_Perfil_Medico_Evaluador = false, bool In_Flg_Perfil_Medico_Auditor = false, bool In_Flg_Perfil_Medico_Dgac = false, bool In_Flg_Registros_De_Hoy = false, int page = 0, int pageSize = 10)
        {
            int In_Id_Pers_Jur_Centro_Med = Convert.ToInt32(CShrapEncryption.DecryptString(In_Xid_Pers_Jur_Centro_Med, VariablesWeb.AuthKey));
            List<T_GENM_FICHA_EXAMEN> l_Lista_Certificado = new List<T_GENM_FICHA_EXAMEN>();
            l_Lista_Certificado = new T_GENM_FICHA_EXAMEN_LN().Prd_Pag_Ficha_Examen(In_Id_Pers_Jur_Centro_Med, In_Id_Centro_Medico, In_Nombre, In_Apellido_Paterno, In_Apellido_Materno, In_Id_Tipo_Documento, In_Numero_Documento, In_Fecha_Inicio, In_Fecha_Fin, In_Id_Tipo_Motivo_Eva_Lic, In_Flg_Apto, In_Flg_Perfil_Medico_Evaluador, In_Flg_Perfil_Medico_Auditor, In_Flg_Perfil_Medico_Dgac, In_Flg_Registros_De_Hoy, page, pageSize);
            pageSize = l_Lista_Certificado.Count == 0 ? 0 : l_Lista_Certificado[0].TotalVirtual;
            return Json(new { l_Lista = l_Lista_Certificado, pageSize = pageSize });
        }

        [UserSystem]
        public JsonResult Descalificar(string xid_ficha)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_FICHA_EXAMEN_LN().Prd_Descalificar_Ficha_Examen(xid_ficha);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = result["message"],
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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public JsonResult BloquearDesbloquearRevisionOtrosCentrosMedicos(string xid_ficha)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_FICHA_EXAMEN_LN().Prd_Bloquear_Desbloquear_Revision_Otros_Centros_Medicos(xid_ficha);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = result["message"],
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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public JsonResult RetirarDM(string xid_ficha)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_FICHA_EXAMEN_LN().Prd_Retirar_DM_Ficha_Examen(xid_ficha);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = result["message"],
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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public JsonResult EliminarFicha(string xid_ficha, string xid_pers_jur_centro_med)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_FICHA_EXAMEN_LN().Prd_Eliminar_Ficha_Examen(xid_ficha, xid_pers_jur_centro_med);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = result["message"],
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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DownloadFichaMedica(string XID_FICHA_EXAMEN)
        {
            BEReporte beReporte = new BEReporte();
            beReporte.NOMBRE_REPORTE = "Evaluaciones_Medicas/RptFichaMedica.rdl";
            beReporte.RUTA_REPORTE = "";
            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_FICHA_EXAMEN", Str_Value = CShrapEncryption.DecryptString(XID_FICHA_EXAMEN, VariablesWeb.AuthKey) });
            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);
            return PartialView(beReporte);
        }

        public ActionResult Registrar(string Index = "", string Xid_Empresa = "")
        {
            int Id_Empresa;
            int Local_Medico = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XID_LOCAL_MEDICO).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_LOCAL_MEDICO.Trim(), VariablesWeb.AuthKey));
            
            if (Xid_Empresa == "")
                Id_Empresa = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
            else
                Id_Empresa = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Xid_Empresa.Trim(), VariablesWeb.AuthKey));

            T_GENM_FICHA_EXAMEN o_Ficha = new T_GENM_FICHA_EXAMEN();
            o_Ficha.ID_FICHA_EXAMEN = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Ficha.ID_PERS_JUR_CENTRO_MED = Id_Empresa;
            o_Ficha = new T_GENM_FICHA_EXAMEN_LN().Prd_Get_Datos(o_Ficha.ID_FICHA_EXAMEN, o_Ficha.ID_PERS_JUR_CENTRO_MED);
            o_Ficha.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_Ficha = new T_GENM_FICHA_EXAMEN_LN().Prd_Obtener_Perfil_Usuario(o_Ficha);
            o_Ficha.o_T_GENM_EVALUACION_CLINICA.FLG_PERFIL_MEDICO_EXAMINADOR = o_Ficha.FLG_PERFIL_MEDICO_EXAMINADOR;
            o_Ficha.o_T_GENM_EVALUACION_CLINICA.FLG_PERFIL_MEDICO_EVALUADOR = o_Ficha.FLG_PERFIL_MEDICO_EVALUADOR;
            o_Ficha.o_T_GENM_EVALUACION_CLINICA.FLG_PERFIL_MEDICO_DGAC = o_Ficha.FLG_PERFIL_MEDICO_DGAC;
            o_Ficha.XID_PERS_JUR_CENTRO_MED = CShrapEncryption.EncryptString(Id_Empresa.ToString(), VariablesWeb.AuthKey);
            o_Ficha.XID_LOCAL_MEDICO = CShrapEncryption.EncryptString(Local_Medico.ToString(), VariablesWeb.AuthKey);
            o_Ficha.COMBO_GENERO = CShrapEncryption.EncryptString(((int)EnumGenero.FEMENINO).ToString(), VariablesWeb.AuthKey);
            return View(o_Ficha);
        }

        [AjaxOnly]
        public ActionResult AjaxGetProvincias(string XID_DEPARTAMENTO)
        {
            var lGenmProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XID_DEPARTAMENTO);
            return Json(new { Rpta = true, Provincias = lGenmProvincia }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        public ActionResult AjaxGetDistritos(string XID_PROVINCIA)
        {
            var lGenmDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(XID_PROVINCIA);
            return Json(new { Rpta = true, Distritos = lGenmDistrito }, JsonRequestBehavior.AllowGet);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveFichaExamen(T_GENM_FICHA_EXAMEN oFichaExamen)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, (string NombreReferencial, string NombreFile, string RutaFile)> listaAdjunto =new Dictionary<string, (string NombreReferencial, string NombreFile, string RutaFile)>();
            oFichaExamen = JsonConvert.DeserializeObject<T_GENM_FICHA_EXAMEN>(Request.Form["oFichaExamen"]);

            try       
            {
                foreach (string fileKey in Request.Files)
                {
                    var Documento_Adjunto = Request.Files[fileKey];
                    if (Documento_Adjunto != null && Documento_Adjunto.ContentLength > 0)
                    {
                        string Nombre_Archivo = "";
                        string Ruta_Archivo = "";
                        string message = "";
                        string nombrePaciente = oFichaExamen.SIGLA_CENTRO_MEDICO + " " + oFichaExamen.NUMERO_DOCUMENTO + " " + oFichaExamen.APELLIDO_PATERNO + " " + oFichaExamen.APELLIDO_MATERNO + " ";

                        if (!SaveArchivoFisico(Documento_Adjunto, nombrePaciente+fileKey, out Nombre_Archivo, out Ruta_Archivo, out message))
                        {
                            lista.Add("*", "No se guardó el documento adjunto. Error: " + message);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                            listaAdjunto.Add(fileKey, (Documento_Adjunto.FileName, Nombre_Archivo, Ruta_Archivo));
                        }
                    }
                }

                var xEleFamiliar = new XElement("ROW",
                from emp in oFichaExamen.l_T_GEND_FAMILIA_CLINICA
                select new XElement("T_GEND_FAMILIA_CLINICA",
                                new XElement("ID_FAMILIA_CLINICA", 0),
                                new XElement("ID_PARENTESCO", emp.XID_PARENTESCO),
                                new XElement("ID_ESTADO_PACIENTE", (emp.XID_ESTADO_PACIENTE == null || DataUtil.NullString(emp.XID_ESTADO_PACIENTE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_ESTADO_PACIENTE, VariablesWeb.AuthKey)),
                                new XElement("ASMA_ALERGIA", (emp.XASMA_ALERGIA == null || DataUtil.NullString(emp.XASMA_ALERGIA).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XASMA_ALERGIA, VariablesWeb.AuthKey)),
                                new XElement("CANCER", (emp.XCANCER == null || DataUtil.NullString(emp.XCANCER).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XCANCER, VariablesWeb.AuthKey)),
                                new XElement("DIABETES", (emp.XDIABETES == null || DataUtil.NullString(emp.XDIABETES).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XDIABETES, VariablesWeb.AuthKey)),
                                new XElement("CARDIACA", (emp.XCARDIACA == null || DataUtil.NullString(emp.XCARDIACA).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XCARDIACA, VariablesWeb.AuthKey)),
                                new XElement("DIGESTIVA", (emp.XDIGESTIVA == null || DataUtil.NullString(emp.XDIGESTIVA).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XDIGESTIVA, VariablesWeb.AuthKey)),
                                new XElement("RENAL", CShrapEncryption.DecryptString(emp.XRENAL, VariablesWeb.AuthKey))
                            ));

                var xEleEnfermedad = new XElement("ROW",
                from emp in oFichaExamen.l_T_GEND_ENFERMEDAD_FICHA
                select new XElement("T_GEND_ENFERMEDAD_FICHA",
                                new XElement("ID_ENFERMEDAD_FICHA", 0),
                                new XElement("ID_ENFERMEDAD", CShrapEncryption.DecryptString(emp.XID_ENFERMEDAD, VariablesWeb.AuthKey)),
                                new XElement("ID_ADVERBIO", CShrapEncryption.DecryptString(emp.XID_ADVERBIO, VariablesWeb.AuthKey))
                            ));

                var xEleItemEval = new XElement("ROW",
                from emp in oFichaExamen.o_T_GENM_EVALUACION_CLINICA.l_T_GEND_ITEM_EVAL_CLINICA_FICHA
                select new XElement("T_GEND_ITEM_EVAL_CLINICA_FICHA",
                                new XElement("ID_ITEM_EVAL_CLINICA_FICHA", 0),
                                new XElement("ID_ITEM_EVALUACION_CLINICA", emp.XID_ITEM_EVALUACION_CLINICA),
                                new XElement("ID_TIPO_RESULTADO_EXAMEN", CShrapEncryption.DecryptString(emp.XID_TIPO_RESULTADO_EXAMEN, VariablesWeb.AuthKey)),
                                new XElement("OBSERVACIONES", emp.OBSERVACIONES),
                                new XElement("ID_TIPO_CONTROL_MEDICO", (emp.XID_TIPO_CONTROL_MEDICO == null || DataUtil.NullString(emp.XID_TIPO_CONTROL_MEDICO).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_TIPO_CONTROL_MEDICO, VariablesWeb.AuthKey)),
                                new XElement("ID_MEDICO_EXA_ESP", (emp.XID_MEDICO_EXA_ESP == null || DataUtil.NullString(emp.XID_MEDICO_EXA_ESP).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_MEDICO_EXA_ESP, VariablesWeb.AuthKey)),
                                new XElement("NOMBRE_REFERENCIAL", listaAdjunto.ContainsKey("ADJUNTO ITEM[" + emp.XID_ITEM_EVALUACION_CLINICA + "]") ? listaAdjunto["ADJUNTO ITEM[" + emp.XID_ITEM_EVALUACION_CLINICA + "]"].NombreReferencial : string.Empty),
                                new XElement("NOMBRE_FILE", listaAdjunto.ContainsKey("ADJUNTO ITEM[" + emp.XID_ITEM_EVALUACION_CLINICA + "]") ? listaAdjunto["ADJUNTO ITEM[" + emp.XID_ITEM_EVALUACION_CLINICA + "]"].NombreFile : string.Empty),
                                new XElement("RUTA_FILE", listaAdjunto.ContainsKey("ADJUNTO ITEM[" + emp.XID_ITEM_EVALUACION_CLINICA + "]") ? listaAdjunto["ADJUNTO ITEM[" + emp.XID_ITEM_EVALUACION_CLINICA + "]"].RutaFile : string.Empty),
                                new XElement("FLG_ACTUALIZAR_FILE", (emp.FLG_ACTUALIZAR_FILE == null || DataUtil.NullString(emp.FLG_ACTUALIZAR_FILE).Trim().Equals(string.Empty)) ? "0" : emp.FLG_ACTUALIZAR_FILE)
                            ));

                var xEleDientePaciente = new XElement("ROW",
                from emp in oFichaExamen.o_T_GENM_EVALUACION_CLINICA.l_T_GEND_DIENTE_PACIENTE
                select new XElement("T_GEND_DIENTE_PACIENTE",
                                new XElement("ID_DIENTE_PACIENTE", 0),
                                new XElement("ID_DIENTE", emp.XID_DIENTE),
                                new XElement("ID_ESTADO_DIENTE", (emp.XID_ESTADO_DIENTE == null || DataUtil.NullString(emp.XID_ESTADO_DIENTE).Trim().Equals(string.Empty)) ? "0" : CShrapEncryption.DecryptString(emp.XID_ESTADO_DIENTE, VariablesWeb.AuthKey))
                            ));

                if (string.IsNullOrEmpty(oFichaExamen.XID_FICHA_EXAMEN))
                {
                    oFichaExamen.FEC_REG = Variables.FechaHoy;
                    oFichaExamen.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oFichaExamen.FLG_CALIFICADO = false;
                    oFichaExamen.FLG_CORRIGIENDO = false;
                    result = new T_GENM_FICHA_EXAMEN_LN().Prd_Insertar_Ficha_Examen(oFichaExamen, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
                }
                else
                {
                    if (oFichaExamen.FLG_CORRIGIENDO == false && oFichaExamen.FLG_FICHA_INCOMPLETA == false && oFichaExamen.FLG_PERFIL_MEDICO_EVALUADOR == true && oFichaExamen.FLG_REVISADO_EXAM == false)
                    {
                        oFichaExamen.FEC_ACT = Variables.FechaHoy;
                        oFichaExamen.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oFichaExamen.FLG_CALIFICADO = true;
                        oFichaExamen.XCODE = Guid.NewGuid().ToString();
                        result = new T_GENM_FICHA_EXAMEN_LN().Prd_Actualiza_Ficha_Examen(oFichaExamen, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
                    }
                    else
                    {
                        if (oFichaExamen.FLG_REVISADO_EXAM == true || oFichaExamen.FLG_FICHA_INCOMPLETA == true)
                        {
                            oFichaExamen.FEC_ACT = Variables.FechaHoy;
                            oFichaExamen.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            oFichaExamen.FLG_CALIFICADO = false;
                            result = new T_GENM_FICHA_EXAMEN_LN().Prd_Corregir_Ficha_Examen_Exam(oFichaExamen, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
                        }
                        else
                        {
                            oFichaExamen.FEC_ACT = Variables.FechaHoy;
                            oFichaExamen.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            oFichaExamen.FLG_CALIFICADO = true;
                            oFichaExamen.FLG_CORRIGIENDO = false;
                            oFichaExamen.XCODE = Guid.NewGuid().ToString();                
                            result = new T_GENM_FICHA_EXAMEN_LN().Prd_Corregir_Ficha_Examen_Eval(oFichaExamen, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
                        }
                    } 
                }

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());        
                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }
                
                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                foreach (var adjunto in listaAdjunto.Values)
                {
                    DeleteArchivoFisico(adjunto.RutaFile); 
                }
                lista.Add("*", ex.Message);
                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetDatosPersona(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO, string XID_LOCAL_MEDICO)
        {
            bool valido = true;
            string error = "";
            bool flg_conexion = false;
            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
            int Id_LocalMedico = Convert.ToInt32(CShrapEncryption.DecryptString(XID_LOCAL_MEDICO, VariablesWeb.AuthKey));

            T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            try
            {
                o_T_GENM_PERSONA_NATURAL = new T_GENM_FICHA_EXAMEN_LN().Prd_Lista_Persona_Dni(t_document, NUMERO_DOCUMENTO, Id_LocalMedico);

                if (o_T_GENM_PERSONA_NATURAL == null)
                {
                    switch (t_document)
                    {
                        case (int)EnumTipoDocumentoIdentidad.DNI:
                            var response = new mResponse();
                            o_T_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out response);
                            error = response.Mensaje;
                            flg_conexion = response.CodError.Equals("OK") ? true : false;
                            break;
                        case (int)EnumTipoDocumentoIdentidad.CE:
                            o_T_GENM_PERSONA_NATURAL = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out error, out flg_conexion);
                            break;
                        case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                            error = "El servicio no esta disponible para el Tipo Documento: Pasaporte. Ingrese los datos manualmente";
                            flg_conexion = false;
                            break;
                    }

                    if (o_T_GENM_PERSONA_NATURAL == null)
                    {
                        return Json(new
                        {
                            rpta = !valido,
                            errores = error,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    if (o_T_GENM_PERSONA_NATURAL.FLG_DISPENSA_MEDICA)
                    {
                        if (!o_T_GENM_PERSONA_NATURAL.FLG_MISMO_LOCAL_MEDICO)
                        {
                            error = "No esta permitido registrar una nueva evaluación para este paciente. El paciente cuenta con dispensa Medica en otro centro médico. <br>Indicarle al paciente que acuda al centro médico que emitió la dispensa médica para continuar sus próximas evaluaciones.";
                            valido = !valido;
                        }
                        else
                        {
                            error = "El paciente cuenta con dispensa Medica emitada por este centro médico. <br>Seleccionar la opción Dispensa Medica en el punto 20. Motivo de Examen, para poder guardar el registro con éxito";
                        }
                        return Json(new
                        {
                            rpta = valido,
                            errores = error,
                            dato = o_T_GENM_PERSONA_NATURAL,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else       
                    {
                        if (!o_T_GENM_PERSONA_NATURAL.FLG_APTO)
                        {
                            if (!o_T_GENM_PERSONA_NATURAL.FLG_MISMO_LOCAL_MEDICO)
                            {
                                error = "No esta permitido registrar una nueva evaluación para este paciente. El paciente ha sido declarado como NO APTO en otro centro médico. <br>Indicarle al paciente que acuda al centro médico que lo ha declarado NO APTO para solicitar una nueva evaluación o dispensa médica. <br>Motivo del No Apto: " + o_T_GENM_PERSONA_NATURAL.MOTIVO_APTO;
                                valido = !valido;
                            }
                            else
                            {
                                error = "El paciente ha sido declarado como NO APTO en una anterior evaluación por este centro médico. <br>En el caso de querer registrar la ficha como Dispensa Medica, indicarlo en el punto 20. Motivo de Examen.";
                            }
                        }
                        return Json(new
                        {
                            rpta = valido,
                            errores = error,
                            dato = o_T_GENM_PERSONA_NATURAL,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }
                }                          
            }
            catch (Exception E)
            {
                return Json(new
                {
                    rpta = !valido,
                    errores = "Error no controlado, por favor envíe una captura de pantalla de esta ventana al personal responsable de la DGAC:<br>" + E.ToString(),
                    flg_conexion = flg_conexion
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = valido,
                errores = error,
                dato = o_T_GENM_PERSONA_NATURAL,
                flg_conexion = flg_conexion
            }, JsonRequestBehavior.AllowGet);
        }

        #region CONSULTA CE
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();
            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;
            error = "";
            flg_conexion = true;

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                CarnetExtranjeria o_CarnetExt = new CarnetExtranjeria();
                o_CarnetExt = wsServiceOngei.MigraciogetCarnetExt(NUMERO_DOCUMENTO, "CE");

                var response = o_CarnetExt.numRespuesta;

                if (response == "0000")
                {
                    var datosPersona = o_CarnetExt;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.nombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.primerApellido;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.segundoApellido;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else
                {
                    error = "Carnet Ext. consultado no válido";
                }
            }
            catch
            {
                error = "El servicio de consulta no esta operativo, por favor continue rellenando lo campos maunalmente";
                flg_conexion = false;
            }
            return o_Persona_Natural;
        }

        #endregion


        [HttpGet]
        public JsonResult GetDatosDentalPrevio(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO, string XID_PERSONA_JURIDICA)
        {
            int ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
            int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.ToString(), VariablesWeb.AuthKey));
            List<T_GEND_DIENTE_PACIENTE> l_GEND_DIENTE_PACIENTE = new T_GENM_FICHA_EXAMEN_LN().Prd_Lista_Diente_Paciente(ID_TIPO_DOCUMENTO, NUMERO_DOCUMENTO, ID_PERSONA_JURIDICA);

            return Json(new
            {
                Rpta = true,
                Dato = l_GEND_DIENTE_PACIENTE,
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Documento_Adjunto, string Descripcion, out string Nombre_Documentacion_Fisico, out string Ruta_Documentacion, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_ficha_examen_laboratorio = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFichaExamenLaboratorio"];

                string guidString = Guid.NewGuid().ToString();

                if (Documento_Adjunto == null)
                {
                    Nombre_Documentacion_Fisico = "";
                    Ruta_Documentacion = "";
                }
                else
                {
                    string RutaDocumento = "";
                    RutaDocumento = @"\\" + server + @"\" + carpeta_ficha_examen_laboratorio;
                    string ExtensionDocumento = Path.GetExtension(Documento_Adjunto.FileName);
                    string NombreArchivo = Descripcion + " " + DateTime.Now.ToString("yyyyMMddTHHmmss") + ExtensionDocumento;

                    if (!System.IO.Directory.Exists(RutaDocumento))
                        System.IO.Directory.CreateDirectory(RutaDocumento);

                    RutaDocumento = RutaDocumento + @"\" + NombreArchivo;

                    if (!System.IO.File.Exists(RutaDocumento))
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    else
                    {
                        DeleteArchivoFisico(RutaDocumento);
                        Documento_Adjunto.SaveAs(RutaDocumento);
                    }

                    Ruta_Documentacion = RutaDocumento;
                    Nombre_Documentacion_Fisico = NombreArchivo;
                }
                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Documentacion_Fisico = "";
                Ruta_Documentacion = "";
                return false;
            }
        }


        [UserSystem]
        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [UserSystem]
        public ActionResult DescargarAdjunto(string FILE)
        {
            string Server = WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Path = @"\\" + Server + @"\" + WebConfigurationManager.AppSettings["CarpetaFichaExamenLaboratorio"] + @"\" + FILE; 
            string ContentType = "application/pdf";

            if (System.IO.File.Exists(Path))
            {
                return File(Path, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }
    }
}