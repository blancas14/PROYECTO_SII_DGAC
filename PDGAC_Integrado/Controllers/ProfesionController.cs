using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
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
    [UserSystemAttribute]
    public class ProfesionController : Controller
    {
        public ActionResult Index()
        {
            T_GENM_PROFESION o_T_GENM_PROFESION = new T_GENM_PROFESION();

            return View(o_T_GENM_PROFESION);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult Listar_Profesion(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PROFESION> l_GENM_PROFESION = new T_GENM_PROFESION_LN().PRD_PAG_PROFESION_CONTRATO(objDescripcion, page, pageSize);

            pageSize = l_GENM_PROFESION.Count == 0 ? 0 : l_GENM_PROFESION[0].TotalVirtual;

            return Json(new { l_GENM_PROFESION = l_GENM_PROFESION, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Profesion(string Index = "")
        {
            T_GENM_PROFESION o_GENM_PROFESION = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_PROFESION = new T_GENM_PROFESION();
                o_GENM_PROFESION.XID_PROFESION = Index;
                o_GENM_PROFESION.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_PROFESION = new T_GENM_PROFESION();
                o_GENM_PROFESION.XID_PROFESION = Index;
                o_GENM_PROFESION = new T_GENM_PROFESION_LN().PRD_DET_TIPO_PROFESION(o_GENM_PROFESION);

            }

            return PartialView("_Profesion", o_GENM_PROFESION);
        }

        public bool ValidaSaveProfesion(T_GENM_PROFESION oProfesion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oProfesion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveProfesion(T_GENM_PROFESION oProfesion)
        {

            var valido = ValidaSaveProfesion(oProfesion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oProfesion.FEC_REG = DateTime.Now;
                    oProfesion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oProfesion.XID_PROFESION).Trim().Equals(string.Empty))
                    {
                        oProfesion.FEC_REG = Variables.FechaHoy;
                        oProfesion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oProfesion.FLG_ESTADO = true;
                        result = new T_GENM_PROFESION_LN().PRD_INSERT_PROFESION(oProfesion);
                    }
                    else
                    {
                        oProfesion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oProfesion.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_PROFESION_LN().PRD_UPDATE_PROFESION(oProfesion);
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
