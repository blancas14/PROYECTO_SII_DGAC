using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    //public class BETreeViewGiro : BETreeView
    //{
    //    public string Id_Direccion_MTC { get; set; }
    //    public string Id_Coordinacion_Tecnica { get; set; }
    //    public string Id_Giro { get; set; }
    //}
    public class DocumentoDGACController : Controller
    {
        [UserSystemAttribute]
        public ActionResult Index()
        {
            var o_Documento = new T_GENM_DOCUMENTO();
            o_Documento.T_GENM_DIRECCIONES_MTC = new T_GENM_DOCUMENTO_LN().prd_select_direccion();

            return View(o_Documento);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetPersonaJuridicas(int draw, int start = 0, int length = 10, string PERSONA_JURIDICA_RZ = "", int ID_DIRECCION_MTC = 0, int ID_COORDINACION_TECNICA = 0, int ID_GIRO = 0)
        {
            var NumPag = Convert.ToInt32(start / length) + 1;

            var CantRegxPag = length;

            var PersonaJuridicas = new T_GENM_DOCUMENTO_LN().prd_pagina_persona_juridica(NumPag, CantRegxPag, PERSONA_JURIDICA_RZ, ID_DIRECCION_MTC, ID_COORDINACION_TECNICA, ID_GIRO);

            var Total = (PersonaJuridicas.Count > 0) ? PersonaJuridicas[0].TotalVirtual : 0;

            var dataTableData = new
            {
                draw = draw,
                recordsTotal = Total,
                recordsFiltered = Total,
                data = PersonaJuridicas
            };

            return Json(dataTableData, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SelectCoordinacionTecnicas(int ID_DIRECCION_MTC = 0)
        {
            List<T_GENM_COORDINACION_TECNICA> CoordinacionTecnicas = new T_GENM_DOCUMENTO_LN().prd_select_coordinacion_tecnicas(ID_DIRECCION_MTC);

            return Json(new { T_GENM_COORDINACION_TECNICAS = CoordinacionTecnicas }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SelectGiros(int ID_COORDINACION_TECNICA = 0)
        {
            List<T_GENM_GIRO> giros = new T_GENM_DOCUMENTO_LN().prd_select_giros(ID_COORDINACION_TECNICA);

            return Json(new { T_GENM_GIROS = giros }, JsonRequestBehavior.AllowGet);
        }

        //[UserSystem]
        //public JsonResult ListarTree() 
        //{
        //    List<T_GENM_DIRECCION_MTC> l_GENM_DIRECCION_MTC = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc();

        //    List<BETreeView> lista_GENM_DIRECCION_MTC = new List<BETreeView>();

        //    foreach (T_GENM_DIRECCION_MTC direccion in l_GENM_DIRECCION_MTC)
        //    {
        //        BETreeView Nodo_DIRECCION_MTC = new BETreeView();
        //        Nodo_DIRECCION_MTC.id ="0"; //direccion.ID_DIRECCION_MTC.ToString();
        //        Nodo_DIRECCION_MTC.expanded = true;
        //        Nodo_DIRECCION_MTC.text = direccion.DESCRIPCION;
        //        Nodo_DIRECCION_MTC.hasChildren = true;
        //        Nodo_DIRECCION_MTC.selected = false;

        //        List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new T_GENM_DIRECCION_MTC_LN().prd_select_coordinacion_tecnica(direccion);

        //        List<BETreeView> lista_GENM_COORDINACION_TECNICA = new List<BETreeView>();

        //        foreach (T_GENM_COORDINACION_TECNICA coordinacion in l_GENM_COORDINACION_TECNICA)
        //        {
        //            BETreeView Nodo_COORDINACION_TECNICA = new BETreeView();
        //            Nodo_COORDINACION_TECNICA.id = "0"; //coordinacion.ID_COORDINACION_TECNICA.ToString();
        //            Nodo_COORDINACION_TECNICA.expanded = true;
        //            Nodo_COORDINACION_TECNICA.text = coordinacion.DESCRIPCION;
        //            Nodo_COORDINACION_TECNICA.hasChildren = true;
        //            Nodo_COORDINACION_TECNICA.selected = false;

        //            List<T_GENM_GIRO> l_GENM_GIRO = new T_GENM_COORDINACION_TECNICA_LN().prd_select_giro(coordinacion);

        //            List<BETreeView> lista_GENM_GIRO = new List<BETreeView>();

        //            foreach (T_GENM_GIRO giro in l_GENM_GIRO)
        //            {
        //                BETreeViewGiro Nodo_GENM_GIRO = new BETreeViewGiro();
        //                Nodo_GENM_GIRO.id = giro.ID_COORDINACIONTEC_GIRO.ToString();
        //                Nodo_GENM_GIRO.expanded = true;
        //                Nodo_GENM_GIRO.text = giro.DESCRIPCION;
        //                Nodo_GENM_GIRO.hasChildren = true;
        //                Nodo_GENM_GIRO.selected = false;
        //                Nodo_GENM_GIRO.Id_Direccion_MTC = direccion.ID_DIRECCION_MTC.ToString();
        //                Nodo_GENM_GIRO.Id_Coordinacion_Tecnica = coordinacion.ID_COORDINACION_TECNICA.ToString();
        //                Nodo_GENM_GIRO.Id_Giro = giro.ID_GIRO.ToString();

        //                lista_GENM_GIRO.Add(Nodo_GENM_GIRO);
        //            }

        //            Nodo_COORDINACION_TECNICA.items = lista_GENM_GIRO;

        //            lista_GENM_COORDINACION_TECNICA.Add(Nodo_COORDINACION_TECNICA);
        //        }

        //        Nodo_DIRECCION_MTC.items = lista_GENM_COORDINACION_TECNICA;

        //        lista_GENM_DIRECCION_MTC.Add(Nodo_DIRECCION_MTC);
        //    }

        //    return Json(lista_GENM_DIRECCION_MTC, JsonRequestBehavior.AllowGet);
        //}

        //public ActionResult BuscaPersonaJuridica(int filtro_Direccion_MTC, int filtro_Coordinacion_Tecnica, int filtro_Giro, string filtro_Razon_Social = "", string filtro_Ruc = "", string filtro_Certificado = "", int hdPag = 1, int hdRegxPag = 5, string btnBuscar = "", bool IsAjaxRequest = true) 
        //{
        //    ViewBag.filtro_Direccion_MTC = filtro_Direccion_MTC;
        //    ViewBag.filtro_Coordinacion_Tecnica = filtro_Coordinacion_Tecnica;
        //    ViewBag.filtro_Giro = filtro_Giro;

        //    List<T_GENM_PERSONA_JURIDICA> l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_persona_juridica(filtro_Coordinacion_Tecnica, filtro_Giro, filtro_Razon_Social, filtro_Ruc, filtro_Certificado, hdPag, hdRegxPag);

        //    if (l_GENM_PERSONA_JURIDICA.Count == 0)
        //    {

        //        l_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_persona_juridica(filtro_Coordinacion_Tecnica, filtro_Giro, filtro_Razon_Social, filtro_Ruc, filtro_Certificado, 1, hdRegxPag);
        //    }

        //    if (l_GENM_PERSONA_JURIDICA.Count > 0)
        //    {
        //        l_GENM_PERSONA_JURIDICA[0].CantRegxPag = hdRegxPag;
        //        l_GENM_PERSONA_JURIDICA[0].Pagina = hdPag;
        //    }

        //    if (IsAjaxRequest && Request.IsAjaxRequest())
        //    {
        //        return PartialView("_ListaPersonaJuridica", l_GENM_PERSONA_JURIDICA);
        //    }

        //    return PartialView(l_GENM_PERSONA_JURIDICA);
        //}

        [UserSystemAttribute]
        public ActionResult NewDocumento(int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO, int ID_PERSONA_JURIDICA)
        {
            T_GENM_DOCUMENTO o_Documento = new T_GENM_DOCUMENTO();
            o_Documento.ID_DIRECCION_MTC = ID_DIRECCION_MTC;
            o_Documento.ID_COORDINACION_TECNICA = ID_COORDINACION_TECNICA;
            o_Documento.ID_GIRO = ID_GIRO;
            o_Documento.ID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA;

            return PartialView(o_Documento);
        }

        //public ActionResult EditDocumentoDGAC(T_GENM_DOCUMENTO o_Genm_Documento)
        //{
        //    T_GENM_DOCUMENTO o_GENM_DOCUMENTO = new T_GENM_DOCUMENTO_LN().prd_detalle_documento(o_Genm_Documento);

        //    //ComboFaseDocumento();

        //    if (Request.IsAjaxRequest())
        //    {
        //        return PartialView("_EditarDocumentoDGAC", o_GENM_DOCUMENTO);
        //    }

        //    return View(o_GENM_DOCUMENTO);
        //}

        //private void ComboFaseDocumento()
        //{
        //    List<SelectListItem> l_FASE_DOCUMENTO = ;
        //    ViewBag.l_FASE_DOCUMENTO = l_FASE_DOCUMENTO;
        //}

        [UserSystemAttribute]
        public ActionResult ShowDocumentos(int ID_DIRECCION_MTC, int ID_COORDINACION_TECNICA, int ID_GIRO, int ID_PERSONA_JURIDICA, string RAZON_SOCIAL) 
        {
            T_GENM_DOCUMENTO o_Documento = new T_GENM_DOCUMENTO();
            o_Documento.ID_DIRECCION_MTC = ID_DIRECCION_MTC;
            o_Documento.ID_COORDINACION_TECNICA = ID_COORDINACION_TECNICA;
            o_Documento.ID_GIRO = ID_GIRO;
            o_Documento.ID_PERSONA_JURIDICA = ID_PERSONA_JURIDICA;
            o_Documento.PERSONA_JURIDICA_RZ = RAZON_SOCIAL;

            return PartialView(o_Documento);
        }

        public ActionResult GetDocumentos(int draw, int start = 0, int length = 10, int FASE_DOCUMENTO = 0, int ID_PERSONA_JURIDICA = 0, int ID_DIRECCION_MTC = 0, int ID_COORDINACION_TECNICA = 0, int ID_GIRO = 0)
        {
            var NumPag = Convert.ToInt32(start / length) + 1;

            var CantRegxPag = length;

            var Documentos = new T_GENM_DOCUMENTO_LN().prd_pagina_documento2(NumPag, CantRegxPag, FASE_DOCUMENTO, ID_PERSONA_JURIDICA, ID_DIRECCION_MTC, ID_COORDINACION_TECNICA, ID_GIRO);

            var Total = (Documentos.Count > 0) ? Documentos[0].TotalVirtual : 0;

            var dataTableData = new
            {
                draw = draw,
                recordsTotal = Total,
                recordsFiltered = Total,
                data = Documentos
            };
            return Json(dataTableData, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DownloadDocumento(int ID_DOCUMENTO)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

            var o_Documento = new T_GENM_DOCUMENTO();
            o_Documento.ID_DOCUMENTO = ID_DOCUMENTO;
            o_Documento  = new T_GENM_DOCUMENTO_LN().prd_detalle_documento(o_Documento);
            byte[] bytes = System.IO.File.ReadAllBytes(o_Documento.RUTA_DOCUMENTO);
            return File(o_Documento.RUTA_DOCUMENTO, "application/pdf");
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, T_GENM_DOCUMENTO o_Genm_Documento, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDocumentos"];

                string Ruta_Documento = @"\\" + server 
                    + @"\" + carpeta 
                    + @"\" + o_Genm_Documento.ID_DIRECCION_MTC
                    + @"\" + o_Genm_Documento.ID_COORDINACION_TECNICA
                    + @"\" + o_Genm_Documento.ID_GIRO
                    + @"\" + o_Genm_Documento.ID_PERSONA_JURIDICA
                    + @"\" + o_Genm_Documento.FASE_DOCUMENTO;

                //string Ruta_Documento = @"\\mtc-dvfs01\d$\DOCUMENTO_DGAC";

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + Archivo.FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    return false; 
                }
                
                message = Ruta_Documento;
                
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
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

        [UserSystem]
        public JsonResult DeleteDocumento(T_GENM_DOCUMENTO o_Genm_Documento) 
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            try
            {
                result = new T_GENM_DOCUMENTO_LN().prd_eliminar_documento(o_Genm_Documento);
                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    DeleteArchivoFisico(result["ruta"].ToString());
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
        public JsonResult SaveDocumento(T_GENM_DOCUMENTO o_Genm_Documento, HttpPostedFileBase Documento_Adjunto)
        {
            o_Genm_Documento.FEC_ACT = DateTime.Now;
            o_Genm_Documento.FEC_REG = DateTime.Now;
            
            var valido = TryUpdateModel<T_GENM_DOCUMENTO>(o_Genm_Documento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Documento_Adjunto == null) 
            {
                valido = false;
                ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Debe Adjuntar el documento");
            }
            else if (Documento_Adjunto.ContentType != "application/pdf")
            {
                valido = false;
                ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Solo se permite guardar archivos PDF");
            }

            if (valido)
            {
                try
                {
                    string message = "";

                    if (SaveArchivoFisico(Documento_Adjunto, o_Genm_Documento, out message))
                    {        
                        if (o_Genm_Documento.ID_DOCUMENTO == 0)
                        {
                            o_Genm_Documento.FEC_REG = Variables.FechaHoy;
                            o_Genm_Documento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Genm_Documento.RUTA_DOCUMENTO = message;
                            result = new T_GENM_DOCUMENTO_LN().prd_inserta_documento(o_Genm_Documento);
                        }
                        else
                        {
                            o_Genm_Documento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Genm_Documento.FEC_ACT = Variables.FechaHoy;
                            result = new T_GENM_DOCUMENTO_LN().prd_actualiza_documento(o_Genm_Documento);
                        }
                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(message);

                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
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
    }
}
