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
    public class GestionModeloPAController : baseController
    {
        //
        // GET: /GestionModeloPA/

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
            List<T_GENM_MODELO_PA> l_GENM_MODELO_PA = new T_GENM_MODELO_PA_LN().prd_pag_modelo_pa(objDescripcion, objTipoModelo, objFabricante, page, pageSize);

            pageSize = l_GENM_MODELO_PA.Count == 0 ? 0 : l_GENM_MODELO_PA[0].TotalVirtual;

            return Json(new { l_GENM_MODELO_PA = l_GENM_MODELO_PA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult ModeloPA(string Index = "", int Id_Modelo = 0)
        {
            T_GENM_MODELO_PA o_TGENM_MODELOPA = new T_GENM_MODELO_PA();

            o_TGENM_MODELOPA.l_Tipo_Modelo = new T_MAE_TIPO_MODELO_PA_LN().prd_select_tipo_modelo_pa();
            o_TGENM_MODELOPA.l_Fabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
            o_TGENM_MODELOPA.l_Tipo_Aeronave = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {                
                o_TGENM_MODELOPA.XMODELOPA = Index;
                o_TGENM_MODELOPA.FLG_ESTADO = true;
            }
            else
            {                
                o_TGENM_MODELOPA.XMODELOPA = Index;
                if (Id_Modelo ==(int)EnumMaestras.Id_Tipo_Modelo_Aeronave)
                {
                    T_MAE_MODELO_TIPO_AERONAVE_PA o_Modelo = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                    o_Modelo.XMODELOTIPOAERONAVEPA = Index;
                    o_Modelo = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_det_mod_tip_aer_pa(o_Modelo);

                    o_TGENM_MODELOPA.XMODELOPA = o_Modelo.XMODELOTIPOAERONAVEPA;
                    o_TGENM_MODELOPA.DESCRIPCION = o_Modelo.DESCRIPCION;
                    o_TGENM_MODELOPA.ID_TIPO_MODELO_PA = o_Modelo.ID_TIPO_MODELO_PA;
                    o_TGENM_MODELOPA.XID_FABRICANTE_PA = o_Modelo.XFABRICANTEPA;
                    o_TGENM_MODELOPA.XID_TIPO_AERONAVE = o_Modelo.XTIPOAERONAVEPA;
                    o_TGENM_MODELOPA.FLG_ESTADO = o_Modelo.FLG_ESTADO;
                }
                else
                {
                    o_TGENM_MODELOPA = new T_GENM_MODELO_PA_LN().prd_detalle_modelo_pa(o_TGENM_MODELOPA);
                    o_TGENM_MODELOPA.l_Tipo_Modelo = new T_MAE_TIPO_MODELO_PA_LN().prd_select_tipo_modelo_pa();
                    o_TGENM_MODELOPA.l_Fabricante = new T_GENM_FABRICANTE_PA_LN().prd_select_fabricante_pa();
                    o_TGENM_MODELOPA.l_Tipo_Aeronave = new T_MAE_TIPO_AERONAVE_PA_LN().prd_select_tip_aer_pa();
                }
                
            }

            return PartialView("_EditarModeloPA", o_TGENM_MODELOPA);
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
        public JsonResult SaveModeloPA(T_GENM_MODELO_PA oMODELOPA)
        {
            oMODELOPA.FEC_ACT = DateTime.Now;
            oMODELOPA.FEC_REG = DateTime.Now;
            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            try
            {
                if (oMODELOPA.ID_TIPO_MODELO_PA == (int)EnumMaestras.Id_Tipo_Modelo_Aeronave)
                {
                    T_MAE_MODELO_TIPO_AERONAVE_PA oMODELOTIPOAERONAVEPA  = new T_MAE_MODELO_TIPO_AERONAVE_PA();
                    oMODELOTIPOAERONAVEPA.DESCRIPCION = oMODELOPA.DESCRIPCION;
                    oMODELOTIPOAERONAVEPA.FLG_ESTADO = oMODELOPA.FLG_ESTADO;
                    oMODELOTIPOAERONAVEPA.XTIPOAERONAVEPA = oMODELOPA.XID_TIPO_AERONAVE;
                    oMODELOTIPOAERONAVEPA.XFABRICANTEPA = oMODELOPA.XID_FABRICANTE_PA;
                    oMODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA = oMODELOPA.XMODELOPA;

                    if (DataUtil.NullString(oMODELOTIPOAERONAVEPA.XMODELOTIPOAERONAVEPA).Trim().Equals(string.Empty))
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

                }else{

                    if (DataUtil.NullString(oMODELOPA.XMODELOPA).Trim().Equals(string.Empty))
                    {
                        oMODELOPA.FEC_REG = Variables.FechaHoy;
                        oMODELOPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oMODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(oMODELOPA.ID_TIPO_MODELO_PA.ToString(), VariablesWeb.AuthKey);
                        result = new T_GENM_MODELO_PA_LN().prd_inserta_modelo_pa(oMODELOPA);
                    }
                    else
                    {
                        oMODELOPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oMODELOPA.FEC_ACT = Variables.FechaHoy;
                        oMODELOPA.XIDTIPOMODELOPA = CShrapEncryption.EncryptString(oMODELOPA.ID_TIPO_MODELO_PA.ToString(), VariablesWeb.AuthKey);
                        result = new T_GENM_MODELO_PA_LN().prd_actualiza_modelo_pa(oMODELOPA);
                    }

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

                return Json(new
                {
                    rpta = true,                    
                    url = Url.Action("Index")
                }, JsonRequestBehavior.AllowGet);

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

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarModeloPAA(string Filtro, string _t_modelo, string _fabricante)
        {
            string message = "";
            List<BEAutocomplete> l_Autocomplete = new List<BEAutocomplete>();

            try
            {
                l_Autocomplete = new T_MAE_TIPO_MODELO_PA_LN().prd_search_Tipomodelo(Filtro, _t_modelo, _fabricante);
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
