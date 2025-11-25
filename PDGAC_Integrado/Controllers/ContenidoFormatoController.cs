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
    public class ContenidoFormatoController : baseController
    {
        //
        // GET: /ContenidoFormato/

        [UserSystemAttribute]
        public ActionResult Index(string Index = "")
        {
            T_GENM_FORMATO_AMBIENTAL o_Formato = new T_GENM_FORMATO_AMBIENTAL_LN().prd_detalle_formato(Index);

            T_GENM_CONTENIDO_FORMATO o_Contenido = new T_GENM_CONTENIDO_FORMATO();
            o_Contenido.XID_FORMATO_AMBIENTAL = o_Formato.XID_FORMATO_AMBIENTAL;
            o_Contenido.DESC_FORMATO = o_Formato.CODIGO_FORMATO;

            return View(o_Contenido);
        }

        [UserSystemAttribute]
        public JsonResult ListarTree(string Index)
        {
            List<T_GENM_CONTENIDO_FORMATO> listaOpcion = new T_GENM_CONTENIDO_FORMATO_LN().prd_sel_contenido_formato(Index);



            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GENM_CONTENIDO_FORMATO menu in
                (from o in listaOpcion where o.ID_CONTENIDO_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_GENM_CONTENIDO_FORMATO nodo, List<T_GENM_CONTENIDO_FORMATO> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_GENM_CONTENIDO_FORMATO> listaOpciones = (from o in listaOpcion
                                                              where o.ID_CONTENIDO_ORIGEN == nodo.ID_CONTENIDO_FORMATO
                                                              orderby Convert.ToInt32(o.ORDEN) ascending
                                                            select o).ToList<T_GENM_CONTENIDO_FORMATO>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_CONTENIDO_FORMATO.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_GENM_CONTENIDO_FORMATO n in listaOpciones)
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
                new T_GENM_CONTENIDO_FORMATO_LN().prd_actualizar_movimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion,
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
        public ActionResult Contenido(string Index = "")
        {
            T_GENM_CONTENIDO_FORMATO o_GENM_CONTENIDO_FORMATO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_CONTENIDO_FORMATO = new T_GENM_CONTENIDO_FORMATO();
                o_GENM_CONTENIDO_FORMATO.XID_CONTENIDO_FORMATO = Index;
                o_GENM_CONTENIDO_FORMATO.FLG_ESTADO = true;
            }
            else
            {

                o_GENM_CONTENIDO_FORMATO = new T_GENM_CONTENIDO_FORMATO();
                o_GENM_CONTENIDO_FORMATO.XID_CONTENIDO_FORMATO = Index;
                o_GENM_CONTENIDO_FORMATO = new T_GENM_CONTENIDO_FORMATO_LN().prd_get_contenido_formato(o_GENM_CONTENIDO_FORMATO);
                
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("Contenido", o_GENM_CONTENIDO_FORMATO);
            }

            return View(o_GENM_CONTENIDO_FORMATO);
        }
        public JsonResult SaveContenido(T_GENM_CONTENIDO_FORMATO objContenido)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objContenido.FEC_REG = DateTime.Now;
                objContenido.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objContenido.XID_CONTENIDO_FORMATO).Trim().Equals(string.Empty))
                {
                    objContenido.FEC_REG = Variables.FechaHoy;
                    objContenido.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objContenido.FLG_ESTADO = true;
                    objContenido.ORDEN = 0;
                    result = new T_GENM_CONTENIDO_FORMATO_LN().prd_inserta_contenido(objContenido);
                }
                else
                {
                    objContenido.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objContenido.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_CONTENIDO_FORMATO_LN().prd_actualiza_contenido(objContenido);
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
                listaFormato = objContenido.XID_FORMATO_AMBIENTAL.Trim(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

    }
}
