using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class PersonalSeguridadController : baseController
    {
        //
        // GET: /PersonalSeguridad/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_PERSONA_NATURAL o_Persona = new T_GENM_PERSONA_NATURAL();

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            if (flg_usuario)
            {
                ViewBag.PersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_listar_empresa_avs();
            }
            else
            {
                ViewBag.PersonaJuridica = new T_GENM_PERSONA_JURIDICA_LN().prd_listar_empresa_avs().Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
                o_Persona.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_Persona.RAZON_SOCIAL = DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.RAZON_SOCIAL);
            }

            o_Persona.FLG_EMPRESA = flg_usuario;

            return View(o_Persona);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaPersonal(int Id_Persona_Juridica = 0, string In_Nombre = "", int page = 0, int pageSize = 10)
        {

            bool flg_usuario = VariablesWeb.oT_Genm_Usuario.FLAG_USUARIO_INTERNO;

            List<T_GENM_PERSONA_NATURAL> l_Lista_Persona = new List<T_GENM_PERSONA_NATURAL>();

            l_Lista_Persona = new T_GENM_PERSONA_NATURAL_LN().prd_pagina_persona_avs(Id_Persona_Juridica, In_Nombre, page, pageSize);

            if (!flg_usuario)
            {
                l_Lista_Persona = l_Lista_Persona.Where(p => p.ID_PERSONA_JURIDICA == DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey))).ToList();
            }

            pageSize = l_Lista_Persona.Count == 0 ? 0 : l_Lista_Persona[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Persona, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult PersonalSeg(string Index = "")
        {
            
            return View("PersonalSeg", null);
        }

    }
}
