using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class TemporadaSlotController : Controller
    {
        //
        // GET: /TemporadaSlot/

        public ActionResult Index()
        {
            ViewBag.Temporada = new T_MAE_TEMPORADA_SLOT_LN().prd_select_temporada_slot();

            return View();
        }

        [HttpPost]
        public JsonResult ListaTemporada(string Id_Temporada = "", int page = 0, int pageSize = 10)
        {
            List<T_MAE_TEMPORADA_SLOT> l_Temporada = new List<T_MAE_TEMPORADA_SLOT>();

            l_Temporada = new T_MAE_TEMPORADA_SLOT_LN().prd_pag_temporada_slot(Id_Temporada, page, pageSize);

            pageSize = l_Temporada.Count == 0 ? 0 : l_Temporada[0].TotalVirtual;

            return Json(new { l_Lista = l_Temporada, pageSize = pageSize });
        }

        public ActionResult addTemporada(string Index = "")
        {

            T_MAE_TEMPORADA_SLOT o_Datos = null;

            if (Index.Trim().Equals(string.Empty))
            {
                o_Datos = new T_MAE_TEMPORADA_SLOT();
                o_Datos.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            }
            else
            {
                o_Datos = new T_MAE_TEMPORADA_SLOT();
                o_Datos.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
                o_Datos = new T_MAE_TEMPORADA_SLOT_LN().prd_select_temporada_slot(o_Datos.ID_TEMPORADA_SLOT);
                o_Datos.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            }

            o_Datos.XID_TEMPORADA_SLOT = Index;

            return PartialView("addTemporada", o_Datos);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveTemporada(T_MAE_TEMPORADA_SLOT o_Temporada)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                
                o_Temporada.ID_TEMPORADA_SLOT = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Temporada.XID_TEMPORADA_SLOT, VariablesWeb.AuthKey));
                o_Temporada.FEC_REG = Variables.FechaHoy;
                o_Temporada.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Temporada.FEC_ACT = Variables.FechaHoy;
                o_Temporada.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                

                if (string.IsNullOrEmpty(o_Temporada.XID_TEMPORADA_SLOT))
                {
                    o_Temporada.FLG_ESTADO = true;
                    result = new T_MAE_TEMPORADA_SLOT_LN().prd_insertar_temporada_slot(o_Temporada);
                }
                else
                {
                    result = new T_MAE_TEMPORADA_SLOT_LN().prd_update_temporada_slot(o_Temporada);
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
