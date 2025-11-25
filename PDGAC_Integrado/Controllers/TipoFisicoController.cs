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

namespace PDGAC_Integrado.Controllers.Base
{
    public class TipoFisicoController : Controller
    {
        //
        // GET: /TipoFisico/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoFisico(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_FISICO> l_MAE_TIPO_FISICO = new T_MAE_TIPO_FISICO_LN().prd_sel_pag_tipo_fisico(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_FISICO.Count == 0 ? 0 : l_MAE_TIPO_FISICO[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_FISICO = l_MAE_TIPO_FISICO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoFisico(string Index = "")
        {
            T_MAE_TIPO_FISICO o_MAE_TIPO_FISCO = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_FISCO = new T_MAE_TIPO_FISICO();
                o_MAE_TIPO_FISCO.XID_TIPO_FISICO = Index;
                o_MAE_TIPO_FISCO.FLG_ESTADO = true;
                o_MAE_TIPO_FISCO.FLG_EDITAR = true;
            }
            else
            {
                o_MAE_TIPO_FISCO = new T_MAE_TIPO_FISICO();
                o_MAE_TIPO_FISCO.XID_TIPO_FISICO = Index;
                o_MAE_TIPO_FISCO = new T_MAE_TIPO_FISICO_LN().prd_det_Tipo_Fisico(o_MAE_TIPO_FISCO);

            }

            return PartialView("_EditarTipoFisico", o_MAE_TIPO_FISCO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoFisico(T_MAE_TIPO_FISICO objTipoFisico)
        {
              
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
                try
                {
                    objTipoFisico.FEC_REG = DateTime.Now;
                    objTipoFisico.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objTipoFisico.XID_TIPO_FISICO).Trim().Equals(string.Empty))
                    {
                        objTipoFisico.FEC_REG = Variables.FechaHoy;
                        objTipoFisico.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipoFisico.FLG_ESTADO = true;
                        result = new T_MAE_TIPO_FISICO_LN().prd_inserta_Tipo_Fisico(objTipoFisico);
                    }
                    else
                    {
                        objTipoFisico.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipoFisico.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_TIPO_FISICO_LN().prd_actualiza_color_cabello(objTipoFisico);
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
