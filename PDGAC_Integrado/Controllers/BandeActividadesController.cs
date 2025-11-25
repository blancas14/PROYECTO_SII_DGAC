using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class BandeActividadesController : Controller
    {
        //
        // GET: /BandeActividades/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GEND_DESIGNACION_REUNION o_GEND_DESIGNACION_REUNION = new T_GEND_DESIGNACION_REUNION();
            o_GEND_DESIGNACION_REUNION.l_T_Mae_EstadoRespuesta = new T_MAE_ESTADO_RESPUESTA_REUNION_LN().prd_sel_pag_EstadoRespuesta("", 1, 100);

            return View(o_GEND_DESIGNACION_REUNION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarProcesoEmpresa(string xid_situacion, int page = 0, int pageSize = 10)
        {
            string _XID_INSPECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, VariablesWeb.AuthKey);
            T_GEND_DESIGNACION_REUNION objDesignacion = new T_GEND_DESIGNACION_REUNION();
            objDesignacion.XID_INSPECTOR = _XID_INSPECTOR;
            List<T_GEND_DESIGNACION_REUNION> l_GEND_DESIGNACION_REUNION = new T_GEND_DESIGNACION_REUNION_LN().prd_ListaActividadesJPC(objDesignacion, xid_situacion, page, pageSize);

            pageSize = l_GEND_DESIGNACION_REUNION.Count == 0 ? 0 : l_GEND_DESIGNACION_REUNION[0].TotalVirtual;

            return Json(new { l_GEND_DESIGNACION_REUNION = l_GEND_DESIGNACION_REUNION, pageSize = pageSize });
        }


        [UserSystemAttribute]
        public ActionResult Atender(string xid_proceso_certificacion = "", string xid_certif_reunines = "", string xid_designacion_reunion="")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            T_GEND_DESIGNACION_REUNION obj_designacion = new T_GEND_DESIGNACION_REUNION();
            T_GENM_RESPUESTA_REUNION o_GENM_RESPUESTA_REUNION = null;
            T_GENM_CERTIF_REUNIONES o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
            o_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES = xid_certif_reunines;
            o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_Selec_Reunion(xid_certif_reunines);
            obj_designacion.XID_DESIGNACION_REUNION= xid_designacion_reunion;
            obj_designacion.FEC_REG = DateTime.Now;
            obj_designacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            //RECEPCIONAMOS SU ACTIVIDAD
            result =new T_GEND_DESIGNACION_REUNION_LN().prd_RecepcionaActividad(obj_designacion);

            ViewBag.DOC_STD=o_GENM_CERTIF_REUNIONES.DOC_STD;
            ViewBag.DOC_NUM_ORIGEN_STD=o_GENM_CERTIF_REUNIONES.DOC_NUM_ORIGEN_STD;
            ViewBag.DOC_SOLICITANTE_STD=o_GENM_CERTIF_REUNIONES.DOC_SOLICITANTE_STD;
            ViewBag.FEC_INGRESO=o_GENM_CERTIF_REUNIONES.FEC_INGRESO;
            ViewBag.ASUNTO_DOC_STD=o_GENM_CERTIF_REUNIONES.ASUNTO_DOC_STD;
            ViewBag.OBS_REUNION=o_GENM_CERTIF_REUNIONES.OBS_REUNION;

            Llenar_Maestras();

            o_GENM_RESPUESTA_REUNION = new T_GENM_RESPUESTA_REUNION_LN().prd_det_atencion(xid_designacion_reunion, xid_proceso_certificacion);

            string orden = o_GENM_RESPUESTA_REUNION.ORDEN;
            o_GENM_RESPUESTA_REUNION.XID_ORDEN = CShrapEncryption.EncryptString(o_GENM_RESPUESTA_REUNION.ORDEN.ToString().Trim(), VariablesWeb.AuthKey);
            if (o_GENM_RESPUESTA_REUNION.ID_RESPUESTA_REUNION == 0)
            {
                o_GENM_RESPUESTA_REUNION = new T_GENM_RESPUESTA_REUNION();
                o_GENM_RESPUESTA_REUNION.XID_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("").Where(p => p.DESCRIPCION == DateTime.Now.Year.ToString()).First().XANO.ToString();
                o_GENM_RESPUESTA_REUNION.FEC_OFICIO = DateTime.Now;

                o_GENM_RESPUESTA_REUNION.XID_RESPUESTA_REUNION = "";
                o_GENM_RESPUESTA_REUNION.ORDEN = orden;
            }

            return PartialView("_ConsultaActividad", o_GENM_RESPUESTA_REUNION);
            
        }


        public ActionResult ItemsValidacion(string xid_designacion_reunion, string xid_proceso_certificacion, string xid_certif_reunines)
        {
            T_GEND_DESIGNACION_REUNION o_GEND_DESIGNACION_REUNION = new T_GEND_DESIGNACION_REUNION();
            o_GEND_DESIGNACION_REUNION.XID_DESIGNACION_REUNION = xid_designacion_reunion;

            //CABECERA DEL PROCESO DE CERTIFICACION
            T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = xid_proceso_certificacion;
            o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Proceso(o_GEND_PROCESO_CERTIFICACION);

            ViewBag.RUC = o_GEND_PROCESO_CERTIFICACION.RUC;
            ViewBag.RAZON_SOCIAL = o_GEND_PROCESO_CERTIFICACION.RAZON_SOCIAL;
            ViewBag.NOMBRE_COMERCIAL = o_GEND_PROCESO_CERTIFICACION.NOMBRE_COMERCIAL;
            ViewBag.DIRECCION = o_GEND_PROCESO_CERTIFICACION.DIRECCION;
            ViewBag.DIRECCION_ALTERNATIVA = o_GEND_PROCESO_CERTIFICACION.DIRECCION_ALTERNATIVA;
            ViewBag.EMAIL = o_GEND_PROCESO_CERTIFICACION.EMAIL;
            ViewBag.TELEFONO1 = o_GEND_PROCESO_CERTIFICACION.TELEFONO1;
            ViewBag.TELEFONO2 = o_GEND_PROCESO_CERTIFICACION.TELEFONO2;
            ViewBag.DESC_GIRO = o_GEND_PROCESO_CERTIFICACION.DESC_GIRO;
            ViewBag.XHABILITACION = o_GEND_PROCESO_CERTIFICACION.XHABILITACION;
            ViewBag.XRAP = o_GEND_PROCESO_CERTIFICACION.XRAP;

            T_GENM_CERTIF_REUNIONES o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
            o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_Selec_Reunion(xid_certif_reunines);

            ViewBag.DOC_STD = o_GENM_CERTIF_REUNIONES.DOC_STD;
            ViewBag.DOC_NUM_ORIGEN_STD = o_GENM_CERTIF_REUNIONES.DOC_NUM_ORIGEN_STD;
            ViewBag.DOC_SOLICITANTE_STD = o_GENM_CERTIF_REUNIONES.DOC_SOLICITANTE_STD;
            ViewBag.FEC_INGRESO = o_GENM_CERTIF_REUNIONES.FEC_INGRESO;
            ViewBag.ASUNTO_DOC_STD = o_GENM_CERTIF_REUNIONES.ASUNTO_DOC_STD;
            ViewBag.OBS_REUNION = o_GENM_CERTIF_REUNIONES.OBS_REUNION;

            o_GEND_DESIGNACION_REUNION.XID_PROCESO_CERTIFICACION = xid_proceso_certificacion;

            return View(o_GEND_DESIGNACION_REUNION);
        }

        public void Llenar_Maestras()
        {
            ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_pagina_Ano("").OrderByDescending(p => Convert.ToInt32(p.DESCRIPCION));
            ViewBag.ListaTipoDocTramiteSom = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite("", 1, 100);
            ViewBag.ListaEstadoAtencion = new T_MAE_ESTADO_RESPUESTA_REUNION_LN().prd_sel_pag_EstadoRespuesta("", 1, 100);

        }


        public JsonResult SaveAtencion(T_GENM_RESPUESTA_REUNION objRespuesta)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> idsParraCorreo = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> datosParaCorreo = new Dictionary<string, object>();
            bool enviarCorreo = false;

            if (objRespuesta!=null)
            {
                try
                {
                    objRespuesta.FEC_REG = DateTime.Now;
                    objRespuesta.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objRespuesta.XID_RESPUESTA_REUNION).Trim().Equals(string.Empty))
                    {
                        objRespuesta.FEC_REG = Variables.FechaHoy;
                        objRespuesta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objRespuesta.FLG_ESTADO = true;
                        result = new T_GENM_RESPUESTA_REUNION_LN().prd_inserta_Atencion(objRespuesta);
                        enviarCorreo = true;
                    }
                    else
                    {
                        objRespuesta.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objRespuesta.FEC_ACT = Variables.FechaHoy;
                        objRespuesta.FLG_ESTADO = true;
                        result = new T_GENM_RESPUESTA_REUNION_LN().prd_actualiza_Atencion(objRespuesta);
                        enviarCorreo = false;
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

                    idsParraCorreo = new T_GENM_RESPUESTA_REUNION_LN().prd_Id_Cert_Reu_Insp(objRespuesta);

                    T_GEND_DESIGNACION_REUNION objDesignacion = new T_GEND_DESIGNACION_REUNION();
                    objDesignacion.XID_CERTIF_REUNINES = idsParraCorreo["XID_Certif_Reuniones"].ToString();
                    objDesignacion.XID_INSPECTOR = idsParraCorreo["XID_Inspector"].ToString();

                    //enviando mensaje administradores de certificaciones con copia a inspector
                    bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                    if (flg_correo && enviarCorreo)
                    {
                        datosParaCorreo = new T_GEND_DESIGNACION_REUNION_LN().prd_Datos_Correo(objDesignacion);

                        StringBuilder messageCorreo = new StringBuilder();
                        messageCorreo.Append("<p>Buen día Estimados Administradores, <br>");
                        messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(objRespuesta.FEC_REG) + " se ha brindado respuesta de la actividad " + datosParaCorreo["Asunto_Doc_STD"].ToString() + " correspondiente a la Fase " + datosParaCorreo["Orden_Fase"].ToString() + " del proceso de certificación " + datosParaCorreo["Desc_Giro"].ToString() + " para la empresa " + datosParaCorreo["Razon_Social"].ToString() + ", asignado al inspector " + datosParaCorreo["Nombre_Inspector"].ToString() + ".");
                        CCorreo mail = new CCorreo();
                        result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(datosParaCorreo["Usuario_Correo_Admin"].ToString(), datosParaCorreo["Usuario_Correo_Insp"].ToString(),  "Nueva Actividad Asignada", messageCorreo, "", "", "", null);

                        if (!(bool)result_correo["flag"])
                        {
                            lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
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

            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult AdjuntarFile(string xid_respuesta_reunion, string xid_orden)
        {
            string xid_hdesignacion_respuesta = "";
            T_GENM_ADJUNTO_CERTIF o_TGENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF();

            o_TGENM_ADJUNTO_CERTIF.XID_RESPUESTA_REUNION = xid_respuesta_reunion;
            o_TGENM_ADJUNTO_CERTIF.XID_ORDEN = xid_orden;
            o_TGENM_ADJUNTO_CERTIF.ORDEN = CShrapEncryption.DecryptString(o_TGENM_ADJUNTO_CERTIF.XID_ORDEN.Trim(), VariablesWeb.AuthKey);
            T_GENM_RESPUESTA_REUNION o_TGEM_RESPUESTA_REUNION  = new T_GENM_RESPUESTA_REUNION_LN().prd_select_fase_actual_cert(xid_respuesta_reunion, xid_hdesignacion_respuesta);
            o_TGENM_ADJUNTO_CERTIF.FASE_CERTIFICACION_ACTUAL = o_TGEM_RESPUESTA_REUNION.ORDEN;
            o_TGENM_ADJUNTO_CERTIF.NRO_CERTIFICADO = o_TGEM_RESPUESTA_REUNION.NRO_CERTIFICADO;

            return PartialView("_AdjuntarFile", o_TGENM_ADJUNTO_CERTIF);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaAdjuntos(string xid_respuesta_reunion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_ADJUNTO_CERTIF> l_GENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF_LN().prd_select_adjuntos_expediente(xid_respuesta_reunion, page, pageSize);

            pageSize = l_GENM_ADJUNTO_CERTIF.Count == 0 ? 0 : l_GENM_ADJUNTO_CERTIF[0].TotalVirtual;

            return Json(new { l_GENM_ADJUNTO_CERTIF = l_GENM_ADJUNTO_CERTIF, pageSize = pageSize });
        }

        [UserSystem]
        public JsonResult SaveAdjunto(T_GENM_ADJUNTO_CERTIF o_ENM_ADJUNTO_CERTIF, HttpPostedFileBase Documento_Adjunto)
        {
            o_ENM_ADJUNTO_CERTIF.FEC_ACT = DateTime.Now;
            o_ENM_ADJUNTO_CERTIF.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GENM_ADJUNTO_CERTIF>(o_ENM_ADJUNTO_CERTIF);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Documento_Adjunto != null && valido)
            {
                if (Documento_Adjunto.ContentType == "application/pdf" || Documento_Adjunto.ContentType == "image/jpeg" || Documento_Adjunto.ContentType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || Documento_Adjunto.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    valido = true;
                }
                else
                {
                    valido = false;
                    ModelState.AddModelError("NOM_FILE", "Solo se permite guardar archivos : <b>.pdf, .jpg, .docx, .xlsx</b>");
                }
            }
            else if (Documento_Adjunto == null || !valido)
            {
                valido = false;
                ModelState.AddModelError("NOM_FILE", "Debe Ingresar Todos los Datos Solicitados");
            }


            if (valido)
            {
                try
                {
                    string message = "";
                    string ruta_adjunto = "";

                    if (SaveArchivoFisico(Documento_Adjunto, o_ENM_ADJUNTO_CERTIF, out message, out ruta_adjunto))
                    {
                        if (DataUtil.NullString(o_ENM_ADJUNTO_CERTIF.XID_RESPUESTA_REUNION).Trim().Length > 0)
                        {
                            o_ENM_ADJUNTO_CERTIF.FEC_REG = Variables.FechaHoy;
                            o_ENM_ADJUNTO_CERTIF.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_ENM_ADJUNTO_CERTIF.NOM_FILE = message;
                            result = new T_GENM_ADJUNTO_CERTIF_LN().prd_inserta_documento(o_ENM_ADJUNTO_CERTIF);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(ruta_adjunto);

                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", message);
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

            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Documento_Adjunto, T_GENM_ADJUNTO_CERTIF o_ENM_ADJUNTO_CERTIF, out string message, out string ruta_adjunto)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_Adjunto_Pa = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAdjuntoCertificaciones"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta_Adjunto_Pa;

                string extension_Foto = Path.GetExtension(Documento_Adjunto.FileName);

                string NombreArchivopdf = DateTime.Now.ToString("yyyyMMddhhmmss") + "_"
                                        + CShrapEncryption.DecryptString(o_ENM_ADJUNTO_CERTIF.XID_RESPUESTA_REUNION, VariablesWeb.AuthKey)
                                        + extension_Foto;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Documento_Adjunto.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    ruta_adjunto = "La ubiccion ya esta ocupada";
                    return false;
                }

                message = NombreArchivopdf;
                ruta_adjunto = Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                ruta_adjunto = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool SaveHArchivoFisico(HttpPostedFileBase Documento_Adjunto, T_GEND_HADJUNTO_ITEM_CERTIF o_ENM_ADJUNTO_CERTIF, out string message, out string ruta_adjunto)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_Adjunto_Pa = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAdjuntoCertificaciones"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta_Adjunto_Pa;

                string extension_Foto = Path.GetExtension(Documento_Adjunto.FileName);

                string NombreArchivopdf = DateTime.Now.ToString("yyyyMMddhhmmss") + "_"
                                        + CShrapEncryption.DecryptString(o_ENM_ADJUNTO_CERTIF.XID_HDESIGNACION_RESPUESTA, VariablesWeb.AuthKey)
                                        + extension_Foto;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Documento_Adjunto.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    ruta_adjunto = "La ubiccion ya esta ocupada";
                    return false;
                }

                message = NombreArchivopdf;
                ruta_adjunto = Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                ruta_adjunto = ex.Message;
            }
            return false;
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

        [UserSystemAttribute]
        public ActionResult DownloadDocumento(string xid_adjunto)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_notificacion = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAdjuntoCertificaciones"];

            var o_Documento = new T_GENM_ADJUNTO_CERTIF();
            o_Documento.XID_ADJUNTO_CERTIF = xid_adjunto;
            o_Documento = new T_GENM_ADJUNTO_CERTIF_LN().prd_detalle_documento(o_Documento);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta_notificacion
                + @"\" + o_Documento.NOM_FILE;

            byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

            string path_file = Path.GetExtension(o_Documento.NOM_FILE);
            string aplication_path = "";
            if (path_file.ToString().Equals(".jpg"))
            {
                aplication_path = "image/jpeg";
            }
            else if (path_file.ToString().Equals(".pdf"))
            {
                aplication_path = "application/pdf";
            }
            else if (path_file.ToString().Equals(".docx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }
            else if (path_file.ToString().Equals(".xlsx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            return File(Ruta_Documento, aplication_path);

        }


        [UserSystem]
        public JsonResult RemoveAdjunto(string xid_adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_ADJUNTO_CERTIF objAdjunto = new T_GENM_ADJUNTO_CERTIF();

                objAdjunto.XID_ADJUNTO_CERTIF = xid_adjunto;
                objAdjunto.FEC_ACT = DateTime.Now;
                objAdjunto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_GENM_ADJUNTO_CERTIF_LN().prd_elimina_Adjunto(objAdjunto);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MostrarAreas(string Id_Id_ProcesoCertificacion)
        {
            string resultado = new T_GENM_GIRO_AREA_EVALUACION_LN().rpt_SelectAreaEvaluacion(Id_Id_ProcesoCertificacion).ToString();

            return Json(new { resultado = resultado });
        }

        [UserSystemAttribute]
        public ActionResult DatosEvaluacion(string xid_item = "", string xid_designacion_reunion = "", string xid_proceso_certificacion="")
        {
            T_GEND_HDESIGNACION_RESPUESTA obj_designacion = new T_GEND_HDESIGNACION_RESPUESTA();

            obj_designacion.XID_DESIGNACION_REUNION = xid_designacion_reunion;
            obj_designacion.FEC_REG = DateTime.Now;
            obj_designacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            Llenar_Maestras();

            T_GEND_ITEM_GIRO_AREA obj_ItemArea = new T_GEND_ITEM_GIRO_AREA_LN().prd_msSelectItemevaluacion(xid_item);

            ViewBag.XID_AREA_EVALUACION = obj_ItemArea.XID_AREA_EVALUACION;
            ViewBag.DESC_AREA_EVALUACION = obj_ItemArea.DESC_AREA_EVALUACION;
            ViewBag.XID_ITEM_GIRO_AREA = obj_ItemArea.XID_ITEM_GIRO_AREA;
            ViewBag.DESC_ITEM = obj_ItemArea.DESC_ITEM;

            T_GENM_RESPUESTA_REUNION o_GENM_RESPUESTA_REUNION = new T_GENM_RESPUESTA_REUNION_LN().prd_det_atencion(xid_designacion_reunion, xid_proceso_certificacion);

            ViewBag.ORDEN_FASE = o_GENM_RESPUESTA_REUNION.ORDEN;

            obj_designacion.XID_ANO = new T_MAE_ANO_LN().prd_pagina_Ano("").Where(p => p.DESCRIPCION == DateTime.Now.Year.ToString()).First().XANO.ToString();
            obj_designacion.FEC_OFICIO = DateTime.Now;
            obj_designacion.XID_ITEM_GIRO_AREA = xid_item;
            return PartialView("_DatosEvaluacion", obj_designacion);
        }
        
        public JsonResult SaveItemsEvaluacion(List<T_GEND_HDESIGNACION_RESPUESTA> lobj_respuesta, string xid_designacion_reunion="" )
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (xid_designacion_reunion != null && lobj_respuesta != null)
                {
                    List<T_GEND_HDESIGNACION_RESPUESTA> lista_items = new List<T_GEND_HDESIGNACION_RESPUESTA>();
                    foreach (T_GEND_HDESIGNACION_RESPUESTA objRespuesta in lobj_respuesta)
                    {
                        objRespuesta.FEC_REG = DateTime.Now;
                        objRespuesta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objRespuesta.ID_ITEM_GIRO_AREA = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_ITEM_GIRO_AREA.Trim(), VariablesWeb.AuthKey));
                        objRespuesta.ID_TIPO_DOC_TRAMITE = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_TIPO_DOC_TRAMITE.Trim(), VariablesWeb.AuthKey));
                        objRespuesta.ID_ANO = Convert.ToInt32(CShrapEncryption.DecryptString(objRespuesta.XID_ANO.Trim(), VariablesWeb.AuthKey));
                        lista_items.Add(objRespuesta);
                    }

                    //Generamos el XML
                    var xEleItem = new XElement("ROW",
                               from emp in lista_items
                               select new XElement("T_GEND_HDESIGNACION_RESPUESTA",
                                   new XElement("ID_ITEM_GIRO_AREA", emp.ID_ITEM_GIRO_AREA),
                                   new XElement("ID_TIPO_DOC_TRAMITE", emp.ID_TIPO_DOC_TRAMITE),
                                   new XElement("NUM_DOC_TRAMITE", emp.NUM_DOC_TRAMITE),
                                   new XElement("ID_ANO", emp.ID_ANO),
                                   new XElement("FEC_OFICIO", emp.STR_FEC_OFICIO),
                                   new XElement("RESUMEN_RESPUESTA", emp.RESUMEN_RESPUESTA),
                                   new XElement("FLG_PRESENTO", emp.FLG_PRESENTO)
                                 ));

                    result = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_Inserta_EvaluacionItems(xEleItem, xid_designacion_reunion);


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
        [HttpPost]
        public JsonResult ListarItemsEvaluacion(string xid_designacion_reunion)
        {
            List<T_GEND_HDESIGNACION_RESPUESTA> l_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_sel_pag_ItemRespuesta(xid_designacion_reunion);

            return Json(new { l_GEND_HDESIGNACION_RESPUESTA = l_GEND_HDESIGNACION_RESPUESTA});
        }

        [UserSystemAttribute]
        public ActionResult HRespuestasXItem(string xid_designacion_reunion)
        {
            T_GEND_HDESIGNACION_RESPUESTA o_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_Cab_HDesignacion(xid_designacion_reunion);
            o_GEND_HDESIGNACION_RESPUESTA.XID_ORDEN = CShrapEncryption.EncryptString(o_GEND_HDESIGNACION_RESPUESTA.ORDEN_FASE.ToString().Trim(), VariablesWeb.AuthKey);
            return PartialView("_HRespuestasXItem", o_GEND_HDESIGNACION_RESPUESTA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarHItemsEvaluacion(string xid_designacion_reunion, string xpaso)
        {
            List<T_GEND_HDESIGNACION_RESPUESTA> l_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_sel_pag_HItemRespuesta(xid_designacion_reunion, xpaso);

            return Json(new { l_GEND_HDESIGNACION_RESPUESTA = l_GEND_HDESIGNACION_RESPUESTA });
        }

        [UserSystemAttribute]
        public ActionResult AdjuntarHFile(string xid_hdesignacion_reunion, string xid_orden)
        {
            string xid_respuesta_reunion = "";
            T_GEND_HADJUNTO_ITEM_CERTIF o_TGEND_HADJUNTO_ITEM_CERTIF = new T_GEND_HADJUNTO_ITEM_CERTIF();

            o_TGEND_HADJUNTO_ITEM_CERTIF.XID_HDESIGNACION_RESPUESTA = xid_hdesignacion_reunion;
            o_TGEND_HADJUNTO_ITEM_CERTIF.XID_ORDEN = xid_orden;
            o_TGEND_HADJUNTO_ITEM_CERTIF.ORDEN = CShrapEncryption.DecryptString(o_TGEND_HADJUNTO_ITEM_CERTIF.XID_ORDEN.Trim(), VariablesWeb.AuthKey);
            T_GENM_RESPUESTA_REUNION o_TGEM_RESPUESTA_REUNION = new T_GENM_RESPUESTA_REUNION_LN().prd_select_fase_actual_cert(xid_respuesta_reunion, xid_hdesignacion_reunion);
            o_TGEND_HADJUNTO_ITEM_CERTIF.FASE_CERTIFICACION_ACTUAL = o_TGEM_RESPUESTA_REUNION.ORDEN;
            o_TGEND_HADJUNTO_ITEM_CERTIF.NRO_CERTIFICADO = o_TGEM_RESPUESTA_REUNION.NRO_CERTIFICADO;

            return PartialView("_AdjuntarHFile", o_TGEND_HADJUNTO_ITEM_CERTIF);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaHAdjuntos(string xid_hdesignacion_respuesta, int page = 0, int pageSize = 10)
        {
            List<T_GEND_HADJUNTO_ITEM_CERTIF> l_GEND_HADJUNTO_ITEM_CERTIF = new T_GEND_HADJUNTO_ITEM_CERTIF_LN().prd_select_adjuntos_expediente(xid_hdesignacion_respuesta, page, pageSize);

            pageSize = l_GEND_HADJUNTO_ITEM_CERTIF.Count == 0 ? 0 : l_GEND_HADJUNTO_ITEM_CERTIF[0].TotalVirtual;

            return Json(new { l_GEND_HADJUNTO_ITEM_CERTIF = l_GEND_HADJUNTO_ITEM_CERTIF, pageSize = pageSize });
        }

        [UserSystem]
        public JsonResult SaveHAdjunto(T_GEND_HADJUNTO_ITEM_CERTIF o_ENM_ADJUNTO_CERTIF, HttpPostedFileBase Documento_Adjunto)
        {
            o_ENM_ADJUNTO_CERTIF.FEC_ACT = DateTime.Now;
            o_ENM_ADJUNTO_CERTIF.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GEND_HADJUNTO_ITEM_CERTIF>(o_ENM_ADJUNTO_CERTIF);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Documento_Adjunto != null && valido)
            {
                if (Documento_Adjunto.ContentType == "application/pdf" || Documento_Adjunto.ContentType == "image/jpeg" || Documento_Adjunto.ContentType == "application/vnd.openxmlformats-officedocument.wordprocessingml.document" || Documento_Adjunto.ContentType == "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")
                {
                    valido = true;
                }
                else
                {
                    valido = false;
                    ModelState.AddModelError("NOM_FILE", "Solo se permite guardar archivos : <b>.pdf, .jpg, .docx, .xlsx</b>");
                }
            }
            else if (Documento_Adjunto == null || !valido)
            {
                valido = false;
                ModelState.AddModelError("NOM_FILE", "Debe Ingresar Todos los Datos Solicitados");
            }


            if (valido)
            {
                try
                {
                    string message = "";
                    string ruta_adjunto = "";

                    if (SaveHArchivoFisico(Documento_Adjunto, o_ENM_ADJUNTO_CERTIF, out message, out ruta_adjunto))
                    {
                        if (DataUtil.NullString(o_ENM_ADJUNTO_CERTIF.XID_HDESIGNACION_RESPUESTA).Trim().Length > 0)
                        {
                            o_ENM_ADJUNTO_CERTIF.FEC_REG = Variables.FechaHoy;
                            o_ENM_ADJUNTO_CERTIF.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_ENM_ADJUNTO_CERTIF.NOM_FILE = message;
                            result = new T_GEND_HADJUNTO_ITEM_CERTIF_LN().prd_inserta_documento(o_ENM_ADJUNTO_CERTIF);
                        }

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(ruta_adjunto);

                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", message);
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

            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        public ActionResult DownloadHDocumento(string xid_adjunto)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_notificacion = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaAdjuntoCertificaciones"];

            var o_Documento = new T_GEND_HADJUNTO_ITEM_CERTIF();
            o_Documento.XID_HADJUNTO_ITEM = xid_adjunto;
            o_Documento = new T_GEND_HADJUNTO_ITEM_CERTIF_LN().prd_detalle_documento(o_Documento);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta_notificacion
                + @"\" + o_Documento.NOM_FILE;

            byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

            string path_file = Path.GetExtension(o_Documento.NOM_FILE);
            string aplication_path = "";
            if (path_file.ToString().Equals(".jpg"))
            {
                aplication_path = "image/jpeg";
            }
            else if (path_file.ToString().Equals(".pdf"))
            {
                aplication_path = "application/pdf";
            }
            else if (path_file.ToString().Equals(".docx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }
            else if (path_file.ToString().Equals(".xlsx"))
            {
                aplication_path = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
            }
            return File(Ruta_Documento, aplication_path);

        }

        [UserSystem]
        public JsonResult RemoveHAdjunto(string xid_adjunto)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_HADJUNTO_ITEM_CERTIF objAdjunto = new T_GEND_HADJUNTO_ITEM_CERTIF();

                objAdjunto.XID_HADJUNTO_ITEM = xid_adjunto;
                objAdjunto.FEC_ACT = DateTime.Now;
                objAdjunto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_GEND_HADJUNTO_ITEM_CERTIF_LN().prd_elimina_HAdjunto(objAdjunto);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
