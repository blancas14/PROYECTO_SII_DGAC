using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class PersonaNaturalExtController : Controller
    {
        //
        // GET: /PersonaNaturalExt/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", string filtroMat = "", string filtroPat = "", string filtroDoc = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GENM_PERSONA_NATURAL> l_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_pagina_PersonaNatural(filtro, filtroMat, filtroPat, filtroDoc, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_T_GENM_PERSONA_NATURAL.Count == 0)
            {
                l_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_pagina_PersonaNatural(filtro, filtroMat, filtroPat, filtroDoc, 1, hdRegxPag_otragrilla);
            }

            if (l_T_GENM_PERSONA_NATURAL.Count > 0)
            {
                l_T_GENM_PERSONA_NATURAL[0].CantRegxPag = hdRegxPag_otragrilla;
                l_T_GENM_PERSONA_NATURAL[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaPersonaNatural", l_T_GENM_PERSONA_NATURAL);
            }
            else
            {
                return View(l_T_GENM_PERSONA_NATURAL);
            }
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarPersonaNatural(string objNombres, string objAmaterno, string objApaterno, string objDocumento, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PERSONA_NATURAL> L_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_sel_pag_persona_natural(objNombres, objAmaterno, objApaterno, objDocumento, page, pageSize);

            pageSize = L_GENM_PERSONA_NATURAL.Count == 0 ? 0 : L_GENM_PERSONA_NATURAL[0].TotalVirtual;

            return Json(new { L_GENM_PERSONA_NATURAL = L_GENM_PERSONA_NATURAL, pageSize = pageSize });
        }



        [UserSystemAttribute]
        public ActionResult PersonaNatural(string PersonaNatural = "")
        {
            T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

            if (PersonaNatural.Trim().Equals(string.Empty))
            {
                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL();
                o_GenmPersonaNatural.XPERSONANATURAL = PersonaNatural;
                o_GenmPersonaNatural.FLG_ESTADO = true;

                ViewBag.ListaProvincia = new List<T_GENM_PROVINCIA>();
                ViewBag.ListaDistrito = new List<T_GENM_DISTRITO>();

                o_GenmPersonaNatural.ListaDireccion = new List<T_GENM_DIRECCION>();

                ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);
                ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
                ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);
                ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
                ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
                ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

                ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
                ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

                var genero = (int)EnumGenero.MASCULINO;
                var estado_civil = (int)EnumEstadoCivil.Soltero;
                var pais = (int)EnumPais.Peru;
                var nacionalidad = (int)EnumNacionalidad.Peruano;
                var tipodoc = (int)EnumTipoDocumentoIdentidad.DNI;


                o_GenmPersonaNatural.XTIPOGENERO = CShrapEncryption.EncryptString(genero.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XTIPOESTADOCIVIL = CShrapEncryption.EncryptString(estado_civil.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XPAIS = CShrapEncryption.EncryptString(pais.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XID_NACIONALIDAD = CShrapEncryption.EncryptString(nacionalidad.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.XID_TIPO_DOCUMENTO = CShrapEncryption.EncryptString(tipodoc.ToString(), VariablesWeb.AuthKey);
                o_GenmPersonaNatural.DIRECCION = "SIN DIRECCION";
                o_GenmPersonaNatural.FECHA_NACIMIENTO = "01/01/1900";
                o_GenmPersonaNatural.TELEFONO = "1234567";


            }
            else
            {
                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL();
                o_GenmPersonaNatural.XPERSONANATURAL = PersonaNatural;
                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GenmPersonaNatural);

                ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmPersonaNatural.XDEPARTAMENTO);
                ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmPersonaNatural.XPROVINCIA);

                o_GenmPersonaNatural.ListaDireccion = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(PersonaNatural);

                LlenarMaestras();
            }

            //LlenarMaestras();

            if (Request.IsAjaxRequest())
            {
                return PartialView("PersonaNatural", o_GenmPersonaNatural);
            }

            return View("PersonaNatural", o_GenmPersonaNatural);
        }

        private void LlenarMaestras()
        {
            /*listaMaestra.Add(UtilFactoria.EnumMaestras.Estado_Civil);
            listaMaestra.Add(UtilFactoria.EnumMaestras.Tipo_Documento_Identidad);
            listaMaestra.Add(UtilFactoria.EnumMaestras.Genero);
            oListaEnumMaestras = AgenteMaestras.Proxy.Listar_T_Mae_Maestras_Detalle_Por_Grupo(listaMaestra);*/
            //ViewBag.ListaEstadoCivil = oListaEnumMaestras[UtilFactoria.EnumMaestras.Estado_Civil].ToList();
            ViewBag.ListaTipoDocumento = new T_MAE_TIPO_DOCUMENTO_LN().prd_pagina_tipo_documento("", 1, 100);
            ViewBag.ListaTipoVia = new T_MAE_TIPO_VIA_LN().prd_pagina_tipo_via("", 1, 100);
            ViewBag.ListaTipoHabilitacionUrbana = new T_MAE_TIPO_HAB_URBANA_LN().prd_pagina_tipo_hab_urbana("", 1, 100);
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaNacionalidad = new T_MAE_NACIONALIDAD_LN().prd_select_Nacionalidad();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);

            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("", 1, 100);
            ViewBag.ListaTipoEstado = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);

            //ViewBag.ListaGenero = oListaEnumMaestras[UtilFactoria.EnumMaestras.Genero].ToList();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarProvincia(string XDEPARTAMENTO)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PROVINCIA> l_GENM_PROVINCIA = new List<T_GENM_PROVINCIA>();

            try
            {
                l_GENM_PROVINCIA = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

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
                rpta = flag,
                message = message,
                l_GENM_PROVINCIA = l_GENM_PROVINCIA
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarDistrito(string XPROVINCIA)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_DISTRITO> l_GENM_DISTRITO = new List<T_GENM_DISTRITO>();

            try
            {
                l_GENM_DISTRITO = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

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
                rpta = flag,
                message = message,
                l_GENM_DISTRITO = l_GENM_DISTRITO
            }, JsonRequestBehavior.AllowGet);
        }

        //VALIDA LOS DATOS DE LA PERSONA NATURAL
        public bool ValidarPersonaNatural(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            ModelState.Clear();
            //declaramos las variables
            string NOMBRE = oPersonaNatural.NOMBRE;
            string APELLIDO_PATERNO = oPersonaNatural.APELLIDO_PATERNO;
            string APELLIDO_MATERNO = oPersonaNatural.APELLIDO_MATERNO;

            string XTIPOGENERO = oPersonaNatural.XTIPOGENERO;
            string XTIPOESTADOCIVIL = oPersonaNatural.XTIPOESTADOCIVIL;
            string XID_TIPO_DOCUMENTO = oPersonaNatural.XID_TIPO_DOCUMENTO;
            string NUMERO_DOCUMENTO = oPersonaNatural.NUMERO_DOCUMENTO;

            string TELEFONO = oPersonaNatural.TELEFONO;
            string CORREO = oPersonaNatural.CORREO;
            string DIRECCION = oPersonaNatural.DIRECCION;

            string FECHA_NACIMIENTO = oPersonaNatural.FECHA_NACIMIENTO;

            //string XPAIS = oPersonaNatural.XPAIS;
            string XPAIS = oPersonaNatural.XPAIS == null ? " " : CShrapEncryption.DecryptString(oPersonaNatural.XPAIS, VariablesWeb.AuthKey);
            string XID_NACIONALIDAD = oPersonaNatural.XID_NACIONALIDAD;
            string XDEPARTAMENTO = oPersonaNatural.XDEPARTAMENTO;
            string XPROVINCIA = oPersonaNatural.XPROVINCIA;
            string XDISTRITO = oPersonaNatural.XDISTRITO;

            string CORREO_AVSEC = oPersonaNatural.CORREO_AVSEC;

            //evaluamos mensajes de salida segun condicion
            if (NOMBRE == null)
            {
                ModelState.AddModelError("NOMBRE", "Debe Ingresar el Nombre");
            }
            if (APELLIDO_PATERNO == null)
            {
                ModelState.AddModelError("APELLIDO_PATERNO", "Debe Ingresar el Apellido Paterno");
            }
            /*if (APELLIDO_MATERNO == null)
            {
                ModelState.AddModelError("APELLIDO_MATERNO", "Debe Ingresar el Apellido Materno");
            }*/
            if (XTIPOGENERO == null)
            {
                ModelState.AddModelError("XTIPOGENERO", "Debe Ingresar el Tipo de Genero");
            }
            if (XTIPOESTADOCIVIL == null)
            {
                ModelState.AddModelError("XTIPOESTADOCIVIL", "Debe seleccionar el estdo Civil");
            }
            if (XID_TIPO_DOCUMENTO == null)
            {
                ModelState.AddModelError("XID_TIPO_DOCUMENTO", "Debe seleccionar el Tipo de Documento");
            }

            if (NUMERO_DOCUMENTO == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO", "Debe Ingresar el Nro de Documento");
            }
            if (TELEFONO == null)
            {
                ModelState.AddModelError("TELEFONO", "Debe Ingresar un Nro de Telefono");
            }
            if (CORREO == null)
            {
                ModelState.AddModelError("CORREO", "Debe ingresar el E-mail");
            }
            if (DIRECCION == null)
            {
                ModelState.AddModelError("DIRECCION", "Debe ingresar la Direccion");
            }
            if (FECHA_NACIMIENTO == null)
            {
                ModelState.AddModelError("FECHA_NACIMIENTO", "Debe ingresar la F. de Nacimiento");
            }
            if (XPAIS.Equals(" "))
            {
                ModelState.AddModelError("XPAIS", "Debe seleccionar el Pais");
            }

            if (CORREO_AVSEC == null)
            {
                ModelState.AddModelError("CORREO_AVSEC", "Debe ingresar el E-mail AVSEC");
            }
            /*if (XPAIS.Equals("1")) //PERU
             {
                 if (XDEPARTAMENTO == null)
                 {
                     ModelState.AddModelError("XDEPARTAMENTO", "Debe seleccionar el Departamento");
                 }
                 if (XPROVINCIA == null)
                 {
                     ModelState.AddModelError("XPROVINCIA", "Debe seleccionar la Provincia");
                 }
                 if (XDISTRITO == null)
                 {
                     ModelState.AddModelError("XDISTRITO", "Debe seleccionar el Distrito");
                 }
             }*/
            if (XID_NACIONALIDAD == null)
            {
                ModelState.AddModelError("XID_NACIONALIDAD", "Debe seleccionar la Nacionalidad");
            }

            return ModelState.IsValid;
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePersonaNatural(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            oPersonaNatural.FEC_ACT = DateTime.Now;
            oPersonaNatural.FEC_REG = DateTime.Now;

            var valido = true;
            var valido3 = ValidarPersonaNatural(oPersonaNatural);
            var valido2 = TryUpdateModel<T_GENM_PERSONA_NATURAL>(oPersonaNatural);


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
                    oPersonaNatural.FEC_ACT = Variables.FechaHoy;
                    oPersonaNatural.ID_USUARIO_ACT = 0;
                    if (DataUtil.NullString(oPersonaNatural.XPERSONANATURAL).Trim().Equals(string.Empty))
                    {
                        oPersonaNatural.FEC_REG = Variables.FechaHoy;
                        oPersonaNatural.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_persona_avsec(oPersonaNatural);
                    }
                    else
                    {
                        oPersonaNatural.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPersonaNatural.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_actualiza_email_persona(oPersonaNatural);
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


        [UserSystemAttribute]
        public ActionResult DatosPersonaNatural(string xid_usuario = "")
        {

            int ID_USUARIO = Convert.ToInt32(CShrapEncryption.DecryptString(xid_usuario.ToString().Trim(), VariablesWeb.AuthKey));

            T_GENM_USUARIO o_GenmUsuario = new T_GENM_USUARIO_LN().prd_get_usuario(ID_USUARIO);

            T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

            o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL();
            o_GenmPersonaNatural.XPERSONANATURAL = CShrapEncryption.EncryptString(o_GenmUsuario.ID_PERSONA_NATURAL.ToString(), VariablesWeb.AuthKey);
            o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL_LN().prd_detalle_persona_natural(o_GenmPersonaNatural);

            ViewBag.ListaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GenmPersonaNatural.XDEPARTAMENTO);
            ViewBag.ListaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GenmPersonaNatural.XPROVINCIA);

            o_GenmPersonaNatural.ListaDireccion = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(o_GenmPersonaNatural.XPERSONANATURAL);

            LlenarMaestras();

            return View("DatosPersonaNatural", o_GenmPersonaNatural);
        }

        //VALIDA LOS DATOS DE LA PERSONA NATURAL
        public bool ValidaUpdateDatos(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            ModelState.Clear();
            //declaramos las variables

            string XTIPOESTADOCIVIL = oPersonaNatural.XTIPOESTADOCIVIL;
            string XID_TIPO_DOCUMENTO = oPersonaNatural.XID_TIPO_DOCUMENTO;
            string NUMERO_DOCUMENTO = oPersonaNatural.NUMERO_DOCUMENTO;

            string TELEFONO = oPersonaNatural.TELEFONO;
            string CORREO = oPersonaNatural.CORREO;
            string DIRECCION = oPersonaNatural.DIRECCION;

            string FECHA_NACIMIENTO = oPersonaNatural.FECHA_NACIMIENTO;

            //string XPAIS = oPersonaNatural.XPAIS;
            string XPAIS = oPersonaNatural.XPAIS == null ? " " : CShrapEncryption.DecryptString(oPersonaNatural.XPAIS, VariablesWeb.AuthKey);
            string XID_NACIONALIDAD = oPersonaNatural.XID_NACIONALIDAD;
            string XDEPARTAMENTO = oPersonaNatural.XDEPARTAMENTO;
            string XPROVINCIA = oPersonaNatural.XPROVINCIA;
            string XDISTRITO = oPersonaNatural.XDISTRITO;

            if (XTIPOESTADOCIVIL == null)
            {
                ModelState.AddModelError("XTIPOESTADOCIVIL", "Debe seleccionar el estdo Civil");
            }
            if (XID_TIPO_DOCUMENTO == null)
            {
                ModelState.AddModelError("XID_TIPO_DOCUMENTO", "Debe seleccionar el Tipo de Documento");
            }

            if (NUMERO_DOCUMENTO == null)
            {
                ModelState.AddModelError("NUMERO_DOCUMENTO", "Debe Ingresar el Nro de Documento");
            }
            if (TELEFONO == null)
            {
                ModelState.AddModelError("TELEFONO", "Debe Ingresar un Nro de Telefono");
            }
            if (CORREO == null)
            {
                ModelState.AddModelError("CORREO", "Debe ingresar el E-mail");
            }
            if (DIRECCION == null)
            {
                ModelState.AddModelError("DIRECCION", "Debe ingresar la Direccion");
            }
            if (FECHA_NACIMIENTO == null)
            {
                ModelState.AddModelError("FECHA_NACIMIENTO", "Debe ingresar la F. de Nacimiento");
            }
            if (XPAIS.Equals(" "))
            {
                ModelState.AddModelError("XPAIS", "Debe seleccionar el Pais");
            }
            if (XID_NACIONALIDAD == null)
            {
                ModelState.AddModelError("XID_NACIONALIDAD", "Debe seleccionar la Nacionalidad");
            }
            
            return ModelState.IsValid;
        }

        public bool ValidaUpdateEmail(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            ModelState.Clear();
            //declaramos las variables

            string CORREO = oPersonaNatural.CORREO;
            
            if (CORREO == null)
            {
                ModelState.AddModelError("CORREO", "Debe ingresar el E-mail");
            }
            
            return ModelState.IsValid;
        }

        //VALIDA LOS DATOS DE LA PERSONA NATURAL
        public bool ValidaUpdateDatosAvsec(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            ModelState.Clear();
            //declaramos las variables

            string CORREO_AVSEC = oPersonaNatural.CORREO_AVSEC;
                       
            
            if (CORREO_AVSEC == null)
            {
                ModelState.AddModelError("CORREO_AVSEC", "Debe ingresar el E-mail AVSEC");
            }
            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult UpdateDatosPN(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            oPersonaNatural.FEC_ACT = DateTime.Now;
            oPersonaNatural.FEC_REG = DateTime.Now;

            var valido = true;
            var valido3 = ValidaUpdateDatos(oPersonaNatural);
            var valido2 = TryUpdateModel<T_GENM_PERSONA_NATURAL>(oPersonaNatural);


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
                    oPersonaNatural.FEC_ACT = Variables.FechaHoy;
                    oPersonaNatural.ID_USUARIO_ACT = 0;

                    oPersonaNatural.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oPersonaNatural.FEC_ACT = Variables.FechaHoy;
                    oPersonaNatural.FLG_ESTADO = true;
                    result = new T_GENM_PERSONA_NATURAL_LN().prd_UpdateDatosPN(oPersonaNatural);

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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ActualizaEmail(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            oPersonaNatural.FEC_ACT = DateTime.Now;
            oPersonaNatural.FEC_REG = DateTime.Now;

            var valido = true;
            var valido3 = ValidaUpdateEmail(oPersonaNatural);
            var valido2 = TryUpdateModel<T_GENM_PERSONA_NATURAL>(oPersonaNatural);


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
                    
                    oPersonaNatural.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oPersonaNatural.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_PERSONA_NATURAL_LN().prd_actualiza_email_persona(oPersonaNatural);
                    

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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ActualizaEmailAvsec(T_GENM_PERSONA_NATURAL oPersonaNatural)
        {
            oPersonaNatural.FEC_ACT = DateTime.Now;
            oPersonaNatural.FEC_REG = DateTime.Now;

            var valido = true;
            var valido3 = ValidaUpdateDatosAvsec(oPersonaNatural);
            var valido2 = TryUpdateModel<T_GENM_PERSONA_NATURAL>(oPersonaNatural);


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

                    oPersonaNatural.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oPersonaNatural.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_PERSONA_NATURAL_LN().prd_actualiza_email_avsec(oPersonaNatural);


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

    }
}
