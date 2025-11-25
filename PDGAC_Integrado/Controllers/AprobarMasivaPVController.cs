using Entidades;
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
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class AprobarMasivaPVController : baseController
    {
        //
        // GET: /AprobarMasivaPV/

        public int Id_Estado_Aprobado = (int)UtilFactoria.EnumEstadoPlanVigiAnual.Id_Aprobado;
        public int Id_Estado_Planificado = (int)UtilFactoria.EnumEstadoPlanVigiAnual.Id_PorAprobar;
        public int Id_Estado_Programado = (int)UtilFactoria.EnumEstadoActividadVigilancia.Id_Aprobado;

        [UserSystemAttribute]
        public ActionResult Index()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            int cont = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Count();

            if (cont > 0)
            {
                o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;
                o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).ToList();
            }
            else
            {
                o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();
            }
             

            return View(o_BEReporteVigilancia);
        }

        [UserSystemAttribute]
        public ActionResult IndexAvsec()
        {
            BEReporteVigilancia o_BEReporteVigilancia = new BEReporteVigilancia();

            T_GENM_PLAN_VIGILANCIA_DS t_Genm_Plan_Vigilancia = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_select_reporte_admin();


            int cont = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Count();

            if (cont > 0)
            {
                o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = t_Genm_Plan_Vigilancia.l_T_Mae_Estado_Plan_Vigi_Anual;
                o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = t_Genm_Plan_Vigilancia.l_T_Genm_Coordinacion_Tecnica.Where(p => p.XCOORDINACIONTECNICA == VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).ToList();
            }
            else
            {
                o_BEReporteVigilancia.l_T_Mae_Estado_Plan_Vigi_Anual = new List<T_MAE_ESTADO_PLAN_VIGI_ANUALDS>();
                o_BEReporteVigilancia.l_T_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();
            }


            return View(o_BEReporteVigilancia);
        }
        
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult AprobacionMasiva(string Id_Ano, string Id_Coordinacion_Tecnica)
        {
            bool rpta = false;
            string message = string.Empty;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ANO = Id_Ano;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                int Id_PorAprobar = (int)EnumEstadoPlanVigiAnual.Id_PorAprobar;
                int Id_Aprobado = (int)EnumEstadoPlanVigiAnual.Id_Aprobado;

                rpta = true;
                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_aprueba_pv_masiva_ds(o_T_Genm_Plan_Vigi_Anual_DS, Id_PorAprobar, Id_Aprobado);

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
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_res_masivo(Convert.ToInt32(CShrapEncryption.DecryptString(Id_Coordinacion_Tecnica, VariablesWeb.AuthKey)));
                    CCorreo mail = new CCorreo();

                    T_GENM_PLAN_VIGI_ANUAL_DS objEnviarMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_inspector_x_ct(o_T_Genm_Plan_Vigi_Anual_DS);

                    StringBuilder MailBody = new StringBuilder();
                    MailBody.Append("Se aprobo el Plan de Vigilancia<br><br> ");
                    MailBody.Append("- AÑO :" + objEnviarMail.DESCRIPCION_ANO);
                    MailBody.Append("<br>- " + objEnviarMail.XID_COORDINACION_TECNICA);

                    MailBody.Append("<br>");
                    MailBody.Append("<br>");
                    MailBody.Append("Atte. <br>");
                    MailBody.Append("Coordinador Técnico <br>");
                    MailBody.Append(objEnviarMail.DESCRIPCION_ESTADO);

                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - PV", MailBody, "", "", "");


                }

            }
            catch (Exception e)
            {
                rpta = false;
                lista.Add("*", e.Message);
            }
            return Json(new
            {
                rpta = rpta,
                errores = lista
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPlanVigilancia(string Id_Coordinacion_Tecnica)
        {
            try
            {
                List<T_GENM_PLAN_VIGILANCIA_DS> l_T_GENM_PLAN_VIGILANCIA = new List<T_GENM_PLAN_VIGILANCIA_DS>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PLAN_VIGILANCIA_dS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_plan_vigilancia(Id_Coordinacion_Tecnica)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetMes(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_MAE_MES> l_TMAE_MES = new List<T_MAE_MES>();

                
                return Json(new
                {

                    rpta = true,
                    l_TMAE_MES = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_mes_masivo(Id_Plan_Vigilancia, Id_Estado_Planificado, Id_Estado_Programado)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiro(string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_masivo(Id_Plan_Vigilancia, Id_Mes, Id_Estado_Planificado, Id_Estado_Programado)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetHabilitacion(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_habilita_masiva(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Estado_Planificado, Id_Estado_Programado)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetEmpresa(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_empresa_masivo(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Planificado, Id_Estado_Programado);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = l_T_GENM_PERSONA_JURIDICA
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetMesAprobado(string Id_Plan_Vigilancia)
        {
            try
            {
                List<T_MAE_MES> l_TMAE_MES = new List<T_MAE_MES>();


                return Json(new
                {

                    rpta = true,
                    l_TMAE_MES = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_mes_aprobado(Id_Plan_Vigilancia, Id_Estado_Aprobado, Id_Estado_Programado)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetGiroAprobado(string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_GIRO> l_T_GENM_GIRO = new List<T_GENM_GIRO>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_get_giro_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Estado_Aprobado, Id_Estado_Programado)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetHabilitacionAprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro)
        {
            try
            {
                List<T_GENM_HABILITACION> l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_HABILITACION = new T_GENM_HABILITACION_LN().prd_get_habilita_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Estado_Aprobado, Id_Estado_Programado)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetEmpresaAprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, string Id_Habilitacion)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_empresa_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Habilitacion, Id_Estado_Aprobado, Id_Estado_Programado);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = l_T_GENM_PERSONA_JURIDICA
                });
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
        public JsonResult MostrarPVPorAprobar(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {

            string resultado = "";


            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVPorAprobar(Id_Plan_Vigilancia_DS, Id_Estado_Planificado, Id_Estado_Programado, Id_Mes, Id_Persona_Juridica, Id_Giro, Id_Habilitacion).ToString();
            

            return Json(new { resultado = resultado });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveInspPorAprobar(List<T_GENM_PLAN_VIGI_ANUAL_DS> l_inspecciones)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultNoti = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (l_inspecciones != null)
                {
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_genm_plan_vigi = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();



                    foreach (T_GENM_PLAN_VIGI_ANUAL_DS oPlanVigi in l_inspecciones)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS objInspeccion = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        objInspeccion.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(CShrapEncryption.DecryptString(oPlanVigi.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey));
                        objInspeccion.ID_FILTRO = Convert.ToInt32(oPlanVigi.ID_FILTRO);
                        objInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(oPlanVigi.ID_TIPO_INSPECCION);
                        objInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        l_genm_plan_vigi.Add(objInspeccion);
                    }

                    var xEleInspecciones = new XElement("ROW",
                           from emp in l_genm_plan_vigi
                           select new XElement("T_GENM_PLAN_VIGI_ANUAL_DS",
                               new XElement("ID_PLAN_VIGI_ANUAL_DS", emp.ID_PLAN_VIGI_ANUAL_DS),
                               new XElement("ID_FILTRO", emp.ID_FILTRO),
                               new XElement("ID_TIPO_INSPECCION", emp.ID_TIPO_INSPECCION),
                               new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT)
                             ));


                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inserta_aprobacion_masiva(xEleInspecciones);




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
        public JsonResult MostrarPVPorDesaprobar(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Persona_Juridica, string Id_Giro, string Id_Habilitacion)
        {

            string resultado = "";


            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVPorDesaprobar(Id_Plan_Vigilancia_DS, Id_Mes, Id_Persona_Juridica, Id_Giro, Id_Habilitacion).ToString();


            return Json(new { resultado = resultado });
        }

        public JsonResult SaveInspPorDesaprobar(List<T_GENM_PLAN_VIGI_ANUAL_DS> l_inspecciones)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultNoti = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (l_inspecciones != null)
                {
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_genm_plan_vigi = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();



                    foreach (T_GENM_PLAN_VIGI_ANUAL_DS oPlanVigi in l_inspecciones)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS objInspeccion = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        objInspeccion.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(CShrapEncryption.DecryptString(oPlanVigi.XID_PLAN_VIGI_ANUAL_DS, VariablesWeb.AuthKey));
                        objInspeccion.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(oPlanVigi.ID_ACTIVIDAD_PLANIFICADO);
                        objInspeccion.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(oPlanVigi.ID_INSPECCION_CUMPLIDO);
                        objInspeccion.OBSERVACION_REPROGRAMADO = oPlanVigi.OBSERVACION_REPROGRAMADO;
                        objInspeccion.ID_TIPO_INSPECCION = Convert.ToInt32(oPlanVigi.ID_TIPO_INSPECCION);
                        objInspeccion.ID_COORDINACION_TECNICA = Convert.ToInt32(oPlanVigi.ID_COORDINACION_TECNICA);
                        objInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        
                        l_genm_plan_vigi.Add(objInspeccion);
                    }

                    var xEleInspecciones = new XElement("ROW",
                           from emp in l_genm_plan_vigi
                           select new XElement("T_GENM_PLAN_VIGI_ANUAL_DS",
                               new XElement("ID_PLAN_VIGI_ANUAL_DS", emp.ID_PLAN_VIGI_ANUAL_DS),
                               new XElement("ID_ACTIVIDAD_PLANIFICADO", emp.ID_ACTIVIDAD_PLANIFICADO),
                               new XElement("ID_INSPECCION_CUMPLIDO", emp.ID_INSPECCION_CUMPLIDO),
                               new XElement("OBSERVACION_REPROGRAMADO", emp.OBSERVACION_REPROGRAMADO),
                               new XElement("ID_TIPO_INSPECCION", emp.ID_TIPO_INSPECCION),
                               new XElement("ID_COORDINACION_TECNICA", emp.ID_COORDINACION_TECNICA),
                               new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT)
                             ));


                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inserta_desaprueba_masiva(xEleInspecciones);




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
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCiudadAprobado(string Id_Plan_Vigilancia, string Id_Mes)
        {
            try
            {
                List<T_GENM_CIUDAD> l_T_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_CIUDAD = new T_GENM_CIUDAD_LN().prd_get_ciudad_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Estado_Aprobado, Id_Estado_Programado)
                });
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetEmpresaCiudad(string Id_Plan_Vigilancia, string Id_Mes, string Id_Ciudad)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new List<T_GENM_PERSONA_JURIDICA>();

                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_get_emp_ciudad_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Ciudad, Id_Estado_Aprobado, Id_Estado_Programado);

                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = l_T_GENM_PERSONA_JURIDICA
                });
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
        public JsonResult MostrarPVAvsecPorDesaprobar(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica)
        {

            string resultado = "";

            bool flag = true;
            
            resultado = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVAvsecDesaprobar(Id_Plan_Vigilancia_DS, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Estado_Aprobado, Id_Estado_Programado, flag).ToString();


            return Json(new { resultado = resultado });
        }

        public JsonResult SaveInspDesaprobarAvsec(List<T_GENM_PLAN_VIGI_ANUAL_DS> l_inspecciones)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultNoti = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (l_inspecciones != null)
                {
                    List<T_GENM_PLAN_VIGI_ANUAL_DS> l_genm_plan_vigi = new List<T_GENM_PLAN_VIGI_ANUAL_DS>();



                    foreach (T_GENM_PLAN_VIGI_ANUAL_DS oPlanVigi in l_inspecciones)
                    {
                        T_GENM_PLAN_VIGI_ANUAL_DS objInspeccion = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        objInspeccion.ID_PLAN_VIGI_ANUAL_DS = Convert.ToInt32(oPlanVigi.ID_PLAN_VIGI_ANUAL_DS);
                        objInspeccion.ID_ACTIVIDAD_PLANIFICADO = Convert.ToInt32(oPlanVigi.ID_ACTIVIDAD_PLANIFICADO);
                        objInspeccion.ID_INSPECCION_CUMPLIDO = Convert.ToInt32(oPlanVigi.ID_INSPECCION_CUMPLIDO);
                        objInspeccion.OBSERVACION_REPROGRAMADO = oPlanVigi.OBSERVACION_REPROGRAMADO;
                        objInspeccion.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(oPlanVigi.ID_TIPO_ACTIVIDAD_DS);
                        objInspeccion.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.AVSEC;
                        objInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objInspeccion.ID_OFICIO_INSPECCION = Convert.ToInt32(oPlanVigi.ID_OFICIO_INSPECCION);

                        l_genm_plan_vigi.Add(objInspeccion);
                    }

                    var xEleInspecciones = new XElement("ROW",
                           from emp in l_genm_plan_vigi
                           select new XElement("T_GENM_PLAN_VIGI_ANUAL_DS",
                               new XElement("ID_PLAN_VIGI_ANUAL_DS", emp.ID_PLAN_VIGI_ANUAL_DS),
                               new XElement("ID_ACTIVIDAD_PLANIFICADO", emp.ID_ACTIVIDAD_PLANIFICADO),
                               new XElement("ID_INSPECCION_CUMPLIDO", emp.ID_INSPECCION_CUMPLIDO),
                               new XElement("OBSERVACION_REPROGRAMADO", emp.OBSERVACION_REPROGRAMADO),
                               new XElement("ID_USUARIO_ACT", emp.ID_USUARIO_ACT),
                               new XElement("ID_OFICIO_INSPECCION", emp.ID_OFICIO_INSPECCION)
                             ));


                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_desaprueba_masiva_avs(xEleInspecciones);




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
        [HttpGet]
        public ActionResult ExportToExcelInspAvsec(string Id_Plan_Vigilancia_DS, string Id_Mes, string Id_Ciudad, string Id_Persona_Juridica)
        {

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=Reporte_Plan_Vigilancia por Inspecciones.xls");
            Response.Write("<html xmlns:x=\"urn:schemas-microsoft-com:office:excel\">");
            Response.Write("<head>");
            Response.Write("<META http-equiv=\"Content-Type\" content=\"text/html; charset=utf-8\">");
            Response.Write("<!--[if gte mso 9]><xml>");
            Response.Write("<x:ExcelWorkbook>");
            Response.Write("<x:ExcelWorksheets>");
            Response.Write("<x:ExcelWorksheet>");
            Response.Write("<x:Name>Report Data</x:Name>");
            Response.Write("<x:WorksheetOptions>");
            Response.Write("<x:Print>");
            Response.Write("<x:ValidPrinterInfo/>");
            Response.Write("</x:Print>");
            Response.Write("</x:WorksheetOptions>");
            Response.Write("</x:ExcelWorksheet>");
            Response.Write("</x:ExcelWorksheets>");
            Response.Write("</x:ExcelWorkbook>");
            Response.Write("</xml>");
            Response.Write("<![endif]--> ");

            bool flag = false;

            ViewBag.file = new T_GENM_PLAN_VIGILANCIA_DS_LN().rptPVAvsecDesaprobar(Id_Plan_Vigilancia_DS, Id_Mes, Id_Ciudad, Id_Persona_Juridica, Id_Estado_Aprobado, Id_Estado_Programado, flag);

            return View();

        }

    }
}
