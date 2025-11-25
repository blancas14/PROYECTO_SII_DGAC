using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class CarpetasProyectoController : baseController
    {
        //
        // GET: /CarpetasProyecto/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public JsonResult ListarTree()
        {
            List<T_MAE_CARPETA_DGAC> listaOpcion = new T_MAE_CARPETA_PROYECTO_LN().prd_lista_carpeta_dgac();

            List<BETreeView> TreeviewNodes = new List<BETreeView>();

            foreach (T_MAE_CARPETA_DGAC menu in
                (from o in listaOpcion where o.ID_CARPETA_ORIGEN == 0 orderby o.ORDEN ascending select o))
            {
                TreeviewNodes.Add(ConstruirNodos(menu, listaOpcion));
            }

            return Json(TreeviewNodes, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public BETreeView ConstruirNodos(T_MAE_CARPETA_DGAC nodo, List<T_MAE_CARPETA_DGAC> listaOpcion)
        {
            List<BETreeView> lista = new List<BETreeView>();
            List<T_MAE_CARPETA_DGAC> listaOpciones = (from o in listaOpcion
                                                      where o.ID_CARPETA_ORIGEN == nodo.ID_CARPETA_DGAC
                                                      orderby Convert.ToInt32(o.ORDEN) ascending
                                                      select o).ToList<T_MAE_CARPETA_DGAC>();

            BETreeView Nodos = new BETreeView();
            Nodos.id = nodo.XID_CARPETA_DGAC.Trim();
            Nodos.expanded = true;
            Nodos.text = nodo.DESCRIPCION;
            Nodos.hasChildren = true;
            Nodos.selected = false;

            foreach (T_MAE_CARPETA_DGAC n in listaOpciones)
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
                new T_MAE_CARPETA_PROYECTO_LN().prd_actualizar_movimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion,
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
        public ActionResult Dependencia(string Index = "")
        {
            T_MAE_CARPETA_DGAC o_MAE_CARPETA_DGAC = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_CARPETA_DGAC = new T_MAE_CARPETA_DGAC();
                o_MAE_CARPETA_DGAC.XID_CARPETA_DGAC = Index;
            }
            else
            {
                o_MAE_CARPETA_DGAC = new T_MAE_CARPETA_DGAC();
                o_MAE_CARPETA_DGAC.XID_CARPETA_DGAC = Index;
                o_MAE_CARPETA_DGAC = new T_MAE_CARPETA_PROYECTO_LN().prd_det_dependencia(o_MAE_CARPETA_DGAC);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("Dependencia", o_MAE_CARPETA_DGAC);
            }

            return View(o_MAE_CARPETA_DGAC);
        }

        public JsonResult SaveDependencia(T_MAE_CARPETA_DGAC objDependencia)
        {

            //var valido = ValidaSaveDependencia(objDependencia);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDependencia.FEC_REG = DateTime.Now;
                objDependencia.FEC_ACT = DateTime.Now;
                objDependencia.DESCRIPCION = Regex.Replace(objDependencia.DESCRIPCION, @"[^\w\s.!@$%^&*()\-\/]+", "");

                if (DataUtil.NullString(objDependencia.XID_CARPETA_DGAC).Trim().Equals(string.Empty))
                {
                    objDependencia.FEC_REG = Variables.FechaHoy;
                    objDependencia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDependencia.FLG_ESTADO = true;
                    objDependencia.ORDEN = 0;
                    result = new T_MAE_CARPETA_PROYECTO_LN().prd_inserta_carpeta(objDependencia);
                }
                else
                {
                    objDependencia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDependencia.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_CARPETA_PROYECTO_LN().prd_actualiza_carpeta(objDependencia);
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

        public bool ValidaSaveDependencia(T_MAE_CARPETA_DGAC oDependencia)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oDependencia.DESCRIPCION;
            string orden = oDependencia.ORDEN.ToString();

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }
            if (orden == null)
            {
                ModelState.AddModelError("ORDEN", "Debe Ingresar el Orden");
            }


            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public ActionResult CarpetaCompartida(string IndexMenu = "", string nombre = "")
        {

            T_GEND_CARPETA_COMPARTIDA o_GEND_CARPETA_COMPARTIDA = null;

            o_GEND_CARPETA_COMPARTIDA = new T_GEND_CARPETA_COMPARTIDA();
            o_GEND_CARPETA_COMPARTIDA.XID_CARPETA_DGAC = IndexMenu;
            o_GEND_CARPETA_COMPARTIDA.DESCRIPCION = nombre;
            ViewBag.Cabecera = "Compartir la carpeta '" + o_GEND_CARPETA_COMPARTIDA.DESCRIPCION + "' con otros";
            o_GEND_CARPETA_COMPARTIDA.l_T_MAE_PERMISO_CARPETA = new T_MAE_PERMISO_CARPETA_LN().prd_lista_permiso_carpeta();

            return PartialView("CarpetaCompartida", o_GEND_CARPETA_COMPARTIDA);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCompartidos(string Index)
        {
            List<T_GEND_CARPETA_COMPARTIDA> l_COMPARTIDO = new T_MAE_CARPETA_PROYECTO_LN().prd_lista_carpeta_compartida(Index);

            return Json(new { l_COMPARTIDO = l_COMPARTIDO });
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarPersonal(string In_Criterio)
        {
            string message = "";

            In_Criterio = "%" + In_Criterio + "%";
            List<BEPersonal> l_Autocomplete = new List<BEPersonal>();

            try
            {
                l_Autocomplete = new T_MAE_CARPETA_PROYECTO_LN().prd_lista_personal(In_Criterio);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveColaborador(string Index, T_GEND_CARPETA_COMPARTIDA objCompartidos, List<string> l_Permiso)
        {

            Dictionary<string, object> listaDelete = new Dictionary<string, object>();
            Dictionary<string, object> listaCompartido = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            bool flag = true;

            try
            {
                T_GEND_CARPETA_COMPARTIDA o_delete_compartidos = new T_GEND_CARPETA_COMPARTIDA();
                o_delete_compartidos.XID_CARPETA_DGAC = Index;
                o_delete_compartidos.FEC_ACT = Variables.FechaHoy;
                o_delete_compartidos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_delete_compartidos.ID_PERSONA_NATURAL = objCompartidos.ID_PERSONA_NATURAL;

                listaDelete = new T_MAE_CARPETA_PROYECTO_LN().prd_delete_carpeta_compartida(o_delete_compartidos);

                if (!Convert.ToBoolean(listaDelete["flag"]))
                {
                    listaError.Add("*", listaDelete["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (objCompartidos != null)
                    {
                        string Idx_Permisos = String.Join(",", l_Permiso.ToArray());

                        List<T_MAE_CARPETA_DGAC> listaOpcion = new T_MAE_CARPETA_PROYECTO_LN().prd_lista_carpeta_dgac();

                        int Id_Carpeta = Convert.ToInt32(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));

                        flag = CrearListaCarpetasTotal(listaOpcion, objCompartidos, Id_Carpeta, Idx_Permisos);

                        if (flag)
                        {
                            if (DataUtil.NullString(objCompartidos.XID_CARPETA_COMPARTIDA).Trim().Equals(string.Empty))
                            {

                                objCompartidos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objCompartidos.FEC_REG = Variables.FechaHoy;
                                objCompartidos.XID_PERMISOS = Idx_Permisos;
                                objCompartidos.ID_PERFIL = (int)EnumPerfil.Repositorio_Proyecto_User;
                                listaCompartido = new T_MAE_CARPETA_PROYECTO_LN().prd_inserta_carpeta_compartida(objCompartidos);

                            }
                            /*else
                            {
                                objCompartidos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                objCompartidos.FEC_ACT = Variables.FechaHoy;
                                listaCompartido = new T_MAE_CARPETA_PROYECTO_LN().prd_update_carpeta_compartida(objCompartidos);
                            }*/

                            if (!Convert.ToBoolean(listaCompartido["flag"]))
                            {
                                listaError.Add("*", listaCompartido["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = listaError
                                }, JsonRequestBehavior.AllowGet);
                            }
                        }
                        else
                        {
                            listaError.Add("*", "Error al compartir la carpeta");
                            return Json(new
                            {
                                rpta = false,
                                errores = listaError
                            }, JsonRequestBehavior.AllowGet);
                        }

                    }

                }



            }
            catch (Exception ex)
            {

                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public bool CrearListaCarpetasTotal(List<T_MAE_CARPETA_DGAC> oList, T_GEND_CARPETA_COMPARTIDA obj, int idCarpeta, string Idx_Permisos)
        {
            Dictionary<string, object> listaInsert = new Dictionary<string, object>();

            List<T_MAE_CARPETA_DGAC> oFil = oList.Where(o => o.ID_CARPETA_ORIGEN == idCarpeta).OrderBy(o => o.DESCRIPCION).ToList();

            if (oFil.Any())
            {
                foreach (T_MAE_CARPETA_DGAC carpeta in oFil)
                {
                    T_GEND_CARPETA_COMPARTIDA o_TGEND_CARPETA_COMPARTIDA = new T_GEND_CARPETA_COMPARTIDA();

                    o_TGEND_CARPETA_COMPARTIDA.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(carpeta.ID_CARPETA_DGAC.ToString(), VariablesWeb.AuthKey);
                    o_TGEND_CARPETA_COMPARTIDA.ID_PERSONA_NATURAL = obj.ID_PERSONA_NATURAL;
                    o_TGEND_CARPETA_COMPARTIDA.OBSERVACION = obj.OBSERVACION;
                    o_TGEND_CARPETA_COMPARTIDA.ID_CARPETA_DGAC = carpeta.ID_CARPETA_DGAC;
                    o_TGEND_CARPETA_COMPARTIDA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_TGEND_CARPETA_COMPARTIDA.FEC_REG = Variables.FechaHoy;
                    o_TGEND_CARPETA_COMPARTIDA.XID_PERMISOS = Idx_Permisos;
                    o_TGEND_CARPETA_COMPARTIDA.ID_PERFIL = (int)EnumPerfil.Repositorio_Proyecto_User;


                    listaInsert = new T_MAE_CARPETA_PROYECTO_LN().prd_inserta_carpeta_compartida(o_TGEND_CARPETA_COMPARTIDA);

                    if (!Convert.ToBoolean(listaInsert["flag"]))
                    {
                        return false;
                    }

                    CrearListaCarpetasTotal(oList, obj, carpeta.ID_CARPETA_DGAC, Idx_Permisos);
                }

            }

            return true;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarCompartidos(T_GEND_CARPETA_COMPARTIDA objCompartidos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            bool flag = true;

            try
            {

                List<T_MAE_CARPETA_DGAC> listaOpcion = new T_MAE_CARPETA_PROYECTO_LN().prd_lista_carpeta_dgac();

                int Id_Carpeta = Convert.ToInt32(CShrapEncryption.DecryptString(objCompartidos.XID_CARPETA_DGAC, VariablesWeb.AuthKey));

                flag = EliminarCarpetaCompartida(listaOpcion, objCompartidos, Id_Carpeta);

                if (flag)
                {
                    objCompartidos.FEC_ACT = Variables.FechaHoy;
                    objCompartidos.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_CARPETA_PROYECTO_LN().prd_quitar_carpeta_compartida(objCompartidos);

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
        public bool EliminarCarpetaCompartida(List<T_MAE_CARPETA_DGAC> oList, T_GEND_CARPETA_COMPARTIDA obj, int idCarpeta)
        {
            Dictionary<string, object> listaDelete = new Dictionary<string, object>();

            List<T_MAE_CARPETA_DGAC> oFil = oList.Where(o => o.ID_CARPETA_ORIGEN == idCarpeta).ToList();

            if (oFil.Any())
            {
                foreach (T_MAE_CARPETA_DGAC carpeta in oFil)
                {
                    T_GEND_CARPETA_COMPARTIDA o_TGEND_CARPETA_COMPARTIDA = new T_GEND_CARPETA_COMPARTIDA();

                    o_TGEND_CARPETA_COMPARTIDA.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(carpeta.ID_CARPETA_DGAC.ToString(), VariablesWeb.AuthKey);
                    o_TGEND_CARPETA_COMPARTIDA.ID_PERSONA_NATURAL = obj.ID_PERSONA_NATURAL;
                    o_TGEND_CARPETA_COMPARTIDA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_TGEND_CARPETA_COMPARTIDA.FEC_ACT = Variables.FechaHoy;

                    listaDelete = new T_MAE_CARPETA_PROYECTO_LN().prd_quitar_carpeta_compartida(o_TGEND_CARPETA_COMPARTIDA);

                    if (!Convert.ToBoolean(listaDelete["flag"]))
                    {
                        return false;
                    }

                    EliminarCarpetaCompartida(oList, obj, carpeta.ID_CARPETA_DGAC);
                }

            }

            return true;
        }

        public bool EliminarCarpeta(List<T_MAE_CARPETA_DGAC> oList, int idCarpeta)
        {
            Dictionary<string, object> listaDelete = new Dictionary<string, object>();

            List<T_MAE_CARPETA_DGAC> oFil = oList.Where(o => o.ID_CARPETA_ORIGEN == idCarpeta).ToList();

            if (oFil.Any())
            {
                foreach (T_MAE_CARPETA_DGAC carpeta in oFil)
                {
                    T_MAE_CARPETA_DGAC o_Carpeta = new T_MAE_CARPETA_DGAC();

                    o_Carpeta.XID_CARPETA_DGAC = CShrapEncryption.EncryptString(carpeta.ID_CARPETA_DGAC.ToString(), VariablesWeb.AuthKey);
                    o_Carpeta.FLG_ESTADO = false;
                    o_Carpeta.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Carpeta.FEC_ACT = Variables.FechaHoy;

                    listaDelete = new T_MAE_CARPETA_PROYECTO_LN().prd_delete_carpeta(o_Carpeta);

                    if (!Convert.ToBoolean(listaDelete["flag"]))
                    {
                        return false;
                    }

                    EliminarCarpeta(oList, carpeta.ID_CARPETA_DGAC);
                }

            }

            return true;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarCarpeta(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            bool flag = true;

            try
            {

                List<T_MAE_CARPETA_DGAC> listaOpcion = new T_MAE_CARPETA_PROYECTO_LN().prd_lista_carpeta_dgac();

                int Id_Carpeta = Convert.ToInt32(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));

                flag = EliminarCarpeta(listaOpcion, Id_Carpeta);

                if (flag)
                {
                    T_MAE_CARPETA_DGAC o_Carpeta = new T_MAE_CARPETA_DGAC();

                    o_Carpeta.XID_CARPETA_DGAC = Index;
                    o_Carpeta.FLG_ESTADO = false;
                    o_Carpeta.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Carpeta.FEC_ACT = Variables.FechaHoy;

                    result = new T_MAE_CARPETA_PROYECTO_LN().prd_delete_carpeta(o_Carpeta);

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
    }
}
