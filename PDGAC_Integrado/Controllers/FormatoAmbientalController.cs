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
    public class FormatoAmbientalController : baseController
    {
        //
        // GET: /FormatoAmbiental/

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_FORMATO_AMBIENTAL o_Formato = new T_GENM_FORMATO_AMBIENTAL();
            return View(o_Formato);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult PageFormatoAmbiental(string CODIGO, int page = 0, int pageSize = 10)
        {
            List<T_GENM_FORMATO_AMBIENTAL> l_Formato = new T_GENM_FORMATO_AMBIENTAL_LN().prd_pag_formato_ambiental(CODIGO, page, pageSize);

            pageSize = l_Formato.Count == 0 ? 0 : l_Formato[0].TotalVirtual;

            return Json(new { l_Formato = l_Formato, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult Formato(string Index = "")
        {
            T_GENM_FORMATO_AMBIENTAL o_Formato = null;
                        
            //List<int> l_tipo_Actividad = new List<int>();
            //l_tipo_Actividad.Add((int)EnumTipoActividad.Id_Programada);
            //l_tipo_Actividad.Add((int)EnumTipoActividad.Id_NoProgramada);
            //l_tipo_Actividad.Add((int)EnumTipoActividad.Id_Complementaria);

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Formato = new T_GENM_FORMATO_AMBIENTAL();
                o_Formato.l_T_MAE_TIPO_FORMATO_AMBIENTAL = new T_MAE_TIPO_FORMATO_AMBIENTAL_LN().prd_get_tipo_formato();
                o_Formato.XID_FORMATO_AMBIENTAL = Index;
                o_Formato.FLG_ESTADO = true;
            }
            else
            {
                o_Formato = new T_GENM_FORMATO_AMBIENTAL();
                o_Formato.XID_FORMATO_AMBIENTAL = Index;
                o_Formato = new T_GENM_FORMATO_AMBIENTAL_LN().prd_detalle_formato(Index);
                o_Formato.l_T_MAE_TIPO_FORMATO_AMBIENTAL = new T_MAE_TIPO_FORMATO_AMBIENTAL_LN().prd_get_tipo_formato();
            }

            return PartialView(o_Formato);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveFormato(T_GENM_FORMATO_AMBIENTAL objFormato)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objFormato.FEC_REG = DateTime.Now;
                objFormato.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objFormato.XID_FORMATO_AMBIENTAL).Trim().Equals(string.Empty))
                {
                    objFormato.FEC_REG = Variables.FechaHoy;
                    objFormato.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_FORMATO_AMBIENTAL_LN().prd_inserta_formato(objFormato);
                }
                else
                {
                    objFormato.FEC_ACT = Variables.FechaHoy;
                    objFormato.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_FORMATO_AMBIENTAL_LN().prd_actualiza_formato(objFormato);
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

        [UserSystem]
        public ActionResult RevisionFormato(string Index = "")
        {
            T_GENM_FORMATO_AMBIENTAL o_Formato = null;
                        
            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Formato = new T_GENM_FORMATO_AMBIENTAL();
                o_Formato.XID_FORMATO_AMBIENTAL = Index;
                o_Formato = new T_GENM_FORMATO_AMBIENTAL_LN().prd_detalle_formato(Index);
                o_Formato.l_T_MAE_TIPO_FORMATO_AMBIENTAL = new T_MAE_TIPO_FORMATO_AMBIENTAL_LN().prd_get_tipo_formato();
                o_Formato.REVISION = o_Formato.REVISION + 1;
                o_Formato.FLG_ESTADO = true;
            }

            return PartialView(o_Formato);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveFormatoRev(T_GENM_FORMATO_AMBIENTAL objFormato)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objFormato.FEC_REG = DateTime.Now;
                objFormato.FEC_ACT = DateTime.Now;

                if (!DataUtil.NullString(objFormato.XID_FORMATO_AMBIENTAL).Trim().Equals(string.Empty))
                {
                    objFormato.FEC_REG = Variables.FechaHoy;
                    objFormato.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_FORMATO_AMBIENTAL_LN().prd_inserta_rev_formato(objFormato);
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
