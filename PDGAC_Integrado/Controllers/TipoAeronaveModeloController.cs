using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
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
    public class TipoAeronaveModeloController : Controller
    {
        //
        // GET: /TipoAeronaveModelo/
        [UserSystem]
        public ActionResult Index()
        {
            T_GEND_TP_AERO_MOD_MODELO_PA o_T_GEND_TP_AERO_MOD_MODELO_PA = new T_GEND_TP_AERO_MOD_MODELO_PA();
            return View(o_T_GEND_TP_AERO_MOD_MODELO_PA);
        }

        [UserSystemAttribute]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarTipoAeronaveModelo(string objDescripcion, string ObjAbreviacion, int page = 0, int pagesize = 10)
        {
            List<T_MAE_TIPO_AERONAVE_MODELO> l_MAE_TIPO_AERONAVE_MODELO = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_sel_pag_tipo_aeronave_pa(objDescripcion, ObjAbreviacion, page, pagesize);

            pagesize = l_MAE_TIPO_AERONAVE_MODELO.Count == 0 ? 0 : l_MAE_TIPO_AERONAVE_MODELO[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_AERONAVE_MODELO = l_MAE_TIPO_AERONAVE_MODELO, pageSize = pagesize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTpmodeloAeronaveDetalle(string objTipoAeronaveModelo)
        {
            List<T_GEND_TP_AERO_MOD_MODELO_PA> l_GEND_TP_AERO_MOD_MODELO_PA = new T_GEND_TP_AERO_MOD_MODELO_PA_LN().prd_sel_det_tp_aero_modelo(objTipoAeronaveModelo);

            return Json(new { l_GEND_TP_AERO_MOD_MODELO_PA = l_GEND_TP_AERO_MOD_MODELO_PA });
        }

        [UserSystem]
        public ActionResult TipoAeronaveModelo( string Index="")
        {
            T_GEND_TP_AERO_MOD_MODELO_PA o_TGEND_TP_AERO_MOD_MODELO_PA = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_TGEND_TP_AERO_MOD_MODELO_PA = new T_GEND_TP_AERO_MOD_MODELO_PA();
                o_TGEND_TP_AERO_MOD_MODELO_PA.XID_TIPO_AERONAVE_MODELO = Index;
                o_TGEND_TP_AERO_MOD_MODELO_PA.T_MAE_MODELO_AERONAVE_PA_LIC = new T_MAE_MODELO_AERON_PA_LIC_LN().prd_sel_modelo_aeroanve_lic();

            }
            else
            {
                
                
                T_MAE_TIPO_AERONAVE_MODELO o_Mae_Tip_Aeronave_Modelo = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_sel_tipo_aero_modelo(Index);
                o_TGEND_TP_AERO_MOD_MODELO_PA = new T_GEND_TP_AERO_MOD_MODELO_PA();
                o_TGEND_TP_AERO_MOD_MODELO_PA.XID_TIPO_AERONAVE_MODELO = Index;
                o_TGEND_TP_AERO_MOD_MODELO_PA.DES_MODELO_AERONAVE = o_Mae_Tip_Aeronave_Modelo.DESCRIPCION;
                o_TGEND_TP_AERO_MOD_MODELO_PA.DES_ABREVIACION = o_Mae_Tip_Aeronave_Modelo.ABREVIACION;
                o_TGEND_TP_AERO_MOD_MODELO_PA.T_MAE_MODELO_AERONAVE_PA_LIC = new T_MAE_MODELO_AERON_PA_LIC_LN().prd_sel_modelo_aeroanve_lic();
                o_TGEND_TP_AERO_MOD_MODELO_PA.XIDTIPOAERONAVEMODELO = new T_MAE_MODELO_TIPO_AERONAVE_PA_LN().prd_sel_tp_aero_mod_tip_mod_pa(o_TGEND_TP_AERO_MOD_MODELO_PA.XID_TIPO_AERONAVE_MODELO);
                o_TGEND_TP_AERO_MOD_MODELO_PA.FLG_ESTADO = o_Mae_Tip_Aeronave_Modelo.FLG_ESTADO;
            }
            
            return PartialView("TipoAeronaveModelo", o_TGEND_TP_AERO_MOD_MODELO_PA);
        }

        


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoAeronaveModelo(T_MAE_TIPO_AERONAVE_MODELO objTipoAeronaveModelo/*, List<T_GEND_TP_AERO_MOD_MODELO_PA> objDataModeloTipoAeronave*/)
        {

            Dictionary<string, object> resultTipoAeronaveModelo = new Dictionary<string, object>();
            Dictionary<string, object> resultModeloTipoAeronave = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (DataUtil.NullString(objTipoAeronaveModelo.XID_TIPO_AERONAVE_MODELO).Trim().Equals(string.Empty))
                {
                    objTipoAeronaveModelo.FEC_REG = Variables.FechaHoy;
                    objTipoAeronaveModelo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoAeronaveModelo.FLG_ESTADO = true;

                    resultTipoAeronaveModelo = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_inserta_tipo_aeronave_pa(objTipoAeronaveModelo);

                }
                else
                {
                    objTipoAeronaveModelo.FEC_ACT = Variables.FechaHoy;
                    objTipoAeronaveModelo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    resultTipoAeronaveModelo = new T_MAE_TIPO_AERONAVE_MODELO_LN().prd_actualiza_tipo_aeronave_pa(objTipoAeronaveModelo);

                }
                if (!Convert.ToBoolean(resultTipoAeronaveModelo["flag"]))
                {
                    lista.Add("*", resultTipoAeronaveModelo["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }/*
                else
                {
                    string varDatoTipoAeronaveModelo = "";
                    
                    foreach (T_GEND_TP_AERO_MOD_MODELO_PA TipoAeronaveModelo in objDataModeloTipoAeronave)
                    {
                        varDatoTipoAeronaveModelo = varDatoTipoAeronaveModelo + "," + CShrapEncryption.DecryptString(TipoAeronaveModelo.XID_MODELO_AERON_PA_LIC, VariablesWeb.AuthKey);
                    }

                    T_GEND_TP_AERO_MOD_MODELO_PA o_T_GEND_TP_AERO_MOD_MODELO_PA = new T_GEND_TP_AERO_MOD_MODELO_PA();
                    o_T_GEND_TP_AERO_MOD_MODELO_PA.FEC_REG = Variables.FechaHoy;
                    o_T_GEND_TP_AERO_MOD_MODELO_PA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_GEND_TP_AERO_MOD_MODELO_PA.FLG_ESTADO = true;
                    o_T_GEND_TP_AERO_MOD_MODELO_PA.XID_TIPO_AERONAVE_MODELO = CShrapEncryption.EncryptString(resultTipoAeronaveModelo["Id_Tipo_Aeronave_Modelo"].ToString().Trim(), VariablesWeb.AuthKey);
                    o_T_GEND_TP_AERO_MOD_MODELO_PA.XID_MODELO_AERON_PA_LIC = varDatoTipoAeronaveModelo.TrimStart(',');

                    resultModeloTipoAeronave = new T_GEND_TP_AERO_MOD_MODELO_PA_LN().prd_inserta_tp_aero_mod_pa(o_T_GEND_TP_AERO_MOD_MODELO_PA);
                }*/

                //if (!Convert.ToBoolean(resultModeloTipoAeronave["flag"]))
                //{
                //    lista.Add("*", resultModeloTipoAeronave["message"].ToString());
                //    return Json(new
                //    {
                //        rpta = false,
                //        errores = lista
                //    }, JsonRequestBehavior.AllowGet);
                //}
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
            return Json(new
            {
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }



    }
}
