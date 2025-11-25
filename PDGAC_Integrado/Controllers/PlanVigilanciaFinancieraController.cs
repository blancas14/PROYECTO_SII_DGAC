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
    public class PlanVigilanciaFinancieraController : baseController
    {
        //
        // GET: /PlanVigilanciaFinanciera/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult IndexCT()
        {
            ViewBag.ListaAno = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaEstado = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_select_est_plaviganual_ds();

            ViewData["ANIOACTUALPLAN"] = DateTime.Now.Year.ToString(); 

            return View();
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
        [HttpGet]
        public ActionResult DetalleCoordinador(string Index = "")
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPersonaJuridica(string Index, string Anio)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                //if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                //{
                    l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_habi_per_j(Id_Coordinacion_Tecnica, ArrayIndex[0], Anio);
                    
                    foreach (var obj in new T_GENM_GIRO_LN().prd_sel_girhab_per_int(Id_Coordinacion_Tecnica, ArrayIndex[0], Anio))
                    {
                        l_T_Genm_Giro.Add(obj);
                    }
                    
                //}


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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult DetalleCertificacion(string Index)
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
                        int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                        T_MAE_TIPO_INSPECCION o_T_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_get_tipo_inspeccion(Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey)));

                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_financiera(Id_Coordinacion_Tecnica);
                        CCorreo mail = new CCorreo();
                        /*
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
                        {*/
                            StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_desaprobacion_masivo(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                        o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                        VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO,
                                        o_T_MAE_TIPO_INSPECCION.DESCRIPCION);

                            mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                        //}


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
                        /*int idTipoInspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_Plan_Vigi_Anual_DS.XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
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
                        else if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCITM || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionOMA || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionOMAE)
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
                        {*/
                            result = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_reg_plan_anual_cont_ds(o_T_Genm_Plan_Vigi_Anual_DS, Cantidad);
                        //}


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
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mail_insp_financiera(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                    CCorreo mail = new CCorreo();
                    /*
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
                    {*/
                        StringBuilder strBodyMail = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_mensaje_aprovacion_masiva(o_T_Genm_Plan_Vigi_Anual_DS.XID_GIRO,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_HABILITACION,
                                    o_T_Genm_Plan_Vigi_Anual_DS.XID_PERSONA_JURIDICA,
                                    VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);
                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                    //}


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
        public ActionResult IndexMensualCT(string XID_PLAN_VIGILANCIA_DS = "")
        {
            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_cord_tec_inter(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);
        }

        [UserSystem]
        public ActionResult CalendarIndex(List<string> XGIRO, List<string> ID_PERSONA_JURIDICA, int ID_MES = 0, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", string DESCRIPCION_ANO = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            /*
            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {*/
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                List<int> l_Id_Giro = new List<int>();
                List<int> l_Id_Habilitacion = new List<int>();
                foreach (string objg in XGIRO)
                {
                    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                }
                o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray());

                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();
                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            /*}
            else
            {
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();
                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }
            */

            return PartialView(o_Actividad);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridica(string XID_PERSONA_JURIDICA = "")
        {
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));



            if (XID_PERSONA_JURIDICA != "")
            {
                List<int> Id_Persona_Juridica = new List<int>();

                foreach (var item in XID_PERSONA_JURIDICA.Split(','))
                {
                    var itemValue = CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey);

                    Id_Persona_Juridica.Add(Convert.ToInt32(itemValue));
                }

                //if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                //{
                    Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_list_giro_habi_per_j(Id_Coordinacion_Tecnica, Id_Persona_Juridica);

                    foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_list_gir_hab_pj_int(Id_Coordinacion_Tecnica, Id_Persona_Juridica))
                    {
                        Giros.Add(obj);
                    }
                //}
            }

            return Json(new { T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult AddOrdenInspeccion(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.T_MAE_TIPO_LUGAR_DS = o_Actividad.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero).ToList();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            //o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            //o_Actividad.XID_GIRO = XID_GIRO;
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }
        
        [UserSystem]
        public ActionResult getCantidad(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            int total = 0;
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                Id_Giros.Add(Convert.ToInt32(itemValue));
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }
            /*if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {*/
                total = new T_MAE_TIPO_INSPECCION_LN().prd_t_insp_x_pv_cont_air_ope(XID_PLAN_VIGILANCIA_DS, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, String.Join(",", Id_Habilitacion), XID_ANO, ID_MES, XID_AERODROMO, XID_HELIPUERTO, ID_USUARIO);
            /*}
            else
            {
                total = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigi_cont(XID_PLAN_VIGILANCIA_DS, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, String.Join(",", Id_Habilitacion), XID_ANO, ID_MES, XID_AERODROMO, XID_HELIPUERTO);
            }*/

            return Json(new { total = total }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult CalendarActividad(string XID_ACTIVIDAD_DS)
        {
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(XID_ACTIVIDAD_DS);

            Actividad.ID_COORDINACION_TECNICA = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));



            if ((Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMAE || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCITM || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1 || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2) && DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Actividad.XID_INSPECTOR, VariablesWeb.AuthKey)) == 0)
            {
                ViewBag.flgRegistroBase = true;

                List<T_GENM_INSPECTOR> objInspectoresCoordinacion = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                ViewBag.listInspectorResponsable = objInspectoresCoordinacion;

            }
            else
            {
                ViewBag.flgRegistroBase = false;
            }

            return PartialView(Actividad);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividades(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();
            List<int> Id_Tipo_Inspeccion_Base = new List<int>();
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionBase);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMA);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMAE);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCITM);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac1);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac2);

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            List<T_GEND_ACTIVIDAD_DS> Actividades = new List<T_GEND_ACTIVIDAD_DS>();

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {
                //Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_base_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, String.Join(",", Id_Habilitacion), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, (int)EnumTipoInspeccion.IdInspeccionBase, XID_AERODROMO, XID_HELIPUERTO);
                Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_base_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, String.Join(",", Id_Habilitacion), VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, String.Join(",", Id_Tipo_Inspeccion_Base), XID_AERODROMO, XID_HELIPUERTO);
            }
            else
            {
                Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, 0, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);
            }

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult AddOtroServicio(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_MAE_TIPO_ACTIVIDAD_DS = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_otro_servicio_x_coord(XID_COORDINACION_TECNICA);
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey)));
            o_Actividad.ID_PERSONA_JURIDICA = 1;
            o_Actividad.XID_GIRO = XID_GIRO.Split(',')[0];

            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult AddInspeccionesPlanVigiProgramadas(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;


            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult AddInspeccionesInspectorProgramadas(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;


            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult AddVacacion(string XID_GIRO, string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;

            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.ID_TIPO_ACTIVIDAD_DS = 903;
            o_Actividad.XID_GIRO = XID_GIRO.Split(',')[0];
            o_Actividad.ID_PERSONA_JURIDICA = 1;
            o_Actividad.T_GENM_INSPECTORES = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey)));
            //o_Actividad.FECHA_INICIO = new DateTime(Convert.ToInt32(DESC_ANO), ID_MES, 1);
            //o_Actividad.FECHA_FIN = o_Actividad.FECHA_INICIO.Value.AddMonths(1).AddDays(-1);

            return PartialView(o_Actividad);
        }

        
        [UserSystem]
        public ActionResult ComboInspPlanVigiProgramada(string XID_GIRO = "", string ID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_ANO = "", int ID_MES = 0, int ID_TIPO_INSPECCION = 0)
        {
            List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;

            int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));

            int IdPersonaJuridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            int IdAerodromo = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey));
            int IdHelipuerto = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(ID_PERSONA_JURIDICA.Split('^')[2], VariablesWeb.AuthKey));

            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            //List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_planificar(XID_PLAN_VIGILANCIA_DS, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, IdAerodromo, IdHelipuerto);
            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_insp_x_planif_air_ope(XID_PLAN_VIGILANCIA_DS, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, IdAerodromo, IdHelipuerto, ID_USUARIO);
            
            //if (ID_TIPO_INSPECCION == (int)EnumOtroTipoInspeccion.IdInspeccionInternacional)
            //{
                Inspectores = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey)));
            //}
            //else
            //{
                //Inspectores = new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(IdPersonaJuridica, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, ID_GIRO, ID_HABILITACION);
            //}



            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores, IdAerodromo = IdAerodromo, IdHelipuerto = IdHelipuerto }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboPersonaJuridicaXGiro(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XID_HABILITACIONES = "")
        {
            List<T_GENM_GIRO> Giros = new List<T_GENM_GIRO>();
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


            if (XID_PERSONA_JURIDICA != "")
            {
                int ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));

                //if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                //{
                    Giros = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giro_habi_x_perj(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACIONES);

                    foreach (var obj in new T_GEND_ACTIVIDAD_DS_LN().prd_sel_giro_hab_pj_int(Id_Coordinacion_Tecnica, ID_PERSONA_JURIDICA, XID_GIRO, XID_HABILITACIONES))
                    {
                        Giros.Add(obj);
                    }

                //}

            }

            return Json(new { T_GENM_GIRO = Giros }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [AjaxOnly]
        [HttpGet]
        public ActionResult ComboInspeccionBase(int ID_TIPO_INSPECCION = 0, int INSPECTOR = 0, string INSPECTORPRINCIPAL = "")
        {
            int ID_INSPECCION_BASE = (int)EnumTipoInspeccion.IdInspeccionBase;
            int ID_INSPECCION_BASE_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
            int ID_INSPECCION_BASE_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
            int ID_INSPECCION_BAS_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
            int ID_INSPECCION_BASE_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
            int ID_INSPECCION_BASE_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
            int ID_INSPECCION_BASE_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;


            bool flg_result = false;
            string labelCombo = string.Empty;

            List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

            if (INSPECTORPRINCIPAL == "")
            {
                if (ID_INSPECCION_BASE == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CIAC == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_OMA == ID_TIPO_INSPECCION || ID_INSPECCION_BAS_OMAE == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CITM == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CIAC1 == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CIAC2 == ID_TIPO_INSPECCION)
                {
                    flg_result = true;
                    Inspectores = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                    Inspectores = Inspectores.Where(p => p.ID_INSPECTOR != INSPECTOR).ToList();
                    labelCombo = "";
                }
            }
            else
            {
                if (ID_INSPECCION_BASE == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CIAC == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_OMA == ID_TIPO_INSPECCION || ID_INSPECCION_BAS_OMAE == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CITM == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CIAC1 == ID_TIPO_INSPECCION || ID_INSPECCION_BASE_CIAC2 == ID_TIPO_INSPECCION)
                {
                    flg_result = true;
                    Inspectores = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                    Inspectores = Inspectores.Where(p => p.ID_INSPECTOR != INSPECTOR).ToList();
                    Inspectores = Inspectores.Where(p => p.ID_INSPECTOR != Convert.ToInt32(INSPECTORPRINCIPAL)).ToList();
                    labelCombo = "Otros Inspectores";
                }
            }

            return Json(new
            {
                flg_result = flg_result,
                labelCombo = labelCombo,
                T_GENM_INSPECTORES = Inspectores

            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboProvincia(string XDEPARTAMENTO = "")
        {
            List<T_GENM_PROVINCIA> Provincias = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

            return Json(new { T_GENM_PROVINCIA = Provincias }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ComboDistrito(string XPROVINCIA = "")
        {
            List<T_GENM_DISTRITO> Distritos = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

            return Json(new { T_GENM_DISTRITO = Distritos }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ValidarOrdenInspeccion(o_Actividad);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));

                        if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {


                            if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMAE || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCITM)
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_air_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1)
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_ope_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_orden_inspeccion(o_Actividad);
                        }
                    }
                    else
                    {
                        // update orden inspeccion 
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

        public void ValidarOrdenInspeccion(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ModelState.Clear();

            if (DataUtil.ObjectToString(o_Actividad.XID_PERSONA_JURIDICA_AERO).ToString().Trim().Equals(string.Empty))
            {
                ModelState.AddModelError("XID_PERSONA_JURIDICA_AERO", "La persona juridica debe ser seleccionada");
            }
            if (o_Actividad.ID_TIPO_INSPECCION.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_INSPECCION", "El campo Tipo Inspección es obligatorio.");
            }
            if (o_Actividad.ID_TIPO_LUGAR_DS.ToString() == Variables.ValorFalso)
            {
                ModelState.AddModelError("ID_TIPO_LUGAR_DS", "El campo Tipo Lugar es obligatorio.");
            }
            else
            {
                if (o_Actividad.ID_TIPO_LUGAR_DS == 883)
                {
                    if (o_Actividad.ID_AERODROMO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_AERODROMO", "El campo Aerodromo es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_AERODROMO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 901)
                {
                    if (o_Actividad.ID_HELIPUERTO.ToString() == Variables.ValorFalso)
                    {
                        ModelState.AddModelError("ID_HELIPUERTO", "El campo Helipuerto es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = o_Actividad.ID_HELIPUERTO;
                        o_Actividad.XDISTRITO = "";
                    }
                }

                if (o_Actividad.ID_TIPO_LUGAR_DS == 902)
                {
                    if (String.IsNullOrEmpty(o_Actividad.XDISTRITO))
                    {
                        ModelState.AddModelError("XDISTRITO", "El campo Distrito es obligatorio.");
                    }
                    else
                    {
                        o_Actividad.ID_LUGAR = 0;
                        o_Actividad.XDISTRITO = o_Actividad.XDISTRITO;
                    }
                }
            }
        }
        
        [UserSystem]
        public ActionResult SaveActividad(string XID_ACTIVIDAD_DS, int ID_ESTADO_ACTIVIDAD_DS, string MOTIVO = "", string XFECHA_INICIO = "", string XFECHA_FIN = "", int INSPECTOR = 0, string COLABORADOR = "0")
        {
            int Coordinacion_Tecnica_Id = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
            o_Actividad.ID_ESTADO_ACTIVIDAD_DS = ID_ESTADO_ACTIVIDAD_DS;

            o_Actividad.ID_COORDINACION_TECNICA = Coordinacion_Tecnica_Id;

            o_Actividad.ID_CARGO = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO.Trim(), VariablesWeb.AuthKey));
            o_Actividad.MOTIVO = MOTIVO;
            o_Actividad.XFECHA_INICIO = XFECHA_INICIO;
            o_Actividad.XFECHA_FIN = XFECHA_FIN;
            o_Actividad.FEC_ACT = Variables.FechaHoy;
            o_Actividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            T_GEND_ACTIVIDAD_DS Actividad_TIPO_INSPECCION = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(XID_ACTIVIDAD_DS);
            var Tipo_Inspecciones = Actividad_TIPO_INSPECCION.ID_TIPO_INSPECCION;

            o_Actividad.ID_TIPO_INSPECCION = Tipo_Inspecciones;

            int ID_INSPECCION_BASE = (int)EnumTipoInspeccion.IdInspeccionBase;
            int ID_INSPECCION_BASE_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
            int ID_INSPECCION_BASE_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
            int ID_INSPECCION_BAS_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
            int ID_INSPECCION_BASE_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
            int ID_INSPECCION_BASE_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
            int ID_INSPECCION_BASE_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;


            if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.AVSEC)
            {
                o_Actividad.ID_INSPECTOR = INSPECTOR;
                o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
            }
            else if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.Operaciones)
            {
                if (ID_INSPECCION_BASE == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CIAC == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_OMA == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BAS_OMAE == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CITM == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CIAC1 == Convert.ToInt32(Tipo_Inspecciones) || ID_INSPECCION_BASE_CIAC2 == Convert.ToInt32(Tipo_Inspecciones))
                {
                    o_Actividad.ID_INSPECTOR = INSPECTOR;
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }
                else
                {
                    o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }
            }
            else if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.NavegacionAerea)
            {
                if (o_Actividad.ID_CARGO == (int)EnumCargoTrabajador.Id_Inspector)
                {
                    o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }
                else
                {
                    o_Actividad.ID_INSPECTOR = INSPECTOR;
                    o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
                }
            }
            else
            {
                o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                o_Actividad.XID_INSPECTOR_COLABORADOR = COLABORADOR;
            }

            var valido = ValidarCalendarActividad(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.AVSEC || Coordinacion_Tecnica_Id == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_save_actividad_avsec_ds(o_Actividad);
                    }
                    else
                    {
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_save_actividad_ds(o_Actividad);
                    }

                    try
                    {
                        #region Envio de Correo Electronico

                        if (Convert.ToBoolean(result["flag"]))
                        {
                            if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)//Aprobado
                            {
                                #region Acciones Aprobadas
                                int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                                CCorreo mail = new CCorreo();

                                if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_avsec_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_avsec_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }



                                #endregion
                            }
                            else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)//Reprogramado
                            {
                                string ACTIVIDAD_NEW = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_actividad_reprog(o_Actividad.ID_ACTIVIDAD_DS);

                                XID_ACTIVIDAD_DS = ACTIVIDAD_NEW;

                                #region Acciones Reprogramadas
                                int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                                CCorreo mail = new CCorreo();

                                if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Financiera)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else
                                {
                                    //AVSEC
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_avsec_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_reprogramar_avsec_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "REPROGRAMAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }


                                #endregion
                            }
                            else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4)//Desaprobado
                            {
                                #region Acciones Desaprobadas
                                int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                                int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                                CCorreo mail = new CCorreo();

                                if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }
                                else
                                {
                                    if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_avsec_ct_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                    }
                                    else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                    {
                                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                        StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_desaprobar_avsec_insp_ds(XID_ACTIVIDAD_DS,
                                                                                                VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                        mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "DESAPROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                    }
                                }


                                #endregion
                            }
                        }
                        else
                        {
                            lista.Add("*", result["message"]);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        #endregion
                    }
                    catch (Exception e)
                    {
                        lista.Add("*", "No se pudieron enviar los correos");
                        return Json(new
                        {
                            rpta = valido,
                            errores = lista,
                            url = Url.Action("Index")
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

        public bool ValidarCalendarActividad(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ModelState.Clear();

            int cargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));

            if (o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.AVSEC)
            {
                if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                {

                }
                else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                {
                    ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                }
                else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                {
                    if (o_Actividad.ID_INSPECTOR == 0)
                    {
                        ModelState.AddModelError("ID_INSPECTOR", "El campo Inspector es obligatorio.");
                    }
                    if (o_Actividad.XFECHA_INICIO == "")
                    {
                        ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                    }

                    if (o_Actividad.XFECHA_FIN == "")
                    {
                        ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                    }
                }

                return ModelState.IsValid;
            }
            else if (o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.NavegacionAerea)
            {
                if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                {

                }
                else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                {
                    ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                }
                else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                {


                    if (cargo == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico)
                    {
                        if (o_Actividad.ID_INSPECTOR == 0)
                        {
                            ModelState.AddModelError("ID_INSPECTOR", "El campo Inspector es obligatorio.");
                        }
                    }

                    if (o_Actividad.XFECHA_INICIO == "")
                    {
                        ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                    }

                    if (o_Actividad.XFECHA_FIN == "")
                    {
                        ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                    }
                }

                return ModelState.IsValid;
            }
            else if (o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Aeronavegavilidad || o_Actividad.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Operaciones)
            {
                int ID_INSPECCION_BASE = (int)EnumTipoInspeccion.IdInspeccionBase;
                int ID_INSPECCION_BASE_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
                int ID_INSPECCION_BASE_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
                int ID_INSPECCION_BAS_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
                int ID_INSPECCION_BASE_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
                int ID_INSPECCION_BASE_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
                int ID_INSPECCION_BASE_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;

                if (ID_INSPECCION_BASE == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CIAC == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_OMA == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BAS_OMAE == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CITM == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CIAC1 == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION) || ID_INSPECCION_BASE_CIAC2 == Convert.ToInt32(o_Actividad.ID_TIPO_INSPECCION))
                {
                    if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                    {

                    }
                    else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                    {
                        ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                    }
                    else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                    {
                        if (cargo == (int)EnumCargoTrabajador.Id_Coordinador_Tecnico)
                        {
                            if (o_Actividad.ID_INSPECTOR == 0)
                            {
                                ModelState.AddModelError("ID_INSPECTOR", "El campo Inspector es obligatorio.");
                            }
                        }

                        if (o_Actividad.XFECHA_INICIO == "")
                        {
                            ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                        }

                        if (o_Actividad.XFECHA_FIN == "")
                        {
                            ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                        }
                    }

                    return ModelState.IsValid;
                }
                else
                {
                    if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                    {

                    }
                    else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                    {
                        ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                    }
                    else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                    {
                        if (o_Actividad.XFECHA_INICIO == "")
                        {
                            ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                        }

                        if (o_Actividad.XFECHA_FIN == "")
                        {
                            ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                        }
                    }

                    return ModelState.IsValid;
                }



            }
            else
            {
                if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)
                {

                }
                else if ((o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 4 || o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3) && o_Actividad.MOTIVO.Trim() == "")
                {
                    ModelState.AddModelError("MOTIVO", "El campo Motivo es obligatorio.");
                }
                else if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 3)
                {
                    if (o_Actividad.XFECHA_INICIO == "")
                    {
                        ModelState.AddModelError("XFECHA_INICIO", "El campo Fecha Inicio es obligatorio.");
                    }

                    if (o_Actividad.XFECHA_FIN == "")
                    {
                        ModelState.AddModelError("XFECHA_FIN", "El campo Fecha Fin es obligatorio.");
                    }
                }

                return ModelState.IsValid;
            }


        }

        [UserSystem]
        public ActionResult SaveAprobarActividad(string XID_ACTIVIDAD_DS, int ID_ESTADO_ACTIVIDAD_DS)
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();
            o_Actividad.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
            o_Actividad.ID_ESTADO_ACTIVIDAD_DS = ID_ESTADO_ACTIVIDAD_DS;
            o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_Actividad.FEC_ACT = Variables.FechaHoy;
            o_Actividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                result = new T_GEND_ACTIVIDAD_DS_LN().prd_aprobar_reprogramacion(o_Actividad);
                try
                {
                    #region Envio de Correo Electronico

                    if (Convert.ToBoolean(result["flag"]))
                    {
                        if (o_Actividad.ID_ESTADO_ACTIVIDAD_DS == 2)//Aprobado
                        {
                            #region Acciones Aprobadas
                            int IdCargo = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey));
                            int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                            CCorreo mail = new CCorreo();

                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                if ((int)EnumCargoTrabajador.Id_Coordinador_Tecnico == IdCargo)
                                {
                                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Inspector);
                                    StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_ct_ds(XID_ACTIVIDAD_DS,
                                                                                            VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");

                                }
                                else if ((int)EnumCargoTrabajador.Id_Inspector == IdCargo)
                                {
                                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_sel_ct_coordi_tecni_ds(IdCoordinacionTecnica, (int)EnumCargoTrabajador.Id_Coordinador_Tecnico);
                                    StringBuilder strBodyMail = new T_GEND_ACTIVIDAD_DS_LN().prd_correo_aprobar_insp_ds(XID_ACTIVIDAD_DS,
                                                                                            VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO);

                                    mail.EnviarCorreoDS(mail.CorreoSerializado(l_T_Genm_Usuario), "APROBAR - INSPECCIONES", strBodyMail, "", "", "");
                                }
                            }
                            #endregion
                        }
                    }
                    else
                    {
                        lista.Add("*", result["message"]);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    #endregion
                }
                catch (Exception e)
                {
                    lista.Add("*", "No se pudieron enviar los correos");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista,
                        url = Url.Action("Index")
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

        [UserSystem]
        public ActionResult GetInspeccionesPlanVigiProgramadasAirOpe(string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0)
        {
            var XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            var ID_GIRO = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));
            int ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
            int ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
            int ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            //List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigilancia(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_insp_x_pv_air_ope(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, ID_USUARIO);
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_list_insp_resp_air_ope(ID_PERSONA_JURIDICA, XID_ANO, ID_MES, XID_COORDINACION_TECNICA, ID_GIRO, ID_HABILITACION);

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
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
        [HttpGet]
        public ActionResult IndexInspector()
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

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPersonaJuridicaInspector(string Index, string Ano)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                //if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                //{                    
                l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_habi_per_j(Id_Coordinacion_Tecnica, ArrayIndex[0], Ano);

                foreach (var obj in new T_GENM_GIRO_LN().prd_sel_girhab_per_int(Id_Coordinacion_Tecnica, ArrayIndex[0], Ano))
                    {
                        l_T_Genm_Giro.Add(obj);
                    }
                //}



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
                        /*
                        var XID_INSPECTOR = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

                        List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_valid_per_fec_inspec(XID_INSPECTOR, o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO, o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, ArrayIndexPersonaJuridica[0]);

                        if (l_T_Genm_Persona_Juridica.Count == 0)
                        {
                            return Json(new
                            {
                                rpta = false,
                                errores = "Usted no tiene habilitado programacion de Inpecciones para este mes"
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {
                        */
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
                                else if (idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionCITM || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionOMA || idTipoInspeccion == (int)EnumTipoInspeccion.IdInspeccionOMAE)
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
                        //}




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
        [HttpGet]
        public ActionResult DetalleInspector(string Index = "")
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
                o_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_air_ope_cord_tec_inter(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
            }

            ViewBag.ListGiro = new List<T_GENM_GIRO>();
            ViewBag.ListaEmpresa = o_T_Genm_Persona_Juridica;
            ViewBag.ListaEstadoAnual = new T_MAE_ESTADO_PLAN_VIGI_ANUALDS_LN().prd_sel_pag_est_plaviganual_ds("", 1, 100);
            ViewBag.EstadoActivo = CShrapEncryption.EncryptString(((int)EnumEstadoPlanVigiAnual.Id_PorAprobar).ToString(), VariablesWeb.AuthKey);

            return View(o_T_Genm_Plan_Vigilancia_DS);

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

                    /*List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_valid_per_fec_inspec(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO, o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, ArrayIndexPersonaJuridica[0]);

                    if (l_T_Genm_Persona_Juridica.Count > 0)
                    {*/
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
                    /*}
                    else
                    {
                        lista.Add("*", "No esta permitido continuar con el registro!");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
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
                /*
                List<T_GENM_PERSONA_JURIDICA> l_T_Genm_Persona_Juridica = new T_GENM_GIRO_LN().prd_valid_per_fec_inspec(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, o_T_Genm_Plan_Vigi_Anual_DS.DESCRIPCION_ANO, o_T_Genm_Plan_Vigi_Anual_DS.XID_MES, ArrayIndexPersonaJuridica[0]);

                if (l_T_Genm_Persona_Juridica.Count > 0)
                {*/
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
                /*}
                else
                {
                    lista.Add("*", "No esta permitido continuar con el registro!");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }*/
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
        [AjaxOnly]
        public ActionResult GetActividadesInstor(string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_ANO = "", int ID_MES = 0, string XID_AERODROMO = "", string XID_HELIPUERTO = "")
        {
            int ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<int> Id_Giros = new List<int>();
            List<int> Id_Habilitacion = new List<int>();

            List<int> Id_Tipo_Inspeccion_Base = new List<int>();
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionBase);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMA);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionOMAE);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCITM);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac1);
            Id_Tipo_Inspeccion_Base.Add((int)EnumTipoInspeccion.IdInspeccionCiac2);

            foreach (var item in XID_GIRO.Split(','))
            {
                var itemValue = CShrapEncryption.DecryptString(item.Split('^')[1], VariablesWeb.AuthKey);
                var itemValue2 = CShrapEncryption.DecryptString(item.Split('^')[2], VariablesWeb.AuthKey);

                Id_Giros.Add(Convert.ToInt32(itemValue));
                Id_Habilitacion.Add(Convert.ToInt32(itemValue2));
            }
            
            /*if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            {*/
                List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_actividad_base_pv_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO, String.Join(",", Id_Tipo_Inspeccion_Base));
                Actividades = Actividades.Where(p => p.FLG_REPROGRAMADO != 1).ToList();

                return Json(Actividades, JsonRequestBehavior.AllowGet);
            /*}
            else
            {
                List<T_GEND_ACTIVIDAD_DS> Actividades = new T_GEND_ACTIVIDAD_DS_LN().prd_select_actividad_ds(XID_DIRECCION_COORDINACION, ID_MES, XID_ANO, String.Join(",", Id_Giros), XID_PERSONA_JURIDICA, XID_PLAN_VIGILANCIA_DS, ID_INSPECTOR, 0, String.Join(",", Id_Habilitacion), XID_AERODROMO, XID_HELIPUERTO);
                Actividades = Actividades.Where(p => p.FLG_REPROGRAMADO != 1).ToList();

                return Json(Actividades, JsonRequestBehavior.AllowGet);
            }*/

        }

        [UserSystem]
        public ActionResult CalendarActividadInstor(string XID_ACTIVIDAD_DS = "")
        {
            T_GEND_ACTIVIDAD_DS Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_get_actividad_ds(XID_ACTIVIDAD_DS);

            ViewBag.flgRegistroBase = false;
            ViewBag.flgReeprogramarBase = true;
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            Actividad.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;

            if (Actividad.ID_ESTADO_ACTIVIDAD_DS == (int)EnumEstadoActividadVigilancia.Id_ReProgramado)
            {
                ViewBag.flgReeprogramarBase = false;
            }

            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
            {
                if (Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMAE || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCITM || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1 || Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                {
                    if (DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Actividad.XID_INSPECTOR, VariablesWeb.AuthKey)) == 0)
                    {
                        ViewBag.flgRegistroBase = true;

                        List<T_GENM_INSPECTOR> objInspectoresCoordinacion = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey)));
                        objInspectoresCoordinacion = objInspectoresCoordinacion.Where(p => p.ID_INSPECTOR != Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR)).ToList();
                        ViewBag.listInspectorResponsable = objInspectoresCoordinacion;
                    }
                    else if (DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR) != Actividad.ID_INSPECTOR_RESPONSABLE)
                    {
                        ViewBag.flgReeprogramarBase = false;
                    }
                }
            }

            return PartialView(Actividad);
        }

        [UserSystem]
        public ActionResult IndexInstor(string XID_PLAN_VIGILANCIA_DS = "")
        {
            int In_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            if (XID_PLAN_VIGILANCIA_DS.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_VIGILANCIA_DS o_PlanVigilanciaDS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_det_plan_vigilancia_ds(XID_PLAN_VIGILANCIA_DS);

            ViewBag.ListPersonaJuridica = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_air_ope_cord_tec_inter(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            ViewBag.ListMes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_PlanVigilanciaDS.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_PlanVigilanciaDS);

        }

        [UserSystem]
        public ActionResult CalendarIndexInstor(List<string> XGIRO, List<string> ID_PERSONA_JURIDICA, string XID_PLAN_VIGILANCIA_DS = "", string XID_DIRECCION_COORDINACION = "", string XID_ANO = "", int ID_MES = 0, string DESCRIPCION_ANO = "")
        {
            string XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS();

            //if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
            //{
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                List<int> l_Id_Giro = new List<int>();
                List<int> l_Id_Habilitacion = new List<int>();
                foreach (string objg in XGIRO)
                {
                    l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[2], VariablesWeb.AuthKey)));
                }
                o_Actividad.XID_GIROS = String.Join(",", l_Id_Giro.ToArray());
                o_Actividad.XID_HABILITACIONES = String.Join(",", l_Id_Habilitacion.ToArray());

                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            /*}
            else
            {
                o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
                o_Actividad.ID_MES = ID_MES;
                o_Actividad.XID_ANO = XID_ANO;
                o_Actividad.DESC_ANO = DESCRIPCION_ANO;
                o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                o_Actividad.FLG_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                o_Actividad.XDES_RAZON_SOCIAL = String.Join(",", ID_PERSONA_JURIDICA.ToArray());

                o_Actividad.XID_GIRO = String.Join(",", XGIRO.ToArray());
                List<int> l_Id_Persona_Juridica = new List<int>();
                List<int> l_Id_Aerodromo = new List<int>();
                List<int> l_Id_Helipuerto = new List<int>();

                foreach (string obj in ID_PERSONA_JURIDICA)
                {
                    l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[0], VariablesWeb.AuthKey)));
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[1], VariablesWeb.AuthKey)));
                    l_Id_Helipuerto.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(obj.Split('^')[2], VariablesWeb.AuthKey)));
                }

                o_Actividad.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
                o_Actividad.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
                o_Actividad.XID_HELIPUERTO = String.Join(",", l_Id_Helipuerto.ToArray());

                ViewBag.ListTipoActividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(XID_COORDINACION_TECNICA);
                ViewBag.ListEstadoActividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();
            }*/


            return PartialView(o_Actividad);
        }

        [UserSystem]
        public ActionResult AddOrdenInspeccionInstor(string XID_PERSONA_JURIDICA = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0, string XID_DIRECCION_COORDINACION = "", string DESC_ANO = "", string XID_AERODROMO = "", string XID_HELIPUERTO = "", string XDES_RAZON_SOCIAL = "", string XID_GIROS = "", string XID_HABILITACIONES = "")
        {
            T_GEND_ACTIVIDAD_DS o_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_det_actividad_ds();
            o_Actividad.T_MAE_TIPO_LUGAR_DS = o_Actividad.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero).ToList();
            o_Actividad.XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS;
            o_Actividad.ID_MES = ID_MES;
            o_Actividad.XID_ANO = XID_ANO;
            o_Actividad.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            //o_Actividad.T_GENM_GIRO = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_giro(XID_GIRO);
            o_Actividad.T_GENM_PERSONA_JURIDICAS = new T_GEND_ACTIVIDAD_DS_LN().prd_multiselect_empresa(XDES_RAZON_SOCIAL);
            o_Actividad.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            //o_Actividad.XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA;
            o_Actividad.XID_GIROS = XID_GIROS;
            o_Actividad.XID_HABILITACIONES = XID_HABILITACIONES;
            o_Actividad.XID_AERODROMO = XID_AERODROMO;
            o_Actividad.XID_HELIPUERTO = XID_HELIPUERTO;
            o_Actividad.DESC_ANO = DESC_ANO;
            o_Actividad.T_GENM_INSPECTORES = new List<T_GENM_INSPECTOR>();

            return PartialView(o_Actividad);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SaveOrdenInspAirOps(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            ValidarOrdenInspeccion(o_Actividad);
            //o_Actividad.ID_INSPECTOR_OTRO = DataUtil.ObjectToIntTryParse(o_Actividad.ID_INSPECTOR_OTRO);

            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    int IdCoordinacionTecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_Actividad.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
                        o_Actividad.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
                        o_Actividad.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Actividad.XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));

                        if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionBase || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {


                            if (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones) || IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                            }
                        }
                        else if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMAE || o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCITM)
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                            {
                                o_Actividad.ID_INSPECTOR_AIR = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Aeronavegavilidad)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_air_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                            }
                        }
                        else if (o_Actividad.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionCiac1)
                        {
                            if (IdCoordinacionTecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                o_Actividad.ID_INSPECTOR_OPS = (IdCoordinacionTecnica == Convert.ToInt32(EnumCoordinacionTecnica.Operaciones)) ? o_Actividad.ID_INSPECTOR : 0;
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_ord_ope_insp_base(o_Actividad);

                                if (Convert.ToBoolean(result["flag"]))
                                {
                                    if (o_Actividad.XID_INSPECTOR_OTRO != null)
                                    {
                                        foreach (int obj in o_Actividad.XID_INSPECTOR_OTRO)
                                        {
                                            T_GEND_INSPEC_BASE_DET_INSPEC T_Gend_Inspec_Base_Det_Inspec = new T_GEND_INSPEC_BASE_DET_INSPEC();
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECTOR = obj;
                                            T_Gend_Inspec_Base_Det_Inspec.FLG_ESTADO = true;
                                            T_Gend_Inspec_Base_Det_Inspec.FEC_REG = DateTime.Now;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE_DETALLE = Convert.ToInt32(result["Out_Id_Inspec_Base_Detalle"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_ACTIVIDAD = Convert.ToInt32(result["Out_Id_Actividad"].ToString());
                                            T_Gend_Inspec_Base_Det_Inspec.ID_INSPECCION_BASE = Convert.ToInt32(result["Out_Id_Inspeccion_Base"].ToString());

                                            Dictionary<string, object> resultDetalle = new Dictionary<string, object>();
                                            resultDetalle = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_det_inp_base(T_Gend_Inspec_Base_Det_Inspec);
                                        }
                                    }

                                }

                            }
                            else
                            {
                                result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                            }
                        }
                        else
                        {
                            result = new T_GEND_ACTIVIDAD_DS_LN().prd_inserta_orden_insp_air_ops(o_Actividad);
                        }
                    }
                    else
                    {
                        // update orden inspeccion 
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
        public ActionResult SaveOtroServicio(T_GEND_ACTIVIDAD_DS o_Actividad)
        {
            var valido = TryUpdateModel<T_GEND_ACTIVIDAD_DS>(o_Actividad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (o_Actividad.ID_ACTIVIDAD_DS.ToString() == Variables.ValorFalso)
                    {
                        o_Actividad.FEC_REG = Variables.FechaHoy;
                        o_Actividad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_ACTIVIDAD_DS_LN().prd_create_otro_servicio(o_Actividad);
                    }
                    else
                    {
                        // update otro servicio 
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
        public ActionResult GetInspeccionesPlanVigiProgramadas(string XID_PERSONA_JURIDICA_AERO = "", string XID_PLAN_VIGILANCIA_DS = "", string XID_GIRO = "", string XID_ANO = "", int ID_MES = 0)
        {
            var XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
            var ID_GIRO = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[2], VariablesWeb.AuthKey)));
            int ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[0], VariablesWeb.AuthKey));
            int ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[1], VariablesWeb.AuthKey));
            int ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA_AERO.Split('^')[2], VariablesWeb.AuthKey));
            int ID_USUARIO = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            //List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tipo_insp_x_plan_vigilancia(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO);
            List<T_MAE_TIPO_INSPECCION> TiposInsp = new T_MAE_TIPO_INSPECCION_LN().prd_tip_insp_x_pv_finaciero(XID_PLAN_VIGILANCIA_DS, ID_GIRO, ID_PERSONA_JURIDICA, XID_ANO, ID_MES, ID_HABILITACION, ID_AERODROMO, ID_HELIPUERTO, ID_USUARIO);
            List<T_GENM_INSPECTOR> Inspectores = new T_GENM_INSPECTOR_LN().prd_sel_inspector_cordtec_ds(Convert.ToInt32(CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA.Trim(), VariablesWeb.AuthKey)));

            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, T_GENM_INSPECTOR = Inspectores }, JsonRequestBehavior.AllowGet);
        }

        

    }
}
