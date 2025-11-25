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
    public class PlanVigilanciaAnualAvsecController : Controller
    {
        [UserSystem]
        [HttpGet]
        public ActionResult AsociacionEmpresas()
        {
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
            ViewBag.ListaGiro = new T_GENM_GIRO_LN().prd_select_coord_x_giro_habil(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));

            return View();
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConsultaPersonaJuridicaAsociacion(string XCIUDAD, string XGIRO)
        {
            List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Genm_Persona_Juridica = new List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE>();

            if (!XCIUDAD.Trim().Equals(string.Empty) && !XGIRO.Trim().Equals(string.Empty))
            {
                int Id_Ciudad = Convert.ToInt32(CShrapEncryption.DecryptString(XCIUDAD.Trim().Split('^')[1].ToString(), VariablesWeb.AuthKey));
                int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(XGIRO.Trim().Split('^')[1].ToString(), VariablesWeb.AuthKey));
                int Id_Habilitacion = Convert.ToInt32(CShrapEncryption.DecryptString(XGIRO.Trim().Split('^')[2].ToString(), VariablesWeb.AuthKey));
                int ID_COORDINACION_TECNICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_asoci_per_jur_avsec(Id_Ciudad, Id_Giro, Id_Habilitacion);

                foreach (var obj in new T_GENM_GIRO_LN().prd_sel_pj_avsec_inter(ID_COORDINACION_TECNICA, Id_Ciudad, Id_Giro, Id_Habilitacion))
                {
                    l_T_Genm_Persona_Juridica.Add(obj);
                }

                //if (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion || Id_Giro == (int)EnumTipoAutorizacion.Id_Aeroclubes)
                if (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion || Id_Giro == (int)EnumGiro.Id_AsosiacionAerodeportiva)
                {

                    int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);

                    foreach (var obj in new T_GENM_GIRO_LN().prd_sel_asoci_per_jur_avsec_au(Id_Ciudad, Id_Giro, Id_Habilitacion, Id_TipoAutorizacion, (int)EnumAutorizacionEstado.Id_EstadoVigente))
                    {
                        l_T_Genm_Persona_Juridica.Add(obj);
                    }

                }
                if (Id_Giro == (int)EnumGiro.Id_ProveedorServiciosNavegacionAeronautica)
                {
                    foreach (var obj in new T_GENM_GIRO_LN().prd_sel_asoci_per_jur_avsec_na(Id_Ciudad, Id_Giro, Id_Habilitacion))
                    {
                        l_T_Genm_Persona_Juridica.Add(obj);
                    }
                }

            }

            return Json(new { l_T_Genm_PlanVigilancia_DS = l_T_Genm_Persona_Juridica });
        }
        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult SaveDatosGrillaAsosiacion(List<T_GEND_PER_JUR_CIUDA_GIRO_AVSE> l_T_Gend_Per_Jur_Ciuda_Giro_AVSE)
        {
            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> dicRetorno = new Dictionary<string, object>();

            foreach (var obj in l_T_Gend_Per_Jur_Ciuda_Giro_AVSE)
            {
                obj.FEC_REG = Variables.FechaHoy;
                obj.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.FEC_ACT = Variables.FechaHoy;
                obj.XID_CIUDAD = obj.XID_CIUDAD.Trim().Split('^')[1].ToString();

                string str_Giro = obj.XID_GIRO;

                obj.XID_GIRO = str_Giro.Trim().Split('^')[1].ToString();
                obj.XID_HABILITACION = str_Giro.Trim().Split('^')[2].ToString();

                if (CShrapEncryption.DecryptString(obj.XID_PER_JUR_CIUDA_GIRO_AVSE.Trim(), VariablesWeb.AuthKey) == "0")
                {
                    dicRetorno = new T_GEND_PER_JUR_CIUDA_GIRO_AVSE_LN().prd_inserta_asosiacion_avsec(obj);
                }
                else
                {
                    dicRetorno = new T_GEND_PER_JUR_CIUDA_GIRO_AVSE_LN().prd_actualiza_asosiacion_avsec(obj);
                }

                if (!(bool)dicRetorno["flag"])
                {
                    listaError.Add("*", dicRetorno["message"].ToString() + " (Razón Social: " + obj.RAZON_SOCIAL.ToString() + ")");
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                    break;
                }
            }

            return Json(new { rpta = true });
        }

        [UserSystem]
        [HttpGet]
        public ActionResult IndexCoordinador()
        {
            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_select_est_plaviganual_ds();

            ViewData["ANIOACTUALPLAN"] = DateTime.Now.Year.ToString(); 

            return View();
        }
        [UserSystem]
        [HttpGet]
        public ActionResult IndexInspector()
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_Plan_Vigi_Anual = new T_GENM_PLAN_VIGI_ANUAL_DS();

            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");            
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_select_est_plaviganual_ds();

            ViewData["ANIOACTUALPLAN"] = DateTime.Now.Year.ToString();

            ////
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_Plan_Vigi_Anual.ID_MES = Convert.ToInt32(mes_pa);

            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_Plan_Vigi_Anual.T_Genm_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_rpt_inspeccion_lista_dsa(anio, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, 1, 100);
            l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.Where(x => x.DESCRIPCION_ANO == DateTime.Now.Year.ToString()).ToList();
            ViewData["XID_PV"] = l_T_Genm_PlanVigilancia_DS[0].XID_PLAN_VIGILANCIA_DS;
            ViewData["XID_ANIO"] = l_T_Genm_PlanVigilancia_DS[0].XID_ANO;

            ViewData["ANIOINICIO"] = (int)EnumInicioListaInspeccion.Anio_Inicio;
            ViewData["MESINICIO"] = (int)EnumInicioListaInspeccion.Mes_Inicio;

            return View(o_Plan_Vigi_Anual);
        }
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
            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, page, pageSize);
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
        public JsonResult LugarEmpGiro(string XCIUDAD)
        {
            try
            {
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                if (!XCIUDAD.Trim().Equals(string.Empty))
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_emp_giro_por_lugar_avsec(XCIUDAD.Trim().Split('^')[1], VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica.OrderBy(p => p.RAZON_SOCIAL)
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
        public JsonResult LugarEmpGiroInsp(string XCIUDAD, int DESCRIPCION_ANO, int XIDMES)
        {
            try
            {
                var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                if (!XCIUDAD.Trim().Equals(string.Empty))
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_gir_lug_avsec_insp(XCIUDAD.Trim().Split('^')[1], VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_INSPECTOR, DESCRIPCION_ANO, XIDMES);
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica.OrderBy(p => p.RAZON_SOCIAL)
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
        public JsonResult LugarEmpGiroInspPlan(string XCIUDAD, int DESCRIPCION_ANO)
        {
            try
            {
                var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                if (!XCIUDAD.Trim().Equals(string.Empty))
                {
                    l_T_Genm_Persona_Juridica = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_gir_lug_avsec_insp_plan(XCIUDAD.Trim().Split('^')[1], VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, XID_INSPECTOR, DESCRIPCION_ANO);
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Persona_Juridica.OrderBy(p => p.RAZON_SOCIAL)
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
                else if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea) && (l_Giros_Aerodromo.Where(p => p == Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey))).Count() > 0))
                {
                    int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey));
                    int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);

                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_auto(Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey)), Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[2], VariablesWeb.AuthKey)), (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion);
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
                else if ((Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea) && (l_Giros_Aerodromo.Where(p => p == Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey))).Count() > 0))
                {
                    int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(ArrayIndex[1], VariablesWeb.AuthKey));
                    int Id_TipoAutorizacion = (Id_Giro == (int)EnumGiro.Id_AerodromoAutorizacion ? (int)EnumTipoAutorizacion.Id_FuncionamientoAerodromoHelipuerto : (int)EnumTipoAutorizacion.Id_Aeroclubes);

                    l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_sel_per_cer_giro_auto_ins(ArrayIndex[1], VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, Ano, ArrayIndex[2], (int)EnumAutorizacionEstado.Id_EstadoVigente, Id_TipoAutorizacion);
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
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
            ViewBag.ListaEmpresa = new List<T_GENM_PERSONA_JURIDICA>();
            ViewBag.ListaEstadoAnual = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_sel_pag_est_plaviganual_ds("", 1, 100);
            ViewBag.EstadoActivo = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_Aprobado).ToString(), VariablesWeb.AuthKey);

            return View(o_T_Genm_Plan_Vigilancia_DS);
        }
        [UserSystem]
        [HttpGet]
        public ActionResult DetalleInspector(string Index = "")
        {
            var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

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
            //ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
            ViewBag.ListaCiudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_X_insp(XID_INSPECTOR, o_T_Genm_Plan_Vigilancia_DS.XID_ANO);
            ViewBag.ListaEmpresa = new List<T_GENM_PERSONA_JURIDICA>();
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
        public ActionResult RegistroInspeccionCoordinadorAvsec(string pjuridica="",string giro="", string habilitacion="")
        {

            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();
           
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = "";
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = pjuridica;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO =CShrapEncryption.DecryptString(giro,VariablesWeb.AuthKey);            
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = habilitacion;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vig_anu_avse_ds(o_T_Genm_Plan_Vigi_Anual_DS);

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
                return PartialView("RegistroInspeccionCoordinadorAvsec", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);

        }

        [UserSystem]
        [HttpGet]
        public ActionResult RegistroInspeccionInspectorAvsec(string pjuridica = "", string giro = "", string habilitacion = "")
        {

            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = "";
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = pjuridica;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = CShrapEncryption.DecryptString(giro, VariablesWeb.AuthKey);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = habilitacion;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vig_anu_avse_ds(o_T_Genm_Plan_Vigi_Anual_DS);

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
                return PartialView("RegistroInspeccionInspectorAvsec", o_T_Genm_Plan_Vigi_Anual_DS);
            }

            return View(o_T_Genm_Plan_Vigi_Anual_DS);

        }
        

        [UserSystem]
        [HttpGet]
        public ActionResult RegistroInspeccionCoordinador(string Index = "", string Giro = "")
        {

            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            foreach (var item in Giro.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);
                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = String.Join(",", Id_Giros);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = String.Join(",", Id_Habilitacion);
            
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                        
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plaviganu_avse_masivo(o_T_Genm_Plan_Vigi_Anual_DS);
            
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

            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            foreach (var item in Giro.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);
                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = String.Join(",", Id_Giros);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = String.Join(",", Id_Habilitacion);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = Index;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vig_anu_avse_ds(o_T_Genm_Plan_Vigi_Anual_DS);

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

                    /*string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];*/

                    /*string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];*/
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse("0");
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse("0");

                    /*string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];*/

                    int idTipoInspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac)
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


                        o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse("0");
                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse("0");

                        var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_valreg_inspec_avsec_mes(o_T_Genm_Plan_Vigi_Anual_DS, XID_INSPECTOR);

                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            return Json(new
                            {
                                rpta = false,
                                errores = "Usted no tiene habilitado programacion de Inpecciones para este mes"
                            }, JsonRequestBehavior.AllowGet);
                        }

                        else
                        {

                            int idTipoInspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                            int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                            if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac)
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
        public JsonResult FiltroPlanAnualInsp(string Ciudad, string PersonaJuridica, string Estado, string Plan)
        {

            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split(',');
                string XID_GIRO = string.Empty, XID_HABILITACION = string.Empty, XID_PERSONA_JURIDICA = string.Empty;

                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }
                o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = Ciudad.Trim().Split('^')[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Estado;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = Plan;

                int Id_Estado_PorAprobar = (int)EnumEstadoPlanVigiAnual.Id_PorAprobar;

                rpta = true;
                Str = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_edit_a(o_T_Genm_Plan_Vigi_Anual_DS, XID_GIRO.TrimEnd(','), XID_HABILITACION.TrimEnd(','), XID_PERSONA_JURIDICA.TrimEnd(','), false, Id_Estado_PorAprobar, PersonaJuridica);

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
        public ActionResult RegistroInspeccionCoordinadorAnualavsec(string XID_MES, string XINSPECCION, string CANT_INSPECCION, string X_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, string XCIUDAD)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                string[] ArrayTipoInspeccion = XINSPECCION.Split(',');
                string XID_TIPO_INSPECCION = string.Empty, XID_COORDITECGIRO_TIPINSPEC = string.Empty, XID_COORDINACIONTEC_GIRO = string.Empty, XID_PERSONA_JURIDICA = string.Empty;

                foreach (var obj in ArrayTipoInspeccion)
                {
                    XID_TIPO_INSPECCION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_COORDITECGIRO_TIPINSPEC += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_COORDINACIONTEC_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }


                XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(X_PERSONA_JURIDICA, VariablesWeb.AuthKey) + ",";


                //CIUDAD
                string[] Arrayciudad = XCIUDAD.Split(',');
                string XID_CIUDAD = string.Empty, XPAIS = string.Empty;
                foreach (var objeto in Arrayciudad)
                {
                    XPAIS += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_CIUDAD += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                }




                //PLAN DE VIGILANCIA
                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                //HACEMOS EL BUCLE DE INCERCION MASIVA
                string[] ArrayEmpresa = XID_PERSONA_JURIDICA.Split(',');
                string[] ArrayCiudad = XID_CIUDAD.Split(',');

                string[] ArrayEmpresas = XID_PERSONA_JURIDICA.Split(',');

                string[] ArrayTInspeccion = XID_TIPO_INSPECCION.Split(',');
                string[] ArrayCordiInspec = XID_COORDITECGIRO_TIPINSPEC.Split(',');
                string[] ArrayCordiGiro = XID_COORDINACIONTEC_GIRO.Split(',');

                var o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                //foreach (var empresa in ArrayEmpresas)
                //{
                    //if (empresa.Length > 0)
                    //{
                        for (int i = 0; i < ArrayTInspeccion.Count() - 1; i++)
                        {

                            //GENERAMOS EL OBJETO A TRABAJAR

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayEmpresa[0];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.DecryptString(XID_MES, VariablesWeb.AuthKey);
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(EnumEstadoPlanVigiAnual.Id_Aprobado).ToString();

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayCordiInspec[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayTInspeccion[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayCordiGiro[i];

                            //o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayGiro[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(EnumTipoActividad.Id_Programada);
                            //o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION = Convert.ToInt32(ArrayHabilitacion[i]);
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_COORDINACION_TECNICA = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC);
                            o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = Convert.ToInt32(ArrayCiudad[0]).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                            o_T_Genm_Plan_Vigi_Anual_DS.CANT_INSPECCION = Convert.ToInt32(CANT_INSPECCION);

                            result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inserta_InpeccionMasivaAvsecCordi(o_T_Genm_Plan_Vigi_Anual_DS);
                        }
                    //}

                //}
                rpta = Convert.ToBoolean(result["flag"]);
                message = result["message"].ToString();
            }
            catch (Exception e)
            {
                message = e.Message;
            }

            return Json(new { rpta = rpta, message = message, Str = result.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public ActionResult RegistroInspeccionInspectorAnualavsec(string XID_MES, string XINSPECCION, string CANT_INSPECCION, string X_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, string XCIUDAD)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();

            T_GENM_PLAN_VIGI_ANUAL_DS o_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

            o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            try
            {

                if (DateTime.Now.Date.CompareTo(Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION).Date) == -1)
                {

                    string[] ArrayTipoInspeccion = XINSPECCION.Split(',');
                    string XID_TIPO_INSPECCION = string.Empty, XID_COORDITECGIRO_TIPINSPEC = string.Empty, XID_COORDINACIONTEC_GIRO = string.Empty, XID_PERSONA_JURIDICA = string.Empty;

                    foreach (var obj in ArrayTipoInspeccion)
                    {
                        XID_TIPO_INSPECCION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_COORDITECGIRO_TIPINSPEC += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                        XID_COORDINACIONTEC_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                    }


                    XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(X_PERSONA_JURIDICA, VariablesWeb.AuthKey) + ",";


                    //CIUDAD
                    string[] Arrayciudad = XCIUDAD.Split(',');
                    string XID_CIUDAD = string.Empty, XPAIS = string.Empty;
                    foreach (var objeto in Arrayciudad)
                    {
                        XPAIS += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                        XID_CIUDAD += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    }

                    //PLAN DE VIGILANCIA
                    XID_PLAN_VIGILANCIA_DS = CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                    //HACEMOS EL BUCLE DE INCERCION MASIVA
                    string[] ArrayEmpresa = XID_PERSONA_JURIDICA.Split(',');
                    string[] ArrayCiudad = XID_CIUDAD.Split(',');

                    string[] ArrayEmpresas = XID_PERSONA_JURIDICA.Split(',');

                    string[] ArrayTInspeccion = XID_TIPO_INSPECCION.Split(',');
                    string[] ArrayCordiInspec = XID_COORDITECGIRO_TIPINSPEC.Split(',');
                    string[] ArrayCordiGiro = XID_COORDINACIONTEC_GIRO.Split(',');

                    var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                    o_Plan_Vigi_Anual_DS.XID_ANO = o_T_Genm_Plan_Vigilancia_DS.XID_ANO;
                    o_Plan_Vigi_Anual_DS.XID_MES = XID_MES;
                    o_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = X_PERSONA_JURIDICA;
                    o_Plan_Vigi_Anual_DS.XCIUDAD = CShrapEncryption.EncryptString(ArrayCiudad[0],VariablesWeb.AuthKey);


                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_valreg_inspec_avsec_mes(o_Plan_Vigi_Anual_DS, XID_INSPECTOR);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", "No esta habilitado el registro de Inpecciones para este mes");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else 
                    {
                        var o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                        for (int i = 0; i < ArrayTInspeccion.Count() - 1; i++)
                        {

                            //GENERAMOS EL OBJETO A TRABAJAR
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayEmpresa[0];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.DecryptString(XID_MES, VariablesWeb.AuthKey);
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayCordiInspec[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayTInspeccion[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayCordiGiro[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(EnumTipoActividad.Id_Programada);
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_COORDINACION_TECNICA = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC);
                            o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = Convert.ToInt32(ArrayCiudad[0]).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_Plan_Vigi_Anual_DS.CANT_INSPECCION = Convert.ToInt32(CANT_INSPECCION);

                            result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inserta_InpeccionMasivaAvsecCordi(o_T_Genm_Plan_Vigi_Anual_DS);
                        }

                        rpta = Convert.ToBoolean(result["flag"]);
                        message = result["message"].ToString();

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
            catch (Exception e)
            {
                 message = e.Message;
            }

            return Json(new { rpta = rpta, message = message, Str = result.ToString().Trim() }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public ActionResult RegistroInspeccionCoordinadorAnual(string XID_MES, string XINSPECCION, string CANT_INSPECCION, string X_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, string XCIUDAD)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                string[] ArrayTipoInspeccion = XINSPECCION.Split(',');
                string XID_TIPO_INSPECCION = string.Empty,  XID_COORDITECGIRO_TIPINSPEC = string.Empty,  XID_COORDINACIONTEC_GIRO = string.Empty;

                foreach (var obj in ArrayTipoInspeccion)
                {
                    XID_TIPO_INSPECCION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_COORDITECGIRO_TIPINSPEC += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_COORDINACIONTEC_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }

                string[] ArrayIndexPersonaJuridica = X_PERSONA_JURIDICA.Split(',');
                string XID_GIRO = string.Empty, XID_HABILITACION = string.Empty, XID_PERSONA_JURIDICA = string.Empty;

                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }

                //CIUDAD
                string[] Arrayciudad = XCIUDAD.Split(',');
                string XID_CIUDAD = string.Empty, XPAIS = string.Empty;
                foreach (var objeto in Arrayciudad)
                {
                    XPAIS += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_CIUDAD += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                }



                //string XGIROMASIVO = GIROMASIVO.Trim().Equals(string.Empty) == true ? GIROMASIVO : CShrapEncryption.DecryptString(GIROMASIVO.Trim(), VariablesWeb.AuthKey);

                //PLAN DE VIGILANCIA
                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                //HACEMOS EL BUCLE DE INCERCION MASIVA
                string[] ArrayCiudad = XID_CIUDAD.Split(',');

                string[] ArrayEmpresas = XID_PERSONA_JURIDICA.Split(',');

                string[] ArrayTInspeccion = XID_TIPO_INSPECCION.Split(',');
                string[] ArrayCordiInspec = XID_COORDITECGIRO_TIPINSPEC.Split(',');
                string[] ArrayCordiGiro = XID_COORDINACIONTEC_GIRO.Split(',');
                //string[] ArrayGiro = XGIROMASIVO.Trim().Equals(string.Empty) == true ? XID_GIRO.Split(',') : XGIROMASIVO.Split(',');
                
                string[] ArrayGiro = XID_GIRO.Split(',');
                
                string[] ArrayHabilitacion = XID_HABILITACION.Split(',');

                var o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                var j = 0;

                foreach (var empresa in ArrayEmpresas)
                {
                    if (empresa.Length>0)
                    {
                        for (int i = 0; i < ArrayTInspeccion.Count() - 1; i++)
                        {

                            //GENERAMOS EL OBJETO A TRABAJAR

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = empresa;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.DecryptString(XID_MES, VariablesWeb.AuthKey);
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(EnumEstadoPlanVigiAnual.Id_Aprobado).ToString();
                            
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayCordiInspec[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayTInspeccion[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayCordiGiro[i];
                            
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayGiro[j];
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(EnumTipoActividad.Id_Programada);
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION = Convert.ToInt32(ArrayHabilitacion[j]);
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_COORDINACION_TECNICA = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC);
                            o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = Convert.ToInt32(ArrayCiudad[0]).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                            o_T_Genm_Plan_Vigi_Anual_DS.CANT_INSPECCION = Convert.ToInt32(CANT_INSPECCION);

                            result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inserta_InpeccionMasivaAvsec(o_T_Genm_Plan_Vigi_Anual_DS);


                        }
                    }
                    j = j + 1;
                }

                rpta=Convert.ToBoolean(result["flag"]);
                message = result["message"].ToString();

            }
            catch (Exception e)
            { 
               message = e.Message;
            }

            return Json(new { rpta = rpta, message = message, Str = result.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public ActionResult RegistroInspeccionInspectorAnual(string XID_MES, string XINSPECCION, string CANT_INSPECCION, string X_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS, string XCIUDAD)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();

            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                string[] ArrayTipoInspeccion = XINSPECCION.Split(',');
                string XID_TIPO_INSPECCION = string.Empty, XID_COORDITECGIRO_TIPINSPEC = string.Empty, XID_COORDINACIONTEC_GIRO = string.Empty;

                foreach (var obj in ArrayTipoInspeccion)
                {
                    XID_TIPO_INSPECCION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_COORDITECGIRO_TIPINSPEC += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_COORDINACIONTEC_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }

                string[] ArrayIndexPersonaJuridica = X_PERSONA_JURIDICA.Split(',');
                string XID_GIRO = string.Empty, XID_HABILITACION = string.Empty, XID_PERSONA_JURIDICA = string.Empty;

                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }

                //CIUDAD
                string[] Arrayciudad = XCIUDAD.Split(',');
                string XID_CIUDAD = string.Empty, XPAIS = string.Empty;
                foreach (var objeto in Arrayciudad)
                {
                    XPAIS += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_CIUDAD += CShrapEncryption.DecryptString(objeto.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                }




                //PLAN DE VIGILANCIA
                XID_PLAN_VIGILANCIA_DS = CShrapEncryption.DecryptString(XID_PLAN_VIGILANCIA_DS, VariablesWeb.AuthKey);

                //HACEMOS EL BUCLE DE INCERCION MASIVA
                string[] ArrayCiudad = XID_CIUDAD.Split(',');

                string[] ArrayEmpresas = XID_PERSONA_JURIDICA.Split(',');

                string[] ArrayTInspeccion = XID_TIPO_INSPECCION.Split(',');
                string[] ArrayCordiInspec = XID_COORDITECGIRO_TIPINSPEC.Split(',');
                string[] ArrayCordiGiro = XID_COORDINACIONTEC_GIRO.Split(',');

                string[] ArrayGiro = XID_GIRO.Split(',');
                string[] ArrayHabilitacion = XID_HABILITACION.Split(',');

                var o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                var j = 0;

                foreach (var empresa in ArrayEmpresas)
                {
                    if (empresa.Length > 0)
                    {
                        for (int i = 0; i < ArrayTInspeccion.Count() - 1; i++)
                        {

                            //GENERAMOS EL OBJETO A TRABAJAR

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = empresa;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = CShrapEncryption.DecryptString(XID_MES, VariablesWeb.AuthKey);
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Convert.ToInt32(EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString();

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayCordiInspec[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayTInspeccion[i];
                            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayCordiGiro[i];

                            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayGiro[j];
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(EnumTipoActividad.Id_Programada);
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_HABILITACION = Convert.ToInt32(ArrayHabilitacion[j]);
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_COORDINACION_TECNICA = Convert.ToInt32(EnumCoordinacionTecnica.AVSEC);
                            o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = Convert.ToInt32(ArrayCiudad[0]).ToString();
                            o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                            o_T_Genm_Plan_Vigi_Anual_DS.CANT_INSPECCION = Convert.ToInt32(CANT_INSPECCION);

                            result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_inserta_InpeccionMasivaAvsec(o_T_Genm_Plan_Vigi_Anual_DS);


                        }
                    }
                    j = j + 1;
                }

                rpta = Convert.ToBoolean(result["flag"]);
                message = result["message"].ToString();

            }
            catch (Exception e)
            {
                message = e.Message;
            }

            return Json(new { rpta = rpta, message = message, Str = result.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult FiltroPlanAnualCoord(string Ciudad, string PersonaJuridica, string Estado, string Plan)
        {
            bool rpta = false;
            string message = string.Empty;
            StringBuilder Str = new StringBuilder();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split(',');
                string XID_GIRO = string.Empty, XID_HABILITACION = string.Empty, XID_PERSONA_JURIDICA = string.Empty;

                foreach (var obj in ArrayIndexPersonaJuridica)
                {
                    XID_PERSONA_JURIDICA += CShrapEncryption.DecryptString(obj.Trim().Split('^')[0], VariablesWeb.AuthKey) + ",";
                    XID_GIRO += CShrapEncryption.DecryptString(obj.Trim().Split('^')[1], VariablesWeb.AuthKey) + ",";
                    XID_HABILITACION += CShrapEncryption.DecryptString(obj.Trim().Split('^')[2], VariablesWeb.AuthKey) + ",";
                }
                o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = Ciudad.Trim().Split('^')[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Estado;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS = Plan;

                int Id_Estado_PorAprobar = (int)EnumEstadoPlanVigiAnual.Id_PorAprobar;

                rpta = true;
                Str = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_plan_vigi_anual_edit_a(o_T_Genm_Plan_Vigi_Anual_DS, XID_GIRO.TrimEnd(','), XID_HABILITACION.TrimEnd(','), XID_PERSONA_JURIDICA.TrimEnd(','), true, Id_Estado_PorAprobar, PersonaJuridica);

            }
            catch (Exception e)
            {
                message = e.Message;
            }
            return Json(new { rpta = rpta, message = message, Str = Str.ToString().Trim() }, JsonRequestBehavior.AllowGet);
        }
        
        [UserSystem]
        [HttpGet]
        public ActionResult DetalleMesCoordinador(string Index = "")
        {
            string[] ArrayIndexGiro = Index.Split('^');
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_fil_plan_vigi_insp_mes_ds(o_T_Genm_Plan_Vigi_Anual_DS);
            
            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[0]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[1]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[3]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[4]);
            o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[5]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[6]);

            ViewBag.RazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pjuridica(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA).FirstOrDefault().RAZON_SOCIAL.ToUpper().Trim();
            ViewBag.Giro = new T_GENM_GIRO_LN().prd_get_giro(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();
            ViewBag.Habilitacion = new T_GENM_HABILITACION_LN().prd_get_habilitacion(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();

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
        public ActionResult DetalleMesInspector(string Index = "")
        {

            string[] ArrayIndexGiro = Index.Split('^');
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();
            o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_fil_plan_vigi_insp_mes_ds(o_T_Genm_Plan_Vigi_Anual_DS);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_MES = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[0]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[1]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[2]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[3]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[4]);
            o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[5]);
            o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = DataUtil.ObjectToStringTryParse(ArrayIndexGiro[6]);

            ViewBag.RazonSocial = new T_GENM_PERSONA_JURIDICA_LN().prd_get_pjuridica(o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA).FirstOrDefault().RAZON_SOCIAL.ToUpper().Trim();
            ViewBag.Giro = new T_GENM_GIRO_LN().prd_get_giro(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();
            ViewBag.Habilitacion = new T_GENM_HABILITACION_LN().prd_get_habilitacion(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION, VariablesWeb.AuthKey))).DESCRIPCION.ToUpper().Trim();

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
        public JsonResult AprobarInspeccion(string AprobarInspeccion, string Ciudad)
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
                    List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
                    l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
                    l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(CShrapEncryption.DecryptString(Ciudad.Trim().Split('^')[1], VariablesWeb.AuthKey))).ToList();

                    string DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;  

                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                    StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_aprobado_avsec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA, DESC_CIUDAD);
                    CCorreo mail = new CCorreo();
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - APROBACIÓN DE INSPECCIONES", MailBody, "", "", "");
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
        public JsonResult DesaprobarInspeccion(string DesaprobarInspeccion, string Detalle, string Ciudad)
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
                    List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
                    l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
                    l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(CShrapEncryption.DecryptString(Ciudad.Trim().Split('^')[1], VariablesWeb.AuthKey))).ToList();

                    string DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;    

                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                    StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_desaprobado_avsec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA, DESC_CIUDAD);
                    CCorreo mail = new CCorreo();
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "PLAN VIGILANCIA ANUAL - DESAPROBACIÓN DE INSPECCIONES", MailBody, "", "", "");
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

            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = Giro;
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
        public ActionResult ReprogramacionCoordinador(string Index, string pjuridica, string giro, string habilitacion)
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();


            string  value=CShrapEncryption.DecryptString(Index,VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = giro;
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
        public ActionResult ReprogramacionInspector(string Index, string pjuridica, string giro, string habilitacion)
        {

            T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();


            string value = CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey);

            o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = giro;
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
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_ReProgramado), VariablesWeb.AuthKey);
                o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP = "";
                o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = true;


                /*-------------*/
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigilancia_DS_estado = new T_GENM_PLAN_VIGI_ANUAL_DS();

                o_T_Genm_Plan_Vigilancia_DS_estado.XID_ESTADO_PLAN_VIGI_ANUALDS = o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS;
                o_T_Genm_Plan_Vigilancia_DS_estado.XID_PLAN_VIGI_ANUAL_DS = o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS;
                o_T_Genm_Plan_Vigilancia_DS_estado.OBSERVACION_REPROGRAMADO = o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO;
                o_T_Genm_Plan_Vigilancia_DS_estado.FLG_ESTADO = o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO;
                o_T_Genm_Plan_Vigilancia_DS_estado.ID_USUARIO_REG = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_REG;
                o_T_Genm_Plan_Vigilancia_DS_estado.FEC_REG = o_T_Genm_Plan_Vigi_Anual_DS.FEC_REG;
                o_T_Genm_Plan_Vigilancia_DS_estado.ID_USUARIO_ACT = o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT;
                o_T_Genm_Plan_Vigilancia_DS_estado.FEC_ACT = o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT;
                o_T_Genm_Plan_Vigilancia_DS_estado.FLG_REPROGRAMADO = o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO;

                /*-------------*/

                
                    T_GENM_PLAN_VIGILANCIA_DS o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS();
                    o_T_Genm_Plan_Vigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS);

                    if (DateTime.Now.Date.CompareTo(Convert.ToDateTime(o_T_Genm_Plan_Vigilancia_DS.XFECHA_LIMITE_MODIFICACION).Date) == -1)
                    {

                                    string[] ArrayCiudad = o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD.Split('^');

                                    string XPAIS = ArrayCiudad[0];
                                    string XCIUDAD = ArrayCiudad[1];

                                    o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = true;
                                    o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = string.Empty;
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_PorAprobar), VariablesWeb.AuthKey);
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP = o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS;

                                    o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = XCIUDAD;

                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);

                                    string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];
                                    o_T_Genm_Plan_Vigi_Anual_DS.FLG_ESTADO = true;
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

                                    var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_valreg_inspec_avsec_mes(o_T_Genm_Plan_Vigi_Anual_DS, XID_INSPECTOR);

                                    if (!Convert.ToBoolean(result["flag"]))
                                    {
                                        lista.Add("*", "Usted no tiene habilitado la modificacion de la inspeccion para este mes");
                                        return Json(new
                                        {
                                            rpta = false,
                                            errores = lista
                                        }, JsonRequestBehavior.AllowGet);
                                    }
                                    else { 

                                        //Actualizamos el registro anterior

                                        result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_estado_plan_anual_ds(o_T_Genm_Plan_Vigilancia_DS_estado);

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

                                            //Insertamos el nvo registro 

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
            catch (Exception e)
            {
                rpta = false;
                lista.Add("*", e.Message);
            }
            if (rpta)
            {
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(result["Id"].ToString(), VariablesWeb.AuthKey);

                List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
                l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
                l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD.Trim(), VariablesWeb.AuthKey))).ToList();

                string DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;    

                
                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);
                StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion_avsec_inspec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA, DESC_CIUDAD);
                CCorreo mail = new CCorreo();
                mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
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

                    string[] ArrayCiudad=o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD.Split('^');

                    string XPAIS = ArrayCiudad[0];
                    string XCIUDAD = ArrayCiudad[1];

                    o_T_Genm_Plan_Vigi_Anual_DS.FLG_REPROGRAMADO = true;
                    o_T_Genm_Plan_Vigi_Anual_DS.OBSERVACION_REPROGRAMADO = string.Empty;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumEstadoPlanVigiAnual.Id_Aprobado), VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS_REP = o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS;

                    o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD = XCIUDAD;

                    o_T_Genm_Plan_Vigi_Anual_DS.XID_DIRECCION_COORDINACION = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                    o_T_Genm_Plan_Vigi_Anual_DS.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_Plan_Vigi_Anual_DS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_ACTIVIDAD_DS = CShrapEncryption.EncryptString(Convert.ToString((int)EnumTipoActividad.Id_Programada), VariablesWeb.AuthKey);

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
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGI_ANUAL_DS = CShrapEncryption.EncryptString(result["Id"].ToString(), VariablesWeb.AuthKey);

                List<T_GENM_CIUDAD> l_t_genm_ciudad = new List<T_GENM_CIUDAD>();
                l_t_genm_ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds();
                l_t_genm_ciudad = l_t_genm_ciudad.Where(p => p.XID_CIUDAD == Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD.Trim(), VariablesWeb.AuthKey))).ToList();

                string DESC_CIUDAD = l_t_genm_ciudad[0].DESCRIPCION;    
                
                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_resp_emp_ds(o_T_Genm_Plan_Vigi_Anual_DS);

                StringBuilder MailBody = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_reprogramacion_avsec(o_T_Genm_Plan_Vigi_Anual_DS, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO, VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA, DESC_CIUDAD);
                CCorreo mail = new CCorreo();
                mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "RE PROGRAMACÓN - INSPECCIONES", MailBody, "", "", "");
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
        public JsonResult AprobacionMasivaAvsec(string Ciudad, string PersonaJuridica, string Estado)
        {
            bool rpta = false;
            string message = string.Empty;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                List<int> Id_Persona_Juridica = new List<int>();
                List<int> Id_Giros = new List<int>();
                List<int> Id_Habilitacion = new List<int>();

                 

                foreach (var item in PersonaJuridica.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);
                    var itemValue3 = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);
                    Id_Giros.Add(Convert.ToInt32(itemValue));
                    Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue3));
                }
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = String.Join(",", Id_Persona_Juridica);
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = String.Join(",", Id_Giros);
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = String.Join(",", Id_Habilitacion);
                o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD = Convert.ToInt32(CShrapEncryption.DecryptString(Ciudad.Trim().Split('^')[1], VariablesWeb.AuthKey));

                /*
                string[] ArrayIndexGiro = Giro.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];

                string[] ArrayIndexPersonaJuridica = PersonaJuridica.Split('^');
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = ArrayIndexPersonaJuridica[3];
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = ArrayIndexPersonaJuridica[4];
                */
                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_ESTADO_PLAN_VIGI_ANUALDS = Estado;
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse("0");
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse("0");

                int Id_PorAprobar = (int)EnumEstadoPlanVigiAnual.Id_PorAprobar;
                int Id_Aprobado = (int)EnumEstadoPlanVigiAnual.Id_Aprobado;

                rpta = true;
                result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_aprueba_plan_vig_anu_avsec(o_T_Genm_Plan_Vigi_Anual_DS, Id_PorAprobar, Id_Aprobado);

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
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_res_masi_avsec(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)), o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA);
                    CCorreo mail = new CCorreo();

                    StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_aprovacion_masiva_avsec(o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA,
                                    VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);
                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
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

                    o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    /*string[] ArrayIndexGiro = o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexGiro[0];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexGiro[1];
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexGiro[2];*/

                    //string[] ArrayIndexPersonaJuridica = o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA.Split('^');
                    //o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];
                    //o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = ArrayIndexPersonaJuridica[1];
                    //o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = ArrayIndexPersonaJuridica[2];
                    //o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexPersonaJuridica[3];                   
    
                    string[] ArrayIndexTipoInspeccion = o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION.Split('^');
                    o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION = ArrayIndexTipoInspeccion[0];
                    //o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDITECGIRO_TIPINSPEC = ArrayIndexTipoInspeccion[1];
                    //o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACIONTEC_GIRO = ArrayIndexTipoInspeccion[2];

                    result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_act_plan_anu_desa_tot_avse(o_T_Genm_Plan_Vigi_Anual_DS, (int)EnumEstadoPlanVigiAnual.Id_Desaprobado);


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
                        T_MAE_TIPO_INSPECCION o_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_get_tipo_inspeccion(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey)));

                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_res_masi_emp_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)), o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA, o_T_Genm_Plan_Vigi_Anual_DS.XID_PLAN_VIGILANCIA_DS);
                        CCorreo mail = new CCorreo();


                        StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_desaprovacion_masiva_avsec(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XCIUDAD, VariablesWeb.AuthKey)),
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA,
                                        VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO,
                                        o_T_MAE_TIPO_INSPECCION.DESCRIPCION);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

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
        public JsonResult NotificacionCoordinador(string Ciudad, string PersonaJuridica)
        {
            bool rpta = false;
            string message = string.Empty;
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {

                T_GENM_PLAN_VIGI_ANUAL_DS o_T_Genm_Plan_Vigi_Anual_DS = new T_GENM_PLAN_VIGI_ANUAL_DS();

                List<int> Id_Persona_Juridica = new List<int>();
                List<int> Id_Giros = new List<int>();
                List<int> Id_Habilitacion = new List<int>();

                foreach (var item in PersonaJuridica.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                    var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);
                    var itemValue3 = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);
                    Id_Giros.Add(Convert.ToInt32(itemValue));
                    Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue3));
                }
                o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA = String.Join(",", Id_Persona_Juridica);
                o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO = String.Join(",", Id_Giros);
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION = String.Join(",", Id_Habilitacion);
                o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD = Convert.ToInt32(CShrapEncryption.DecryptString(Ciudad.Trim().Split('^')[1], VariablesWeb.AuthKey));

                o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;                
                o_T_Genm_Plan_Vigi_Anual_DS.XID_AERODROMO = DataUtil.ObjectToStringTryParse("0");
                o_T_Genm_Plan_Vigi_Anual_DS.XID_HELIPUERTO = DataUtil.ObjectToStringTryParse("0");


                
                rpta = true;

                List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)), (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);

                CCorreo mail = new CCorreo();
                StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_notificacion_masiva_avsec(o_T_Genm_Plan_Vigi_Anual_DS.ID_CIUDAD,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_COORDINACION_TECNICA,
                                    VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);
                mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "VERIFICAR - INSPECCIONES", strBodyMail, "", "", "");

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

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboTipoInspeccionMasivo(string XGIRO = "")
        {
            List<T_MAE_TIPO_INSPECCION> TipoInspeccion = new List<T_MAE_TIPO_INSPECCION>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            
            if (XGIRO != "")
            {

                TipoInspeccion = new T_MAE_TIPO_INSPECCION_LN().prd_sel_giro_x_tip_inspeccion(Id_Coordinacion_Tecnica, XGIRO);                
            }

            return Json(new { T_MAE_TIPO_INSPECCION = TipoInspeccion }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult LugarMesInsp(string XMES, int DESCRIPCION_ANO)
        {
            try
            {
                var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                List<T_GENM_CIUDAD> l_T_Genm_Ciudad = new List<T_GENM_CIUDAD>();
                if (!XMES.Trim().Equals(string.Empty))
                {
                    l_T_Genm_Ciudad = new T_GENM_CIUDAD_LN().prd_select_pais_ciudad_ds_insp(XMES, DESCRIPCION_ANO, XID_INSPECTOR);
                }

                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Ciudad.OrderBy(p => p.DESCRIPCION)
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

    }
}
