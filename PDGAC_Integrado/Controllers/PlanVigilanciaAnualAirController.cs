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
    public class PlanVigilanciaAnualAirController : Controller
    {
        [UserSystem]
        [HttpGet]
        public ActionResult IndexCoordinador()
        {
            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_select_est_plaviganual_ds();

            ViewData["ANIOACTUALPLAN"] = DateTime.Now.Year.ToString(); 

            return View();
        }
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpGet]
        public ActionResult IndexCoordinadorAirOpe()
        {
            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_select_est_plaviganual_ds();

            ViewData["ANIOACTUALPLAN"] = DateTime.Now.Year.ToString(); 

            return View();
        }
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpGet]
        public ActionResult IndexInspector()
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_Plan_Vigi_Anual = new T_GENM_PLAN_VIGI_ANUAL_DS();

            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_select_est_plaviganual_ds();

            ViewData["ANIOACTUALPLAN"] = DateTime.Now.Year.ToString();
            /////
            List<T_GENM_GIRO> l_T_Genm_Giro = new T_GEND_ACTIVIDAD_DS_LN().prd_select_coord_x_giro_habil(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListGiro = l_T_Genm_Giro;
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            
            var mes_pa = DateTime.Now.Month.ToString();
            o_Plan_Vigi_Anual.ID_MES = Convert.ToInt32(mes_pa);

            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            
            o_Plan_Vigi_Anual.T_Genm_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_rpt_inspeccion_lista_dsa(anio, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, 1, 100);
            l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.Where(x => x.DESCRIPCION_ANO == DateTime.Now.Year.ToString()).ToList();
            ViewData["XID_PV"] = l_T_Genm_PlanVigilancia_DS[0].XID_PLAN_VIGILANCIA_DS;

            ViewData["ANIOINICIO"] = (int)EnumInicioListaInspeccion.Anio_Inicio;
            ViewData["MESINICIO"] = (int)EnumInicioListaInspeccion.Mes_Inicio;

            return View(o_Plan_Vigi_Anual);
        }
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpGet]
        public ActionResult IndexInspectorAirOpe()
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_Plan_Vigi_Anual = new T_GENM_PLAN_VIGI_ANUAL_DS();

            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_select_est_plaviganual_ds();

            ViewData["ANIOACTUALPLAN"] = DateTime.Now.Year.ToString();

            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_coord_tecnica_insp_int(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();
            var mes_pa = DateTime.Now.Month.ToString();
            o_Plan_Vigi_Anual.ID_MES = Convert.ToInt32(mes_pa);

            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Plan_Vigi_Anual.T_Genm_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_rpt_inspeccion_lista_dsa(anio, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, 1, 100);
            l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.Where(x => x.DESCRIPCION_ANO == DateTime.Now.Year.ToString()).ToList();
            ViewData["XID_PV"] = l_T_Genm_PlanVigilancia_DS[0].XID_PLAN_VIGILANCIA_DS;

            ViewData["ANIOINICIO"] = (int)EnumInicioListaInspeccion.Anio_Inicio;
            ViewData["MESINICIO"] = (int)EnumInicioListaInspeccion.Mes_Inicio;

            return View(o_Plan_Vigi_Anual);
        }
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpGet]
        public ActionResult Nuevo(string Index = "")
        {
            T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

            o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
            o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = Index;

            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLANVIGILANCIA_DS_LN().prd_select_est_planvigil_ds();

            if (!Index.Trim().Equals(string.Empty))
            {
                o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("Nuevo", o_T_Genm_Plan_Vigilancia_DS);
            }

            return View(o_T_Genm_Plan_Vigilancia_DS);
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConsultaPlanVigilanciaAnual(int page = 0, int pageSize = 10)
        {
            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, page, pageSize).OrderByDescending(x => x.DESCRIPCION_ANO).ToList();
            pageSize = l_T_Genm_PlanVigilancia_DS.Count == 0 ? 0 : l_T_Genm_PlanVigilancia_DS[0].TotalVirtual;

            return Json(new { l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS, pageSize = pageSize });
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult Save(T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS)
        {
            o_T_Genm_Plan_Vigilancia_DS.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Vigilancia_DS.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_PLAN_VIGILANCIA_DS>(o_T_Genm_Plan_Vigilancia_DS);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    o_T_Genm_Plan_Vigilancia_DS.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigilancia_DS.ID_USUARIO_ACT = 0;
                    o_T_Genm_Plan_Vigilancia_DS.XID_DIRECCION_COORDINACION = VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION;
                    o_T_Genm_Plan_Vigilancia_DS.FECHA_LIMITE_MODIFICACION = Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION);

                    if (DataUtil.ObjectToString(o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS).Trim().Equals(string.Empty))
                    {
                        o_T_Genm_Plan_Vigilancia_DS.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Plan_Vigilancia_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_inserta_plan_vigilancia_ds(o_T_Genm_Plan_Vigilancia_DS);

                        if (Convert.ToBoolean(result["flag"]))
                        {
                            List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_mail_insp_x_coordi(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                            o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS = CShrapEncryption.EncryptString(result["Id_Plan_Vigilancia_DS"].ToString(), VariablesWeb.AuthKey);
                            StringBuilder MailBody = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_mensaje_apertura_plan_anual(o_T_Genm_Plan_Vigilancia_DS, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                            CCorreo mail = new CCorreo();
                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - APERTURA PLAN ANUAL", MailBody, "", "", "");
                        }
                    }
                    else
                    {
                        T_GENM_PLAN_VIGILANCIA_DS T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(o_T_Genm_Plan_Vigilancia_DS.XID_PLAN_VIGILANCIA_DS);

                        o_T_Genm_Plan_Vigilancia_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Vigilancia_DS.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_act_plan_vigilancia_ds(o_T_Genm_Plan_Vigilancia_DS);

                        if (Convert.ToBoolean(result["flag"]))
                        {
                            if (Convert.ToDateTime(T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION) != Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION))
                            {
                                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_mail_insp_x_coordi(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                                StringBuilder MailBody = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_mensaje_apertura_plan_anual(o_T_Genm_Plan_Vigilancia_DS, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                                CCorreo mail = new CCorreo();
                                mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - APERTURA PLAN ANUAL (ACTUALIZACIÓN FECHA LÍMITE)", MailBody, "", "", "");
                            }
                        }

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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPersonaJuridica(string Index)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                List<int> l_Giros_Aerodromo = new List<int>();
                l_Giros_Aerodromo.Add((int)EnumGiro.Id_AerodromoAutorizacion);
                l_Giros_Aerodromo.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)));
                    
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos && (l_Giros_Aerodromo.Where(p => p == Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey))).Count() > 0))
                {
                    int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey));
                    int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);

                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_auto(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)), (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion);
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_navega(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)));
                }
                else
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_aero(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)));
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica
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

        /* AGREGADO PARA AIR Y OPE */
        
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPersonaJuridicaAirOpe(string Index, string Anio)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');
                                
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();
                
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_habi_per_j(Id_Coordinacion_Tecnica, ArrayIndex[0], Anio);

                    foreach (var obj in new T_GENM_GIRO_LN().prd_sel_girhab_per_int(Id_Coordinacion_Tecnica, ArrayIndex[0], Anio))
                    {
                        l_T_Genm_Giro.Add(obj);
                    }
                    
                }


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro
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
        
        /* AGREGADO PARA AIR Y OPE */
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPersonaJuridicaInspectorAirOpe(string Index, string Ano)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');
                
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();
                
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_gir_hab_per_insp(ArrayIndex[0], Id_Coordinacion_Tecnica, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano);

                    foreach (var obj in new T_GENM_GIRO_LN().prd_sel_gi_ha_pj_ins_int(ArrayIndex[0], Id_Coordinacion_Tecnica, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano))
                    {
                        l_T_Genm_Giro.Add(obj);
                    }
                }
                


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro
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
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPersonaJuridicaInspector(string Index, string Ano)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');
                // List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_inspec(ArrayIndex[1], VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano, ArrayIndex[2]);
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

                List<int> l_Giros_Aerodromo = new List<int>();
                l_Giros_Aerodromo.Add((int)EnumGiro.Id_AerodromoAutorizacion);
                l_Giros_Aerodromo.Add((int)EnumGiro.Id_AsosiacionAerodeportiva);

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_inspec(ArrayIndex[1], VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano, ArrayIndex[2]);
                }
                else if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos) && (l_Giros_Aerodromo.Where(p => p == Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey))).Count() > 0))
                {
                    int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey));
                    int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);

                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_auto_ins(ArrayIndex[1], VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano, ArrayIndex[2], (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion);
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_nav_insp(ArrayIndex[1], VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano, ArrayIndex[2]);
                }
                else
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_ae_inspec(ArrayIndex[1], VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano, ArrayIndex[2]);
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica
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
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult DetalleCertificacion(string Index)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');
                string NumeroCertificacion = "Número Certificado: " + CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey);
                string FechaCertificacion = "Fecha Certificado: " + Convert.ToDateTime(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)).ToString("dd/MM/yyyy");

                return Json(new
                {
                    rpta = true,
                    NumeroCertificacion = NumeroCertificacion,
                    FechaCertificacion = FechaCertificacion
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
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult DetalleCertificacionAirOpe(string Index)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');
                string NumeroCertificacion = "Número Certificado: " + CShrapEncryption.DecryptString(ArrayIndex[3], VariablesWeb.AuthKey);
                string FechaCertificacion = "Fecha Certificado: " + Convert.ToDateTime(CShrapEncryption.DecryptString(ArrayIndex[4], VariablesWeb.AuthKey)).ToString("dd/MM/yyyy");
                string Inspector_Responsable = "Inspector: " + CShrapEncryption.DecryptString(ArrayIndex[5], VariablesWeb.AuthKey);

                return Json(new
                {
                    rpta = true,
                    NumeroCertificacion = NumeroCertificacion,
                    FechaCertificacion = FechaCertificacion,
                    Inspector_Responsable = Inspector_Responsable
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
        /* AGREGADO PARA AIR Y OPE */
        [UserSystem]
        [HttpGet]
        public ActionResult DetalleCoordinador(string Index = "")
        {
            T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
            List<T_GENM_GIRO> o_T_Genm_Giro = new List<T_GENM_GIRO>();
            if (Index.Equals(string.Empty))
            {
                return RedirectToAction("Index");
            }
            else
            {
                o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);
                o_T_Genm_Giro = new T_GENM_GIRO_LN().prd_select_coord_x_giro_habil(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            }

            ViewBag.ListGiro = o_T_Genm_Giro;
            ViewBag.ListaEmpresa = new List<T_GENM_PERSONA_JURIDICA>();
            ViewBag.ListaEstadoAnual = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_sel_pag_est_plaviganual_ds("", 1, 100);
            ViewBag.EstadoActivo = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_Aprobado).ToString(), VariablesWeb.AuthKey);

            return View(o_T_Genm_Plan_Vigilancia_DS);
        }
        /*AGREGADO PARA AIR Y OPE*/
        
        [UserSystem]
        [HttpGet]
        public ActionResult DetalleCoordinadorAirOpe(string Index = "")
        {
            T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
            List<T_GENM_PERSONA_JURIDICA> o_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
            if (Index.Equals(string.Empty))
            {
                return RedirectToAction("Index");
            }
            else
            {
                o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);
                o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_air_ope_cord_tec_inter(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));                
            }

            ViewBag.ListGiro = new List<T_GENM_GIRO>();
            ViewBag.ListaEmpresa = o_T_Genm_Persona_Juridica;
            ViewBag.ListaEstadoAnual = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_sel_pag_est_plaviganual_ds("", 1, 100);
            ViewBag.EstadoActivo = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_Aprobado).ToString(), VariablesWeb.AuthKey);

            return View(o_T_Genm_Plan_Vigilancia_DS);
        }
        
        /*AGREGADO PARA AIR Y OPE*/
        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspector(string Index = "")
        {
            T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
            List<T_GENM_GIRO> o_T_Genm_Giro = new List<T_GENM_GIRO>();
            if (Index.Equals(string.Empty))
            {
                return RedirectToAction("Index");
            }
            else
            {
                o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);
                o_T_Genm_Giro = new T_GENM_GIRO_LN().prd_select_coord_x_giro_habil(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            }

            ViewBag.ListGiro = o_T_Genm_Giro;
            ViewBag.ListaEmpresa = new List<T_GENM_PERSONA_JURIDICA>();
            ViewBag.ListaEstadoAnual = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_sel_pag_est_plaviganual_ds("", 1, 100);
            ViewBag.EstadoActivo = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

            return View(o_T_Genm_Plan_Vigilancia_DS);
        }
        
        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspectorAirOpe(string Index = "")
        {
            T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
            List<T_GENM_PERSONA_JURIDICA> o_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();

            int In_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            if (Index.Equals(string.Empty))
            {
                return RedirectToAction("Index");
            }
            else
            {
                o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(Index);
                o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_airope_cortec_ins_int(In_Coordinacion_Tecnica, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, o_T_Genm_Plan_Vigilancia_DS.DESCRIPCION_ANO);                
            }

            ViewBag.ListGiro = new List<T_GENM_GIRO>();
            ViewBag.ListaEmpresa = o_T_Genm_Persona_Juridica;
            ViewBag.ListaEstadoAnual = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_sel_pag_est_plaviganual_ds("", 1, 100);
            ViewBag.EstadoActivo = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

            return View(o_T_Genm_Plan_Vigilancia_DS);
        }

        [UserSystem]
        [HttpGet]
        [AjaxOnly]
        public JsonResult CargarProvincia(string Index)
        {
            List<T_GENM_PROVINCIA> l_Provincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(Index);
            return Json(new { l_Provincia = l_Provincia }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [HttpGet]
        [AjaxOnly]
        public JsonResult CargarDistrito(string Index)
        {
            List<T_GENM_DISTRITO> l_Distrito = new T_GENM_DISTRITO_LN().prd_select_distrito(Index);
            return Json(new { l_Distrito = l_Distrito }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [HttpGet]
        public ActionResult RegistroInspeccionCoordinador(string Index = "", string Giro = "")
        {

            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            string[] ArrayIndexGiro = Giro.Split('^');
            if (ArrayIndexGiro.Count() > 0)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];
            }

            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_det_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            ViewBag.ValAerodromo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Aerodromo), VariablesWeb.AuthKey);
            ViewBag.ValHelipuerto = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Helipuerto), VariablesWeb.AuthKey);
            ViewBag.ValUbigeo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Ubigeo), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_Aprobado).ToString(), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS
                                                                                        .Where(model => model.XESTADO_PLAN_VIGI_ANUALDS == o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS)
                                                                                        .First()
                                                                                        .DESCRIPCION;

            if (Request.IsAjaxRequest())
            {
                return PartialView("RegistroInspeccionCoordinador", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        [UserSystem]
        [HttpGet]
        public ActionResult RegistroInspeccionInspector(string Index = "", string Giro = "")
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            string[] ArrayIndexGiro = Giro.Split('^');
            if (ArrayIndexGiro.Count() > 0)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];
            }

            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_det_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            ViewBag.ValAerodromo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Aerodromo), VariablesWeb.AuthKey);
            ViewBag.ValHelipuerto = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Helipuerto), VariablesWeb.AuthKey);
            ViewBag.ValUbigeo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Ubigeo), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS
                                                                                        .Where(model => model.XESTADO_PLAN_VIGI_ANUALDS == o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS)
                                                                                        .First()
                                                                                        .DESCRIPCION;

            if (Request.IsAjaxRequest())
            {
                return PartialView("RegistroInspeccionInspector", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult RegistroInspeccionInspector(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_PLAN_VIGI_ANUAL_DS>(o_T_Genm_Plan_Vigi_Anual_DS);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');

                    List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_valid_per_fec_inspec(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO, o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, ArrayIndexPersonaJuridica[0]);

                    if (l_T_Genm_Persona_Juridica.Count > 0)
                    {
                        T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                        o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS);

                        if (DateTime.Now.Date.CompareTo(Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION).Date) == -1)
                        {
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);

                            string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];


                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                            string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

                            if (DataUtil.ObjectToString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS).Trim().Equals(string.Empty))
                            {
                                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_insert_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                            }
                            else
                            {
                                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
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
                        else
                        {
                            lista.Add("*", "La fecha de modificación para este plan de vigilancia ya expiro");
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", "No esta permitido continuar con el registro!");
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
            }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult RegistroInspeccionCoordinador(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_PLAN_VIGI_ANUAL_DS>(o_T_Genm_Plan_Vigi_Anual_DS);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Aprobado), VariablesWeb.AuthKey);

                    string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                    string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];

                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                    string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];

                    if (DataUtil.ObjectToString(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS).Trim().Equals(string.Empty))
                    {
                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_insert_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                    }
                    else
                    {
                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult RegistroInspeccionCoordinadorCantidad(int Cantidad, T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_PLAN_VIGI_ANUAL_DS>(o_T_Genm_Plan_Vigi_Anual_DS);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Aprobado), VariablesWeb.AuthKey);

                    string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                    string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse(ArrayIndexPersonaJuridica[3]);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse(ArrayIndexPersonaJuridica[4]);

                    string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];

                    int valor = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_get_tipo_susp_pv(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, ArrayIndexPersonaJuridica[0], ArrayIndexGiro[1], ArrayIndexGiro[2], o_T_Genm_Plan_Vigi_Anual_DS.XID_MES);

                    if (valor == 1)
                    {
                        return Json(new
                        {
                            rpta = false,
                            errores = "La empresa se encuentra suspendida para ese mes"
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        int idTipoInspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                        int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                        if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {
                            if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_anual_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                            }
                            else
                            {
                                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                            }
                        }
                        else if (Enum.IsDefined(typeof(Enum_Tipo_Inspeccion_One_CT), idTipoInspeccion))
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_air_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                            }
                        }
                        else if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac1)
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_ope_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                            }
                        }
                        else
                        {
                            result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                        }


                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            return Json(new
                            {
                                rpta = false,
                                errores = result["message"].ToString()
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult RegistroInspeccionInspectorCantidad(int Cantidad, T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_PLAN_VIGI_ANUAL_DS>(o_T_Genm_Plan_Vigi_Anual_DS);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS);

                    if (DateTime.Now.Date.CompareTo(Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION).Date) == -1)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                        o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_PorAprobar), VariablesWeb.AuthKey);

                        string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                        string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse(ArrayIndexPersonaJuridica[3]);
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse(ArrayIndexPersonaJuridica[4]);

                        string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];

                        var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                        List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_valid_per_fec_inspec(XID_INSPECTOR, o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO, o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, ArrayIndexPersonaJuridica[0]);

                        if ( l_T_Genm_Persona_Juridica.Count == 0 )
                        {
                            return Json(new
                            {
                                rpta = false,
                                errores = "Usted no tiene habilitado programacion de Inpecciones para este mes"
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else{

                            int valor = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_get_tipo_susp_pv(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS, ArrayIndexPersonaJuridica[0], ArrayIndexGiro[1], ArrayIndexGiro[2], o_T_Genm_Plan_Vigi_Anual_DS.XID_MES);

                            if (valor == 1)
                            {
                                return Json(new
                                {
                                    rpta = false,
                                    errores = "La empresa se encuentra suspendida para ese mes"
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                int idTipoInspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                                if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2) 
                                {
                                    if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                                    {
                                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_anual_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                                    }
                                    else
                                    {
                                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                                    }
                                }
                                else if (Enum.IsDefined(typeof(Enum_Tipo_Inspeccion_One_CT), idTipoInspeccion))
                                {
                                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                                    {
                                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_air_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                                    }
                                }
                                else if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac1 )
                                {
                                    if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                                    {
                                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_ope_cont_base(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                                    }
                                }
                                else
                                {
                                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                                }


                                if (!Convert.ToBoolean(result["flag"]))
                                {
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = result["message"].ToString()
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                        }

                        
                        
                        
                    }
                    else
                    {
                        return Json(new
                        {
                            rpta = false,
                            errores = "La fecha de modificación para este plan de vigilancia ya expiro"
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
            }, JsonRequestBehavior.AllowGet);
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult FiltroPlanAnualInsp(string Giro, string PersonaJuridica, string Estado, string Plan, bool Id_Check_Inspector = false)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                string[] ArrayIndexGiro = Giro.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Estado;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = Plan;

                rpta = true;
                //Str = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_ds_editable(o_T_Genm_Plan_Vigi_Anual_DS, false);
                Str = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_ds_editable_insp(o_T_Genm_Plan_Vigi_Anual_DS, false, Id_Check_Inspector);

            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult FiltroPlanAnualCoord(string Giro, string PersonaJuridica, string Estado, string Plan)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                string[] ArrayIndexGiro = Giro.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Estado;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = Plan;

                int Id_Estado_PorAprobar = (int)EnumEstadoPlanVigiAnual.Id_PorAprobar;

                rpta = true;
                Str = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_ds_editable(o_T_Genm_Plan_Vigi_Anual_DS, true, Id_Estado_PorAprobar);

            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleMesCoordinador(string Index = "", string Id_Estado = "")
        {
            string[] ArrayIndexGiro = Index.Split('^');
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[5]);
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_fil_plan_vigi_insp_mes_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[0]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[1]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[3]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[5]);
            string id_giro = CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey);

            int Estado_Filtro = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Estado.Trim(), VariablesWeb.AuthKey));

            if (Estado_Filtro == (int)EnumEstadoPlanVigiAnual.Id_Aprobado || Estado_Filtro == (int)EnumEstadoPlanVigiAnual.Id_PorAprobar)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.ID_FILTRO = 1;
            }
            else
            {
                o_T_Genm_Plan_Vigi_Anual_DS.ID_FILTRO = 0;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleMesCoordinador", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult HistorialReprogramaciones(string Index)
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;

            ViewBag.Titulo = "Historial de Reprogramaciones";

            if (Request.IsAjaxRequest())
            {
                return PartialView("HistorialReprogramaciones", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult DetalleMesInspector(string Index = "", string Id_Estado = "")
        {
            string[] ArrayIndexGiro = Index.Split('^');
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[5]);
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_fil_plan_vigi_insp_mes_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[0]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[1]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[3]);
            string id_aerodromo = CShrapEncryption.DecryptString(ArrayIndexGiro[3], VariablesWeb.AuthKey);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[5]);

            int Estado_Filtro = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Estado.Trim(), VariablesWeb.AuthKey));

            if (Estado_Filtro == (int)EnumEstadoPlanVigiAnual.Id_Aprobado || Estado_Filtro == (int)EnumEstadoPlanVigiAnual.Id_PorAprobar)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.ID_FILTRO = 1;
            }
            else
            {
                o_T_Genm_Plan_Vigi_Anual_DS.ID_FILTRO = 0;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("DetalleMesInspector", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaInspecionesMes(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS, int page = 0, int pageSize = 10)
        {
            string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

            string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];

            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_lista_plan_anual_mes_ds(o_T_Genm_Plan_Vigi_Anual_DS, page, pageSize);
            pageSize = l_T_Genm_Plan_Vigi_Anual_DS.Count == 0 ? 0 : l_T_Genm_Plan_Vigi_Anual_DS[0].TotalVirtual;

            return Json(new { l_T_Genm_Plan_Vigi_Anual_DS = l_T_Genm_Plan_Vigi_Anual_DS, pageSize = pageSize });
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaHistorialReprogramaciones(string Index)
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;

            List<T_GENM_PLAN_VIGI_ANUAL_DS> l_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_reprogra_plan_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            return Json(new { l_T_Genm_Plan_Vigi_Anual_DS = l_T_Genm_Plan_Vigi_Anual_DS });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult AprobarInspeccion(string AprobarInspeccion)
        {
            bool rpta = true;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Aprobado), VariablesWeb.AuthKey);
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = AprobarInspeccion;
                o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_estado_plan_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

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
                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Financiera)
                    {
                        l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_financiera(Id_Coordinacion_Tecnica);
                    }
                    else
                    {
                        l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                    }

                    CCorreo mail = new CCorreo();
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_aprobado_navaerea(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - APROBACIÓN DE INSPECCIONES", MailBody, "", "", "");
                    }
                    else
                    {
                        StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_aprobado(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - APROBACIÓN DE INSPECCIONES", MailBody, "", "", "");
                    }
                    
                    
                    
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
        public JsonResult DesaprobarInspeccion(string DesaprobarInspeccion, string Detalle)
        {
            bool rpta = true;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Desaprobado), VariablesWeb.AuthKey);
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = DesaprobarInspeccion;
                o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = Detalle.ToUpper();
                o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_estado_plan_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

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
                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Financiera)
                    {
                        l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_financiera(Id_Coordinacion_Tecnica);
                    }
                    else
                    {
                        l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                    }
                    
                    CCorreo mail = new CCorreo();
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_desaprobado_navaerea(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - DESAPROBACIÓN DE INSPECCIONES", MailBody, "", "", "");
                    }
                    else
                    {
                        StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_desaprobado(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - DESAPROBACIÓN DE INSPECCIONES", MailBody, "", "", "");
                    }                    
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
        [HttpGet]
        public ActionResult VerInspeccion(string Index, string Giro = "")
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            string[] ArrayIndexGiro = Giro.Split('^');
            if (ArrayIndexGiro.Count() > 0)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];
            }

            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_det_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            ViewBag.ValAerodromo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Aerodromo), VariablesWeb.AuthKey);
            ViewBag.ValHelipuerto = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Helipuerto), VariablesWeb.AuthKey);
            ViewBag.ValUbigeo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Ubigeo), VariablesWeb.AuthKey);

            ViewBag.ValAprobado = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Aprobado), VariablesWeb.AuthKey);
            ViewBag.ValPorAprobar = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_PorAprobar), VariablesWeb.AuthKey);

            //o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_Aprobado).ToString(), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Mes.Where(model => model.XMES == o_T_Genm_Plan_Vigi_Anual_DS.XID_MES).First().DESCRIPCION;

            o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_INSPECCION = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Tipo_Inspeccion.Where(model => model.XTIPOINSPECCION == o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION)
                                                                                        .First()
                                                                                        .DESCRIPCION;

            o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS
                                                                                        .Where(model => model.XESTADO_PLAN_VIGI_ANUALDS == o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS)
                                                                                        .First()
                                                                                        .DESCRIPCION;

            if (Request.IsAjaxRequest())
            {
                return PartialView("VerInspeccion", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        [UserSystem]
        [HttpGet]
        public ActionResult ReprogramacionCoordinador(string Index, string Giro = "")
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            string[] ArrayIndexGiro = Giro.Split('^');
            if (ArrayIndexGiro.Count() > 0)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];
            }

            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_det_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            ViewBag.ValAerodromo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Aerodromo), VariablesWeb.AuthKey);
            ViewBag.ValHelipuerto = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Helipuerto), VariablesWeb.AuthKey);
            ViewBag.ValUbigeo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Ubigeo), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_Aprobado).ToString(), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS
                                                                                        .Where(model => model.XESTADO_PLAN_VIGI_ANUALDS == o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS)
                                                                                        .First()
                                                                                        .DESCRIPCION;

            if (Request.IsAjaxRequest())
            {
                return PartialView("ReprogramacionCoordinador", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        [UserSystem]
        [HttpGet]
        public ActionResult ReprogramacionInspector(string Index, string Giro = "")
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            string[] ArrayIndexGiro = Giro.Split('^');
            if (ArrayIndexGiro.Count() > 0)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];
            }

            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_det_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            ViewBag.ValAerodromo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Aerodromo), VariablesWeb.AuthKey);
            ViewBag.ValHelipuerto = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Helipuerto), VariablesWeb.AuthKey);
            ViewBag.ValUbigeo = CShrapEncryption.EncryptString(Convert.ToString((int)EnumInspeccionTipoLugar.Id_Ubigeo), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ESTADO = o_T_Genm_Plan_Vigi_Anual_DS.l_T_Mae_Estado_Plan_Vigi_AnualDS
                                                                                        .Where(model => model.XESTADO_PLAN_VIGI_ANUALDS == o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS)
                                                                                        .First()
                                                                                        .DESCRIPCION;

            if (Request.IsAjaxRequest())
            {
                return PartialView("ReprogramacionInspector", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ReprogramacionInspector(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            bool rpta = true;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {

                string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');

                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_valid_per_fec_inspec(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO, o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, ArrayIndexPersonaJuridica[0]);

                if (l_T_Genm_Persona_Juridica.Count > 0)
                {
                    T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS);

                    if (DateTime.Now.Date.CompareTo(Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION).Date) == -1)
                    {
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_ReProgramado), VariablesWeb.AuthKey);
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                        o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP = "";
                        o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = true;

                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_estado_plan_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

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
                            o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = true;
                            o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = string.Empty;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Aprobado), VariablesWeb.AuthKey);
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP = o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS;

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);

                            string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                            string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];
                            o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

                            result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_insert_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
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
                                rpta = Convert.ToBoolean(result["flag"]);
                                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(result["Id"].ToString(), VariablesWeb.AuthKey);
                                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                                CCorreo mail = new CCorreo();

                                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                                {
                                    StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion_navaerea_inspec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
                                }
                                else
                                {
                                    StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion_inspec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
                                }
                            }
                        }
                    }
                    else
                    {
                        lista.Add("*", "La fecha de modificación para este plan de vigilancia ya expiro");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    lista.Add("*", "No esta permitido continuar con el registro!");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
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
        public JsonResult ReprogramacionCoordinador(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            bool rpta = true;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_ReProgramado), VariablesWeb.AuthKey);
                o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP = "";
                o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = true;

                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_estado_plan_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);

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
                    o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = true;
                    o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = string.Empty;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Aprobado), VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP = o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS;

                    o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);

                    string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                    string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                    string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];
                    o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_Aprobado).ToString(), VariablesWeb.AuthKey);

                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_insert_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS);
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
                        rpta = Convert.ToBoolean(result["flag"]);
                    }
                }
            }
            catch (Exception e)
            {
                rpta = false;
                lista.Add("*", e.Message);
            }
            if (rpta)
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(result["Id"].ToString(), VariablesWeb.AuthKey);

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Financiera)
                {
                    l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_financiera(Id_Coordinacion_Tecnica);
                }
                else
                {
                    l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                }
                

                CCorreo mail = new CCorreo();
                
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion_navaerea(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
                }
                else
                {
                    StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA);
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
                }    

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
        public JsonResult AprobacionMasiva(string Giro, string PersonaJuridica, string Estado, string Id_Plan_Vigilancia)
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

                string[] ArrayIndexGiro = Giro.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Estado;

                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Id_Plan_Vigilancia;

                int Id_PorAprobar = (int)EnumEstadoPlanVigiAnual.Id_PorAprobar;
                int Id_Aprobado = (int)EnumEstadoPlanVigiAnual.Id_Aprobado;

                rpta = true;
                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_aprueba_plan_vigi_anual_ds(o_T_Genm_Plan_Vigi_Anual_DS, Id_PorAprobar, Id_Aprobado);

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
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_res_masi_emp_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)), o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, Id_Plan_Vigilancia);
                    CCorreo mail = new CCorreo();

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_aprovacion_masiva_navaerea(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,                                    
                                    VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                    }
                    else
                    {
                        StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_aprovacion_masiva(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                    VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                    }

                    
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
        public JsonResult DesaprobarMasivoCoordinador(T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS)
        {
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = DateTime.Now;
            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_PLAN_VIGI_ANUAL_DS>(o_T_Genm_Plan_Vigi_Anual_DS);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);

                    string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                    string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                    string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];

                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_plan_anual_des_tot_ds(o_T_Genm_Plan_Vigi_Anual_DS, (int)EnumEstadoPlanVigiAnual.Id_Desaprobado);


                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        return Json(new
                        {
                            rpta = false,
                            errores = result["message"].ToString()
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        T_MAE_TIPO_INSPECCION o_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_get_tipo_inspeccion(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION,VariablesWeb.AuthKey)));

                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_res_masi_emp_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)), o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS);
                        CCorreo mail = new CCorreo();

                        int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                        {
                            StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_desaprovacion_masiva_navaerea(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,                                        
                                        VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO,
                                        o_T_MAE_TIPO_INSPECCION.DESCRIPCION);
                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                        }
                        else
                        {
                            StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_desaprobacion_masivo(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                        VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO,
                                        o_T_MAE_TIPO_INSPECCION.DESCRIPCION);

                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult NotificacionCoordinador(string Giro, string PersonaJuridica)
        {
            bool rpta = false;
            string message = string.Empty;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
                string[] ArrayIndexGiro = Giro.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];

                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

                rpta = true;

                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)), (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                CCorreo mail = new CCorreo();
                
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_notificacion_navaerea(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                    VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "VERIFICAR Y APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                }
                else 
                {
                    StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_giro_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "VERIFICAR Y APROBAR - INSPECCIONES", strBodyMail, "", "", "");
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
                errores = "Se notifico al coordinador"
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
