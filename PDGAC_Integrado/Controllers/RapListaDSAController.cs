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
    public class RapListaDSAController : baseController
    {
        //
        // GET: /RapListaDSA/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_RAP_LISTA_DSA o_Rap_Lista = new T_GENM_RAP_LISTA_DSA();
            return View(o_Rap_Lista);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaRap(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            List<T_GENM_RAP_LISTA_DSA> l_Lista_Rap = new T_GENM_RAP_LISTA_DSA_LN().prd_pag_lista_rap(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Rap.Count == 0 ? 0 : l_Lista_Rap[0].TotalVirtual;

            return Json(new { l_Lista_Rap = l_Lista_Rap, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult RapDSA(string Index = "")
        {
            T_GENM_RAP_LISTA_DSA o_Rap = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Rap = new T_GENM_RAP_LISTA_DSA();
                o_Rap.XID_RAP_LISTA_DSA = Index;
                o_Rap.l_T_MAE_TIPO_SUSTENTO = new T_MAE_TIPO_SUSTENTO_LN().prd_select_tipo_sustento_ds();
                o_Rap.FLG_ESTADO = true;
            }
            else
            {
                o_Rap = new T_GENM_RAP_LISTA_DSA();
                o_Rap.XID_RAP_LISTA_DSA = Index;
                o_Rap = new T_GENM_RAP_LISTA_DSA_LN().prd_detalle_rap_lista(o_Rap);
                o_Rap.l_T_MAE_TIPO_SUSTENTO = new T_MAE_TIPO_SUSTENTO_LN().prd_select_tipo_sustento_ds();
            }

            return PartialView(o_Rap);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRapLista(T_GENM_RAP_LISTA_DSA objRapLista)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objRapLista.FEC_REG = DateTime.Now;
                objRapLista.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objRapLista.XID_RAP_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    objRapLista.FEC_REG = Variables.FechaHoy;
                    objRapLista.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_RAP_LISTA_DSA_LN().prd_inserta_rap_lista(objRapLista);
                }
                else
                {
                    objRapLista.FEC_ACT = Variables.FechaHoy;
                    objRapLista.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GENM_RAP_LISTA_DSA_LN().prd_actualiza_rap_lista(objRapLista);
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
