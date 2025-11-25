using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.DirectoryServices;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class PersonaNaturalController : Controller
    {
        //
        // GET: /PersonaNatural/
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
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("",1,100);
           
            ViewBag.ListaTipoGenero = new T_MAE_TIPO_GENERO_LN().prd_pagina_tipo_genero("",1,100);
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

            string XTIPOGENERO =oPersonaNatural.XTIPOGENERO;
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
                ModelState.AddModelError("CORREO", "Debe ingresar el correo");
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
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_inserta_persona_natural(oPersonaNatural);
                    }
                    else
                    {
                        oPersonaNatural.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPersonaNatural.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_PERSONA_NATURAL_LN().prd_actualiza_persona_natural(oPersonaNatural);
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
         
            int ID_USUARIO=Convert.ToInt32(CShrapEncryption.DecryptString(xid_usuario.ToString().Trim(),VariablesWeb.AuthKey));

            T_GENM_USUARIO o_GenmUsuario = new T_GENM_USUARIO_LN().prd_get_usuario(ID_USUARIO);

            T_GENM_PERSONA_NATURAL o_GenmPersonaNatural = null;

                o_GenmPersonaNatural = new T_GENM_PERSONA_NATURAL();
                o_GenmPersonaNatural.XPERSONANATURAL = CShrapEncryption.EncryptString(o_GenmUsuario.ID_PERSONA_NATURAL.ToString(),VariablesWeb.AuthKey);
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
                ModelState.AddModelError("CORREO", "Debe ingresar el correo");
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
        public ActionResult GetColaboradorIntitucional(string LOGIN = "")
        {
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = null;
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                o_GENM_TRABAJADOR = new T_GENM_TRABAJADOR();
                o_GENM_TRABAJADOR.LOGIN = DataUtil.NullStringUpper(LOGIN);
                DirectoryEntry DomainUser = ValidDirectory.UserEntry(o_GENM_TRABAJADOR.LOGIN);

                if (DomainUser != null)
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                    o_GENM_TRABAJADOR.CORREO_TRABAJADOR = DomainUser.Properties.Contains("mail") == false ? String.Empty : DomainUser.Properties["mail"][0].ToString();
                    result.Add("flag", true);
                }
                else
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = "";
                    o_GENM_TRABAJADOR.CORREO_TRABAJADOR = "";
                    result.Add("flag", false);
                }


            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message.ToString());
            }

            return Json(new { o_GENM_TRABAJADOR = o_GENM_TRABAJADOR, result = result }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult Servicios(string NUMERO_DOCUMENTO, string TIPO_DOCUMENTO)
        {
            //T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = new T_GENM_PERSONAL_AERONAUTICO_LN().prd_detalle_persona_natural(NUMERO_DOCUMENTO);
            T_GENM_PERSONA_NATURAL o_GENM_PERSONA_NATURAL = null;

            bool valido = true;
            string error = "";
            string errores = "";
            bool flg_conexion = true;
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
                        var response = new mResponse();
                        o_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out response);
                        error = response.Mensaje;
                        break;
                    case (int)EnumTipoDocumentoIdentidad.CE:
                        o_GENM_PERSONA_NATURAL = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out error, out flg_conexion);
                        break;
                    case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                        error = "El servicio no esta disponible para el Tipo Documento: Pasaporte. Ingrese los datos manualmente";
                        flg_conexion = false;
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
                    if (tipo_documento == (int)EnumTipoDocumentoIdentidad.DNI)
                    {
                        List<T_MAE_TIPO_ESTADO_CIVIL> L_MAE_TIPO_ESTADO_CIVIL = new T_MAE_TIPO_ESTADO_CIVIL_LN().prd_pagina_tipo_estado_civil("", 1, 100);
                        if (L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).Count() > 0)
                            o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = L_MAE_TIPO_ESTADO_CIVIL.Where(p => p.DESCRIPCION.Trim().ToUpper() == o_GENM_PERSONA_NATURAL.ESTADO_CIVIL.Trim().ToUpper()).First().XTIPOESTADOCIVIL;
                        else
                            o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = "";
                    }
                    else
                    {
                        o_GENM_PERSONA_NATURAL.XTIPOESTADOCIVIL = "";
                    }
                    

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
                    flg_conexion = flg_conexion,
                    errores = ex.Message.ToString(),
                    url = Url.Action("Index")
                });
            }

            return Json(new
            {
                rpta = valido,
                errores = errores,
                data = o_GENM_PERSONA_NATURAL,
                flg_conexion = flg_conexion
            }, JsonRequestBehavior.AllowGet);
        }

        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();
            wsReniecConsultaDNI.Timeout = 20000;
            wsReniecConsultaDNI.Proxy = _webP;
            wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;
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
                    else if (response.ListaConsulta.coResultado == "1002")
                    {
                        error = "La contraseña para consultar el servicio del DNI está caducada. Por favor ingrese los datos manualmente.";
                        flg_conexion = false;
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
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }

        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;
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
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }


    }
}
