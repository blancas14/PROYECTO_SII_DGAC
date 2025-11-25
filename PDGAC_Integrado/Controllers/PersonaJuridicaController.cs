using ClosedXML.Excel;
using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.pe.gob.sunat.wwss;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;
//using PDGAC_Integrado.w

namespace PDGAC_Integrado.Controllers
{
    public class PersonaJuridicaController : baseController
    {

        [UserSystem]
        public ActionResult Index(string filtro_Razon_Social = "", string filtro_Ruc = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 10, string btnBuscar = "")
        {
            List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_persona_juridica(filtro_Razon_Social, filtro_Ruc, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_T_GENM_PERSONA_JURIDICA.Count == 0)
            {
                l_T_GENM_PERSONA_JURIDICA = new T_GENM_PERSONA_JURIDICA_LN().prd_pagina_persona_juridica(filtro_Razon_Social, filtro_Ruc, 1, hdRegxPag_otragrilla);
            }

            if (l_T_GENM_PERSONA_JURIDICA.Count > 0)
            {
                l_T_GENM_PERSONA_JURIDICA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_T_GENM_PERSONA_JURIDICA[0].Pagina = hdPag_otragrilla;
            }
            
            ViewData["XTIPO_"] = CShrapEncryption.EncryptString("PersonaJuridica", VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString("DGAC", VariablesWeb.AuthKey);


            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaPersonaJuridica", l_T_GENM_PERSONA_JURIDICA);
            }
            else
            {
                return View(l_T_GENM_PERSONA_JURIDICA);
            }
        }

        [UserSystem]
        public ActionResult PersonaJuridica(string IDPERSONAJURIDICA = "", string tipo = "", string tipo_usuario = "")
        {
            string xtipo = tipo;
            string xtipo_usuario = tipo_usuario;
            string filtro_Nombre = ""; string filtro_Apellidos = ""; int hdPag_otragrilla = 1; int hdRegxPag_otragrilla = 5; string btnBuscar = "";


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
            else {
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
                                        
                    o_GENM_PERSONAJURIDICA.ListaAutorizacion = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(IDPERSONAJURIDICA, tipo_empresa, tipo_usuario );
                    o_GENM_PERSONAJURIDICA.ListaCertificacion = new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion(IDPERSONAJURIDICA, tipo_usuario);
                    o_GENM_PERSONAJURIDICA.TIPO = tipo;
                    
                    ViewBag.listaProvincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(o_GENM_PERSONAJURIDICA.XDEPARTAMENTO);
                    ViewBag.listaDistrito = new T_GENM_DISTRITO_LN().prd_select_distrito(o_GENM_PERSONAJURIDICA.XPROVINCIA);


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


            LlenarMaestras();

            ViewData["XNACIONALIDAD_"] = CShrapEncryption.EncryptString(o_GENM_PERSONAJURIDICA.XFLG_NACIONALIDAD, VariablesWeb.AuthKey);
            ViewData["XTIPO_USUARIO_"] = CShrapEncryption.EncryptString(o_GENM_PERSONAJURIDICA.XTIPO_USUARIO, VariablesWeb.AuthKey);

            if (Request.IsAjaxRequest())
            {
                return PartialView("PersonaJuridica", o_GENM_PERSONAJURIDICA);
            }

            return View(o_GENM_PERSONAJURIDICA);
            
        }
        
        private void LlenarMaestras()
        {
            
            ViewBag.ListaPais = new T_GENM_PAIS_LN().prd_select_pais();
            ViewBag.ListaPaisOrigen = new T_GENM_PAIS_LN().prd_select_difer_pais_pe();
            ViewBag.ListaDepartamento = new T_GENM_DEPARTAMENTO_LN().prd_select_departamento();
            
        }

        [UserSystem]
        [HttpPost]
        //public JsonResult ListarContacto(string IDPERSONAJURIDICA, string tipo_usuario, string filtro_Nombre, string filtro_Apellidos, int page = 0, int pageSize = 5)
        public JsonResult ListarContacto(string IDPERSONAJURIDICA,  string filtro_Nombre, string filtro_Apellidos, int page = 0, int pageSize = 5)
        {
            List<T_GENM_CONTACTO> L_GENM_CONTACTO =  new T_GENM_CONTACTO_LN().prd_pagina_Contacto(IDPERSONAJURIDICA, filtro_Nombre, filtro_Apellidos, page, pageSize);

            pageSize = L_GENM_CONTACTO.Count == 0 ? 0 : L_GENM_CONTACTO[0].TotalVirtual;

            return Json(new { L_GENM_CONTACTO = L_GENM_CONTACTO, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarAutorizacion(string IDPERSONAJURIDICA, string tipo_empresa, string tipo_usuario)
        {
            List<T_GENM_AUTORIZACION> L_GENM_AUTORIZACION = new T_GENM_AUTORIZACION_LN().prd_pagina_autorizacion(IDPERSONAJURIDICA, tipo_empresa, tipo_usuario);
            var pageSize = L_GENM_AUTORIZACION.Count();

            return Json(new { L_GENM_AUTORIZACION = L_GENM_AUTORIZACION, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarCertificacion(string IDPERSONAJURIDICA, string tipo_usuario)
        {
            List<T_GENM_CERTIFICACION> L_GENM_CERTIFICACION= new T_GENM_CERTIFICACION_LN().prd_pagina_certificacion(IDPERSONAJURIDICA, tipo_usuario);
            return Json(new { L_GENM_CERTIFICACION = L_GENM_CERTIFICACION });
        }



        public bool ValidarPersonaJuridica(T_GENM_PERSONA_JURIDICA oPERSONAJURIDICA)
        {
            ModelState.Clear();
            //declaramos las variables
            string ruc = oPERSONAJURIDICA.RUC;
            Boolean nacionalidad = oPERSONAJURIDICA.FLG_NACIONALIDAD;
            String pais_origen = Convert.ToString(oPERSONAJURIDICA.XPAIS_ORIGEN);
            string telefono = oPERSONAJURIDICA.TELEFONO1;
            string razon_social = oPERSONAJURIDICA.RAZON_SOCIAL;

            //evaluamos mensajes de salida segun condicion
            if(ruc==null)
            {
                ModelState.AddModelError("RUC","Debe Ingresar el RUC");
            }
            if(razon_social==null)
            {
                ModelState.AddModelError("RAZON_SOCIAL", "Debe Ingresar la Razón Social");
            }
            if (pais_origen == null && !nacionalidad)
            {
                ModelState.AddModelError("XPAIS_ORIGEN", "Debe seleccionar el Pais origen");
            }
            if (telefono==null)
            {
                ModelState.AddModelError("TELEFONO1", "Debe Ingresar el Teléfono 1");
            }

            return ModelState.IsValid;
        }

        [UserSystem]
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
                        result = new T_GENM_PERSONA_JURIDICA_LN().prd_inserta_persona_juridica(oPERSONAJURIDICA);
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


        [UserSystem]
        [HttpGet]
        public JsonResult ListaPersonaJuridica(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_CONTACTO_LN().prd_BuscaPersonaJuridica(Filtro);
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

        [UserSystem]
        [HttpPost]
        public JsonResult BuscarPersonaJuridica(string ruc)
        {


            bool rpta;
            ruc = ruc.Trim();
            
            try{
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

                    BeanDds beanDdSec = new BeanDds();
                    beanDdSec = obj.getDatosSecundarios(ruc);

                    if(beanDdp ==null) {
                        Dictionary<string, object> lista = new Dictionary<string, object>();
                        lista.Add("*", "El servicio de Sunat en estos momentos no esta activo");
                        rpta = false;
                        return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
                    }
                    obj.Dispose();
                    #endregion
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
                            //TipoEmp = beanDdp.desc_tpoemp,
                            OGenm_PersonaJuridica.RAZON_SOCIAL = DataUtil.NullString(beanDdp.ddp_nombre).Trim();
                            OGenm_PersonaJuridica.NOMBRE_COMERCIAL = DataUtil.NullString(beanDdSec.dds_nomcom).Trim();
                            OGenm_PersonaJuridica.DIRECCION = String.Format("{3} {4} {5} - {2} - {1} - {0}", DataUtil.NullString(beanDdp.desc_dep).Trim(), DataUtil.NullString(beanDdp.desc_prov).Trim(), DataUtil.NullString(beanDdp.desc_dist).Trim(),
                                                                DataUtil.NullString(beanDdp.desc_tipvia).Trim(), DataUtil.NullString(beanDdp.ddp_nomvia).Trim(), DataUtil.NullString(beanDdp.ddp_numer1).Trim()).Trim();
                            OGenm_PersonaJuridica.XDEPARTAMENTO = CShrapEncryption.EncryptString(DataUtil.NullString(beanDdp.cod_dep).Trim(), VariablesWeb.AuthKey);
                            OGenm_PersonaJuridica.XPROVINCIA = CShrapEncryption.EncryptString(DataUtil.NullString(beanDdp.cod_prov).Trim(), VariablesWeb.AuthKey);
                            OGenm_PersonaJuridica.XDISTRITO = CShrapEncryption.EncryptString(DataUtil.NullString(beanDdp.cod_dist).Trim(), VariablesWeb.AuthKey);
                            
                            //Campos Adicionales

                            OGenm_PersonaJuridica.DESC_DEPARTAMENTO = DataUtil.NullString(beanDdp.desc_dep).Trim();
                            OGenm_PersonaJuridica.DESC_PROVINCIA = DataUtil.NullString(beanDdp.desc_prov).Trim();
                            OGenm_PersonaJuridica.DESC_DISTRITO = DataUtil.NullString(beanDdp.desc_dist).Trim();
                            OGenm_PersonaJuridica.DESC_CONDICION = DataUtil.NullString(beanDdp.desc_flag22).Trim();

                        
                        
                        /*FechaAlta = beanDdp.ddp_fecalt,
                            EstadoEmp = beanDdp.esActivo ? "activo".ToUpper() : "-",
                            CondicionEmp = beanDdp.esHabido ? "habido".ToUpper() : "-",
                            
                            Ubigeo = beanDdp.ddp_ubigeo,
                            ActividadEconomica = beanDdp.desc_ciiu,
                            Personeria = beanDdp.desc_identi,
                            Direccion = String.Format("{3} {4} {0} - {1} - {2}", beanDdp.desc_dep.Trim(), beanDdp.desc_prov.Trim(), beanDdp.desc_dist.Trim(), beanDdp.desc_tipvia.Trim(), beanDdp.ddp_nomvia.Trim())
                        */
                    }


                    
                    l_Persona_Juridica.Add(OGenm_PersonaJuridica);
                    rpta = true;
                    return Json(new { l_Persona_Juridica = l_Persona_Juridica, rpta = rpta}, JsonRequestBehavior.AllowGet);

            }
            catch (Exception e)
            {
                Dictionary<string, object> lista = new Dictionary<string, object>();
                lista.Add("*", "El servicio de Sunat en estos momentos no esta activo " );
                rpta = false;
                return Json(new { lista = lista, rpta = rpta }, JsonRequestBehavior.AllowGet);
            }



                

        }

        [UserSystem]
        [HttpPost]
        public JsonResult CargarProvincia(string departamento)
        {
            List<T_GENM_PROVINCIA> l_Provincia = new T_GENM_PROVINCIA_LN().prd_select_provicnia(departamento);
            return Json(new { l_Provincia = l_Provincia }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult CargarDistrito(string provincia)
        {
            List<T_GENM_DISTRITO> l_Distrito = new T_GENM_DISTRITO_LN().prd_select_distrito(provincia);
            return Json(new { l_Distrito = l_Distrito }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult SeleccionarPeru()
        {
            int Id_Peru = (int)UtilFactoria.EnumPaises.Peru;
            string pais = CShrapEncryption.EncryptString(Id_Peru.ToString(), VariablesWeb.AuthKey);
            string pais_origen = CShrapEncryption.EncryptString(Id_Peru.ToString(), VariablesWeb.AuthKey);

            return Json(new { pais = pais,pais_origen=pais_origen }, JsonRequestBehavior.AllowGet);
        }

        /*EXTRANET*/

        [UserSystem]
        [HttpPost]
        
        public JsonResult ListarContactoE( string filtro_Nombre, string filtro_Apellidos, int page = 0, int pageSize = 5)
        {
            List<T_GENM_CONTACTO> L_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_pagina_Contacto(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA.ToString(), filtro_Nombre, filtro_Apellidos, page, pageSize);

            pageSize = L_GENM_CONTACTO.Count == 0 ? 0 : L_GENM_CONTACTO[0].TotalVirtual;

            return Json(new { L_GENM_CONTACTO = L_GENM_CONTACTO, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        public ActionResult InformePersonasJuridicas()
        {
            string fileName = "INFORME_PERSONAS_JURIDICAS_" + DateTime.Now.ToString("yyyyMMddTHHmmss") + ".xlsx";

            using (var workbook = new XLWorkbook())
            {
                List<T_GENM_PERSONA_JURIDICA> ListInformePersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_informe_persona_juridica();

                ListtoDataTableConverter converter = new ListtoDataTableConverter();

                DataTable dtSinRuc = converter.ToDataTable(ListInformePersonaJuridica.Where(x => x.XTIPO_REPORTE == "1").ToList());
                DataTable dtRucDuplicados = converter.ToDataTable(ListInformePersonaJuridica.Where(x => x.XTIPO_REPORTE == "2").ToList());
                DataTable dtSinRazonSocial = converter.ToDataTable(ListInformePersonaJuridica.Where(x => x.XTIPO_REPORTE == "3").ToList());
                DataTable dtSinNombreComercial = converter.ToDataTable(ListInformePersonaJuridica.Where(x => x.XTIPO_REPORTE == "4").ToList());
                DataTable dtBajaDeOficio = converter.ToDataTable(ListInformePersonaJuridica.Where(x => x.XTIPO_REPORTE == "5").ToList());

                workbook.Worksheets.Add(dtSinRuc, "SIN_RUC");
                workbook.Worksheets.Add(dtRucDuplicados, "RUC_DUPLICADOS");
                workbook.Worksheets.Add(dtSinRazonSocial, "SIN_RAZON_SOCIAL");
                workbook.Worksheets.Add(dtSinNombreComercial, "SIN_NOMBRE_COMERCIAL");
                workbook.Worksheets.Add(dtBajaDeOficio, "BAJA_DE_OFICIO");

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Flush();
                    Response.SetCookie(new HttpCookie("fileDownload", "true") { Path = "/" });
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
                }
            }
        }
    }
}
