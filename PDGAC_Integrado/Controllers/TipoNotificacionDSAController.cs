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
    public class TipoNotificacionDSAController : baseController
    {
        //
        // GET: /TipoNotificacionAvsec/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_NOTIFICACION_DSA o_Notificacion = new T_MAE_TIPO_NOTIFICACION_DSA();
            return View(o_Notificacion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaTipoNotificacion(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

            List<T_MAE_TIPO_NOTIFICACION_DSA> l_Lista_Notificacion = new T_MAE_TIPO_NOTIFICACION_DSA_LN().prd_pag_lista_tipo_noti(coordinacion_tecnica, DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Notificacion.Count == 0 ? 0 : l_Lista_Notificacion[0].TotalVirtual;

            return Json(new { l_Lista_Notificacion = l_Lista_Notificacion, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult TipoNotificacion(string Index = "")
        {
            T_MAE_TIPO_NOTIFICACION_DSA o_Notificacion = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Notificacion = new T_MAE_TIPO_NOTIFICACION_DSA();
                o_Notificacion.XID_TIPO_NOTIFICACION_DSA = Index;
                o_Notificacion.FLG_ESTADO = true;
            }
            else
            {
                o_Notificacion = new T_MAE_TIPO_NOTIFICACION_DSA();
                o_Notificacion.XID_TIPO_NOTIFICACION_DSA = Index;
                o_Notificacion = new T_MAE_TIPO_NOTIFICACION_DSA_LN().prd_det_tipo_notificacion(o_Notificacion);
            }

            return PartialView(o_Notificacion);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoNotificacion(T_MAE_TIPO_NOTIFICACION_DSA objData)
        {

            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objData.FEC_REG = DateTime.Now;
                objData.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objData.XID_TIPO_NOTIFICACION_DSA).Trim().Equals(string.Empty))
                {
                    objData.FEC_REG = Variables.FechaHoy;
                    objData.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objData.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                    result = new T_MAE_TIPO_NOTIFICACION_DSA_LN().prd_inserta_tipo_notificacion(objData);
                }
                else
                {
                    objData.FEC_ACT = Variables.FechaHoy;
                    objData.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objData.ID_COORDINACION_TECNICA = coordinacion_tecnica;
                    result = new T_MAE_TIPO_NOTIFICACION_DSA_LN().prd_update_tipo_notificacion(objData);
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
