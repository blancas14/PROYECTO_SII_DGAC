using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class SolicitudFormalController : Controller
    {
        //
        // GET: /SolicitudFormal/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            obj_GEND_PROCESO_CERTIFICACION.ORDEN_FASE = CShrapEncryption.EncryptString("2", VariablesWeb.AuthKey);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarActividades(string xId_Proceso, int page = 0, int pageSize = 10)
        {
            List<T_GENM_CERTIF_REUNIONES> l_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_sel_pag_actividades(xId_Proceso, page, pageSize);

            pageSize = l_GENM_CERTIF_REUNIONES.Count == 0 ? 0 : l_GENM_CERTIF_REUNIONES[0].TotalVirtual;

            return Json(new { l_GENM_CERTIF_REUNIONES = l_GENM_CERTIF_REUNIONES, pageSize = pageSize });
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

        /*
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
        */

        [UserSystemAttribute]
        public ActionResult TramiteDoc()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_ListaEquipo", TMAe_color_ojo);
        }

        [UserSystemAttribute]
        public ActionResult GrupoTrabajo()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_ListaEquipo", TMAe_color_ojo);
        }

        [UserSystemAttribute]
        public ActionResult ListadoActividades()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_ListaActividades", TMAe_color_ojo);
        }

        [UserSystemAttribute]
        public ActionResult ListadoActividades2()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_ListaActividades2", TMAe_color_ojo);
        }

        [UserSystemAttribute]
        public ActionResult DetalleActividad()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_DetalleActividad", TMAe_color_ojo);
        }

        [UserSystemAttribute]
        public ActionResult DetalleActividad2()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_DetalleActividad2", TMAe_color_ojo);
        }


        [UserSystemAttribute]
        public ActionResult Observacion()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_Observacion", TMAe_color_ojo);
        }

        [UserSystemAttribute]
        public ActionResult ProcesoCertificacion(string Index = "")
        {
            T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                obj_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = Index;
                obj_GEND_PROCESO_CERTIFICACION.FEC_INICIO_PROCESO = DateTime.Now;
                ViewBag.listaRap = new List<T_GENM_RAP>();
                ViewBag.listaHabilitacion = new List<T_GENM_HABILITACION>();
            }
            else
            {
                obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                obj_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = Index;
                obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_det_InicioProceso(obj_GEND_PROCESO_CERTIFICACION);
                ViewBag.listaRap = new T_GENM_RAP_LN().prd_select_rap(obj_GEND_PROCESO_CERTIFICACION.XID_GIRO);
                ViewBag.listaHabilitacion = new T_GENM_HABILITACION_LN().prd_select_habilitacion(obj_GEND_PROCESO_CERTIFICACION.XID_GIRO);
            }

            ViewBag.listaGiro = new T_GENM_GIRO_LN().prd_select_giro();

            obj_GEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = "";

            return PartialView("_ConsultaTramite", obj_GEND_PROCESO_CERTIFICACION);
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
