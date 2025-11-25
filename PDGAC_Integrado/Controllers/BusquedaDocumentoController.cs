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
    public class BusquedaDocumentoController : Controller
    {
        //
        // GET: /Trabajador/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            var o_Documento = new T_GENM_DOCUMENTO();
            o_Documento.T_GENM_DIRECCIONES_MTC = new T_GENM_DOCUMENTO_LN().prd_select_direccion();

            return View(o_Documento);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetDocumentos(int draw, int start = 0, int length = 10, string NOMENCLATURA = "", string PERSONA_JURIDICA_RZ = "", int ID_DIRECCION_MTC = 0, int ID_COORDINACION_TECNICA = 0, int ID_GIRO = 0)
        {
            var NumPag = Convert.ToInt32(start / length) + 1;

            var CantRegxPag = length;

            var Documentos = new T_GENM_DOCUMENTO_LN().prd_pagina_documento(NumPag, CantRegxPag, NOMENCLATURA, PERSONA_JURIDICA_RZ, ID_DIRECCION_MTC, ID_COORDINACION_TECNICA, ID_GIRO);

            var Total = (Documentos.Count > 0) ? Documentos[0].TotalVirtual : 0;

            var dataTableData = new
            {
                draw = draw,
                recordsTotal = Total,
                recordsFiltered = Total,
                data = Documentos
            };
            return Json(dataTableData, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SelectCoordinacionTecnicas(int ID_DIRECCION_MTC = 0)
        {
            List<T_GENM_COORDINACION_TECNICA> CoordinacionTecnicas = new T_GENM_DOCUMENTO_LN().prd_select_coordinacion_tecnicas(ID_DIRECCION_MTC);

            return Json(new { T_GENM_COORDINACION_TECNICAS = CoordinacionTecnicas }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SelectGiros(int ID_COORDINACION_TECNICA = 0)
        {
            List<T_GENM_GIRO> giros = new T_GENM_DOCUMENTO_LN().prd_select_giros(ID_COORDINACION_TECNICA);

            return Json(new { T_GENM_GIROS = giros }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult SearchPersonaJuridica(string RAZON_SOCIAL)
        {
            List<T_GENM_PERSONA_JURIDICA> T_GENM_PERSONA_JURIDICAS = new T_GENM_DOCUMENTO_LN().prd_search_persona_juridica(RAZON_SOCIAL);
            List<Object> referenceObject = new List<Object>();

            foreach (var item in T_GENM_PERSONA_JURIDICAS)
            {
                var obj = new
                {
                    ID_PERSONA_JURIDICA = item.ID_PERSONA_JURIDICA,
                    RAZON_SOCIAL = item.RAZON_SOCIAL
                };
                referenceObject.Add(obj);
            }

            return Json(new { T_GENM_PERSONA_JURIDICAS = referenceObject }, JsonRequestBehavior.AllowGet);
        }
    }
}
