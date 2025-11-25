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
    public class TipoNaturalezaVueloController : baseController
    {
        //
        // GET: /TipoNaturalezaVuelo/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_NATURALEZA_VUELO o_Naturaleza = new T_MAE_NATURALEZA_VUELO();
            return View(o_Naturaleza);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaNaturaleza(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            List<T_MAE_NATURALEZA_VUELO> l_Lista_Naturaleza = new T_MAE_NATURALEZA_VUELO_LN().prd_pag_lista_natu_vuelo(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Naturaleza.Count == 0 ? 0 : l_Lista_Naturaleza[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Naturaleza, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult NaturalezaVuelo(string Index = "")
        {
            T_MAE_NATURALEZA_VUELO o_NaturalezaVuelo = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_NaturalezaVuelo = new T_MAE_NATURALEZA_VUELO();
                o_NaturalezaVuelo.XID_NATURALEZA_VUELO = Index;
                o_NaturalezaVuelo.FLG_ESTADO = true;
            }
            else
            {
                o_NaturalezaVuelo = new T_MAE_NATURALEZA_VUELO();
                o_NaturalezaVuelo.XID_NATURALEZA_VUELO = Index;
                o_NaturalezaVuelo = new T_MAE_NATURALEZA_VUELO_LN().prd_detalle_natu_vuelo(o_NaturalezaVuelo);
            }

            return PartialView(o_NaturalezaVuelo);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveNaturaleza(T_MAE_NATURALEZA_VUELO objNaturaleza)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objNaturaleza.FEC_REG = DateTime.Now;
                objNaturaleza.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objNaturaleza.XID_NATURALEZA_VUELO).Trim().Equals(string.Empty))
                {
                    objNaturaleza.FEC_REG = Variables.FechaHoy;
                    objNaturaleza.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_NATURALEZA_VUELO_LN().prd_inserta_natu_vuelo(objNaturaleza);
                }
                else
                {
                    objNaturaleza.FEC_ACT = Variables.FechaHoy;
                    objNaturaleza.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_NATURALEZA_VUELO_LN().prd_actualiza_natu_vuelo(objNaturaleza);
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
