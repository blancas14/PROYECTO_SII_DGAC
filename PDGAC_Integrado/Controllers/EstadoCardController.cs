using Entidades;
using Entidades.Helpers;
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
    public class EstadoCardController : Controller
    {
        //
        // GET: /EstadoCard/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        public ActionResult EstadoCard(string Index = "")
        {
            T_MAE_ESTADO_CARD o_MAE_ESTADO_CARD = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_ESTADO_CARD = new T_MAE_ESTADO_CARD();
                o_MAE_ESTADO_CARD.FLG_ESTADO = true;
                o_MAE_ESTADO_CARD.XID_ESTADO_CARD = Index;
            }
            else
            {
                o_MAE_ESTADO_CARD = new T_MAE_ESTADO_CARD();
                o_MAE_ESTADO_CARD.XID_ESTADO_CARD = Index;
                o_MAE_ESTADO_CARD = new T_MAE_ESTADO_CARD_LN().prd_det_estado_card(o_MAE_ESTADO_CARD);

            }

            return PartialView("_EditarEstado_Card", o_MAE_ESTADO_CARD);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEstadoCard(T_MAE_ESTADO_CARD objEstadoCard)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objEstadoCard.FEC_REG = DateTime.Now;
                objEstadoCard.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objEstadoCard.XID_ESTADO_CARD).Trim().Equals(string.Empty))
                {
                    objEstadoCard.FEC_REG = Variables.FechaHoy;
                    objEstadoCard.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstadoCard.FLG_ESTADO = true;
                    result = new T_MAE_ESTADO_CARD_LN().prd_inserta_estado_card(objEstadoCard);
                }
                else
                {
                    objEstadoCard.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objEstadoCard.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_ESTADO_CARD_LN().prd_actual_estado_card(objEstadoCard);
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEstadoCard(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_ESTADO_CARD> l_MAE_ESTADO_CARD = new T_MAE_ESTADO_CARD_LN().prd_sel_pag_estado_card(objDescripcion, page, pageSize);

            pageSize = l_MAE_ESTADO_CARD.Count == 0 ? 0 : l_MAE_ESTADO_CARD[0].TotalVirtual;

            return Json(new { l_MAE_ESTADO_CARD = l_MAE_ESTADO_CARD, pageSize = pageSize });
        }
    }
}
