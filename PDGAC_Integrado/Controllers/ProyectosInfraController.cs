using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using Entidades;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using ClosedXML.Excel;
using System.IO;
using PDGAC_Integrado.Controllers.Base;
using Entidades.Helpers;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class ProyectosInfraController : baseController
    {

        public ActionResult Index()
        {
            var lMaePrioridades = new T_MAE_PRIORIDAD_PI_LN().prd_select_prioridad_pi();

            ViewBag.Prioridades = lMaePrioridades;

            return View();
        }

        public ActionResult IndexAdmin()
        {
            var lMaePrioridades = new T_MAE_PRIORIDAD_PI_LN().prd_select_prioridad_pi();
            var lGenmRegistradores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_registradores();
            var lGenmResponsables = new T_GENM_CONSOLIDADO_PI_LN().prd_select_responsables();
            var lGenmEvaluadores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_evaluadores();

            ViewBag.Prioridades = lMaePrioridades;
            ViewBag.Registradores = lGenmRegistradores;
            ViewBag.Responsables = lGenmResponsables;
            ViewBag.Evaluadores = lGenmEvaluadores;

            return View();
        }

        public ActionResult IndexSee()
        {
            var lMaePrioridades = new T_MAE_PRIORIDAD_PI_LN().prd_select_prioridad_pi();
            var lGenmRegistradores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_registradores();
            var lGenmResponsables = new T_GENM_CONSOLIDADO_PI_LN().prd_select_responsables();
            var lGenmEvaluadores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_evaluadores();

            ViewBag.Prioridades = lMaePrioridades;
            ViewBag.Registradores = lGenmRegistradores;
            ViewBag.Responsables = lGenmResponsables;
            ViewBag.Evaluadores = lGenmEvaluadores;

            return View();
        }

        public ActionResult ListarProyectosInfraAdmin(string NOMBRE = "", int ID_PRIORIDAD_PI = 0, int ID_TRABAJADOR = 0, int ID_USUARIO_REG = 0, int ID_EVALUADOR = 0, int page = 0, int pageSize = 10)
        {
            var lGenmProyectosInfra = new T_GENM_CONSOLIDADO_PI_LN().prd_pagina_proyecto_infra_admin(new T_GENM_CONSOLIDADO_PI
            {
                NOMBRE = NOMBRE,
                ID_USUARIO_REG = ID_USUARIO_REG,
                ID_PRIORIDAD_PI = ID_PRIORIDAD_PI,
                ID_TRABAJADOR = ID_TRABAJADOR,
                ID_EVALUADOR = ID_EVALUADOR,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGenmProyectosInfra.Count == 0 ? 0 : lGenmProyectosInfra[0].TotalVirtual;

            return Json(new { data = lGenmProyectosInfra, total = total });
        }

        //[AjaxOnly]
        public ActionResult ListarProyectosInfra(string NOMBRE = "", int ID_PRIORIDAD_PI = 0, int page = 0, int pageSize = 10)
        {
            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

            var lGenmProyectosInfra = new T_GENM_CONSOLIDADO_PI_LN().prd_pagina_proyecto_infra(new T_GENM_CONSOLIDADO_PI
            {
                NOMBRE = NOMBRE,
                ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO,
                ID_PRIORIDAD_PI = ID_PRIORIDAD_PI,
                ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador),
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGenmProyectosInfra.Count == 0 ? 0 : lGenmProyectosInfra[0].TotalVirtual;

            return Json(new { data = lGenmProyectosInfra, total = total });
        }

        public JsonResult ListarAerodromos(string ID_DEPARTAMENTO = "")
        {
            try
            {
                return Json(new
                {

                    rpta = true,
                    l_T_MAE_AERODROMO = new T_GENM_CONSOLIDADO_PI_LN().prd_select_aerodromo(ID_DEPARTAMENTO.PadLeft(2, '0'))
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

        public JsonResult ListarExplotadorAerodromos(int ID_AERODROMO = 0)
        {
            try
            {
                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = new T_GENM_CONSOLIDADO_PI_LN().prd_select_explotador_aerodromo(ID_AERODROMO)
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

        public ActionResult ProyectoInfra(int ID_CONSOLIDADO_PI = 0)
        {
            var oGenmProyectoInfra = new T_GENM_CONSOLIDADO_PI();
            var lGenmTrabajadores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_trabajador();
            var lGenmDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            var lMaePrioridades = new T_MAE_PRIORIDAD_PI_LN().prd_select_prioridad_pi();
            var lMaeAerodromos = new List<T_MAE_AERODROMO>();
            var lGenmExplotadorAerodromos = new List<T_GENM_PERSONA_JURIDICA>();
            var viewName = "ProyectoInfra";

            if (ID_CONSOLIDADO_PI != 0)
            {
                oGenmProyectoInfra = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_proyecto_infra(ID_CONSOLIDADO_PI);
                
                if (oGenmProyectoInfra == null)
                {
                    return HttpNotFound();
                }
                
                var ID_DEPARTAMENTO = DataUtil.ObjectToStringTryParse(oGenmProyectoInfra.ID_DEPARTAMENTO).PadLeft(2, '0');
                lMaeAerodromos = new T_GENM_CONSOLIDADO_PI_LN().prd_select_aerodromo(ID_DEPARTAMENTO);
                lGenmExplotadorAerodromos = new T_GENM_CONSOLIDADO_PI_LN().prd_select_explotador_aerodromo(oGenmProyectoInfra.ID_AERODROMO);

                if (VariablesWeb.oT_Genm_Usuario.ID_USUARIO != oGenmProyectoInfra.ID_USUARIO_REG)
                {
                    viewName = "VerProyectoInfra";
                }
            }

            ViewBag.Trabajadores = lGenmTrabajadores;
            ViewBag.Departamentos = lGenmDepartamento;
            ViewBag.Prioridades = lMaePrioridades;
            ViewBag.Aerodromos = lMaeAerodromos;
            ViewBag.ExplotadorAerodromos = lGenmExplotadorAerodromos;

            return PartialView(viewName, oGenmProyectoInfra);
        }

        public ActionResult ProyectoInfraAdmin(int ID_CONSOLIDADO_PI = 0)
        {
            var oGenmProyectoInfra = new T_GENM_CONSOLIDADO_PI();
            var lGenmTrabajadores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_trabajador();
            var lGenmDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            var lMaePrioridades = new T_MAE_PRIORIDAD_PI_LN().prd_select_prioridad_pi();
            var lMaeAerodromos = new List<T_MAE_AERODROMO>();
            var lGenmExplotadorAerodromos = new List<T_GENM_PERSONA_JURIDICA>();
            
            if (ID_CONSOLIDADO_PI != 0)
            {
                oGenmProyectoInfra = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_proyecto_infra(ID_CONSOLIDADO_PI);

                if (oGenmProyectoInfra == null)
                {
                    return HttpNotFound();
                }

                var ID_DEPARTAMENTO = DataUtil.ObjectToStringTryParse(oGenmProyectoInfra.ID_DEPARTAMENTO).PadLeft(2, '0');
                lMaeAerodromos = new T_GENM_CONSOLIDADO_PI_LN().prd_select_aerodromo(ID_DEPARTAMENTO);
                lGenmExplotadorAerodromos = new T_GENM_CONSOLIDADO_PI_LN().prd_select_explotador_aerodromo(oGenmProyectoInfra.ID_AERODROMO);
            }

            ViewBag.Trabajadores = lGenmTrabajadores;
            ViewBag.Departamentos = lGenmDepartamento;
            ViewBag.Prioridades = lMaePrioridades;
            ViewBag.Aerodromos = lMaeAerodromos;
            ViewBag.ExplotadorAerodromos = lGenmExplotadorAerodromos;

            return PartialView(oGenmProyectoInfra);
        }

        public ActionResult VerProyectoInfra(int ID_CONSOLIDADO_PI = 0)
        {
            var oGenmProyectoInfra = new T_GENM_CONSOLIDADO_PI();
            var lGenmTrabajadores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_trabajador();
            var lGenmDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            var lMaePrioridades = new T_MAE_PRIORIDAD_PI_LN().prd_select_prioridad_pi();
            var lMaeAerodromos = new List<T_MAE_AERODROMO>();
            var lGenmExplotadorAerodromos = new List<T_GENM_PERSONA_JURIDICA>();

            oGenmProyectoInfra = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_proyecto_infra(ID_CONSOLIDADO_PI);

            if (oGenmProyectoInfra == null)
            {
                return HttpNotFound();
            }

            var ID_DEPARTAMENTO = DataUtil.ObjectToStringTryParse(oGenmProyectoInfra.ID_DEPARTAMENTO).PadLeft(2, '0');
            lMaeAerodromos = new T_GENM_CONSOLIDADO_PI_LN().prd_select_aerodromo(ID_DEPARTAMENTO);
            lGenmExplotadorAerodromos = new T_GENM_CONSOLIDADO_PI_LN().prd_select_explotador_aerodromo(oGenmProyectoInfra.ID_AERODROMO);

            ViewBag.Trabajadores = lGenmTrabajadores;
            ViewBag.Departamentos = lGenmDepartamento;
            ViewBag.Prioridades = lMaePrioridades;
            ViewBag.Aerodromos = lMaeAerodromos;
            ViewBag.ExplotadorAerodromos = lGenmExplotadorAerodromos;

            return PartialView(oGenmProyectoInfra);
        }

        public ActionResult ConsolidadoProyectoInfra(string ids)
        {
            var lGenmProyectosInfra = new T_GENM_CONSOLIDADO_PI_LN().prd_consolidado_proyecto_infra(ids);

            var libroTrabajo = new XLWorkbook();

            var hojaUno = libroTrabajo.Worksheets.Add("Hoja1");

            hojaUno.Cell("A2").SetValue("PROYECTOS DE INFRAESTRUCTURA")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Font.SetBold(true);

            hojaUno.Cell("A5").SetValue("MACROREGIÓN")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("B5").SetValue("REGIÓN")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("C5").SetValue("N°")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("D5").SetValue("NOMBRE/ ACTIVIDAD")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("E5").SetValue("RESPONSABLE")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("F5").SetValue("PRED")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("G5").SetValue("INICIO")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("H5").SetValue("FIN")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            hojaUno.Cell("I5").SetValue("INVERSIÓN")
                .Style
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                .Fill.SetBackgroundColor(XLColor.Silver)
                .Font.SetBold(true)
                .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

            // FALTA LAS COLUMNAS MESES
            var fila = 5;
            DateTime? MenorFechaInicio = null;
            DateTime? MayorFechaFin = null;

            foreach (var item in lGenmProyectosInfra)
            {
                ++fila;
                hojaUno.Cell("A" + fila).SetValue(item.MACROREGION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("B" + fila).SetValue(item.REGION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("C" + fila).SetValue(item.NUMERO)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("D" + fila).SetValue(item.NOMBRE)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("E" + fila).SetValue(item.RESPONSABLE)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("F" + fila).SetValue("")
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("G" + fila).SetValue(item.FECHA_INICIO)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("H" + fila).SetValue(item.FECHA_FINAL)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                hojaUno.Cell("I" + fila).SetValue(item.INVERSION)
                    .Style
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                foreach (var actividad in item.lGenmActividadPI)
                {
                    actividad.NOMBRE = new String(' ', CantidadPadres(item.lGenmActividadPI, actividad)*2) + actividad.NOMBRE;

                    ++fila;
                    hojaUno.Cell("A" + fila).SetValue("")
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    hojaUno.Cell("B" + fila).SetValue("")
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    hojaUno.Cell("C" + fila).SetValue("")
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    hojaUno.Cell("D" + fila).SetValue(actividad.NOMBRE)
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    hojaUno.Cell("E" + fila).SetValue("")
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    hojaUno.Cell("F" + fila).SetValue(actividad.PRECEDENCIA)
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    hojaUno.Cell("G" + fila).SetValue(actividad.FECHA_INICIO)
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    if (!string.IsNullOrWhiteSpace(actividad.FECHA_INICIO))
                    {
                        var actividadFechaIn = DateTime.Parse(actividad.FECHA_INICIO);

                        if (MenorFechaInicio == null)
                        {
                            MenorFechaInicio = actividadFechaIn;
                        }
                        else
                        {
                            if (MenorFechaInicio > actividadFechaIn)
                            {
                                MenorFechaInicio = actividadFechaIn;
                            }
                        }
                    }

                    hojaUno.Cell("H" + fila).SetValue(actividad.FECHA_FINAL)
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    if (!string.IsNullOrWhiteSpace(actividad.FECHA_FINAL))
                    {
                        var actividadFechaFn = DateTime.Parse(actividad.FECHA_FINAL);

                        if (MayorFechaFin == null)
                        {
                            MayorFechaFin = actividadFechaFn;
                        }
                        else
                        {
                            if (MayorFechaFin < actividadFechaFn)
                            {
                                MayorFechaFin = actividadFechaFn;
                            }


                        }
                    }

                    hojaUno.Cell("I" + fila).SetValue("")
                        .Style
                        .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                }
            }

            var cantidadAnos = 0;

            if (MenorFechaInicio != null && MayorFechaFin != null)
            {
                cantidadAnos = (MayorFechaFin.Value.Year - MenorFechaInicio.Value.Year) + 1;
            }

            var column = 10;

            for (int i = 1; i <= cantidadAnos; i++)
            {
                hojaUno.Cell(4, column).SetValue("AÑO " + i)
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.Yellow)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                hojaUno.Range(4, column, 4, column + 11).Row(1).Merge()
                    .Style
                    .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                    .Fill.SetBackgroundColor(XLColor.Yellow)
                    .Font.SetBold(true)
                    .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                for (int j = 0; j < 12; j++)
                {
                    hojaUno.Cell(5, column + j).SetValue("MES " + (j + 1))
                        .Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                        .Fill.SetBackgroundColor(XLColor.Yellow)
                        .Font.SetBold(true)
                        .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                }

                column = column + 12;
            }

            fila = 5;
            
            foreach (var item in lGenmProyectosInfra)
            {
                ++fila;

                foreach (var actividad in item.lGenmActividadPI)
                {
                    ++fila;

                    if (!string.IsNullOrWhiteSpace(actividad.FECHA_INICIO) && !string.IsNullOrWhiteSpace(actividad.FECHA_FINAL))
                    {
                        var fechaInicio = DateTime.Parse(actividad.FECHA_INICIO);
                        var fechaFin = DateTime.Parse(actividad.FECHA_FINAL);
                        var inicioAno = 9 + 12*(fechaInicio.Year - MenorFechaInicio.Value.Year);

                        hojaUno.Range(fila, inicioAno + fechaInicio.Month, fila, inicioAno + fechaFin.Month + 12 * (fechaFin.Year - fechaInicio.Year)).Row(1).Merge()
                            .Style
                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                            .Fill.SetBackgroundColor(XLColor.Blue)
                            .Font.SetBold(true)
                            .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    }
                }
            }

            hojaUno.Column(4).AdjustToContents();
            hojaUno.Column(5).AdjustToContents();

            hojaUno.Column(6).AdjustToContents();
            hojaUno.Column(7).AdjustToContents();

            hojaUno.Column(8).AdjustToContents();
            hojaUno.Column(9).AdjustToContents();

            using (MemoryStream stream = new MemoryStream())
            {
                libroTrabajo.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", Guid.NewGuid() + ".xlsx");
            }
        }

        public ActionResult SaveProyectoInfra(T_GENM_CONSOLIDADO_PI oGenmProyectoInfra)
        {
            var valido = TryUpdateModel<T_GENM_CONSOLIDADO_PI>(oGenmProyectoInfra);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oGenmProyectoInfra.ID_CONSOLIDADO_PI.ToString() == Variables.ValorFalso)
                    {
                        oGenmProyectoInfra.FEC_REG = Variables.FechaHoy;
                        oGenmProyectoInfra.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONSOLIDADO_PI_LN().prd_inserta_proyecto_infra(oGenmProyectoInfra);
                    }
                    else
                    {
                        oGenmProyectoInfra.FEC_ACT = Variables.FechaHoy;
                        oGenmProyectoInfra.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONSOLIDADO_PI_LN().prd_modificar_proyecto_infra(oGenmProyectoInfra);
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

        public ActionResult ConsolidadoArchivos(int ID_CONSOLIDADO_PI = 0)
        {
            return PartialView(new T_GENM_ARCHIVO_PI { ID_CONSOLIDADO_PI = ID_CONSOLIDADO_PI });
        }

        public ActionResult VerConsolidadoArchivos(int ID_CONSOLIDADO_PI = 0)
        {
            return PartialView(new T_GENM_ARCHIVO_PI { ID_CONSOLIDADO_PI = ID_CONSOLIDADO_PI });
        }

        //[AjaxOnly]
        public ActionResult ListarConsolidadoArchivos(int ID_CONSOLIDADO_PI = 0, int page = 0, int pageSize = 10)
        {
            var lGendArchivosPI = new T_GENM_CONSOLIDADO_PI_LN().prd_pagina_consolidado_archivos_pi(new T_GENM_ARCHIVO_PI
            {
                ID_CONSOLIDADO_PI = ID_CONSOLIDADO_PI,  
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGendArchivosPI.Count == 0 ? 0 : lGendArchivosPI[0].TotalVirtual;

            return Json(new { data = lGendArchivosPI, total = total });
        }

        //[AjaxOnly]
        public ActionResult ListarActividadArchivos(int ID_ACTIVIDAD_PI = 0, int page = 0, int pageSize = 10)
        {
            var lGendArchivosPI = new T_GENM_CONSOLIDADO_PI_LN().prd_pagina_actividad_archivos_pi(new T_GENM_ARCHIVO_PI
            {
                ID_ACTIVIDAD_PI = ID_ACTIVIDAD_PI,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGendArchivosPI.Count == 0 ? 0 : lGendArchivosPI[0].TotalVirtual;

            return Json(new { data = lGendArchivosPI, total = total });
        }

        //[AjaxOnly]
        public ActionResult ListarVersionesArchivo(int ID_ARCHIVO_PI = 0, int page = 0, int pageSize = 10)
        {
            var lGendArchivosPI = new T_GENM_CONSOLIDADO_PI_LN().prd_pagina_archivo_versiones_pi(new T_GENM_ARCHIVO_PI
            {
                ID_ARCHIVO_PI = ID_ARCHIVO_PI,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGendArchivosPI.Count == 0 ? 0 : lGendArchivosPI[0].TotalVirtual;

            return Json(new { data = lGendArchivosPI, total = total });
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, string filename, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoPI"];

                string Ruta_Documento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Archivo.SaveAs(string.Format(@"{0}/{1}", Ruta_Documento, filename));

                message = "El documento se guardo con exito";

                return true;
            }
            catch (Exception ex)
            {
                message = string.Format("No se puede guardar el archivo vuelva a intentarlo. {0}", ex.Message);
            }

            return false;
        }

        public ActionResult SaveArchivoPI(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            var valido = TryUpdateModel<T_GENM_ARCHIVO_PI>(oGenmArchivoPI);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    var message = "";

                    oGenmArchivoPI.DESCRIPCION = oGenmArchivoPI.ARCHIVO.FileName;
                    oGenmArchivoPI.NOMBRE = Guid.NewGuid().ToString() + Path.GetExtension(oGenmArchivoPI.DESCRIPCION).ToLower();

                    if (!SaveArchivoFisico(oGenmArchivoPI.ARCHIVO, oGenmArchivoPI.NOMBRE, out message))
                    {
                        lista.Add("*", "No se puede guardar el archivo vuelva a intentarlo.");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    };


                    if (oGenmArchivoPI.ID_ARCHIVO_PI.ToString() == Variables.ValorFalso)
                    {
                        
                        oGenmArchivoPI.FEC_REG = Variables.FechaHoy;
                        oGenmArchivoPI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONSOLIDADO_PI_LN().prd_inserta_archivo_pi(oGenmArchivoPI);
                    }
                    else
                    {
                        oGenmArchivoPI.FEC_ACT = Variables.FechaHoy;
                        oGenmArchivoPI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONSOLIDADO_PI_LN().prd_modificar_archivo_pi(oGenmArchivoPI);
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

        public ActionResult EliminarArchivoPI(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            var valido = (oGenmArchivoPI.ID_ARCHIVO_PI > 0);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oGenmArchivoPI.FEC_ACT = Variables.FechaHoy;
                    oGenmArchivoPI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_CONSOLIDADO_PI_LN().prd_eliminar_archivo_pi(oGenmArchivoPI);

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

        public ActionResult ObtenerArchivoFisico(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            if (!string.IsNullOrWhiteSpace(oGenmArchivoPI.NOMBRE))
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaArchivoPI"];

                string Ruta_Documento = @"\\"
                                           + server
                                           + @"\"
                                           + carpeta
                                           + @"\"
                                           + oGenmArchivoPI.NOMBRE;

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    var cd = new System.Net.Mime.ContentDisposition { FileName = oGenmArchivoPI.DESCRIPCION, Inline = false };

                    Response.AppendHeader("Content-Disposition", cd.ToString());

                    return File(Ruta_Documento, GetMimeType(Path.GetExtension(oGenmArchivoPI.NOMBRE)));
                }
            }

            return HttpNotFound();
        }

        public ActionResult Actividades(int ID_CONSOLIDADO_PI = 0)
        {
            var oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_proyecto_infra(ID_CONSOLIDADO_PI);
            var versiones = new T_GENM_CONSOLIDADO_PI_LN().prd_select_versiones_pi(ID_CONSOLIDADO_PI);

            ViewBag.Versiones = versiones;

            return View(oGenmConsolidadoPI);
        }

        public ActionResult ActividadesAdmin(int ID_CONSOLIDADO_PI = 0)
        {
            var oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_proyecto_infra(ID_CONSOLIDADO_PI);
            var versiones = new T_GENM_CONSOLIDADO_PI_LN().prd_select_versiones_pi(ID_CONSOLIDADO_PI);

            ViewBag.Versiones = versiones;

            return View(oGenmConsolidadoPI);
        }

        public ActionResult ActividadesSee(int ID_CONSOLIDADO_PI = 0)
        {
            var oGenmConsolidadoPI = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_proyecto_infra(ID_CONSOLIDADO_PI);
            var versiones = new T_GENM_CONSOLIDADO_PI_LN().prd_select_versiones_pi(ID_CONSOLIDADO_PI);

            ViewBag.Versiones = versiones;

            return View(oGenmConsolidadoPI);
        }

        //[AjaxOnly]
        public ActionResult ListarActividades(int ID_CONSOLIDADO_PI = 0, int VERSION = 1)
        {
            var lGenmActividadPI = new T_GENM_CONSOLIDADO_PI_LN().prd_select_actividad_pi(ID_CONSOLIDADO_PI, VERSION);

            var actividades = new List<object>();
            var orderID = 0;

            foreach (var actividad in lGenmActividadPI)
            {
                int? parentID = null;

                if (actividad.P_ID_ACTIVIDAD_PI != 0)
	            {
		            parentID = actividad.P_ID_ACTIVIDAD_PI;
	            }

                bool summary = lGenmActividadPI.Where(o => o.P_ID_ACTIVIDAD_PI == actividad.ID_ACTIVIDAD_PI).Any();

                var obj = new 
                {
                    ID = actividad.ID_ACTIVIDAD_PI,
                    Title = actividad.NOMBRE,
                    ParentID = parentID,
                    OrderID = orderID,
                    Start = actividad.FECHA_INICIO,
                    End = actividad.FECHA_FINAL,
                    PercentComplete = actividad.PORCENTAJE,
                    Summary = summary,
                    Expanded = true,
                    ESTADO = actividad.ESTADO
                };

                orderID++;
                actividades.Add(obj);   
            }

            return Json(actividades, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Actividad(int ID_CONSOLIDADO_PI = 0, int ID_ACTIVIDAD_PI = 0, int P_ID_ACTIVIDAD_PI = 0, int VERSION = 1)
        {
            var oGenmActividadPI = new T_GENM_ACTIVIDAD_PI();
            oGenmActividadPI.VERSION = VERSION;
            //var lGenmDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            //var lGendParticipantePI = new T_GENM_CONSOLIDADO_PI_LN().prd_select_participante_pi(ID_CONSOLIDADO_PI);
            var lGenmActividadPI = new T_GENM_CONSOLIDADO_PI_LN().prd_select_actividad_pi(ID_CONSOLIDADO_PI, VERSION);

            if (ID_ACTIVIDAD_PI != 0)
            {
                oGenmActividadPI = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_actividad_pi(ID_ACTIVIDAD_PI);
                //lGenmActividadPI.RemoveAll(o => o.ID_ACTIVIDAD_PI == ID_ACTIVIDAD_PI);

                if (oGenmActividadPI == null)
                {
                    return HttpNotFound();
                }
            }
            else
            {
                if (P_ID_ACTIVIDAD_PI != 0)
                {
                    var padre = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_actividad_pi(P_ID_ACTIVIDAD_PI);
                    oGenmActividadPI.P_ID_ACTIVIDAD_PI = padre.ID_ACTIVIDAD_PI;
                    oGenmActividadPI.ID_CONSOLIDADO_PI = padre.ID_CONSOLIDADO_PI;
                    oGenmActividadPI.ACTIVIDAD_PADRE = padre.NOMBRE;
                    oGenmActividadPI.NOMBRE = "Nueva Actividad";
                    oGenmActividadPI.FECHA_INICIO = padre.FECHA_INICIO;
                    oGenmActividadPI.FECHA_FINAL = padre.FECHA_FINAL;
                }
            }

            foreach (var actividad in lGenmActividadPI)
            {
                var cnt = CantidadPadres(lGenmActividadPI, actividad);
                var nombre = new String('_', cnt) + actividad.NOMBRE;
                actividad.NOMBRE = nombre;
            }

            //ViewBag.Departamentos = lGenmDepartamento;
            //ViewBag.Participantes = lGendParticipantePI;
            ViewBag.Actividades = lGenmActividadPI;

            return PartialView(oGenmActividadPI);
        }

        public ActionResult VerActividad(int ID_CONSOLIDADO_PI = 0, int ID_ACTIVIDAD_PI = 0, int P_ID_ACTIVIDAD_PI = 0, int VERSION = 1)
        {
            var oGenmActividadPI = new T_GENM_ACTIVIDAD_PI();
            oGenmActividadPI.VERSION = VERSION;
            //var lGenmDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            //var lGendParticipantePI = new T_GENM_CONSOLIDADO_PI_LN().prd_select_participante_pi(ID_CONSOLIDADO_PI);
            var lGenmActividadPI = new T_GENM_CONSOLIDADO_PI_LN().prd_select_actividad_pi(ID_CONSOLIDADO_PI, VERSION);

            if (ID_ACTIVIDAD_PI != 0)
            {
                oGenmActividadPI = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_actividad_pi(ID_ACTIVIDAD_PI);
                //lGenmActividadPI.RemoveAll(o => o.ID_ACTIVIDAD_PI == ID_ACTIVIDAD_PI);

                if (oGenmActividadPI == null)
                {
                    return HttpNotFound();
                }
            }
            else
            {
                if (P_ID_ACTIVIDAD_PI != 0)
                {
                    var padre = new T_GENM_CONSOLIDADO_PI_LN().prd_obtener_actividad_pi(P_ID_ACTIVIDAD_PI);
                    oGenmActividadPI.P_ID_ACTIVIDAD_PI = padre.ID_ACTIVIDAD_PI;
                    oGenmActividadPI.ID_CONSOLIDADO_PI = padre.ID_CONSOLIDADO_PI;
                    oGenmActividadPI.ACTIVIDAD_PADRE = padre.NOMBRE;
                    oGenmActividadPI.NOMBRE = "Nueva Actividad";
                    oGenmActividadPI.FECHA_INICIO = padre.FECHA_INICIO;
                    oGenmActividadPI.FECHA_FINAL = padre.FECHA_FINAL;
                }
            }

            foreach (var actividad in lGenmActividadPI)
            {
                var cnt = CantidadPadres(lGenmActividadPI, actividad);
                var nombre = new String('_', cnt) + actividad.NOMBRE;
                actividad.NOMBRE = nombre;
            }

            //ViewBag.Departamentos = lGenmDepartamento;
            //ViewBag.Participantes = lGendParticipantePI;
            ViewBag.Actividades = lGenmActividadPI;

            return PartialView(oGenmActividadPI);
        }

        private int CantidadPadres(List<T_GENM_ACTIVIDAD_PI> lGenmActividadPI, T_GENM_ACTIVIDAD_PI actividad)
        {

            var cnt = 0;

            if (actividad.P_ID_ACTIVIDAD_PI != 0)
            {
                ++cnt;
                var padre = lGenmActividadPI.Where(o => o.ID_ACTIVIDAD_PI == actividad.P_ID_ACTIVIDAD_PI).FirstOrDefault();
                if (padre != null)
	            {
                    cnt = cnt + CantidadPadres(lGenmActividadPI, padre);
	            }
            }

            return cnt;
        }

        public ActionResult SaveActividadPI(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            var valido = TryUpdateModel<T_GENM_ACTIVIDAD_PI>(oGenmActividadPI);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oGenmActividadPI.ID_ACTIVIDAD_PI.ToString() == Variables.ValorFalso)
                    {
                        oGenmActividadPI.FEC_REG = Variables.FechaHoy;
                        oGenmActividadPI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONSOLIDADO_PI_LN().prd_inserta_actividad_pi(oGenmActividadPI);
                    }
                    else
                    {
                        oGenmActividadPI.FEC_ACT = Variables.FechaHoy;
                        oGenmActividadPI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONSOLIDADO_PI_LN().prd_modificar_actividad_pi(oGenmActividadPI);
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

        public ActionResult EliminarActividad(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            var valido = oGenmActividadPI.ID_ACTIVIDAD_PI > 0;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oGenmActividadPI.FEC_ACT = Variables.FechaHoy;
                    oGenmActividadPI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_CONSOLIDADO_PI_LN().prd_eliminar_actividad_pi(oGenmActividadPI);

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

        public ActionResult SaveVersion(T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI)
        {
            var valido = oGenmConsolidadoPI.ID_CONSOLIDADO_PI > 0;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oGenmConsolidadoPI.FEC_ACT = Variables.FechaHoy;
                    oGenmConsolidadoPI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_CONSOLIDADO_PI_LN().prd_save_version_pi(oGenmConsolidadoPI);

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
    }
}
