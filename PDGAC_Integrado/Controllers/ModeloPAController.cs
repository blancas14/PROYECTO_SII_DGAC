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
    public class ModeloPAController : baseController
    {
        //
        // GET: /ModeloPA/
        
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_MODELO_PA o_T_GENM_MODELO_PA = new T_GENM_MODELO_PA();
            return View(o_T_GENM_MODELO_PA);
            
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarModeloPA(string objDescripcion, string objTipoModelo, string objFabricante, int page = 0, int pageSize = 10)
        {
            List<T_GENM_MODELO_PA> l_GENM_MODELO_PA = new T_GENM_MODELO_PA_LN().prd_pagina_new_modelo_pa(objDescripcion, objTipoModelo, objFabricante, page, pageSize);

            pageSize = l_GENM_MODELO_PA.Count == 0 ? 0 : l_GENM_MODELO_PA[0].TotalVirtual;

            return Json(new { l_GENM_MODELO_PA = l_GENM_MODELO_PA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ModeloPA(string Index = "")
        {
            T_GENM_MODELO_PA o_TGENM_MODELOPA = null;

            //List<T_GENM_DIRECCION_MTC> direccionmtc = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc();
            //ViewBag.Listadireccionmtc = direccionmtc; 

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                o_TGENM_MODELOPA.XMODELOPA = Index;
            }
            else
            {
                o_TGENM_MODELOPA = new T_GENM_MODELO_PA();
                o_TGENM_MODELOPA.XMODELOPA = Index;
                o_TGENM_MODELOPA = new T_GENM_MODELO_PA_LN().prd_detalle_modelo_pa(o_TGENM_MODELOPA);
            }

            return PartialView("_EditarModeloPA", o_TGENM_MODELOPA);
        }



        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveModeloPA(T_GENM_MODELO_PA oMODELOPA)
        {
            oMODELOPA.FEC_ACT = DateTime.Now;
            oMODELOPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_MODELO_PA>(oMODELOPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (DataUtil.NullString(oMODELOPA.XMODELOPA).Trim().Equals(string.Empty))
                    {
                        oMODELOPA.FEC_REG = Variables.FechaHoy;
                        oMODELOPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GENM_MODELO_PA_LN().prd_inserta_modelo_pa(oMODELOPA);
                    }
                    else
                    {
                        oMODELOPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oMODELOPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_MODELO_PA_LN().prd_actualiza_modelo_pa(oMODELOPA);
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

        public JsonResult cargaTipoModelo()
        {
            List<T_MAE_TIPO_MODELO_PA> l_TipoModelo = new T_MAE_TIPO_MODELO_PA_LN().prd_select_tipo_modelo_pa();

            return Json(new { l_TipoModelo = l_TipoModelo }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult cargaFabricante()
        {
            List<T_GENM_FABRICANTE_PA> l_Fabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();

            return Json(new { l_Fabricante = l_Fabricante }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarModeloPAA(string Filtro, string _t_modelo, string _fabricante)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_MAE_TIPO_MODELO_PA_LN().prd_BuscaTipomodelo(Filtro, _t_modelo, _fabricante);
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
