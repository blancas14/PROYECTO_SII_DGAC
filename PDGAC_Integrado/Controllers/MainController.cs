using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class MainController : baseController
    {
        public ActionResult Index()
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            bool FLG_RESPONSABLE = false;
            ViewBag.FECHA = DateTime.Now; ;
            ViewBag.FECHA = Variables.FechaHoy;

            ViewBag.FLG_USUARIO = oT_Genm_Usuario.FLAG_USUARIO_INTERNO;
            if (ViewBag.FLG_USUARIO == true)
            {
                ViewBag.XCOORDINACION_TECNICA = CShrapEncryption.DecryptString(oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey);
                ViewBag.XCARGO = CShrapEncryption.DecryptString(oT_Genm_Usuario.XCARGO, VariablesWeb.AuthKey);
                #region INDICADOR DE RESPONSABILIDAD EN EL AREA
                //INDICAMOS SI EXISTE UN RESPONSABLE PARA EL AREA
                T_GENM_TRABAJADOR o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(oT_Genm_Usuario.XID_TRABAJADOR);
                //List<T_GENM_RESPONSABLE_COORDI_TEC> Lista_Responsables = new T_GEND_DIRECCION_COORDINACION_LN().LISTA_RESPONSABLE_JEFATURA(o_Trabajador.XID_DIRECCION_COORDINACION);
                List<T_GENM_RESPONSABLE_COORDI_TEC> Lista_Responsables = new T_GEND_DIRECCION_COORDINACION_LN().LISTA_RESPONSABLE_JEFATURA(o_Trabajador.ID_DIRECCION_MTC_RRHH, o_Trabajador.ID_COORDINACION_TECNICA_RRHH);
                if (Lista_Responsables.Count() > 0)
                {
                    if(Lista_Responsables.Where(p => p.XID_TRABAJADOR == oT_Genm_Usuario.XID_TRABAJADOR).Count()>0)
                        ViewBag.FLAG_RESPONSABLE = !FLG_RESPONSABLE;
                    else
                        ViewBag.FLAG_RESPONSABLE = FLG_RESPONSABLE;

                    List<T_GEND_DIRECCION_COORDINACION> l_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION_LN().PRD_PAG_DIREC_COORDINACION_MTC(DataUtil.ObjectToInt32(o_Trabajador.ID_DIRECCION_MTC_RRHH).ToString(), DataUtil.ObjectToInt32(o_Trabajador.ID_COORDINACION_TECNICA_RRHH).ToString(), 1, 10);
                    ViewBag.XID_DIRECCION_COORDINACION = l_GEND_DIRECCION_COORDINACION.First().XID_DIRECCION_COORDINACION;
                }
                else
                    ViewBag.FLAG_RESPONSABLE = FLG_RESPONSABLE;
                #endregion

                ViewBag.FLG_VACACIONES = o_Trabajador.FLG_VACACIONES;
            }
            
            ViewBag.Main = true;

            return View();
        }

        public JsonResult ListarInformacion()
        {
            List<T_GENM_BANDEJA> l_GENM_INFORMACION = new T_GENM_BANDEJA_LN().prd_alerta_informacion_ct();
            return Json(new { l_GENM_INFORMACION = l_GENM_INFORMACION });
        }

        public JsonResult ListarInformacionInspector()
        {
            List<T_GENM_DATOS_INSPECCION_PA> l_GENM_INFORMACIONINSPECTOR = new T_GENM_DATOS_INSPECCION_PA_LN().prd_select_informacion_inspec();
            return Json(new { l_GENM_INFORMACIONINSPECTOR = l_GENM_INFORMACIONINSPECTOR });
        }
        
        public JsonResult ListarCursos(int page = 0, int pageSize = 10)
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            List<T_GENM_CAPACITACION_PERSONAL> l_T_GENM_CURSOS = new T_GENM_CAPACITACION_PERSONAL_LN().prd_pagina_cursos_personal(oT_Genm_Usuario.XID_TRABAJADOR, page, pageSize);
            return Json(new { l_T_GENM_CURSOS = l_T_GENM_CURSOS, pageSize = (l_T_GENM_CURSOS.Count == 0 ? 0 : l_T_GENM_CURSOS[0].TotalVirtual) });
        }
         
        public JsonResult ListarCursosHTML(int page = 0, int pageSize = 5)
        {
            StringBuilder String_Cursos = new StringBuilder();
            try
            {
                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                String_Cursos = new T_GENM_CAPACITACION_PERSONAL_LN().prd_pag_Last_capacitation(oT_Genm_Usuario.XID_TRABAJADOR, page, pageSize);
            }
            catch (Exception ex)
            {
                String_Cursos.Append(ex.Message.ToString());
            }
            return Json(new { String_Cursos = String_Cursos.ToString() });
        }

        public JsonResult ListarLicenciasHtml()
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            StringBuilder String_Licencias = new StringBuilder();
            try
            {
                String_Licencias = new T_GENM_LICENCIA_LN().prd_sel_pag_licenciaHTML(oT_Genm_Usuario.XID_PERSONAL_AERONAUTICO);
            }
            catch (Exception ex)
            {
                String_Licencias.Append(ex.Message.ToString());
            }

            return Json(new { String_Licencias = String_Licencias.ToString() });
        }

        public ActionResult Licencia(string xid_licencia = "")
        {
            if (VariablesWeb.oT_Genm_Usuario != null)
            {
                T_GENM_PERSONAL_AERONAUTICO OBJ = new T_GENM_LICENCIA_LN().PRD_MSELECT_DETAIL_LICENCIA(xid_licencia);

                return PartialView("_Licencia", OBJ);
            }
            else
            {
                return RedirectToAction("CerrarSesion", "Login");
            }
        }

        public JsonResult ListarLicencias()
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            List<T_GENM_LICENCIA> l_GENM_LICENCIAS = new T_GENM_LICENCIA_LN().prd_sel_pag_licencia(oT_Genm_Usuario.XID_PERSONAL_AERONAUTICO);
            return Json(new { l_GENM_LICENCIAS = l_GENM_LICENCIAS });
        }
        
        public JsonResult ListarHabilitaciones(string objId_Licencia)
        {
            List<T_GENM_HABILITACION_LIC> l_GENM_HABILITACION_LIC = new T_GENM_HABILITACION_LIC_LN().prd_sel_pag_Habilitacion(objId_Licencia);
            return Json(new { l_GENM_HABILITACION_LIC = l_GENM_HABILITACION_LIC });
        }

        public JsonResult ListarEvaluaciones(string objId_Licencia)
        {
            List<T_GENM_EVALUACION_LIC> l_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_LIC_LN().prd_sel_pag_Evaluacion(objId_Licencia);
            return Json(new { l_GENM_EVALUACION_LIC = l_GENM_EVALUACION_LIC });
        }

        public JsonResult ListarEvaluacionHabilitaciones(string objId_Habilitacion)
        {
            List<T_GENM_EVALUACION_HABILITACION> l_GENM_EVALUACION_LIC = new T_GENM_EVALUACION_HABILITACION_LN().prd_sel_pag_Evaluacion_Hab(objId_Habilitacion);
            return Json(new { l_GENM_EVALUACION_HABILITACION = l_GENM_EVALUACION_LIC });
        }

        public ActionResult MisCursos()
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(oT_Genm_Usuario.XID_TRABAJADOR);
            string Desc_Especialidad = "-";
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD) > 0)
                Desc_Especialidad = new T_MAE_ESPECIALIDAD_LN().prd_lista_especialidad().Where(p => p.ID_ESPECIALIDAD == DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD)).First().DESCRIPCION.ToString();

            ViewBag.NombreTrabajador = o_Trabajador.FULLNAME_PERSONA_NATURAL;
            ViewBag.Especialidad = Desc_Especialidad;

            return View();
        }

        public JsonResult ListarColaboradoresHtml(string XID_DIRECCION_COORDINACION)
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            StringBuilder String_Colaboradores = new StringBuilder();
            try
            {
                String_Colaboradores = new T_GEND_DIRECCION_COORDINACION_LN().PRD_PAG_COLABORA_DIRCORD_TEC(XID_DIRECCION_COORDINACION);
            }
            catch (Exception ex)
            {
                String_Colaboradores.Append(ex.Message.ToString());
            }

            return Json(new { String_Colaboradores = String_Colaboradores.ToString() });
        }

        public ActionResult ReporteCapacitacion(string XID_DIRECCION_MTC_RRHH = "", string XID_COORDINACION_TECNICA_RRHH="")
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            ViewBag.XID_DIRECCION_MTC = XID_DIRECCION_MTC_RRHH;
            ViewBag.XID_COORDINACION_TECNICA = XID_COORDINACION_TECNICA_RRHH;

            return View();
        }

        public ActionResult CursosColaborador(string XID_TRABAJADOR = "")
        {
            T_GENM_TRABAJADOR obj = new T_GENM_TRABAJADOR();
            obj.XID_TRABAJADOR = XID_TRABAJADOR;

            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(obj.XID_TRABAJADOR);
            string Desc_Especialidad = "-";
            if (DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD) > 0)
                Desc_Especialidad = new T_MAE_ESPECIALIDAD_LN().prd_lista_especialidad().Where(p => p.ID_ESPECIALIDAD == DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD)).First().DESCRIPCION.ToString();

            ViewBag.NombreTrabajador = o_Trabajador.FULLNAME_PERSONA_NATURAL;
            ViewBag.Especialidad = Desc_Especialidad;

            return PartialView("_CursosColaborador", obj);
        }

        public JsonResult ListarVacacionesHTML()
        {
            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            StringBuilder String_Vacaciones = new StringBuilder();
            try
            {
                String_Vacaciones = new T_GENM_PERMISO_ASISTENCIA_LN().PRD_PANNEL_VACACIONES_MAIN(DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(oT_Genm_Usuario.XID_TRABAJADOR, VariablesWeb.AuthKey)));
            }
            catch (Exception ex)
            {
                String_Vacaciones.Append(ex.Message.ToString());
            }

            return Json(new { String_Vacaciones = String_Vacaciones.ToString() });
        }
    }
}
