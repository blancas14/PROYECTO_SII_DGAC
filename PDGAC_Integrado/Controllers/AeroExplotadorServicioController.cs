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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class AeroExplotadorServicioController : baseController
    {
        //
        // GET: /AeroPerJurid/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GEND_AERO_PER_JURID o_T_GEND_AERO_PER_JURID = new T_GEND_AERO_PER_JURID();
            ViewBag.ListaRazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_select_razon_social();
          
            return View(o_T_GEND_AERO_PER_JURID);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarRazonSocial( string objRazonSocial , string objRuc, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_select_pag_razon_social(objRazonSocial, objRuc, page, pageSize);

            pageSize = l_GENM_PERSONA_JURIDICA.Count == 0 ? 0 : l_GENM_PERSONA_JURIDICA[0].TotalVirtual;

            return Json(new { l_GENM_PERSONA_JURIDICA = l_GENM_PERSONA_JURIDICA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult AeroPerJurid(string Index = "")
        {
            T_GEND_AERO_PER_JURID o_GEND_AERO_PER_JURID = new T_GEND_AERO_PER_JURID();

            List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_det_persona_juridica(Index);

            ViewData["XRAZONSOCIAL_"] = l_GENM_PERSONA_JURIDICA[0].RAZON_SOCIAL;
            ViewData["XRUC_"] = l_GENM_PERSONA_JURIDICA[0].RUC;
            ViewData["XPERSONAJURIDICA_"] = Index;

            return PartialView("AeroPerJurid", o_GEND_AERO_PER_JURID);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarAerodromos()
        {
            try
            {
                List<T_MAE_AERODROMO> l_MAE_AERODROMO = new T_MAE_AERODROMO_LN().prd_sel_cb_aerodromo();
                return Json(new
                {
                    rpta = true,
                    data = l_MAE_AERODROMO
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
        public JsonResult SaveRegistroAeroPerJurid(List<T_GEND_AERO_PER_JURID> objAeroPerJurid)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaAeroPerJurid = new Dictionary<string, object>();

            try
            {
                if (objAeroPerJurid != null)
                {
                    foreach (T_GEND_AERO_PER_JURID oAeroPerJurid in objAeroPerJurid)
                    {
                        oAeroPerJurid.FEC_REG = Variables.FechaHoy;
                        oAeroPerJurid.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAeroPerJurid.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oAeroPerJurid.FEC_ACT = Variables.FechaHoy;

                        if (DataUtil.NullString(oAeroPerJurid.XID_AERO_PER_JURID).Trim().Equals(string.Empty))
                        {
                            listaAeroPerJurid = new T_GEND_AERO_PER_JURID_LN().prd_inserta_aero_per_jur(oAeroPerJurid);
                        }
                        else
                        {
                            listaAeroPerJurid = new T_GEND_AERO_PER_JURID_LN().prd_actualiza_aero_per_jur(oAeroPerJurid);
                        }

                        if (!(bool)listaAeroPerJurid["flag"])
                        {
                            listaError.Add("*", listaAeroPerJurid["message"].ToString() + " (Aeródromo: " + oAeroPerJurid.OACI.ToString() + ")");
                            return Json(new
                            {
                                rpta = false,
                                errores = listaError
                            }, JsonRequestBehavior.AllowGet);
                            break;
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRegistroAeroPerJuridXML(List<T_GEND_EXPLOTADOR_SERVICIO> objAeroPerJurid)
        {

            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaAeroPerJurid = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();


            try
            {
                if (objAeroPerJurid != null)
                {
                    List<T_GEND_EXPLOTADOR_SERVICIO> LIST_AERO_PER_JURID = new List<T_GEND_EXPLOTADOR_SERVICIO>();

                    foreach (T_GEND_EXPLOTADOR_SERVICIO oAeroPerJurid in objAeroPerJurid)
                    {
                        T_GEND_EXPLOTADOR_SERVICIO AEROPERJURID = new T_GEND_EXPLOTADOR_SERVICIO();

                        if (DataUtil.NullString(oAeroPerJurid.XID_EXPLOTADOR_SERVICIO).Trim().Equals(string.Empty))
                        {
                            AEROPERJURID.ID_EXPLOTADOR_SERVICIO = 0;
                        }
                        else
                        {
                            AEROPERJURID.ID_EXPLOTADOR_SERVICIO = Convert.ToInt32(CShrapEncryption.DecryptString(oAeroPerJurid.XID_EXPLOTADOR_SERVICIO, VariablesWeb.AuthKey));
                        }

                        AEROPERJURID.ID_AERODROMO = Convert.ToInt32(oAeroPerJurid.ID_AERODROMO);
                        AEROPERJURID.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(oAeroPerJurid.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        AEROPERJURID.FECHA_INICIO = oAeroPerJurid.FECHA_INICIO;
                        AEROPERJURID.FECHA_FIN = oAeroPerJurid.FECHA_FIN;
                        AEROPERJURID.FLG_ESTADO = oAeroPerJurid.FLG_ESTADO; // == true ? 1 : 0;
                        AEROPERJURID.FEC_REG = Variables.FechaHoy;
                        AEROPERJURID.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        AEROPERJURID.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        AEROPERJURID.FEC_ACT = Variables.FechaHoy;
                        AEROPERJURID.OACI = oAeroPerJurid.OACI;
                        LIST_AERO_PER_JURID.Add(AEROPERJURID);
                    }

                    var xEleAeroPerJurid = new XElement("ROW",
                            from emp in LIST_AERO_PER_JURID
                            select new XElement("T_GEND_EXPLOTADOR_SERVICIO",
                                           new XElement("ID_EXPLOTADOR_SERVICIO", emp.ID_EXPLOTADOR_SERVICIO),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("ID_AERODROMO", emp.ID_AERODROMO),
                                           new XElement("FECHA_INICIO", emp.FECHA_INICIO),
                                           new XElement("FECHA_FIN", emp.FECHA_FIN),
                                           new XElement("FLG_ESTADO", emp.FLG_ESTADO),
                                           new XElement("FEC_REG", emp.FEC_REG),
                                           new XElement("ID_USUARIO_REG", emp.ID_USUARIO_REG),
                                           new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT),
                                           new XElement("FEC_ACT", emp.FEC_ACT),
                                           new XElement("OACI", emp.OACI)
                                       ));

                    listaAeroPerJurid = new T_GEND_EXPLOTADOR_SERVICIO_LN().prd_inserta_aero_explot_xml(xEleAeroPerJurid);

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
                        foreach (T_GEND_EXPLOTADOR_SERVICIO oAeroPerJurid in objAeroPerJurid)
                        {
                            if (DataUtil.NullString(oAeroPerJurid.XID_EXPLOTADOR_SERVICIO).Trim().Equals(string.Empty))
                            {
                                oAeroPerJurid.FEC_REG = Variables.FechaHoy;
                                oAeroPerJurid.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                                result = new T_GEND_EXPLOTADOR_SERVICIO_LN().prd_inserta_aero_explot_servi(oAeroPerJurid);
                            }
                            else
                            {
                                oAeroPerJurid.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                oAeroPerJurid.FEC_ACT = Variables.FechaHoy;

                                result = new T_GEND_EXPLOTADOR_SERVICIO_LN().prd_act_aero_explot_servi(oAeroPerJurid);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult dataGrillaAerodromoEmpresas(string PersonaJuridica)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            try
            {
                List<T_GEND_EXPLOTADOR_SERVICIO> l_T_Gend_Explotador_Servicio = new T_GEND_EXPLOTADOR_SERVICIO_LN().prd_emp_exp_x_aerodromo(PersonaJuridica);

                return Json(new
                {
                    rpta = true,
                    l_T_Gend_Explotador_Servicio = l_T_Gend_Explotador_Servicio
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
        public JsonResult SaveRegistroAeroPerJuridCD(T_GEND_AERO_PER_JURID objAeroPerJurid)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objAeroPerJurid.FEC_REG = DateTime.Now;
                objAeroPerJurid.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objAeroPerJurid.XID_AERO_PER_JURID).Trim().Equals(string.Empty))
                {
                    objAeroPerJurid.FEC_REG = Variables.FechaHoy;
                    objAeroPerJurid.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GEND_AERO_PER_JURID_LN().prd_inserta_aero_per_jur(objAeroPerJurid);
                }
                else
                {
                    objAeroPerJurid.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAeroPerJurid.FEC_ACT = Variables.FechaHoy;

                    result = new T_GEND_AERO_PER_JURID_LN().prd_actualiza_aero_per_jur(objAeroPerJurid);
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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
