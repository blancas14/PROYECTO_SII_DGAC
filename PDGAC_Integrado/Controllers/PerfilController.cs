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
    [Obsolete("Esta clase está obsoleto. Usa la clase PerfilV2Controller en su lugar.")]
    public class PerfilController : baseController
    {
        //
        // GET: /Perfil/
        [UserSystem]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GENM_PERFIL> lT_Genm_Perfil = new T_GENM_PERFIL_LN().prd_pagina_perfil(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (lT_Genm_Perfil.Count == 0)
            {
                lT_Genm_Perfil = new T_GENM_PERFIL_LN().prd_pagina_perfil(filtro, 1, hdRegxPag_otragrilla);
            }

            if (lT_Genm_Perfil.Count > 0)
            {
                lT_Genm_Perfil[0].CantRegxPag = hdRegxPag_otragrilla;
                lT_Genm_Perfil[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaPerfil", lT_Genm_Perfil);
            }
            else
            {
                return View(lT_Genm_Perfil);
            }
        }

        [UserSystem]
        [HttpGet]
        public ActionResult Perfil(string Perfil = "")
        {
            T_GENM_PERFIL oT_Genm_Perfil = null;

            if (Perfil.Trim().Equals(string.Empty))
            {
                oT_Genm_Perfil = new T_GENM_PERFIL();
                oT_Genm_Perfil.XPERFIL = Perfil;
            }
            else
            {
                oT_Genm_Perfil = new T_GENM_PERFIL();
                oT_Genm_Perfil.XPERFIL = Perfil;
                oT_Genm_Perfil = new T_GENM_PERFIL_LN().prd_detalle_perfil(oT_Genm_Perfil);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarPerfil", oT_Genm_Perfil);
            }

            return View(oT_Genm_Perfil);
        }
        [UserSystem]
        [HttpPost]
        public JsonResult SavePerfil(T_GENM_PERFIL oPerfil)
        {
            oPerfil.FEC_ACT = DateTime.Now;
            oPerfil.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_PERFIL>(oPerfil);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oPerfil.FEC_ACT = Variables.FechaHoy;
                    oPerfil.ID_USUARIO_ACT = 0;
                    if (oPerfil.XPERFIL.Trim().Equals(string.Empty))
                    {
                        oPerfil.FEC_REG = Variables.FechaHoy;
                        oPerfil.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PERFIL_LN().prd_inserta_perfil(oPerfil);
                    }
                    else
                    {
                        oPerfil.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPerfil.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_PERFIL_LN().prd_actualiza_perfil(oPerfil);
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

        [UserSystem]
        [HttpGet]
        public ActionResult PerfilMenu(string Perfil)
        {
            T_GENM_PERFIL o_T_Genm_Perfil = new T_GENM_PERFIL();
            o_T_Genm_Perfil.XPERFIL = Perfil;

            if (Request.IsAjaxRequest())
            {
                return PartialView("PerfilMenu", o_T_Genm_Perfil);
            }

            return View(o_T_Genm_Perfil);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult PerfilUrl(string Perfil)
        {
            T_GEND_PERFIL_URL o_Perfil_Url = new T_GEND_PERFIL_URL();
            o_Perfil_Url.XPERFIL = Perfil;

            if (Request.IsAjaxRequest())
            {
                return PartialView("PerfilUrl", o_Perfil_Url);
            }

            return View(o_Perfil_Url);
        }

        [UserSystem]
        public ActionResult ListarPerfilUrl(string objPerfil, int page = 0, int pageSize = 10)
        {
            List<T_GEND_PERFIL_URL> l_PERFIL_URL = new T_GEND_PERFIL_URL_LN().prd_sel_pag_perfil_url(objPerfil, page, pageSize);

            pageSize = l_PERFIL_URL.Count == 0 ? 0 : l_PERFIL_URL[0].TotalVirtual;

            return Json(new { pageSize = pageSize, l_PERFIL_URL = l_PERFIL_URL }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SavePerfilUrl(T_GEND_PERFIL_URL objModelo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objModelo.FEC_REG = DateTime.Now;

                if (DataUtil.NullString(objModelo.XID_PERFIL_URL).Trim().Equals(string.Empty))
                {
                    objModelo.FEC_REG = Variables.FechaHoy;
                    objModelo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objModelo.FLG_ESTADO = true;
                    result = new T_GEND_PERFIL_URL_LN().prd_inserta_perfil_url(objModelo);

                }
                else
                {
                    objModelo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objModelo.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_PERFIL_URL_LN().prd_Eliminar_Perfil_Url(objModelo);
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

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public JsonResult ListarTree(string Perfil)
        {
            List<T_GENM_MENU> lT_Genm_Menu = new T_GENM_MENU_LN().prd_lista_menu2(Perfil);
            lT_Genm_Menu = (from o in lT_Genm_Menu where o.FLG_ESTADO == true select o).ToList<T_GENM_MENU>();

            List<T_GENM_PERFIL> listaPerfilOpcion = new T_GENM_PERFIL_LN().prd_lista_menu_perfil(Perfil);

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GENM_MENU menu in (from o in lT_Genm_Menu where o.ID_MENU_ORIGEN == 0 select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, lT_Genm_Menu, listaPerfilOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SaveMenuPerfil(List<T_GEND_MENU_PERFIL> oMenuPerfil)
        {
            var valido = true;

            try
            {
                foreach (T_GEND_MENU_PERFIL o_T_Genm_Menu_Perfil in oMenuPerfil)
                {
                    o_T_Genm_Menu_Perfil.FEC_REG = Variables.FechaHoy;
                    o_T_Genm_Menu_Perfil.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    new T_GEND_MENU_PERFIL_LN().prd_menu_perfil_actualiza(o_T_Genm_Menu_Perfil);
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

            return Json(new
            {
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public BETreeView ConstruirNodos(T_GENM_MENU nodo, List<T_GENM_MENU> listaOpcion, List<T_GENM_PERFIL> listaPerfilOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_GENM_MENU> listaOpciones = (from o in listaOpcion where o.ID_MENU_ORIGEN == nodo.ID_MENU select o).ToList<T_GENM_MENU>();

            T_GENM_PERFIL oPerfilOcion = listaPerfilOpcion.Find(op => op.XMENU == nodo.XMENU);

            string IdPerfilOpcion = "0";

            if (oPerfilOcion != null) IdPerfilOpcion = oPerfilOcion.XMENU_PERFIL.ToString();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XMENU.ToString();// --+"_" + IdPerfilOpcion;
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;
            Nodos.@checked = oPerfilOcion == null ? false : true;

            foreach (T_GENM_MENU n in listaOpciones)
            {
                lista.Add(ConstruirNodos(n, listaOpcion, listaPerfilOpcion));
            }

            Nodos.items = lista;

            return Nodos;
        }
    }
}
