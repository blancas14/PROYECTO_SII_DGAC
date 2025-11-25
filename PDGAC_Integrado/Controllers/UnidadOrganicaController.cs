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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;


namespace PDGAC_Integrado.Controllers
{
    public class UnidadOrganicaController : Controller
    {
        //
        // GET: /UnidadOrganica/

        [UserSystemAttribute]
        public ActionResult Index()
        {

            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarTree()
        {
            List<T_MAE_UNIDAD_ORGANICA> listaOpcion = new T_MAE_UNIDAD_ORGANICA_LN().prd_lista_UnidadOrganica();

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_MAE_UNIDAD_ORGANICA menu in
                (from o in listaOpcion where o.ID_UNIDAD_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_MAE_UNIDAD_ORGANICA nodo, List<T_MAE_UNIDAD_ORGANICA> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_MAE_UNIDAD_ORGANICA> listaOpciones = (from o in listaOpcion
                                               where o.ID_UNIDAD_ORIGEN == nodo.ID_UNIDAD_ORGANICA
                                               orderby Convert.ToInt32(o.ORDEN) ascending
                                                         select o).ToList<T_MAE_UNIDAD_ORGANICA>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_UNIDAD_ORGANICA.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_MAE_UNIDAD_ORGANICA n in listaOpciones)
            {
                lista.Add(ConstruirNodos(n, listaOpcion));
            }

            Nodos.items = lista;

            return Nodos;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MoverOpcionGrupo(string Id_Opcion_Source,string Id_Opcion_Target,string Posicion)
        {
            try
            {
                new T_MAE_UNIDAD_ORGANICA_LN().prd_ActualizarMovimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion,
                VariablesWeb.oT_Genm_Usuario.ID_USUARIO,  DateTime.Now);
            }
            catch(Exception ex)
            {
                Dictionary<string, object> lista = new Dictionary<string, object>();
                lista.Add("*", ex.Message);

                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

            
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDependencia(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_UNIDAD_ORGANICA> l_MAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA_LN().prd_sel_pag_dependencia(objDescripcion, page, pageSize);

            pageSize = l_MAE_UNIDAD_ORGANICA.Count == 0 ? 0 : l_MAE_UNIDAD_ORGANICA[0].TotalVirtual;

            return Json(new { l_MAE_UNIDAD_ORGANICA = l_MAE_UNIDAD_ORGANICA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Dependencia(string Index = "")
        {
            T_MAE_UNIDAD_ORGANICA o_MAE_UNIDAD_ORGANICA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA();
                o_MAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA = Index;
            }
            else
            {
                o_MAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA();
                o_MAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA = Index;
                o_MAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA_LN().prd_det_dependencia(o_MAE_UNIDAD_ORGANICA);

            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_Dependencia", o_MAE_UNIDAD_ORGANICA);
            }

            return View(o_MAE_UNIDAD_ORGANICA);
        }

        [UserSystemAttribute]
        public ActionResult UnidadAccion(string IndexMenu = "", string nombre="")
        {

            T_MAE_UNIDAD_ORGANICA o_MAE_UNIDAD_ORGANICA = null;

                o_MAE_UNIDAD_ORGANICA = new T_MAE_UNIDAD_ORGANICA();
                o_MAE_UNIDAD_ORGANICA.XID_UNIDAD_ORGANICA = IndexMenu;
                o_MAE_UNIDAD_ORGANICA.DESCRIPCION = nombre;
                ViewBag.Cabecera = "Acciones a realizar en : " + o_MAE_UNIDAD_ORGANICA.DESCRIPCION;

            return PartialView("_UnidadAccion", o_MAE_UNIDAD_ORGANICA);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAcciones(string xid_unidad, string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_UNIDAD_ACCION> l_MAE_UNIDAD_ACCION = new T_MAE_UNIDAD_ACCION_LN().prd_sel_pag_Acciones(xid_unidad,objDescripcion, page, pageSize);

            pageSize = l_MAE_UNIDAD_ACCION.Count == 0 ? 0 : l_MAE_UNIDAD_ACCION[0].TotalVirtual;

            return Json(new { l_MAE_UNIDAD_ACCION = l_MAE_UNIDAD_ACCION, pageSize = pageSize });
        }


        [UserSystemAttribute]
        public ActionResult IngresaAccion(string IndexUnidad = "",string IndexUnidadAccion="")
        {
            T_MAE_UNIDAD_ACCION o_MAE_UNIDAD_ACCION = null;


            if (DataUtil.NullString(IndexUnidadAccion).Trim().Equals(string.Empty))
            {
                o_MAE_UNIDAD_ACCION = new T_MAE_UNIDAD_ACCION();
                o_MAE_UNIDAD_ACCION.XID_UNIDAD_ORGANICA = IndexUnidad;
                o_MAE_UNIDAD_ACCION.XID_UNIDAD_ACCION = IndexUnidadAccion;
                o_MAE_UNIDAD_ACCION.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_UNIDAD_ACCION = new T_MAE_UNIDAD_ACCION();
                o_MAE_UNIDAD_ACCION.XID_UNIDAD_ORGANICA = IndexUnidad;
                o_MAE_UNIDAD_ACCION.XID_UNIDAD_ACCION = IndexUnidadAccion;
                o_MAE_UNIDAD_ACCION = new T_MAE_UNIDAD_ACCION_LN().prd_det_unidad_accion(o_MAE_UNIDAD_ACCION);

            }

            ViewBag.ListaEstadoInfraccion = new T_MAE_ESTADO_INFRACCION_LN().prd_sel_pag_estado_infraccion("", 1, 999);

            return PartialView("_Acciones", o_MAE_UNIDAD_ACCION);
        }


        public bool ValidaSaveUnidadAccion(T_MAE_UNIDAD_ACCION objUnidadAccion)
        {
            ModelState.Clear();

            string descripcion = objUnidadAccion.DESCRIPCION;

            if(descripcion ==null)
            {
                ModelState.AddModelError("TXT_UNIDAD_ACCION","Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveAccion(T_MAE_UNIDAD_ACCION objUnidadAccion)
        {

            var valido = ValidaSaveUnidadAccion(objUnidadAccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objUnidadAccion.FECH_REG = DateTime.Now;
                    objUnidadAccion.FECH_ACT = DateTime.Now;

                    if (DataUtil.NullString(objUnidadAccion.XID_UNIDAD_ACCION).Trim().Equals(string.Empty))
                    {
                        objUnidadAccion.FECH_REG = Variables.FechaHoy;
                        objUnidadAccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objUnidadAccion.FLG_ESTADO = true;
                        result = new T_MAE_UNIDAD_ORGANICA_LN().prd_inserta_Accion(objUnidadAccion);
                    }
                    else
                    {
                        objUnidadAccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objUnidadAccion.FECH_ACT = Variables.FechaHoy;
                        result = new T_MAE_UNIDAD_ORGANICA_LN().prd_actualiza_Accion(objUnidadAccion);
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
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public bool ValidaSaveDependencia(T_MAE_UNIDAD_ORGANICA oDependencia)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oDependencia.DESCRIPCION;
            string orden = oDependencia.ORDEN;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }
            if(orden==null)
            {
                ModelState.AddModelError("ORDEN", "Debe Ingresar el Orden");
            }


            return ModelState.IsValid;
        }

        public JsonResult SaveDependencia(T_MAE_UNIDAD_ORGANICA objDependencia)
        {

            var valido = ValidaSaveDependencia(objDependencia);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objDependencia.FEC_REG = DateTime.Now;
                    objDependencia.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objDependencia.XID_UNIDAD_ORGANICA).Trim().Equals(string.Empty))
                    {
                        objDependencia.FEC_REG = Variables.FechaHoy;
                        objDependencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDependencia.FLG_ESTADO = true;
                        result = new T_MAE_UNIDAD_ORGANICA_LN().prd_inserta_dependencia(objDependencia);
                    }
                    else
                    {
                        objDependencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDependencia.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_UNIDAD_ORGANICA_LN().prd_actualiza_dependencia(objDependencia);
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
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
