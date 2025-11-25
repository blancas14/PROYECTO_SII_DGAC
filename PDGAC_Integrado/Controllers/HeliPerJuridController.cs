using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class HeliPerJuridController : baseController
    {
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GEND_AERO_PER_JURID o_T_GEND_AERO_PER_JURID = new T_GEND_AERO_PER_JURID();
            ViewBag.ListaRazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social();

            return View(o_T_GEND_AERO_PER_JURID);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarRazonSocial(string objRazonSocial, string objRuc, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_pag_razon_social(objRazonSocial, objRuc, page, pageSize);

            pageSize = l_GENM_PERSONA_JURIDICA.Count == 0 ? 0 : l_GENM_PERSONA_JURIDICA[0].TotalVirtual;

            return Json(new { l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult HeliPerJurid(string Index = "")
        {
            T_GEND_HELIP_PER_JURID o_GEND_HELIP_PER_JURID = new T_GEND_HELIP_PER_JURID();

            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_det_persona_juridica(Index);

            ViewData["XRAZONSOCIAL_"] = l_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL;
            ViewData["XRUC_"] = l_GENM_PERSONA_JURIDICA[0].RUC;
            ViewData["XPERSONAJURIDICA_"] = Index;

            return PartialView("HeliPerJurid", o_GEND_HELIP_PER_JURID);
        }
        
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarHelipuertos()
        {
            try
            {
                List<T_GENM_HELIPUERTO> l_Genm_Helipuerto = new T_GENM_HELIPUERTO_LN().prd_select_Helipuerto();
                return Json(new
                {
                    rpta = true,
                    data = l_Genm_Helipuerto
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult dataGrillaHelipuertoEmpresas(string PersonaJuridica)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            try
            {
                List<T_GEND_HELIP_PER_JURID> l_T_GEND_HELIP_PER_JURID = new T_GEND_HELIP_PER_JURID_LN().prd_empresas_x_helipuerto(PersonaJuridica);

                return Json(new
                {
                    rpta = true,
                    l_T_GEND_HELIP_PER_JURID = l_T_GEND_HELIP_PER_JURID
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroHelipPerJuridXML(List<T_GEND_HELIP_PER_JURID> objHelipPerJurid)
        {

            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaAeroPerJurid = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();


            try
            {
                if (objHelipPerJurid != null)
                {
                    List<T_GEND_HELIP_PER_JURID> LIST_HELIP_PER_JURID = new List<T_GEND_HELIP_PER_JURID>();

                    foreach (T_GEND_HELIP_PER_JURID oHelipPerJurid in objHelipPerJurid)
                    {
                        T_GEND_HELIP_PER_JURID AEROPERJURID = new T_GEND_HELIP_PER_JURID();

                        if (DataUtil.NullString(oHelipPerJurid.XID_HELIP_PER_JURID).Trim().Equals(string.Empty))
                        {
                            AEROPERJURID.ID_HELIP_PER_JURID = 0;
                        }
                        else
                        {
                            AEROPERJURID.ID_HELIP_PER_JURID = Convert.ToInt32(CShrapEncryption.DecryptString(oHelipPerJurid.XID_HELIP_PER_JURID, VariablesWeb.AuthKey));
                        }

                        AEROPERJURID.ID_HELIPUERTO = Convert.ToInt32(oHelipPerJurid.ID_HELIPUERTO);
                        AEROPERJURID.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(oHelipPerJurid.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        AEROPERJURID.ID_PAIS = Convert.ToInt32(oHelipPerJurid.ID_PAIS);
                        AEROPERJURID.FECHA_INICIO = oHelipPerJurid.FECHA_INICIO;
                        AEROPERJURID.FECHA_FIN = oHelipPerJurid.FECHA_FIN;
                        AEROPERJURID.FLG_ESTADO = oHelipPerJurid.FLG_ESTADO; // == true ? 1 : 0;
                        AEROPERJURID.FEC_REG = Variables.FechaHoy;
                        AEROPERJURID.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        AEROPERJURID.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        AEROPERJURID.FEC_ACT = Variables.FechaHoy;
                        AEROPERJURID.OACI = oHelipPerJurid.OACI;
                        LIST_HELIP_PER_JURID.Add(AEROPERJURID);
                    }

                    var xEleAeroPerJurid = new XElement("ROW",
                            from emp in LIST_HELIP_PER_JURID
                            select new XElement("T_GEND_HELIP_PER_JURID",
                                           new XElement("ID_HELIP_PER_JURID", emp.ID_HELIP_PER_JURID),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("ID_HELIPUERTO", emp.ID_HELIPUERTO),
                                           new XElement("ID_PAIS", emp.ID_PAIS),
                                           new XElement("FECHA_INICIO", emp.FECHA_INICIO),
                                           new XElement("FECHA_FIN", emp.FECHA_FIN),
                                           new XElement("FLG_ESTADO", emp.FLG_ESTADO),
                                           new XElement("FEC_REG", emp.FEC_REG),
                                           new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG),
                                           new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT),
                                           new XElement("FEC_ACT", emp.FEC_ACT),
                                           new XElement("OACI", emp.OACI)
                                       ));

                    listaAeroPerJurid = new T_GEND_HELIP_PER_JURID_LN().prd_inserta_heliperjurid_xml(xEleAeroPerJurid);

                    if (!(bool)listaAeroPerJurid["flag"])
                    {
                        listaError.Add("*", listaAeroPerJurid["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        foreach (T_GEND_HELIP_PER_JURID oHelipPerJurid in objHelipPerJurid)
                        {
                            if (DataUtil.NullString(oHelipPerJurid.XID_HELIP_PER_JURID).Trim().Equals(string.Empty))
                            {
                                oHelipPerJurid.FEC_REG = Variables.FechaHoy;
                                oHelipPerJurid.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                                result = new T_GEND_HELIP_PER_JURID_LN().prd_inserta_helip_per_jur(oHelipPerJurid);
                            }
                            else
                            {
                                oHelipPerJurid.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                oHelipPerJurid.FEC_ACT = Variables.FechaHoy;

                                result = new T_GEND_HELIP_PER_JURID_LN().prd_actualiza_helip_per_jur(oHelipPerJurid);
                            }


                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                listaError.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = listaError
                                }, JsonRequestBehavior.AllowGet);
                                break;
                            }
                        }
                    }


                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

    }
}
