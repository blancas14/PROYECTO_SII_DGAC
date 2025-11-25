using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using Entidades;
using LogicaNegocios;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class FiestasAnoController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [AjaxOnly]
        public ActionResult ListarFiestasAno(string FECHA_DESDE = "", string FECHA_HASTA = "", int page = 0, int pageSize = 10)
        {
            var lFiestas_Ano = new T_MAE_FIESTAS_ANO_LN().prd_pagina_fiesta_ano(new T_MAE_FIESTAS_ANO 
            {
                FECHA_DESDE = FECHA_DESDE,
                FECHA_HASTA = FECHA_HASTA,
                Pagina = page,
                CantRegxPag = pageSize
            });
            int total = lFiestas_Ano.Count == 0 ? 0 : lFiestas_Ano[0].TotalVirtual;

            return Json(new { data = lFiestas_Ano, total = total });
        }

        public ActionResult FiestaAno(int ID_FIESTA_ANO = 0)
        {
            var oFiestaAno = new T_MAE_FIESTAS_ANO();

            if (ID_FIESTA_ANO != 0)
            {
                oFiestaAno = new T_MAE_FIESTAS_ANO_LN().prd_obtener_fiestas_ano(ID_FIESTA_ANO);

                if (oFiestaAno == null)
                {
                    return HttpNotFound();
                }
            }

            return PartialView(oFiestaAno);
        }

        public ActionResult SaveFiestaAno(T_MAE_FIESTAS_ANO oFiestaAno)
        {
            var valido = TryUpdateModel<T_MAE_FIESTAS_ANO>(oFiestaAno);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            if (valido)
            {
                try
                {
                    if (oFiestaAno.ID_FIESTA_ANO.ToString() == Variables.ValorFalso)
                    {
                        oFiestaAno.FEC_REG = Variables.FechaHoy;
                        oFiestaAno.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_FIESTAS_ANO_LN().prd_inserta_fiesta_ano(oFiestaAno);
                    }
                    else
                    {
                        oFiestaAno.FEC_ACT = Variables.FechaHoy;
                        oFiestaAno.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_FIESTAS_ANO_LN().prd_modifica_fiesta_ano(oFiestaAno);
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

        public ActionResult IndexCierre()
        {
            return View();
        }

        [HttpGet]
        public ActionResult FechaCierre(string Index)
        {
            T_MAE_CIERRE_PV oCierre = null;
                       
            if (string.IsNullOrEmpty(Index))
            {
                oCierre = new T_MAE_CIERRE_PV();
                oCierre.l_T_MAE_ANO = new T_MAE_ANO_LN().prd_cb_Ano();
                oCierre.l_T_MAE_MES = new T_MAE_MES_LN().prd_select_mes();
                DateTime date = DateTime.Now;
                oCierre.FECHA_CIERRE = new DateTime(date.Year, date.Month, 1);
            }
            else
            {
                oCierre = null;//new T_MAE_CONTADOR_PLAN_VIGILANCIA_LN().prd_get_main_pv(Index);
            }

            return PartialView("FechaCierre", oCierre);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveFechaCierre(T_MAE_CIERRE_PV oCierre)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                oCierre.FEC_REG = Variables.FechaHoy;
                oCierre.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oCierre.FEC_ACT = Variables.FechaHoy;
                oCierre.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                oCierre.FLG_ESTADO = true;

                if (string.IsNullOrEmpty(oCierre.XID_CIERRE_PV))
                {

                    result = new T_MAE_CIERRE_PV_LN().prd_inserta_fecha_cierre(oCierre);
                }
                else
                {

                    //result = newT_MAE_CIERRE_PV_LN().prd_actualiza_main_pv(oCierre);
                }


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
