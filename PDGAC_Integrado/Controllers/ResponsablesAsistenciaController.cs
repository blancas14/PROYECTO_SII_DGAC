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
    public class ResponsablesAsistenciaController : baseController
    {
        public ActionResult Index()
        {
            var lGenmCoordinacionTecnica = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(0);

            ViewBag.Coordinaciones = lGenmCoordinacionTecnica;

            return View();
        }

        public ActionResult ListarResponsables(string NOMBRE_PERSONAL = "", int ID_COORDINACION_TECNICA = 0, int page = 0, int pageSize = 10)
        {
            var lGenmResponsableAsistencia = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_pagina_responsable_asistencia(new T_GENM_RESPONSABLE_ASISTENCIA
            {
                NOMBRE_PERSONAL = NOMBRE_PERSONAL,
                ID_COORDINACION_TECNICA = ID_COORDINACION_TECNICA,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lGenmResponsableAsistencia.Count == 0 ? 0 : lGenmResponsableAsistencia[0].TotalVirtual;

            return Json(new { data = lGenmResponsableAsistencia, total = total });
        }

        public JsonResult ListarCoordinaciones(int ID_DIRECCION_MTC = 0)
        {
            try
            {
                return Json(new
                {

                    rpta = true,
                    l_T_GENM_COORDINACION_TECNCIA = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(ID_DIRECCION_MTC)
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

        public JsonResult ListarTrabajadores(int ID_COORDINACION_TECNICA = 0)
        {
            try
            {
                return Json(new
                {

                    rpta = true,
                    l_T_GENM_TRABAJADOR = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_select_trabajador(ID_COORDINACION_TECNICA)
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

        public ActionResult Trabajadores(int ID_COORDINACION_TECNICA = 0) 
        {
            var lGenmTrabajadores = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_select_trabajador(ID_COORDINACION_TECNICA);

            return PartialView(lGenmTrabajadores);
        }

        public ActionResult ResponsableAsistencia(int ID_RESPONSABLE_ASISTENCIA = 0)
        {
            var oGenmResponsableAsistencia = new T_GENM_RESPONSABLE_ASISTENCIA();
            var lGenmDireccionMTC = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc();
            var lGenmCoordinacionTecnica = new List<T_GENM_COORDINACION_TECNICA>();
            var lGenmTrabajadores = new List<T_GENM_TRABAJADOR>();

            if (ID_RESPONSABLE_ASISTENCIA != 0)
            {
                oGenmResponsableAsistencia = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_obtener_responsable_asistencia(ID_RESPONSABLE_ASISTENCIA);

                if (oGenmResponsableAsistencia == null)
                {
                    return HttpNotFound();
                }

                lGenmCoordinacionTecnica = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(oGenmResponsableAsistencia.ID_DIRECCION_MTC);
                lGenmTrabajadores = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_select_trabajador(oGenmResponsableAsistencia.ID_COORDINACION_TECNICA);
            }

            ViewBag.Direcciones = lGenmDireccionMTC;
            ViewBag.Coordinaciones = lGenmCoordinacionTecnica;
            ViewBag.Trabajadores = lGenmTrabajadores;
            
            return PartialView(oGenmResponsableAsistencia);
        }

        public ActionResult SaveResponsableAsistencia(T_GENM_RESPONSABLE_ASISTENCIA oGenmResponsableAsistencia)
        {
            var valido = TryUpdateModel<T_GENM_RESPONSABLE_ASISTENCIA>(oGenmResponsableAsistencia);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if (oGenmResponsableAsistencia.ID_RESPONSABLE_ASISTENCIA.ToString() == Variables.ValorFalso)
                    {
                        oGenmResponsableAsistencia.FEC_REG = Variables.FechaHoy;
                        oGenmResponsableAsistencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_inserta_responsable_asistencia(oGenmResponsableAsistencia);
                    }
                    else
                    {
                        oGenmResponsableAsistencia.FEC_ACT = Variables.FechaHoy;
                        oGenmResponsableAsistencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_RESPONSABLE_ASISTENCIA_LN().prd_modifica_responsable_asistencia(oGenmResponsableAsistencia);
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
