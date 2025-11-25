using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class BandejaInfraccionController : Controller
    {
        //
        // GET: /InfraccionAereo/
        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_INFRACCION o_T_GENM_INFRACCION = new T_GENM_INFRACCION();

            o_T_GENM_INFRACCION.l_MAE_TIPO_INFRACTOR = new T_MAE_TIPO_INFRACTOR_LN().prd_sel_pag_tipo_infractor("", 1, 100);

            string str_fecha = "01/01/2000"; //+ DateTime.Now.Year.ToString();

            o_T_GENM_INFRACCION.FEC_HECHO_INI = Convert.ToDateTime(str_fecha);
            o_T_GENM_INFRACCION.FEC_HECHO_FIN = DateTime.Now;

            return View(o_T_GENM_INFRACCION);
        }


        [UserSystem]
        [HttpPost]
        public JsonResult ListarInfraccion(string In_Id_TipoInfractor, string In_Id_Infractor, string In_Id_Categoria, string flg_aprobado, string str_fec_ini, string str_fec_fin, string str_num_doc_tramite, string str_num_doc_expe, int page = 0, int pageSize = 10)
        {
            List<T_GENM_INFRACCION> l_GENM_INFRACCION = new T_GEND_DETALLE_INFRACCION_LN().prd_sel_pag_Det_Infra(In_Id_TipoInfractor, In_Id_Infractor, In_Id_Categoria, flg_aprobado, str_fec_ini, str_fec_fin, str_num_doc_tramite, str_num_doc_expe, page, pageSize);

            pageSize = l_GENM_INFRACCION.Count == 0 ? 0 : l_GENM_INFRACCION[0].TotalVirtual;

            return Json(new { l_GENM_INFRACCION = l_GENM_INFRACCION, pageSize = pageSize });
        }


        [UserSystem]
        public ActionResult DetalleExpediente(string xid_expediente = "")
        {
            T_GENM_INFRACCION o_GENM_INFRACCION = null;
            if (DataUtil.NullString(xid_expediente).Trim().Length > 0)
            {
                o_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_detalle_infraccion(xid_expediente);

                ViewBag.STR_NUM_EXPEDIENTE = o_GENM_INFRACCION.STR_NUM_EXPEDIENTE;

                string cod_infractor="";
                if (o_GENM_INFRACCION.ID_TIPO_INFRACTOR == 1) //empresa
                {
                    ViewBag.NomRepresentante = new T_GENM_INFRACCION_LN().fn_get_representante_legal(o_GENM_INFRACCION.XID_PERSONA_JURIDICA);
                    ViewBag.NombreCategoria = new T_GENM_INFRACCION_LN().fn_get_categoria_empresa(xid_expediente,o_GENM_INFRACCION.XID_PERSONA_JURIDICA);
                    cod_infractor= o_GENM_INFRACCION.XID_PERSONA_JURIDICA;
                }
                if (o_GENM_INFRACCION.ID_TIPO_INFRACTOR == 2) //personal Aeronautico
                {
                    ViewBag.NomRepresentante = "";
                    ViewBag.NombreCategoria = new T_GENM_INFRACCION_LN().fn_get_categoria_personal(xid_expediente,o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO);
                    cod_infractor=o_GENM_INFRACCION.XID_PERSONAL_AERONAUTICO;
                }

                ViewBag.DireccionInfractor = new T_GENM_INFRACCION_LN().fn_Get_Direccion_Infractor(cod_infractor, o_GENM_INFRACCION.ID_TIPO_INFRACTOR);

                //ViewBag.DireccionInfractor = "Direccion de Prueba";


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_fotos = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaFotosPersonalAeronautico"];

                string file_foto = "";

                //ANALISIS DE FOTO
                if (o_GENM_INFRACCION.ARCHIVO_FOTO.Length > 0)
                {
                    string ruta_foto = @"\\" + server + @"\" + carpeta_fotos + @"\" + o_GENM_INFRACCION.ARCHIVO_FOTO;

                    if (System.IO.File.Exists(ruta_foto))
                    {
                        byte[] bytes_fotos = System.IO.File.ReadAllBytes(ruta_foto);
                        file_foto = "data:image/jpeg;base64," + Convert.ToBase64String(bytes_fotos);
                    }
                    else
                    {
                        file_foto = "../Content/images/default_avatar_male.jpg";
                    }

                }
                else
                {
                    file_foto = "../Content/images/default_avatar_male.jpg";
                }


                o_GENM_INFRACCION.FOTO = file_foto;

            }

            return PartialView("_DetalleExpediente", o_GENM_INFRACCION);
        }

        [UserSystem]
        public ActionResult DerivarInfraccion(string xid_expediente, string xid_detalle_expediente = "", string xid_ruta="", string xid_accion="")
        {
            T_GEND_DETALLE_INFRACCION o_GEND_DETALLE_INFRACCION = null;

            T_GENM_INFRACCION O_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_detalle_infraccion(xid_expediente);

            ViewBag.DESC_DOC_TRAMITE = O_GENM_INFRACCION.DESC_DOC_TRAMITE;
            ViewBag.STR_NUM_EXPEDIENTE = O_GENM_INFRACCION.STR_NUM_EXPEDIENTE;

            if (DataUtil.NullString(xid_detalle_expediente).Trim().Equals(string.Empty))
            {
                o_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();
                o_GEND_DETALLE_INFRACCION.XID_INFRACCION = xid_expediente;
                o_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION = xid_detalle_expediente;
                o_GEND_DETALLE_INFRACCION.FEC_EMISION = DateTime.Now;

                ViewBag.ListaEstadoInfraccion = new List<T_MAE_UNIDAD_ACCION>();

                ViewBag.ListaRutaInfracion = new T_MAE_RUTA_INFRACCION_LN().prd_sel_pag_Item_Infraccion("", 1, 100);
                ViewBag.ListaTipoDocTramite = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite("", 1, 100);
                ViewBag.ListaAnoDocTramite = new T_MAE_ANO_LN().prd_pagina_Ano("");
            }
            else {
                o_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();


                o_GEND_DETALLE_INFRACCION.XID_INFRACCION = xid_expediente;
                o_GEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION = xid_detalle_expediente;
                o_GEND_DETALLE_INFRACCION.XID_RUTA_INFRACCION = xid_ruta;
                o_GEND_DETALLE_INFRACCION.XID_UNIDAD_ACCION = xid_accion;

                List<T_MAE_UNIDAD_ACCION> l_TMAE_UNIDAD_ACCION = new T_MAE_UNIDAD_ACCION_LN().prd_sel_pag_Acciones(xid_ruta, "", 1, 100);

                o_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION_LN().prd_det_paso_Infraccion(o_GEND_DETALLE_INFRACCION);

                ViewBag.ListaEstadoInfraccion = l_TMAE_UNIDAD_ACCION;
                ViewBag.ListaRutaInfracion = new T_MAE_RUTA_INFRACCION_LN().prd_sel_pag_Item_Infraccion("", 1, 100);
                ViewBag.ListaTipoDocTramite = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite("", 1, 100);
                ViewBag.ListaAnoDocTramite = new T_MAE_ANO_LN().prd_pagina_Ano("");
            }


            

            return PartialView("_RealizaAccion", o_GEND_DETALLE_INFRACCION);
        }


       


        [UserSystem]
        public ActionResult RegistraPagoCoactivo(string xid_detalle_infrac, string xid_detalle_pago)
        {
            T_GEND_PAGOS_INFRACCION o_TGEND_PAGOS_INFRACCION = new T_GEND_PAGOS_INFRACCION();

            o_TGEND_PAGOS_INFRACCION.XID_DETALLE_INFRACCION = xid_detalle_infrac;
            o_TGEND_PAGOS_INFRACCION.XID_PAGO_INFRACCION = xid_detalle_pago;

            if (DataUtil.NullString(xid_detalle_pago).Trim().Equals(string.Empty))
            {
                o_TGEND_PAGOS_INFRACCION.FEC_PAGO = DateTime.Now;
            }
            else
            {
                o_TGEND_PAGOS_INFRACCION = new T_GEND_PAGOS_INFRACCION_LN().prd_det_pagos_coactivo(o_TGEND_PAGOS_INFRACCION);
            }
                 

            ViewBag.ListaTramiteMesa = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_select_tipo_tramite();
            ViewBag.ListaAnoDocTramite = new T_MAE_ANO_LN().prd_pagina_Ano("");

           

            return PartialView("_RegistraPagoCoactivo", o_TGEND_PAGOS_INFRACCION);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult ListarEstados(string XID_RUTA_INFRACCION)
        {
            //List<T_MAE_ESTADO_INFRACCION> l_MAE_ESTADO_INFRACCION = new T_MAE_ESTADO_INFRACCION_LN().prd_select_estado_infraccion(XID_RUTA_INFRACCION);
            List<T_MAE_UNIDAD_ACCION> l_TMAE_UNIDAD_ACCION= new List<T_MAE_UNIDAD_ACCION>();
            List<T_MAE_UNIDAD_ACCION> l_TMAE_UNIDAD_ACCION_TOTAL = new T_MAE_UNIDAD_ACCION_LN().prd_sel_pag_Acciones(XID_RUTA_INFRACCION, "", 1, 100);

            foreach(T_MAE_UNIDAD_ACCION obj in l_TMAE_UNIDAD_ACCION_TOTAL.Where(p => p.FLG_ESTADO == true).ToList())
            {
                l_TMAE_UNIDAD_ACCION.Add(obj);
            }
            return Json(l_TMAE_UNIDAD_ACCION, JsonRequestBehavior.AllowGet);
        }


        public JsonResult VerificaDisposicion(string xid_detalle)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GEND_DETALLE_INFRACCION_LN().prd_verifica_disposicion(xid_detalle);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }


        public bool ValidaSaveDetalleInfraccion(T_GEND_DETALLE_INFRACCION objDetaleInfraccion)
        {
            ModelState.Clear();

            string id_ruta=objDetaleInfraccion.XID_RUTA_INFRACCION;
            string id_accion = objDetaleInfraccion.XID_UNIDAD_ACCION;
            string id_tipo_doc_tramite = objDetaleInfraccion.XID_TIPO_DOC_TRAMITE;
            string _tipoDoc = CShrapEncryption.DecryptString(objDetaleInfraccion.XID_TIPO_DOC_TRAMITE, VariablesWeb.AuthKey);

            string num_docu = objDetaleInfraccion.NUM_DOCU;
            string id_ano = objDetaleInfraccion.XANO;
            string segment_docu = objDetaleInfraccion.SEGMENT_DOC;
            string fec_emision = Convert.ToDateTime(objDetaleInfraccion.FEC_EMISION).Year.ToString();
            string obs_Cierre = objDetaleInfraccion.OBSERVACION;
            string str_documento = objDetaleInfraccion.STR_DOCUMENTO;


            Dictionary<string, object> result = new Dictionary<string, object>();
     

            if(id_ruta ==null)
            {
                ModelState.AddModelError("XID_RUTA_INFRACCION_listbox", "Debe seleccionar una ruta para la acción");
            }
            if(id_accion==null)
            {
                ModelState.AddModelError("XID_UNIDAD_ACCION_listbox", "Debe seleccionar la acción a realizar");

                if (id_tipo_doc_tramite == null)
                {
                    ModelState.AddModelError("XID_TIPO_DOC_TRAMITE_listbox", "Debe seleccionar el tipo de documento");
                }

                if (DataUtil.ObjectToInt32(_tipoDoc) == (int)EnumTipoDocJIAC.Carta || DataUtil.ObjectToInt32(_tipoDoc) == (int)EnumTipoDocJIAC.CuadernoCargo)
                {
                    if (str_documento == null)
                    {
                        ModelState.AddModelError("STR_DOCUMENTO", "Debe ingresar una descripción para la carta");
                    }
                }
                else {
                    if (num_docu == null)
                    {
                        ModelState.AddModelError("NUM_DOCU", "Ingrese el número de documento");
                    }
                    if (id_ano == null)
                    {
                        ModelState.AddModelError("XANO_listbox", "Seleccione el año del documento");
                    }
                    if (segment_docu == null)
                    {
                        ModelState.AddModelError("SEGMENT_DOC", "Ingrese el segmento del documento");
                    }
                } 
                if (fec_emision == "1")
                {
                    ModelState.AddModelError("FEC_EMISION", "Debe ingresar la fecha del documento");
                }
            }
            else if (id_accion != null)
            {
                result = new T_GEND_DETALLE_INFRACCION_LN().prd_verifica_Cierre(id_accion);
                if (Convert.ToBoolean(result["flag"]))
                {
                    //solo llenamos observacion
                    if (obs_Cierre == null)
                    {
                        ModelState.AddModelError("OBSERVACION", "Debe ingresar una observación");
                    }
                    if (fec_emision == "1")
                    {
                        ModelState.AddModelError("FEC_EMISION", "Debe ingresar la fecha del documento");
                    }
                }
                else
                {
                    //llenamos los campos tipicos
                    if (id_tipo_doc_tramite == null)
                    {
                        ModelState.AddModelError("XID_TIPO_DOC_TRAMITE_listbox", "Debe seleccionar el tipo de documento");
                    }
                    if (DataUtil.ObjectToInt32(_tipoDoc) == (int)EnumTipoDocJIAC.Carta || DataUtil.ObjectToInt32(_tipoDoc) == (int)EnumTipoDocJIAC.CuadernoCargo)
                    {
                        if (str_documento == null)
                        {
                            ModelState.AddModelError("STR_DOCUMENTO", "Debe ingresar una descripción para la carta");
                        }
                    }
                    else
                    {
                        if (num_docu == null)
                        {
                            ModelState.AddModelError("NUM_DOCU", "Ingrese el numero de documento");
                        }
                        if (id_ano == null)
                        {
                            ModelState.AddModelError("XANO_listbox", "Seleccione el año del documento");
                        }
                        if (segment_docu == null)
                        {
                            ModelState.AddModelError("SEGMENT_DOC", "Ingrese el segmento del documento");
                        }
                    } 
                    if (fec_emision == "1")
                    {
                        ModelState.AddModelError("FEC_EMISION", "Debe ingresar la fecha del documento");
                    }
                }
            }

            return ModelState.IsValid;
        }

        public JsonResult EliminarPasoInfraccion(string xid_expediente, string xid_detalle_expediente)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                    T_GEND_DETALLE_INFRACCION objDetaleInfraccion = new T_GEND_DETALLE_INFRACCION();

                    objDetaleInfraccion.XID_INFRACCION = xid_expediente;
                    objDetaleInfraccion.XID_DETALLE_INFRACCION = xid_detalle_expediente;
                    objDetaleInfraccion.FEC_ACT = DateTime.Now;
                    objDetaleInfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GEND_DETALLE_INFRACCION_LN().prd_elimina_accion(objDetaleInfraccion);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult UpdateDirecProcesal(string xid_expediente, string direc_procesal)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_INFRACCION objInfraccion = new T_GENM_INFRACCION();

                objInfraccion.XID_INFRACCION = xid_expediente;
                objInfraccion.DIREC_PROCESAL = direc_procesal;
                objInfraccion.FEC_ACT = DateTime.Now;
                objInfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_GENM_INFRACCION_LN().prd_UpdateProcesal(objInfraccion);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult Saveaccion(T_GEND_DETALLE_INFRACCION objDetaleInfraccion)
        {
            var valido = ValidaSaveDetalleInfraccion(objDetaleInfraccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (DataUtil.NullString(objDetaleInfraccion.XID_DETALLE_INFRACCION).Trim().Equals(string.Empty))
                    {
                        objDetaleInfraccion.FEC_REG = DateTime.Now;
                        objDetaleInfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDetaleInfraccion.FLG_ESTADO = true;
                        result = new T_GEND_DETALLE_INFRACCION_LN().prd_inserta_accion(objDetaleInfraccion);
                    }
                    else
                    {
                        objDetaleInfraccion.FEC_ACT = DateTime.Now;
                        objDetaleInfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_DETALLE_INFRACCION_LN().prd_actualiza_accion(objDetaleInfraccion);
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


        [UserSystem]
        public ActionResult VerRuta(string Index = "")
        {
            T_GEND_DETALLE_INFRACCION o_GEND_DETALLE_INFRACCION = null;
            T_GENM_INFRACCION O_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_detalle_infraccion(Index);

            BEParameter o_auditoria = new T_GENM_INFRACCION_LN().prd_LastUserUpdate(Index);

            ViewBag.DESC_DOC_TRAMITE = O_GENM_INFRACCION.DESC_DOC_TRAMITE;
            ViewBag.STR_NUM_EXPEDIENTE = O_GENM_INFRACCION.STR_NUM_EXPEDIENTE;

            o_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();
            o_GEND_DETALLE_INFRACCION.XID_INFRACCION = Index;

            if(o_auditoria!=null)
            {
                ViewBag.FullName = DataUtil.NullString(o_auditoria.str_Nombre).Trim().Equals(string.Empty) ? "" : o_auditoria.str_Nombre;
                ViewBag.Fec_Act = DataUtil.NullString(o_auditoria.Str_Value).Trim().Equals(string.Empty) ? "" : o_auditoria.Str_Value; 
            }
            else
            {
                ViewBag.FullName="";
                ViewBag.Fec_Act = "";
            }

            return PartialView("_Ruta", o_GEND_DETALLE_INFRACCION);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaRutaExpedienteDGAC(string xid_infraccion, int page = 0, int pageSize = 10)
        {
            List<T_GEND_DETALLE_INFRACCION> l_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION_LN().prd_ruta_expediente(xid_infraccion, page, pageSize);

            pageSize = l_GEND_DETALLE_INFRACCION.Count == 0 ? 0 : l_GEND_DETALLE_INFRACCION[0].TotalVirtual;

            return Json(new { l_GEND_DETALLE_INFRACCION = l_GEND_DETALLE_INFRACCION, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult AdjuntarFile(string xid_detalle_infrac, string xid_infrac)
        {
            T_GEND_ADJUNTO_INFRACCION o_TGEND_ADJUNTO_INFRACCION = new T_GEND_ADJUNTO_INFRACCION();

            o_TGEND_ADJUNTO_INFRACCION.XID_DETALLE_INFRACCION = xid_detalle_infrac;
            o_TGEND_ADJUNTO_INFRACCION.XID_INFRACCION = xid_infrac;

            return PartialView("_AdjuntarFile", o_TGEND_ADJUNTO_INFRACCION);
        }


        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaDisposicion(string xid_unidad_organica, string xid_unidad_accion)
        {

            T_MAE_ACCION_CONTROL_DGAC o_MAE_ACCION_CONTROL_DGAC = new T_MAE_ACCION_CONTROL_DGAC_LN().prd_det_accion_control(xid_unidad_organica, xid_unidad_accion);
            string str_ruta ="";
            string str_view_ruta = "";
            string nom_accion = "";
            if(o_MAE_ACCION_CONTROL_DGAC!=null)
            {
                str_ruta = o_MAE_ACCION_CONTROL_DGAC.RUTA;
                nom_accion = o_MAE_ACCION_CONTROL_DGAC.DESCRIPCION;
                str_view_ruta = o_MAE_ACCION_CONTROL_DGAC.VIEW_RUTA;
            }

            string cadena = str_ruta + "*" + nom_accion + "*" + str_view_ruta;

            return Json(cadena, JsonRequestBehavior.AllowGet);
        }



        [UserSystem]
        public ActionResult Disposicion(string xid_detalle_infraccion, string xtitle, string xruta, string xflg_copiado)
        {
            T_GEND_DISPOSICION_INFRACCION o_TGEND_DISPOSICION_INFRACCION = new T_GEND_DISPOSICION_INFRACCION();

            T_GEND_DISPOSICION_INFRACCION o_TGEND_DISPOSICION_INFRACCION_COPIADO = new T_GEND_DISPOSICION_INFRACCION();

            o_TGEND_DISPOSICION_INFRACCION.XID_DETALLE_INFRACCION = xid_detalle_infraccion;
            o_TGEND_DISPOSICION_INFRACCION.FEC_EMISION_DIS = DateTime.Now;
            o_TGEND_DISPOSICION_INFRACCION.FEC_NOTIFICACION_DIS = DateTime.Now;

            o_TGEND_DISPOSICION_INFRACCION.FEC_EMISION_NOTI = DateTime.Now;
            o_TGEND_DISPOSICION_INFRACCION.FEC_PAGO = DateTime.Now;

            decimal monto_notif = new T_GEND_DISPOSICION_INFRACCION_LN().prd_det_monto_notif(xid_detalle_infraccion);

            o_TGEND_DISPOSICION_INFRACCION.XMONTO_NOTIF = monto_notif;

            if (Convert.ToBoolean(Convert.ToInt16(xflg_copiado.ToString().Trim())))
            {
                //OBTENERMOS LOS DATOS GUARDADOS

                o_TGEND_DISPOSICION_INFRACCION_COPIADO = new T_GEND_DISPOSICION_INFRACCION_LN().prd_det_disposicion_copiado(xid_detalle_infraccion);
                o_TGEND_DISPOSICION_INFRACCION.XID_TIPO_DOC_TRAMITE = o_TGEND_DISPOSICION_INFRACCION_COPIADO.XID_TIPO_DOC_TRAMITE;
                o_TGEND_DISPOSICION_INFRACCION.NUM_DOC_TRAMITE = o_TGEND_DISPOSICION_INFRACCION_COPIADO.NUM_DOC_TRAMITE;
                o_TGEND_DISPOSICION_INFRACCION.XANO = o_TGEND_DISPOSICION_INFRACCION_COPIADO.XANO;
                o_TGEND_DISPOSICION_INFRACCION.SEGMEN_DOC_TRAMITE = o_TGEND_DISPOSICION_INFRACCION_COPIADO.SEGMEN_DOC_TRAMITE;
                o_TGEND_DISPOSICION_INFRACCION.FEC_NOTIFICACION_DIS = o_TGEND_DISPOSICION_INFRACCION_COPIADO.FEC_NOTIFICACION_DIS;
            }

            ViewBag.Title = xtitle;

            LlenaMaestrasDisposicion();

            return PartialView(xruta, o_TGEND_DISPOSICION_INFRACCION);
        }

        private void LlenaMaestrasDisposicion()
        {
            ViewBag.ListaTipoDocTramite = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite("", 1, 100);
            ViewBag.ListaAnoDocTramite = new T_MAE_ANO_LN().prd_pagina_Ano("");
            ViewBag.ListaTipoSancion = new T_MAE_TIPO_SANCION_LN().prd_sel_pag_tipo_sancion("",1,100);
            ViewBag.ListaTiempoSancion = new T_MAE_TIEMPO_SANCION_LN().prd_sel_pag_tiempo_sancion("", 1, 100);
            ViewBag.ListaTramiteMesa = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_select_tipo_tramite();
            ViewBag.ListaTipoResultado = new T_MAE_TIPO_RESULTADO_LN().prd_sel_pag_tipo_resultado("", 1, 100);
            ViewBag.ListaTipoPago = new T_MAE_TIPO_PAGO_LN().prd_sel_pag_tipo_pago("", 1, 100);

        }


        [UserSystem]
        public ActionResult ViewDisposicion(string xid_detalle_infraccion, string xtitle, string xruta, string xflg_copiado)
        {
            T_GEND_DISPOSICION_INFRACCION o_TGEND_DISPOSICION_INFRACCION = new T_GEND_DISPOSICION_INFRACCION();

            //extraemos los datos

            o_TGEND_DISPOSICION_INFRACCION = new T_GEND_DISPOSICION_INFRACCION_LN().prd_det_all_infraccion(xid_detalle_infraccion);
            o_TGEND_DISPOSICION_INFRACCION.XID_DETALLE_INFRACCION = xid_detalle_infraccion;

            //o_TGEND_DISPOSICION_INFRACCION.FEC_PAGO = DateTime.Now;

            ViewBag.Title = xtitle;

            LlenaMaestrasDisposicion();

            return PartialView(xruta, o_TGEND_DISPOSICION_INFRACCION);
        }


        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaTipoSancion(string xid_tipo_sancion)
        {
            T_MAE_TIPO_SANCION o_TMAE_TIPO_SANCION = new T_MAE_TIPO_SANCION();
            o_TMAE_TIPO_SANCION.XID_TIPO_SANCION = xid_tipo_sancion;
            o_TMAE_TIPO_SANCION = new T_MAE_TIPO_SANCION_LN().prd_det_tipo_sancion(o_TMAE_TIPO_SANCION);

            int id_tipo_sancion = Convert.ToInt32(CShrapEncryption.DecryptString(xid_tipo_sancion.ToString().Trim(), VariablesWeb.AuthKey));

            string flg_multa="0";
            string flg_detalle;
            if (o_TMAE_TIPO_SANCION.ID_TIPO_SANCION == 3)
            {
                flg_multa = "1";
            }
            else { flg_multa = "0"; }

            flg_detalle = o_TMAE_TIPO_SANCION.FLG_DETALLE;

            string resultado = flg_multa+"*"+flg_detalle;

            return Json(resultado, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaUIT(string str_fecha)
        {
            DateTime fecha = Convert.ToDateTime(str_fecha);

            string anio = fecha.Year.ToString();
            string str_uit = "";

            T_MAE_UIT o_TMAE_UIT = new T_MAE_UIT();
            o_TMAE_UIT.STR_ANIO = CShrapEncryption.EncryptString(anio, VariablesWeb.AuthKey);

            o_TMAE_UIT = new T_MAE_UIT_LN().prd_det_anio_uit(o_TMAE_UIT);

            if (o_TMAE_UIT != null)
            {
                str_uit = o_TMAE_UIT.XID_UIT +"||"+o_TMAE_UIT.MONTO_UIT.ToString();
            }

            return Json(str_uit, JsonRequestBehavior.AllowGet);
        }


        [UserSystem]
        [AjaxOnly]
        public ActionResult EvaluaTipoPago(string xid_tipo_pago)
        {

            T_MAE_TIPO_PAGO o_MAE_TIPO_PAGO = new T_MAE_TIPO_PAGO_LN().prd_det_tipo_pago(xid_tipo_pago);

            string porc_beneficio = o_MAE_TIPO_PAGO.PORC_BENEFICIO.ToString().Trim();

            return Json(porc_beneficio, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListaAdjuntos(string xid_detalle_infrac, int page = 0, int pageSize = 10)
        {
            List<T_GEND_ADJUNTO_INFRACCION> l_GEND_ADJUNTO_INFRACCION = new T_GEND_ADJUNTO_INFRACCION_LN().prd_select_adjuntos_expediente(xid_detalle_infrac, page, pageSize);

            pageSize = l_GEND_ADJUNTO_INFRACCION.Count == 0 ? 0 : l_GEND_ADJUNTO_INFRACCION[0].TotalVirtual;

            return Json(new { l_GEND_ADJUNTO_INFRACCION = l_GEND_ADJUNTO_INFRACCION, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string xid_adjunto)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_junta_infracciones = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaJuntaInfracciones"];

            var o_Documento = new T_GEND_ADJUNTO_INFRACCION();
            o_Documento.XID_ADJUNTO = xid_adjunto;
            o_Documento = new T_GEND_ADJUNTO_INFRACCION_LN().prd_detalle_documento(o_Documento);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta_junta_infracciones
                + @"\" + o_Documento.NOM_FILE;

            byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);
            return File(Ruta_Documento, "application/pdf");
        }


        [UserSystem]
        public JsonResult SaveAdjunto(T_GEND_ADJUNTO_INFRACCION o_GEND_ADJUNTO_INFRACCION,HttpPostedFileBase Documento_Adjunto)
        {
            o_GEND_ADJUNTO_INFRACCION.FEC_ACT = DateTime.Now;
            o_GEND_ADJUNTO_INFRACCION.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GEND_ADJUNTO_INFRACCION>(o_GEND_ADJUNTO_INFRACCION);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Documento_Adjunto == null)
            {
                valido = false;
                ModelState.AddModelError("NOM_FILE", "Debe Adjuntar el documento");
            }
            else if (Documento_Adjunto.ContentType != "application/pdf")
            {
                valido = false;
                ModelState.AddModelError("NOM_FILE", "Solo se permite guardar archivos PDF");
            }

            if (valido)
            {
                try
                {
                    string message = "";
                    string ruta_adjunto = "";

                    if (SaveArchivoFisico(Documento_Adjunto, o_GEND_ADJUNTO_INFRACCION, out message,out ruta_adjunto))
                    {
                        if (DataUtil.NullString(o_GEND_ADJUNTO_INFRACCION.XID_DETALLE_INFRACCION).Trim().Length>0)
                        {
                            o_GEND_ADJUNTO_INFRACCION.FEC_REG = Variables.FechaHoy;
                            o_GEND_ADJUNTO_INFRACCION.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_GEND_ADJUNTO_INFRACCION.NOM_FILE = message;
                            result = new T_GEND_ADJUNTO_INFRACCION_LN().prd_inserta_documento(o_GEND_ADJUNTO_INFRACCION);
                        }
                        
                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(ruta_adjunto);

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
        public bool SaveArchivoFisico(HttpPostedFileBase Documento_Adjunto, T_GEND_ADJUNTO_INFRACCION o_GEND_ADJUNTO_INFRACCION, out string message, out string ruta_adjunto)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta_junta_infracciones = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaJuntaInfracciones"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta_junta_infracciones;

                string extension_Foto = Path.GetExtension(Documento_Adjunto.FileName);

                string NombreArchivopdf = DateTime.Now.ToString("yyyyMMddhhmmss")+"_" 
                                        + CShrapEncryption.DecryptString(o_GEND_ADJUNTO_INFRACCION.XID_INFRACCION, VariablesWeb.AuthKey) 
                                        + extension_Foto;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" +NombreArchivopdf;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Documento_Adjunto.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    ruta_adjunto="La ubiccion ya esta ocupada";
                    return false;
                }

                message = NombreArchivopdf;
                ruta_adjunto=Ruta_Documento;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                ruta_adjunto = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public ActionResult RutaTramiteGeneral(string Index = "")
        {
            T_MAE_COLOR_OJO o_MAE_COLOR_OJO1 = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_COLOR_OJO1 = new T_MAE_COLOR_OJO();
                o_MAE_COLOR_OJO1.XID_COLOR_OJO = Index;
                o_MAE_COLOR_OJO1.FLG_ESTADO = true;
                o_MAE_COLOR_OJO1.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_COLOR_OJO1 = new T_MAE_COLOR_OJO();
                o_MAE_COLOR_OJO1.XID_COLOR_OJO = Index;
                o_MAE_COLOR_OJO1 = new T_MAE_COLOR_OJO_LN().prd_det_color_ojo(o_MAE_COLOR_OJO1);

            }

            return PartialView("_RutaTramite", o_MAE_COLOR_OJO1);
        }

        public JsonResult SaveSometimiento(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    objDisposicion.FEC_REG = DateTime.Now;
                    objDisposicion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                    {
                        objDisposicion.FEC_REG = Variables.FechaHoy;
                        objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDisposicion.FLG_ESTADO = true;
                        result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_Sometimiento(objDisposicion);
                    }
                    else
                    {
                        objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDisposicion.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_Sometimiento(objDisposicion);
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

        public JsonResult SaveDictamen(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_Dictamen(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_Dictamen(objDisposicion);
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

        public JsonResult SaveNotificacionRD(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_NotificacionRD(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_NotificacionRD(objDisposicion);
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

        public JsonResult SaveRecursoReconsideracion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_RecursoReconsideracion(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_RecursoReconsideracion(objDisposicion);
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

        public JsonResult SaveRecursoApelacion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_RecursoApelacion(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_RecursoApelacion(objDisposicion);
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


        public JsonResult SaveProntoPago(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_ProntoPago(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_ProntoPago(objDisposicion);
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

        public JsonResult SaveProcesoContencioso(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_ProcesoContencioso(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_ProcesoContencioso(objDisposicion);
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

        public JsonResult SaveProcesoSuspencion(T_GEND_DISPOSICION_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_DISPOSICION_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_ProcesoSuspencion(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_ProcesoSuspencion(objDisposicion);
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
        [HttpPost]
        public JsonResult ListarPagosCoactivo(string xid_detalle_infrac, int page = 0, int pageSize = 10)
        {
            List<T_GEND_PAGOS_INFRACCION> l_GEND_PAGOS_INFRACCION = new T_GEND_PAGOS_INFRACCION_LN().prd_sel_pag_pagos_coactivo(xid_detalle_infrac, page, pageSize);

            pageSize = l_GEND_PAGOS_INFRACCION.Count == 0 ? 0 : l_GEND_PAGOS_INFRACCION[0].TotalVirtual;

            return Json(new { l_GEND_PAGOS_INFRACCION = l_GEND_PAGOS_INFRACCION, pageSize = pageSize });
        }


        public JsonResult SaveProcesoPagoCoactivo(T_GEND_PAGOS_INFRACCION objDisposicion)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objDisposicion.FEC_REG = DateTime.Now;
                objDisposicion.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDisposicion.XID_PAGO_INFRACCION).Trim().Equals(string.Empty))
                {
                    objDisposicion.FEC_REG = Variables.FechaHoy;
                    objDisposicion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FLG_ESTADO = true;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_inserta_PagoCoctivo(objDisposicion);
                }
                else
                {
                    objDisposicion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDisposicion.FEC_ACT = Variables.FechaHoy;
                    result = new T_GEND_DISPOSICION_INFRACCION_LN().prd_actualiza_PagoCoctivo(objDisposicion);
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


        public JsonResult EliminarPago(string xid_detalle_infrac, string xid_detalle_pago)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_PAGOS_INFRACCION objDetalePago = new T_GEND_PAGOS_INFRACCION();

                objDetalePago.XID_DETALLE_INFRACCION = xid_detalle_infrac;
                objDetalePago.XID_PAGO_INFRACCION = xid_detalle_pago;
                objDetalePago.FEC_ACT = DateTime.Now;
                objDetalePago.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                result = new T_GEND_PAGOS_INFRACCION_LN().prd_elimina_pago(objDetalePago);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult VerificaCierre(string XID_UNIDAD_ACCION)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GEND_DETALLE_INFRACCION_LN().prd_verifica_Cierre(XID_UNIDAD_ACCION);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DatosComplementarios(string xid_detalle_infrac, string xid_infrac)
        {
            T_GEND_DETALLE_INFRACCION o_TGEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();

            o_TGEND_DETALLE_INFRACCION.XID_DETALLE_INFRACCION = xid_detalle_infrac;
            o_TGEND_DETALLE_INFRACCION.XID_INFRACCION = xid_infrac;

            o_TGEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION_LN().prd_det_RutaInfraccion(o_TGEND_DETALLE_INFRACCION);

            return PartialView("_DatosComplementarios", o_TGEND_DETALLE_INFRACCION);
        }

        public JsonResult SaveDatosComplementarios(T_GEND_DETALLE_INFRACCION objDetalleInfraccion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (objDetalleInfraccion != null)
                {
                    objDetalleInfraccion.FEC_ACT = DateTime.Now;
                    objDetalleInfraccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GEND_DETALLE_INFRACCION_LN().prd_det_SaveDatosComplementarios(objDetalleInfraccion);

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
                errores = result["message"],
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DerivarLInfracciones(List<BEParameter> LBEParameter)
        {
            T_GEND_DETALLE_INFRACCION o_GEND_DETALLE_INFRACCION = null;

            string xid_lexpediente="";
            int _cant = 0;

            if(LBEParameter.Count()>0)
            {
                foreach(BEParameter objParameter in LBEParameter)
                {
                    xid_lexpediente = xid_lexpediente +'|'+ objParameter.Str_Value;
                }
                _cant = xid_lexpediente.Length;
                xid_lexpediente = xid_lexpediente.Substring(1, _cant-1);
            }


            T_GENM_INFRACCION O_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_detalle_infraccion(LBEParameter.First().Str_Value.ToString().Trim());

            ViewBag.DESC_DOC_TRAMITE = O_GENM_INFRACCION.DESC_DOC_TRAMITE;

                o_GEND_DETALLE_INFRACCION = new T_GEND_DETALLE_INFRACCION();
                o_GEND_DETALLE_INFRACCION.XID_INFRACCION = xid_lexpediente;
                o_GEND_DETALLE_INFRACCION.FEC_EMISION = DateTime.Now;

                ViewBag.ListaEstadoInfraccion = new List<T_MAE_UNIDAD_ACCION>();

                ViewBag.ListaRutaInfracion = new T_MAE_RUTA_INFRACCION_LN().prd_sel_pag_Item_Infraccion("", 1, 100);
                ViewBag.ListaTipoDocTramite = new T_MAE_TIPO_DOC_TRAMITE_LN().prd_sel_pag_Tipo_Doc_Tramite("", 1, 100);
                ViewBag.ListaAnoDocTramite = new T_MAE_ANO_LN().prd_pagina_Ano("");

            return PartialView("_RealizaAccionMulti", o_GEND_DETALLE_INFRACCION);
        }

        public JsonResult SaveaccionMulti(T_GEND_DETALLE_INFRACCION objDetaleInfraccion)
        {
            var valido = ValidaSaveDetalleInfraccion(objDetaleInfraccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if(objDetaleInfraccion!=null)
                    {
                        T_GENM_INFRACCION obj_TGENM_INFRACCION = null;
                        List<T_GENM_INFRACCION> l_TGENM_INFRACCION = new List<T_GENM_INFRACCION>();

                            var array_infraccion = objDetaleInfraccion.XID_INFRACCION.Split('|');
                            foreach (string dato in array_infraccion)
                            {
                                obj_TGENM_INFRACCION = new T_GENM_INFRACCION();
                                obj_TGENM_INFRACCION.ID_INFRACCION = Convert.ToInt32(CShrapEncryption.DecryptString(dato.Trim(),VariablesWeb.AuthKey));
                                l_TGENM_INFRACCION.Add(obj_TGENM_INFRACCION);
                            }

                            var xEleInfraccion = new XElement("ROW",
                                   from emp in l_TGENM_INFRACCION
                                   select new XElement("T_GENM_INFRACCION",
                                       new XElement("ID_INFRACCION", emp.ID_INFRACCION)
                                     ));


                            objDetaleInfraccion.FEC_REG = DateTime.Now;
                            objDetaleInfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            objDetaleInfraccion.FLG_ESTADO = true;
                            result = new T_GEND_DETALLE_INFRACCION_LN().prd_inserta_pasoMulti(objDetaleInfraccion, xEleInfraccion);


                    }


                    


                    /*    

                        objDetaleInfraccion.FEC_REG = DateTime.Now;
                        objDetaleInfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDetaleInfraccion.FLG_ESTADO = true;
                        result = new T_GEND_DETALLE_INFRACCION_LN().prd_inserta_accion(objDetaleInfraccion);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    */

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

        public JsonResult ValidaInformacion(T_GEND_DETALLE_INFRACCION objDetaleInfraccion)
        {

            var valido = ValidaSaveDetalleInfraccion(objDetaleInfraccion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if (objDetaleInfraccion != null)
                    {
                        T_GENM_INFRACCION obj_TGENM_INFRACCION = null;
                        List<T_GENM_INFRACCION> l_TGENM_INFRACCION = new List<T_GENM_INFRACCION>();

                        var array_infraccion = objDetaleInfraccion.XID_INFRACCION.Split('|');
                        foreach (string dato in array_infraccion)
                        {
                            obj_TGENM_INFRACCION = new T_GENM_INFRACCION();
                            obj_TGENM_INFRACCION.ID_INFRACCION = Convert.ToInt32(CShrapEncryption.DecryptString(dato.Trim(), VariablesWeb.AuthKey));
                            l_TGENM_INFRACCION.Add(obj_TGENM_INFRACCION);
                        }

                        var xEleInfraccion = new XElement("ROW",
                               from emp in l_TGENM_INFRACCION
                               select new XElement("T_GENM_INFRACCION",
                                   new XElement("ID_INFRACCION", emp.ID_INFRACCION)
                                 ));


                        objDetaleInfraccion.FEC_REG = DateTime.Now;
                        objDetaleInfraccion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDetaleInfraccion.FLG_ESTADO = true;
                        result = new T_GEND_DETALLE_INFRACCION_LN().prd_ValidaInformacion(objDetaleInfraccion, xEleInfraccion);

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
                            return Json(new
                            {
                                rpta = true,
                                errores = result["message"].ToString()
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
            }
            return Json(new
            {
                rpta = false,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystem]
        public ActionResult ProgramarLAlertas(List<BEParameter> LBEParameter)
        {

            T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = null;

            string xid_lexpediente = "";
            int _cant = 0;

            if (LBEParameter.Count() > 0)
            {
                foreach (BEParameter objParameter in LBEParameter)
                {
                    xid_lexpediente = xid_lexpediente + '|' + objParameter.Str_Value;
                }
                _cant = xid_lexpediente.Length;
                xid_lexpediente = xid_lexpediente.Substring(1, _cant - 1);
            }

            T_GENM_INFRACCION O_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_detalle_infraccion(LBEParameter.First().Str_Value.ToString().Trim());

            ViewBag.DESC_DOC_TRAMITE = O_GENM_INFRACCION.DESC_DOC_TRAMITE;
            ViewBag.STR_FECHA_HECHO = O_GENM_INFRACCION.STR_FFEC_HECHO;

            o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_INFRACCION = xid_lexpediente;
            o_GEND_CALENDARIO_ALERTA_JIAC.FEC_REG = DateTime.Now;
            o_GEND_CALENDARIO_ALERTA_JIAC.l_GENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC_LN().prd_select_alertaJIAC();

            return PartialView("_ProgramaAlertasMulti", o_GEND_CALENDARIO_ALERTA_JIAC);
        }

        [UserSystem]
        public ActionResult CalendarioAlertaMulti(string FEC_REG = "", string XID_INFRACCION = "")
        {
            T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
            o_GEND_CALENDARIO_ALERTA_JIAC.FEC_REG = Convert.ToDateTime(FEC_REG);

            o_GEND_CALENDARIO_ALERTA_JIAC.DESC_ANO = o_GEND_CALENDARIO_ALERTA_JIAC.FEC_REG.Year.ToString();
            o_GEND_CALENDARIO_ALERTA_JIAC.ID_MES = o_GEND_CALENDARIO_ALERTA_JIAC.FEC_REG.Month.ToString();
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_INFRACCION = XID_INFRACCION;
            return PartialView(o_GEND_CALENDARIO_ALERTA_JIAC);
        }

        [UserSystem]
        public ActionResult InsertAlert(string _day = "", string xinfraccion="")
        {
            T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = string.Empty;
            o_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE = Convert.ToDateTime(_day);
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_INFRACCION = xinfraccion;
            ViewBag.ListaAlertas = new T_GENM_ALERTA_JIAC_LN().prd_sel_pag_alertaJIAC("", 1, 500);

            return PartialView(o_GEND_CALENDARIO_ALERTA_JIAC);
        }

        [UserSystem]
        public JsonResult ValidaSavealertaL(string XID_INFRACCION = "", string XID_ALERTA = "", string FEC_DESDE="")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    if (XID_INFRACCION != null && XID_ALERTA != null && FEC_DESDE!=null)
                    {
                        List<T_GEND_CALENDARIO_ALERTA_JIAC> L_GEND_CALENDARIO_ALERTA_JIAC = new List<T_GEND_CALENDARIO_ALERTA_JIAC>();
                        T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC = new T_GEND_CALENDARIO_ALERTA_JIAC() ;
                        T_GEND_CALENDARIO_ALERTA_JIAC OBJ_GENM_ALERTA_JIAC = null;

                        var array_infraccion = XID_INFRACCION.Split('|');
                        foreach (string dato in array_infraccion)
                        {
                            OBJ_GENM_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
                            OBJ_GENM_ALERTA_JIAC.ID_INFRACCION= Convert.ToInt32(CShrapEncryption.DecryptString(dato.Trim(), VariablesWeb.AuthKey));
                            OBJ_GENM_ALERTA_JIAC.ID_ALERTA = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ALERTA.Trim(), VariablesWeb.AuthKey));
                            L_GEND_CALENDARIO_ALERTA_JIAC.Add(OBJ_GENM_ALERTA_JIAC);
                        }

                        var xEleInfraccion = new XElement("ROW",
                               from emp in L_GEND_CALENDARIO_ALERTA_JIAC
                               select new XElement("T_GEND_CALENDARIO_ALERTA_JIAC",
                                   new XElement("ID_INFRACCION", emp.ID_INFRACCION)
                                 ));


                        objCalendarioJIAC.FEC_REG = DateTime.Now;
                        objCalendarioJIAC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCalendarioJIAC.FLG_ESTADO = true;
                        objCalendarioJIAC.XID_ALERTA = XID_ALERTA;
                        objCalendarioJIAC.FEC_DESDE = Convert.ToDateTime(FEC_DESDE);
                        result = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_ValidaInsertAlerta(objCalendarioJIAC, xEleInfraccion);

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
                            return Json(new
                            {
                                rpta = true,
                                errores = result["message"].ToString()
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

        [UserSystem]
        //public JsonResult SavealertaL(T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC)
        public JsonResult SavealertaL(string XID_INFRACCION = "", string XID_ALERTA = "", string FEC_DESDE = "", string OBSERVACION="")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (XID_INFRACCION != null && XID_ALERTA != null && FEC_DESDE != null)
                {
                    List<T_GEND_CALENDARIO_ALERTA_JIAC> L_GEND_CALENDARIO_ALERTA_JIAC = new List<T_GEND_CALENDARIO_ALERTA_JIAC>();
                    T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioJIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
                    T_GEND_CALENDARIO_ALERTA_JIAC OBJ_GENM_ALERTA_JIAC = null;

                    var array_infraccion = XID_INFRACCION.Split('|');
                    foreach (string dato in array_infraccion)
                    {
                        OBJ_GENM_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
                        OBJ_GENM_ALERTA_JIAC.ID_INFRACCION = Convert.ToInt32(CShrapEncryption.DecryptString(dato.Trim(), VariablesWeb.AuthKey));
                        OBJ_GENM_ALERTA_JIAC.ID_ALERTA = Convert.ToInt32(CShrapEncryption.DecryptString(XID_ALERTA.Trim(), VariablesWeb.AuthKey));
                        L_GEND_CALENDARIO_ALERTA_JIAC.Add(OBJ_GENM_ALERTA_JIAC);
                    }

                    var xEleInfraccion = new XElement("ROW",
                           from emp in L_GEND_CALENDARIO_ALERTA_JIAC
                           select new XElement("T_GEND_CALENDARIO_ALERTA_JIAC",
                               new XElement("ID_INFRACCION", emp.ID_INFRACCION)
                             ));


                    objCalendarioJIAC.FEC_REG = DateTime.Now;
                    objCalendarioJIAC.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objCalendarioJIAC.FLG_ESTADO = true;
                    objCalendarioJIAC.XID_ALERTA = XID_ALERTA;
                    objCalendarioJIAC.FEC_DESDE = Convert.ToDateTime(FEC_DESDE);
                    objCalendarioJIAC.OBSERVACION = OBSERVACION;
                    result = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_InsertAlertaJIAc(objCalendarioJIAC, xEleInfraccion);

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


        [UserSystem]
        [AjaxOnly]
        public ActionResult GetAlertas(string XFEC_REG = "")
        {
            string _ano = Convert.ToDateTime(XFEC_REG).Year.ToString();
            string _mes = Convert.ToDateTime(XFEC_REG).Month.ToString();

            List<T_GEND_CALENDARIO_ALERTA_JIAC> Actividades = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_sel_AlertasJIAc(_ano, _mes);

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult RptAlerta(string XID_CALENDARIO_ALERTA = "")
        {
            T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = null;

            o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = XID_CALENDARIO_ALERTA;
            o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_det_Alerta(o_GEND_CALENDARIO_ALERTA_JIAC);
            ViewBag.ListaAlertas = new T_GENM_ALERTA_JIAC_LN().prd_sel_pag_alertaJIAC("", 1, 500);

            return PartialView("_UpdateAlerta", o_GEND_CALENDARIO_ALERTA_JIAC);
        }


        [UserSystem]
        public JsonResult UpdateAlertaL(string XID_CALENDARIO_ALERTA = "", string XID_ALERTA = "", string FEC_DESDE = "", string OBSERVACION = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (XID_CALENDARIO_ALERTA != null && XID_ALERTA != null && FEC_DESDE != null)
                {
                    
                    T_GEND_CALENDARIO_ALERTA_JIAC OBJ_GENM_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();


                    OBJ_GENM_ALERTA_JIAC.FEC_ACT = DateTime.Now;
                    OBJ_GENM_ALERTA_JIAC.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    OBJ_GENM_ALERTA_JIAC.FLG_ESTADO = true;
                    OBJ_GENM_ALERTA_JIAC.XID_CALENDARIO_ALERTA = XID_CALENDARIO_ALERTA;
                    OBJ_GENM_ALERTA_JIAC.XID_ALERTA = XID_ALERTA;
                    OBJ_GENM_ALERTA_JIAC.FEC_DESDE = Convert.ToDateTime(FEC_DESDE);
                    OBJ_GENM_ALERTA_JIAC.OBSERVACION = OBSERVACION;
                    result = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_UpdateAlertaJIAc(OBJ_GENM_ALERTA_JIAC);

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


        [UserSystem]
        public ActionResult PrintInfraccion(string XID_INFRACCION = "")
        {
            T_GENM_INFRACCION o_GENM_INFRACCION = new T_GENM_INFRACCION();
            o_GENM_INFRACCION.XID_INFRACCION = XID_INFRACCION;

            return PartialView("_PrintInfraccion", o_GENM_INFRACCION);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult VerReporteInfractor(string Id_Infraccion)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "JuntaInfracciones/rptExpediente.rdl";
                beReporte.RUTA_REPORTE = "";
                string _id_infraccion = CShrapEncryption.DecryptString(Id_Infraccion, VariablesWeb.AuthKey);

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INFRACCION", Str_Value = _id_infraccion });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);
                //beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                //beReporte = beReporte.REPORT_VIEW,
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult VerReporteRutaInfractor(string Id_Infraccion)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {

                beReporte.NOMBRE_REPORTE = "JuntaInfracciones/rptRutaExpediente.rdl";
                beReporte.RUTA_REPORTE = "";
                string _id_infraccion = CShrapEncryption.DecryptString(Id_Infraccion, VariablesWeb.AuthKey);

                List<BEParameter> lParameter = new List<BEParameter>();

                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INFRACCION", Str_Value = _id_infraccion });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);
                //beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);


            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                //beReporte = beReporte.REPORT_VIEW,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult ArchivosJiac(string Index)
        {
            T_GENM_INFRACCION o_GENM_INFRACCION = new T_GENM_INFRACCION_LN().prd_detalle_infraccion(Index);
            ViewBag.TItulo = "Expediente: ("+o_GENM_INFRACCION.DESC_DOC_TRAMITE + ") " + o_GENM_INFRACCION.NOMBRE_INFRACTOR;

            List<T_MAE_TIPO_ARCHIVO_JIAC> l_MAE_TIPO_ARCHIVO_JIAC = new T_MAE_TIPO_ARCHIVO_JIAC_LN().prd_select_tipo_AchivoJIAC("",1,999).Where(p => p.FLG_ESTADO == true).ToList();
            o_GENM_INFRACCION.l_mae_Tipo_ArchivoJIAC = l_MAE_TIPO_ARCHIVO_JIAC;

            return View(o_GENM_INFRACCION);
        }

        [UserSystem]
        public ActionResult Expediente(string XID_INFRACCION)
        {
            ViewBag.ListarTipoArchivo= new T_MAE_TIPO_ARCHIVO_JIAC_LN().prd_select_tipo_AchivoJIAC("",1,999);

            T_GEND_ARCHIVO_DIGITAL_JIAC o_TGEND_ARCHIVO_DIGITAL_JIAC  = new T_GEND_ARCHIVO_DIGITAL_JIAC();
            o_TGEND_ARCHIVO_DIGITAL_JIAC.XID_INFRACCION = XID_INFRACCION;
            return PartialView("NuevoExpediente", o_TGEND_ARCHIVO_DIGITAL_JIAC);

        }

        [UserSystem]
        public JsonResult SaveExpediente(T_GEND_ARCHIVO_DIGITAL_JIAC o_Genm_Expediente, HttpPostedFileBase Documento_Adjunto)
        {
            o_Genm_Expediente.FEC_ACT = DateTime.Now;
            o_Genm_Expediente.FEC_REG = DateTime.Now;

            var valido = TryUpdateModel<T_GEND_ARCHIVO_DIGITAL_JIAC>(o_Genm_Expediente);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (Documento_Adjunto == null)
            {
                valido = false;
                ModelState.AddModelError("DOCUMENTO_ADJUNTO", "Debe Adjuntar el documento");
            }

            if (valido)
            {
                try
                {
                    string message = "";
                    string Nombre_Archivo = "";

                    if (_SaveArchivoFisico(Documento_Adjunto, o_Genm_Expediente, out message, out Nombre_Archivo))
                    {
                        
                            o_Genm_Expediente.FEC_REG = Variables.FechaHoy;
                            o_Genm_Expediente.FLG_ESTADO = true;
                            o_Genm_Expediente.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_Genm_Expediente.OBSERVACION = o_Genm_Expediente.OBSERVACION;
                            o_Genm_Expediente.NOM_FILE = Nombre_Archivo;
                            o_Genm_Expediente.NOM_ARCHIVO = Documento_Adjunto.FileName;
                            result = new T_GEND_ARCHIVO_DIGITAL_JIAC_LN().prd_inserta_expediente(o_Genm_Expediente);
                        
                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            _DeleteArchivoFisicos(message);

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
                url = Url.Action("ArchivosJiac", new { Index = o_Genm_Expediente.XID_INFRACCION})
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool _SaveArchivoFisico(HttpPostedFileBase Archivo, T_GEND_ARCHIVO_DIGITAL_JIAC o_Genm_Expediente, out string message, out string Nombre_Archivo)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesJIAC"];

                string extension = Path.GetExtension(Archivo.FileName).ToLower();

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                string FileName = "DGAC$" + "_" + DateTime.Now.ToString("yyyyMMddhhmmss") + extension;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + FileName;

                if (!System.IO.File.Exists(Ruta_Documento))
                {
                    Archivo.SaveAs(Ruta_Documento);
                }
                else
                {
                    message = "Ya existe un documento con el mismo nombre.";
                    Nombre_Archivo = "";
                    return false;
                }

                message = "El documento se guardo con exito";
                Nombre_Archivo = FileName;//Nombre_Archivo_Lic;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                Nombre_Archivo = "";
            }
            return false;
        }

        [UserSystem]
        public bool _DeleteArchivoFisicos(string fileName)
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
        [HttpPost]
        public JsonResult ListarArchivosJIAC(string XID_INFRACCION ,string XID_TIPO_ARCHIVO_JIAC, int page = 0, int pageSIze = 0 )
        {
            List<T_GEND_ARCHIVO_DIGITAL_JIAC> l_GEND_ARCHIVO_DIGITAL_JIAC = new T_GEND_ARCHIVO_DIGITAL_JIAC_LN().prd_sel_Pag_ArchivosJIAC(XID_INFRACCION,XID_TIPO_ARCHIVO_JIAC,page,pageSIze);
            pageSIze = l_GEND_ARCHIVO_DIGITAL_JIAC.Count == 0 ? 0 : l_GEND_ARCHIVO_DIGITAL_JIAC[0].TotalVirtual;

            return Json(new { l_GEND_ARCHIVO_DIGITAL_JIAC = l_GEND_ARCHIVO_DIGITAL_JIAC, pageSIze = pageSIze });
        }

        [UserSystem]
        public ActionResult _DownloadDocumento(string XID_ARCHIVO_DIGITAL_JIAC)
        {
            T_GEND_ARCHIVO_DIGITAL_JIAC o_Expediente = new T_GEND_ARCHIVO_DIGITAL_JIAC();
            o_Expediente = new T_GEND_ARCHIVO_DIGITAL_JIAC_LN().prd_detalle_Expediente(XID_ARCHIVO_DIGITAL_JIAC);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDigitalesJIAC"];

            //string extension = Path.GetExtension(Archivo.FileName).ToLower();

            string Ruta_Documento =
                  @"\\" + server
                + @"\" + Expediente;

            Ruta_Documento = Ruta_Documento + @"\" + o_Expediente.NOM_FILE;
            string contentType = MimeMapping.GetMimeMapping(o_Expediente.NOM_FILE);
            return File(Ruta_Documento, contentType, o_Expediente.NOM_ARCHIVO);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult _EliminarExpediente(string XID_ARCHIVO_DIGITAL_JIAC)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_ARCHIVO_DIGITAL_JIAC objExpediente = new T_GEND_ARCHIVO_DIGITAL_JIAC();

                objExpediente.XID_ARCHIVO_DIGITAL_JIAC = XID_ARCHIVO_DIGITAL_JIAC;

                objExpediente.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objExpediente.FEC_ACT = Variables.FechaHoy;
                result = new T_GEND_ARCHIVO_DIGITAL_JIAC_LN().prd_Eliminar_Expediente(objExpediente);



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

    }
}
