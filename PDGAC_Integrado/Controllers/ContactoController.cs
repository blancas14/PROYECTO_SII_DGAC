using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using Entidades.Helpers;
using Entidades.Base;
using System.Configuration;
using System.Net;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.ServiceAgents;

namespace PDGAC_Integrado.Controllers
{
    public class ContactoController : Controller
    {

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult ListaContactoAutorizacion(string Id_Persona_juridica = "", string Id_Autorizacion = "" , string filtro_Nombre = "", string filtro_Apellidos = "", int page = 0, int pageSize = 5 )
        {
            
            T_GENM_AUTORIZACION o_Genm_Autorizacion = new T_GENM_AUTORIZACION();
            o_Genm_Autorizacion.XAUTORIZACION = Id_Autorizacion;
            o_Genm_Autorizacion.XPERSONA_JURIDICA = Id_Persona_juridica;

            List<T_GENM_CONTACTO_AUTORIZACION> L_GENM_CONTACTO = new T_GENM_CONTACTO_AUTORIZACION_LN().prd_pagina_Contacto(o_Genm_Autorizacion, filtro_Nombre, filtro_Apellidos, page, pageSize);

            pageSize = L_GENM_CONTACTO.Count == 0 ? 0 : L_GENM_CONTACTO[0].TotalVirtual;

            return Json(new { L_GENM_CONTACTO = L_GENM_CONTACTO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ListaContactoCertificacion(string Id_Persona_juridica = "", string Id_Certificacion = "", string filtro_Nombre = "", string filtro_Apellidos = "", int page = 0, int pageSize = 5)
        {
            T_GENM_CERTIFICACION o_Genm_Certificacion = new T_GENM_CERTIFICACION();
            o_Genm_Certificacion.XCERTIFICACION = Id_Certificacion;
            o_Genm_Certificacion.XPERSONA_JURIDICA = Id_Persona_juridica;

            List<T_GENM_CONTACTO_CERTIFICACION> L_GENM_CONTACTO = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_pagina_Contacto(o_Genm_Certificacion, filtro_Nombre, filtro_Apellidos, page, pageSize);

            pageSize = L_GENM_CONTACTO.Count == 0 ? 0 : L_GENM_CONTACTO[0].TotalVirtual;

            return Json(new { L_GENM_CONTACTO = L_GENM_CONTACTO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Contacto(string Contacto = "", string Id_Persona_juridica = "", string FLG_RESULT = "false")
        {
            T_GENM_CONTACTO o_GenmContacto = null;

            if (Contacto.Trim().Equals(string.Empty))
            {
                o_GenmContacto = new T_GENM_CONTACTO();
                o_GenmContacto.XCONTACTO = Contacto;
                o_GenmContacto.XPERSONA_JURIDICA = Id_Persona_juridica;
                ViewData["FLG_RESULTADO"] = FLG_RESULT;
            }
            else
            {
                o_GenmContacto = new T_GENM_CONTACTO();
                o_GenmContacto.XCONTACTO = Contacto;
                o_GenmContacto = new T_GENM_CONTACTO_LN().prd_detalle_contacto(o_GenmContacto);
               // o_GenmContacto.ListaDireccion = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(PersonaNatural);
            }

            LlenarMaestras();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_Contacto", o_GenmContacto);
            }
            return PartialView("_Contacto", o_GenmContacto);
  
        }

        [UserSystemAttribute]
        public ActionResult ContactoAutorizacion(string Contacto = " ", string Id_Persona_juridica = "", string Id_Autorizacion = "")
        {
            T_GENM_CONTACTO_AUTORIZACION o_GenmContacto = null;

            if (Contacto.Trim().Equals(string.Empty))
            {
                o_GenmContacto = new T_GENM_CONTACTO_AUTORIZACION();
                o_GenmContacto.XCONTACTO_AUTORIZACION = Contacto;
                o_GenmContacto.XPERSONA_JURIDICA = Id_Persona_juridica;
                o_GenmContacto.XAUTORIZACION = Id_Autorizacion;
            }
            else
            {
                o_GenmContacto = new T_GENM_CONTACTO_AUTORIZACION();
                o_GenmContacto.XCONTACTO_AUTORIZACION = Contacto;
                o_GenmContacto = new T_GENM_CONTACTO_AUTORIZACION_LN().prd_detalle_contacto(o_GenmContacto);
            }

            LlenarMaestras();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ContactoAutorizacion", o_GenmContacto);
            }
            return PartialView("_ContactoAutorizacion", o_GenmContacto);

        }


        [UserSystemAttribute]
        public ActionResult ContactoCertificacion(string Contacto = " ", string Id_Persona_juridica = "", string Id_Certificacion = "")
        {
            T_GENM_CONTACTO_CERTIFICACION o_GenmContacto = null;

            if (Contacto.Trim().Equals(string.Empty))
            {
                o_GenmContacto = new T_GENM_CONTACTO_CERTIFICACION();
                o_GenmContacto.XCONTACTO_CERTIFICACION = Contacto;
                o_GenmContacto.XPERSONA_JURIDICA = Id_Persona_juridica;
                o_GenmContacto.XCERTIFICACION = Id_Certificacion;
            }
            else
            {
                o_GenmContacto = new T_GENM_CONTACTO_CERTIFICACION();
                o_GenmContacto.XCONTACTO_CERTIFICACION = Contacto;
                o_GenmContacto = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_detalle_contacto(o_GenmContacto);
            }

            LlenarMaestras();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ContactoCertificacion", o_GenmContacto);
            }
            return PartialView("_ContactoCertificacion", o_GenmContacto);

        }


        [UserSystemAttribute]
        public ActionResult AnularContacto(string Contacto = "", string id_persona = "", string tipo_usuario = "")
        {
            T_GENM_CONTACTO o_GenmContacto = new T_GENM_CONTACTO();
            o_GenmContacto.XCONTACTO = Contacto;
            o_GenmContacto.XPERSONA_JURIDICA = id_persona;
            o_GenmContacto.XTIPO_USUARIO = tipo_usuario;

 
            if (Request.IsAjaxRequest())
            {
                return PartialView("_EliminarContacto", o_GenmContacto);
            }
            return PartialView("_EliminarContacto", o_GenmContacto);
        }
                
        public JsonResult ListarPersonas(string objtxtNombres, string objtxtApePaterno, string objtxtApeMaterno, string objtxtNro)
        {
            List<T_GENM_PERSONA_NATURAL> l_GENM_PERSONA_NATURAL = new T_GENM_CONTACTO_LN().prd_select_personas(objtxtNombres, objtxtApePaterno, objtxtApeMaterno, objtxtNro);
            return Json(new { l_GENM_PERSONA_NATURAL = l_GENM_PERSONA_NATURAL });
        }


        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarPersonas(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                 l_Autocomplete = new T_GENM_CONTACTO_LN().prd_select_personas(Filtro);
                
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
        public JsonResult Detalle_Persona_Natural(string PersonaNatural, string tipo)
        {
            T_GENM_PERSONA_NATURAL O_Genm_PersonaNatural = new T_GENM_PERSONA_NATURAL();
            
            List<T_GENM_PERSONA_NATURAL> l_PersonaNatural = new List<T_GENM_PERSONA_NATURAL>();
            if(tipo.Equals("contacto")){
            O_Genm_PersonaNatural.XPERSONANATURAL = PersonaNatural;
            O_Genm_PersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(O_Genm_PersonaNatural);
            }
            else
            {
                O_Genm_PersonaNatural = new T_GENM_CONTACTO_LN().prd_detalle_persona_natural(PersonaNatural);
            }
            l_PersonaNatural.Add(O_Genm_PersonaNatural);
            return Json(new {l_PersonaNatural = l_PersonaNatural }, JsonRequestBehavior.AllowGet);
        }

        private void LlenarMaestras()
        {
            
            //ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);
            //ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
            //ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);
            ViewBag.ListaCargo = new T_GENM_CARGO_LN().prd_select_cargo();
            //ViewBag.ListaGenero = oListaEnumMaestras[UtilFactoria.EnumMaestras.Genero].ToList();
        }

        public bool ValidaSaveContacto(T_GENM_CONTACTO oContacto)
        {
            ModelState.Clear();
            //declaramos las variables
            string id_persona = oContacto.XPERSONA_NATURAL;
            string cargo = oContacto.XCARGO;

            //evaluamos mensajes de dsalida segun Condicion
            if (id_persona == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO_CONTACTO", "El Contacto no es valido");
            }
            if(cargo == null)
            {
                ModelState.AddModelError("XCARGO", "Debe seleccionar un cargo");
            }

                return ModelState.IsValid;
        }

        public bool ValidaSaveContactoAtorizacion(T_GENM_CONTACTO_AUTORIZACION oContacto)
        {
            ModelState.Clear();
            //declaramos las variables
            string id_persona = oContacto.XPERSONA_NATURAL;
            string cargo = oContacto.XCARGO;

            //evaluamos mensajes de dsalida segun Condicion
            if (id_persona == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO_AUTORIZACION", "El Contacto no es valido");
            }
            if (cargo == null)
            {
                ModelState.AddModelError("XCARGO", "Debe seleccionar un cargo");
            }

            return ModelState.IsValid;
        }

        public bool ValidaSaveContactoCertificacion(T_GENM_CONTACTO_CERTIFICACION oContacto)
        {
            ModelState.Clear();
            //declaramos las variables
            string id_persona = oContacto.XPERSONA_NATURAL;
            string cargo = oContacto.XCARGO;

            //evaluamos mensajes de dsalida segun Condicion
            if (id_persona == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO_CERTIFICACION", "El Contacto no es valido");
            }
            if (cargo == null)
            {
                ModelState.AddModelError("XCARGO", "Debe seleccionar un cargo");
            }

            return ModelState.IsValid;
        }

        //VALIDA LOS DATOS DE LA PERSONA NATURAL
        public bool ValidarContactoPNatural(T_GENM_CONTACTO_PNATURAL oContactoPNatural)
        {
            ModelState.Clear();
            //Declaramos las Variables

            string NOMBRES_C=oContactoPNatural.NOMBRES_C;
            string APELLIDO_PATERNO_C=oContactoPNatural.APELLIDO_PATERNO_C;
            string APELLIDO_MATERNO_C=oContactoPNatural.APELLIDO_MATERNO_C;

            string XID_CGENERO=oContactoPNatural.XID_CGENERO;
            string XID_CESTADOCIVIL=oContactoPNatural.XID_CESTADOCIVIL;
            string XID_CTDOCUMENTO=oContactoPNatural.XID_CTDOCUMENTO;
            string NUMERO_DOCUMENTO_C=oContactoPNatural.NUMERO_DOCUMENTO_C;

            string TELEFONO_C=oContactoPNatural.TELEFONO_C;
            string CORREO_C=oContactoPNatural.CORREO_C;
            string DIRECCION_C=oContactoPNatural.DIRECCION_C;
            string XID_CPAIS=oContactoPNatural.XID_CPAIS == null ? " " : CShrapEncryption.DecryptString(oContactoPNatural.XID_CPAIS, VariablesWeb.AuthKey);
            string XID_CNACIONALIDAD=oContactoPNatural.XID_CNACIONALIDAD;
            string FECHA_NACIMIENTO_C=oContactoPNatural.FECHA_NACIMIENTO_C;
            string XID_CDEPARTAMENTO = oContactoPNatural.XID_CDEPARTAMENTO;
            string XID_CPROVINCIA = oContactoPNatural.XID_CPROVINCIA;
            string XID_CDISTRITO = oContactoPNatural.XID_CDISTRITO;

            if (NOMBRES_C == null)
            {
                ModelState.AddModelError("NOMBRES_C", "Debe Ingresar el Nombre");
            }
            if (APELLIDO_PATERNO_C == null)
            {
                ModelState.AddModelError("APELLIDO_PATERNO_C", "Debe Ingresar el Apellido Paterno");
            }
            /*if (APELLIDO_MATERNO == null)
            {
                ModelState.AddModelError("APELLIDO_MATERNO", "Debe Ingresar el Apellido Materno");
            }*/
            if (XID_CGENERO == null)
            {
                ModelState.AddModelError("XID_CGENERO", "Debe Ingresar el Tipo de Genero");
            }
            if (XID_CESTADOCIVIL == null)
            {
                ModelState.AddModelError("XID_CESTADOCIVIL", "Debe seleccionar el estdo Civil");
            }
            if (XID_CTDOCUMENTO == null)
            {
                ModelState.AddModelError("XID_CTDOCUMENTO", "Debe seleccionar el Tipo de Documento");
            }

            if (NUMERO_DOCUMENTO_C == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO_C", "Debe Ingresar el Nro de Documento");
            }
            if (TELEFONO_C == null)
            {
                ModelState.AddModelError("TELEFONO_C", "Debe Ingresar un Nro de Telefono");
            }
            if (CORREO_C == null)
            {
                ModelState.AddModelError("CORREO_C", "Debe ingresar el correo");
            }
            if (DIRECCION_C == null)
            {
                ModelState.AddModelError("DIRECCION_C", "Debe ingresar la Direccion");
            }
            if (FECHA_NACIMIENTO_C == null)
            {
                ModelState.AddModelError("FECHA_NACIMIENTO_C", "Debe ingresar la Fecha de Nacimianto");
            }
            if (XID_CPAIS.Equals(" "))
            {
                ModelState.AddModelError("XID_CPAIS", "Debe seleccionar el Pais");
            }
            /*if (XID_CPAIS.Equals("1")) //PERU
             {
                 if (XID_CDEPARTAMENTO == null)
                 {
                     ModelState.AddModelError("XID_CDEPARTAMENTO", "Debe seleccionar el Departamento");
                 }
                 if (XID_CPROVINCIA == null)
                 {
                     ModelState.AddModelError("XID_CPROVINCIA", "Debe seleccionar la Provincia");
                 }
                 if (XID_CDISTRITO == null)
                 {
                     ModelState.AddModelError("XID_CDISTRITO", "Debe seleccionar el Distrito");
                 }
             }*/
            if (XID_CNACIONALIDAD == null)
            {
                ModelState.AddModelError("XID_CNACIONALIDAD", "Debe seleccionar la Nacionalidad");
            }

            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePersonaNatural(T_GENM_CONTACTO_PNATURAL oContactoPNatural)
        {
            oContactoPNatural.FEC_ACT_C = DateTime.Now;
            oContactoPNatural.FEC_REG_C = DateTime.Now;

            var valido = true;
            var valido2 = ValidarContactoPNatural(oContactoPNatural);
            var valido3 = TryUpdateModel<T_GENM_CONTACTO_PNATURAL>(oContactoPNatural);

            if (!valido2 || !valido3)
            {
                valido = false;
            }
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oContactoPNatural.FEC_ACT_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_ACT_C = 0;
                    if(DataUtil.NullString(oContactoPNatural.XID_CPNATURAL).Trim().Equals(string.Empty))
                    {
                        oContactoPNatural.FEC_REG_C = Variables.FechaHoy;
                        oContactoPNatural.ID_USUARIO_REG_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_CONTACTO_PNATURAL_LN().prd_Inserta_Contacto_CNatural(oContactoPNatural);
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
                url = Url.Action("Contacto")
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveContacto(T_GENM_CONTACTO oContacto)
        {
            oContacto.FEC_ACT = DateTime.Now;
            oContacto.FEC_REG = DateTime.Now;
            oContacto.FLG_ESTADO = true;

            //var valido = TryUpdateModel<T_GENM_CONTACTO>(oContacto);
            var valido = ValidaSaveContacto(oContacto);
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    
                    if (oContacto.XCONTACTO.Trim().Equals(string.Empty))
                    {
                        oContacto.FEC_REG = Variables.FechaHoy;
                        oContacto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONTACTO_LN().prd_inserta_contacto(oContacto);
                    }
                    else
                    {
                        oContacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oContacto.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_CONTACTO_LN().prd_actualiza_contacto(oContacto);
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
                url = Url.Action("_ListaContacto")
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveContactoAutorizacion(T_GENM_CONTACTO_AUTORIZACION oContacto)
        {
            oContacto.FEC_ACT = DateTime.Now;
            oContacto.FEC_REG = DateTime.Now;
            oContacto.FLG_ESTADO = true;
            //var valido = TryUpdateModel<T_GENM_CONTACTO_AUTORIZACION>(oContacto);
            var valido = ValidaSaveContactoAtorizacion(oContacto);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if (oContacto.XCONTACTO_AUTORIZACION.Trim().Equals(string.Empty))
                    {
                        oContacto.FEC_REG = Variables.FechaHoy;
                        oContacto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONTACTO_AUTORIZACION_LN().prd_inserta_contacto_autorizacion(oContacto);
                    }
                    else
                    {
                        oContacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oContacto.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_CONTACTO_AUTORIZACION_LN().prd_actualiza_contacto(oContacto);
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
                url = Url.Action("_ListaContacto")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveContactoCertificacion(T_GENM_CONTACTO_CERTIFICACION oContacto)
        {
            oContacto.FEC_ACT = DateTime.Now;
            oContacto.FEC_REG = DateTime.Now;
            oContacto.FLG_ESTADO = true;
            //var valido = TryUpdateModel<T_GENM_CONTACTO_CERTIFICACION>(oContacto);
            var valido = ValidaSaveContactoCertificacion(oContacto);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {

                    if (oContacto.XCONTACTO_CERTIFICACION.Trim().Equals(string.Empty))
                    {
                        oContacto.FEC_REG = Variables.FechaHoy;
                        oContacto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_inserta_contacto_certificacion(oContacto);
                    }
                    else
                    {
                        oContacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oContacto.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_actualiza_contacto(oContacto);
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
                url = Url.Action("_ListaContacto")
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminaContacto(string contacto)
        {
            T_GENM_CONTACTO oContacto = new T_GENM_CONTACTO();
            oContacto.XCONTACTO = contacto;
            
            oContacto.FEC_ACT = DateTime.Now;
            oContacto.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_CONTACTO>(oContacto);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {

                        oContacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oContacto.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_CONTACTO_LN().prd_elimina_contacto(oContacto);
                    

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
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminaContactoAutorizacion(string contacto)
        {
            T_GENM_CONTACTO_AUTORIZACION oContacto = new T_GENM_CONTACTO_AUTORIZACION();
            oContacto.XCONTACTO_AUTORIZACION = contacto;
            oContacto.FEC_ACT = DateTime.Now;
            oContacto.FEC_REG = DateTime.Now;
           // var valido = TryUpdateModel<T_GENM_CONTACTO_autori>(oContacto);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                oContacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oContacto.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_CONTACTO_AUTORIZACION_LN().prd_elimina_contacto(oContacto);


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
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminaContactoCertificacion(string contacto)
        {
            T_GENM_CONTACTO_CERTIFICACION oContacto = new T_GENM_CONTACTO_CERTIFICACION();
            oContacto.XCONTACTO_CERTIFICACION = contacto;
            oContacto.FEC_ACT = DateTime.Now;
            oContacto.FEC_REG = DateTime.Now;
            // var valido = TryUpdateModel<T_GENM_CONTACTO_autori>(oContacto);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                oContacto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oContacto.FEC_ACT = Variables.FechaHoy;
                result = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_elimina_contacto(oContacto);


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
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        public ActionResult PersonaNatural(string PersonaNatural = "")
        {
            //T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

            T_GENM_CONTACTO_PNATURAL o_GenmContactoPNatural = null;

            if (PersonaNatural.Trim().Equals(string.Empty))
            {
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
                o_GenmContactoPNatural.XID_CPNATURAL = PersonaNatural;
                o_GenmContactoPNatural.FLG_ESTADO_C = true;


                ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);

                ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
                ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);

                ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

                ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
                ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

                var genero = (int)EnumGenero.MASCULINO;
                var estado_civil = (int)EnumEstadoCivil.Soltero;
                var pais = (int)EnumPais.Peru;
                var nacionalidad = (int)EnumNacionalidad.Peruano;
                var tipodoc = (int)EnumTipoDocumentoIdentidad.DNI;


                o_GenmContactoPNatural.XID_CGENERO = CShrapEncryption.EncryptString(genero.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CESTADOCIVIL = CShrapEncryption.EncryptString(estado_civil.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CPAIS = CShrapEncryption.EncryptString(pais.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(nacionalidad.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(tipodoc.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.DIRECCION_C = "SIN DIRECCION";
                o_GenmContactoPNatural.FECHA_NACIMIENTO_C = "01/01/1900";
                o_GenmContactoPNatural.TELEFONO_C = "1234567";

            }

            //LlenarMaestrasPersona();

            if (Request.IsAjaxRequest())
            {
                return PartialView("_PersonaNatural", o_GenmContactoPNatural);
            }

            return View("_PersonaNatural", o_GenmContactoPNatural);
        }

        private void LlenarMaestrasPersona()
        {

            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);

            ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
            ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);
            
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

        }


        #region CONSULTA DE CONTACTO DESDE WEB SERVICE SUNAT

        [UserSystemAttribute]
        public ActionResult ContactoSUNAT(T_GENM_CONTACTO o_T_GENM_CONTACTO)
        {
            //T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

            T_GENM_CONTACTO_PNATURAL o_GenmContactoPNatural = null;

                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
                o_GenmContactoPNatural.XID_CPNATURAL = null;
                o_GenmContactoPNatural.FLG_ESTADO_C = true;


                ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);

                ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
                ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);

                ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

                ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
                ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();


                List<T_GENM_CARGO> L_Cargo = new T_GENM_CARGO_LN().prd_select_cargo();
                ViewBag.ListaCargo = L_Cargo;

                var genero = (int)EnumGenero.MASCULINO;
                var estado_civil = (int)EnumEstadoCivil.Soltero;
                var pais = (int)EnumPais.Peru;
                var nacionalidad = (int)EnumNacionalidad.Peruano;

                /*
                 DESCRIPCION DE TABLAS SUNAT
                                     
                        ****************** 
                        N° | DESCRIPCIÓN
                        ****************** 
                        0	 OTROS TIPOS DE DOCUMENTOS
                        1	 DOCUMENTO NACIONAL DE IDENTIDAD (DNI)
                        4	 CARNET DE EXTRANJERIA
                        6	 REGISTRO ÚNICO DE CONTRIBUYENTES
                        7	 PASAPORTE
                 */
                var tipodoc = 0;
                if(o_T_GENM_CONTACTO.XTIPO_DOCUMENTO.Trim().Equals("1"))
                    tipodoc = (int)EnumTipoDocumentoIdentidad.DNI;
                else if (o_T_GENM_CONTACTO.XTIPO_DOCUMENTO.Trim().Equals("4"))
                    tipodoc = (int)EnumTipoDocumentoIdentidad.CE;
                else if (o_T_GENM_CONTACTO.XTIPO_DOCUMENTO.Trim().Equals("6"))
                    tipodoc = (int)EnumTipoDocumentoIdentidad.RUC;
                else if (o_T_GENM_CONTACTO.XTIPO_DOCUMENTO.Trim().Equals("7"))
                    tipodoc = (int)EnumTipoDocumentoIdentidad.PASAPORTE;
                else
                    tipodoc = (int)EnumTipoDocumentoIdentidad.OTROS;


                if (o_T_GENM_CONTACTO.XTIPO_DOCUMENTO.Trim().Equals("1") && o_T_GENM_CONTACTO.NUMERO_DOCUMENTO.Trim().Length > 0)
                    ViewBag.FLG_DNI = true;
                else
                    ViewBag.FLG_DNI = false;

                o_GenmContactoPNatural.XID_CGENERO = CShrapEncryption.EncryptString(genero.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CESTADOCIVIL = CShrapEncryption.EncryptString(estado_civil.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CPAIS = CShrapEncryption.EncryptString(pais.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(nacionalidad.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(tipodoc.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.DIRECCION_C = "SIN DIRECCION";
                
                o_GenmContactoPNatural.TELEFONO_C = "1234567";

                var array_nombre = o_T_GENM_CONTACTO.NOMBRES.Split(' ');

                if (array_nombre.Length>=3)
                {
                    o_GenmContactoPNatural.APELLIDO_PATERNO_C = DataUtil.NullString(array_nombre[0]).ToString();
                    o_GenmContactoPNatural.APELLIDO_MATERNO_C = DataUtil.NullString(array_nombre[1]).ToString();
                    o_GenmContactoPNatural.NOMBRES_C = o_T_GENM_CONTACTO.NOMBRES.Replace(o_GenmContactoPNatural.APELLIDO_PATERNO_C + " " + o_GenmContactoPNatural.APELLIDO_MATERNO_C, " ").Trim();
                }
                else
                {
                        try
                        {
                             o_GenmContactoPNatural.APELLIDO_PATERNO_C = DataUtil.NullString(array_nombre[0]).ToString();
                             o_GenmContactoPNatural.APELLIDO_MATERNO_C = DataUtil.NullString(array_nombre[1]).ToString();
                             o_GenmContactoPNatural.NOMBRES_C = o_T_GENM_CONTACTO.NOMBRES.Replace(o_GenmContactoPNatural.APELLIDO_PATERNO_C + " " + o_GenmContactoPNatural.APELLIDO_MATERNO_C, " ").Trim();
                        }
                        catch (Exception)
                        {
                            o_GenmContactoPNatural.APELLIDO_PATERNO_C = DataUtil.NullString(o_GenmContactoPNatural.APELLIDO_PATERNO_C).Trim().Length == 0 ? "" : o_GenmContactoPNatural.APELLIDO_PATERNO_C.Trim();
                            o_GenmContactoPNatural.APELLIDO_MATERNO_C = DataUtil.NullString(o_GenmContactoPNatural.APELLIDO_MATERNO_C).Trim().Length == 0 ? "" : o_GenmContactoPNatural.APELLIDO_MATERNO_C.Trim();
                            o_GenmContactoPNatural.NOMBRES_C = DataUtil.NullString(o_GenmContactoPNatural.NOMBRES_C).Trim().Length == 0 ? "" : o_GenmContactoPNatural.NOMBRES_C.Trim();
                        }   
                }
                //Contactos
                try
                {
                    o_GenmContactoPNatural.CORREO_C = DataUtil.NullString(o_GenmContactoPNatural.APELLIDO_PATERNO_C).Trim().ToLower() +
                                                  DataUtil.NullString(o_GenmContactoPNatural.APELLIDO_MATERNO_C).Trim().ToLower() +
                                                  DataUtil.NullString(o_GenmContactoPNatural.NOMBRES_C).Trim() == "" ? "" : DataUtil.NullString(o_GenmContactoPNatural.NOMBRES_C.Trim().Substring(0, 1)).ToLower() +
                                                  "@gmail.com";
                }
                catch (Exception)
                {
                    o_GenmContactoPNatural.CORREO_C = DataUtil.NullString(o_GenmContactoPNatural.APELLIDO_PATERNO_C).Trim().ToLower() +
                                                  DataUtil.NullString(o_GenmContactoPNatural.APELLIDO_MATERNO_C).Trim().ToLower() +
                                                  DataUtil.NullString(o_GenmContactoPNatural.NOMBRES_C).Trim() +
                                                  "@gmail.com";
                }
                
                


                o_GenmContactoPNatural.FECHA_NACIMIENTO_C = o_T_GENM_CONTACTO.STR_FEC_NAC;
                o_GenmContactoPNatural.NUMERO_DOCUMENTO_C = o_T_GENM_CONTACTO.NUMERO_DOCUMENTO;
            
                //ANALIZAMOS SU CARGO
                try
                {
                    var arrayCargo = o_T_GENM_CONTACTO.CARGO_DESCRIPCION.Split('-');
                    if (L_Cargo.Where(p => p.DESCRIPCION == arrayCargo[1].ToString().Trim()).Count()>0)
                        o_GenmContactoPNatural.XCARGO = DataUtil.NullString(L_Cargo.Where(p => p.DESCRIPCION == arrayCargo[1].ToString().Trim()).First().XCARGO.Trim());
                    else
                        o_GenmContactoPNatural.XCARGO = "";
                    
                }
                catch (Exception)
                {
                    o_GenmContactoPNatural.XCARGO = "";
                }
                

            return PartialView("_PersonaNatural_wwss", o_GenmContactoPNatural);
        }
        #endregion


        #region CONSULTA DNI - RENIEC

        [UserSystem]
        [AjaxOnly]
        public ActionResult ServicioReniec(string NUMERO_DOCUMENTO)
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_detalle_persona_natural(NUMERO_DOCUMENTO);

            bool valido = true;
            mResponse error;
            string errores = "";

            try
            {
            
                //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                Dictionary<string, object> result = new Dictionary<string, object>();

                T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.RENIEC;
                obj_Consulta.STR_DATO = NUMERO_DOCUMENTO;

                o_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out error);

                if (o_GENM_PERSONA_NATURAL == null)
                {
                    valido = !valido;
                    errores = error.Mensaje;
                }
                else
                {
                    /*SU ESTADO CIVIL */

                    List<T_MAE_TIPO_ESTADO_CIVIL> L_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
                    if (L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).Count() > 0)
                        o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).First().XTIPOESTADOCIVIL;
                    else
                        o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = "";

                }

                //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                obj_Consulta.STR_ERROR = errores;
                obj_Consulta.FEC_REG = Variables.FechaHoy;
                obj_Consulta.FLG_EXITO = valido;

                result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_ALL(obj_Consulta);

                if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                {
                    valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                    errores = errores + ". " + result["message"].ToString();
                }

            }
            catch (Exception ex)
            {
                    return Json(new
                    {
                        rpta = !valido,
                        errores = ex.Message.ToString(),
                        url = Url.Action("Index")
                    });
            }

            return Json(new
            {
                rpta = valido,
                errores = errores,
                data = o_GENM_PERSONA_NATURAL
            }, JsonRequestBehavior.AllowGet);
        }

        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out string error)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {

                CarnetExtranjeria o_CarnetExt = new CarnetExtranjeria();
                o_CarnetExt = wsServiceOngei.MigraciogetCarnetExt(NUMERO_DOCUMENTO, "CE");


                var response = o_CarnetExt.numRespuesta;

                if (response == "0000")
                {
                    var datosPersona = o_CarnetExt;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.nombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.primerApellido;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.segundoApellido;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else
                {
                    error = "Carnet Ext. consultado no válido";
                }
            }
            catch
            {
                error = "El servicio de consulta no esta operativo, por favor continue rellenando lo campos maunalmente";
            }

            return o_Persona_Natural;
        }

        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();
            wsReniecConsultaDNI.Timeout = 20000;
            wsReniecConsultaDNI.Proxy = _webP;
            wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                var consultaDNI = new objConsultaDNI()
                {
                    usuario = Variables.usuario_RENIEC,
                    password = Variables.password_RENIEC,

                    nuDniConsulta = (NUMERO_DOCUMENTO ?? "")
                };
                var response = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });

                if (response != null)
                {
                    if (response.ListaConsulta.coResultado == "0000")
                    {
                        var datosPersona = response.ListaConsulta.datosPersona;

                        o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                        o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                        o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                        o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                        o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                        o_Persona_Natural.UBIGEO = datosPersona.ubigeo;
                        o_Persona_Natural.DIRECCION = datosPersona.direccion;
                        o_Persona_Natural.ESTADO_CIVIL = datosPersona.estadoCivil;
                        o_Persona_Natural.RESTRICCION = datosPersona.restriccion;
                        o_Persona_Natural.FOTO = "data:image/png;base64," + Convert.ToBase64String(datosPersona.foto).ToString();
                    }
                    else
                    {
                        error = "Error al consultar el DNI. " + response.ListaConsulta.deResultado;
                    }
                }
                else
                {
                    error = "No existen datos asociados a su consulta ó el servicio con RENIEC no esta operativo en estos momentos, vuelva a intentarlo más tarde.";
                }

            }
            catch (Exception ex)
            {
                error = "El servicio con RENIEC no esta operativo." + ex.Message.ToString();
            }

            return o_Persona_Natural;
        }


        #endregion



        #region SAVE - DATOS PERSONA NATURAL Y CONTACTOS

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePersonaNaturalwwss(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA)
        {
            oContactoPNatural.FEC_ACT_C = DateTime.Now;
            oContactoPNatural.FEC_REG_C = DateTime.Now;

            var valido = true;
            
            var valido2 = ValidarContactoPNatural(oContactoPNatural);
            var valido3 = TryUpdateModel<T_GENM_CONTACTO_PNATURAL>(oContactoPNatural);

            if (!valido2 || !valido3)
            {
                valido = false;
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                { 
                    oContactoPNatural.FEC_ACT_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_ACT_C = 0;

                    if (DataUtil.NullString(oContactoPNatural.XID_CPNATURAL).Trim().Equals(string.Empty))
                    {
                        oContactoPNatural.FEC_REG_C = Variables.FechaHoy;
                        oContactoPNatural.ID_USUARIO_REG_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                        result = new T_GENM_CONTACTO_PNATURAL_LN().prd_Inserta_Contacto_PN_WWSS(oContactoPNatural, XPERSONAJURIDICA);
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
                url = Url.Action("Contacto")
            }, JsonRequestBehavior.AllowGet);
        }

        #endregion

        [UserSystemAttribute]
        public ActionResult AddContactoAuto(string Contacto = "")
        {
            //T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

            T_GENM_CONTACTO_PNATURAL o_GenmContactoPNatural = null;
            
            List<int> l_tipo_docu = new List<int>();
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.DNI);
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.PASAPORTE);
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.CE);

            ViewData["Id_Pasaporte"] = CShrapEncryption.EncryptString(((int)EnumTipoDocumentoIdentidad.PASAPORTE).ToString(), VariablesWeb.AuthKey);

            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100).Where(p => l_tipo_docu.Any( td => td == p.ID_TIPO_DOCUMENTO)).ToList();

            ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
            ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);

            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

            List<T_GENM_CARGO> L_Cargo = new T_GENM_CARGO_LN().prd_select_cargo();
                ViewBag.ListaCargo = L_Cargo;
                ViewBag.FLG_DNI = true;
            if(DataUtil.NullString(Contacto).Trim().Equals(string.Empty))
            {
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
                o_GenmContactoPNatural.XID_CPNATURAL = null;
                o_GenmContactoPNatural.FLG_ESTADO_C = true;
                                
                var genero = (int)EnumGenero.MASCULINO;
                var pais = (int)EnumPais.Peru;
                var nacionalidad = (int)EnumNacionalidad.Peruano;
                var tipodoc = (int)EnumTipoDocumentoIdentidad.DNI;

                

                o_GenmContactoPNatural.XID_CGENERO = CShrapEncryption.EncryptString(genero.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CPAIS = CShrapEncryption.EncryptString(pais.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(nacionalidad.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(tipodoc.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.FECHA_NACIMIENTO_C = "01/01/1900";
                o_GenmContactoPNatural.TELEFONO_C = "1234567";

                o_GenmContactoPNatural.XCONTACTO = DataUtil.NullString(Contacto);
            }
            else
            {
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL_LN().prd_det_contacto_auto(Contacto);

                o_GenmContactoPNatural.XCONTACTO = DataUtil.NullString(Contacto);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmContactoPNatural.XID_CDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmContactoPNatural.XID_CPROVINCIA);

            }
            

            return PartialView("AddContactoAuto", o_GenmContactoPNatural);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAddContactoAuto(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA, string XAUTORIZACION)
        {
            oContactoPNatural.FEC_ACT_C = DateTime.Now;
            oContactoPNatural.FEC_REG_C = DateTime.Now;

            var valido = true;

            var valido2 = ValidarContactoPNatural(oContactoPNatural);
            var valido3 = TryUpdateModel<T_GENM_CONTACTO_PNATURAL>(oContactoPNatural);

            if (!valido2 || !valido3)
            {
                valido = false;
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oContactoPNatural.FEC_ACT_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_ACT_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oContactoPNatural.FEC_REG_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_REG_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CONTACTO_PNATURAL_LN().prd_add_contacto_auto(oContactoPNatural, XPERSONAJURIDICA, XAUTORIZACION);
                    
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
                url = Url.Action("Contacto")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult AddContacto(string Contacto = "")
        {
            //T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

            T_GENM_CONTACTO_PNATURAL o_GenmContactoPNatural = null;

            List<int> l_tipo_docu = new List<int>();
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.DNI);
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.PASAPORTE);
            l_tipo_docu.Add((int)EnumTipoDocumentoIdentidad.CE);

            ViewData["Id_Pasaporte"] = CShrapEncryption.EncryptString(((int)EnumTipoDocumentoIdentidad.PASAPORTE).ToString(), VariablesWeb.AuthKey);

            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100).Where(p => l_tipo_docu.Any(td => td == p.ID_TIPO_DOCUMENTO)).ToList();

            ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
            ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);

            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

            ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
            ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

            List<T_GENM_CARGO> L_Cargo = new T_GENM_CARGO_LN().prd_select_cargo();
            ViewBag.ListaCargo = L_Cargo;
            ViewBag.FLG_DNI = true;
            if (DataUtil.NullString(Contacto).Trim().Equals(string.Empty))
            {
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
                o_GenmContactoPNatural.XID_CPNATURAL = null;
                o_GenmContactoPNatural.FLG_ESTADO_C = true;

                var genero = (int)EnumGenero.MASCULINO;
                var pais = (int)EnumPais.Peru;
                var nacionalidad = (int)EnumNacionalidad.Peruano;
                var tipodoc = (int)EnumTipoDocumentoIdentidad.DNI;



                o_GenmContactoPNatural.XID_CGENERO = CShrapEncryption.EncryptString(genero.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CPAIS = CShrapEncryption.EncryptString(pais.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CNACIONALIDAD = CShrapEncryption.EncryptString(nacionalidad.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.XID_CTDOCUMENTO = CShrapEncryption.EncryptString(tipodoc.ToString(), VariablesWeb.AuthKey);
                o_GenmContactoPNatural.FECHA_NACIMIENTO_C = "01/01/1900";
                o_GenmContactoPNatural.TELEFONO_C = "1234567";
                o_GenmContactoPNatural.XCONTACTO = DataUtil.NullString(Contacto);
            }
            else
            {
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL();
                o_GenmContactoPNatural = new T_GENM_CONTACTO_PNATURAL_LN().prd_det_contacto(Contacto);
                o_GenmContactoPNatural.XCONTACTO = DataUtil.NullString(Contacto);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmContactoPNatural.XID_CDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmContactoPNatural.XID_CPROVINCIA);

            }


            return PartialView("AddContacto", o_GenmContactoPNatural);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAddContacto(T_GENM_CONTACTO_PNATURAL oContactoPNatural, string XPERSONAJURIDICA)
        {
            oContactoPNatural.FEC_ACT_C = DateTime.Now;
            oContactoPNatural.FEC_REG_C = DateTime.Now;

            var valido = true;

            var valido2 = ValidarContactoPNatural(oContactoPNatural);
            var valido3 = TryUpdateModel<T_GENM_CONTACTO_PNATURAL>(oContactoPNatural);

            if (!valido2 || !valido3)
            {
                valido = false;
            }

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    oContactoPNatural.FEC_ACT_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_ACT_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oContactoPNatural.FEC_REG_C = Variables.FechaHoy;
                    oContactoPNatural.ID_USUARIO_REG_C = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_CONTACTO_PNATURAL_LN().prd_add_contacto(oContactoPNatural, XPERSONAJURIDICA);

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
                url = Url.Action("Contacto")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult Servicios(string NUMERO_DOCUMENTO, string TIPO_DOCUMENTO)
        {
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_detalle_persona_natural(NUMERO_DOCUMENTO);

            bool valido = true;
            string error = "";
            string errores = "";

            int tipo_documento = Convert.ToInt32(CShrapEncryption.DecryptString(TIPO_DOCUMENTO, VariablesWeb.AuthKey));

            try
            {

                //INSTANCIAMOS PARA VERIFICAR EL EXITO DE LA CONSULTA
                Dictionary<string, object> result = new Dictionary<string, object>();

                T_GENM_CONSULTA_WWSS_SERVICE obj_Consulta = new T_GENM_CONSULTA_WWSS_SERVICE();
                obj_Consulta.FEC_CONSULTA = Variables.FechaHoy;
                obj_Consulta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj_Consulta.ID_WWSS_SERVICE = (int)EnumServiciosPIDE.RENIEC;
                obj_Consulta.STR_DATO = NUMERO_DOCUMENTO;

                switch (tipo_documento)
                {
                    case (int)EnumTipoDocumentoIdentidad.DNI:
                        o_GENM_PERSONA_NATURAL = wwss_detalle_persona_natural(NUMERO_DOCUMENTO, out error);
                        break;
                    case (int)EnumTipoDocumentoIdentidad.CE:
                        o_GENM_PERSONA_NATURAL = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out error);
                        break;
                    case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                        error = "El servicio no esta disponible para el Tipo Documento: Pasaporte. Ingrese los datos manualmente";
                        break;
                }

                //o_GENM_PERSONA_NATURAL = wwss_detalle_persona_natural(NUMERO_DOCUMENTO, out error);

                if (o_GENM_PERSONA_NATURAL == null)
                {
                    valido = !valido;
                    errores = error;
                }
                else
                {
                    /*SU ESTADO CIVIL */

                    List<T_MAE_TIPO_ESTADO_CIVIL> L_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
                    if (L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).Count() > 0)
                        o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).First().XTIPOESTADOCIVIL;
                    else
                        o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = "";

                }

                //INSSRTAMOS LA CONSULTA REALIZADA AL SERVICIO
                obj_Consulta.STR_ERROR = errores;
                obj_Consulta.FEC_REG = Variables.FechaHoy;
                obj_Consulta.FLG_EXITO = valido;

                result = new T_GENM_CONSULTA_WWSS_SERVICE_LN().PRD_INSERT_CONSULTA_WWSS_ALL(obj_Consulta);

                if (!Convert.ToBoolean(Convert.ToInt16(result["flag"])))
                {
                    valido = Convert.ToBoolean(Convert.ToInt16(result["flag"].ToString()));
                    errores = errores + ". " + result["message"].ToString();
                }

            }
            catch (Exception ex)
            {
                return Json(new
                {
                    rpta = !valido,
                    errores = ex.Message.ToString(),
                    url = Url.Action("Index")
                });
            }

            return Json(new
            {
                rpta = valido,
                errores = errores,
                data = o_GENM_PERSONA_NATURAL
            }, JsonRequestBehavior.AllowGet);
        }

        


    }


}
