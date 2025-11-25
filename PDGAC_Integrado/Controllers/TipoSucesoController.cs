using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class TipoSucesoController : baseController
    {

        [UserSystemAttribute]
        public ActionResult IndexAga()
        {
            T_MAE_TITULO_SUCESO_NO o_Titulo = new T_MAE_TITULO_SUCESO_NO();
            o_Titulo.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
            o_Titulo.l_T_MAE_TITULO_SUCESO_NO = new T_MAE_TITULO_SUCESO_NO_LN().prd_listar_tipo_suceso(o_Titulo.ID_TIPO_SUCESO_NO, 0);

            return View(o_Titulo);

        }

        [UserSystem]
        public ActionResult Arbol(T_MAE_TITULO_SUCESO_NO o_T_MAE_TITULO_SUCESO_NO)
        {
            o_T_MAE_TITULO_SUCESO_NO.ID_TIPO_SUCESO_NO = (int)EnumNotificacionObligatoria.NO_TIPO_IV;
            o_T_MAE_TITULO_SUCESO_NO.l_T_MAE_TITULO_SUCESO_NO = new T_MAE_TITULO_SUCESO_NO_LN().prd_listar_tipo_suceso(o_T_MAE_TITULO_SUCESO_NO.ID_TIPO_SUCESO_NO, o_T_MAE_TITULO_SUCESO_NO.ID_TITULO_SUCESO_NO);
            o_T_MAE_TITULO_SUCESO_NO.ORDEN = o_T_MAE_TITULO_SUCESO_NO.ORDEN + 1;

            return PartialView("_Arbol", o_T_MAE_TITULO_SUCESO_NO);
        }

        [UserSystem]
        public ActionResult AgregarSuceso(T_MAE_TITULO_SUCESO_NO o_T_MAE_TITULO_SUCESO_NO)
        {
            if (!DataUtil.ObjectToIntTryParse(o_T_MAE_TITULO_SUCESO_NO.ID_TITULO_SUCESO_NO).Equals(0))
            {
                o_T_MAE_TITULO_SUCESO_NO = new T_MAE_TITULO_SUCESO_NO_LN().prd_get_titulo_suceso(o_T_MAE_TITULO_SUCESO_NO);
            }
            return PartialView("AgregarSuceso", o_T_MAE_TITULO_SUCESO_NO);
        }

        [UserSystem]
        public ActionResult AgregarSuceso2(T_MAE_TITULO_SUCESO_NO o_T_MAE_TITULO_SUCESO_NO)
        {
            if (!DataUtil.ObjectToIntTryParse(o_T_MAE_TITULO_SUCESO_NO.FLG_BOTON).Equals(0))
            {
                o_T_MAE_TITULO_SUCESO_NO = new T_MAE_TITULO_SUCESO_NO_LN().prd_get_titulo_suceso(o_T_MAE_TITULO_SUCESO_NO);
            }
            else
            {
                o_T_MAE_TITULO_SUCESO_NO.ID_TITULO_SUCESO_NO = 0;
            }

            o_T_MAE_TITULO_SUCESO_NO.l_T_MAE_CATEGORIA_ADRED = new T_MAE_CATEGORIA_ADRED_LN().prd_listar_categoria_adrep();

            return PartialView("AgregarSuceso2", o_T_MAE_TITULO_SUCESO_NO);
        }

        [UserSystem]
        public ActionResult AgregarSuceso3(T_MAE_TITULO_SUCESO_NO o_T_MAE_TITULO_SUCESO_NO)
        {
            if (!DataUtil.ObjectToIntTryParse(o_T_MAE_TITULO_SUCESO_NO.FLG_BOTON).Equals(0))
            {
                o_T_MAE_TITULO_SUCESO_NO = new T_MAE_TITULO_SUCESO_NO_LN().prd_get_titulo_suceso(o_T_MAE_TITULO_SUCESO_NO);
            }
            else
            {
                o_T_MAE_TITULO_SUCESO_NO.ID_TITULO_SUCESO_NO = 0;
            }

            o_T_MAE_TITULO_SUCESO_NO.l_T_MAE_CATEGORIA_ADRED = new T_MAE_CATEGORIA_ADRED_LN().prd_listar_categoria_adrep();
            o_T_MAE_TITULO_SUCESO_NO.l_T_MAE_EVENTO_SUCESO = new T_MAE_EVENTO_SUCESO_LN().prd_listar_evento_suceso();

            return PartialView("AgregarSuceso3", o_T_MAE_TITULO_SUCESO_NO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAgregarSuceso(T_MAE_TITULO_SUCESO_NO objSuceso)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if (DataUtil.ObjectToIntTryParse(objSuceso.FLG_BOTON).Equals(0))
                {
                    objSuceso.FEC_REG = Variables.FechaHoy;
                    objSuceso.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSuceso.FLG_ESTADO = true;
                    result = new T_MAE_TITULO_SUCESO_NO_LN().prd_agregar_suceso_aga(objSuceso);
                }
                else
                {
                    objSuceso.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objSuceso.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_TITULO_SUCESO_NO_LN().prd_editar_suceso_aga(objSuceso);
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
