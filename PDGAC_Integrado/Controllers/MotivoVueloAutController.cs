using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    public class MotivoVueloAutController : Controller
    {
        //
        // GET: /MotivoVueloAut/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_MOTIVO_VUELO_AUT o_MAE_MOTIVO_VUELO_AUT = new T_MAE_MOTIVO_VUELO_AUT();
            ViewBag.ListaAmbito = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");
            return View(o_MAE_MOTIVO_VUELO_AUT);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAutorizacion(string cbxAmbito = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_AUTORIZACION> l_MAE_TIPO_AUTORIZACION = new List<T_MAE_TIPO_AUTORIZACION>();
            //validamos el ambito 

            try
            {
                l_MAE_TIPO_AUTORIZACION = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(cbxAmbito);

            }
            catch (Exception ex)
            {
                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = !flag,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = flag,
                message = message,
                l_MAE_TIPO_AUTORIZACION = l_MAE_TIPO_AUTORIZACION
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaMotivoPermitoAut(string cbxAmbito, string cbxAutorizacion, string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_MOTIVO_VUELO_AUT> l_MAE_MOTIVO_VUELO_AUT = new T_MAE_MOTIVO_VUELO_AUT_LN().PRD_SEL_PAG_MOTIVO_AUT(cbxAmbito, cbxAutorizacion, objDescripcion, page, pageSize);

            pageSize = l_MAE_MOTIVO_VUELO_AUT.Count == 0 ? 0 : l_MAE_MOTIVO_VUELO_AUT[0].TotalVirtual;

            return Json(new { l_MAE_MOTIVO_VUELO_AUT = l_MAE_MOTIVO_VUELO_AUT, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult MotivoVueloAut(string Index = "", string xid_permiso_ambito="")
        {
            T_MAE_MOTIVO_VUELO_AUT o_MAE_MOTIVO_VUELO_AUT = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_MOTIVO_VUELO_AUT = new T_MAE_MOTIVO_VUELO_AUT();
                o_MAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT = Index;
                o_MAE_MOTIVO_VUELO_AUT.FLG_ESTADO = true;
                o_MAE_MOTIVO_VUELO_AUT.XID_PERMISO_AMBITO = xid_permiso_ambito;
                ViewBag.ListaAutorizacion = new List<T_MAE_TIPO_AUTORIZACION>();
            }
            else
            {
                o_MAE_MOTIVO_VUELO_AUT = new T_MAE_MOTIVO_VUELO_AUT();
                o_MAE_MOTIVO_VUELO_AUT.XID_MOTIVO_VUELO_AUT = Index;
                o_MAE_MOTIVO_VUELO_AUT = new T_MAE_MOTIVO_VUELO_AUT_LN().PRD_MSELEC_MOTIVO_VUELO_AUT(o_MAE_MOTIVO_VUELO_AUT);
                ViewBag.ListaAutorizacion = new T_MAE_TIPO_AUTORIZACION_LN().Prd_Select_Tipo_Autorizacion(o_MAE_MOTIVO_VUELO_AUT.XID_TIPO_AMBITO);
            }

            ViewBag.ListaAmbito = new T_MAE_PV_TIPO_AMBITO_LN().Prd_Lista_Tipo_Ambito("");

            return PartialView("_MotivoVueloAut", o_MAE_MOTIVO_VUELO_AUT);
        }

        private bool ValidaSaveMotivoVuelo(T_MAE_MOTIVO_VUELO_AUT oMotivoVuelo)
        {
            ModelState.Clear();

            
            //evaluamos mensajes de dsalida segun Condicion
            if (DataUtil.NullString(oMotivoVuelo.XID_TIPO_AMBITO).Length==0)
                ModelState.AddModelError("XID_TIPO_AMBITO", "Debe Ingresar el tipo de ambito");

            if (DataUtil.NullString(oMotivoVuelo.XID_TIPO_AUTORIZACION).Length == 0)
                ModelState.AddModelError("XID_TIPO_AUTORIZACION", "Debe Ingresar la autorizacion");

            if (oMotivoVuelo.DESC_ESP_MOTIVO == null)
            {
                ModelState.AddModelError("DESC_ESP_MOTIVO", "Debe Ingresar la descripcion en español");
            }
            if (oMotivoVuelo.DESC_ENG_MOTIVO == null)
            {
                ModelState.AddModelError("DESC_ENG_MOTIVO", "Debe Ingresar la descripcion en ingles");
            }
            return ModelState.IsValid;
        }

        [UserSystemAttribute]
        public JsonResult SaveMotivoVuelo(T_MAE_MOTIVO_VUELO_AUT objMotivoVuelo)
        {

            var valido = ValidaSaveMotivoVuelo(objMotivoVuelo);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objMotivoVuelo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objMotivoVuelo.FEC_REG = Variables.FechaHoy;
                    objMotivoVuelo.FLG_ESTADO = true;
                    objMotivoVuelo.FLG_ACTIVO = true;
                    result = new T_MAE_MOTIVO_VUELO_AUT_LN().PRD_INSERT_MOTIVO_VUELO_AUT(objMotivoVuelo);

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
