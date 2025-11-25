using Entidades;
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
    public class PosicionTrenesPAController : baseController
    {
        //
        // GET: /PosicionTrenesPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag = 1, int hdRegxPag = 5, string btnBuscar = "")
        {
            List<T_GEND_POSICION_TRENES_PA> l_GEND_POSICION_MOTOR_PA = new T_GEND_POSICION_TRENES_PA_LN().prd_pagina_pos_tren_pa(filtro, hdPag, hdRegxPag);

            if (l_GEND_POSICION_MOTOR_PA.Count == 0)
            {
                l_GEND_POSICION_MOTOR_PA = new T_GEND_POSICION_TRENES_PA_LN().prd_pagina_pos_tren_pa(filtro, 1, hdRegxPag);
            }

            if (l_GEND_POSICION_MOTOR_PA.Count > 0)
            {
                l_GEND_POSICION_MOTOR_PA[0].CantRegxPag = hdRegxPag;
                l_GEND_POSICION_MOTOR_PA[0].Pagina = hdPag;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaPosicionTrenesPA", l_GEND_POSICION_MOTOR_PA);
            }
            else
            {
                return View(l_GEND_POSICION_MOTOR_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult PosicionTrenesPA(string IDPOSICIONTRENESPA = "")
        {
            T_GEND_POSICION_TRENES_PA o_GEND_POSICIONTRENESPA = null;

            if (IDPOSICIONTRENESPA.Trim().Equals(string.Empty))
            {
                o_GEND_POSICIONTRENESPA = new T_GEND_POSICION_TRENES_PA();
                o_GEND_POSICIONTRENESPA.XPOSICIONTRENESPA = IDPOSICIONTRENESPA;
            }
            else
            {
                o_GEND_POSICIONTRENESPA = new T_GEND_POSICION_TRENES_PA();
                o_GEND_POSICIONTRENESPA.XPOSICIONTRENESPA = IDPOSICIONTRENESPA;
                o_GEND_POSICIONTRENESPA = new T_GEND_POSICION_TRENES_PA_LN().prd_detalle_pos_tren_pa(o_GEND_POSICIONTRENESPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarPosicionTrenesPA", o_GEND_POSICIONTRENESPA);
            }

            return View(o_GEND_POSICIONTRENESPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePosicionTrenesPA(T_GEND_POSICION_TRENES_PA oPOSICIONTRENESPA)
        {
            oPOSICIONTRENESPA.FEC_ACT = DateTime.Now;
            oPOSICIONTRENESPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GEND_POSICION_TRENES_PA>(oPOSICIONTRENESPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oPOSICIONTRENESPA.XPOSICIONTRENESPA.Trim().Equals(string.Empty))
                    {
                        oPOSICIONTRENESPA.FEC_REG = Variables.FechaHoy;
                        oPOSICIONTRENESPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_POSICION_TRENES_PA_LN().prd_inserta_pos_tren_pa(oPOSICIONTRENESPA);
                    }
                    else
                    {
                        oPOSICIONTRENESPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPOSICIONTRENESPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_POSICION_TRENES_PA_LN().prd_actualiza_pos_tren_pa(oPOSICIONTRENESPA);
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

    }
}
