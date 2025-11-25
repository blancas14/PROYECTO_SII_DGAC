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
    public class CoordinacionTecnicaController : baseController
    {
        //
        // GET: /CoordinacionTecnica/
        [UserSystemAttribute]
        public ActionResult Index(string filtro_Descripcion = "", string filtro_Direccion = "", int hdPag_otragrilla = 1, int hdRegxPag_otragrilla = 5, string btnBuscar = "")
        {
            List<T_GENM_COORDINACION_TECNICA> l_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA_LN().prd_pagina_coordinacion_tecnica(filtro_Descripcion, filtro_Direccion, hdPag_otragrilla, hdRegxPag_otragrilla);

            if (l_GENM_COORDINACION_TECNICA.Count == 0)
            {
                l_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA_LN().prd_pagina_coordinacion_tecnica(filtro_Descripcion, filtro_Direccion, 1, hdRegxPag_otragrilla);
            }

            if (l_GENM_COORDINACION_TECNICA.Count > 0)
            {
                l_GENM_COORDINACION_TECNICA[0].CantRegxPag = hdRegxPag_otragrilla;
                l_GENM_COORDINACION_TECNICA[0].Pagina = hdPag_otragrilla;
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_ListaCoordinacionTecnica", l_GENM_COORDINACION_TECNICA);
            }
            else
            {
                return View(l_GENM_COORDINACION_TECNICA);
            }
        }

        [UserSystemAttribute]
        public ActionResult CoordinacionTecnica(string IDCOORDINACIONTECNICA = "")
        {
            T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA = null;

            ComboDireccionMTC();

            if (IDCOORDINACIONTECNICA.Trim().Equals(string.Empty))
            {
                o_TGENM_COORDINACIONTECNICA = new T_GENM_COORDINACION_TECNICA();
                o_TGENM_COORDINACIONTECNICA.XCOORDINACIONTECNICA = IDCOORDINACIONTECNICA;
            }
            else
            {
                o_TGENM_COORDINACIONTECNICA = new T_GENM_COORDINACION_TECNICA();
                o_TGENM_COORDINACIONTECNICA.XCOORDINACIONTECNICA = IDCOORDINACIONTECNICA;
                o_TGENM_COORDINACIONTECNICA = new T_GENM_COORDINACION_TECNICA_LN().prd_detalle_coordinacion_tecnica(o_TGENM_COORDINACIONTECNICA);
            }

            if (Request.IsAjaxRequest())
            {
                return PartialView("_EditarCoordinacionTecnica", o_TGENM_COORDINACIONTECNICA);
            }

            return View(o_TGENM_COORDINACIONTECNICA);
        }

        private void ComboDireccionMTC()
        {
            List<T_GENM_DIRECCION_MTC> direccionmtc = new T_GENM_DIRECCION_MTC_LN().prd_select_direccion_mtc();
            ViewBag.Listadireccionmtc = direccionmtc;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveCoordinacionTecnica(T_GENM_COORDINACION_TECNICA oCOORDINACIONTECNICA)
        {
            oCOORDINACIONTECNICA.FEC_ACT = DateTime.Now;
            oCOORDINACIONTECNICA.FEC_REG = DateTime.Now;
            var valido = TryUpdateModel<T_GENM_COORDINACION_TECNICA>(oCOORDINACIONTECNICA);

            if (valido)
            {
                try
                {
                                        
                    if (oCOORDINACIONTECNICA.XCOORDINACIONTECNICA.Trim().Equals(string.Empty))
                    {
                        oCOORDINACIONTECNICA.FEC_REG = Variables.FechaHoy;
                        oCOORDINACIONTECNICA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        new T_GENM_COORDINACION_TECNICA_LN().prd_inserta_coordinacion_tecnica(oCOORDINACIONTECNICA);
                    }
                    else
                    {
                        oCOORDINACIONTECNICA.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oCOORDINACIONTECNICA.FEC_ACT = Variables.FechaHoy;
                        new T_GENM_COORDINACION_TECNICA_LN().prd_actualiza_coordinacion_tecnica(oCOORDINACIONTECNICA);
                    }
                }
                catch (Exception ex)
                {
                    Dictionary<string, object> lista = new Dictionary<string, object>();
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
