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
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class CalendarioJiacController : Controller
    {
        //
        // GET: /CalendarioJiac/
        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_VENCERT_AERONAVE_PA o_GENM_VENCERT_AERONAVE_PA = new T_GENM_VENCERT_AERONAVE_PA();

            List<T_MAE_ANO> Lmae_ano = new List<T_MAE_ANO>();
            var mes_pa = DateTime.Now.Month.ToString();


            Lmae_ano = new T_MAE_ANO_LN().prd_pagina_Ano("");
            o_GENM_VENCERT_AERONAVE_PA.L_Mae_Ano = Lmae_ano.Where(p => Convert.ToInt32(p.DESCRIPCION) <= Convert.ToInt32(DateTime.Now.Year)).OrderByDescending(p => Convert.ToInt32(p.DESCRIPCION)).ToList();
            o_GENM_VENCERT_AERONAVE_PA.L_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();


            o_GENM_VENCERT_AERONAVE_PA.XID_ANO = o_GENM_VENCERT_AERONAVE_PA.L_Mae_Ano.First().XANO;
            o_GENM_VENCERT_AERONAVE_PA.XID_MES = CShrapEncryption.EncryptString(mes_pa.ToString(), VariablesWeb.AuthKey);

            return View(o_GENM_VENCERT_AERONAVE_PA);
        }

        [UserSystem]
        public ActionResult CalendarioVencimiento(string XID_ANO = "", string XID_MES = "")
        {
            T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();

            T_MAE_ANO o_TMae_ano = new T_MAE_ANO();
            o_TMae_ano.XANO = XID_ANO;
            o_TMae_ano = new T_MAE_ANO_LN().prd_detalle_Ano(o_TMae_ano);
            o_GEND_CALENDARIO_ALERTA_JIAC.FEC_DESDE = DateTime.Now;
            o_GEND_CALENDARIO_ALERTA_JIAC.FEC_HASTA = DateTime.Now;
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_ANO = XID_ANO;
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_MES = XID_MES;
            o_GEND_CALENDARIO_ALERTA_JIAC.ID_MES = CShrapEncryption.DecryptString(XID_MES.ToString().Trim(), VariablesWeb.AuthKey);
            o_GEND_CALENDARIO_ALERTA_JIAC.DESC_ANO = o_TMae_ano.DESCRIPCION;

            o_GEND_CALENDARIO_ALERTA_JIAC.l_GENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC_LN().prd_select_alertaJIAC();

            return PartialView(o_GEND_CALENDARIO_ALERTA_JIAC);

        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetVencimientos(string XID_ANO = "", string XID_MES = "")
        {

            T_MAE_ANO o_t_mae_ano = new T_MAE_ANO();
            o_t_mae_ano.XANO = XID_ANO;
            o_t_mae_ano=new T_MAE_ANO_LN().prd_detalle_Ano(o_t_mae_ano);

            string _ano = o_t_mae_ano.DESCRIPCION.ToString();
            string _mes = CShrapEncryption.DecryptString(XID_MES, VariablesWeb.AuthKey);

            List<T_GEND_CALENDARIO_ALERTA_JIAC> Actividades = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_sel_AlertasJIAT(_ano, _mes);

            return Json(Actividades, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult RptAlerta(string XID_CALENDARIO_ALERTA = "")
        {
            T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = null;
            T_GENM_ALERTA_JIAC o_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC();

            o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = XID_CALENDARIO_ALERTA;
            
            o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_det_Alerta(o_GEND_CALENDARIO_ALERTA_JIAC);
            
            o_TGENM_ALERTA_JIAC.XID_ALERTA = o_GEND_CALENDARIO_ALERTA_JIAC.XID_ALERTA;
            o_TGENM_ALERTA_JIAC = new T_GENM_ALERTA_JIAC_LN().prd_det_alertaJIAC(o_TGENM_ALERTA_JIAC);
            o_GEND_CALENDARIO_ALERTA_JIAC.DESC_ALERTA = o_TGENM_ALERTA_JIAC.DESCRIPCION;

            ViewBag.ListaAlertas = new T_GENM_ALERTA_JIAC_LN().prd_sel_pag_alertaJIAC("", 1, 500);

            return PartialView("_UpdateAlerta", o_GEND_CALENDARIO_ALERTA_JIAC);
        }

        [UserSystem]
        public JsonResult SaveEventoExtra(string XID_CALENDARIO_ALERTA, DateTime FEC_DESDE, DateTime FEC_HASTA, string TITULO, string OBSERVACION)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            T_GEND_CALENDARIO_ALERTA_JIAC objCalendarioAlerta = new T_GEND_CALENDARIO_ALERTA_JIAC();

            if (FEC_DESDE != null && FEC_HASTA != null && TITULO != null && OBSERVACION!= null)
            {

                objCalendarioAlerta.FEC_DESDE = FEC_DESDE;
                objCalendarioAlerta.FEC_HASTA = FEC_HASTA;
                objCalendarioAlerta.TITULO = TITULO;
                objCalendarioAlerta.OBSERVACION = OBSERVACION;
                objCalendarioAlerta.XID_CALENDARIO_ALERTA = XID_CALENDARIO_ALERTA;

                try
                {
                    objCalendarioAlerta.FEC_REG = DateTime.Now;
                    objCalendarioAlerta.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objCalendarioAlerta.XID_CALENDARIO_ALERTA).Trim().Equals(string.Empty))
                    {
                        objCalendarioAlerta.FEC_REG = Variables.FechaHoy;
                        objCalendarioAlerta.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCalendarioAlerta.FLG_ESTADO = true;
                        result = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_InsertaEventoExtra(objCalendarioAlerta);
                    }
                    else
                    {
                        objCalendarioAlerta.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objCalendarioAlerta.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_UpdateEventoExtra(objCalendarioAlerta);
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
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }


        [UserSystemAttribute]
        public ActionResult RptAlertaExtra(string XID_CALENDARIO_ALERTA = "")
        {
            T_GEND_CALENDARIO_ALERTA_JIAC o_GEND_CALENDARIO_ALERTA_JIAC = null;
            
            o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC();
            o_GEND_CALENDARIO_ALERTA_JIAC.XID_CALENDARIO_ALERTA = XID_CALENDARIO_ALERTA;

            o_GEND_CALENDARIO_ALERTA_JIAC = new T_GEND_CALENDARIO_ALERTA_JIAC_LN().prd_det_AlertaExtra(o_GEND_CALENDARIO_ALERTA_JIAC);

            return PartialView("_UpdateAlertaExtra", o_GEND_CALENDARIO_ALERTA_JIAC);
        }


    }
}
