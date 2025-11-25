using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class CategoriaCapacitacionController : Controller
    {
        //
        // GET: /CategoriaCapacitacion/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarTree()
        {
            List<T_MAE_CATEGORIA_CAPACITACION> listaOpcion = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_LISTA_CATEGORIA();

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_MAE_CATEGORIA_CAPACITACION menu in
                (from o in listaOpcion where o.ID_CATEGORIA_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_MAE_CATEGORIA_CAPACITACION nodo, List<T_MAE_CATEGORIA_CAPACITACION> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_MAE_CATEGORIA_CAPACITACION> listaOpciones = (from o in listaOpcion
                                                         where o.ID_CATEGORIA_ORIGEN == nodo.ID_CATEGORIA_CAPACITACION
                                                         orderby Convert.ToInt32(o.ORDEN) ascending
                                                         select o).ToList<T_MAE_CATEGORIA_CAPACITACION>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_CATEGORIA_CAPACITACION.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_MAE_CATEGORIA_CAPACITACION n in listaOpciones)
            {
                lista.Add(ConstruirNodos(n, listaOpcion));
            }

            Nodos.items = lista;

            return Nodos;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult MoverOpcionGrupo(string Id_Opcion_Source, string Id_Opcion_Target, string Posicion)
        {
            try
            {
                new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_ACTUALIZA_MOVIMIENTO(Id_Opcion_Source, Id_Opcion_Target, Posicion,
                VariablesWeb.oT_Genm_Usuario.ID_USUARIO, DateTime.Now);
            }
            catch (Exception ex)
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
        public ActionResult CategoriaCapacitacion(string Index = "")
        {
            T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION();
                o_MAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION = Index;
                o_MAE_CATEGORIA_CAPACITACION.ORDEN = 0;
            }
            else
            {
                o_MAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION();
                o_MAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION = Index;
                o_MAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_MSELECT_CATEGORIA(o_MAE_CATEGORIA_CAPACITACION);

            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_CategoriaCapacitacion", o_MAE_CATEGORIA_CAPACITACION);
            }

            return View(o_MAE_CATEGORIA_CAPACITACION);
        }

        private bool ValidaSaveCategoria(T_MAE_CATEGORIA_CAPACITACION objCategoria)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objCategoria.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }


            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveCategoria(T_MAE_CATEGORIA_CAPACITACION objCategoria)
        {

            var valido = ValidaSaveCategoria(objCategoria);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objCategoria.FEC_REG = DateTime.Now;
                    objCategoria.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objCategoria.XID_CATEGORIA_CAPACITACION).Trim().Equals(string.Empty))
                    {
                        objCategoria.FEC_REG = Variables.FechaHoy;
                        objCategoria.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCategoria.FLG_ESTADO = true;
                        result = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_INSERT_CATEGORIA(objCategoria);
                    }
                    else
                    {
                        objCategoria.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCategoria.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_UPDATE_CATEGORIA(objCategoria);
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

        [UserSystemAttribute]
        public ActionResult AjusteCapacitacion(string Index = "")
        {
            T_MAE_CATEGORIA_CAPACITACION o_MAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION();
            o_MAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION = Index;
            o_MAE_CATEGORIA_CAPACITACION = new T_MAE_CATEGORIA_CAPACITACION_LN().PRD_MSELECT_CATEGORIA(o_MAE_CATEGORIA_CAPACITACION);
            T_GENM_CATEGORIA_CAPACITACION o_GENM_CATEGORIA_CAPACITACION = new T_GENM_CATEGORIA_CAPACITACION_LN().PRD_MSELECT_HCATEGORIA(o_MAE_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION);
            if (o_GENM_CATEGORIA_CAPACITACION==null)
            {
                o_GENM_CATEGORIA_CAPACITACION = new T_GENM_CATEGORIA_CAPACITACION();
                o_GENM_CATEGORIA_CAPACITACION.XID_CATEGORIA_CAPACITACION = Index;
                o_GENM_CATEGORIA_CAPACITACION.FLG_FRECUENCIA = false;
                o_GENM_CATEGORIA_CAPACITACION.FRECUENCIA = "";
                o_GENM_CATEGORIA_CAPACITACION.FLG_GENERICO = false;
            }

            ViewBag.Categoria = o_MAE_CATEGORIA_CAPACITACION.DESCRIPCION;

            return PartialView("_AjusteCapacitacion", o_GENM_CATEGORIA_CAPACITACION);
        }

        private bool ValidaSaveAjuste(T_GENM_CATEGORIA_CAPACITACION objAjuste)
        {
            ModelState.Clear();
            //declaramos las variables

            //evaluamos mensajes de dsalida segun Condicion
            if (objAjuste.FLG_FRECUENCIA)
            {
                if ( DataUtil.NullString(objAjuste.FRECUENCIA).Length==0)
                {
                    ModelState.AddModelError("FRECUENCIA", "Debe ingresar una frecuencia");
                }
            }


            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveAjuste(T_GENM_CATEGORIA_CAPACITACION objAjuste)
        {

            var valido = ValidaSaveAjuste(objAjuste);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    objAjuste.FEC_REG = Variables.FechaHoy;
                    objAjuste.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAjuste.FEC_ACT = Variables.FechaHoy;
                    objAjuste.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAjuste.FLG_ESTADO = true;
                    objAjuste.FLG_ACTIVO = true;
                    result = new T_GENM_CATEGORIA_CAPACITACION_LN().PRD_INSERT_CONFIG_CATEGORIA(objAjuste);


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
