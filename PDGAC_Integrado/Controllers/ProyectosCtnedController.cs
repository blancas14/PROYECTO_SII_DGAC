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
using PDGAC_Integrado.Models;
using System.Xml.Linq;
using System.Web.Script.Serialization;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class ProyectosCtnedController : baseController
    {
        public ActionResult IndexPrioridad()
        {
            return View();
        }

        public ActionResult GetPrioridades(string DESCRIPCION = "", int page = 0, int pageSize = 10)
        {
            var prioridades = new T_GENM_PROYECTO_CTNED_LN().prd_pagina_prioridad_ctned(new T_MAE_PRIORIDAD_CTNED
            {
                DESCRIPCION = DESCRIPCION,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = prioridades, total = (prioridades.Count == 0 ? 0 : prioridades[0].TotalVirtual) });
        }

        public ActionResult Prioridad(int ID_PRIORIDAD_CTNED = 0)
        {
            var prioridad = new T_MAE_PRIORIDAD_CTNED();

            if (ID_PRIORIDAD_CTNED != 0)
            {
                prioridad = new T_GENM_PROYECTO_CTNED_LN().prd_obtener_prioridad_ctned(ID_PRIORIDAD_CTNED);

                if (prioridad == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(prioridad);
        }

        public ActionResult SavePrioridad(T_MAE_PRIORIDAD_CTNED objPrioridad)
        {
            var valido = TryUpdateModel<T_MAE_PRIORIDAD_CTNED>(objPrioridad);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (objPrioridad.ID_PRIORIDAD_CTNED.ToString() == Variables.ValorFalso)
                    {
                        objPrioridad.FEC_REG = Variables.FechaHoy;
                        objPrioridad.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_prioridad_ctned(objPrioridad);
                    }
                    else
                    {
                        objPrioridad.FEC_ACT = Variables.FechaHoy;
                        objPrioridad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CTNED_LN().prd_modifica_prioridad_ctned(objPrioridad);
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
            var prioridades = new T_GENM_PROYECTO_CTNED_LN().prd_select_prioridad_ctned();

            ViewBag.Prioridades = prioridades;

            return View();
        }

        public ActionResult GetProyectos(string TITULO = "", int ID_PRIORIDAD_CTNED = 0, bool FLG_ESTADO = false, int page = 0, int pageSize = 10)
        {
            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

            var proyectos = new T_GENM_PROYECTO_CTNED_LN().prd_pagina_proyecto_ctned(new T_GENM_PROYECTO_CTNED
            {
                TITULO = TITULO,
                ID_PRIORIDAD_CTNED = ID_PRIORIDAD_CTNED,
                FLG_ESTADO = FLG_ESTADO,
                ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador),
                ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = proyectos, total = (proyectos.Count == 0 ? 0 : proyectos[0].TotalVirtual) });
        }

        public ActionResult Proyecto(int ID_PROYECTO_CTNED = 0)
        {
            var oGenmProyectoCtned = new T_GENM_PROYECTO_CTNED();
            var prioridades = new T_GENM_PROYECTO_CTNED_LN().prd_select_prioridad_ctned();
            var tipos = new List<string> { "general" };

            if (ID_PROYECTO_CTNED != 0)
            {
                oGenmProyectoCtned = new T_GENM_PROYECTO_CTNED_LN().prd_obtener_proyecto_ctned(ID_PROYECTO_CTNED);
                var recursos = new T_GENM_PROYECTO_CTNED_LN().prd_select_recurso_ctned(ID_PROYECTO_CTNED);

                if (oGenmProyectoCtned == null)
                {
                    return HttpNotFound();
                }

                var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
                var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

                if (!(oGenmProyectoCtned.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && recurso.TIPO == "autor")))
                {
                    ViewBag.Tipo = recurso.TIPO;

                    return PartialView("VerProyecto", oGenmProyectoCtned);
                } 
            }

            ViewBag.Prioridades = prioridades;
            ViewBag.Tipos = tipos;

            return PartialView(oGenmProyectoCtned);
        }

        public ActionResult SaveProyecto(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            var valido = TryUpdateModel<T_GENM_PROYECTO_CTNED>(oGenmProyectoCtned);

             Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oGenmProyectoCtned.ID_PROYECTO_CTNED.ToString() == Variables.ValorFalso)
                    {
                        oGenmProyectoCtned.FEC_REG = Variables.FechaHoy;
                        oGenmProyectoCtned.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_proyecto_ctned(oGenmProyectoCtned);
                    }
                    else
                    {
                        oGenmProyectoCtned.FEC_ACT = Variables.FechaHoy;
                        oGenmProyectoCtned.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CTNED_LN().prd_modifica_proyecto_ctned(oGenmProyectoCtned);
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
                    l_T_MAE_AERODROMO = new T_GENM_PROYECTO_CTNED_LN().prd_select_aerodromo(ID_DEPARTAMENTO.PadLeft(2, '0'))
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
                    l_T_GENM_PERSONA_JURIDICA = new T_GENM_PROYECTO_CTNED_LN().prd_select_explotador_aerodromo(ID_AERODROMO)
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

        // temporal modificar un proyecto tiene mas de una leccion
        //public ActionResult SaveLeccionProyecto(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        //{
        //    Dictionary<string, object> result = new Dictionary<string, object>();

        //    oGenmProyectoCtned.FEC_ACT = Variables.FechaHoy;
        //    oGenmProyectoCtned.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

        //    result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_leccion_ctned(oGenmProyectoCtned);

        //    return Json(result);
        //}

        public ActionResult SaveVersion(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            oGenmProyectoCtned.FEC_ACT = Variables.FechaHoy;
            oGenmProyectoCtned.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_version_ctned(oGenmProyectoCtned);

            return Json(result);
        }

        public ActionResult CheckVersion(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            oGenmProyectoCtned.FEC_ACT = Variables.FechaHoy;
            oGenmProyectoCtned.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            result = new T_GENM_PROYECTO_CTNED_LN().prd_check_version_ctned(oGenmProyectoCtned);

            return Json(result);
        }

        public ActionResult CopiarProyecto(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            oGenmProyectoCtned.FEC_REG = Variables.FechaHoy;
            oGenmProyectoCtned.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            result = new T_GENM_PROYECTO_CTNED_LN().prd_copiar_proyecto_ctned(oGenmProyectoCtned);

            return Json(result);
        }

        public ActionResult Actividades(int ID_PROYECTO_CTNED = 0, int VERSION = 1)
        {
            var oGenmProyectoCtned = new T_GENM_PROYECTO_CTNED_LN().prd_obtener_proyecto_ctned(ID_PROYECTO_CTNED);
            var recursos = new T_GENM_PROYECTO_CTNED_LN().prd_select_recurso_ctned(ID_PROYECTO_CTNED);

            if (oGenmProyectoCtned == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            oGenmProyectoCtned.H_VERSION = VERSION;
            oGenmProyectoCtned.TIPO_RECURSO = recurso.TIPO;

            ViewBag.Recursos = recursos;

            if (oGenmProyectoCtned.VERSION != VERSION || !(oGenmProyectoCtned.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor"))))
            {
                return View("VerActividades", oGenmProyectoCtned);
            }

            var staff = (
                from recur in recursos
                select new
                {
                    key = recur.ID_RECURSO_CTNED,
                    label = recur.LOGIN
                }).ToArray();
            ViewBag.Staff = new JavaScriptSerializer().Serialize(staff);
            
            return View(oGenmProyectoCtned);
        }

        public JsonResult GetActividades(int ID_PROYECTO_CTNED = 0, int VERSION = 1)
        {
            var actividades = new T_GENM_PROYECTO_CTNED_LN().prd_select_actividad_ctned(ID_PROYECTO_CTNED, VERSION);
            var enlaces = new T_GENM_PROYECTO_CTNED_LN().prd_select_enlace_ctned(ID_PROYECTO_CTNED);

            var jsonData = new
            {
                data = (
                    from actividad in actividades
                    select new
                    {
                        id = actividad.ID_ACTIVIDAD_CTNED,
                        text = actividad.DESCRIPCION,
                        start_date = actividad.FECHA_INICIO.ToString("dd-MM-yyyy"),
                        duration = actividad.DURACION,
                        order = actividad.ORDENADOR,
                        progress = actividad.PROGRESO,
                        open = true,
                        parent = actividad.P_ID_ACTIVIDAD_CTNED,
                        type = (actividad.TIPO != null) ? actividad.TIPO : string.Empty,
                        owner_id = actividad.ID_RECURSO_CTNED
                    }
                ).ToArray(),
                links = (
                    from enlace in enlaces
                    select new
                    {
                        id = enlace.ID_ENLACE_CTNED,
                        source = enlace.ID_ACTIVIDAD_ORIGEN_CTNED,
                        target = enlace.ID_ACTIVIDAD_DESTINO_CTNED,
                        type = enlace.TIPO
                    }
                ).ToArray()
            };

            return new JsonResult { Data = jsonData, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }

        public ActionResult SaveActividad(FormCollection form, int ID_PROYECTO_CTNED)
        {
            var dataActions = CtnedRequest.Parse(form, Request.QueryString["gantt_mode"]);

            try
            {
                foreach (var ctnedData in dataActions)
                {
                    switch (ctnedData.Mode)
                    {
                        case CtnedMode.Tasks:
                            UpdateTasks(ctnedData, ID_PROYECTO_CTNED);
                            break;
                        case CtnedMode.Links:
                            UpdateLinks(ctnedData, ID_PROYECTO_CTNED);
                            break;
                    }
                }
            }
            catch
            {
                // return error to client if something went wrong
                dataActions.ForEach(g => { g.Action = CtnedAction.Error; });
            }

            return CtnedRespose(dataActions);
        }

        private void UpdateTasks(CtnedRequest ctnedData, int ID_PROYECTO_CTNED)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            switch (ctnedData.Action)
            {
                case CtnedAction.Inserted:
                    // add new ctned task entity
                    ctnedData.UpdatedTask.ID_PROYECTO_CTNED = ID_PROYECTO_CTNED;
                    ctnedData.UpdatedTask.FEC_REG = Variables.FechaHoy;
                    ctnedData.UpdatedTask.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_actividad_ctned(ctnedData.UpdatedTask);
                    if (Convert.ToBoolean(result["flag"]))
                    {
                        ctnedData.UpdatedTask.ID_ACTIVIDAD_CTNED = Convert.ToInt32(result["message"].ToString());
                    }
                    break;
                case CtnedAction.Deleted:
                    // remove ctned tasks
                    var actividad = new T_GENM_ACTIVIDAD_CTNED()
                    {
                        ID_ACTIVIDAD_CTNED = (int)ctnedData.SourceId,
                        FEC_ACT = Variables.FechaHoy,
                        ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO
                    };
                    result = new T_GENM_PROYECTO_CTNED_LN().prd_elimina_actividad_ctned(actividad);
                    break;
                case CtnedAction.Updated:
                    // update ctned task
                    ctnedData.UpdatedTask.FEC_ACT = Variables.FechaHoy;
                    ctnedData.UpdatedTask.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CTNED_LN().prd_modifica_actividad_ctned(ctnedData.UpdatedTask);
                    break;
                case CtnedAction.Order:
                    // order ctned task
                    ctnedData.UpdatedTask.FEC_ACT = Variables.FechaHoy;
                    ctnedData.UpdatedTask.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CTNED_LN().prd_ordena_actividad_ctned(ctnedData.UpdatedTask);
                    break;
                default:
                    ctnedData.Action = CtnedAction.Error;
                    break;
            }
        }

        private void UpdateLinks(CtnedRequest ctnedData, int ID_PROYECTO_CTNED)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            switch (ctnedData.Action)
            {
                case CtnedAction.Inserted:
                    // add new ctned link
                    ctnedData.UpdatedLink.ID_PROYECTO_CTNED = ID_PROYECTO_CTNED;
                    ctnedData.UpdatedLink.FEC_REG = Variables.FechaHoy;
                    ctnedData.UpdatedLink.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_enlace_ctned(ctnedData.UpdatedLink);
                    if (Convert.ToBoolean(result["flag"]))
                    {
                        ctnedData.UpdatedLink.ID_ENLACE_CTNED = Convert.ToInt32(result["message"].ToString());
                    }
                    break;
                case CtnedAction.Deleted:
                    // remove ctned link
                    var enlace = new T_GENM_ENLACE_CTNED()
                    {
                        ID_ENLACE_CTNED = (int)ctnedData.SourceId,
                        FEC_ACT = Variables.FechaHoy,
                        ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO
                    };
                    result = new T_GENM_PROYECTO_CTNED_LN().prd_elimina_enlace_ctned(enlace);
                    break;
                case CtnedAction.Updated:
                    // update ctned link
                    ctnedData.UpdatedLink.FEC_ACT = Variables.FechaHoy;
                    ctnedData.UpdatedLink.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PROYECTO_CTNED_LN().prd_modifica_enlace_ctned(ctnedData.UpdatedLink);
                    break;
                default:
                    ctnedData.Action = CtnedAction.Error;
                    break;
            }
        }

        private ContentResult CtnedRespose(List<CtnedRequest> ctnedDataCollection)
        {
            var actions = new List<XElement>();
            foreach (var ctnedData in ctnedDataCollection)
            {
                var action = new XElement("action");
                action.SetAttributeValue("type", ctnedData.Action.ToString().ToLower());
                action.SetAttributeValue("sid", ctnedData.SourceId);
                action.SetAttributeValue("tid", (ctnedData.Action != CtnedAction.Inserted) ? ctnedData.SourceId :
                    (ctnedData.Mode == CtnedMode.Tasks) ? ctnedData.UpdatedTask.ID_ACTIVIDAD_CTNED : ctnedData.UpdatedLink.ID_ENLACE_CTNED);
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
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaProyectoCtned"];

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

        public ActionResult Archivos(int ID_PROYECTO_CTNED = 0)
        {
            var oGenmProyectoCtned = new T_GENM_PROYECTO_CTNED_LN().prd_obtener_proyecto_ctned(ID_PROYECTO_CTNED);
            var recursos = new T_GENM_PROYECTO_CTNED_LN().prd_select_recurso_ctned(ID_PROYECTO_CTNED);

            if (oGenmProyectoCtned == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            if (!(oGenmProyectoCtned.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor"))))
            {
                ViewBag.Tipo = recurso.TIPO;

                return PartialView("VerArchivos", oGenmProyectoCtned);
            }

            return PartialView(oGenmProyectoCtned);
        }

        public ActionResult GetArchivos(string tipo, int id = 0, int page = 0, int pageSize = 10)
        {
            var archivos = new T_GENM_PROYECTO_CTNED_LN().prd_pagina_archivo_ctned(new T_GENM_ARCHIVO_CTNED
            {
                ID_ELEMENTO_CTNED = id,
                TIPO = tipo,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = archivos, total = (archivos.Count == 0 ? 0 : archivos[0].TotalVirtual) });
        }

        public ActionResult SaveArchivo(HttpPostedFileBase fileUpload, int id, string tipo)
        {
            var oGenmArchivoCtned = new T_GENM_ARCHIVO_CTNED();
            oGenmArchivoCtned.ID_ELEMENTO_CTNED = id;
            oGenmArchivoCtned.TIPO = tipo;
            oGenmArchivoCtned.FEC_REG = Variables.FechaHoy;
            oGenmArchivoCtned.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            oGenmArchivoCtned.NOMBRE = Path.GetFileName(fileUpload.FileName);
            oGenmArchivoCtned.IDENTIFICADOR = Guid.NewGuid().ToString() + Path.GetExtension(fileUpload.FileName).ToLower();
            oGenmArchivoCtned.DESCRIPCION = fileUpload.ContentLength + "bytes; " + fileUpload.ContentType + "; " + Path.GetExtension(fileUpload.FileName); 

            var message = "";
            if (!SaveArchivoFisico(fileUpload, oGenmArchivoCtned.IDENTIFICADOR, out message))
            {
                return Json("");
            }

            Dictionary<string, object> result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_archivo_ctned(oGenmArchivoCtned);

            return Json("");
        }

        public ActionResult DonwloadArchivo(string uid, string filename)
        {
            if (!string.IsNullOrWhiteSpace(uid))
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaProyectoCtned"];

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
            var oGenmArchivoCtned = new T_GENM_ARCHIVO_CTNED();
            oGenmArchivoCtned.ID_ARCHIVO_CTNED = id;
            oGenmArchivoCtned.FEC_ACT = Variables.FechaHoy;
            oGenmArchivoCtned.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            Dictionary<string, object> result = new T_GENM_PROYECTO_CTNED_LN().prd_elimina_archivo_ctned(oGenmArchivoCtned);

            return Json("");
        }

        public ActionResult Recursos(int ID_PROYECTO_CTNED = 0)
        {
            var oGenmProyectoCtned = new T_GENM_PROYECTO_CTNED_LN().prd_obtener_proyecto_ctned(ID_PROYECTO_CTNED);
            var recursos = new T_GENM_PROYECTO_CTNED_LN().prd_select_recurso_ctned(ID_PROYECTO_CTNED);

            if (oGenmProyectoCtned == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            if (!(oGenmProyectoCtned.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && recurso.TIPO == "autor")))
            {
                ViewBag.Tipo = recurso.TIPO;

                return PartialView("VerRecursos", oGenmProyectoCtned);
            }

            ViewBag.Trabajadores = new T_GENM_CONSOLIDADO_PI_LN().prd_select_trabajador();
            ViewBag.Tipos = new List<string> { "autor", "editor", "observador", "evaluador" };

            return PartialView(oGenmProyectoCtned);
        }

        public ActionResult GetRecursos(int ID_PROYECTO_CTNED = 0, int page = 0, int pageSize = 10)
        {
            var recursos = new T_GENM_PROYECTO_CTNED_LN().prd_pagina_recurso_ctned(new T_GENM_RECURSO_CTNED
            {
                ID_PROYECTO_CTNED = ID_PROYECTO_CTNED,
                Pagina = page,
                CantRegxPag = pageSize
            });

            return Json(new { data = recursos, total = (recursos.Count == 0 ? 0 : recursos[0].TotalVirtual) });
        }

        public ActionResult SaveRecurso(T_GENM_RECURSO_CTNED oGenmRecursoCtned)
        {
            var valido = TryUpdateModel<T_GENM_RECURSO_CTNED>(oGenmRecursoCtned);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oGenmRecursoCtned.ID_RECURSO_CTNED.ToString() == Variables.ValorFalso)
                    {
                        oGenmRecursoCtned.FEC_REG = Variables.FechaHoy;
                        oGenmRecursoCtned.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_recurso_ctned(oGenmRecursoCtned);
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
            var oGenmRecursoCtned = new T_GENM_RECURSO_CTNED();
            oGenmRecursoCtned.ID_RECURSO_CTNED = id;
            oGenmRecursoCtned.FEC_ACT = Variables.FechaHoy;
            oGenmRecursoCtned.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            Dictionary<string, object> result = new T_GENM_PROYECTO_CTNED_LN().prd_elimina_recurso_ctned(oGenmRecursoCtned);

            return Json("");
        }

        public ActionResult LeccionesAprendidas(int ID_PROYECTO_CTNED = 0)
        {
            var oGenmProyectoCtned = new T_GENM_PROYECTO_CTNED_LN().prd_obtener_proyecto_ctned(ID_PROYECTO_CTNED);
            var recursos = new T_GENM_PROYECTO_CTNED_LN().prd_select_recurso_ctned(ID_PROYECTO_CTNED);

            if (oGenmProyectoCtned == null)
            {
                return HttpNotFound();
            }

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            var recurso = recursos.SingleOrDefault(o => o.ID_TRABAJADOR == Convert.ToInt32(Id_Trabajador));

            oGenmProyectoCtned.TIPO_RECURSO = recurso.TIPO;

            //if (!(oGenmProyectoCtned.ID_USUARIO_REG == VariablesWeb.oT_Genm_Usuario.ID_USUARIO || (recurso != null && (recurso.TIPO == "autor" || recurso.TIPO == "editor"))))
            //{
            //    return View("VerLeccionesAprendidas", oGenmProyectoCtned);
            //}

            return View(oGenmProyectoCtned);
        }

        public ActionResult GetLeccionesAprendidas(int ID_PROYECTO_CTNED = 0)
        {
            var lecciones = new T_GENM_PROYECTO_CTNED_LN().prd_select_leccion_ctned(ID_PROYECTO_CTNED);
            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

            ViewBag.IdTrabajador = Id_Trabajador;

            return PartialView("_LeccionesAprendidas", lecciones);
        }

        public ActionResult LeccionAprendida(int ID_PROYECTO_CTNED = 0, int ID_LECCION_CTNED = 0)
        {
            var leccion = new T_GENM_LECCION_CTNED(ID_PROYECTO_CTNED);

            if (ID_LECCION_CTNED != 0)
            {
                leccion = new T_GENM_PROYECTO_CTNED_LN().prd_obtener_leccion_ctned(ID_LECCION_CTNED);

                if (leccion == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(leccion);
        }

        public ActionResult SaveLeccionAprendida(T_GENM_LECCION_CTNED oGenmLeccionCtned)
        {
            var valido = TryUpdateModel<T_GENM_LECCION_CTNED>(oGenmLeccionCtned);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
                    oGenmLeccionCtned.ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador);

                    if (oGenmLeccionCtned.ID_LECCION_CTNED.ToString() == Variables.ValorFalso)
                    {
                        oGenmLeccionCtned.FEC_REG = Variables.FechaHoy;
                        oGenmLeccionCtned.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CTNED_LN().prd_inserta_leccion_ctned(oGenmLeccionCtned);
                    }
                    else
                    {
                        oGenmLeccionCtned.FEC_ACT = Variables.FechaHoy;
                        oGenmLeccionCtned.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PROYECTO_CTNED_LN().prd_modifica_leccion_ctned(oGenmLeccionCtned);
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
    }
}
