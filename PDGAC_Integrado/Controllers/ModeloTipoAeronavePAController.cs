using Entidades;
using Entidades.Base;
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
    public class ModeloTipoAeronavePAController : baseController
    {
        //
        // GET: /ModeloTipoAeronavePA/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_MODELO_TIPO_AERONAVE_PA o_MAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA();

            return View(o_MAE_MODELO_TIPO_AERONAVE_PA);

        }

       

        [UserSystemAttribute]
        public ActionResult ModeloTipoAeronavePA(string IDMODELOTIPOAERONAVEPA = "")
        {
            T_MAE_MODELO_TIPO_AERONAVE_PA o_TMAE_MODELOTIPOAERONAVEPA = null;

            //List<T_GENM_DIRECCION_MTC> direccionmtc = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc();
            //ViewBag.Listadireccionmtc = direccionmtc; 
            //ComboTipoAeronavePA();

            if (IDMODELOTIPOAERONAVEPA.Trim().Equals(string.Empty))
            {
                o_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = IDMODELOTIPOAERONAVEPA;
            }
            else
            {
                o_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                o_TMAE_MODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = IDMODELOTIPOAERONAVEPA;
                o_TMAE_MODELOTIPOAERONAVEPA = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_detalle_mod_tip_aer_pa(o_TMAE_MODELOTIPOAERONAVEPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarModeloTipoAeronavePA", o_TMAE_MODELOTIPOAERONAVEPA);
            }

            return View(o_TMAE_MODELOTIPOAERONAVEPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveModeloTipoAeronavePA(T_MAE_MODELO_TIPO_AERONAVE_PA oMODELOTIPOAERONAVEPA)
        {
            oMODELOTIPOAERONAVEPA.FEC_ACT = DateTime.Now;
            oMODELOTIPOAERONAVEPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_MODELO_TIPO_AERONAVE_PA>(oMODELOTIPOAERONAVEPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oMODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA.Trim().Equals(string.Empty))
                    {
                        oMODELOTIPOAERONAVEPA.FEC_REG = Variables.FechaHoy;
                        oMODELOTIPOAERONAVEPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_inserta_mod_tip_aer_pa(oMODELOTIPOAERONAVEPA);
                    }
                    else
                    {
                        oMODELOTIPOAERONAVEPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oMODELOTIPOAERONAVEPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_actualiza_mod_tip_aer_pa(oMODELOTIPOAERONAVEPA);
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


        public JsonResult cargaTipoAeronave()
        {
            List<T_MAE_TIPO_AERONAVE_PA> l_TipoAeronave = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();

            return Json(new { l_TipoAeronave = l_TipoAeronave }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarModeloTipoAeronavePA(string objDescripcion, string objTipoAeronave, string objFabricante, int page = 0, int pageSize = 10)
        {
            List<T_MAE_MODELO_TIPO_AERONAVE_PA> l_MAE_MODELO_TIPO_AERONAVE_PA = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_Pag_ModeloTipoAeronavePA(objDescripcion, objTipoAeronave, objFabricante, page, pageSize);

            pageSize = l_MAE_MODELO_TIPO_AERONAVE_PA.Count == 0 ? 0 : l_MAE_MODELO_TIPO_AERONAVE_PA[0].TotalVirtual;

            return Json(new { l_MAE_MODELO_TIPO_AERONAVE_PA = l_MAE_MODELO_TIPO_AERONAVE_PA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarModeloTipoAeronavePAA(string Filtro, string _t_aeronave, string _fabricante)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_BuscaTipomodeloAeronavePA(Filtro, _t_aeronave, _fabricante);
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
