using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class UnidadOrganicaDGACController : Controller
    {
        //
        // GET: /UnidadOrganicaDGAC/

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
        public JsonResult MoverOpcionGrupo(string Id_Opcion_Source, string Id_Opcion_Target, string Posicion)
        {
            try
            {
                new T_MAE_UNIDAD_ORGANICA_LN().prd_ActualizarMovimiento_menu(Id_Opcion_Source, Id_Opcion_Target, Posicion,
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
            if (orden == null)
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

        [UserSystemAttribute]
        public ActionResult Jefatura(string IndexMenu = "", string nombre = "")
        {

            T_GENM_FIRMA_RESPONSABLE_DGAC o_GENM_FIRMA_RESPONSABLE_DGAC = null;

            o_GENM_FIRMA_RESPONSABLE_DGAC = new T_GENM_FIRMA_RESPONSABLE_DGAC();
            o_GENM_FIRMA_RESPONSABLE_DGAC.XID_UNIDAD_ORGANICA = IndexMenu;
            o_GENM_FIRMA_RESPONSABLE_DGAC.DESCRIPCION = nombre;
            ViewBag.Cabecera = "Responsable de : " + o_GENM_FIRMA_RESPONSABLE_DGAC.DESCRIPCION;
            ViewBag.L_T_MAE_CARGO = new T_GENM_CARGO_LN().prd_select_cargo();

            T_GENM_FIRMA_RESPONSABLE_DGAC obj = new T_GENM_FIRMA_RESPONSABLE_DGAC_LN().Prd_Detalle_Firma_Responsable_DGAC(IndexMenu);
            if(obj!=null)
            {
                o_GENM_FIRMA_RESPONSABLE_DGAC.XID_FIRMA_RESPONSABLE_DGAC = obj.XID_FIRMA_RESPONSABLE_DGAC;
                o_GENM_FIRMA_RESPONSABLE_DGAC.XID_USUARIO = obj.XID_USUARIO;
                o_GENM_FIRMA_RESPONSABLE_DGAC.XCARGO = obj.XCARGO;
                o_GENM_FIRMA_RESPONSABLE_DGAC.NOM_FIRMA = obj.NOM_FIRMA;
                o_GENM_FIRMA_RESPONSABLE_DGAC.FLG_ENCARGATURA = obj.FLG_ENCARGATURA;
                o_GENM_FIRMA_RESPONSABLE_DGAC.FULL_NAME_PERSONA_NATURAL = obj.FULL_NAME_PERSONA_NATURAL;
            }

            return PartialView("_Jefatura", o_GENM_FIRMA_RESPONSABLE_DGAC);

        }

        [UserSystemAttribute]
        public ActionResult SearchPersonaNatural(string NOMBRE_EVALUADOR_AUT = "")
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Select_Colaborador(NOMBRE_EVALUADOR_AUT);
            List<Object> referenceObject = new List<Object>();

            foreach (var item in T_GENM_PERSONA_NATURALES)
            {
                var obj = new
                {
                    XID_USUARIO = item.XID_USUARIO,
                    NOMBRE_COMPLETO = item.NOMBRE_COMPLETO + " - " + item.NUMERO_DOCUMENTO
                };
                referenceObject.Add(obj);
            }

            return Json(new { T_GENM_PERSONA_NATURALES = referenceObject }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public JsonResult SaveJefatura (T_GENM_FIRMA_RESPONSABLE_DGAC o_GENM_FIRMA_RESPONSABLE_DGAC, HttpPostedFileBase Firma_Adjunto)
        {

            var valido = TryUpdateModel<T_GENM_FIRMA_RESPONSABLE_DGAC>(o_GENM_FIRMA_RESPONSABLE_DGAC);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string message = "";
            string Nombre_Archivo_Firma = "";
            string Ruta_Firma = "";

            if(valido)
            {
                if (Firma_Adjunto == null)
                {
                    lista.Add("*", "Debe asignar una firma para el jefe de area");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else {
                    try
                    {
                        if (SaveArchivoFisico(Firma_Adjunto, out Nombre_Archivo_Firma, out Ruta_Firma, out message))
                        {
                            o_GENM_FIRMA_RESPONSABLE_DGAC.FEC_REG = Variables.FechaHoy;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.FEC_ACT = Variables.FechaHoy;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GENM_FIRMA_RESPONSABLE_DGAC.NOM_FIRMA = Nombre_Archivo_Firma;

                            result = new T_GENM_FIRMA_RESPONSABLE_DGAC_LN().Prd_Insertar_Firma_Responsable_DGAC(o_GENM_FIRMA_RESPONSABLE_DGAC);
                        }
                        else
                        {
                            lista.Add("*", message);
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    catch (Exception ex)
                    {
                        DeleteArchivoFisico(Ruta_Firma);
                        lista.Add("*", ex.Message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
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
        public bool SaveArchivoFisico(HttpPostedFileBase Firma_Adjunto, out string Nombre_Archivo_Firma, out string Ruta_Firma, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaJefaturaDGAC"];

                if (Firma_Adjunto == null)
                {
                    Nombre_Archivo_Firma = "";
                    Ruta_Firma = "";
                }
                else
                {
                    string Ruta_Documento_Firma =
                      @"\\" + server
                    + @"\" + carpeta_fotos;

                    string extension_Firma = Path.GetExtension(Firma_Adjunto.FileName);
                    string NombreArchivoFirma = DateTime.Now.ToString("yyyyMMddhhmmss") + extension_Firma;

                    if (!System.IO.Directory.Exists(Ruta_Documento_Firma))
                    {
                        System.IO.Directory.CreateDirectory(Ruta_Documento_Firma);
                    }

                    Ruta_Documento_Firma = Ruta_Documento_Firma + @"\" + NombreArchivoFirma;

                    if (!System.IO.File.Exists(Ruta_Documento_Firma))
                    {
                        Firma_Adjunto.SaveAs(Ruta_Documento_Firma);
                    }
                    else
                    {
                        message = "Ya existe un documento con el mismo nombre.";
                        Nombre_Archivo_Firma = "";
                        Ruta_Firma = "";
                        return false;
                    }

                    Nombre_Archivo_Firma = NombreArchivoFirma;
                    Ruta_Firma = Ruta_Documento_Firma;

                }

                message = "Correcto";
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo_Firma = "";
                Ruta_Firma = "";
            }
            return false;
        }


        [UserSystem]
        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}
