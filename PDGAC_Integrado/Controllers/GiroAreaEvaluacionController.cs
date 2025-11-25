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
    public class GiroAreaEvaluacionController : Controller
    {
        //
        // GET: /GiroAreaEvaluacion/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_GIRO_AREA_EVALUACION o_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION();
            o_GENM_GIRO_AREA_EVALUACION.l_GenmGiro = new T_GENM_GIRO_LN().prd_Select_Giro_Area("");
            return View(o_GENM_GIRO_AREA_EVALUACION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarGiroAreEvaluacion(string XID_GIRO, int page = 0, int pageSize = 10)
        {
            List<T_GENM_GIRO_AREA_EVALUACION> l_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION_LN().prd_sel_pag_GiroAreaEvaluacion(XID_GIRO, page, pageSize);
            pageSize = l_GENM_GIRO_AREA_EVALUACION.Count == 0 ? 0 : l_GENM_GIRO_AREA_EVALUACION[0].TotalVirtual;
            return Json(new { l_GENM_GIRO_AREA_EVALUACION = l_GENM_GIRO_AREA_EVALUACION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult GiroAreaEvaluacion(string Index = "")
        {
            T_GENM_GIRO_AREA_EVALUACION o_GENM_GIRO_AREA_EVALUACION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION();
                o_GENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION = Index;
                o_GENM_GIRO_AREA_EVALUACION.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION();
                o_GENM_GIRO_AREA_EVALUACION.XID_GIRO_AREA_EVALUACION = Index;
                o_GENM_GIRO_AREA_EVALUACION = new T_GENM_GIRO_AREA_EVALUACION_LN().prd_Det_GiroAreaEvaluacion(o_GENM_GIRO_AREA_EVALUACION);
            }
            o_GENM_GIRO_AREA_EVALUACION.l_GenmGiro = new T_GENM_GIRO_LN().prd_Select_Giro_Area("");
            o_GENM_GIRO_AREA_EVALUACION.l_Mae_AreaEvaluacion = new T_MAE_AREA_EVALUACION_LN().prd_select_AreaEvaluacion();


            return PartialView("_GiroAreaEvaluacion", o_GENM_GIRO_AREA_EVALUACION);
        }

        public JsonResult SaveGiroAreaEvaluacion(T_GENM_GIRO_AREA_EVALUACION objGiroAreaEvaluacion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (objGiroAreaEvaluacion != null)
            {
                try
                {
                    objGiroAreaEvaluacion.FEC_REG = DateTime.Now;
                    objGiroAreaEvaluacion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objGiroAreaEvaluacion.XID_GIRO_AREA_EVALUACION).Trim().Equals(string.Empty))
                    {
                        objGiroAreaEvaluacion.FEC_REG = Variables.FechaHoy;
                        objGiroAreaEvaluacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objGiroAreaEvaluacion.FLG_ESTADO = true;
                        result = new T_GENM_GIRO_AREA_EVALUACION_LN().prd_insert_GiroAreaEvaluacion(objGiroAreaEvaluacion);
                    }
                    else
                    {
                        objGiroAreaEvaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objGiroAreaEvaluacion.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_GIRO_AREA_EVALUACION_LN().prd_Update_GiroAreaEvaluacion(objGiroAreaEvaluacion);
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
        public ActionResult ItemsEvaluacion(string xid_GiroAreaEval)
        {
            T_GEND_ITEM_GIRO_AREA obj = new T_GEND_ITEM_GIRO_AREA();
            obj.XID_GIRO_AREA_EVALUACION = xid_GiroAreaEval;
            T_GENM_GIRO_AREA_EVALUACION OBJETO = new T_GENM_GIRO_AREA_EVALUACION();
            OBJETO.XID_GIRO_AREA_EVALUACION = xid_GiroAreaEval;
            OBJETO=new T_GENM_GIRO_AREA_EVALUACION_LN().prd_Det_GiroAreaEvaluacion(OBJETO);

            ViewBag.DescripcionTitle = OBJETO.DESC_AREA_EVALUACION;
            return View(obj);
        }

        [UserSystemAttribute]
        public JsonResult ListarTree(string xid_GiroAreaEval)
        {
            List<T_GEND_ITEM_GIRO_AREA> listaOpcion = new T_GEND_ITEM_GIRO_AREA_LN().prd_lista_ItemGiroArea(xid_GiroAreaEval);

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GEND_ITEM_GIRO_AREA menu in
                (from o in listaOpcion where o.ID_ITEM_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_GEND_ITEM_GIRO_AREA nodo, List<T_GEND_ITEM_GIRO_AREA> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_GEND_ITEM_GIRO_AREA> listaOpciones = (from o in listaOpcion
                                                         where o.ID_ITEM_ORIGEN == nodo.ID_ITEM_GIRO_AREA
                                                         orderby Convert.ToInt32(o.ORDEN) ascending
                                                         select o).ToList<T_GEND_ITEM_GIRO_AREA>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_ITEM_GIRO_AREA.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_GEND_ITEM_GIRO_AREA n in listaOpciones)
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
                new T_GEND_ITEM_GIRO_AREA_LN().prd_ActualizarMovimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion,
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
        public ActionResult ItemGiroArea(string Index = "")
        {
            T_GEND_ITEM_GIRO_AREA T_GEND_ITEM_GIRO_AREA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                T_GEND_ITEM_GIRO_AREA = new T_GEND_ITEM_GIRO_AREA();
                T_GEND_ITEM_GIRO_AREA.XID_ITEM_GIRO_AREA = Index;
                T_GEND_ITEM_GIRO_AREA.ORDEN = "0";
                T_GEND_ITEM_GIRO_AREA.FLG_ESTADO = true;
            }
            else
            {
                T_GEND_ITEM_GIRO_AREA = new T_GEND_ITEM_GIRO_AREA();
                T_GEND_ITEM_GIRO_AREA.XID_ITEM_GIRO_AREA = Index;
                T_GEND_ITEM_GIRO_AREA = new T_GEND_ITEM_GIRO_AREA_LN().prd_det_Item(T_GEND_ITEM_GIRO_AREA);

            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ItemGiroArea", T_GEND_ITEM_GIRO_AREA);
            }

            return View(T_GEND_ITEM_GIRO_AREA);
        }

        public JsonResult SaveItem(T_GEND_ITEM_GIRO_AREA objItem)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (objItem!=null)
            {
                try
                {
                    objItem.FEC_REG = DateTime.Now;
                    objItem.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objItem.XID_ITEM_GIRO_AREA).Trim().Equals(string.Empty))
                    {
                        objItem.FEC_REG = Variables.FechaHoy;
                        objItem.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objItem.FLG_ESTADO = true;
                        result = new T_GEND_ITEM_GIRO_AREA_LN().prd_inserta_Item(objItem);
                    }
                    else
                    {
                        objItem.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objItem.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_ITEM_GIRO_AREA_LN().prd_actualiza_Item(objItem);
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
