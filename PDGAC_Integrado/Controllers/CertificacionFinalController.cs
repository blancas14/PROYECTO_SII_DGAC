using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class CertificacionFinalController : Controller
    {
        //
        // GET: /CertificacionFinal/
         [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            obj_GEND_PROCESO_CERTIFICACION.ORDEN_FASE = CShrapEncryption.EncryptString("5", VariablesWeb.AuthKey);
            return View(obj_GEND_PROCESO_CERTIFICACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarProcesoEmpresa(string objOrdenFase, string objRazonSocial, int page = 0, int pageSize = 10)
        {
            List<T_GEND_PROCESO_CERTIFICACION> l_GEND_PROCESO_EMPRESA = new T_GEND_PROCESO_CERTIFICACION_LN().prd_sel_pag_ProcesoEmpresa(objOrdenFase, objRazonSocial, page, pageSize);

            pageSize = l_GEND_PROCESO_EMPRESA.Count == 0 ? 0 : l_GEND_PROCESO_EMPRESA[0].TotalVirtual;

            return Json(new { l_GEND_PROCESO_EMPRESA = l_GEND_PROCESO_EMPRESA, pageSize = pageSize });
        }


        [UserSystemAttribute]
        public ActionResult HistoricoReunion(string xid_proceso)
        {
            T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = xid_proceso;
            o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Proceso(o_GEND_PROCESO_CERTIFICACION);

            T_GENM_CERTIFICACION o_TGENM_CERTIFICACION = new T_GENM_CERTIFICACION();
            o_TGENM_CERTIFICACION.XCERTIFICACION = o_GEND_PROCESO_CERTIFICACION.XID_CETIFICACION;
            o_TGENM_CERTIFICACION = new T_GENM_CERTIFICACION_LN().prd_detalle_certificacion(o_TGENM_CERTIFICACION);  
            ViewBag.ObtenerNoCertificado = o_TGENM_CERTIFICACION.NRO_CERTIFICADO;

            return View(o_GEND_PROCESO_CERTIFICACION);
        }


        [UserSystemAttribute]
        public ActionResult NuevaActividad(string XID_PROCESO_CERTIFICACION = "", string XID_CERTIF_REUNINES = "")
        {
            T_GENM_CERTIF_REUNIONES o_GENM_CERTIF_REUNIONES = null;
            if (DataUtil.NullString(XID_CERTIF_REUNINES).Trim().Equals(string.Empty))
            {
                o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
                o_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES = XID_CERTIF_REUNINES;
                o_GENM_CERTIF_REUNIONES.FLG_ESTADO = true;

                o_GENM_CERTIF_REUNIONES.XID_ANO = CShrapEncryption.EncryptString(DateTime.Now.Year.ToString(), VariablesWeb.AuthKey);
                o_GENM_CERTIF_REUNIONES.XID_PROCESO_CERTIFICACION = XID_PROCESO_CERTIFICACION;
                ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_pagina_Ano("").OrderByDescending(p => Convert.ToInt32(p.DESCRIPCION));
            }
            else
            {
                o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
                o_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES = XID_CERTIF_REUNINES;
                ViewBag.ListaAnio = new T_MAE_ANO_LN().prd_pagina_Ano("").OrderByDescending(p => Convert.ToInt32(p.DESCRIPCION));
                o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_Selec_Reunion(o_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES);
                o_GENM_CERTIF_REUNIONES.XID_PROCESO_CERTIFICACION = XID_PROCESO_CERTIFICACION;
            }

            return PartialView("_NuevaActividad", o_GENM_CERTIF_REUNIONES);
        }

        public JsonResult SaveActividad(T_GENM_CERTIF_REUNIONES objActividad)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (objActividad != null)
            {
                try
                {
                    objActividad.FEC_REG = DateTime.Now;
                    objActividad.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objActividad.XID_CERTIF_REUNINES).Trim().Equals(string.Empty))
                    {
                        objActividad.FEC_REG = Variables.FechaHoy;
                        objActividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objActividad.FLG_ESTADO = true;
                        result = new T_GENM_CERTIF_REUNIONES_LN().prd_inserta_Reunion(objActividad);
                    }
                    else
                    {
                        objActividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objActividad.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_CERTIF_REUNIONES_LN().prd_update_Reunion(objActividad);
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
        public JsonResult ListarActividades(string xId_Proceso, int page = 0, int pageSize = 10)
        {
            List<T_GENM_CERTIF_REUNIONES> l_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_sel_pag_actividades(xId_Proceso, page, pageSize);

            pageSize = l_GENM_CERTIF_REUNIONES.Count == 0 ? 0 : l_GENM_CERTIF_REUNIONES[0].TotalVirtual;

            return Json(new { l_GENM_CERTIF_REUNIONES = l_GENM_CERTIF_REUNIONES, pageSize = pageSize });
        }


        public JsonResult AprobarFase(string xid_proceso = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (xid_proceso != null)
            {

                T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();

                try
                {
                    o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = xid_proceso;
                    o_GEND_PROCESO_CERTIFICACION.FEC_REG = Variables.FechaHoy;
                    o_GEND_PROCESO_CERTIFICACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GEND_PROCESO_CERTIFICACION.FLG_ESTADO = true;

                    result = new T_GEND_PROCESO_CERTIFICACION_LN().prd_AprobarFase(o_GEND_PROCESO_CERTIFICACION);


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

            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult Emitir (string xid_proceso_certificacion ="")
        {
            T_GEND_PROCESO_CERTIFICACION O_TGendProceso = new T_GEND_PROCESO_CERTIFICACION();
            O_TGendProceso.XID_PROCESO_CERTIFICACION = xid_proceso_certificacion;
            O_TGendProceso = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Proceso(O_TGendProceso);
            
            T_GENM_CERTIFICACION o_TGENM_CERTIFICACION = new T_GENM_CERTIFICACION();                     
            o_TGENM_CERTIFICACION.XCERTIFICACION = O_TGendProceso.XID_CETIFICACION;
            o_TGENM_CERTIFICACION = new T_GENM_CERTIFICACION_LN().prd_detalle_certificacion(o_TGENM_CERTIFICACION); 
            o_TGENM_CERTIFICACION.XFECHA_INICIAL = o_TGENM_CERTIFICACION.FECHA_INICIAL.ToString("dd/MM/yyyy");
            o_TGENM_CERTIFICACION.XGIRO = O_TGendProceso.DESC_GIRO;
            if (o_TGENM_CERTIFICACION.DESC_SUBGIRO == "")
                o_TGENM_CERTIFICACION.DESC_SUBGIRO = O_TGendProceso.DESC_SUBGIRO;

            T_MAE_TUPA o_TMaeTupa = new T_GENM_CERTIFICACION_LN().PRD_GET_TUPA_FASE_F5(o_TGENM_CERTIFICACION);
            o_TGENM_CERTIFICACION.XID_TUPA = (o_TMaeTupa == null ? null : o_TMaeTupa.XID_TUPA);

            string tipo = "CERTIFICACION";
            ViewBag.listaEstado = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);

            string _estado=CShrapEncryption.DecryptString(o_TGENM_CERTIFICACION.XESTADO_CERTIFICACION.Trim(),VariablesWeb.AuthKey);
            if (_estado=="21")
                ViewBag.Flg_Certificado = false;
            else
                ViewBag.Flg_Certificado = true;

            ViewBag.listaTipoActividad = new T_MAE_TIPO_ACTIVIDAD_CERTIFICA_LN().PRD_SEL_PAG_TIPO_ACT_CERTIF("", 1, 99);

            ViewBag.listaRap = new T_GENM_RAP_LN().prd_select_rap(O_TGendProceso.XID_GIRO);
            ViewBag.listaHabilitacion = new T_GENM_HABILITACION_LN().prd_select_habilitacion(O_TGendProceso.XID_GIRO);

            ViewBag.listaTupa = new T_MAE_TUPA_LN().PRD_SEL_TUPA();
            
            return PartialView("_EmitirCertificacion",o_TGENM_CERTIFICACION);
        }

        private bool ValidaSaveEmisionCertificado(T_GENM_CERTIFICACION objCertificacion, HttpPostedFileBase ARCHIVO_1, HttpPostedFileBase ARCHIVO_2, HttpPostedFileBase ARCHIVO_3, List<string> l_Rap, List<string> l_Habilitacion)
        {
            ModelState.Clear();

            T_GENM_CERTIFICACION obj = new T_GENM_CERTIFICACION();
            obj.XCERTIFICACION = objCertificacion.XCERTIFICACION;

            //evaluamos mensajes de dsalida segun Condicion
            if (objCertificacion.NRO_CERTIFICADO == null)
                ModelState.AddModelError("NRO_CERTIFICADO", "Debe asignar un número al certificado");
            
            if (objCertificacion.FECHA_INICIAL == null)
                ModelState.AddModelError("FECHA_INICIAL", "Debe ingresar una fecha de incio válida");

            if (objCertificacion.FECHA_CERTIFICADO == null)
 
                ModelState.AddModelError("FECHA_CERTIFICADO", "Debe ingresar una fecha valida de Certificación");

            if (objCertificacion.XESTADO_CERTIFICACION == null)
                ModelState.AddModelError("XESTADO_CERTIFICACION", "Debe seleccionar el estado");

            if (ARCHIVO_1 != null)
                if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                    ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");

            if (ARCHIVO_2 != null)
                if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                    ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");

            if (ARCHIVO_3 != null)
                if (!ARCHIVO_3.ContentType.Equals("application/pdf"))
                    ModelState.AddModelError("ARCHIVO_3", "Solo estan habilitados adjuntar archivos tipo PDF");

            if (objCertificacion.OBS_ACTUALIZACION == null)
                ModelState.AddModelError("OBS_ACTUALIZACION", "Debe ingresar una observación");

            if (objCertificacion.FLG_FLAG_RD == true)
            {
                if (objCertificacion.XGIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA" || objCertificacion.TIPO_GIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA EXTRANJERO")
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");

                    if (ARCHIVO_2 == null)
                        ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar el Permiso de Operación");

                    if (ARCHIVO_3 == null)
                        ModelState.AddModelError("ARCHIVO_3", "Se debe adjuntar la Lista de Capacidades");
                }
                if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE AERONÁUTICA  CIVIL" && objCertificacion.DESC_SUBGIRO == "CENTRO DE INSTRUCCION")
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");
                    
                    if (ARCHIVO_2 == null)
                        ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar la autorización de Funcionamiento");

                    if (ARCHIVO_3 == null)
                        ModelState.AddModelError("ARCHIVO_3", "Se debe adjuntar la Especificación de Instrucción");
                }
                if (objCertificacion.XGIRO == "SERVICIO ESPECIALIZADO AEROPORTUARIOS")
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");

                    if (ARCHIVO_2 == null)
                        ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar el Permiso de Operación");

                    if (ARCHIVO_3 == null)
                        ModelState.AddModelError("ARCHIVO_3", "Se debe adjuntar las Especificaciones de Operación");
                }
                if ((objCertificacion.XGIRO == "EXPLOTADOR DE SERVICIOS AÉREOS" && objCertificacion.DESC_SUBGIRO == "CERTIFICADO DE EXPLOTADOR DE SERVICIOS AEREOS") || objCertificacion.XGIRO == "SERVICIO ESPECIALIZADO AEROPORTUARIOS" || objCertificacion.XGIRO == "AGENTES ACREDITADOS")
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");

                    if (ARCHIVO_2 == null)
                        ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar las Especificaciones de Operación");
                }
                if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE TÉCNICOS DE MANTENIMIENTO")
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");

                    if (ARCHIVO_2 == null)
                        ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar las Especificaciones de Instrucción");
                }
                if (objCertificacion.XGIRO == "CENTROS DE ENTRENAMIENTO AERONAUTICO CIVIL")
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");

                    if (ARCHIVO_2 == null)
                        ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar las Especificaciones de Entrenamiento");
                }
                if (objCertificacion.XGIRO == "AVIACIÓN GENERAL" && objCertificacion.DESC_SUBGIRO == "AVIACION GENERAL")
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar la conformidad de Operación");
                    
                    if (ARCHIVO_2 == null)
                        ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar la Aprobación Específica");
                }
                else
                {
                    if (ARCHIVO_1 == null)
                        ModelState.AddModelError("ARCHIVO_CERTIFICACION", "Se debe adjuntar un Certificado");
                }
            }

            obj = new T_GENM_CERTIFICACION_LN().prd_detalle_certificacion(obj);

            if(obj!=null)
            {
                if (objCertificacion.NRO_CERTIFICADO != (obj.NRO_CERTIFICADO))
                {
                    if (objCertificacion.XGIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA" || objCertificacion.TIPO_GIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA EXTRANJERO")
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Debe adjuntar el Certificado");
                        }

                        if (ARCHIVO_2 != null)
                        {
                            if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_2", "Debe adjuntar los Permisos de Operación (RD)");
                        }

                        if (ARCHIVO_3 != null)
                        {
                            if (!ARCHIVO_3.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_3", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_3", "Debe adjuntar la Lista de Capacidades");
                        }
                    }
                    if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE AERONÁUTICA  CIVIL" && objCertificacion.DESC_SUBGIRO == "CENTRO DE INSTRUCCION")
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Debe adjuntar el Certificado");
                        }
                        if (ARCHIVO_2 != null)
                        {
                            if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_2", "Debe adjuntar la Autorización de Funcionamiento (RD)");
                        }
                        if (ARCHIVO_3 != null)
                        {
                            if (!ARCHIVO_3.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_3", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_3", "Debe adjuntar las Especificaciones de Instrucción");
                        }
                    }
                    if (objCertificacion.XGIRO == "SERVICIO ESPECIALIZADO AEROPORTUARIOS")
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Debe adjuntar el Certificado");
                        }
                        if (ARCHIVO_2 != null)
                        {
                            if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_2", "Debe adjuntar el Permiso de Operación");
                        }
                        if (ARCHIVO_3 != null)
                        {
                            if (!ARCHIVO_3.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_3", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_3", "Debe adjuntar las Especificaciones de Operación");
                        }
                    }
                    if ((objCertificacion.XGIRO == "EXPLOTADOR DE SERVICIOS AÉREOS" && objCertificacion.DESC_SUBGIRO == "CERTIFICADO DE EXPLOTADOR DE SERVICIOS AEREOS") || objCertificacion.XGIRO == "AGENTES ACREDITADOS")
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");
                        }
                        if (ARCHIVO_2 != null)
                        {
                            if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar las Especificaciones de Operación");
                        }
                    }
                    if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE TÉCNICOS DE MANTENIMIENTO")
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");
                        }
                        if (ARCHIVO_2 != null)
                        {
                            if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar las Especificaciones de Instruccción");
                        }
                    }
                    if (objCertificacion.XGIRO == "CENTROS DE ENTRENAMIENTO AERONAUTICO CIVIL")
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");
                        }
                        if (ARCHIVO_2 != null)
                        {
                            if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar las Especificaciones de Entrenamiento");
                        }
                    }
                    if (objCertificacion.XGIRO == "AVIACIÓN GENERAL" && objCertificacion.DESC_SUBGIRO == "AVIACION GENERAL")
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar la conformidad de Operación");
                        }

                        if (ARCHIVO_2 != null)
                        {
                            if (!ARCHIVO_2.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_2", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_2", "Se debe adjuntar la Aprobación Específica");
                        }
                    }
                    else
                    {
                        if (ARCHIVO_1 != null)
                        {
                            if (!ARCHIVO_1.ContentType.Equals("application/pdf"))
                                ModelState.AddModelError("ARCHIVO_1", "Solo estan habilitados adjuntar archivos tipo PDF");
                        }
                        else
                        {
                            ModelState.AddModelError("ARCHIVO_1", "Se debe adjuntar un Certificado");
                        }
                    }
                }
            }
            else
            {
                ModelState.AddModelError("XESTADO_CERTIFICACION", "Error al obtener los datos de la certificación");
            }

            if (l_Rap.Count()==0)
            {
                ModelState.AddModelError("XRAP", "Debe seleccionar una RAP");
            }
            else
            {
                if(DataUtil.NullString(l_Rap[0]).Length==0)
                {
                    ModelState.AddModelError("XRAP", "Debe seleccionar una RAP");
                }
            }

            if (DataUtil.NullString(objCertificacion.XID_TIPO_ACTIVIDAD_CERTIFICA).Length==0)
            {
                ModelState.AddModelError("XID_TIPO_ACTIVIDAD_CERTIFICA", "Debe indicar el tipo de actividad");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveEmision(T_GENM_CERTIFICACION objCertificacion, HttpPostedFileBase ARCHIVO_1, HttpPostedFileBase ARCHIVO_2, HttpPostedFileBase ARCHIVO_3, List<string> lRap, List<string> lHabilitacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, string> Nombre_Archivo;
            Dictionary<string, string> Ruta;
            string message = "";

            if (objCertificacion!=null)
            {
                if (ValidaSaveEmisionCertificado(objCertificacion, ARCHIVO_1, ARCHIVO_2, ARCHIVO_3, lRap, lHabilitacion))
                {
                    try
                    {
                        //RAP
                        T_GEND_RAP_CERTIFICACION o_GEND_RAP_CERTIFICACION = null;
                        List<T_GEND_RAP_CERTIFICACION> l_jDataRap = new List<T_GEND_RAP_CERTIFICACION>();
                        foreach (var item in lRap)
                        {
                            o_GEND_RAP_CERTIFICACION = new T_GEND_RAP_CERTIFICACION();
                            o_GEND_RAP_CERTIFICACION.ID_RAP = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey));
                            o_GEND_RAP_CERTIFICACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_RAP_CERTIFICACION.FEC_REG = Variables.FechaHoy;
                            o_GEND_RAP_CERTIFICACION.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_RAP_CERTIFICACION.FEC_ACT = Variables.FechaHoy;
                            o_GEND_RAP_CERTIFICACION.FLG_ESTADO = true;
                            l_jDataRap.Add(o_GEND_RAP_CERTIFICACION);
                        }

                        //FORMAMOS EL XML
                        var xEleRap = new XElement("ROW",
                               from emp in l_jDataRap
                               select new XElement("T_GEND_RAP_CERTIFICACION",
                                   new XElement("ID_RAP", emp.ID_RAP),
                                   new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG),
                                   new XElement("FEC_REG", emp.FEC_REG)
                                 ));


                        //HABILITACION
                        T_GEND_HABILIT_CERTIFICACION o_GEND_HABILIT_CERTIFICACION = null;
                        List<T_GEND_HABILIT_CERTIFICACION> l_jDataHab = new List<T_GEND_HABILIT_CERTIFICACION>();
                        foreach (var item in lHabilitacion)
                        {
                            o_GEND_HABILIT_CERTIFICACION = new T_GEND_HABILIT_CERTIFICACION();
                            o_GEND_HABILIT_CERTIFICACION.ID_HABILITACION = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey)); ;
                            o_GEND_HABILIT_CERTIFICACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_HABILIT_CERTIFICACION.FEC_REG = Variables.FechaHoy;
                            l_jDataHab.Add(o_GEND_HABILIT_CERTIFICACION);
                        }

                        //FORMAMOS EL XML
                        var xEleHAbilitación = new XElement("ROW",
                               from emp in l_jDataHab
                               select new XElement("T_GEND_HABILIT_CERTIFICACION",
                                   new XElement("ID_HABILITACION", emp.ID_HABILITACION),
                                   new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG),
                                   new XElement("FEC_REG", emp.FEC_REG)
                                 ));

                        if (SaveArchivoFisico(objCertificacion, ARCHIVO_1, ARCHIVO_2, ARCHIVO_3, out Nombre_Archivo, out Ruta, out message))
                        {
                            objCertificacion.FEC_REG = Variables.FechaHoy;
                            objCertificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            objCertificacion.FLG_ESTADO = true;
                            objCertificacion.DESC_FILE_RD = DataUtil.NullString(Nombre_Archivo["ARCHIVO_CERTIFICACION"]);
                            objCertificacion.DESC_ADJUNTO_PERMISO_OPERACION = DataUtil.NullString(Nombre_Archivo["PERMISOS_OPERACION"]);
                            objCertificacion.DESC_ADJUNTO_LISTA_CAPACIDADES = DataUtil.NullString(Nombre_Archivo["LISTA_CAPACIDADES"]);
                            objCertificacion.DESC_ADJUNTO_AUTORIZACION_FUNC = DataUtil.NullString(Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"]);
                            objCertificacion.DESC_ADJUNTO_ESPECIF_INSTRUC = DataUtil.NullString(Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"]);
                            objCertificacion.DESC_ADJUNTO_ESPECIF_OPERACION = DataUtil.NullString(Nombre_Archivo["ESPECIFICACIONES_OPERACION"]);
                            objCertificacion.DESC_ADJUNTO_ESPECIF_ENTRENA = DataUtil.NullString(Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"]);
                            objCertificacion.DESC_ADJUNTO_APROBACION_ESPECI = DataUtil.NullString(Nombre_Archivo["APROBACION_ESPECIFICA"]);


                            if (objCertificacion.XGIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA" || objCertificacion.TIPO_GIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA EXTRANJERO")
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_PERMISO_OPERACION = ARCHIVO_2 == null ? "" : ARCHIVO_2.FileName;
                                objCertificacion.NOM_FILE_LISTA_CAPACIDADES = ARCHIVO_3 == null ? "" : ARCHIVO_3.FileName;
                                objCertificacion.NOM_FILE_AUTORIZACION_FUNC = objCertificacion.NOM_FILE_ESPECIF_INSTRUC = objCertificacion.NOM_FILE_ESPECIF_OPERACION = objCertificacion.NOM_FILE_APROBACION_ESPECI = objCertificacion.NOM_FILE_ESPECIF_ENTRENA = "";
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_LC = true;
                                objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_EI = objCertificacion.FLG_ACTIVO_EO = objCertificacion.FLG_ACTIVO_AE = objCertificacion.FLG_ACTIVO_EE = false;
                            }
                            else if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE AERONÁUTICA  CIVIL" && objCertificacion.DESC_SUBGIRO == "CENTRO DE INSTRUCCION")
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_AUTORIZACION_FUNC = ARCHIVO_2 == null ? "" : ARCHIVO_2.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_INSTRUC = ARCHIVO_3 == null ? "" : ARCHIVO_3.FileName;
                                objCertificacion.NOM_FILE_PERMISO_OPERACION = objCertificacion.NOM_FILE_LISTA_CAPACIDADES = objCertificacion.NOM_FILE_ESPECIF_OPERACION = objCertificacion.NOM_FILE_APROBACION_ESPECI = objCertificacion.NOM_FILE_ESPECIF_ENTRENA = "";
                                objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_EI = true;
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_LC = objCertificacion.FLG_ACTIVO_EO = objCertificacion.FLG_ACTIVO_AE = objCertificacion.FLG_ACTIVO_EE = false;
                            }
                            if (objCertificacion.XGIRO == "SERVICIO ESPECIALIZADO AEROPORTUARIOS")
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_PERMISO_OPERACION = ARCHIVO_2 == null ? "" : ARCHIVO_2.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_OPERACION = ARCHIVO_3 == null ? "" : ARCHIVO_3.FileName;
                                objCertificacion.NOM_FILE_AUTORIZACION_FUNC = objCertificacion.NOM_FILE_ESPECIF_INSTRUC = objCertificacion.NOM_FILE_LISTA_CAPACIDADES  = objCertificacion.NOM_FILE_APROBACION_ESPECI = objCertificacion.NOM_FILE_ESPECIF_ENTRENA = "";
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_EO = true;
                                objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_EI = objCertificacion.FLG_ACTIVO_LC = objCertificacion.FLG_ACTIVO_AE = objCertificacion.FLG_ACTIVO_EE = false;
                            }
                            else if ((objCertificacion.XGIRO == "EXPLOTADOR DE SERVICIOS AÉREOS" && objCertificacion.DESC_SUBGIRO == "CERTIFICADO DE EXPLOTADOR DE SERVICIOS AEREOS") || objCertificacion.XGIRO == "AGENTES ACREDITADOS")
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_OPERACION = ARCHIVO_2 == null ? "" : ARCHIVO_2.FileName;
                                objCertificacion.NOM_FILE_AUTORIZACION_FUNC = objCertificacion.NOM_FILE_PERMISO_OPERACION = objCertificacion.NOM_FILE_LISTA_CAPACIDADES = objCertificacion.NOM_FILE_ESPECIF_INSTRUC = objCertificacion.NOM_FILE_APROBACION_ESPECI = objCertificacion.NOM_FILE_ESPECIF_ENTRENA = "";
                                objCertificacion.FLG_ACTIVO_EO = true;
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_LC = objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_AE = objCertificacion.FLG_ACTIVO_EI = objCertificacion.FLG_ACTIVO_EE = false;
                            }
                            else if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE TÉCNICOS DE MANTENIMIENTO")
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_INSTRUC = ARCHIVO_2 == null ? "" : ARCHIVO_2.FileName;
                                objCertificacion.NOM_FILE_AUTORIZACION_FUNC = objCertificacion.NOM_FILE_PERMISO_OPERACION = objCertificacion.NOM_FILE_LISTA_CAPACIDADES = objCertificacion.NOM_FILE_ESPECIF_OPERACION = objCertificacion.NOM_FILE_APROBACION_ESPECI = objCertificacion.NOM_FILE_ESPECIF_ENTRENA = "";
                                objCertificacion.FLG_ACTIVO_EI = true;
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_LC = objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_AE = objCertificacion.FLG_ACTIVO_EO = objCertificacion.FLG_ACTIVO_EE = false;
                            }
                            else if (objCertificacion.XGIRO == "CENTROS DE ENTRENAMIENTO AERONAUTICO CIVIL")
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_ENTRENA = ARCHIVO_2 == null ? "" : ARCHIVO_2.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_INSTRUC = objCertificacion.NOM_FILE_AUTORIZACION_FUNC = objCertificacion.NOM_FILE_PERMISO_OPERACION = objCertificacion.NOM_FILE_LISTA_CAPACIDADES = objCertificacion.NOM_FILE_ESPECIF_OPERACION = objCertificacion.NOM_FILE_APROBACION_ESPECI = "";
                                objCertificacion.FLG_ACTIVO_EE = true;
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_LC = objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_AE = objCertificacion.FLG_ACTIVO_EO = objCertificacion.FLG_ACTIVO_EI = false;
                            }
                            else if (objCertificacion.XGIRO == "AVIACIÓN GENERAL" && objCertificacion.DESC_SUBGIRO == "AVIACION GENERAL")
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_APROBACION_ESPECI = ARCHIVO_2 == null ? "" : ARCHIVO_2.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_INSTRUC = objCertificacion.NOM_FILE_AUTORIZACION_FUNC = objCertificacion.NOM_FILE_PERMISO_OPERACION = objCertificacion.NOM_FILE_LISTA_CAPACIDADES = objCertificacion.NOM_FILE_ESPECIF_OPERACION = objCertificacion.NOM_FILE_ESPECIF_ENTRENA = "";
                                objCertificacion.FLG_ACTIVO_AE = true;
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_LC = objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_EE = objCertificacion.FLG_ACTIVO_EO = objCertificacion.FLG_ACTIVO_EI = false;
                            }
                            else
                            {
                                objCertificacion.NOMBRE_FILE_RD = ARCHIVO_1 == null ? "" : ARCHIVO_1.FileName;
                                objCertificacion.NOM_FILE_ESPECIF_INSTRUC = objCertificacion.NOM_FILE_AUTORIZACION_FUNC = objCertificacion.NOM_FILE_PERMISO_OPERACION = objCertificacion.NOM_FILE_LISTA_CAPACIDADES = objCertificacion.NOM_FILE_ESPECIF_OPERACION = objCertificacion.NOMBRE_FILE_RD = objCertificacion.NOM_FILE_ESPECIF_ENTRENA = objCertificacion.NOM_FILE_APROBACION_ESPECI = "";
                                objCertificacion.FLG_ACTIVO_PO = objCertificacion.FLG_ACTIVO_LC = objCertificacion.FLG_ACTIVO_AF = objCertificacion.FLG_ACTIVO_EE = objCertificacion.FLG_ACTIVO_EO = objCertificacion.FLG_ACTIVO_EI = objCertificacion.FLG_ACTIVO_AE = false;
                            }

                            result = new T_GENM_CERTIFICACION_LN().prd_actualiza_Emision(objCertificacion, xEleRap, xEleHAbilitación);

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
                    }
                    catch (Exception ex)
                    {
                        lista.Add("*", ex.Message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista,
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = Utiles.GetErrorsFromModelState(ModelState)
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            else
            {
                lista.Add("*", "Los datos son incorrectos; vuelva a realizar el procedimiento");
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

        [UserSystem]
        public bool SaveArchivoFisico(T_GENM_CERTIFICACION objCertificacion, HttpPostedFileBase ARCHIVO_1, HttpPostedFileBase ARCHIVO_2, HttpPostedFileBase ARCHIVO_3, out Dictionary<string, string> Nombre_Archivo, out Dictionary<string, string> Ruta, out string message)
        {
            Nombre_Archivo = new Dictionary<string, string>();
            Ruta = new Dictionary<string, string>();

            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_Certificaciones = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                if (objCertificacion.XGIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA" || objCertificacion.TIPO_GIRO == "ORGANIZACIÓN DE MANTENIMIENTO APROBADA EXTRANJERO")
                {
                    //CERTIFICADO
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    //PERMISO DE OPERACION (RD)
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_2.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_2" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_2.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una RD con el mismo nombre.";
                        Nombre_Archivo["PERMISOS_OPERACION"] = "";
                        Ruta["PERMISOS_OPERACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["PERMISOS_OPERACION"] = NombreDeArchivo;
                    Ruta["PERMISOS_OPERACION"] = Ruta_Documento;

                    //LISTA DE CAPACIDADES
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_3.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_3" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_3.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Lista de capacidades con el mismo nombre.";
                        Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                        Ruta["LISTA_CAPACIDADES"] = "";
                        return false;
                    }

                    Nombre_Archivo["LISTA_CAPACIDADES"] = NombreDeArchivo;
                    Ruta["LISTA_CAPACIDADES"] = Ruta_Documento;

                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                    Ruta["ESPECIFICACIONES_OPERACION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                    Ruta["APROBACION_ESPECIFICA"] = "";
                }
                else if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE AERONÁUTICA  CIVIL" && objCertificacion.DESC_SUBGIRO == "CENTRO DE INSTRUCCION")
                {
                    //CERTIFICADO
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    //AUTORIZACION DE FUNCIONAMIENTO (RD)
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_2.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_2" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_2.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una RD con el mismo nombre.";
                        Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                        Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                        return false;
                    }

                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = NombreDeArchivo;
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = Ruta_Documento;

                    //ESPECIFICACIONES DE INSTRUCCION
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_3.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_3" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_3.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Lista de capacidades con el mismo nombre.";
                        Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                        Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = NombreDeArchivo;
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = Ruta_Documento;

                    Nombre_Archivo["PERMISOS_OPERACION"] = "";
                    Ruta["PERMISOS_OPERACION"] = "";
                    Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                    Ruta["LISTA_CAPACIDADES"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                    Ruta["ESPECIFICACIONES_OPERACION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                    Ruta["APROBACION_ESPECIFICA"] = "";
                }
                else if (objCertificacion.XGIRO == "SERVICIO ESPECIALIZADO AEROPORTUARIOS")
                {
                    //CERTIFICADO
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    //PERMISO DE OPERACION (RD)
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_2.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_2" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_2.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una RD con el mismo nombre.";
                        Nombre_Archivo["PERMISOS_OPERACION"] = "";
                        Ruta["PERMISOS_OPERACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["PERMISOS_OPERACION"] = NombreDeArchivo;
                    Ruta["PERMISOS_OPERACION"] = Ruta_Documento;

                    //ESPECIFICACIONES DE INSTRUCCION
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_3.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_3" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_3.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Especificación de Operación con el mismo nombre.";
                        Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                        Ruta["ESPECIFICACIONES_OPERACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = NombreDeArchivo;
                    Ruta["ESPECIFICACIONES_OPERACION"] = Ruta_Documento;

                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                    Ruta["LISTA_CAPACIDADES"] = "";                  
                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                    Ruta["APROBACION_ESPECIFICA"] = "";
                }
                else if ((objCertificacion.XGIRO == "EXPLOTADOR DE SERVICIOS AÉREOS" && objCertificacion.DESC_SUBGIRO == "CERTIFICADO DE EXPLOTADOR DE SERVICIOS AEREOS") || objCertificacion.XGIRO == "AGENTES ACREDITADOS")
                {
                    //CERTIFICADO  
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    //ESPECIFICACIONES DE OPERACION
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_2.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_2" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_2.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una RD con el mismo nombre.";
                        Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                        Ruta["ESPECIFICACIONES_OPERACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = NombreDeArchivo;
                    Ruta["ESPECIFICACIONES_OPERACION"] = Ruta_Documento;

                    Nombre_Archivo["PERMISOS_OPERACION"] = "";
                    Ruta["PERMISOS_OPERACION"] = "";
                    Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                    Ruta["LISTA_CAPACIDADES"] = "";
                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                    Ruta["APROBACION_ESPECIFICA"] = "";
                }
                else if (objCertificacion.XGIRO == "CENTRO DE INSTRUCCIÓN DE TÉCNICOS DE MANTENIMIENTO")
                {
                    //CERTIFICADO  
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    //ESPECIFICACIONES DE INTRUCCION
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_2.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_2" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_2.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Especificación de Instrucción con el mismo nombre.";
                        Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                        Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = NombreDeArchivo;
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = Ruta_Documento;

                    Nombre_Archivo["PERMISOS_OPERACION"] = "";
                    Ruta["PERMISOS_OPERACION"] = "";
                    Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                    Ruta["LISTA_CAPACIDADES"] = "";
                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                    Ruta["ESPECIFICACIONES_OPERACION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                    Ruta["APROBACION_ESPECIFICA"] = "";
                }
                else if (objCertificacion.XGIRO == "CENTROS DE ENTRENAMIENTO AERONAUTICO CIVIL")
                {
                    //CERTIFICADO  
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    //ESPECIFICACIONES DE ENTRENAMIENTO
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_2.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_2" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_2.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Especificación de Instrucción con el mismo nombre.";
                        Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                        Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                        return false;
                    }

                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = NombreDeArchivo;
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = Ruta_Documento;

                    Nombre_Archivo["PERMISOS_OPERACION"] = "";
                    Ruta["PERMISOS_OPERACION"] = "";
                    Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                    Ruta["LISTA_CAPACIDADES"] = "";
                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                    Ruta["ESPECIFICACIONES_OPERACION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                    Ruta["APROBACION_ESPECIFICA"] = "";
                }
                else if (objCertificacion.XGIRO == "AVIACIÓN GENERAL" && objCertificacion.DESC_SUBGIRO == "AVIACION GENERAL")
                {
                    //CONFORMIDAD DE OPERACION 
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    //APROBACION ESPECIFICA
                    Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    extension = Path.GetExtension(ARCHIVO_2.FileName);
                    NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_2" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_2.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Especificación de Instrucción con el mismo nombre.";
                        Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                        Ruta["APROBACION_ESPECIFICA"] = "";
                        return false;
                    }

                    Nombre_Archivo["APROBACION_ESPECIFICA"] = NombreDeArchivo;
                    Ruta["APROBACION_ESPECIFICA"] = Ruta_Documento;

                    Nombre_Archivo["PERMISOS_OPERACION"] = "";
                    Ruta["PERMISOS_OPERACION"] = "";
                    Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                    Ruta["LISTA_CAPACIDADES"] = "";
                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                    Ruta["ESPECIFICACIONES_OPERACION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                }
                else
                {
                    //CERTIFICADO  
                    string Ruta_Documento = @"\\" + server + @"\" + carpeta_Certificaciones;
                    string extension = Path.GetExtension(ARCHIVO_1.FileName);
                    string NombreDeArchivo = DateTime.Now.ToString("yyyyMMddhhmmss") + "_1" + extension;

                    if (!System.IO.Directory.Exists(Ruta_Documento))
                        System.IO.Directory.CreateDirectory(Ruta_Documento);

                    Ruta_Documento = Ruta_Documento + @"\" + NombreDeArchivo;

                    if (!System.IO.File.Exists(Ruta_Documento))
                        ARCHIVO_1.SaveAs(Ruta_Documento);
                    else
                    {
                        message = "Ya existe una Certificado con el mismo nombre.";
                        Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                        Ruta["ARCHIVO_CERTIFICACION"] = "";
                        return false;
                    }

                    Nombre_Archivo["ARCHIVO_CERTIFICACION"] = NombreDeArchivo;
                    Ruta["ARCHIVO_CERTIFICACION"] = Ruta_Documento;

                    Nombre_Archivo["PERMISOS_OPERACION"] = "";
                    Ruta["PERMISOS_OPERACION"] = "";
                    Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                    Ruta["LISTA_CAPACIDADES"] = "";
                    Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                    Ruta["ESPECIFICACIONES_OPERACION"] = "";
                    Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                    Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                    Ruta["APROBACION_ESPECIFICA"] = "";
                }

                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo["ARCHIVO_CERTIFICACION"] = "";
                Ruta["ARCHIVO_CERTIFICACION"] = "";
                Nombre_Archivo["PERMISOS_OPERACION"] = "";
                Ruta["PERMISOS_OPERACION"] = "";
                Nombre_Archivo["LISTA_CAPACIDADES"] = "";
                Ruta["LISTA_CAPACIDADES"] = "";
                Nombre_Archivo["AUTORIZACION_FUNCIONAMIENTO"] = "";
                Ruta["AUTORIZACION_FUNCIONAMIENTO"] = "";
                Nombre_Archivo["ESPECIFICACIONES_INSTRUCCION"] = "";
                Ruta["ESPECIFICACIONES_INSTRUCCION"] = "";
                Nombre_Archivo["ESPECIFICACIONES_OPERACION"] = "";
                Ruta["ESPECIFICACIONES_OPERACION"] = "";
                Nombre_Archivo["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                Ruta["ESPECIFICACIONES_ENTRENAMIENTO"] = "";
                Nombre_Archivo["APROBACION_ESPECIFICA"] = "";
                Ruta["APROBACION_ESPECIFICA"] = "";
            }
            return false;
        }
        
        public ActionResult RptCierreCertificacion(string XID_CERTIFICACION="")
        {
            BEReporte beReporte = new BEReporte();

            beReporte.NOMBRE_REPORTE = "CTC/RptCierreCertificacion.rdl";
            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lBeParameter = new List<BEParameter>();
            lBeParameter.Add(new BEParameter() { str_Nombre = "IN_ID_CERTIFICACION", Str_Value = CShrapEncryption.DecryptString(XID_CERTIFICACION, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lBeParameter, beReporte.NOMBRE_REPORTE);

            return PartialView(beReporte);
        }

        [UserSystemAttribute]
        public ActionResult AdjuntarRptCierreCertificacion(string XID_CERTIFICACION)
        {
            T_GENM_RESOLUCION_CERTIF o_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF();

            o_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION = XID_CERTIFICACION;

            return PartialView("_AdjuntarRptCierreCertificacion", o_GENM_RESOLUCION_CERTIF);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaAdjuntoRptCierreCertificacion(string XCERTIFICACION, int page = 0, int pageSize = 10)
        {
            List<T_GENM_RESOLUCION_CERTIF> l_GENM_RESOLUCION_CERTIF = new T_GENM_RESOLUCION_CERTIF_LN().PRD_SELECT_ADJUNTO_RPT_CIERRE_CERTIF(XCERTIFICACION, page, pageSize);

            pageSize = l_GENM_RESOLUCION_CERTIF.Count == 0 ? 0 : l_GENM_RESOLUCION_CERTIF[0].TotalVirtual;

            return Json(new { l_GENM_RESOLUCION_CERTIF = l_GENM_RESOLUCION_CERTIF, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult DownloadDocumento(string xid_resolucion_certif)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_notificacion = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

            var o_Documento = new T_GENM_RESOLUCION_CERTIF();
            o_Documento.XID_RESOLUCION_CERTIF = xid_resolucion_certif;
            o_Documento = new T_GENM_RESOLUCION_CERTIF_LN().PRD_DETALLE_DOCUMENTO_RCC(o_Documento);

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
        public JsonResult SaveAdjunto(T_GENM_RESOLUCION_CERTIF o_GENM_RESOLUCION_CERTIF, HttpPostedFileBase Documento_Adjunto)
        {
            o_GENM_RESOLUCION_CERTIF.FEC_ACT = DateTime.Now;
            o_GENM_RESOLUCION_CERTIF.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GENM_RESOLUCION_CERTIF>(o_GENM_RESOLUCION_CERTIF);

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

                    if (SaveArchivoFisicoRptCierreCert(Documento_Adjunto, o_GENM_RESOLUCION_CERTIF, out message, out ruta_adjunto))
                    {
                        if (DataUtil.NullString(o_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION).Trim().Length > 0)
                        {
                            o_GENM_RESOLUCION_CERTIF.FEC_REG = Variables.FechaHoy;
                            o_GENM_RESOLUCION_CERTIF.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_RESOLUCION_CERTIF.NOM_FILE = message;
                            result = new T_GENM_RESOLUCION_CERTIF_LN().PRD_INSERTA_DOCUMENTO_RPT_CIERRE_CERTIFICACION(o_GENM_RESOLUCION_CERTIF);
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
        public bool SaveArchivoFisicoRptCierreCert(HttpPostedFileBase Documento_Adjunto, T_GENM_RESOLUCION_CERTIF o_GENM_RESOLUCION_CERTIF, out string message, out string ruta_adjunto)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_Adjunto_Rpt_Cierre_Cert = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta_Adjunto_Rpt_Cierre_Cert;

                string extension_Foto = Path.GetExtension(Documento_Adjunto.FileName);

                string NombreArchivopdf = DateTime.Now.ToString("yyyyMMddhhmmss") + "_"
                                        + CShrapEncryption.DecryptString(o_GENM_RESOLUCION_CERTIF.XID_CERTIFICACION, VariablesWeb.AuthKey)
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
    }
}
