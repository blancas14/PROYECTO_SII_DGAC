using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class TipodocRemitirController : Controller
    {
        //
        // GET: /TipodocRemitir/
        [UserSystem]
        public ActionResult Index()
        {
            T_MAE_TIPO_ADJUNTO_AUT o_MAE_TIPO_ADJUNTO_AUT = new T_MAE_TIPO_ADJUNTO_AUT();
            return View(o_MAE_TIPO_ADJUNTO_AUT);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarTipoDocRemitir(string objDescripcion, int page, int pageSize)
        {
            List<T_MAE_TIPO_ADJUNTO_AUT> l_MAE_TIPO_ADJUNTO_AUT = new T_MAE_TIPO_ADJUNTO_AUT_LN().PRD_SEL_PAG_TIPO_ADJUNTO_AUT(objDescripcion, page,pageSize);
            pageSize = l_MAE_TIPO_ADJUNTO_AUT.Count==0 ? 0: l_MAE_TIPO_ADJUNTO_AUT[0].TotalVirtual;
            return Json(new {l_MAE_TIPO_ADJUNTO_AUT = l_MAE_TIPO_ADJUNTO_AUT, pageSize=pageSize});
        }

        [UserSystemAttribute]
        public ActionResult TipodocRemitir(string Index = "")
        {
            T_MAE_TIPO_ADJUNTO_AUT o_MAE_TIPO_ADJUNTO_AUT = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_ADJUNTO_AUT = new T_MAE_TIPO_ADJUNTO_AUT();
                o_MAE_TIPO_ADJUNTO_AUT.XID_TIPO_ADJUNTO_AUT = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                o_MAE_TIPO_ADJUNTO_AUT.ID_TIPO_ADJUNTO_AUT = 0;
                o_MAE_TIPO_ADJUNTO_AUT.FLG_ESTADO = true;
                o_MAE_TIPO_ADJUNTO_AUT.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_ADJUNTO_AUT = new T_MAE_TIPO_ADJUNTO_AUT();
                o_MAE_TIPO_ADJUNTO_AUT.ID_TIPO_ADJUNTO_AUT = null;
                o_MAE_TIPO_ADJUNTO_AUT.XID_TIPO_ADJUNTO_AUT = Index;
                o_MAE_TIPO_ADJUNTO_AUT = new T_MAE_TIPO_ADJUNTO_AUT_LN().PRD_MSELECT_TIPO_ADJ_AUT(o_MAE_TIPO_ADJUNTO_AUT);

            }

            return PartialView("_TipodocRemitir", o_MAE_TIPO_ADJUNTO_AUT);
        }

        public JsonResult SaveTipoAdjunto(T_MAE_TIPO_ADJUNTO_AUT objTipoAdjunto)
        {

            var valido = TryUpdateModel<T_MAE_TIPO_ADJUNTO_AUT>(objTipoAdjunto);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objTipoAdjunto.FEC_ACT = DateTime.Now;
                    objTipoAdjunto.FEC_REG = Variables.FechaHoy;
                    objTipoAdjunto.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoAdjunto.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoAdjunto.FLG_ESTADO = true;
                    objTipoAdjunto.FLG_ACTIVO = true;
                    result = new T_MAE_TIPO_ADJUNTO_AUT_LN().PRD_INSERT_TIPO_ADJUNTO_AUT(objTipoAdjunto);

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

    }
}
