using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Models;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class ProyectoChinController : baseController
    {
        public ActionResult IndexPrioridad()
        {
            return View();
        }

        public ActionResult GetPrioridades(string DESCRIPCION = "", int page = 0, int pageSize = 10)
        {
            var prioridades = new T_GENM_PROYECTO_CHIN_LN().prd_pagina_prioridad_gantt(new T_MAE_PRIORIDAD_GANTT
            {
                DESCRIPCION = DESCRIPCION,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = prioridades, total = (prioridades.Count == 0 ? 0 : prioridades[0].TotalVirtual) });
        }

        public ActionResult Prioridad(int ID_PRIORIDAD_GANTT = 0)
        {
            var prioridad = new T_MAE_PRIORIDAD_GANTT();

            if (ID_PRIORIDAD_GANTT != 0)
            {
                prioridad = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_prioridad_gantt(ID_PRIORIDAD_GANTT);

                if (prioridad == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(prioridad);
        }

        public ActionResult SavePrioridad(T_MAE_PRIORIDAD_GANTT objPrioridad)
        {
            var valido = TryUpdateModel<T_MAE_PRIORIDAD_GANTT>(objPrioridad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (objPrioridad.ID_PRIORIDAD_GANTT.ToString() == Variables.ValorFalso)
                    {
                        objPrioridad.FEC_REG = Variables.FechaHoy;
                        objPrioridad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_prioridad_gantt(objPrioridad);
                    }
                    else
                    {
                        objPrioridad.FEC_ACT = Variables.FechaHoy;
                        objPrioridad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_modifica_prioridad_gantt(objPrioridad);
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

        public ActionResult Index()
        {
            var prioridades = new T_GENM_PROYECTO_CHIN_LN().prd_select_prioridad_gantt();

            ViewBag.Prioridades = prioridades;

            return View();
        }

        public ActionResult GetProyectos(string TITULO = "", string CODIGO_OACI = "", int ID_PRIORIDAD_GANTT = 0, bool FLG_ESTADO = false, int page = 0, int pageSize = 10)
        {
            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

            var proyectos = new T_GENM_PROYECTO_CHIN_LN().prd_pagina_proyecto_gantt(new T_GENM_PROYECTO_GANTT
            {
                TITULO = TITULO,
                CODIGO_OACI = CODIGO_OACI,
                ID_PRIORIDAD_GANTT = ID_PRIORIDAD_GANTT,
                FLG_ESTADO = FLG_ESTADO,
                ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador),
                ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = proyectos, total = (proyectos.Count == 0 ? 0 : proyectos[0].TotalVirtual) });
        }

        public ActionResult Proyecto(int ID_PROYECTO_GANTT = 0)
        {
            var oGenmProyectoGantt = new T_GENM_PROYECTO_GANTT();
            var prioridades = new T_GENM_PROYECTO_CHIN_LN().prd_select_prioridad_gantt();
            var tipos = new List<string> { "general", "infraestructura" };

            if (ID_PROYECTO_GANTT != 0)
            {
                oGenmProyectoGantt = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_proyecto_gantt(ID_PROYECTO_GANTT);
                var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_select_recurso_gantt(ID_PROYECTO_GANTT);

                if (oGenmProyectoGantt == null)
                {
                    return HttpNotFound();
                }

                var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
                var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

                //if (!(oGenmProyectoGantt.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && recurso.TIPO == "autor")))
                if (recurso != null && recurso.TIPO != "autor")
                {
                    ViewBag.Tipo = recurso.TIPO;

                    return PartialView("VerProyecto", oGenmProyectoGantt);
                }

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(oGenmProyectoGantt.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(oGenmProyectoGantt.XPROVINCIA);
                ViewBag.ListaAerodromo = new T_GENM_PROYECTO_CHIN_LN().PRD_SELECT_OACI_BY_DEP(oGenmProyectoGantt.XDEPARTAMENTO);
            }
            else
            {

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();
                ViewBag.ListaAerodromo = new List<T_MAE_AERODROMO>();
            }

            ViewBag.Prioridades = prioridades;
            ViewBag.Tipos = tipos;

            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);


            return PartialView(oGenmProyectoGantt);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarAerodromo(string XDEPARTAMENTO)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_AERODROMO> l_MAE_AERODROMO = new List<T_MAE_AERODROMO>();

            try
            {
                l_MAE_AERODROMO = new T_GENM_PROYECTO_CHIN_LN().PRD_SELECT_OACI_BY_DEP(XDEPARTAMENTO);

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

            return Json(new
            {
                rpta = flag,
                message = message,
                l_MAE_AERODROMO = l_MAE_AERODROMO
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult SaveProyecto(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            var valido = TryUpdateModel<T_GENM_PROYECTO_GANTT>(oGenmProyectoGantt);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oGenmProyectoGantt.ID_PROYECTO_GANTT.ToString() == Variables.ValorFalso)
                    {
                        oGenmProyectoGantt.FEC_REG = Variables.FechaHoy;
                        oGenmProyectoGantt.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_proyecto_gantt(oGenmProyectoGantt);
                    }
                    else
                    {
                        oGenmProyectoGantt.FEC_ACT = Variables.FechaHoy;
                        oGenmProyectoGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_modifica_proyecto_gantt(oGenmProyectoGantt);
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

        public JsonResult GetAerodromos(string ID_DEPARTAMENTO = "")
        {
            try
            {
                return Json(new
                {

                    rpta = true,
                    l_T_MAE_AERODROMO = new T_GENM_PROYECTO_CHIN_LN().prd_select_aerodromo(ID_DEPARTAMENTO.PadLeft(2, '0'))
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

        public JsonResult GetExplotadorAerodromos(int ID_AERODROMO = 0)
        {
            try
            {
                return Json(new
                {

                    rpta = true,
                    l_T_GENM_PERSONA_JURIDICA = new T_GENM_PROYECTO_CHIN_LN().prd_select_explotador_aerodromo(ID_AERODROMO)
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

        public ActionResult ProyectoInfraestructura(int ID_PROYECTO_INFRA_GANTT = 0, int ID_PROYECTO_GANTT = 0)
        {
            var oGenmProyectoInfraGantt = new T_GENM_PROYECTO_INFRA_GANTT(ID_PROYECTO_GANTT);
            var departamentos = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            var aerodromos = new List<T_MAE_AERODROMO>();
            var explotadores = new List<T_GENM_PERSONA_JURIDICA>();

            if (ID_PROYECTO_INFRA_GANTT != 0)
            {
                oGenmProyectoInfraGantt = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_proyecto_infra_gantt(ID_PROYECTO_INFRA_GANTT);
                var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_select_recurso_gantt(oGenmProyectoInfraGantt.ID_PROYECTO_GANTT);

                if (oGenmProyectoInfraGantt == null)
                {
                    return HttpNotFound();
                }

                var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
                var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

                aerodromos = new T_GENM_PROYECTO_CHIN_LN().prd_select_aerodromo(oGenmProyectoInfraGantt.ID_DEPARTAMENTO);
                explotadores = new T_GENM_PROYECTO_CHIN_LN().prd_select_explotador_aerodromo(oGenmProyectoInfraGantt.ID_AERODROMO);

                oGenmProyectoInfraGantt.ID_DEPARTAMENTO = oGenmProyectoInfraGantt.ID_DEPARTAMENTO.TrimStart('0');

                //if (!(oGenmProyectoInfraGantt.oGenmProyectoGantt.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && recurso.TIPO == "autor")))
                if (recurso != null && recurso.TIPO != "autor")
                {
                    ViewBag.Tipo = recurso.TIPO;

                    return PartialView("VerProyectoInfraestructura", oGenmProyectoInfraGantt);
                }
            }

            ViewBag.Departamentos = departamentos;
            ViewBag.Aerodromos = aerodromos;
            ViewBag.Explotadores = explotadores;

            return PartialView(oGenmProyectoInfraGantt);
        }

        public ActionResult SaveProyectoInfraestructura(T_GENM_PROYECTO_INFRA_GANTT oGenmProyectoInfraGantt)
        {
            var valido = TryUpdateModel<T_GENM_PROYECTO_INFRA_GANTT>(oGenmProyectoInfraGantt);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oGenmProyectoInfraGantt.ID_DEPARTAMENTO = oGenmProyectoInfraGantt.ID_DEPARTAMENTO.PadLeft(2, '0');

                    if (oGenmProyectoInfraGantt.ID_PROYECTO_INFRA_GANTT.ToString() == Variables.ValorFalso)
                    {
                        oGenmProyectoInfraGantt.FEC_REG = Variables.FechaHoy;
                        oGenmProyectoInfraGantt.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_proyecto_infra_gantt(oGenmProyectoInfraGantt);
                    }
                    else
                    {
                        oGenmProyectoInfraGantt.FEC_ACT = Variables.FechaHoy;
                        oGenmProyectoInfraGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_modifica_proyecto_gantt(oGenmProyectoInfraGantt);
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

        // temporal modificar un proyecto tiene mas de una leccion
        //public ActionResult SaveLeccionProyecto(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        //{
        //    Dictionary<string, object> result = new Dictionary<string, object>();

        //    oGenmProyectoGantt.FEC_ACT = Variables.FechaHoy;
        //    oGenmProyectoGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

        //    result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_leccion_gantt(oGenmProyectoGantt);

        //    return Json(result);
        //}

        public ActionResult SaveVersion(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            oGenmProyectoGantt.FEC_ACT = Variables.FechaHoy;
            oGenmProyectoGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_version_gantt(oGenmProyectoGantt);

            return Json(result);
        }

        public ActionResult CheckVersion(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            oGenmProyectoGantt.FEC_ACT = Variables.FechaHoy;
            oGenmProyectoGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            result = new T_GENM_PROYECTO_CHIN_LN().prd_check_version_gantt(oGenmProyectoGantt);

            return Json(result);
        }

        public ActionResult CopiarProyecto(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            oGenmProyectoGantt.FEC_REG = Variables.FechaHoy;
            oGenmProyectoGantt.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            result = new T_GENM_PROYECTO_CHIN_LN().prd_copiar_proyecto_gantt(oGenmProyectoGantt);

            return Json(result);
        }

        public ActionResult Actividades(int ID_PROYECTO_GANTT = 0, int VERSION = 1)
        {
            var oGenmProyectoGantt = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_proyecto_gantt(ID_PROYECTO_GANTT);
            var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_select_recurso_gantt(ID_PROYECTO_GANTT);

            //Add PMO
            if(recursos != null)
            {
                recursos.Add(new T_GENM_RECURSO_GANTT()
                {
                    ID_RECURSO_GANTT = 9999999,
                    TRABAJADOR = "PMO",
                    LOGIN = "PMO",
                    TIPO = "Observador"
                });

                recursos = recursos.OrderBy(x => x.ID_RECURSO_GANTT).ToList();
            }
            
            if (oGenmProyectoGantt == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            oGenmProyectoGantt.H_VERSION = VERSION;
            oGenmProyectoGantt.TIPO_RECURSO = recurso.TIPO;

            ViewBag.Recursos = recursos;

            //if (oGenmProyectoGantt.VERSION != VERSION || !(oGenmProyectoGantt.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor"))))
            if (oGenmProyectoGantt.VERSION != VERSION || !(recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor")))
            {
                return View("VerActividades", oGenmProyectoGantt);
            }

            var staff = (
                from recur in recursos
                select new
                {
                    key = recur.ID_RECURSO_GANTT,
                    label = recur.LOGIN
                }).ToArray();
            ViewBag.Staff = new JavaScriptSerializer().Serialize(staff);

            return View(oGenmProyectoGantt);
        }

        public JsonResult GetActividades(int ID_PROYECTO_GANTT = 0, int VERSION = 1)
        {
            var actividades = new T_GENM_PROYECTO_CHIN_LN().prd_select_actividad_gantt(ID_PROYECTO_GANTT, VERSION);
            var enlaces = new T_GENM_PROYECTO_CHIN_LN().prd_select_enlace_gantt(ID_PROYECTO_GANTT);

            var jsonData = new
            {
                data = (
                    from actividad in actividades
                    select new
                    {
                        id = actividad.ID_ACTIVIDAD_GANTT,
                        text = actividad.DESCRIPCION,
                        start_date = actividad.FECHA_INICIO.ToString("dd-MM-yyyy"),
                        duration = actividad.DURACION,
                        order = actividad.ORDENADOR,
                        progress = actividad.PROGRESO,
                        open = true,
                        parent = actividad.P_ID_ACTIVIDAD_GANTT,
                        type = (actividad.TIPO != null) ? actividad.TIPO : string.Empty,
                        //owner_id = actividad.ID_RECURSO_GANTT
                        owner_id = actividad.STR_RECURSO_GANTT,

                        progressprog = actividad.PROGRESOPROG,
                        masignado = actividad.MONTO_ASIGNADO,
                        mprogramado = actividad.MONTO_PROGRAMADO,
                        mpagado = actividad.MONTO_PAGADO,
                        mreal = actividad.MONTO_REAL_AVAN

                    }
                ).ToArray(),
                links = (
                    from enlace in enlaces
                    select new
                    {
                        id = enlace.ID_ENLACE_GANTT,
                        source = enlace.ID_ACTIVIDAD_ORIGEN_GANTT,
                        target = enlace.ID_ACTIVIDAD_DESTINO_GANTT,
                        type = enlace.TIPO
                    }
                ).ToArray()
            };

            return new JsonResult { Data = jsonData, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public ActionResult SaveActividad(FormCollection form, int ID_PROYECTO_GANTT)
        {
            var dataActions = GanttRequestMain.Parse(form, Request.QueryString["gantt_mode"]);

            try
            {
                foreach (var ganttData in dataActions)
                {
                    switch (ganttData.ModeMain)
                    {
                        case GanttModeMain.Tasks:
                            UpdateTasks(ganttData, ID_PROYECTO_GANTT);
                            break;
                        case GanttModeMain.Links:
                            UpdateLinks(ganttData, ID_PROYECTO_GANTT);
                            break;
                    }
                }
            }
            catch
            {
                // return error to client if something went wrong
                dataActions.ForEach(g => { g.ActionMain = GanttActionMain.Error; });
            }

            return GanttRespose(dataActions);
        }

        private void UpdateTasks(GanttRequestMain ganttData, int ID_PROYECTO_GANTT)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            var xEleRecurso = new XElement("EmptyElement");

            switch (ganttData.ActionMain)
            {
                case GanttActionMain.Inserted:
                    // add new gantt task entity
                    ganttData.UpdatedTaskMain.ID_PROYECTO_GANTT = ID_PROYECTO_GANTT;
                    ganttData.UpdatedTaskMain.FEC_REG = Variables.FechaHoy;
                    ganttData.UpdatedTaskMain.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    //Serializamos en XML los Recursos

                    if (ganttData.UpdatedTaskMain.XID_RECURSO_GANTT != null)
                    {
                        List<T_GENM_ACTIVIDAD_GANTT> L_Recurso = new List<T_GENM_ACTIVIDAD_GANTT>();
                        foreach (var Recurso in ganttData.UpdatedTaskMain.XID_RECURSO_GANTT)
                        {
                            T_GENM_ACTIVIDAD_GANTT _Actividad_Recurso = new T_GENM_ACTIVIDAD_GANTT();
                            _Actividad_Recurso.ID_RECURSO_GANTT = Convert.ToInt32(Recurso);
                            L_Recurso.Add(_Actividad_Recurso);
                        }

                        xEleRecurso = new XElement("ROW",
                            from emp in L_Recurso
                            select new XElement("T_GENM_ACTIVIDAD_GANTT",
                                new XElement("ID_RECURSO_GANTT", emp.ID_RECURSO_GANTT)
                                ));
                    }


                    result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_actividad_gantt(ganttData.UpdatedTaskMain, xEleRecurso);
                    if (Convert.ToBoolean(result["flag"]))
                    {
                        ganttData.UpdatedTaskMain.ID_ACTIVIDAD_GANTT = Convert.ToInt32(result["message"].ToString());
                    }
                    break;
                case GanttActionMain.Deleted:
                    // remove gantt tasks
                    var actividad = new T_GENM_ACTIVIDAD_GANTT()
                    {
                        ID_ACTIVIDAD_GANTT = (int)ganttData.SourceIdMain,
                        FEC_ACT = Variables.FechaHoy,
                        ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO
                    };
                    result = new T_GENM_PROYECTO_CHIN_LN().prd_elimina_actividad_gantt(actividad);
                    break;
                case GanttActionMain.Updated:
                    // update gantt task
                    ganttData.UpdatedTaskMain.FEC_ACT = Variables.FechaHoy;
                    ganttData.UpdatedTaskMain.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    //Serializamos en XML los Recursos

                    

                    if (ganttData.UpdatedTaskMain.XID_RECURSO_GANTT != null)
                    {
                        List<T_GENM_ACTIVIDAD_GANTT> L_Recurso = new List<T_GENM_ACTIVIDAD_GANTT>();
                        foreach (var Recurso in ganttData.UpdatedTaskMain.XID_RECURSO_GANTT)
                        {
                            T_GENM_ACTIVIDAD_GANTT _Actividad_Recurso = new T_GENM_ACTIVIDAD_GANTT();

                            _Actividad_Recurso.ID_ACTIVIDAD_GANTT = Convert.ToInt32(ganttData.UpdatedTaskMain.ID_ACTIVIDAD_GANTT);
                            _Actividad_Recurso.ID_RECURSO_GANTT = Convert.ToInt32(Recurso);
                            L_Recurso.Add(_Actividad_Recurso);
                        }

                        xEleRecurso = new XElement("ROW",
                            from emp in L_Recurso
                            select new XElement("T_GENM_ACTIVIDAD_GANTT",
                                new XElement("ID_ACTIVIDAD_GANTT", emp.ID_ACTIVIDAD_GANTT),
                                new XElement("ID_RECURSO_GANTT", emp.ID_RECURSO_GANTT)
                                ));
                    }


                    result = new T_GENM_PROYECTO_CHIN_LN().prd_modifica_actividad_gantt(ganttData.UpdatedTaskMain, xEleRecurso);

                    break;
                case GanttActionMain.Order:
                    // order gantt task
                    ganttData.UpdatedTaskMain.FEC_ACT = Variables.FechaHoy;
                    ganttData.UpdatedTaskMain.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CHIN_LN().prd_ordena_actividad_gantt(ganttData.UpdatedTaskMain);
                    break;
                default:
                    ganttData.ActionMain = GanttActionMain.Error;
                    break;
            }
        }

        private void UpdateLinks(GanttRequestMain ganttData, int ID_PROYECTO_GANTT)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            switch (ganttData.ActionMain)
            {
                case GanttActionMain.Inserted:
                    // add new gantt link
                    ganttData.UpdatedLinkMain.ID_PROYECTO_GANTT = ID_PROYECTO_GANTT;
                    ganttData.UpdatedLinkMain.FEC_REG = Variables.FechaHoy;
                    ganttData.UpdatedLinkMain.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_enlace_gantt(ganttData.UpdatedLinkMain);
                    if (Convert.ToBoolean(result["flag"]))
                    {
                        ganttData.UpdatedLinkMain.ID_ENLACE_GANTT = Convert.ToInt32(result["message"].ToString());
                    }
                    break;
                case GanttActionMain.Deleted:
                    // remove gantt link
                    var enlace = new T_GENM_ENLACE_GANTT()
                    {
                        ID_ENLACE_GANTT = (int)ganttData.SourceIdMain,
                        FEC_ACT = Variables.FechaHoy,
                        ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO
                    };
                    result = new T_GENM_PROYECTO_CHIN_LN().prd_elimina_enlace_gantt(enlace);
                    break;
                case GanttActionMain.Updated:
                    // update gantt link
                    ganttData.UpdatedLinkMain.FEC_ACT = Variables.FechaHoy;
                    ganttData.UpdatedLinkMain.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CHIN_LN().prd_modifica_enlace_gantt(ganttData.UpdatedLinkMain);
                    break;
                default:
                    ganttData.ActionMain = GanttActionMain.Error;
                    break;
            }
        }

        private ContentResult GanttRespose(List<GanttRequestMain> ganttDataCollection)
        {
            var actions = new List<XElement>();
            foreach (var ganttData in ganttDataCollection)
            {
                var action = new XElement("action");
                action.SetAttributeValue("type", ganttData.ActionMain.ToString().ToLower());
                action.SetAttributeValue("sid", ganttData.SourceIdMain);
                action.SetAttributeValue("tid", (ganttData.ActionMain != GanttActionMain.Inserted) ? ganttData.SourceIdMain :
                    (ganttData.ModeMain == GanttModeMain.Tasks) ? ganttData.UpdatedTaskMain.ID_ACTIVIDAD_GANTT : ganttData.UpdatedLinkMain.ID_ENLACE_GANTT);
                actions.Add(action);
            }

            var data = new XDocument(new XElement("data", actions));
            data.Declaration = new XDeclaration("1.0", "utf-8", "true");
            return Content(data.ToString(), "text/xml");
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, string filename, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaProyectoChin"];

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

        public ActionResult Archivos(int ID_PROYECTO_GANTT = 0)
        {
            var oGenmProyectoGantt = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_proyecto_gantt(ID_PROYECTO_GANTT);
            var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_select_recurso_gantt(ID_PROYECTO_GANTT);

            if (oGenmProyectoGantt == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            //if (!(oGenmProyectoGantt.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor"))))
            if (!(recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor")))
            {
                ViewBag.Tipo = recurso.TIPO;

                return PartialView("VerArchivos", oGenmProyectoGantt);
            }

            return PartialView(oGenmProyectoGantt);
        }

        public ActionResult GetArchivos(string tipo, int id = 0, int page = 0, int pageSize = 10)
        {
            var archivos = new T_GENM_PROYECTO_CHIN_LN().prd_pagina_archivo_gantt(new T_GENM_ARCHIVO_GANTT
            {
                ID_ELEMENTO_GANTT = id,
                TIPO = tipo,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = archivos, total = (archivos.Count == 0 ? 0 : archivos[0].TotalVirtual) });
        }

        public ActionResult SaveArchivo(HttpPostedFileBase fileUpload, int id, string tipo)
        {
            var oGenmArchivoGantt = new T_GENM_ARCHIVO_GANTT();
            oGenmArchivoGantt.ID_ELEMENTO_GANTT = id;
            oGenmArchivoGantt.TIPO = tipo;
            oGenmArchivoGantt.FEC_REG = Variables.FechaHoy;
            oGenmArchivoGantt.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            oGenmArchivoGantt.NOMBRE = Path.GetFileName(fileUpload.FileName);
            oGenmArchivoGantt.IDENTIFICADOR = Guid.NewGuid().ToString() + Path.GetExtension(fileUpload.FileName).ToLower();
            oGenmArchivoGantt.DESCRIPCION = fileUpload.ContentLength + "bytes; " + fileUpload.ContentType + "; " + Path.GetExtension(fileUpload.FileName);

            var message = "";
            if (!SaveArchivoFisico(fileUpload, oGenmArchivoGantt.IDENTIFICADOR, out message))
            {
                return Json("");
            }

            Dictionary<string, object> result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_archivo_gantt(oGenmArchivoGantt);

            return Json("");
        }

        public ActionResult DonwloadArchivo(string uid, string filename)
        {
            if (!string.IsNullOrWhiteSpace(uid))
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaProyectoChin"];

                string Ruta_Documento = @"\\"
                                           + server
                                           + @"\"
                                           + carpeta
                                           + @"\"
                                           + uid;

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    var cd = new System.Net.Mime.ContentDisposition { FileName = filename, Inline = false };

                    Response.AppendHeader("Content-Disposition", cd.ToString());

                    return File(Ruta_Documento, GetMimeType(Path.GetExtension(filename)));
                }
            }

            return HttpNotFound();
        }

        public ActionResult EliminarArchivo(int id)
        {
            var oGenmArchivoGantt = new T_GENM_ARCHIVO_GANTT();
            oGenmArchivoGantt.ID_ARCHIVO_GANTT = id;
            oGenmArchivoGantt.FEC_ACT = Variables.FechaHoy;
            oGenmArchivoGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            Dictionary<string, object> result = new T_GENM_PROYECTO_CHIN_LN().prd_elimina_archivo_gantt(oGenmArchivoGantt);

            return Json("");
        }

        public ActionResult Recursos(int ID_PROYECTO_GANTT = 0)
        {
            var oGenmProyectoGantt = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_proyecto_gantt(ID_PROYECTO_GANTT);
            var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_select_recurso_gantt(ID_PROYECTO_GANTT);

            if (oGenmProyectoGantt == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            //if (!(oGenmProyectoGantt.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && recurso.TIPO == "autor")))
            if (recurso != null && recurso.TIPO != "autor")
            {
                ViewBag.Tipo = recurso.TIPO;

                return PartialView("VerRecursos", oGenmProyectoGantt);
            }

            ViewBag.Trabajadores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_trabajador();
            ViewBag.Tipos = new List<string> { "autor", "editor", "observador", "evaluador" };

            return PartialView(oGenmProyectoGantt);
        }

        public ActionResult GetRecursos(int ID_PROYECTO_GANTT = 0, int page = 0, int pageSize = 10)
        {
            var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_pagina_recurso_gantt(new T_GENM_RECURSO_GANTT
            {
                ID_PROYECTO_GANTT = ID_PROYECTO_GANTT,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = recursos, total = (recursos.Count == 0 ? 0 : recursos[0].TotalVirtual) });
        }

        public ActionResult SaveRecurso(T_GENM_RECURSO_GANTT oGenmRecursoGantt)
        {
            var valido = TryUpdateModel<T_GENM_RECURSO_GANTT>(oGenmRecursoGantt);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oGenmRecursoGantt.ID_RECURSO_GANTT.ToString() == Variables.ValorFalso)
                    {
                        oGenmRecursoGantt.FEC_REG = Variables.FechaHoy;
                        oGenmRecursoGantt.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_recurso_gantt(oGenmRecursoGantt);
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

        public ActionResult EliminarRecurso(int id)
        {
            var oGenmRecursoGantt = new T_GENM_RECURSO_GANTT();
            oGenmRecursoGantt.ID_RECURSO_GANTT = id;
            oGenmRecursoGantt.FEC_ACT = Variables.FechaHoy;
            oGenmRecursoGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            Dictionary<string, object> result = new T_GENM_PROYECTO_CHIN_LN().prd_elimina_recurso_gantt(oGenmRecursoGantt);

            return Json("");
        }

        public ActionResult LeccionesAprendidas(int ID_PROYECTO_GANTT = 0)
        {
            var oGenmProyectoGantt = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_proyecto_gantt(ID_PROYECTO_GANTT);
            var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_select_recurso_gantt(ID_PROYECTO_GANTT);

            if (oGenmProyectoGantt == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            oGenmProyectoGantt.TIPO_RECURSO = recurso.TIPO;

            //if (!(oGenmProyectoGantt.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor"))))
            //{
            //    return View("VerLeccionesAprendidas", oGenmProyectoGantt);
            //}

            return View(oGenmProyectoGantt);
        }

        public ActionResult GetLeccionesAprendidas(int ID_PROYECTO_GANTT = 0)
        {
            var lecciones = new T_GENM_PROYECTO_CHIN_LN().prd_select_leccion_gantt(ID_PROYECTO_GANTT);
            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

            ViewBag.IdTrabajador = Id_Trabajador;

            return PartialView("_LeccionesAprendidas", lecciones);
        }

        public ActionResult LeccionAprendida(int ID_PROYECTO_GANTT = 0, int ID_LECCION_GANTT = 0)
        {
            var leccion = new T_GENM_LECCION_GANTT(ID_PROYECTO_GANTT);

            if (ID_LECCION_GANTT != 0)
            {
                leccion = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_leccion_gantt(ID_LECCION_GANTT);

                if (leccion == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(leccion);
        }

        public ActionResult SaveLeccionAprendida(T_GENM_LECCION_GANTT oGenmLeccionGantt)
        {
            var valido = TryUpdateModel<T_GENM_LECCION_GANTT>(oGenmLeccionGantt);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    oGenmLeccionGantt.ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador);

                    if (oGenmLeccionGantt.ID_LECCION_GANTT.ToString() == Variables.ValorFalso)
                    {
                        oGenmLeccionGantt.FEC_REG = Variables.FechaHoy;
                        oGenmLeccionGantt.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_leccion_gantt(oGenmLeccionGantt);
                    }
                    else
                    {
                        oGenmLeccionGantt.FEC_ACT = Variables.FechaHoy;
                        oGenmLeccionGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CHIN_LN().prd_modifica_leccion_gantt(oGenmLeccionGantt);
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

        public ActionResult FileHelpMemory(int ID_PROYECTO_GANTT = 0)
        {
            var oGenmProyectoGantt = new T_GENM_PROYECTO_CHIN_LN().prd_obtener_proyecto_gantt(ID_PROYECTO_GANTT);
            var recursos = new T_GENM_PROYECTO_CHIN_LN().prd_select_recurso_gantt(ID_PROYECTO_GANTT);

            if (oGenmProyectoGantt == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            //if (!(oGenmProyectoGantt.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor"))))
            if (!(recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor")))
            {
                ViewBag.Tipo = recurso.TIPO;

                return PartialView("FileHelpMemories", oGenmProyectoGantt);
            }

            return PartialView(oGenmProyectoGantt);
        }

        public ActionResult GetFileMemory(string tipo, int id = 0, int page = 0, int pageSize = 10)
        {
            var archivos = new T_GENM_PROYECTO_CHIN_LN().prd_pagina_file_gantt(new T_GENM_ARCHIVO_GANTT
            {
                ID_ELEMENTO_GANTT = id,
                TIPO = tipo,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = archivos, total = (archivos.Count == 0 ? 0 : archivos[0].TotalVirtual) });
        }

        public ActionResult DonwloadFileMemory(string uid, string filename)
        {
            if (!string.IsNullOrWhiteSpace(uid))
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaProyectoChinHelpMemory"];

                string Ruta_Documento = @"\\"
                                           + server
                                           + @"\"
                                           + carpeta
                                           + @"\"
                                           + uid;

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    var cd = new System.Net.Mime.ContentDisposition { FileName = filename, Inline = false };

                    Response.AppendHeader("Content-Disposition", cd.ToString());

                    return File(Ruta_Documento, GetMimeType(Path.GetExtension(filename)));
                }
            }

            return HttpNotFound();
        }

        public ActionResult DeleteFileMemory(int id)
        {
            var oGenmArchivoGantt = new T_GENM_ARCHIVO_GANTT();
            oGenmArchivoGantt.ID_ARCHIVO_GANTT = id;
            oGenmArchivoGantt.FEC_ACT = Variables.FechaHoy;
            oGenmArchivoGantt.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            Dictionary<string, object> result = new T_GENM_PROYECTO_CHIN_LN().prd_elimina_file_gantt(oGenmArchivoGantt);

            return Json("");
        }

        public ActionResult SaveFileMemory(HttpPostedFileBase fileUpload, int id, string tipo)
        {
            var oGenmArchivoGantt = new T_GENM_ARCHIVO_GANTT();
            oGenmArchivoGantt.ID_ELEMENTO_GANTT = id;
            oGenmArchivoGantt.TIPO = tipo;
            oGenmArchivoGantt.FEC_REG = Variables.FechaHoy;
            oGenmArchivoGantt.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            oGenmArchivoGantt.NOMBRE = Path.GetFileName(fileUpload.FileName);
            oGenmArchivoGantt.IDENTIFICADOR = Guid.NewGuid().ToString() + Path.GetExtension(fileUpload.FileName).ToLower();
            oGenmArchivoGantt.DESCRIPCION = fileUpload.ContentLength + "bytes; " + fileUpload.ContentType + "; " + Path.GetExtension(fileUpload.FileName);

            var message = "";
            if (!SaveFileMemory_Server(fileUpload, oGenmArchivoGantt.IDENTIFICADOR, out message))
            {
                return Json("");
            }

            Dictionary<string, object> result = new T_GENM_PROYECTO_CHIN_LN().prd_inserta_file_gantt(oGenmArchivoGantt);

            return Json("");
        }

        public bool SaveFileMemory_Server(HttpPostedFileBase Archivo, string filename, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaProyectoChinHelpMemory"];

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


        public ActionResult DeleteProyect(int ID_PROYECTO_GANTT = 0)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            var valido = DataUtil.ObjectToInt32(ID_PROYECTO_GANTT) > 0 ? true : false;
            if (!valido) ModelState.AddModelError("*", "El ID del proyecto es incorrecto");

            if (valido)
            {
                try
                {
                    T_GENM_PROYECTO_GANTT Obj = new T_GENM_PROYECTO_GANTT();
                    Obj.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    Obj.FEC_ACT = Variables.FechaHoy;
                    Obj.ID_PROYECTO_GANTT = ID_PROYECTO_GANTT;

                    result = new T_GENM_PROYECTO_CHIN_LN().prd_Remove_Proyecto(Obj);
                   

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
