using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using PDGAC_Integrado.Security;
using LogicaNegocios;
using Entidades.Helpers;
using UtilFactoria;
using UtilesWeb;
using PDGAC_Integrado.pe.gob.sunat.wwss;
using System.Configuration;
using Entidades.Base;
using UtilesMVC;
using System.IO;

namespace PDGAC_Integrado.Controllers
{
    public class PersonaJuridicaCertController : Controller
    {
        //
        // GET: /PersonaJuridicaCert/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
            string Tipo = CShrapEncryption.EncryptString("PersonaJuridica", VariablesWeb.AuthKey);
            string Tipo_Usuario = CShrapEncryption.EncryptString("DGAC", VariablesWeb.AuthKey);
            ViewData["XTIPO_"] = Tipo;
            ViewData["XTIPO_USUARIO_"] = Tipo_Usuario;
            return View(o_TGENM_PERSONA_JURIDICA);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaPersonaJuridica(string objRazon, string objRuc, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PERSONA_JURIDICA> l_MAE_PERSONA_JURUDUCA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_persona_juridica(objRazon, objRuc, page, pageSize);
            pageSize = l_MAE_PERSONA_JURUDUCA.Count == 0 ? 0 : l_MAE_PERSONA_JURUDUCA[0].TotalVirtual;
            return Json(new { l_MAE_PERSONA_JURUDUCA = l_MAE_PERSONA_JURUDUCA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult PersonaJuridica(string IDPERSONAJURIDICA = "", string tipo = "", string tipo_usuario = "")
        {
            string xtipo = tipo;
            string xtipo_usuario = tipo_usuario;
            //string filtro_Nombre = ""; string filtro_Apellidos = ""; 
            int hdPag_otragrilla = 1; int hdRegxPag_otragrilla = 5;
            //string btnBuscar = "";

            if (IDPERSONAJURIDICA.Trim().Equals(string.Empty) && tipo.Trim().Equals(string.Empty) && tipo_usuario.Trim().Equals(string.Empty))
            {
                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo_usuario = "EXTERNO"; }
                else { tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey); }

                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo = ""; }
                else { tipo = CShrapEncryption.DecryptString(tipo, VariablesWeb.AuthKey); }
            }
            else if (!IDPERSONAJURIDICA.Trim().Equals(string.Empty) && !tipo.Trim().Equals(string.Empty) && !tipo_usuario.Trim().Equals(string.Empty))
            {
                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo_usuario = "EXTERNO"; }
                else { tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey); }

                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo = ""; }
                else { tipo = CShrapEncryption.DecryptString(tipo, VariablesWeb.AuthKey); }
            }
            else if (IDPERSONAJURIDICA.Trim().Equals(string.Empty) && !tipo.Trim().Equals(string.Empty) && !tipo_usuario.Trim().Equals(string.Empty))
            {
                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo_usuario = "EXTERNO"; }
                else { tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey); }

                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo = ""; }
                else { tipo = CShrapEncryption.DecryptString(tipo, VariablesWeb.AuthKey); }
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONAJURIDICA = null;

            if (tipo_usuario.Equals("DGAC"))
            {
                if (IDPERSONAJURIDICA.Trim().Equals(string.Empty))
                {
                    o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                    o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = IDPERSONAJURIDICA;
                    o_GENM_PERSONAJURIDICA.ListaContacto = new List<T_GENM_CONTACTO>();
                    o_GENM_PERSONAJURIDICA.ListaAutorizacion = new List<T_GENM_AUTORIZACION>();
                    o_GENM_PERSONAJURIDICA.ListaCertificacion = new List<T_GENM_CERTIFICACION>();
                    o_GENM_PERSONAJURIDICA.TIPO = tipo;
                    o_GENM_PERSONAJURIDICA.XTIPO_USUARIO = "DGAC";
                    o_GENM_PERSONAJURIDICA.FLG_NACIONALIDAD = true;
                    o_GENM_PERSONAJURIDICA.FLG_ESTADO = true;
                    o_GENM_PERSONAJURIDICA.FLG_RUC = true;

                    ViewBag.listaProvincia = new List<T_GENM_PROVINCIA>();
                    ViewBag.listaDistrito = new List<T_GENM_DISTRITO>();
                }
                else
                {
                    o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                    o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = IDPERSONAJURIDICA;
                    o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);

                    string tipo_empresa = (Convert.ToInt16(o_GENM_PERSONAJURIDICA.FLG_NACIONALIDAD)).ToString();
                    o_GENM_PERSONAJURIDICA.XTIPO_USUARIO = "DGAC";
                    tipo_usuario = o_GENM_PERSONAJURIDICA.XTIPO_USUARIO;
                    o_GENM_PERSONAJURIDICA.ListaContacto = new List<T_GENM_CONTACTO>();
                    //o_GENM_PERSONAJURIDICA.ListaContacto = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(IDPERSONAJURIDICA, tipo_usuario, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);

                    if (o_GENM_PERSONAJURIDICA.ListaContacto.Count > 0)
                    {
                        o_GENM_PERSONAJURIDICA.ListaContacto[0].CantRegxPag = hdRegxPag_otragrilla;
                        o_GENM_PERSONAJURIDICA.ListaContacto[0].Pagina = hdPag_otragrilla;
                    }

                    o_GENM_PERSONAJURIDICA.ListaAutorizacion = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(IDPERSONAJURIDICA, tipo_empresa, tipo_usuario);
                    o_GENM_PERSONAJURIDICA.ListaCertificacion = new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion(IDPERSONAJURIDICA, tipo_usuario);
                    o_GENM_PERSONAJURIDICA.TIPO = tipo;
                    ViewBag.listaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_PERSONAJURIDICA.XDEPARTAMENTO);
                    ViewBag.listaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_PERSONAJURIDICA.XPROVINCIA);
                }

                LlenarMaestrasUbigeo();
            }
            else if (tipo_usuario.Equals("EXTERNO"))
            {
                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;

                o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = IDPERSONAJURIDICA;
                o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);

                string tipo_empresa = (Convert.ToInt16(o_GENM_PERSONAJURIDICA.FLG_NACIONALIDAD)).ToString();
                o_GENM_PERSONAJURIDICA.XTIPO_USUARIO = "EXTERNO";
                tipo_usuario = o_GENM_PERSONAJURIDICA.XTIPO_USUARIO;
                o_GENM_PERSONAJURIDICA.ListaContacto = new List<T_GENM_CONTACTO>();
                //o_GENM_PERSONAJURIDICA.ListaContacto = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(IDPERSONAJURIDICA, tipo_usuario, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
                if (o_GENM_PERSONAJURIDICA.ListaContacto.Count > 0)
                {
                    o_GENM_PERSONAJURIDICA.ListaContacto[0].CantRegxPag = hdRegxPag_otragrilla;
                    o_GENM_PERSONAJURIDICA.ListaContacto[0].Pagina = hdPag_otragrilla;
                }
                o_GENM_PERSONAJURIDICA.ListaAutorizacion = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(IDPERSONAJURIDICA, tipo_empresa, tipo_usuario);
                o_GENM_PERSONAJURIDICA.ListaCertificacion = new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion(IDPERSONAJURIDICA, tipo_usuario);
                o_GENM_PERSONAJURIDICA.TIPO = tipo;

                ViewBag.listaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_PERSONAJURIDICA.XDEPARTAMENTO);
                ViewBag.listaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_PERSONAJURIDICA.XPROVINCIA);
            }

            LlenarMaestras();

            ViewData["XNACIONALIDAD_"] = CShrapEncryption.EncryptString(o_GENM_PERSONAJURIDICA.XFLG_NACIONALIDAD, VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString(o_GENM_PERSONAJURIDICA.XTIPO_USUARIO, VariablesWeb.AuthKey);

            if (Request.IsAjaxRequest())
            {
                return PartialView("PersonaJuridica", o_GENM_PERSONAJURIDICA);
            }

            return View(o_GENM_PERSONAJURIDICA);
        }

        public void LlenarMaestrasUbigeo()
        {
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_pagina_departamento("", 1, 100);
        }

        private void LlenarMaestras()
        {
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_difer_pais_pe();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult BuscarPersonaJuridica(string ruc)
        {
            bool rpta;
            string telefono3;
            ruc = ruc.Trim();
            try
            {
                #region wwss
                DatosRucWSFacadeRemoteService obj = new DatosRucWSFacadeRemoteService();
                obj.Timeout = 20000;
                string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
                string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();
                System.Net.WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
                obj.Proxy = _webP;
                obj.Proxy.Credentials = System.Net.CredentialCache.DefaultNetworkCredentials;

                BeanDdp beanDdp = new BeanDdp();
                beanDdp = obj.getDatosPrincipales(ruc);

                string beanDireccionLegal;
                beanDireccionLegal = obj.getDomicilioLegal(ruc);

                BeanDds beanDdSec = new BeanDds();
                beanDdSec = obj.getDatosSecundarios(ruc);

                BeanT1144 beanDdT1144 = new BeanT1144();
                beanDdT1144 = obj.getDatosT1144(ruc);

                obj.Dispose();

                #endregion

                if (beanDdp == null)
                {
                    Dictionary<string, object> lista = new Dictionary<string, object>();
                    lista.Add("*", "El servicio con SUNAT no está operativo en estos momentos. Vuelva a intentarlo más tarde o ingrese los datos manualmente bajo su propia responsabilidad.");
                    rpta = false;
                    return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    //object datos = null;
                    T_GENM_PERSONA_JURIDICA OGenm_PersonaJuridica = new T_GENM_PERSONA_JURIDICA();
                    List<T_GENM_PERSONA_JURIDICA> l_Persona_Juridica = new List<T_GENM_PERSONA_JURIDICA>();
                    if (beanDdp.ddp_numruc == null)
                    {
                        //throw new Exception("Nro. RUC No Exste. Verifique");
                        Dictionary<string, object> lista = new Dictionary<string, object>();
                        lista.Add("*", "Nro. de RUC no existe. Verifique");
                        rpta = false;
                        return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        OGenm_PersonaJuridica.RUC = DataUtil.NullString(beanDdp.ddp_numruc);
                        OGenm_PersonaJuridica.RAZON_SOCIAL = DataUtil.NullString(beanDdp.ddp_nombre).Trim();
                        OGenm_PersonaJuridica.NOMBRE_COMERCIAL = DataUtil.NullString(beanDdSec.dds_nomcom).Trim();
                        OGenm_PersonaJuridica.DIRECCION = beanDireccionLegal;
                        OGenm_PersonaJuridica.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.NullString(beanDdp.cod_dep).Trim(), VariablesWeb.AuthKey);
                        OGenm_PersonaJuridica.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.NullString(beanDdp.cod_prov).Trim(), VariablesWeb.AuthKey);
                        OGenm_PersonaJuridica.XDISTRITO = CShrapEncryption.EncryptString(DataUtil.NullString(beanDdp.cod_dist).Trim(), VariablesWeb.AuthKey);

                        //Campos Adicionales
                        OGenm_PersonaJuridica.DESC_DEPARTAMENTO = DataUtil.NullString(beanDdp.desc_dep).Trim();
                        OGenm_PersonaJuridica.DESC_PROVINCIA = DataUtil.NullString(beanDdp.desc_prov).Trim();
                        OGenm_PersonaJuridica.DESC_DISTRITO = DataUtil.NullString(beanDdp.desc_dist).Trim();
                        OGenm_PersonaJuridica.DESC_CONDICION = DataUtil.NullString(beanDdp.desc_flag22).Trim();
                        OGenm_PersonaJuridica.DESC_ESTADO = DataUtil.NullString(beanDdp.desc_estado).Trim();

                        OGenm_PersonaJuridica.TIPO_CONTRIBUYENTE = DataUtil.NullString(beanDdp.desc_tpoemp).Trim();
                        OGenm_PersonaJuridica.ACTIVIDAD_ECONIMICA = DataUtil.NullString(beanDdp.desc_ciiu).Trim();

                        //DATOS SECUNDARIOS
                        OGenm_PersonaJuridica.TELEFONO1 = DataUtil.NullString(beanDdSec.dds_telef1).Trim().Replace("-", "");
                        OGenm_PersonaJuridica.TELEFONO2 = DataUtil.NullString(beanDdSec.dds_telef2).Trim().Replace("-", "");

                        telefono3 = DataUtil.NullString(beanDdSec.dds_telef3).Trim().Replace("-", "");

                        if (OGenm_PersonaJuridica.TELEFONO2.Trim().Length < 1 && telefono3.Length > 1)
                        {
                            OGenm_PersonaJuridica.TELEFONO2 = telefono3;
                        }

                        OGenm_PersonaJuridica.EMAIL = DataUtil.NullString(beanDdT1144.cod_correo1).Trim();

                        l_Persona_Juridica.Add(OGenm_PersonaJuridica);
                        rpta = true;
                        return Json(new { l_Persona_Juridica = l_Persona_Juridica, rpta = rpta }, JsonRequestBehavior.AllowGet);
                    }
                }
            }
            catch (Exception ex)
            {
                Dictionary<string, object> lista = new Dictionary<string, object>();
                lista.Add("*", "El servicio de SUNAT no está operativo en estos moementos. Vuelva a intentarlo más tarde." + ex.Message.ToString());
                rpta = false;
                return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListaPersonaJuridica(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_CONTACTO_LN().prd_BuscaPersonaJuridicaCert(Filtro);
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
        [HttpGet]
        public JsonResult GetRUC(string XPERSONAJURIDICA)
        {
            string ruc = "";
            T_GENM_PERSONA_JURIDICA o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA();
            o_TGENM_PERSONA_JURIDICA.XPERSONAJURIDICA = XPERSONAJURIDICA;

            try
            {
                o_TGENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_TGENM_PERSONA_JURIDICA);
                ruc = DataUtil.NullString(o_TGENM_PERSONA_JURIDICA.RUC);
            }
            catch (Exception ex)
            {
                ruc = ex.Message;
            }
            return Json(new
            {
                dato = ruc
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        public ActionResult Contactos(string tipo = "", string tipo_usuario = "", string XPERSONAJURIDICA = "")
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
            o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = XPERSONAJURIDICA;
            o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);

            ViewBag.Ruc = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RUC);
            ViewBag.Razon_Social = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RAZON_SOCIAL);
            return View(o_GENM_PERSONAJURIDICA);
        }

        [UserSystemAttribute]
        [HttpPost]

        public JsonResult ListarContacto(string IDPERSONAJURIDICA, string filtro_Nombre, string filtro_Apellidos, int page = 0, int pageSize = 5)
        {
            List<T_GENM_CONTACTO> L_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(IDPERSONAJURIDICA, filtro_Nombre, filtro_Apellidos, page, pageSize);
            pageSize = L_GENM_CONTACTO.Count == 0 ? 0 : L_GENM_CONTACTO[0].TotalVirtual;
            return Json(new { L_GENM_CONTACTO = L_GENM_CONTACTO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult BuscarRepLegales(string ruc)
        {
            bool rpta;
            int pageSize;

            T_GENM_CONTACTO OGenm_Contacto_Sunat = null;
            List<T_GENM_CONTACTO> L_GENM_CONTACTO_SUNAT = new List<T_GENM_CONTACTO>();

            ruc = ruc.Trim();
            try
            {
                if (ruc.Trim().Length == 11)
                {
                    #region wwss
                    #endregion
                    DatosRucWSFacadeRemoteService obj = new DatosRucWSFacadeRemoteService();
                    obj.Timeout = 20000;
                    string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
                    string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();
                    System.Net.WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
                    obj.Proxy = _webP;
                    obj.Proxy.Credentials = System.Net.CredentialCache.DefaultNetworkCredentials;

                    BeanRso[] beanDdp;
                    beanDdp = obj.getRepLegales(ruc);

                    for (int f = 0; f < beanDdp.Count(); ++f)
                    {
                        if (beanDdp[f] != null)
                        {
                            if (DataUtil.NullString(beanDdp[f].cod_cargo).Trim() != "-")
                            {
                                OGenm_Contacto_Sunat = new T_GENM_CONTACTO();
                                //Id Tipo de documento
                                /*
                                 * 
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
                                //Identificador del tipo de documento
                                OGenm_Contacto_Sunat.XTIPO_DOCUMENTO = DataUtil.NullString(beanDdp[f].rso_docide).Trim();
                                //Numero de documento
                                OGenm_Contacto_Sunat.TIPO_DOCUMENTO = DataUtil.NullString(beanDdp[f].desc_docide).Trim();
                                //Numero de documento
                                OGenm_Contacto_Sunat.NUMERO_DOCUMENTO = DataUtil.NullString(beanDdp[f].rso_nrodoc).Trim();
                                //Nombre del contacto
                                OGenm_Contacto_Sunat.NOMBRES = DataUtil.NullString(beanDdp[f].rso_nombre).Trim();
                                //Fecha de Nacimiento
                                OGenm_Contacto_Sunat.STR_FEC_NAC = DataUtil.NullString(beanDdp[f].rso_fecnac).Trim();
                                //Fecha de Alta
                                OGenm_Contacto_Sunat.STR_FECDESDE = DataUtil.NullString(beanDdp[f].rso_vdesde).Trim();
                                //Id Cargo
                                OGenm_Contacto_Sunat.XCARGO = DataUtil.NullString(beanDdp[f].cod_cargo).Trim();
                                //Descripcion de cargo
                                OGenm_Contacto_Sunat.CARGO_DESCRIPCION = DataUtil.NullString(beanDdp[f].rso_cargoo).Trim();

                                L_GENM_CONTACTO_SUNAT.Add(OGenm_Contacto_Sunat);
                            }

                        }
                    }
                }

                L_GENM_CONTACTO_SUNAT = L_GENM_CONTACTO_SUNAT.OrderBy(P => P.NOMBRES).ToList();
                pageSize = L_GENM_CONTACTO_SUNAT.Count;
                return Json(new { L_GENM_CONTACTO_SUNAT = L_GENM_CONTACTO_SUNAT, pageSize = pageSize });
            }
            catch (Exception e)
            {
                Dictionary<string, object> lista = new Dictionary<string, object>();
                lista.Add("*", "El servicio de Sunat en estos momentos no esta activo ");
                rpta = false;
                return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
            }
        }

        [UserSystemAttribute]
        public ActionResult Autorizaciones(string tipo = "", string tipo_usuario = "", string XPERSONAJURIDICA = "")
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
            o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = XPERSONAJURIDICA;
            o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);

            ViewBag.Ruc = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RUC);
            ViewBag.Razon_Social = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RAZON_SOCIAL);
            ViewData["XNACIONALIDAD_"] = CShrapEncryption.EncryptString(o_GENM_PERSONAJURIDICA.XFLG_NACIONALIDAD, VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = tipo_usuario;

            return View(o_GENM_PERSONAJURIDICA);
        }

        [UserSystemAttribute]
        public ActionResult Certificaciones(string tipo = "", string tipo_usuario = "", string XPERSONAJURIDICA = "")
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
            o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = XPERSONAJURIDICA;
            o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);

            ViewBag.Ruc = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RUC);
            ViewBag.Razon_Social = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RAZON_SOCIAL);
            ViewData["XTIPO_USUARIO_"] = tipo_usuario;

            return View(o_GENM_PERSONAJURIDICA);
        }


        [UserSystemAttribute]
        public ActionResult ViewCertificaciones(string tipo_usuario = "", string Id_Persona_juridica = "", string Certificacion = "")
        {
            if (tipo_usuario.Trim().Equals(string.Empty))
                return RedirectToAction("Index", "Login");

            T_GENM_CERTIFICACION o_GenmCertificacion = null;
            string tipo = "CERTIFICACION";
            ViewBag.listaGiro = new T_GENM_GIRO_LN().prd_select_giro();
            ViewBag.listaEstado = new T_MAE_ESTADO_AUTO_CERT_LN().prd_select_estado_autorizacion(tipo);
            ViewData["XTIPO_USUARIO_"] = tipo_usuario;
            ViewData["XTIPO_"] = CShrapEncryption.EncryptString("Certificacion", VariablesWeb.AuthKey);
            tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey);
            string filtro_Nombre = ""; string filtro_Apellidos = ""; int hdPag_otragrilla = 1; int hdRegxPag_otragrilla = 5;

            if (Certificacion.Trim().Equals(string.Empty))
            {
                o_GenmCertificacion = new T_GENM_CERTIFICACION();
                o_GenmCertificacion.XCERTIFICACION = Certificacion;
                o_GenmCertificacion.XPERSONA_JURIDICA = Id_Persona_juridica;
                o_GenmCertificacion.XTIPO_USUARIO = tipo_usuario;
                ViewBag.listaRap = new List<T_GENM_RAP>();
                ViewBag.listaHabilitacion = new List<T_GENM_HABILITACION>();
                ViewBag.listaTipoCertificacion = new List<T_MAE_TIPO_AUTORIZACION>();
            }
            else
            {
                o_GenmCertificacion = new T_GENM_CERTIFICACION();
                o_GenmCertificacion.XCERTIFICACION = Certificacion;
                o_GenmCertificacion = new T_GENM_CERTIFICACION_LN().prd_detalle_certificacion(o_GenmCertificacion);
                ViewBag.listaRap = new T_GENM_RAP_LN().prd_select_rap(o_GenmCertificacion.XGIRO);
                ViewBag.listaHabilitacion = new T_GENM_HABILITACION_LN().prd_select_habilitacion(o_GenmCertificacion.XGIRO);
                o_GenmCertificacion.XTIPO_USUARIO = tipo_usuario;
                o_GenmCertificacion.ListaContactoCertificacion = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_pagina_Contacto(o_GenmCertificacion, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
                if (o_GenmCertificacion.ListaContactoCertificacion.Count > 0)
                {
                    o_GenmCertificacion.ListaContactoCertificacion[0].CantRegxPag = hdRegxPag_otragrilla;
                    o_GenmCertificacion.ListaContactoCertificacion[0].Pagina = hdPag_otragrilla;
                }
                // o_GenmContacto.ListaDireccion = new T_GENM_DIRECCION_LN().prd_pagina_Direccion(PersonaNatural);
            }
            return PartialView("_ViewCertificaciones", o_GenmCertificacion);
        }

        [UserSystemAttribute]
        public ActionResult ViewContactosCertificacion(string tipo_usuario = "", string Id_Persona_juridica = "", string Certificacion = "")
        {
            if (tipo_usuario.Trim().Equals(string.Empty))
                return RedirectToAction("Index", "Login");

            T_GENM_CONTACTO_CERTIFICACION o_T_GenmContactoCertificacion = new T_GENM_CONTACTO_CERTIFICACION();
            o_T_GenmContactoCertificacion.XCERTIFICACION = Certificacion;
            o_T_GenmContactoCertificacion.XPERSONA_JURIDICA = Id_Persona_juridica;
            //l_T_GenmContactoCertificacion = new T_GENM_CONTACTO_CERTIFICACION_LN().prd_pagina_Contacto(o_T_GenmCertificacion, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
            return PartialView("_ViewContactosCertificacion", o_T_GenmContactoCertificacion);
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCertificacion(string IDPERSONAJURIDICA, string tipo_usuario)
        {
            List<T_GENM_CERTIFICACION> L_GENM_CERTIFICACION = new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion_Det(IDPERSONAJURIDICA, tipo_usuario);
            return Json(new { L_GENM_CERTIFICACION = L_GENM_CERTIFICACION });
        }

        /*[UserSystemAttribute]
        public ActionResult DetalleEmpresa(string tipo = "", string tipo_usuario = "", string XPERSONAJURIDICA = "")
        {
            T_GENM_PERSONA_JURIDICA o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();

            o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = XPERSONAJURIDICA;

            o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);

            ViewBag.Ruc = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RUC);
            ViewBag.Razon_Social = DataUtil.NullString(o_GENM_PERSONAJURIDICA.RAZON_SOCIAL);

            return View(o_GENM_PERSONAJURIDICA);
        }*/

        [UserSystemAttribute]
        public ActionResult DetalleEmpresa(string tipo = "", string tipo_usuario = "", string IDPERSONAJURIDICA = "")
        {
            string xtipo = tipo;
            string xtipo_usuario = tipo_usuario;
            //string filtro_Nombre = ""; 
            //string filtro_Apellidos = ""; 
            int hdPag_otragrilla = 1;
            int hdRegxPag_otragrilla = 5;
            //string btnBuscar = "";

            if (IDPERSONAJURIDICA.Trim().Equals(string.Empty) && tipo.Trim().Equals(string.Empty) && tipo_usuario.Trim().Equals(string.Empty))
            {
                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo_usuario = "EXTERNO"; }
                else { tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey); }

                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo = ""; }
                else { tipo = CShrapEncryption.DecryptString(tipo, VariablesWeb.AuthKey); }
            }
            else if (!IDPERSONAJURIDICA.Trim().Equals(string.Empty) && !tipo.Trim().Equals(string.Empty) && !tipo_usuario.Trim().Equals(string.Empty))
            {
                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo_usuario = "EXTERNO"; }
                else { tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey); }

                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo = ""; }
                else { tipo = CShrapEncryption.DecryptString(tipo, VariablesWeb.AuthKey); }
            }
            else if (IDPERSONAJURIDICA.Trim().Equals(string.Empty) && !tipo.Trim().Equals(string.Empty) && !tipo_usuario.Trim().Equals(string.Empty))
            {
                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo_usuario = "EXTERNO"; }
                else { tipo_usuario = CShrapEncryption.DecryptString(tipo_usuario, VariablesWeb.AuthKey); }

                if (tipo_usuario.Trim().Equals(string.Empty)) { tipo = ""; }
                else { tipo = CShrapEncryption.DecryptString(tipo, VariablesWeb.AuthKey); }
            }
            else
            {
                return RedirectToAction("Index", "Login");
            }

            T_GENM_PERSONA_JURIDICA o_GENM_PERSONAJURIDICA = null;

            if (tipo_usuario.Equals("DGAC"))
            {
                if (IDPERSONAJURIDICA.Trim().Equals(string.Empty))
                {
                    o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                    o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = IDPERSONAJURIDICA;
                    o_GENM_PERSONAJURIDICA.ListaContacto = new List<T_GENM_CONTACTO>();
                    o_GENM_PERSONAJURIDICA.ListaAutorizacion = new List<T_GENM_AUTORIZACION>();
                    o_GENM_PERSONAJURIDICA.ListaCertificacion = new List<T_GENM_CERTIFICACION>();
                    o_GENM_PERSONAJURIDICA.TIPO = tipo;
                    o_GENM_PERSONAJURIDICA.XTIPO_USUARIO = "DGAC";
                    o_GENM_PERSONAJURIDICA.FLG_NACIONALIDAD = true;
                    o_GENM_PERSONAJURIDICA.FLG_ESTADO = true;
                    ViewBag.listaProvincia = new List<T_GENM_PROVINCIA>();
                    ViewBag.listaDistrito = new List<T_GENM_DISTRITO>();
                }
                else
                {
                    o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                    o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = IDPERSONAJURIDICA;
                    //o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);
                    o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridicaCert(o_GENM_PERSONAJURIDICA);

                    string tipo_empresa = (Convert.ToInt16(o_GENM_PERSONAJURIDICA.FLG_NACIONALIDAD)).ToString();
                    o_GENM_PERSONAJURIDICA.XTIPO_USUARIO = "DGAC";
                    tipo_usuario = o_GENM_PERSONAJURIDICA.XTIPO_USUARIO;
                    o_GENM_PERSONAJURIDICA.ListaContacto = new List<T_GENM_CONTACTO>();
                    //o_GENM_PERSONAJURIDICA.ListaContacto = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(IDPERSONAJURIDICA, tipo_usuario, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);

                    if (o_GENM_PERSONAJURIDICA.ListaContacto.Count > 0)
                    {
                        o_GENM_PERSONAJURIDICA.ListaContacto[0].CantRegxPag = hdRegxPag_otragrilla;
                        o_GENM_PERSONAJURIDICA.ListaContacto[0].Pagina = hdPag_otragrilla;
                    }

                    o_GENM_PERSONAJURIDICA.ListaAutorizacion = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(IDPERSONAJURIDICA, tipo_empresa, tipo_usuario);
                    o_GENM_PERSONAJURIDICA.ListaCertificacion = new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion(IDPERSONAJURIDICA, tipo_usuario);
                    o_GENM_PERSONAJURIDICA.TIPO = tipo;

                    ViewBag.listaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_PERSONAJURIDICA.XDEPARTAMENTO);
                    ViewBag.listaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_PERSONAJURIDICA.XPROVINCIA);
                    ViewBag.LblRuc = o_GENM_PERSONAJURIDICA.LBLRUC.ToString().Trim();
                }
            }
            else if (tipo_usuario.Equals("EXTERNO"))
            {
                T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
                IDPERSONAJURIDICA = oT_Genm_Usuario.XPERSONA_JURIDICA;

                o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA();
                o_GENM_PERSONAJURIDICA.XPERSONAJURIDICA = IDPERSONAJURIDICA;
                o_GENM_PERSONAJURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_detalle_persona_juridica(o_GENM_PERSONAJURIDICA);

                string tipo_empresa = (Convert.ToInt16(o_GENM_PERSONAJURIDICA.FLG_NACIONALIDAD)).ToString();
                o_GENM_PERSONAJURIDICA.XTIPO_USUARIO = "EXTERNO";
                tipo_usuario = o_GENM_PERSONAJURIDICA.XTIPO_USUARIO;
                o_GENM_PERSONAJURIDICA.ListaContacto = new List<T_GENM_CONTACTO>();
                //o_GENM_PERSONAJURIDICA.ListaContacto = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(IDPERSONAJURIDICA, tipo_usuario, filtro_Nombre, filtro_Apellidos, hdPag_otragrilla, hdRegxPag_otragrilla);
                if (o_GENM_PERSONAJURIDICA.ListaContacto.Count > 0)
                {
                    o_GENM_PERSONAJURIDICA.ListaContacto[0].CantRegxPag = hdRegxPag_otragrilla;
                    o_GENM_PERSONAJURIDICA.ListaContacto[0].Pagina = hdPag_otragrilla;
                }
                o_GENM_PERSONAJURIDICA.ListaAutorizacion = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(IDPERSONAJURIDICA, tipo_empresa, tipo_usuario);
                o_GENM_PERSONAJURIDICA.ListaCertificacion = new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion(IDPERSONAJURIDICA, tipo_usuario);
                o_GENM_PERSONAJURIDICA.TIPO = tipo;

                ViewBag.listaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_PERSONAJURIDICA.XDEPARTAMENTO);
                ViewBag.listaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_PERSONAJURIDICA.XPROVINCIA);
            }

            LlenarMaestras2();

            ViewData["XNACIONALIDAD_"] = CShrapEncryption.EncryptString(o_GENM_PERSONAJURIDICA.XFLG_NACIONALIDAD, VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString(o_GENM_PERSONAJURIDICA.XTIPO_USUARIO, VariablesWeb.AuthKey);

            return View(o_GENM_PERSONAJURIDICA);
        }

        private void LlenarMaestras2()
        {
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_difer_pais_pe();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
        }


        public JsonResult SaveHistoryInformation(T_GENM_PERSONA_JURIDICA oPERSONAJURIDICA)
        {
            var valido = ValidarPersonaJuridica(oPERSONAJURIDICA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oPERSONAJURIDICA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oPERSONAJURIDICA.FEC_ACT = Variables.FechaHoy;
                    result = new T_GENM_PERSONA_JURIDICA_LN().prd_inserta_historico_Per_Cert(oPERSONAJURIDICA);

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
                //errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePersonaJuridica(T_GENM_PERSONA_JURIDICA oPERSONAJURIDICA)
        {
            oPERSONAJURIDICA.FEC_ACT = DateTime.Now;
            oPERSONAJURIDICA.FEC_REG = DateTime.Now;

            var valido = ValidarPersonaJuridica(oPERSONAJURIDICA);
            //var valido = TryUpdateModel<T_GENM_PERSONA_JURIDICA>(oPERSONAJURIDICA);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oPERSONAJURIDICA.XPERSONAJURIDICA.Trim().Equals(string.Empty))
                    {
                        oPERSONAJURIDICA.FEC_REG = Variables.FechaHoy;
                        oPERSONAJURIDICA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_PERSONA_JURIDICA_LN().prd_inserta_persona_juridicaCert(oPERSONAJURIDICA);
                    }
                    else
                    {
                        oPERSONAJURIDICA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPERSONAJURIDICA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_PERSONA_JURIDICA_LN().prd_actualiza_persona_juridica(oPERSONAJURIDICA);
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

        public bool ValidarPersonaJuridica(T_GENM_PERSONA_JURIDICA oPERSONAJURIDICA)
        {
            ModelState.Clear();
            //declaramos las variables
            bool flg_ruc = oPERSONAJURIDICA.FLG_RUC;
            string ruc = oPERSONAJURIDICA.RUC;
            Boolean nacionalidad = oPERSONAJURIDICA.FLG_NACIONALIDAD;
            String pais_origen = Convert.ToString(oPERSONAJURIDICA.XPAIS_ORIGEN);
            string telefono1 = oPERSONAJURIDICA.TELEFONO1;
            string telefono2 = oPERSONAJURIDICA.TELEFONO2;
            string razon_social = oPERSONAJURIDICA.RAZON_SOCIAL;

            if (flg_ruc)
            {
                //evaluamos mensajes de salida segun condicion
                if (ruc == null)
                {
                    ModelState.AddModelError("RUC", "Debe Ingresar el RUC");
                }
            }

            if (razon_social == null)
            {
                ModelState.AddModelError("RAZON_SOCIAL", "Debe Ingresar la Razón Social");
            }
            if (pais_origen == null && !nacionalidad)
            {
                ModelState.AddModelError("XPAIS_ORIGEN", "Debe seleccionar el Pais origen");
            }
            if (telefono1 == null && telefono2 == null)
            {
                ModelState.AddModelError("TELEFONO1", "Debe Ingresar almenos el Teléfono 1");
            }
            return ModelState.IsValid;
        }


        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListaPersonaJuridicaFase(string Filtro, string obj_OrdenFase)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_CONTACTO_LN().prd_BuscaPersonaJuridicaFase(Filtro, obj_OrdenFase);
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
        public ActionResult _DownloadRD(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteRD = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_CERTIFICACION_RD(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteRD.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteRD.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadPO(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedientePO = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_PERMISOS_OPERACION(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedientePO.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedientePO.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadLC(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteLC = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_LISTA_CAPACIDADES(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteLC.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteLC.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadAF(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteAF = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_AUTORIZACION_FUNCIONAMIENTO(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteAF.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteAF.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadEI(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteEI = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_ESPECIFICACIONES_INSTRUCCION(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteEI.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteEI.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadEO(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteEI = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_ESPECIFICACIONES_OPERACION(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteEI.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteEI.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadEE(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteEI = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_ESPECIFICACIONES_ENTRENAMIENTO(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteEI.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteEI.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadAE(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteEI = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_APROBACION_ESPECIFICA(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteEI.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteEI.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult _DownloadRCC(string XID_CERTIFICACION)
        {
            try
            {
                T_GENM_RESOLUCION_CERTIF o_ExpedienteRCC = new T_GENM_RESOLUCION_CERTIF_LN().PRD_MESELECT_REPORTE_CIERRE_CERTIFICACION(XID_CERTIFICACION);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string Expediente = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRDCertificaciones"];

                string Ruta_Documento =
                      @"\\" + server
                    + @"\" + Expediente;

                Ruta_Documento = Ruta_Documento + @"\" + o_ExpedienteRCC.DESC_ADJUNTO;
                string contentType = MimeMapping.GetMimeMapping(o_ExpedienteRCC.DESC_ADJUNTO);

                byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);
                    return File(Ruta_Documento, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
        }
    }
}
