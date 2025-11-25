using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using Entidades.Helpers;
using Entidades.Base;

namespace PDGAC_Integrado.Controllers
{
    public class AnoController : Controller
    {

        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaAno(string FiltroAño)
        {
            //string FiltroAño = '';
            List<T_MAE_ANO> l_Ano = new T_MAE_ANO_LN().prd_pagina_Ano("");
            return Json(new { l_Ano = l_Ano }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Ano(string Ano = "")
        {
            T_MAE_ANO o_MAE_ANO = null;

            if (Ano.Trim().Equals(string.Empty))
            {
                o_MAE_ANO = new T_MAE_ANO();
                o_MAE_ANO.XANO = Ano;
                o_MAE_ANO.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_ANO = new T_MAE_ANO();
                o_MAE_ANO.XANO = Ano;
                o_MAE_ANO = new T_MAE_ANO_LN().prd_detalle_Ano(o_MAE_ANO);
                
            }

            return PartialView("_EditarAno", o_MAE_ANO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAno(T_MAE_ANO objAno)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objAno.FEC_REG = DateTime.Now;
                objAno.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objAno.XANO).Trim().Equals(string.Empty))
                {
                    objAno.FEC_REG = Variables.FechaHoy;
                    objAno.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_MAE_ANO_LN().prd_inserta_Ano(objAno);
                    //result = new T_GENM_HELIPUERTO_LN().prd_inserta_helipuerto(objAno);
                }
                else
                {
                    objAno.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objAno.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ANO_LN().prd_actualiza_Ano(objAno);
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
            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }
    }
}
