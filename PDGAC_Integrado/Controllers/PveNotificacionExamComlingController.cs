using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    [UserSystem]
    public class PveNotificacionExamComlingController : baseController
    {
        //
        // GET: /PveNotificacionExamComling/

        [HttpGet]
        public ActionResult Index()
        {
            T_GENM_NOTIFICACION_EXAMEN_PVE o_notifica = new T_GENM_NOTIFICACION_EXAMEN_PVE();
            o_notifica = new T_GENM_NOTIFICACION_EXAMEN_PVE_LN().prd_Get_Notifica_Examen_Pve();

            return View(o_notifica);
        }
        
        [HttpPost]
        
        public ActionResult AjaxSaveNotificacionExamComlingPve(T_GENM_NOTIFICACION_EXAMEN_PVE objData)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (ModelState.IsValid)
                {
                    objData.ID_NOTIFICACION_EXAMEN_PVE = DataUtil.NullString(objData.XID_NOTIFICACION_EXAMEN_PVE).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objData.XID_NOTIFICACION_EXAMEN_PVE, VariablesWeb.AuthKey));
                    objData.FEC_REG = Variables.FechaHoy;
                    objData.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    result = new T_GENM_NOTIFICACION_EXAMEN_PVE_LN().prd_Insert_Notifica_Examen_Pve(objData);
                    

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());

                        return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = false, Errors = Utiles.GetErrorsFromModelState(ModelState) }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
