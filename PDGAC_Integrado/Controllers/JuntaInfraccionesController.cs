using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class JuntaInfraccionesController : Controller
    {
        //
        // GET: /JuntaInfracciones/

        public ActionResult Index(string filtro_Razon_Social = "", string filtro_Ruc = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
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

        [UserSystemAttribute]
        public ActionResult PersonaJuridica(string IDPERSONAJURIDICA = "", string tipo = "", string tipo_usuario = "")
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

    }
}
