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
    public class PosicionMotorPAController : baseController
    {
        //
        // GET: /PosicionMotorPA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GEND_POSICION_MOTOR_PA> l_GEND_POSICION_MOTOR_PA = new T_GEND_POSICION_MOTOR_PA_LN().prd_pagina_posicion_motor_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_GEND_POSICION_MOTOR_PA.Count == 0)
            {
                l_GEND_POSICION_MOTOR_PA = new T_GEND_POSICION_MOTOR_PA_LN().prd_pagina_posicion_motor_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_GEND_POSICION_MOTOR_PA.Count > 0)
            {
                l_GEND_POSICION_MOTOR_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_GEND_POSICION_MOTOR_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaPosicionMotorPA", l_GEND_POSICION_MOTOR_PA);
            }
            else
            {
                return View(l_GEND_POSICION_MOTOR_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult PosicionMotorPA(string IDPOSICIONMOTORPA = "")
        {
            T_GEND_POSICION_MOTOR_PA o_GEND_POSICIONMOTORPA = null;

            if (IDPOSICIONMOTORPA.Trim().Equals(string.Empty))
            {
                o_GEND_POSICIONMOTORPA = new T_GEND_POSICION_MOTOR_PA();
                o_GEND_POSICIONMOTORPA.XPOSICIONMOTORPA = IDPOSICIONMOTORPA;
            }
            else
            {
                o_GEND_POSICIONMOTORPA = new T_GEND_POSICION_MOTOR_PA();
                o_GEND_POSICIONMOTORPA.XPOSICIONMOTORPA = IDPOSICIONMOTORPA;
                o_GEND_POSICIONMOTORPA = new T_GEND_POSICION_MOTOR_PA_LN().prd_detalle_posicion_motor_pa(o_GEND_POSICIONMOTORPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarPosicionMotorPA", o_GEND_POSICIONMOTORPA);
            }

            return View(o_GEND_POSICIONMOTORPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SavePosicionMotorPA(T_GEND_POSICION_MOTOR_PA oPOSICIONMOTORPA)
        {
            oPOSICIONMOTORPA.FEC_ACT = DateTime.Now;
            oPOSICIONMOTORPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GEND_POSICION_MOTOR_PA>(oPOSICIONMOTORPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oPOSICIONMOTORPA.XPOSICIONMOTORPA.Trim().Equals(string.Empty))
                    {
                        oPOSICIONMOTORPA.FEC_REG = Variables.FechaHoy;
                        oPOSICIONMOTORPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_GEND_POSICION_MOTOR_PA_LN().prd_inserta_posicion_motor_pa(oPOSICIONMOTORPA);
                    }
                    else
                    {
                        oPOSICIONMOTORPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oPOSICIONMOTORPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_GEND_POSICION_MOTOR_PA_LN().prd_actualiza_posicion_motor_pa(oPOSICIONMOTORPA);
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
