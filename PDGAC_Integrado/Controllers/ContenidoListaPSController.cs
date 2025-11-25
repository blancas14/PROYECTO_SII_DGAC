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
    public class ContenidoListaPSController : baseController
    {
        //
        // GET: /ContenidoListaPS/        
        [UserSystemAttribute]
        public ActionResult Index(string Index = "")
        {
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

            T_GENM_LISTA_PRUEBA_SEGURIDAD o_Prueba = new T_GENM_LISTA_PRUEBA_SEGURIDAD();
            o_Prueba.XID_LISTA_PRUEBA_SEGURIDAD = Index;
            o_Prueba = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_detalle_lista_ps(o_Prueba, coordinacion_tecnica);

            T_GENM_CONTENIDO_LISTA_PS o_Contenido = new T_GENM_CONTENIDO_LISTA_PS();
            o_Contenido.XID_LISTA_PRUEBA_SEGURIDAD = o_Prueba.XID_LISTA_PRUEBA_SEGURIDAD;
            o_Contenido.DESC_LISTA = o_Prueba.DESCRIPCION;

            return View(o_Contenido);
        }

        [UserSystemAttribute]
        public ActionResult Contenido(string Index = "")
        {
            T_GENM_CONTENIDO_LISTA_PS o_GENM_CONTENIDO_LISTA = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_CONTENIDO_LISTA = new T_GENM_CONTENIDO_LISTA_PS();
                o_GENM_CONTENIDO_LISTA.XID_CONTENIDO_LISTA_PS = Index;
                o_GENM_CONTENIDO_LISTA.l_T_MAE_TIPO_CONTENIDO_PS = new T_MAE_TIPO_CONTENIDO_PS_LN().prd_lista_tipo_contenido();
                o_GENM_CONTENIDO_LISTA.l_T_MAE_FACTOR_PS = new T_MAE_FACTOR_PS_LN().prd_select_factor();
            }
            else
            {

                o_GENM_CONTENIDO_LISTA = new T_GENM_CONTENIDO_LISTA_PS();
                o_GENM_CONTENIDO_LISTA.XID_CONTENIDO_LISTA_PS = Index;
                o_GENM_CONTENIDO_LISTA = new T_GENM_CONTENIDO_LISTA_PS_LN().prd_get_contenido_lista_ps(o_GENM_CONTENIDO_LISTA);
                o_GENM_CONTENIDO_LISTA.l_T_MAE_TIPO_CONTENIDO_PS = new T_MAE_TIPO_CONTENIDO_PS_LN().prd_lista_tipo_contenido();
                o_GENM_CONTENIDO_LISTA.l_T_MAE_FACTOR_PS = new T_MAE_FACTOR_PS_LN().prd_select_factor();
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("Contenido", o_GENM_CONTENIDO_LISTA);
            }

            return View(o_GENM_CONTENIDO_LISTA);
        }

        public JsonResult SaveContenido(T_GENM_CONTENIDO_LISTA_PS objContenidoListaPS)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objContenidoListaPS.FEC_REG = DateTime.Now;
                objContenidoListaPS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objContenidoListaPS.XID_CONTENIDO_LISTA_PS).Trim().Equals(string.Empty))
                {
                    objContenidoListaPS.FEC_REG = Variables.FechaHoy;
                    objContenidoListaPS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objContenidoListaPS.FLG_ESTADO = true;
                    objContenidoListaPS.ORDEN = 0;
                    result = new T_GENM_CONTENIDO_LISTA_PS_LN().prd_inserta_contenido(objContenidoListaPS);
                }
                else
                {
                    objContenidoListaPS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objContenidoListaPS.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_CONTENIDO_LISTA_PS_LN().prd_update_contenido(objContenidoListaPS);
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
                listaps = objContenidoListaPS.XID_LISTA_PRUEBA_SEGURIDAD.Trim(),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult ListarTree(string Index)
        {
            List<T_GENM_CONTENIDO_LISTA_PS> listaOpcion = new T_GENM_CONTENIDO_LISTA_PS_LN().prd_sel_contenido_lista_ps(Index);



            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_GENM_CONTENIDO_LISTA_PS menu in
                (from o in listaOpcion where o.ID_CONTENIDO_ORIGEN == 0 orderby o.ORDEN select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_GENM_CONTENIDO_LISTA_PS nodo, List<T_GENM_CONTENIDO_LISTA_PS> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_GENM_CONTENIDO_LISTA_PS> listaOpciones = (from o in listaOpcion
                                                              where o.ID_CONTENIDO_ORIGEN == nodo.ID_CONTENIDO_LISTA_PS
                                                              orderby Convert.ToInt32(o.ORDEN) ascending
                                                             select o).ToList<T_GENM_CONTENIDO_LISTA_PS>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_CONTENIDO_LISTA_PS.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESC_FACTOR + " - " + nodo.REFERENCIA;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_GENM_CONTENIDO_LISTA_PS n in listaOpciones)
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
                new T_GENM_CONTENIDO_LISTA_PS_LN().prd_actualizar_movimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion, VariablesWeb.oT_Genm_Usuario.ID_USUARIO, DateTime.Now);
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
