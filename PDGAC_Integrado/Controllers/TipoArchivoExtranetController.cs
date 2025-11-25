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
    public class TipoArchivoExtranetController : baseController
    {
        //
        // GET: /TipoArchivoExtranet/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_TIPO_ARCHIVO_EXTRANET o_T_MAE_TIPO_ARCHIVO_EXTRANET = new T_MAE_TIPO_ARCHIVO_EXTRANET();
            return View(o_T_MAE_TIPO_ARCHIVO_EXTRANET);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarTipoArchivo(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_TIPO_ARCHIVO_EXTRANET> l_MAE_TIPO_ARCHIVO = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_pag_tipo_archivo(objDescripcion, page, pageSize);

            pageSize = l_MAE_TIPO_ARCHIVO.Count == 0 ? 0 : l_MAE_TIPO_ARCHIVO[0].TotalVirtual;

            return Json(new { l_MAE_TIPO_ARCHIVO = l_MAE_TIPO_ARCHIVO, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult TipoArchivoExtranet(string Index = "")
        {
            T_MAE_TIPO_ARCHIVO_EXTRANET o_MAE_TIPO_ARCHIVO = null;

            

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_TIPO_ARCHIVO = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                o_MAE_TIPO_ARCHIVO.XID_TIPO_ARCHIVO_EXTRANET = Index;
                o_MAE_TIPO_ARCHIVO.T_Mae_Tipo_Archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.ID_ARCHIVO_ORIGEN == 0).ToList();
                
                o_MAE_TIPO_ARCHIVO.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_TIPO_ARCHIVO = new T_MAE_TIPO_ARCHIVO_EXTRANET();
                o_MAE_TIPO_ARCHIVO.XID_TIPO_ARCHIVO_EXTRANET = Index;                
                o_MAE_TIPO_ARCHIVO = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_get_tip_archivo_ext(o_MAE_TIPO_ARCHIVO);
                o_MAE_TIPO_ARCHIVO.T_Mae_Tipo_Archivo = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_sel_tip_archivo_ext().Where(p => p.ID_ARCHIVO_ORIGEN == 0).ToList();

            }

            return PartialView("TipoArchivoExtranet", o_MAE_TIPO_ARCHIVO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveTipoArchivo(T_MAE_TIPO_ARCHIVO_EXTRANET objTipoArchivoExtranet)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {


                objTipoArchivoExtranet.FEC_REG = DateTime.Now;
                objTipoArchivoExtranet.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objTipoArchivoExtranet.XID_TIPO_ARCHIVO_EXTRANET).Trim().Equals(string.Empty))
                {

                    foreach (string obj in objTipoArchivoExtranet.XID_TIPO_ARCHIVO.Split(','))
                    {
                        objTipoArchivoExtranet.FEC_REG = Variables.FechaHoy;
                        objTipoArchivoExtranet.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTipoArchivoExtranet.ID_ARCHIVO_ORIGEN = Convert.ToInt32(obj);
                        result = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_inserta_tip_archivo_ext(objTipoArchivoExtranet);
                    }
                    
                }
                else
                {
                    objTipoArchivoExtranet.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTipoArchivoExtranet.FEC_ACT = Variables.FechaHoy;
                    objTipoArchivoExtranet.ID_ARCHIVO_ORIGEN = Convert.ToInt32(objTipoArchivoExtranet.XID_TIPO_ARCHIVO);
                    result = new T_MAE_TIPO_ARCHIVO_EXTRANET_LN().prd_update_tip_archivo_ext(objTipoArchivoExtranet);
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
