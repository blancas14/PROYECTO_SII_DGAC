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
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class DireccionCoordinacionController : baseController
    {
        //
        // GET: /DireccionCoordinacion/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            bool flg_View = false;
            T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();
            ViewBag.l_DireccionMTC =  new T_GENM_TRABAJADOR_LN().prd_get_direcciones_mtc();
            if (VariablesWeb.oT_Genm_Usuario.ID_USUARIO == 1228)
                ViewBag.ViewJefatura = !flg_View;
            else
                ViewBag.ViewJefatura = flg_View;
            return View(o_GEND_DIRECCION_COORDINACION);
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public ActionResult ComboCoordinacionTecnicas(int ID_DIRECCION_MTC = 0)
        {
            List<T_GENM_COORDINACION_TECNICA> COORDINACION_TECNICAS = new T_GENM_TRABAJADOR_LN().prd_get_coordinacion_tecnicas(ID_DIRECCION_MTC);

            return Json(new { T_GENM_COORDINACION_TECNICAS = COORDINACION_TECNICAS }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult Listar_Dir_Coord(string XID_DIRECCION_MTC, string XID_COORDINACION, int page = 0, int pageSize = 10)
        {
            List<T_GEND_DIRECCION_COORDINACION> l_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION_LN().PRD_PAG_DIREC_COORDINACION_MTC(XID_DIRECCION_MTC, XID_COORDINACION, page, pageSize);

            pageSize = l_GEND_DIRECCION_COORDINACION.Count == 0 ? 0 : l_GEND_DIRECCION_COORDINACION[0].TotalVirtual;

            return Json(new { l_GEND_DIRECCION_COORDINACION = l_GEND_DIRECCION_COORDINACION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Especialidad(string Index = "")
        {

            T_GEND_COORD_TEC_ESPECIALIDAD o_GEND_COORD_TEC_ESPECIALIDAD = new T_GEND_COORD_TEC_ESPECIALIDAD_LN().PRD_MSELECT_COORDITEC_ESPEC(Index);

            return PartialView("_Especialidad", o_GEND_COORD_TEC_ESPECIALIDAD);
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public JsonResult SaveEspecialidades(string XID_DIRECCION_COORDINACION, string XID_ESPECIALIDAD)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    T_GEND_COORD_TEC_ESPECIALIDAD o_GEND_COORD_TEC_ESPECIALIDAD = new T_GEND_COORD_TEC_ESPECIALIDAD();
                    o_GEND_COORD_TEC_ESPECIALIDAD.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                    o_GEND_COORD_TEC_ESPECIALIDAD.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GEND_COORD_TEC_ESPECIALIDAD.FEC_REG=DateTime.Now;
                    o_GEND_COORD_TEC_ESPECIALIDAD.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GEND_COORD_TEC_ESPECIALIDAD.FEC_ACT=DateTime.Now;
                    o_GEND_COORD_TEC_ESPECIALIDAD.FLG_ESTADO = true;

                    List<T_MAE_ESPECIALIDAD> l_T_MAE_ESPECIALIDAD = new List<T_MAE_ESPECIALIDAD>();
                    T_MAE_ESPECIALIDAD o_MAE_ESPECIALIDAD = null;

                    if(DataUtil.NullString(XID_ESPECIALIDAD).Length>0)
                    {
                        var Array_Especialidad = XID_ESPECIALIDAD.Split(',');
                        foreach (var item in Array_Especialidad)
                        {
		                    o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                            o_MAE_ESPECIALIDAD.ID_ESPECIALIDAD = DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(item, VariablesWeb.AuthKey));
                            l_T_MAE_ESPECIALIDAD.Add(o_MAE_ESPECIALIDAD);
                        }
                    }
                    else{
                        o_MAE_ESPECIALIDAD = new T_MAE_ESPECIALIDAD();
                        o_MAE_ESPECIALIDAD.ID_ESPECIALIDAD = 0;
                        l_T_MAE_ESPECIALIDAD.Add(o_MAE_ESPECIALIDAD);
                    }


                     var xEleEspecialidad = new XElement("ROW",
                               from emp in l_T_MAE_ESPECIALIDAD
                               select new XElement("T_MAE_ESPECIALIDAD",
                                   new XElement("ID_ESPECIALIDAD", emp.ID_ESPECIALIDAD)
                                 ));


                     result = new T_GEND_COORD_TEC_ESPECIALIDAD_LN().PRD_INSERT_ESPECIALIDAD(o_GEND_COORD_TEC_ESPECIALIDAD, xEleEspecialidad);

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


        [UserSystemAttribute]
        public ActionResult ProgramaCapacitacion(string Index = "")
        {
            T_GENM_PROGRAMA_ESPECIALIDAD o_GENM_PROGRAMA_ESPECIALIDAD = new T_GENM_PROGRAMA_ESPECIALIDAD_LN().PRD_MSELECT_PROG_ESPECD(Index);
            o_GENM_PROGRAMA_ESPECIALIDAD.FECHA_INICIO = o_GENM_PROGRAMA_ESPECIALIDAD.FECHA_INICIO == null || o_GENM_PROGRAMA_ESPECIALIDAD.FECHA_INICIO.Year==1 ? DateTime.Now : o_GENM_PROGRAMA_ESPECIALIDAD.FECHA_INICIO;
            return PartialView("_ProgramaCapacitacion", o_GENM_PROGRAMA_ESPECIALIDAD);
        }

        private bool ValidaSavePrograma(T_GENM_PROGRAMA_ESPECIALIDAD objPrograma)
        {
            ModelState.Clear();
            //declaramos las variables
            if (objPrograma.DESCRIPCION == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe ingresar una descripción");
            }
            if (objPrograma.CODIGO_PROGRAMA == null)
            {
                ModelState.AddModelError("CODIGO_PROGRAMA", "Debe Ingresar un codigo del programa");
            }
            if (objPrograma.FECHA_INICIO == null)
            {
                ModelState.AddModelError("FECHA_INICIO", "Debe ingresar una fecha de inicio válida");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public JsonResult SavePrograma(T_GENM_PROGRAMA_ESPECIALIDAD objPrograma)
        {

            var valido = ValidaSavePrograma(objPrograma);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objPrograma.FEC_REG = Variables.FechaHoy;
                    objPrograma.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objPrograma.FEC_ACT = Variables.FechaHoy;
                    objPrograma.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    
                    if(DataUtil.NullString(objPrograma.XID_MPROGRAMA_ESPECIALIDAD).Length==0)
                        objPrograma.FLG_ESTADO = true;
                    
                    objPrograma.FLG_ACTIVO = true;

                    result = new T_GENM_PROGRAMA_ESPECIALIDAD_LN().PRD_INSERT_PROG_ESPEC(objPrograma);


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

        [UserSystemAttribute]
        public JsonResult SaveUpdatePrograma(T_GENM_PROGRAMA_ESPECIALIDAD objPrograma)
        {

            var valido = ValidaSavePrograma(objPrograma);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objPrograma.FEC_REG = Variables.FechaHoy;
                    objPrograma.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objPrograma.FEC_ACT = Variables.FechaHoy;
                    objPrograma.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objPrograma.FLG_ACTIVO = true;

                    result = new T_GENM_PROGRAMA_ESPECIALIDAD_LN().PRD_UPDATE_PROG_ESPC(objPrograma);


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

        [UserSystemAttribute]
        public ActionResult DetallePrograma(string Index)
        {
            T_GENM_PROGRAMA_ESPECIALIDAD o_GENM_PROGRAMA_ESPECIALIDAD = new T_GENM_PROGRAMA_ESPECIALIDAD_LN().PRD_MSELECT_PROG_ESPECD(Index);
            o_GENM_PROGRAMA_ESPECIALIDAD.XID_DIRECCION_COORDINACION = Index;

            ViewBag.Direccion = o_GENM_PROGRAMA_ESPECIALIDAD.o_GEND_DIRECCION_COORDINACION.DES_DIRECCION;
            ViewBag.Coordinacion = o_GENM_PROGRAMA_ESPECIALIDAD.o_GEND_DIRECCION_COORDINACION.DES_COORDINACION;

            return View(o_GENM_PROGRAMA_ESPECIALIDAD);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaCursos(string XID_DIRECCION_COORDINACION)
        {
            StringBuilder String_Cursos = new StringBuilder();
            try
            {
                 String_Cursos = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_MSELECT_DPROG_ESPECIALIDAD(XID_DIRECCION_COORDINACION);
            }
            catch (Exception ex)
            {
                String_Cursos.Append(ex.Message.ToString());
            }
            
            return Json(new { String_Cursos = String_Cursos.ToString() });
        }


        [UserSystemAttribute]
        public ActionResult CursoEspecialidad(string XID_DPROGRAMA_ESPECIALIDAD ="")
        {
            T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD = null;

            if (DataUtil.NullString(XID_DPROGRAMA_ESPECIALIDAD).Trim().Equals(string.Empty))
            {
                o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                o_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_ESPECIALIDAD;
            }
            else
            {
                o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                o_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_ESPECIALIDAD;
                o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_DETAIL_CURSO_ESPC(o_GEND_PROGRAMA_ESPECIALIDAD);
            }

            return PartialView("_CursoEspecialidad",o_GEND_PROGRAMA_ESPECIALIDAD);
        }

        private bool ValidaSaveCursoEspecialidad(T_GEND_PROGRAMA_ESPECIALIDAD objGEND_PROGRAMA_ESPECIALIDAD)
        {
            ModelState.Clear();

            //evaluamos mensajes de dsalida segun Condicion
            if (objGEND_PROGRAMA_ESPECIALIDAD.CONTENIDO_DIRIGIDO == null)
            {
                ModelState.AddModelError("CONTENIDO_DIRIGIDO", "Debe Ingresar el contenido");
            }
            if (objGEND_PROGRAMA_ESPECIALIDAD.NOMBRE_ESPECIALIDAD == null)
            {
                ModelState.AddModelError("NOMBRE_ESPECIALIDAD", "Debe Ingresar la especialidad");
            }
            if (objGEND_PROGRAMA_ESPECIALIDAD.OBJETIVO_ESPECIALIDAD == null)
            {
                ModelState.AddModelError("OBJETIVO_ESPECIALIDAD", "Debe Ingresar el objetivo");
            }
            if (DataUtil.ObjectToInt32(objGEND_PROGRAMA_ESPECIALIDAD.FRECUENCIA) == 0)
            {
                ModelState.AddModelError("FRECUENCIA", "La frecuencia debe ser mayor a 0");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public JsonResult SaveCursoEspecialidad(T_GEND_PROGRAMA_ESPECIALIDAD objGEND_PROGRAMA_ESPECIALIDAD)
        {

            var valido = ValidaSaveCursoEspecialidad(objGEND_PROGRAMA_ESPECIALIDAD);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (DataUtil.NullString(objGEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD).Trim().Equals(string.Empty))
                    {
                        objGEND_PROGRAMA_ESPECIALIDAD.FEC_REG = Variables.FechaHoy;
                        objGEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objGEND_PROGRAMA_ESPECIALIDAD.FEC_ACT = Variables.FechaHoy;
                        objGEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objGEND_PROGRAMA_ESPECIALIDAD.FLG_ESTADO = true;
                        objGEND_PROGRAMA_ESPECIALIDAD.FLG_ACTIVO = true;
                        result = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_INSERT_DPROG_ESPECIALIDAD(objGEND_PROGRAMA_ESPECIALIDAD);
                    }
                    else
                    {
                        objGEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objGEND_PROGRAMA_ESPECIALIDAD.FEC_ACT = Variables.FechaHoy;
                        objGEND_PROGRAMA_ESPECIALIDAD.FLG_ESTADO = true;
                        objGEND_PROGRAMA_ESPECIALIDAD.FLG_ACTIVO = true;
                        result = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_UPDATE_DPROG_ESPECIALIDAD(objGEND_PROGRAMA_ESPECIALIDAD);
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

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaTemario(string XID_DPROGRAMA_ESPECIALIDAD)
        {
            StringBuilder String_Temario = new StringBuilder();
            try
            {
                String_Temario = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_MSELECT_DPROG_TEMARIO(XID_DPROGRAMA_ESPECIALIDAD);
            }
            catch (Exception ex)
            {
                String_Temario.Append(ex.Message.ToString());
            }

            return Json(new { String_Temario = String_Temario.ToString(), XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_ESPECIALIDAD });
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public ActionResult DeleteCurso(string XID_DPROGRAMA_ESPECIALIDAD)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_PROGRAMA_ESPECIALIDAD obj = new T_GEND_PROGRAMA_ESPECIALIDAD();
                obj.XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_ESPECIALIDAD;
                result = new T_GEND_PROGRAMA_ESPECIALIDAD_LN().PRD_REMOVE_PROG_ESPECIALIDAD(obj);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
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
                lista.Add("*", ex.Message.ToString());
                return Json(new
                {
                    rpta = false,
                    errores = lista,
                    url = Url.Action("Index")
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = Convert.ToBoolean(result["flag"]),
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarCondicionTema(string objDescripcion, int page = 0, int pageSize = 99)
        {
            List<T_MAE_CONDICION_TEMA> l_MAE_CONDICION_TEMA = new T_MAE_CONDICION_TEMA_LN().PRD_SEL_PAG_CONDICION_TEMA(objDescripcion, page, pageSize);

            pageSize = l_MAE_CONDICION_TEMA.Count == 0 ? 0 : l_MAE_CONDICION_TEMA[0].TotalVirtual;

            return Json(new { l_MAE_CONDICION_TEMA = l_MAE_CONDICION_TEMA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TemarioCurso(string XID_DPROGRAMA_ESPECIALIDAD = "", string XID_CURSO_ESPECIALIDAD = "")
        {
            T_GEND_CURSO_ESPECIALIDAD o_GEND_CURSO_ESPECIALIDAD = null;

            if (DataUtil.NullString(XID_CURSO_ESPECIALIDAD).Trim().Equals(string.Empty))
            {
                o_GEND_CURSO_ESPECIALIDAD = new T_GEND_CURSO_ESPECIALIDAD();
                o_GEND_CURSO_ESPECIALIDAD.XID_CURSO_ESPECIALIDAD = XID_CURSO_ESPECIALIDAD;
                o_GEND_CURSO_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_ESPECIALIDAD;
            }
            else
            {
                o_GEND_CURSO_ESPECIALIDAD = new T_GEND_CURSO_ESPECIALIDAD();
                o_GEND_CURSO_ESPECIALIDAD.XID_CURSO_ESPECIALIDAD = XID_CURSO_ESPECIALIDAD;
                o_GEND_CURSO_ESPECIALIDAD = new T_GEND_CURSO_ESPECIALIDAD_LN().PRD_MSELECT_TEMA_CURSO(XID_CURSO_ESPECIALIDAD);
            }

            ViewBag.l_MAE_CONDICION_TEMA = new T_MAE_CONDICION_TEMA_LN().PRD_SEL_PAG_CONDICION_TEMA("", 1, 99).Where(p => p.FLG_ESTADO == true).OrderBy(p=>p.ID_CONDICION_TEMA);

            return PartialView("_TemarioCurso", o_GEND_CURSO_ESPECIALIDAD);
        }

        private bool ValidaSaveTemario(T_GEND_CURSO_ESPECIALIDAD obj_GEND_CURSO_ESPECIALIDAD)
        {
            ModelState.Clear();

            //evaluamos mensajes de dsalida segun Condicion
            if (obj_GEND_CURSO_ESPECIALIDAD.DESCRIPCION == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar el nombre del programa");
            }
            if (obj_GEND_CURSO_ESPECIALIDAD.TEMARIO == null)
            {
                ModelState.AddModelError("TEMARIO", "Debe Ingresar el temario");
            }
            if ( DataUtil.NullString(obj_GEND_CURSO_ESPECIALIDAD.XID_CONDICION_TEMA).Length==0)
            {
                ModelState.AddModelError("XID_CONDICION_TEMA_listbox", "Debe seleccionar la condicion del tema");
            }
            if (obj_GEND_CURSO_ESPECIALIDAD.FLG_HORAS)
                if (DataUtil.ObjectToInt32(obj_GEND_CURSO_ESPECIALIDAD.HORAS) + DataUtil.ObjectToInt32(obj_GEND_CURSO_ESPECIALIDAD.MINUTOS) == 0)
                {
                    ModelState.AddModelError("HORAS", "Debe ingresar el tiempo");
                    ModelState.AddModelError("MINUTOS", "Debe ingresar el tiempo");
                }
                    

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public JsonResult SaveTemario(T_GEND_CURSO_ESPECIALIDAD obj_GEND_CURSO_ESPECIALIDAD)
        {

            var valido = ValidaSaveTemario(obj_GEND_CURSO_ESPECIALIDAD);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (DataUtil.NullString(obj_GEND_CURSO_ESPECIALIDAD.XID_CURSO_ESPECIALIDAD).Trim().Equals(string.Empty))
                    {
                        obj_GEND_CURSO_ESPECIALIDAD.FEC_REG = Variables.FechaHoy;
                        obj_GEND_CURSO_ESPECIALIDAD.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        obj_GEND_CURSO_ESPECIALIDAD.FEC_ACT = Variables.FechaHoy;
                        obj_GEND_CURSO_ESPECIALIDAD.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        obj_GEND_CURSO_ESPECIALIDAD.FLG_ESTADO = true;
                        result = new T_GEND_CURSO_ESPECIALIDAD_LN().PRD_INSERT_TEMARIO_CURSO(obj_GEND_CURSO_ESPECIALIDAD);
                    }
                    else
                    {
                        obj_GEND_CURSO_ESPECIALIDAD.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        obj_GEND_CURSO_ESPECIALIDAD.FEC_ACT = Variables.FechaHoy;
                        obj_GEND_CURSO_ESPECIALIDAD.FLG_ESTADO = true;
                        result = new T_GEND_CURSO_ESPECIALIDAD_LN().PRD_UPDATE_TEMARIO_CURSO(obj_GEND_CURSO_ESPECIALIDAD);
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

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaDetalleTemario(string XID_DPROGRAMA_ESPECIALIDAD)
        {
            StringBuilder String_Detail = new StringBuilder();
            try
            {
                String_Detail = new T_GEND_CURSO_ESPECIALIDAD_LN().PRD_MSELECT_DETAIL_TEMARIO(XID_DPROGRAMA_ESPECIALIDAD);
            }
            catch (Exception ex)
            {
                String_Detail.Append(ex.Message.ToString());
            }

            return Json(new { String_Detail = String_Detail.ToString() });
        }

        [UserSystemAttribute]
        [AjaxOnly]
        public ActionResult DeleteTemario(string XID_CURSO_ESPECIALIDAD)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_CURSO_ESPECIALIDAD obj = new T_GEND_CURSO_ESPECIALIDAD();
                obj.XID_CURSO_ESPECIALIDAD = XID_CURSO_ESPECIALIDAD;
                obj.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.FEC_ACT = Variables.FechaHoy;
                result = new T_GEND_CURSO_ESPECIALIDAD_LN().PRD_DELETE_TEMA_CURSO(obj);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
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
                lista.Add("*", ex.Message.ToString());
                return Json(new
                {
                    rpta = false,
                    errores = lista,
                    url = Url.Action("Index")
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = Convert.ToBoolean(result["flag"]),
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarEspecialidadesAsoc(string XID_DPROGRAMA_CAPACITACION="")
        {
            StringBuilder String_Espec = new StringBuilder();
            try
            {
                String_Espec = new T_GEND_COORD_TEC_ESPECIALIDAD_LN().PRD_PAG_CONFIG_PROG_ESPEC(XID_DPROGRAMA_CAPACITACION);
            }
            catch (Exception ex)
            {
                String_Espec.Append(ex.Message.ToString());
            }

            return Json(new { String_Espec = String_Espec.ToString(), XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_CAPACITACION });
        }

        [UserSystemAttribute]
        public ActionResult EspecialidadDip(string XID_DPROGRAMA_CAPACITACION = "")
        {
            T_GEND_DIRECCION_COORDINACION o_GEND_DIRECCION_COORDINACION = new T_GEND_DIRECCION_COORDINACION();
            List<T_GEND_COORD_TEC_ESPECIALIDAD> l_GEND_COORD_TEC_ESPECIALIDAD = new T_GEND_COORD_TEC_ESPECIALIDAD_LN().PRD_PAG_ESPEC_DISP_ASOC(XID_DPROGRAMA_CAPACITACION);
            o_GEND_DIRECCION_COORDINACION.l_GEND_COORD_TEC_ESPECIALIDAD = l_GEND_COORD_TEC_ESPECIALIDAD;

            return PartialView("_EspecialidadDip", o_GEND_DIRECCION_COORDINACION);
        }

        [UserSystemAttribute]
        public ActionResult SaveAsocEspec(string XID_DPROGRAMA_ESPECIALIDAD, List<T_GEND_COORD_TEC_ESPECIALIDAD> listEspcialidad)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {

                T_GEND_PROGRAMA_ESPECIALIDAD o_GEND_PROGRAMA_ESPECIALIDAD = new T_GEND_PROGRAMA_ESPECIALIDAD();
                o_GEND_PROGRAMA_ESPECIALIDAD.XID_DPROGRAMA_ESPECIALIDAD = XID_DPROGRAMA_ESPECIALIDAD;
                o_GEND_PROGRAMA_ESPECIALIDAD.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GEND_PROGRAMA_ESPECIALIDAD.FEC_REG = Variables.FechaHoy;

                List<T_GEND_COORD_TEC_ESPECIALIDAD> LIST_GEND_COORD_TEC_ESPECIALIDAD = new List<T_GEND_COORD_TEC_ESPECIALIDAD>();

                foreach (T_GEND_COORD_TEC_ESPECIALIDAD obj in listEspcialidad)
                {
                    T_GEND_COORD_TEC_ESPECIALIDAD o_GEND_COORD_TEC_ESPECIALIDAD = new T_GEND_COORD_TEC_ESPECIALIDAD();
                    o_GEND_COORD_TEC_ESPECIALIDAD.ID_COORD_TEC_ESPECIALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(obj.XID_COORD_TEC_ESPECIALIDAD, VariablesWeb.AuthKey));
                    LIST_GEND_COORD_TEC_ESPECIALIDAD.Add(o_GEND_COORD_TEC_ESPECIALIDAD);
                }

                var In_xEleCoord_Tec_Espc = new XElement("ROW",
                               from emp in LIST_GEND_COORD_TEC_ESPECIALIDAD
                               select new XElement("T_GEND_COORD_TEC_ESPECIALIDAD",
                                              new XElement("ID_COORD_TEC_ESPECIALIDAD", emp.ID_COORD_TEC_ESPECIALIDAD)
                                          ));

                result = new T_GEND_COORD_TEC_ESPECIALIDAD_LN().PRD_INSERT_CONFIG_PRG_ESPEC(o_GEND_PROGRAMA_ESPECIALIDAD, In_xEleCoord_Tec_Espc);

                if (!(bool)result["flag"])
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
                id_programa = XID_DPROGRAMA_ESPECIALIDAD,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult Jefatura (string Index ="")
        {
            T_GENM_RESPONSABLE_COORDI_TEC obj_Responsable = new T_GENM_RESPONSABLE_COORDI_TEC();

            T_GENM_PROGRAMA_ESPECIALIDAD o_GENM_PROGRAMA_ESPECIALIDAD = new T_GENM_PROGRAMA_ESPECIALIDAD_LN().PRD_MSELECT_PROG_ESPECD(Index);
            o_GENM_PROGRAMA_ESPECIALIDAD.XID_DIRECCION_COORDINACION = Index;

            ViewBag.Direccion = o_GENM_PROGRAMA_ESPECIALIDAD.o_GEND_DIRECCION_COORDINACION.DES_DIRECCION;
            ViewBag.Coordinacion = o_GENM_PROGRAMA_ESPECIALIDAD.o_GEND_DIRECCION_COORDINACION.DES_COORDINACION;

            obj_Responsable.XID_DIRECCION_COORDINACION = Index;
            ViewBag.XID_DIRECCION_MTC = o_GENM_PROGRAMA_ESPECIALIDAD.o_GEND_DIRECCION_COORDINACION.XID_DIRECCION_MTC;
            ViewBag.XID_COORDINACION_TECNICA = o_GENM_PROGRAMA_ESPECIALIDAD.o_GEND_DIRECCION_COORDINACION.XID_COORDINACION_TECNICA;

            return View(obj_Responsable);
        }


        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListaJefatura(string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA)
        {
            StringBuilder String_Jefatura = new StringBuilder();
            try
            {
                String_Jefatura = new T_GEND_DIRECCION_COORDINACION_LN().PRD_LISTA_JEFATURA(CShrapEncryption.DecryptString(XID_DIRECCION_MTC, VariablesWeb.AuthKey), CShrapEncryption.DecryptString(XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
            }
            catch (Exception ex)
            {
                String_Jefatura.Append(ex.Message.ToString());
            }

            return Json(new { String_Jefatura = String_Jefatura.ToString() });
        }

        [UserSystemAttribute]
        public ActionResult Designa(string XID_DIRECCION_COORDINACION = "", string XID_TRABAJADOR = "")
        {

            T_GENM_RESPONSABLE_COORDI_TEC o_GENM_RESPONSABLE_COORDI_TEC = null;

            o_GENM_RESPONSABLE_COORDI_TEC = new T_GENM_RESPONSABLE_COORDI_TEC();
            o_GENM_RESPONSABLE_COORDI_TEC.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
            o_GENM_RESPONSABLE_COORDI_TEC.XID_TRABAJADOR = XID_TRABAJADOR;
            o_GENM_RESPONSABLE_COORDI_TEC.XID_RESPONSABLE_COORDI_TEC = "";

            #region MUESTRA TIPO DE RESPONSABILIDAD
            List<BEParameter> l_Situacion = new List<BEParameter>();
            l_Situacion.Add(new BEParameter
            {
                Str_Value = "1",
                str_Nombre = "JEFATURA"
            });
            l_Situacion.Add(new BEParameter
            {
                Str_Value = "2",
                str_Nombre = "APOYO"
            });

            ViewBag.L_Situacion = l_Situacion;
            #endregion

            return PartialView("_Trabajador", o_GENM_RESPONSABLE_COORDI_TEC);

        }

        [UserSystemAttribute]
        public ActionResult SearchTrabajadorCoordinacion(string XID_DIRECCION_COORDINACION,string NOMBRE_TRABAJADOR = "")
        {
            List<T_GENM_TRABAJADOR> l_Trabajadores = new T_GEND_DIRECCION_COORDINACION_LN().PRD_GET_COLABORADOR(XID_DIRECCION_COORDINACION,NOMBRE_TRABAJADOR);
            List<Object> referenceObject = new List<Object>();

            foreach (var item in l_Trabajadores)
            {
                var obj = new
                {
                    XID_TRABAJADOR = item.XID_TRABAJADOR,
                    NOMBRE_COMPLETO = item.NOMBRE_COMPLETO + " - " + item.NUMERO_DOCUMENTO
                };
                referenceObject.Add(obj);
            }

            return Json(new { T_GENM_PERSONA_NATURALES = referenceObject }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public JsonResult SaveJefatura(T_GENM_RESPONSABLE_COORDI_TEC o_GENM_RESPONSABLE_COORDI_TEC)
        {

            var valido = TryUpdateModel<T_GENM_RESPONSABLE_COORDI_TEC>(o_GENM_RESPONSABLE_COORDI_TEC);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    o_GENM_RESPONSABLE_COORDI_TEC.FEC_REG = Variables.FechaHoy;
                    o_GENM_RESPONSABLE_COORDI_TEC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_RESPONSABLE_COORDI_TEC.FEC_ACT = Variables.FechaHoy;
                    o_GENM_RESPONSABLE_COORDI_TEC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_GENM_RESPONSABLE_COORDI_TEC.FLG_ESTADO = true;
                    o_GENM_RESPONSABLE_COORDI_TEC.FLG_ACTIVO = true;

                    result = new T_GEND_DIRECCION_COORDINACION_LN().PRD_INSERT_JEFATURA(o_GENM_RESPONSABLE_COORDI_TEC);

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

        [UserSystemAttribute]
        [AjaxOnly]
        public ActionResult DeleteJefatura(string XID_DIRECCION_COORDINACION, string XID_TRABAJADOR)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_RESPONSABLE_COORDI_TEC obj = new T_GENM_RESPONSABLE_COORDI_TEC();
                obj.XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION;
                obj.XID_TRABAJADOR = XID_TRABAJADOR;
                obj.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.FEC_REG = Variables.FechaHoy;
                result = new T_GEND_DIRECCION_COORDINACION_LN().PRD_REMOVE_CARGO_JEFATURA(obj);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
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
                lista.Add("*", ex.Message.ToString());
                return Json(new
                {
                    rpta = false,
                    errores = lista,
                    url = Url.Action("Index")
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = Convert.ToBoolean(result["flag"]),
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
