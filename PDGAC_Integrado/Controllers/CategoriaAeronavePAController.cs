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
    public class CategoriaAeronavePAController : baseController
    {
        //
        // GET: /CategoriaAeronavePA/

        [UserSystemAttribute]
        public ActionResult Index(string filtro = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_MAE_CATEGORIA_AERONAVE_PA> l_MAE_CATEGORIA_AERONAVE_PA = new T_MAE_CATEGORIA_AERONAVE_PA_LN().prd_pagina_categoria_aeronave_pa(filtro, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_MAE_CATEGORIA_AERONAVE_PA.Count == 0)
            {
                l_MAE_CATEGORIA_AERONAVE_PA = new T_MAE_CATEGORIA_AERONAVE_PA_LN().prd_pagina_categoria_aeronave_pa(filtro, 1, hdRegxPag_otragrilla);
            }

            if (l_MAE_CATEGORIA_AERONAVE_PA.Count > 0)
            {
                l_MAE_CATEGORIA_AERONAVE_PA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_MAE_CATEGORIA_AERONAVE_PA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaCategoriaAeronavePA", l_MAE_CATEGORIA_AERONAVE_PA);
            }
            else
            {
                return View(l_MAE_CATEGORIA_AERONAVE_PA);
            }
        }

        [UserSystemAttribute]
        public ActionResult CategoriaAeronavePA(string IDCATEGORIAAERONAVEPA = "")
        {
            T_MAE_CATEGORIA_AERONAVE_PA o_TMAE_CATEGORIAAERONAVEPA = null;

            if (IDCATEGORIAAERONAVEPA.Trim().Equals(string.Empty))
            {
                o_TMAE_CATEGORIAAERONAVEPA = new T_MAE_CATEGORIA_AERONAVE_PA();
                o_TMAE_CATEGORIAAERONAVEPA.XCATEGORIAAERONAVEPA = IDCATEGORIAAERONAVEPA;
            }
            else
            {
                o_TMAE_CATEGORIAAERONAVEPA = new T_MAE_CATEGORIA_AERONAVE_PA();
                o_TMAE_CATEGORIAAERONAVEPA.XCATEGORIAAERONAVEPA = IDCATEGORIAAERONAVEPA;
                o_TMAE_CATEGORIAAERONAVEPA = new T_MAE_CATEGORIA_AERONAVE_PA_LN().prd_detalle_categoria_aeronave_pa(o_TMAE_CATEGORIAAERONAVEPA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarCategoriaAeronavePA", o_TMAE_CATEGORIAAERONAVEPA);
            }

            return View(o_TMAE_CATEGORIAAERONAVEPA);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCategoriaAeronavePA(T_MAE_CATEGORIA_AERONAVE_PA oCATEGORIAAERONAVEPA)
        {
            oCATEGORIAAERONAVEPA.FEC_ACT = DateTime.Now;
            oCATEGORIAAERONAVEPA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_MAE_CATEGORIA_AERONAVE_PA>(oCATEGORIAAERONAVEPA);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {

                    if (oCATEGORIAAERONAVEPA.XCATEGORIAAERONAVEPA.Trim().Equals(string.Empty))
                    {
                        oCATEGORIAAERONAVEPA.FEC_REG = Variables.FechaHoy;
                        oCATEGORIAAERONAVEPA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        result = new T_MAE_CATEGORIA_AERONAVE_PA_LN().prd_inserta_categoria_aeronave_pa(oCATEGORIAAERONAVEPA);
                    }
                    else
                    {
                        oCATEGORIAAERONAVEPA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oCATEGORIAAERONAVEPA.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_CATEGORIA_AERONAVE_PA_LN().prd_actualiza_categoria_aeronave_pa(oCATEGORIAAERONAVEPA);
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
