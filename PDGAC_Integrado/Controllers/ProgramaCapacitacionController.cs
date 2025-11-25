using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystemAttribute]
    public class ProgramaCapacitacionController : baseController
    {

        public ActionResult Programa(string xid_trabajador)
        {
            T_GENM_CAPACITACION_PERSONAL o_Capacitacion = new T_GENM_CAPACITACION_PERSONAL();
            o_Capacitacion.XID_TRABAJADOR = xid_trabajador;

            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(xid_trabajador);
            string Desc_Especialidad ="-";
            if(DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD)>0)
                Desc_Especialidad = new T_MAE_ESPECIALIDAD_LN().prd_lista_especialidad().Where(p=>p.ID_ESPECIALIDAD == DataUtil.ObjectToInt32(o_Trabajador.ID_ESPECIALIDAD)).First().DESCRIPCION.ToString();

            ViewBag.HtmlCategorias = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_SELECT_HTML_CATEGORIAS();
            ViewBag.NombreTrabajador = o_Trabajador.FULLNAME_PERSONA_NATURAL;
            ViewBag.Especialidad = Desc_Especialidad;

            ViewBag.FLG_INSPECTOR = o_Trabajador.ID_INSPECTOR > 0 ? true : false;

            return View(o_Capacitacion);
        }

        public ActionResult ListarCursos(string XID_TRABAJADOR = "")
        {
            List<T_GENM_CAPACITACION_PERSONAL> l_T_GENM_CURSOS = new T_GENM_CAPACITACION_PERSONAL_LN().prd_lista_BAndeja_cursos_personal(XID_TRABAJADOR);

            int pageSize = l_T_GENM_CURSOS.Count;

            return Json(new { TOTAL = pageSize, DATA = l_T_GENM_CURSOS }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ListarCursosCat(string XID_TRABAJADOR = "", string XID_CATEGORIA_CAPACITACION = "")
        {
            List<T_GENM_CAPACITACION_PERSONAL> l_T_GENM_CURSOS = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_LISTA_CURSOS_CATEGORIZADOS_PERSONAL(XID_TRABAJADOR, XID_CATEGORIA_CAPACITACION);

            int pageSize = l_T_GENM_CURSOS.Count;

            return Json(new { TOTAL = pageSize, DATA = l_T_GENM_CURSOS }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult CursoEspecialidad(string XID_CATEGORIA_CAPACITACION = "", string XID_TRABAJADOR="")
        {
            T_GENM_CAPACITACION_PERSONAL o_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL();
            o_GENM_CAPACITACION_PERSONAL.XID_CATEGORIA_CAPACITACION = XID_CATEGORIA_CAPACITACION;

            //Obtenemos el detalle del trabajador
            T_GENM_TRABAJADOR o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(XID_TRABAJADOR);

            //Obtenemos el listado de Direciones y coordinaciones
            List<T_GEND_DIRECCION_COORDINACION> l_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION_LN().PRD_PAG_DIREC_COORDINACION_MTC(o_Trabajador.ID_DIRECCION_MTC.ToString(), o_Trabajador.ID_COORDINACION_TECNICA.ToString(), 1, 999);
            if (l_GEND_DIRECCION_COORDINACION.Count > 0)
                ViewBag.ListaCursosEspecialidad = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_SEL_PAG_DPROG_ESPECIALIDAD(l_GEND_DIRECCION_COORDINACION.First().XID_DIRECCION_COORDINACION);
            else
                ViewBag.ListaCursosEspecialidad = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();

            ViewBag.DescCategoria = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_LISTA_CATEGORIA().Where(p => p.XID_CATEGORIA_CAPACITACION == XID_CATEGORIA_CAPACITACION).First().DESCRIPCION.ToString().ToUpper();

            return PartialView("_CursoEspecialidad", o_GENM_CAPACITACION_PERSONAL);
        }


        public JsonResult SaveCategorización(List<T_GENM_CAPACITACION_PERSONAL> ListBandeja, string XID_CATEGORIA_CAPACITACION = "", string XID_DPROGRAMA_CAPACITACION = "", string XID_TRABAJADOR = "")
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {

                    //OBTENEMOS EL PROGRAMA DE ESPECIALIDAD
                    var _Array_XID_DPROGRAMA_CAPACITACION = DataUtil.NullString(XID_DPROGRAMA_CAPACITACION).Split(',');
                    List<T_GEND_PROGRAMA_ESPECIALIDAD> l_T_GEND_PROGRAMA_ESPECIALIDAD = new List<T_GEND_PROGRAMA_ESPECIALIDAD>();
                    T_GEND_PROGRAMA_ESPECIALIDAD o_T_GEND_PROGRAMA_ESPECIALIDAD = null;

                    if(_Array_XID_DPROGRAMA_CAPACITACION.Count()>0)
                    {    
                        foreach (var item in _Array_XID_DPROGRAMA_CAPACITACION)
                        {
                            o_T_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                            o_T_GEND_PROGRAMA_ESPECIALIDAD.ID_DPROGRAMA_ESPECIALIDAD = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey));
                            l_T_GEND_PROGRAMA_ESPECIALIDAD.Add(o_T_GEND_PROGRAMA_ESPECIALIDAD);
                        }
                    }
                    else
                    {
                        l_T_GEND_PROGRAMA_ESPECIALIDAD.Add(new T_GEND_PROGRAMA_ESPECIALIDAD
                        {
                            ID_DPROGRAMA_ESPECIALIDAD=0
                        });
                    }

                    var xEleEspecialidad = new XElement("ROW",
                                  from emp in l_T_GEND_PROGRAMA_ESPECIALIDAD
                                  select new XElement("T_GEND_PROGRAMA_ESPECIALIDAD",
                                      new XElement("ID_DPROGRAMA_ESPECIALIDAD", emp.ID_DPROGRAMA_ESPECIALIDAD)
                                    ));

                    //DATA DE LA CAPACITACION
                    T_GENM_CAPACITACION_PERSONAL obj_CAPACITACION = new T_GENM_CAPACITACION_PERSONAL();
                    obj_CAPACITACION.XID_CATEGORIA_CAPACITACION = XID_CATEGORIA_CAPACITACION;
                    obj_CAPACITACION.XID_DPROGRAMA_CAPACITACION = XID_DPROGRAMA_CAPACITACION;
                    obj_CAPACITACION.XID_TRABAJADOR = XID_TRABAJADOR;
                    obj_CAPACITACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    obj_CAPACITACION.FEC_REG = DateTime.Now;
                    obj_CAPACITACION.FLG_ESTADO = true;

                    List<T_GENM_CAPACITACION_PERSONAL> l_GENM_CAPACITACION_PERSONAL = new List<T_GENM_CAPACITACION_PERSONAL>();
                    T_GENM_CAPACITACION_PERSONAL o_GENM_CAPACITACION_PERSONAL = null;
                    foreach (T_GENM_CAPACITACION_PERSONAL item in ListBandeja)
                    {
                        o_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL();
                        o_GENM_CAPACITACION_PERSONAL.ID_CAPACITACION_PERSONAL = Convert.ToInt32(CShrapEncryption.DecryptString(item.XID_CAPACITACION_PERSONAL, VariablesWeb.AuthKey));
                        l_GENM_CAPACITACION_PERSONAL.Add(o_GENM_CAPACITACION_PERSONAL);
                    }

                    var xEleCapacitacion = new XElement("ROW",
                                  from emp in l_GENM_CAPACITACION_PERSONAL
                                  select new XElement("T_GENM_CAPACITACION_PERSONAL",
                                      new XElement("ID_CAPACITACION_PERSONAL", emp.ID_CAPACITACION_PERSONAL)
                                    ));

                    result = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_INSERT_CATEGORIA_CURSOS(obj_CAPACITACION, xEleCapacitacion, xEleEspecialidad);
                   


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

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SaveUnselectCat(List<T_GENM_CAPACITACION_PERSONAL> ListBandeja_Cat, string XID_TRABAJADOR = "", string OBSERVACION = "")
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                T_GENM_HCAPACITACION_PERSONAL obj_HCAPACITACION = new T_GENM_HCAPACITACION_PERSONAL();
                obj_HCAPACITACION.XID_TRABAJADOR = XID_TRABAJADOR;
                obj_HCAPACITACION.OBSERVACION = OBSERVACION;
                obj_HCAPACITACION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj_HCAPACITACION.FEC_REG = DateTime.Now;
                obj_HCAPACITACION.FLG_ESTADO = true;

                List<T_GENM_CAPACITACION_PERSONAL> l_GENM_CAPACITACION_PERSONAL = new List<T_GENM_CAPACITACION_PERSONAL>();
                T_GENM_CAPACITACION_PERSONAL o_GENM_CAPACITACION_PERSONAL = null;
                foreach (T_GENM_CAPACITACION_PERSONAL item in ListBandeja_Cat)
                {
                    o_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL();
                    o_GENM_CAPACITACION_PERSONAL.ID_CAPACITACION_PERSONAL = Convert.ToInt32(CShrapEncryption.DecryptString(item.XID_CAPACITACION_PERSONAL, VariablesWeb.AuthKey));
                    l_GENM_CAPACITACION_PERSONAL.Add(o_GENM_CAPACITACION_PERSONAL);
                }

                var xEleCapacitacion = new XElement("ROW",
                              from emp in l_GENM_CAPACITACION_PERSONAL
                              select new XElement("T_GENM_CAPACITACION_PERSONAL",
                                  new XElement("ID_CAPACITACION_PERSONAL", emp.ID_CAPACITACION_PERSONAL)
                                ));

                result = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_UNSELECT_CATEGORIA_CURSOS(obj_HCAPACITACION, xEleCapacitacion);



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

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult UnselectCategoria(string XID_TRABAJADOR="")
        {
            T_GENM_HCAPACITACION_PERSONAL o_GENM_HCAPACITACION_PERSONAL = new T_GENM_HCAPACITACION_PERSONAL();
            o_GENM_HCAPACITACION_PERSONAL.XID_TRABAJADOR = XID_TRABAJADOR;
            return PartialView("_UnselectCategoria", o_GENM_HCAPACITACION_PERSONAL);
        }

        public ActionResult DetalleCurso (string XID_CAPACITACION_PERSONAL="")
        {
            T_GENM_CAPACITACION_PERSONAL o_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL();
            o_GENM_CAPACITACION_PERSONAL.XID_CAPACITACION_PERSONAL = XID_CAPACITACION_PERSONAL;

            o_GENM_CAPACITACION_PERSONAL = new T_GENM_CAPACITACION_PERSONAL_LN().PRD_MSELECT_CURSO_CAPACITACION(o_GENM_CAPACITACION_PERSONAL.XID_CAPACITACION_PERSONAL);

            if (o_GENM_CAPACITACION_PERSONAL == null)
                ViewBag.FLG_RESULTADO = false;
            else
                ViewBag.FLG_RESULTADO = true;

            return PartialView("_DetalleCurso", o_GENM_CAPACITACION_PERSONAL);
        }

        public ActionResult ViewProgramaEspecialización(string XID_TRABAJADOR = "")
        {
            List<T_GEND_PROGRAMA_ESPECIALIDAD> l_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_VIEW_PROG_ESPEC_TRABAJADOR(XID_TRABAJADOR);

            int pageSize = l_GEND_PROGRAMA_ESPECIALIDAD.Count;

            return Json(new { TOTAL = pageSize, DATA = l_GEND_PROGRAMA_ESPECIALIDAD }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ViewProgramaEntrenamiento(string XID_TRABAJADOR = "")
        {
            List<T_GENM_CATEGORIA_CAPACITACION> l_GENM_CATEGORIA_CAPACITACION = new T_GENM_CATEGORIA_CAPACITACION_LN().PRD_VIEW_PROG_ENTRENAMIENTO(XID_TRABAJADOR);

            int pageSize = l_GENM_CATEGORIA_CAPACITACION.Count;

            return Json(new { TOTAL = pageSize, DATA = l_GENM_CATEGORIA_CAPACITACION }, JsonRequestBehavior.AllowGet);
        }

        
    }
}
