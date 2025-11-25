using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
//using PDGAC_Integrado.pe.gob.pe.mtc.situacionmitramite;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.WServiceSTD;
using System.IO;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    public class PreSolicitudController : Controller
    {
        //
        // GET: /ProcesoCertificacion/
        [UserSystem]
        public ActionResult Index()
        {
            T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            obj_GEND_PROCESO_CERTIFICACION.ORDEN_FASE = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
            return View(obj_GEND_PROCESO_CERTIFICACION);
        }


        [UserSystem]
        [HttpPost]
        public JsonResult ListarProcesoEmpresa(string objOrdenFase, string objRazonSocial, int page = 0, int pageSize = 10)
        {
            List<T_GEND_PROCESO_CERTIFICACION> l_GEND_PROCESO_EMPRESA = new T_GEND_PROCESO_CERTIFICACION_LN().prd_sel_pag_ProcesoEmpresa(objOrdenFase, objRazonSocial, page, pageSize);

            pageSize = l_GEND_PROCESO_EMPRESA.Count == 0 ? 0 : l_GEND_PROCESO_EMPRESA[0].TotalVirtual;

            return Json(new { l_GEND_PROCESO_EMPRESA = l_GEND_PROCESO_EMPRESA, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarProcesoEmpresaRepositorio(string objOrdenFase, string objRazonSocial, int page = 0, int pageSize = 10)
        {
            List<T_GEND_PROCESO_CERTIFICACION> l_GEND_PROCESO_EMPRESA = new T_GEND_PROCESO_CERTIFICACION_LN().prd_sel_pag_ProcesoEmpresaRepo(objOrdenFase, objRazonSocial, page, pageSize);

            pageSize = l_GEND_PROCESO_EMPRESA.Count == 0 ? 0 : l_GEND_PROCESO_EMPRESA[0].TotalVirtual;

            return Json(new { l_GEND_PROCESO_EMPRESA = l_GEND_PROCESO_EMPRESA, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult TramiteDoc(string Index = "")
        {
            T_GEND_PROCESO_CERTIFICACION obj_GEND_PROCESO_CERTIFICACION = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                obj_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = Index;
                obj_GEND_PROCESO_CERTIFICACION.FEC_INICIO_PROCESO = DateTime.Now;
                ViewBag.listaSubclasificacion = new List<T_MAE_SUBCLASIFICACION_CERT>();
                ViewBag.listaRap = new List<T_GENM_RAP>();
                ViewBag.listaHabilitacion = new List<T_GENM_HABILITACION>();
            }
            else
            {
                obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
                obj_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = Index;
                obj_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_det_InicioProceso(obj_GEND_PROCESO_CERTIFICACION);
                ViewBag.listaSubclasificacion = new T_MAE_SUBCLASIFICACION_CERT_LN().prd_select_subclasificacion(obj_GEND_PROCESO_CERTIFICACION.XID_GIRO);
                ViewBag.XSUBCLASIFICA_CERT_GIRO_ID = obj_GEND_PROCESO_CERTIFICACION.XID_SUBCLASIFICA_CERT_GIRO;
                ViewBag.MATRICULA_DE_AERONAVE = obj_GEND_PROCESO_CERTIFICACION.MATRICULA_AERONAVE;
                ViewBag.listaRap = new T_GENM_RAP_LN().prd_select_rap(obj_GEND_PROCESO_CERTIFICACION.XID_GIRO);
                ViewBag.listaHabilitacion = new T_GENM_HABILITACION_LN().prd_select_habilitacion(obj_GEND_PROCESO_CERTIFICACION.XID_GIRO);
            }

            ViewBag.listaGiro = new T_GENM_GIRO_LN().prd_select_giro();
            ViewBag.listaTupa = new T_MAE_TUPA_LN().PRD_SEL_TUPA();

            return PartialView("_ConsultaTramite", obj_GEND_PROCESO_CERTIFICACION);
        }

        [UserSystem]
        public ActionResult AsignaInspector(string Index = "", string xid_certif = "")
        {
            T_GEND_ASIG_INSPECTOR_CERTIF OBJ = new T_GEND_ASIG_INSPECTOR_CERTIF();
            OBJ.XID_PROCESO_CERTIFICACION = Index;
            OBJ.XID_CERTIFICACION = xid_certif;
            return PartialView("_AsignaInspector", OBJ);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarGrupoInspector(string xid_proceso)
        {
            T_GEND_ASIG_INSPECTOR_CERTIF obj = new T_GEND_ASIG_INSPECTOR_CERTIF();
            obj.XID_PROCESO_CERTIFICACION = xid_proceso;
            List<T_GEND_ASIG_INSPECTOR_CERTIF> l_GEND_ASIG_INSPECTOR_CERTIF = new T_GEND_ASIG_INSPECTOR_CERTIF_LN().prd_select_GrupoInspectores(obj);

            return Json(new { l_GEND_ASIG_INSPECTOR_CERTIF = l_GEND_ASIG_INSPECTOR_CERTIF });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveAsignaInspector(List<T_GEND_ASIG_INSPECTOR_CERTIF> objAsigInspector)
        {

            int cont = objAsigInspector.Where(p => p.FLG_JPC == true).Count();

            Dictionary<string, object> listaInspector = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (objAsigInspector != null)
            {
                if (cont != 1)
                {
                    lista.Add("*", "Debe Seleccionar a un JPC!!!");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    try
                    {

                        //FORMAMOS EL LISTADO DE INSPECTORES RESPONSABLES
                        List<T_GEND_ASIG_INSPECTOR_CERTIF> l_GEND_ASIG_INSPECTOR_CERTIF = new List<T_GEND_ASIG_INSPECTOR_CERTIF>();
                        string XID_CERTIFICACION = "";
                        foreach (T_GEND_ASIG_INSPECTOR_CERTIF o_GEND_ASIG_INSPECTOR_CERTIF in objAsigInspector)
                        {
                            o_GEND_ASIG_INSPECTOR_CERTIF.STR_FEC_REG = Variables.FechaHoy.ToString("dd/MM/yyyy");
                            o_GEND_ASIG_INSPECTOR_CERTIF.STR_FEC_ACT = Variables.FechaHoy.ToString("dd/MM/yyyy");
                            o_GEND_ASIG_INSPECTOR_CERTIF.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_ASIG_INSPECTOR_CERTIF.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_ASIG_INSPECTOR_CERTIF.STR_FLG_ESTADO = "1";
                            o_GEND_ASIG_INSPECTOR_CERTIF.XID_CERTIFICACION = CShrapEncryption.DecryptString(o_GEND_ASIG_INSPECTOR_CERTIF.XID_CERTIFICACION.Trim(), VariablesWeb.AuthKey);
                            o_GEND_ASIG_INSPECTOR_CERTIF.XID_PROCESO_CERTIFICACION = CShrapEncryption.DecryptString(o_GEND_ASIG_INSPECTOR_CERTIF.XID_PROCESO_CERTIFICACION.Trim(), VariablesWeb.AuthKey);
                            o_GEND_ASIG_INSPECTOR_CERTIF.XID_INSPECTOR = CShrapEncryption.DecryptString(o_GEND_ASIG_INSPECTOR_CERTIF.XID_INSPECTOR.Trim(), VariablesWeb.AuthKey);
                            o_GEND_ASIG_INSPECTOR_CERTIF.STR_FLG_JPC = o_GEND_ASIG_INSPECTOR_CERTIF.FLG_JPC == true ? "1" : "0";

                            l_GEND_ASIG_INSPECTOR_CERTIF.Add(o_GEND_ASIG_INSPECTOR_CERTIF);

                        }

                        XID_CERTIFICACION = l_GEND_ASIG_INSPECTOR_CERTIF.First().XID_CERTIFICACION;

                        //FORMAMOS EL XML
                        var xEleInspector = new XElement("ROW",
                               from emp in l_GEND_ASIG_INSPECTOR_CERTIF
                               select new XElement("T_GEND_ASIG_INSPECTOR_CERTIF",
                                   new XElement("ID_INSPECTOR", emp.XID_INSPECTOR),
                                   new XElement("ID_PROCESO_CERTIFICACION", emp.XID_PROCESO_CERTIFICACION),
                                   new XElement("ID_CERTIFICACION", emp.XID_CERTIFICACION),
                                   new XElement("FLG_JPC", emp.STR_FLG_JPC),
                                   new XElement("FLG_ESTADO", emp.STR_FLG_ESTADO),
                                   new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT),
                                   new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG),
                                   new XElement("FEC_ACT", emp.STR_FEC_ACT),
                                   new XElement("FEC_REG", emp.STR_FEC_REG)
                                 ));

                        //GUARDAMOS LA INFORMACION
                        listaInspector = new T_GEND_ASIG_INSPECTOR_CERTIF_LN().prd_inserta_asig_inspector(xEleInspector, XID_CERTIFICACION);

                        if (!Convert.ToBoolean(listaInspector["flag"]))
                        {
                            lista.Add("*", listaInspector["message"].ToString());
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


            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveInicioProceso(T_GEND_PROCESO_CERTIFICACION oProcesoCertificacion, List<T_GEND_RAP_CERTIFICACION> objDataRap, List<T_GEND_HABILIT_CERTIFICACION> objDatahabilitacion, List<T_GENM_CONTACTO_CERTIFICACION> l_Contactos)
        {
            oProcesoCertificacion.FEC_ACT = DateTime.Now;
            oProcesoCertificacion.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> listaContacto = new Dictionary<string, object>();
            Dictionary<string, object> listaRap = new Dictionary<string, object>();
            Dictionary<string, object> listaHabilitacion = new Dictionary<string, object>();

            Dictionary<string, object> result_H = new Dictionary<string, object>();
            Dictionary<string, object> lista_H = new Dictionary<string, object>();

            if (oProcesoCertificacion != null)
            {
                try
                {
                    oProcesoCertificacion.FEC_REG = Variables.FechaHoy;
                    oProcesoCertificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oProcesoCertificacion.FLG_ESTADO = true;
                    result = new T_GEND_PROCESO_CERTIFICACION_LN().prd_Insert_InicioProceso(oProcesoCertificacion);

                    oProcesoCertificacion.XID_CETIFICACION = Convert.ToString(result["Id_Certificacion"]);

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

                        //GUARDAMOS LOS CONTACTOS RESPONSABLES DEL PROCESO DE CERTIFICACION
                        foreach (T_GENM_CONTACTO_CERTIFICACION o_Contacto in l_Contactos)
                        {
                            o_Contacto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Contacto.FEC_REG = Variables.FechaHoy;
                            o_Contacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Contacto.FEC_ACT = Variables.FechaHoy;
                            o_Contacto.FLG_ESTADO = true;
                            o_Contacto.XCERTIFICACION = oProcesoCertificacion.XID_CETIFICACION;
                            listaRap = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_inserta_contacto_ProcesoCertificacion(o_Contacto);
                        }

                        //GUARDAMOS LA RAP
                        foreach (T_GEND_RAP_CERTIFICACION o_T_Gend_Rap_Certificacion in objDataRap)
                        {
                            o_T_Gend_Rap_Certificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Rap_Certificacion.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Rap_Certificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Rap_Certificacion.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Rap_Certificacion.FLG_ESTADO = true;
                            o_T_Gend_Rap_Certificacion.XCERTIFICACION = oProcesoCertificacion.XID_CETIFICACION;
                            listaRap = new T_GEND_RAP_CERTIFICACION_LN().prd_inserta_gend_rap_certificacion(o_T_Gend_Rap_Certificacion);
                        }


                        if (!Convert.ToBoolean(listaRap["flag"]))
                        {
                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }

                        if (objDatahabilitacion != null)
                        {
                            foreach (T_GEND_HABILIT_CERTIFICACION o_T_Gend_Habilit_Certificacion in objDatahabilitacion)
                            {
                                o_T_Gend_Habilit_Certificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Habilit_Certificacion.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Habilit_Certificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Habilit_Certificacion.FEC_ACT = Variables.FechaHoy;
                                o_T_Gend_Habilit_Certificacion.FLG_ESTADO = true;
                                o_T_Gend_Habilit_Certificacion.XCERTIFICACION = oProcesoCertificacion.XID_CETIFICACION;
                                listaHabilitacion = new T_GEND_HABILIT_CERTIFICACION_LN().prd_inserta_gend_habilit_certificacion(o_T_Gend_Habilit_Certificacion);
                            }

                            if (!Convert.ToBoolean(listaHabilitacion["flag"]))
                            {
                                lista.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }


                        result_H = new T_GEND_PROCESO_CERTIFICACION_LN().PRD_INSERT_HCERTIF_TIMELINE(oProcesoCertificacion.XID_CETIFICACION);

                        if (!Convert.ToBoolean(result_H["flag"]))
                        {
                            lista_H.Add("*", result_H["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista_H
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

            ViewData["XTIPO_"] = CShrapEncryption.EncryptString("Certificacion", VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString("DGAC", VariablesWeb.AuthKey);

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oProcesoCertificacion.XID_PERSONA_JURIDICA, tipo = ViewData["XTIPO_"], tipo_usuario = ViewData["XTIPO_USUARIO_"] })
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystem]
        [HttpPost]
        public JsonResult UpdateInicioProceso(T_GEND_PROCESO_CERTIFICACION oProcesoCertificacion, List<T_GEND_RAP_CERTIFICACION> objDataRap, List<T_GEND_HABILIT_CERTIFICACION> objDatahabilitacion, List<T_GENM_CONTACTO_CERTIFICACION> l_Contactos)
        {
            oProcesoCertificacion.FEC_ACT = DateTime.Now;
            oProcesoCertificacion.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> listaContacto = new Dictionary<string, object>();
            Dictionary<string, object> listaRap = new Dictionary<string, object>();
            Dictionary<string, object> listaHabilitacion = new Dictionary<string, object>();

            if (oProcesoCertificacion != null)
            {
                try
                {
                    oProcesoCertificacion.FEC_REG = Variables.FechaHoy;
                    oProcesoCertificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oProcesoCertificacion.FLG_ESTADO = true;
                    result = new T_GEND_PROCESO_CERTIFICACION_LN().prd_Update_InicioProceso(oProcesoCertificacion);

                    oProcesoCertificacion.XID_CETIFICACION = Convert.ToString(result["Id_Certificacion"]);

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

                        //GUARDAMOS LOS CONTACTOS RESPONSABLES DEL PROCESO DE CERTIFICACION
                        foreach (T_GENM_CONTACTO_CERTIFICACION o_Contacto in l_Contactos)
                        {
                            o_Contacto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Contacto.FEC_REG = Variables.FechaHoy;
                            o_Contacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Contacto.FEC_ACT = Variables.FechaHoy;
                            o_Contacto.FLG_ESTADO = true;
                            o_Contacto.XCERTIFICACION = oProcesoCertificacion.XID_CETIFICACION;
                            listaRap = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_inserta_contacto_ProcesoCertificacion(o_Contacto);
                        }

                        //GUARDAMOS LA RAP
                        foreach (T_GEND_RAP_CERTIFICACION o_T_Gend_Rap_Certificacion in objDataRap)
                        {
                            o_T_Gend_Rap_Certificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Rap_Certificacion.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Rap_Certificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Rap_Certificacion.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Rap_Certificacion.FLG_ESTADO = true;
                            o_T_Gend_Rap_Certificacion.XCERTIFICACION = oProcesoCertificacion.XID_CETIFICACION;
                            listaRap = new T_GEND_RAP_CERTIFICACION_LN().prd_inserta_gend_rap_certificacion(o_T_Gend_Rap_Certificacion);
                        }


                        if (!Convert.ToBoolean(listaRap["flag"]))
                        {
                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }

                        if (objDatahabilitacion != null)
                        {
                            foreach (T_GEND_HABILIT_CERTIFICACION o_T_Gend_Habilit_Certificacion in objDatahabilitacion)
                            {
                                o_T_Gend_Habilit_Certificacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Habilit_Certificacion.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Habilit_Certificacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Habilit_Certificacion.FEC_ACT = Variables.FechaHoy;
                                o_T_Gend_Habilit_Certificacion.FLG_ESTADO = true;
                                o_T_Gend_Habilit_Certificacion.XCERTIFICACION = oProcesoCertificacion.XID_CETIFICACION;
                                listaHabilitacion = new T_GEND_HABILIT_CERTIFICACION_LN().prd_inserta_gend_habilit_certificacion(o_T_Gend_Habilit_Certificacion);
                            }

                            if (!Convert.ToBoolean(listaHabilitacion["flag"]))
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

            ViewData["XTIPO_"] = CShrapEncryption.EncryptString("Certificacion", VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString("DGAC", VariablesWeb.AuthKey);

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("PersonaJuridica", "PersonaJuridica", new { IDPERSONAJURIDICA = oProcesoCertificacion.XID_PERSONA_JURIDICA, tipo = ViewData["XTIPO_"], tipo_usuario = ViewData["XTIPO_USUARIO_"] })
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystem]
        [HttpPost]
        public JsonResult ListarContactosProceso(string objProcesoCertificacion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_CONTACTO_CERTIFICACION> l_GEND_CONTATO_PROCESO = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_pagina_Contacto_ProcesoCertificacion(objProcesoCertificacion, page, pageSize);

            pageSize = l_GEND_CONTATO_PROCESO.Count == 0 ? 0 : l_GEND_CONTATO_PROCESO[0].TotalVirtual;

            return Json(new { l_GEND_CONTATO_PROCESO = l_GEND_CONTATO_PROCESO, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult TramiteDocModify()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_ViewTramite", TMAe_color_ojo);
        }

        [UserSystem]
        public ActionResult HistoricoReunion(string xid_proceso)
        {
            T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = xid_proceso;
            o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Proceso(o_GEND_PROCESO_CERTIFICACION);

            return View(o_GEND_PROCESO_CERTIFICACION);
        }


        [UserSystem]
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

        [UserSystem]
        public ActionResult NuevaActividad2()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_NuevaActividad2", TMAe_color_ojo);
        }

        [UserSystem]
        public ActionResult DetalleActividad()
        {
            T_MAE_COLOR_CABELLO TMAe_color_ojo = null;

            return PartialView("_DetalleActividad", TMAe_color_ojo);
        }


        [UserSystem]
        [HttpPost]
        public JsonResult GetSolicitante(string XPERSONAJURIDICA)
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONA_JURIDICA = new T_GEND_PROCESO_CERTIFICACION_LN().prd_Select_Solicitante(XPERSONAJURIDICA);
            return Json(new { o_GENM_PERSONA_JURIDICA });
        }


        [UserSystem]
        [HttpPost]
        public JsonResult BuscarExpediente(string num_expediente, string xid_anio)
        {
            bool rpta;
            num_expediente = num_expediente.Trim();

            T_MAE_ANO o_TMAE_ANO = new T_MAE_ANO();
            o_TMAE_ANO.XANO = xid_anio;
            o_TMAE_ANO = new T_MAE_ANO_LN().prd_detalle_Ano(o_TMAE_ANO);
            int id_anio = Convert.ToInt32(o_TMAE_ANO.DESCRIPCION.Trim());
            try
            {
                //Servicio de Consulta pra Tramite Documentario
                #region wwss-STD
                var obj = new WServiceSTD.ServiciosClient();
                //situacionmitramite obj = new situacionmitramite();
                //obj.Timeout = 20000;
                //string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
                //string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString(); 
                //System.Net.WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
                //obj.Proxy = _webP;
                //obj.Proxy.Credentials = System.Net.CredentialCache.DefaultNetworkCredentials;
                expedienteWSDto bean_ExpedienteSTD = new expedienteWSDto();

                bean_ExpedienteSTD = obj.consultaExpediente(id_anio, num_expediente);

                if (bean_ExpedienteSTD == null)
                {
                    Dictionary<string, object> lista = new Dictionary<string, object>();
                    lista.Add("*", "El servicio de Consulta de Trámite en estos momentos no esta activo");
                    rpta = false;
                    return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
                }
                obj.Abort();
                #endregion

                T_GENM_CERTIF_REUNIONES o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES();
                if (bean_ExpedienteSTD.noexpediente == null)
                {
                    Dictionary<string, object> lista = new Dictionary<string, object>();
                    lista.Add("*", "El Nro. de Expediente no existe. Verifique!!!");
                    rpta = false;
                    return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    o_GENM_CERTIF_REUNIONES.DOC_STD = DataUtil.NullString(bean_ExpedienteSTD.noexpediente).Trim();
                    o_GENM_CERTIF_REUNIONES.FEC_INGRESO = DataUtil.NullString(bean_ExpedienteSTD.fechahoradeiniciodetramite.Trim());
                    o_GENM_CERTIF_REUNIONES.DOC_SOLICITANTE_STD = DataUtil.NullString(bean_ExpedienteSTD.tipodedocumento.Trim());
                    o_GENM_CERTIF_REUNIONES.ASUNTO_DOC_STD = DataUtil.NullString(bean_ExpedienteSTD.asunto).Trim();
                    o_GENM_CERTIF_REUNIONES.DOC_NUM_ORIGEN_STD = DataUtil.NullString(bean_ExpedienteSTD.numerodedocumento).Trim();
                }

                rpta = true;
                return Json(new { o_GENM_CERTIF_REUNIONES = o_GENM_CERTIF_REUNIONES, rpta = rpta }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                Dictionary<string, object> lista = new Dictionary<string, object>();
                lista.Add("*", "El servicio de Consulta de Trámite en estos momentos no esta activo");
                rpta = false;
                return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
            }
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

        [UserSystem]
        [HttpPost]
        public JsonResult ListarActividades(string xId_Proceso, int page = 0, int pageSize = 10)
        {
            List<T_GENM_CERTIF_REUNIONES> l_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_sel_pag_actividades(xId_Proceso, page, pageSize);

            pageSize = l_GENM_CERTIF_REUNIONES.Count == 0 ? 0 : l_GENM_CERTIF_REUNIONES[0].TotalVirtual;

            return Json(new { l_GENM_CERTIF_REUNIONES = l_GENM_CERTIF_REUNIONES, pageSize = pageSize });
        }


        [UserSystem]
        public ActionResult AprobarFase(string xid_Proceso = "")
        {
            T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = xid_Proceso;
            o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Proceso(o_GEND_PROCESO_CERTIFICACION);
            o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO = "";
            o_GEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = "";
            ViewBag.FechaHoy = DateTime.Now.ToString("dd/MM/yyyy");

            return PartialView("_AprobarFase", o_GEND_PROCESO_CERTIFICACION);
        }

        [UserSystem]
        public ActionResult CancelacionProceso(string xid_Proceso = "")
        {
            T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();
            o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = xid_Proceso;
            o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO = "";
            ViewBag.FechaHoy = DateTime.Now.ToString("dd/MM/yyyy");

            return PartialView("_CancelacionProceso", o_GEND_PROCESO_CERTIFICACION);
        }

        private bool ValidaAprobacionFase(T_GEND_PROCESO_CERTIFICACION o_PROCESO_CERTIFICACION)
        {
            ModelState.Clear();

            //evaluamos mensajes de dsalida segun Condicion


            if (DataUtil.NullString(o_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO).Trim().Length == 0)
            {
                ModelState.AddModelError("XFEC_INICIO_PROCESO", "Debe Ingresar una fecha valida");
            }
            else
            {
                try
                {
                    o_PROCESO_CERTIFICACION.FEC_INICIO_PROCESO = Convert.ToDateTime(o_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("XFEC_INICIO_PROCESO", "Debe Ingresar una fecha valida." + ex.Message.ToString());
                }
            }

            if (DataUtil.NullString(o_PROCESO_CERTIFICACION.OBSERVACION_PROCESO).Trim().Length == 0)
            {
                ModelState.AddModelError("OBSERVACION_PROCESO", "Debe registra una observación");
            }

            return ModelState.IsValid;
        }


        [UserSystem]
        [HttpPost]
        public JsonResult SaveAprobarFase(T_GEND_PROCESO_CERTIFICACION o_PROCESO_CERTIFICACION)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();



            if (o_PROCESO_CERTIFICACION != null)
            {

                var valido = ValidaAprobacionFase(o_PROCESO_CERTIFICACION);

                if (valido)
                {

                    T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();

                    try
                    {
                        o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = o_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION;
                        o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO = o_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO;
                        o_GEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = DataUtil.NullString(o_PROCESO_CERTIFICACION.OBSERVACION_PROCESO);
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
                else
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = Utiles.GetErrorsFromModelState(ModelState),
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

        [UserSystem]
        [HttpPost]
        public JsonResult EliminarProceso(T_GEND_PROCESO_CERTIFICACION o_PROCESO_CERTIFICACION)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();



            if (o_PROCESO_CERTIFICACION != null)
            {
                var valido = ValidaAprobacionFase(o_PROCESO_CERTIFICACION);
                if (valido)
                {
                    T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();

                    try
                    {
                        o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = o_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION;
                        o_GEND_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO = o_PROCESO_CERTIFICACION.XFEC_INICIO_PROCESO;
                        o_GEND_PROCESO_CERTIFICACION.OBSERVACION_PROCESO = DataUtil.NullString(o_PROCESO_CERTIFICACION.OBSERVACION_PROCESO);
                        o_GEND_PROCESO_CERTIFICACION.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_GEND_PROCESO_CERTIFICACION.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_PROCESO_CERTIFICACION_LN().prd_Remove_Proceso(o_GEND_PROCESO_CERTIFICACION);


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
                else
                {
                    return Json(new
                    {
                        rpta = false,
                        errores = Utiles.GetErrorsFromModelState(ModelState),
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

        /*public JsonResult EliminarProceso(string Index)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (Index!= null)
            {

                T_GEND_PROCESO_CERTIFICACION o_GEND_PROCESO_CERTIFICACION = new T_GEND_PROCESO_CERTIFICACION();

                try
                {
                    o_GEND_PROCESO_CERTIFICACION.XID_PROCESO_CERTIFICACION = Index;
                    o_GEND_PROCESO_CERTIFICACION.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GEND_PROCESO_CERTIFICACION.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_PROCESO_CERTIFICACION_LN().prd_Remove_Proceso(o_GEND_PROCESO_CERTIFICACION);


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
        }*/


        [UserSystem]
        public ActionResult DesignaTrabajo(string Index = "")
        {


            T_GENM_CERTIF_REUNIONES o_GENM_CERTIF_REUNIONES = new T_GENM_CERTIF_REUNIONES_LN().prd_Selec_Reunion(Index);
            o_GENM_CERTIF_REUNIONES.XID_CERTIF_REUNINES = Index;


            T_GEND_ASIG_INSPECTOR_CERTIF o_GEND_ASIG_INSPECTOR_CERTIF = new T_GEND_ASIG_INSPECTOR_CERTIF();
            o_GEND_ASIG_INSPECTOR_CERTIF.XID_PROCESO_CERTIFICACION = o_GENM_CERTIF_REUNIONES.XID_PROCESO_CERTIFICACION;
            List<T_GEND_ASIG_INSPECTOR_CERTIF> l_GEND_ASIG_INSPECTOR_CERTIF = new T_GEND_ASIG_INSPECTOR_CERTIF_LN().prd_select_GrupoInspectores(o_GEND_ASIG_INSPECTOR_CERTIF);

            List<T_GEND_ASIG_INSPECTOR_CERTIF> ListAsigInspectorCertif = l_GEND_ASIG_INSPECTOR_CERTIF.Select(o => new T_GEND_ASIG_INSPECTOR_CERTIF
            {
                XID_INSPECTOR = o.XIDINSPECTOR,
                XNOMBRECOMPLETO = o.FLG_JPC ? string.Format("{0} (JPC)", o.XNOMBRECOMPLETO) : o.XNOMBRECOMPLETO,
                STR_FLG_ESTADO = o.FLG_JPC ? "1" : "2"
            })
                .OrderBy(o => o.STR_FLG_ESTADO)
                .ToList();

            //ViewBag.NombreInspector=l_GEND_ASIG_INSPECTOR_CERTIF.Where(p => p.FLG_JPC == true).First().XNOMBRECOMPLETO.ToString();
            //o_GENM_CERTIF_REUNIONES.XID_INSPECTOR = l_GEND_ASIG_INSPECTOR_CERTIF.Where(p => p.FLG_JPC == true).First().XIDINSPECTOR.ToString();

            ViewBag.ListAsigInspectorCertif = ListAsigInspectorCertif;
            ViewBag.FechaDerivacion = DateTime.Now.ToString("dd/MM/yyyy");

            return PartialView("_DesignaTrabajo", o_GENM_CERTIF_REUNIONES);
        }


        public JsonResult SaveDesignacion(T_GEND_DESIGNACION_REUNION objDesignacion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            Dictionary<string, object> datosParaCorreo = new Dictionary<string, object>();

            if (objDesignacion != null)
            {
                try
                {
                    objDesignacion.FEC_REG = DateTime.Now;
                    objDesignacion.FEC_ACT = DateTime.Now;

                    objDesignacion.FEC_REG = Variables.FechaHoy;
                    objDesignacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDesignacion.FLG_ESTADO = true;
                    objDesignacion.FEC_DESIGNACION = Variables.FechaHoy;
                    objDesignacion.FLG_RECEPCION = false;
                    result = new T_GEND_DESIGNACION_REUNION_LN().prd_Save_Designacion(objDesignacion);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    //enviando mensaje a inspector con copia a administradores de certificaciones
                    bool flg_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
                    if (flg_correo)
                    {
                        datosParaCorreo = new T_GEND_DESIGNACION_REUNION_LN().prd_Datos_Correo(objDesignacion);

                        StringBuilder messageCorreo = new StringBuilder();
                        messageCorreo.Append("<p>Buen día Estimad@ " + datosParaCorreo["Nombre_Inspector"].ToString() + ", <br>");
                        messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(objDesignacion.FEC_REG) + " se realizó la asignación de la actividad " + datosParaCorreo["Asunto_Doc_STD"].ToString() + " correspondiente a la Fase " + datosParaCorreo["Orden_Fase"].ToString() + " del proceso de certificación " + datosParaCorreo["Desc_Giro"].ToString() + " para la empresa " + datosParaCorreo["Razon_Social"].ToString());
                        CCorreo mail = new CCorreo();
                        result_correo = mail.EnviarArchivoAdjunto(datosParaCorreo["Usuario_Correo_Insp"].ToString(), datosParaCorreo["Usuario_Correo_Admin"].ToString(), "Nueva Actividad Asignada", messageCorreo, "", "", "", null);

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

        [UserSystem]
        public ActionResult AdjuntarFile(string xid_certif_reuniones, string xid_proceso_certificacion)
        {
            //EVALUAMOS LA FASE DE CERTIFICACION 
            T_GEND_PROCESO_CERTIFICACION obj_Proceso = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Corta(xid_proceso_certificacion);
            T_GENM_ADJUNTO_CERTIF o_TGENM_ADJUNTO_CERTIF = null;

            o_TGENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF_LN().prd_det_respuesta(xid_certif_reuniones);

            if (o_TGENM_ADJUNTO_CERTIF != null)
            {
                o_TGENM_ADJUNTO_CERTIF.XID_CERTIF_REUNION = xid_certif_reuniones;
                ViewBag.Documento = o_TGENM_ADJUNTO_CERTIF.DESC_TRAMITE;
                ViewBag.Fecha_Documento = o_TGENM_ADJUNTO_CERTIF.STR__FEC_OFICIO;
                ViewBag.Observacion = o_TGENM_ADJUNTO_CERTIF.RESUMEN_RESPUESTA;
                o_TGENM_ADJUNTO_CERTIF.TIENE_RESPUESTA = true;
            }
            else
            {
                o_TGENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF();
                o_TGENM_ADJUNTO_CERTIF.XID_CERTIF_REUNION = xid_certif_reuniones;
                o_TGENM_ADJUNTO_CERTIF.TIENE_RESPUESTA = false;
                ViewBag.Documento = "No Aplica";
                ViewBag.Fecha_Documento = "No Aplica";
                ViewBag.Observacion = "No se ha respondido aún a esta actividad";
            }

            o_TGENM_ADJUNTO_CERTIF.ORDEN = obj_Proceso.ORDEN_FASE;
            o_TGENM_ADJUNTO_CERTIF.FASE_CERTIFICACION_ACTUAL = obj_Proceso.FASE_CERTIFICACION_ACTUAL;
            o_TGENM_ADJUNTO_CERTIF.NRO_CERTIFICADO = obj_Proceso.NRO_CERTIFICADO;

            return PartialView("_AdjuntarFile", o_TGENM_ADJUNTO_CERTIF);
        }

        [UserSystemAttribute]
        public ActionResult HRespuestasXItem(string xid_certif_reuniones, string xid_proceso_certificacion)
        {
            //EVALUAMOS LA FASE DE CERTIFICACION 
            T_GEND_PROCESO_CERTIFICACION obj_Proceso = new T_GEND_PROCESO_CERTIFICACION_LN().prd_DetalleCab_Corta(xid_proceso_certificacion);
            T_GEND_HDESIGNACION_RESPUESTA o_GEND_HDR_ID_DESIGNACION_REUNION = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_Get_IdDesignacionReunion(xid_certif_reuniones);
            T_GEND_HDESIGNACION_RESPUESTA o_GEND_HDESIGNACION_RESPUESTA = new T_GEND_HDESIGNACION_RESPUESTA_LN().prd_Cab_HDesignacion(o_GEND_HDR_ID_DESIGNACION_REUNION.XID_DESIGNACION_REUNION);
            o_GEND_HDESIGNACION_RESPUESTA.XID_ORDEN = CShrapEncryption.EncryptString(o_GEND_HDESIGNACION_RESPUESTA.ORDEN_FASE.ToString().Trim(), VariablesWeb.AuthKey);

            return PartialView("_HRespuestasXItem", o_GEND_HDESIGNACION_RESPUESTA);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaAdjuntos(string xid_certif_reunion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_ADJUNTO_CERTIF> l_GENM_ADJUNTO_CERTIF = new T_GENM_ADJUNTO_CERTIF_LN().prd_view_adjuntos_expediente(xid_certif_reunion, page, pageSize);

            pageSize = l_GENM_ADJUNTO_CERTIF.Count == 0 ? 0 : l_GENM_ADJUNTO_CERTIF[0].TotalVirtual;

            return Json(new { l_GENM_ADJUNTO_CERTIF = l_GENM_ADJUNTO_CERTIF, pageSize = pageSize });
        }

        [UserSystem]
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
        [HttpPost]
        public JsonResult ListaHAdjuntos(string xid_hdesignacion_respuesta, int page = 0, int pageSize = 10)
        {
            List<T_GEND_HADJUNTO_ITEM_CERTIF> l_GEND_HADJUNTO_ITEM_CERTIF = new T_GEND_HADJUNTO_ITEM_CERTIF_LN().prd_select_adjuntos_expediente(xid_hdesignacion_respuesta, page, pageSize);

            pageSize = l_GEND_HADJUNTO_ITEM_CERTIF.Count == 0 ? 0 : l_GEND_HADJUNTO_ITEM_CERTIF[0].TotalVirtual;

            return Json(new { l_GEND_HADJUNTO_ITEM_CERTIF = l_GEND_HADJUNTO_ITEM_CERTIF, pageSize = pageSize });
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
