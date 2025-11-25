using Entidades;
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
    [Obsolete("Esta clase está obsoleto. Usa la clase MenuV2Controller en su lugar.")]
    public class MenuController : baseController
    {
        //
        // GET: /Menu/
        [UserSystemAttribute]
        public ActionResult Index()
        {

            return View();
        }

        [UserSystemAttribute]
        public ActionResult Menu(string Menu = "")
        {
            T_GENM_MENU o_GenmMenu = null;

            if (Menu.Trim().Equals(string.Empty))
            {
                o_GenmMenu = new T_GENM_MENU();
                o_GenmMenu.XMENU = Menu;
            }
            else
            {
                o_GenmMenu = new T_GENM_MENU();
                o_GenmMenu.XMENU = Menu;
                o_GenmMenu = new T_GENM_MENU_LN().prd_detalle_menu(Menu);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarMenu", o_GenmMenu);
            }

            return View(o_GenmMenu);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveMenu(T_GENM_MENU oMenu)
        {
            oMenu.FEC_ACT = Variables.FechaHoy;
            oMenu.FEC_REG = Variables.FechaHoy;
            var valido = TryUpdateModel<T_GENM_MENU>(oMenu);

            if (valido)
            {
                try
                {

                    if (String.IsNullOrEmpty(oMenu.XMENU))
                    {
                        oMenu.FEC_REG = Variables.FechaHoy;
                        oMenu.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        new T_GENM_MENU_LN().prd_inserta_menu(oMenu);
                    }
                    else
                    {
                        oMenu.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oMenu.FEC_ACT = Variables.FechaHoy;
                        new T_GENM_MENU_LN().prd_actualiza_menu(oMenu);
                    }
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
            }

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);


        }

        [UserSystemAttribute]
        public JsonResult ListarTree()
         {
            List<T_GENM_MENU> listaOpcion = new T_GENM_MENU_LN().prd_lista_menu();

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GENM_MENU menu in
                (from o in listaOpcion where o.ID_MENU_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_GENM_MENU nodo, List<T_GENM_MENU> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_GENM_MENU> listaOpciones = (from o in listaOpcion
                                                 where o.ID_MENU_ORIGEN == nodo.ID_MENU
                                                 orderby o.ORDEN ascending
                                               select o).ToList<T_GENM_MENU>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XMENU.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_GENM_MENU n in listaOpciones)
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
                new T_GENM_MENU_LN().prd_ActualizarMovimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion,
                VariablesWeb.oT_Genm_Usuario.ID_USUARIO,  DateTime.Now);
            }
            catch (Exception ex)
            {
                Dictionary<string, object> lista = new Dictionary<string, object>();
                lista.Add("*", ex.Message);
                //Retornamos el objeto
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
