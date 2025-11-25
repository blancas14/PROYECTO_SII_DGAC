using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class PermisosAsistenciaController : baseController
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult IndexAutoriza()
        {
            return View();
        }

        public ActionResult IndexAdmin()
        {
            return View();
        }

        public ActionResult ListarPermisos(string FECHA_DESDE = "", string FECHA_HASTA = "", int page = 0, int pageSize = 10)
        {
            var lGenmPermisoAsistencia = new T_GENM_PERMISO_ASISTENCIA_LN().prd_pagina_permiso_asistencia(new T_GENM_PERMISO_ASISTENCIA
            {
                FECHA_DESDE = FECHA_DESDE,
                FECHA_HASTA = FECHA_HASTA,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGenmPermisoAsistencia.Count == 0 ? 0 : lGenmPermisoAsistencia[0].TotalVirtual;

            return Json(new { data = lGenmPermisoAsistencia, total = total });
        }

        public ActionResult ListarMisPermisos(string FECHA_DESDE = "", string FECHA_HASTA = "", int page = 0, int pageSize = 10)
        {
            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

            var lGenmPermisoAsistencia = new T_GENM_PERMISO_ASISTENCIA_LN().prd_pagina_mis_permiso_asistencia(new T_GENM_PERMISO_ASISTENCIA
            {
                ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador),
                FECHA_DESDE = FECHA_DESDE,
                FECHA_HASTA = FECHA_HASTA,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGenmPermisoAsistencia.Count == 0 ? 0 : lGenmPermisoAsistencia[0].TotalVirtual;

            return Json(new { data = lGenmPermisoAsistencia, total = total });
        }

        public ActionResult ListarBandejaAutoriza(string FECHA_DESDE = "", string FECHA_HASTA = "", int page = 0, int pageSize = 10)
        {
            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

            var lGenmPermisoAsistencia = new T_GENM_PERMISO_ASISTENCIA_LN().prd_pagina_bandeja_autoriza(new T_GENM_PERMISO_ASISTENCIA
            {
                ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador),
                FECHA_DESDE = FECHA_DESDE,
                FECHA_HASTA = FECHA_HASTA,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGenmPermisoAsistencia.Count == 0 ? 0 : lGenmPermisoAsistencia[0].TotalVirtual;

            return Json(new { data = lGenmPermisoAsistencia, total = total });
        }

        public ActionResult PermisoAsistencia()
        {
            var Id_Coordinacion_Tecnica = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);

            var oGenmPermisoAsistencia = new T_GENM_PERMISO_ASISTENCIA();
            var lGenmResponsableAsistencia = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_select_responsable_asistencia(Convert.ToInt32(Id_Coordinacion_Tecnica));
            var lMaePermisoAsistencia = new T_MAE_TIPO_PERMISO_ASISTENCIA_LN().prd_select_tipo_permiso();

            ViewBag.Responsables = lGenmResponsableAsistencia;
            ViewBag.TipoPermisos = lMaePermisoAsistencia;

            var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);
            oGenmPermisoAsistencia.SALDO_DIAS = new T_GENM_PERMISO_ASISTENCIA_LN().prd_obtener_saldo_dias(Convert.ToInt32(Id_Trabajador));

            return PartialView(oGenmPermisoAsistencia);
        }

        public ActionResult PermisoAsistenciaAutoriza(int ID_PERMISO_ASISTENCIA = 0)
        {
            var Id_Coordinacion_Tecnica = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);

            var oGenmPermisoAsistencia = new T_GENM_PERMISO_ASISTENCIA_LN().prd_obtener_permiso_asistencia(ID_PERMISO_ASISTENCIA);

            if (oGenmPermisoAsistencia == null)
            {
                return HttpNotFound();
            }

            return PartialView(oGenmPermisoAsistencia);
        }

        public ActionResult DonwloadArchivo(string filename)
        {
            if (!string.IsNullOrWhiteSpace(filename))
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPermisoAsistencia"];

                string Ruta_Documento = @"\\"
                                           + server
                                           + @"\"
                                           + carpeta
                                           + @"\"
                                           + filename;

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    var cd = new System.Net.Mime.ContentDisposition { FileName = filename, Inline = false };

                    Response.AppendHeader("Content-Disposition", cd.ToString());

                    return File(Ruta_Documento, GetMimeType(Path.GetExtension(filename)));
                }
            }

            return HttpNotFound();
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaPermisoAsistencia"];

                string RutaDocumento = @"\\" + server + @"\" + carpeta;

                if (!System.IO.Directory.Exists(RutaDocumento))
                {
                    System.IO.Directory.CreateDirectory(RutaDocumento);
                }

                var filename = Guid.NewGuid() + Path.GetExtension(Archivo.FileName).ToLower();

                RutaDocumento = RutaDocumento + @"\" + filename;

                Archivo.SaveAs(RutaDocumento);

                message = filename;

                return true;
            }
            catch (Exception)
            {
                message = "No se puede guardar el archivo vuelva a intentarlo.";
            }

            return false;
        }

        public ActionResult SavePermisoAsistencia(T_GENM_PERMISO_ASISTENCIA oGenmPermisoAsistencia)
        {
            var valido = TryUpdateModel<T_GENM_PERMISO_ASISTENCIA>(oGenmPermisoAsistencia);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    var Id_Trabajador = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey);

                    if (oGenmPermisoAsistencia.ID_PERMISO_ASISTENCIA.ToString() == Variables.ValorFalso)
                    {
                        var message = "";

                        if (oGenmPermisoAsistencia.File == null || SaveArchivoFisico(oGenmPermisoAsistencia.File, out message))
                        {
                            oGenmPermisoAsistencia.FEC_REG = Variables.FechaHoy;
                            oGenmPermisoAsistencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            oGenmPermisoAsistencia.ID_TRABAJADOR = Convert.ToInt32(Id_Trabajador);
                            oGenmPermisoAsistencia.ARCHIVO = message;
                            result = new T_GENM_PERMISO_ASISTENCIA_LN().prd_inserta_permiso_asistencia(oGenmPermisoAsistencia);
                        }
                        else
                        {
                            lista.Add("*", message);

                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        oGenmPermisoAsistencia.FEC_ACT = Variables.FechaHoy;
                        oGenmPermisoAsistencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PERMISO_ASISTENCIA_LN().prd_modifica_permiso_asistencia(oGenmPermisoAsistencia);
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

        public ActionResult CancelarPermisoAsistencia(T_GENM_PERMISO_ASISTENCIA oGenmPermisoAsistencia)
        {
            var valido = oGenmPermisoAsistencia.ID_PERMISO_ASISTENCIA != 0;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oGenmPermisoAsistencia.FEC_ACT = Variables.FechaHoy;
                    oGenmPermisoAsistencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PERMISO_ASISTENCIA_LN().prd_cancelar_permiso_asistencia(oGenmPermisoAsistencia);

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
            else
            {
                ModelState.Clear();
                ModelState.AddModelError("ID_PERMISO_ASISTENCIA", "Permiso no encontrado");
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CheckPermisoAsistencia(T_GENM_PERMISO_ASISTENCIA oGenmPermisoAsistencia)
        {
            var valido = oGenmPermisoAsistencia.ID_PERMISO_ASISTENCIA != 0;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oGenmPermisoAsistencia.FEC_ACT = Variables.FechaHoy;
                    oGenmPermisoAsistencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_PERMISO_ASISTENCIA_LN().prd_confirmar_permiso_asistencia(oGenmPermisoAsistencia);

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
            else
            {
                ModelState.Clear();
                ModelState.AddModelError("ID_PERMISO_ASISTENCIA", "Permiso no encontrado");
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VerPermisoAsistencia(int ID_PERMISO_ASISTENCIA = 0)
        {
            var Id_Coordinacion_Tecnica = CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);

            var oGenmPermisoAsistencia = new T_GENM_PERMISO_ASISTENCIA_LN().prd_obtener_permiso_asistencia(ID_PERMISO_ASISTENCIA);

            if (oGenmPermisoAsistencia == null)
            {
                return HttpNotFound();
            }

            return PartialView(oGenmPermisoAsistencia);
        }
    }
}
