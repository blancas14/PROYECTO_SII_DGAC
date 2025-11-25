using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;

namespace PDGAC_Integrado.Controllers
{
    public class ItemsEvaluacionController : Controller
    {
        //
        // GET: /ItemsEvaluacion/

        [UserSystemAttribute]
        public ActionResult ItemsEvaluacion(string xid_GiroAreaEval)
        {
            ViewBag.xid_GiroAreaEval = xid_GiroAreaEval;
            return View();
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

    }
}
