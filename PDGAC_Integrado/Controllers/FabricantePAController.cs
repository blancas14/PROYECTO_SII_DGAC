using Entidades;
using Entidades.Base;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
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
    public class FabricantePAController : baseController
    {
        //
        // GET: /FabricantePA/
                
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_FABRICANTE_PA o_T_GENM_FABRICANTE_PA = new T_GENM_FABRICANTE_PA();
            return View(o_T_GENM_FABRICANTE_PA);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarFabricantePA(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_FABRICANTE_PA> l_GENM_FABRICANTE_PA = new T_GENM_FABRICANTE_PA_LN().prd_pagina_fabricante_pa(objDescripcion, page, pageSize);

            pageSize = l_GENM_FABRICANTE_PA.Count == 0 ? 0 : l_GENM_FABRICANTE_PA[0].TotalVirtual;

            return Json(new { l_GENM_FABRICANTE_PA = l_GENM_FABRICANTE_PA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult FabricantePA(string Index = "")
        {
            T_GENM_FABRICANTE_PA o_TGENM_FABRICANTEPA = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_FABRICANTEPA = new T_GENM_FABRICANTE_PA();
                o_TGENM_FABRICANTEPA.XFABRICANTEPA = Index;
                o_TGENM_FABRICANTEPA.FLG_ESTADO = true;
            }
            else
            {
                o_TGENM_FABRICANTEPA = new T_GENM_FABRICANTE_PA();
                o_TGENM_FABRICANTEPA.XFABRICANTEPA = Index;
                o_TGENM_FABRICANTEPA = new T_GENM_FABRICANTE_PA_LN().prd_detalle_fabricante_pa(o_TGENM_FABRICANTEPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarFabricantePA", o_TGENM_FABRICANTEPA);
            }

            return View(o_TGENM_FABRICANTEPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveFabricantePA(T_GENM_FABRICANTE_PA oFABRICANTEPA)
        {
            oFABRICANTEPA.FEC_ACT = DateTime.Now;
            oFABRICANTEPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_FABRICANTE_PA>(oFABRICANTEPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (DataUtil.NullString(oFABRICANTEPA.XFABRICANTEPA).Trim().Equals(string.Empty))
                    {
                        oFABRICANTEPA.FEC_REG = Variables.FechaHoy;
                        oFABRICANTEPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_FABRICANTE_PA_LN().prd_inserta_fabricante_pa(oFABRICANTEPA);
                    }
                    else
                    {
                        oFABRICANTEPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oFABRICANTEPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_FABRICANTE_PA_LN().prd_actualiza_fabricante_pa(oFABRICANTEPA);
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
        [HttpGet]
        public JsonResult ListarFabricante(string Filtro)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_GENM_FABRICANTE_PA_LN().prd_BuscaFabricante(Filtro);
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

    }
}
