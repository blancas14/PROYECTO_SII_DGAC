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
    public class ContenedorDSAController : baseController
    {
        //
        // GET: /ContenedorDSA/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_CONTENEDOR_DSA o_Contenedor = new T_MAE_CONTENEDOR_DSA();
            return View(o_Contenedor);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaContenedor(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            List<T_MAE_CONTENEDOR_DSA> l_Lista_Contenedor = new T_MAE_CONTENEDOR_DSA_LN().prd_pag_lista_contenedor(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Contenedor.Count == 0 ? 0 : l_Lista_Contenedor[0].TotalVirtual;

            return Json(new { l_Lista_Contenedor = l_Lista_Contenedor, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult ContenedorDSA(string Index = "")
        {
            T_MAE_CONTENEDOR_DSA o_Contenedor = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Contenedor = new T_MAE_CONTENEDOR_DSA();
                o_Contenedor.XID_CONTENEDOR_DSA = Index;
                o_Contenedor.FLG_ESTADO = true;
            }
            else
            {
                o_Contenedor = new T_MAE_CONTENEDOR_DSA();
                o_Contenedor.XID_CONTENEDOR_DSA = Index;
                o_Contenedor = new T_MAE_CONTENEDOR_DSA_LN().prd_detalle_contenedor(o_Contenedor);
            }

            return PartialView(o_Contenedor);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveContenedor(T_MAE_CONTENEDOR_DSA objContenedor)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objContenedor.FEC_REG = DateTime.Now;
                objContenedor.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objContenedor.XID_CONTENEDOR_DSA).Trim().Equals(string.Empty))
                {
                    objContenedor.FEC_REG = Variables.FechaHoy;
                    objContenedor.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_CONTENEDOR_DSA_LN().prd_inserta_contenedor(objContenedor);
                }
                else
                {
                    objContenedor.FEC_ACT = Variables.FechaHoy;
                    objContenedor.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_CONTENEDOR_DSA_LN().prd_actualiza_contenedor(objContenedor);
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
