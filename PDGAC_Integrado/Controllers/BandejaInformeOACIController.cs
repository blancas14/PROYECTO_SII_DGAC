using ClosedXML.Excel;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
using UtilFactoria.MyExtensions;

namespace PDGAC_Integrado.Controllers
{
    [UserAuthorize]
    public class BandejaInformeOACIController : baseController
    {
        [HttpGet]
        public ActionResult Index()
        {
            ViewBag.SelDireccionMtc = new T_GENM_INFORME_OACI_V2_LN().prd_Select_Direccion_Mtc();
            ViewBag.SelCoordinacionTecnica = new List<T_GENM_COORDINACION_TECNICA>();

            return View();
        }

        [HttpGet]
        public ActionResult IndexUser()
        {
            ViewBag.ObjTrabajador = new T_GENM_TRABAJADOR_LN().prd_Get_Trabajador(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR);

            return View();
        }

        [HttpGet]
        public ActionResult IndexCT()
        {
            ViewBag.ObjTrabajador = new T_GENM_TRABAJADOR_LN().prd_Get_Trabajador(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR);

            return View();
        }

        [HttpGet]
        public ActionResult IndexDL()
        {
            var o_Genm_Trabajador = VariablesWeb.oT_Genm_Trabajador;

            ViewBag.ObjTrabajador = o_Genm_Trabajador;
            ViewBag.SelCoordinacionTecnica = new T_GENM_INFORME_OACI_V2_LN().prd_Select_Coordinacion_Tecnica(o_Genm_Trabajador.XID_DIRECCION_MTC_RRHH);

            return View();
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSearchInformeOACI(T_GENM_INFORME_OACI p_Genm_Informe_Oaci, int NumPag = 0, int CantRegxPag = 10)
        {
            var l_Genm_Informe_Oaci = new List<T_GENM_INFORME_OACI>();
            var o_Genm_Trabajador = VariablesWeb.oT_Genm_Trabajador;

            p_Genm_Informe_Oaci.ID_PERFIL_INFORME_OACI = o_Genm_Trabajador.ID_PERFIL_INFORME_OACI;
            p_Genm_Informe_Oaci.XID_TRABAJADOR = o_Genm_Trabajador.XID_TRABAJADOR;

            switch ((EnumInformeOaci)p_Genm_Informe_Oaci.ID_PERFIL_INFORME_OACI)
            {
                case EnumInformeOaci.ADMIN:
                    l_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Search_Informe_Oaci(p_Genm_Informe_Oaci, NumPag, CantRegxPag);
                    break;
                case EnumInformeOaci.USER:
                    l_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Search_Informe_Oaci_USER(p_Genm_Informe_Oaci, NumPag, CantRegxPag);
                    break;
                case EnumInformeOaci.COORDINADOR:
                    p_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = o_Genm_Trabajador.XID_COORDINACION_TECNICA_RRHH;

                    l_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Search_Informe_Oaci_CT(p_Genm_Informe_Oaci, NumPag, CantRegxPag);
                    break;
                case EnumInformeOaci.DIRECTOR:
                    p_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = o_Genm_Trabajador.XID_DIRECCION_MTC_RRHH;
                    l_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Search_Informe_Oaci_DL(p_Genm_Informe_Oaci, NumPag, CantRegxPag);
                    break;
                default:
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            return JsonDataKendoGrid(l_Genm_Informe_Oaci);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectCoordinacionTecnica(string XID_DIRECCION_MTC)
        {
            var l_Genm_Coordinacion_Tecnica = new List<T_GENM_COORDINACION_TECNICA>();

            if (!string.IsNullOrEmpty(XID_DIRECCION_MTC))
            {
                l_Genm_Coordinacion_Tecnica = new T_GENM_INFORME_OACI_V2_LN().prd_Select_Coordinacion_Tecnica(XID_DIRECCION_MTC);
            }

            return JsonData(l_Genm_Coordinacion_Tecnica);
        }

        [HttpGet]
        public ActionResult InformeOACI(string XID_INFORME_OACI = "")
        {
            T_GENM_INFORME_OACI o_Genm_Informe_Oaci = null;
            T_GENM_TRABAJADOR o_Genm_Trabajador = null;

            if (string.IsNullOrEmpty(XID_INFORME_OACI))
            {
                DateTime date = DateTime.Now;

                var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
                var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

                o_Genm_Trabajador = VariablesWeb.oT_Genm_Trabajador;

                o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI();
                o_Genm_Informe_Oaci.XID_TRABAJADOR = o_Genm_Trabajador.XID_TRABAJADOR;
                o_Genm_Informe_Oaci.XID_DIRECCION_MTC_RRHH = o_Genm_Trabajador.XID_DIRECCION_MTC_RRHH;
                o_Genm_Informe_Oaci.XID_COORDINACION_TECNICA_RRHH = o_Genm_Trabajador.XID_COORDINACION_TECNICA_RRHH;
                o_Genm_Informe_Oaci.XID_CARGO_DGAC = o_Genm_Trabajador.XID_CARGO_DGAC;
                o_Genm_Informe_Oaci.DESC_ANIO = Convert.ToString(date.Year);
                o_Genm_Informe_Oaci.ID_MES = date.Month;
                o_Genm_Informe_Oaci.XFECHA_INFORME_INICIO = firstDayOfMonth.ToString("dd/MM/yyyy");
                o_Genm_Informe_Oaci.XFECHA_INFORME_FINAL = lastDayOfMonth.ToString("dd/MM/yyyy");
                o_Genm_Informe_Oaci.DESC_DIRECCION_MTC = o_Genm_Trabajador.DESC_DIRECCION_MTC;
                o_Genm_Informe_Oaci.DESC_COORDINACION = o_Genm_Trabajador.DESC_COORDINACION_MTC;
                o_Genm_Informe_Oaci.DESC_CARGO_DGAC = o_Genm_Trabajador.DESC_CARGO_DGAC;
                o_Genm_Informe_Oaci.ID_PERFIL_INFORME_OACI = o_Genm_Trabajador.ID_PERFIL_INFORME_OACI;
            }
            else
            {
                o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Get_Informe_Oaci(XID_INFORME_OACI);

                if (o_Genm_Informe_Oaci.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                }

                o_Genm_Trabajador = new T_GENM_TRABAJADOR_LN().prd_Get_Trabajador(o_Genm_Informe_Oaci.XID_TRABAJADOR);
            }

            o_Genm_Informe_Oaci.ID_PERFIL_INFORME_OACI = VariablesWeb.oT_Genm_Trabajador.ID_PERFIL_INFORME_OACI;

            ViewBag.ObjTrabajador = o_Genm_Trabajador;
            ViewBag.SelCargoActividad = new T_GEND_ACTIVIDAD_CARGO_LN().prd_Select_Actividad_Cargo(o_Genm_Informe_Oaci.XID_CARGO_DGAC);
            ViewBag.SelMes = new T_MAE_MES_LN().prd_select_mes();

            return View(o_Genm_Informe_Oaci);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveInformeOACI(T_GENM_INFORME_OACI o_Genm_Informe_Oaci)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (o_Genm_Informe_Oaci.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                }

                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Genm_Informe_Oaci.XID_INFORME_OACI))
                    {
                        o_Genm_Informe_Oaci.ID_TIPO_CARGO_DGAC = VariablesWeb.oT_Genm_Trabajador.ID_TIPO_CARGO_DGAC;
                        o_Genm_Informe_Oaci.FEC_REG = Variables.FechaHoy;
                        o_Genm_Informe_Oaci.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_INFORME_OACI_V2_LN().prd_Insert_Informe_Oaci(o_Genm_Informe_Oaci);
                    }
                    else
                    {
                        o_Genm_Informe_Oaci.FEC_ACT = Variables.FechaHoy;
                        o_Genm_Informe_Oaci.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_INFORME_OACI_V2_LN().prd_Update_Informe_Oaci(o_Genm_Informe_Oaci);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"], Id_Informe_Oaci = result["Id_Informe_Oaci"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxFindInformeOACI(string XFECHA_INFORME_INICIO)
        {
            T_GENM_INFORME_OACI o_Genm_Informe_Oaci = null;

            if (!string.IsNullOrEmpty(XFECHA_INFORME_INICIO))
            {
                o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Find_Informe_Oaci(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, XFECHA_INFORME_INICIO);
            }

            return JsonDataRpta(o_Genm_Informe_Oaci);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxSelectActividadInforme(string XID_INFORME_OACI = "")
        {
            var l_Gend_Actividad_Informe = new List<T_GEND_ACTIVIDAD_INFORME>();

            if (!string.IsNullOrEmpty(XID_INFORME_OACI))
            {
                var o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Get_Informe_Oaci(XID_INFORME_OACI);

                if (o_Genm_Informe_Oaci.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                }

                l_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Select_Actividad_Informe(XID_INFORME_OACI);
            }

            return JsonData(l_Gend_Actividad_Informe);
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ActividadInforme(string XID_ACTIVIDAD_INFORME = "", string XID_INFORME_OACI = "")
        {
            T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe = null;

            if (string.IsNullOrEmpty(XID_INFORME_OACI))
            {
                return HttpNotFound();
            }

            var o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Get_Informe_Oaci(XID_INFORME_OACI);

            if (o_Genm_Informe_Oaci.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
            {
                return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
            }

            if (string.IsNullOrEmpty(XID_ACTIVIDAD_INFORME))
            {
                o_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME();
                o_Gend_Actividad_Informe.XID_INFORME_OACI = XID_INFORME_OACI;
                o_Gend_Actividad_Informe.XID_TRABAJADOR = o_Genm_Informe_Oaci.XID_TRABAJADOR;
                o_Gend_Actividad_Informe.XFECHA_INFORME_INICIO = o_Genm_Informe_Oaci.XFECHA_INFORME_INICIO;
                o_Gend_Actividad_Informe.XFECHA_INFORME_FINAL = o_Genm_Informe_Oaci.XFECHA_INFORME_FINAL;
            }
            else
            {
                o_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Get_Actividad_Informe(XID_ACTIVIDAD_INFORME);

                if (o_Gend_Actividad_Informe.XID_INFORME_OACI != XID_INFORME_OACI)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
                }
            }

            ViewBag.SelEstActividadOaci = new T_MAE_EST_ACTIVIDAD_OACI_LN().prd_Select_Est_Actividad_Oaci();
            ViewBag.SelEvidenciaOaci = new T_MAE_EVIDENCIA_OACI_LN().prd_Select_Evidencia_Oaci();

            return PartialView("_ActividadInforme", o_Gend_Actividad_Informe);
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxSaveActividadInforme(T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (o_Gend_Actividad_Informe.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                }

                if (ModelState.IsValid)
                {
                    if (string.IsNullOrEmpty(o_Gend_Actividad_Informe.XID_ACTIVIDAD_INFORME))
                    {
                        o_Gend_Actividad_Informe.FEC_REG = Variables.FechaHoy;
                        o_Gend_Actividad_Informe.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Insert_Actividad_Informe(o_Gend_Actividad_Informe);
                    }
                    else
                    {
                        o_Gend_Actividad_Informe.FEC_ACT = Variables.FechaHoy;
                        o_Gend_Actividad_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Update_Actividad_Informe(o_Gend_Actividad_Informe);
                    }

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxDeleteActividadInforme(T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (o_Gend_Actividad_Informe.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
                {
                    return new HttpStatusCodeResult(HttpStatusCode.Forbidden);
                }

                o_Gend_Actividad_Informe.FEC_ACT = Variables.FechaHoy;
                o_Gend_Actividad_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Delete_Actividad_Informe(o_Gend_Actividad_Informe);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        //[HttpGet]
        //[AjaxOnly(DataType = "html", IsModal = true)]
        //public ActionResult AsignarRespCT(string XID_ACTIVIDAD_INFORME = "")
        //{
        //    T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe = null;

        //    if (string.IsNullOrEmpty(XID_ACTIVIDAD_INFORME))
        //    {
        //        return HttpNotFound();
        //    }

        //    o_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Get_Actividad_Informe(XID_ACTIVIDAD_INFORME);

        //    if (o_Gend_Actividad_Informe.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }

        //    ViewBag.SelTrabajador = new T_GENM_INFORME_OACI_V2_LN().prd_Select_Trabajador_CT(VariablesWeb.oT_Genm_Trabajador.XID_COORDINACION_TECNICA_RRHH);

        //    return PartialView("_AsignarRespCT", o_Gend_Actividad_Informe);
        //}

        //public ActionResult AsignarRespDL(string XID_ACTIVIDAD_INFORME = "")
        //{
        //    T_GEND_ACTIVIDAD_INFORME o_Gend_Actividad_Informe = null;

        //    if (string.IsNullOrEmpty(XID_ACTIVIDAD_INFORME))
        //    {
        //        return HttpNotFound();
        //    }

        //    o_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Get_Actividad_Informe(XID_ACTIVIDAD_INFORME);

        //    if (o_Gend_Actividad_Informe.XID_TRABAJADOR != VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR)
        //    {
        //        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
        //    }

        //    ViewBag.SelTrabajador = new T_GENM_INFORME_OACI_V2_LN().prd_Select_Trabajador_DL(VariablesWeb.oT_Genm_Trabajador.XID_COORDINACION_TECNICA_RRHH);

        //    return PartialView("_AsignarRespCT", o_Gend_Actividad_Informe);
        //}

        [HttpPost]
        [AjaxOnly]
        public ActionResult AjaxEnableInformeOACI(T_GENM_INFORME_OACI o_Genm_Informe_Oaci)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Genm_Informe_Oaci.FEC_ACT = Variables.FechaHoy;
                o_Genm_Informe_Oaci.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_INFORME_OACI_V2_LN().prd_Enable_Informe_Oaci(o_Genm_Informe_Oaci);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult Details(string XID_INFORME_OACI = "")
        {
            T_GENM_INFORME_OACI o_Genm_Informe_Oaci = null;

            if (string.IsNullOrEmpty(XID_INFORME_OACI))
            {
                return HttpNotFound();
            }

            o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Get_Informe_Oaci(XID_INFORME_OACI);

            if (o_Genm_Informe_Oaci == null)
            {
                return HttpNotFound();
            }

            ViewBag.SelCargoActividad = new T_GEND_ACTIVIDAD_CARGO_LN().prd_Select_Actividad_Cargo(o_Genm_Informe_Oaci.XID_CARGO_DGAC);
            ViewBag.SelActividadInforme = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Select_Actividad_Informe(XID_INFORME_OACI);

            return PartialView("_Details", o_Genm_Informe_Oaci);
        }

        [HttpPost]
        public ActionResult XlsReportActividadInforme(string XID_INFORME_OACI = "")
        {
            if (string.IsNullOrEmpty(XID_INFORME_OACI))
            {
                return HttpNotFound();
            }

            var o_Genm_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Get_Informe_Oaci(XID_INFORME_OACI);

            if (o_Genm_Informe_Oaci == null)
            {
                return HttpNotFound();
            }

            var l_Gend_Actividad_Informe = new T_GEND_ACTIVIDAD_INFORME_LN().prd_Select_Actividad_Informe(XID_INFORME_OACI);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("REPORTE DE EVALUACION MENSUAL");

                worksheet.Range("A1", "I1").Merge().SetValue("REPORTE DE ACTIVIDADES Y/O SERVICIOS MENSUALES  / ENTREGABLES - SUSCRIPTOR / PROVEEDOR")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Font.SetBold(true)
                    .Font.SetUnderline();

                worksheet.Cell("A2").SetValue("DIRECCIÓN GENERAL DE AERONÁUTICA CIVIL")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Font.SetBold(true)
                    .Font.SetUnderline();

                #region
                worksheet.Cell("A4").SetValue("CÓDIGO DE PROOVEDOR")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Font.SetBold(true);

                worksheet.Cell("A5").SetValue("UNIDAD ORGÁNICA")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Font.SetBold(true);

                worksheet.Cell("A6").SetValue("PERIODO DE REPORTE DE ACTIVIDADES Y/O SERVICIOS")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Font.SetBold(true);

                worksheet.Cell("A7").SetValue("FECHA")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Font.SetBold(true);

                worksheet.Range("A4", "I7")
                    .Style
                    .Fill.SetBackgroundColor(XLColor.White);

                worksheet.Cell("C4").SetValue(o_Genm_Informe_Oaci.COD_PER_CAS_AEREO)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("C5").SetValue(o_Genm_Informe_Oaci.DESC_DIRECCION_MTC)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetWrapText(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("C6").SetValue(o_Genm_Informe_Oaci.DESC_MES)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("C7").SetValue(o_Genm_Informe_Oaci.DESC_FECHA)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("E4").SetValue("NOMBRES Y APELLIDOS DEL SUSCRIPTOR/PROVEEDOR")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                    .Font.SetBold(true);

                worksheet.Cell("E5").SetValue("COORDINACIÓN TECNICA")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Font.SetBold(true);

                worksheet.Cell("E6").SetValue("SUSCRIPTOR/PROVEEDOR")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right)
                    .Font.SetBold(true);

                worksheet.Range("F4", "I4").Merge().SetValue(o_Genm_Informe_Oaci.NOMBRE_COMPLETO)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Range("F5", "I5").Merge().SetValue(o_Genm_Informe_Oaci.DESC_COORDINACION)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Range("F6", "I6").Merge().SetValue(o_Genm_Informe_Oaci.DESC_CARGO_DGAC)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Range("F7", "I7").Merge();

                worksheet.Range("A4", "I7")
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thick);
                #endregion

                #region
                worksheet.Range("A9", "E9").Merge().SetValue("Distribución de actividades programadas")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Range("F9", "I9").Merge().SetValue("Cumplimiento de actividades")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                //
                worksheet.Row(10).Height = 70;
                worksheet.Column("A").Width = 5;
                worksheet.Column("B").Width = 40;
                worksheet.Column("C").Width = 25;
                worksheet.Column("D").Width = 30;
                worksheet.Column("E").Width = 25;
                worksheet.Column("F").Width = 15;
                worksheet.Column("G").Width = 25;
                worksheet.Column("H").Width = 25;
                worksheet.Column("I").Width = 30;

                worksheet.Cell("A10").SetValue("Item")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Range("B10", "C10").Merge().SetValue("Actividades")
                   .Style
                   .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                   .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                   .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                   .Font.SetBold(true)
                   .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("D10").SetValue("Producto / entregable ")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("E10").SetValue("Fecha inicio")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("F10").SetValue("Estado\r\n(Cumplido, Proceso)")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("G10").SetValue("Fecha de cumplimiento")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("H10").SetValue("Medio utilizado / \r\nEvidencia")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("I10").SetValue("Comentario\r\nResaltar en verde (Cumplido), \r\nnaranja (Proceso) ")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                #endregion

                int fila = 11;

                foreach (var o_Gend_Actividad_Informe in l_Gend_Actividad_Informe)
                {
                    worksheet.Row(fila).Height = 45;

                    worksheet.Cell("A" + fila).SetValue(o_Gend_Actividad_Informe.ITEM)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Range("B" + fila, "C" + fila).Merge().SetValue(o_Gend_Actividad_Informe.ACTIVIDAD)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("D" + fila).SetValue(o_Gend_Actividad_Informe.ENTREGABLE)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("E" + fila).SetValue(o_Gend_Actividad_Informe.XFECHA_PROGRAMA_INICIO)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("F" + fila).SetValue(o_Gend_Actividad_Informe.DESC_EST_ACTIVIDAD_OACI)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("G" + fila).SetValue(o_Gend_Actividad_Informe.XFECHA_CUMPLIDO)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("H" + fila).SetValue(o_Gend_Actividad_Informe.EVIDENCIA)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("I" + fila).SetValue(o_Gend_Actividad_Informe.COMENTARIO)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Gend_Actividad_Informe.ID_EST_ACTIVIDAD_OACI == 0 ? "#FFFFFF" : ((EnumEstActiviOaci)o_Gend_Actividad_Informe.ID_EST_ACTIVIDAD_OACI).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    fila++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Flush();
                    
                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                    var fileDownloadName = string.Format("Reporte_Actividades_Entregables_DEL {0}.xlsx", o_Genm_Informe_Oaci.DESC_FECHA);

                    return File(stream.ToArray(), GetMimeType("xlsx"), fileDownloadName);
                }
            }
        }

        [HttpGet]
        [AjaxOnly(DataType = "html", IsModal = true)]
        public ActionResult ReporteInformeOACI() 
        {
            ViewBag.SelAno = new T_MAE_ANO_LN().prd_cb_Ano();

            return PartialView("_ReporteInformeOACI");
        }

        [HttpPost]
        public ActionResult DownloadReporteInformeOACI(T_GENM_INFORME_OACI p_Genm_Informe_Oaci)
        {
            var l_Temp_Informe_Oaci = new T_GENM_INFORME_OACI_V2_LN().prd_Report_Informe_Oaci(p_Genm_Informe_Oaci);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Informes");

                worksheet.Range("A5", "D5").Merge().SetValue("REPORTE DE INFORMES OACI - " + p_Genm_Informe_Oaci.DESC_ANIO)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Font.SetBold(true)
                    .Font.SetUnderline();

                worksheet.Row(7).Height = 35;

                worksheet.Column("A").Width = 5;
                worksheet.Column("B").Width = 45;
                worksheet.Column("C").Width = 45;
                worksheet.Column("D").Width = 55;
                worksheet.Column("E").Width = 15;
                worksheet.Column("F").Width = 15;
                worksheet.Column("G").Width = 15;
                worksheet.Column("H").Width = 15;
                worksheet.Column("I").Width = 15;
                worksheet.Column("J").Width = 15;
                worksheet.Column("K").Width = 15;
                worksheet.Column("L").Width = 15;
                worksheet.Column("M").Width = 15;
                worksheet.Column("N").Width = 15;
                worksheet.Column("O").Width = 15;
                worksheet.Column("P").Width = 15;

                worksheet.Cell("A7").SetValue("N°")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("B7").SetValue("DIRECCIÓN")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("C7").SetValue("AREA")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("D7").SetValue("APELLIDOS Y NOMBRES")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("E7").SetValue("ENERO")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("F7").SetValue("FEBRERO")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("G7").SetValue("MARZO")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("H7").SetValue("ABRIL")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("I7").SetValue("MAYO")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("J7").SetValue("JUNIO")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("K7").SetValue("JULIO")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("L7").SetValue("AGOSTO")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("M7").SetValue("SEPTIEMBRE")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("N7").SetValue("OCTUBRE")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("O7").SetValue("NOVIEMBRE")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                worksheet.Cell("P7").SetValue("DICIEMBRE")
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.LightGray)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                int fila = 8;

                foreach (var o_Temp_Informe_Oaci in l_Temp_Informe_Oaci)
                {
                    worksheet.Cell("A" + fila).SetValue(fila - 7)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("B" + fila).SetValue(o_Temp_Informe_Oaci.DESC_DIRECCION_MTC)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("C" + fila).SetValue(o_Temp_Informe_Oaci.DESC_COORDINACION)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("D" + fila).SetValue(o_Temp_Informe_Oaci.NOMBRE_COMPLETO)
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("E" + fila).SetValue(o_Temp_Informe_Oaci.ENERO == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.ENERO).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.ENERO == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.ENERO).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("F" + fila).SetValue(o_Temp_Informe_Oaci.FEBRERO == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.FEBRERO).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.FEBRERO == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.FEBRERO).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("G" + fila).SetValue(o_Temp_Informe_Oaci.MARZO == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.MARZO).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.MARZO == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.MARZO).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("H" + fila).SetValue(o_Temp_Informe_Oaci.ABRIL == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.ABRIL).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.ABRIL == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.ABRIL).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("I" + fila).SetValue(o_Temp_Informe_Oaci.MAYO == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.MAYO).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.MAYO == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.MAYO).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("J" + fila).SetValue(o_Temp_Informe_Oaci.JUNIO == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.JUNIO).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.JUNIO == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.JUNIO).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("K" + fila).SetValue(o_Temp_Informe_Oaci.JULIO == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.JULIO).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.JULIO == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.JULIO).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("L" + fila).SetValue(o_Temp_Informe_Oaci.AGOSTO == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.AGOSTO).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.AGOSTO == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.AGOSTO).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("M" + fila).SetValue(o_Temp_Informe_Oaci.SEPTIEMBRE == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.SEPTIEMBRE).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.SEPTIEMBRE == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.SEPTIEMBRE).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("N" + fila).SetValue(o_Temp_Informe_Oaci.OCTUBRE == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.OCTUBRE).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.OCTUBRE == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.OCTUBRE).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("O" + fila).SetValue(o_Temp_Informe_Oaci.NOVIEMBRE == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.NOVIEMBRE).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.NOVIEMBRE == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.NOVIEMBRE).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    worksheet.Cell("P" + fila).SetValue(o_Temp_Informe_Oaci.DICIEMBRE == 0 ? "SIN REGISTRO" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.DICIEMBRE).GetDisplayName())
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                        .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.FromHtml(o_Temp_Informe_Oaci.DICIEMBRE == 0 ? "#FFFFFF" : ((EnumSeguimientoOaci)o_Temp_Informe_Oaci.DICIEMBRE).GetDisplayColor()))
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    fila++;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Flush();

                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });

                    var fileDownloadName = "Reporte_Informes_OACI.xlsx";

                    return File(stream.ToArray(), GetMimeType("xlsx"), fileDownloadName);
                }
            }
        }
    }
}
