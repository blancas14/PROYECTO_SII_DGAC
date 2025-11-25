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
    public class NivelTrabajadorController : Controller
    {
        //
        // GET: /TituloProfesional/

        public ActionResult Index()
        {
            T_GENM_NIVEL_TRABAJADOR o_TGENM_NIVEL_TRABAJADOR = new T_GENM_NIVEL_TRABAJADOR();

            return View(o_TGENM_NIVEL_TRABAJADOR);
        }

        
        [HttpPost]
        public JsonResult Listar_NivelTrabajador(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_NIVEL_TRABAJADOR> l_GENM_NIVEL_TRABAJADOR = new T_GENM_NIVEL_TRABAJADOR_LN().PRD_PAG_TIPO_NIVEL_TRABAJADOR(objDescripcion, page, pageSize);

            pageSize = l_GENM_NIVEL_TRABAJADOR.Count == 0 ? 0 : l_GENM_NIVEL_TRABAJADOR[0].TotalVirtual;

            return Json(new { l_GENM_NIVEL_TRABAJADOR = l_GENM_NIVEL_TRABAJADOR, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult NivelTrabajador(string Index = "")
        {
            T_GENM_NIVEL_TRABAJADOR o_GENM_NIVEL_TRABAJADOR = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_NIVEL_TRABAJADOR = new T_GENM_NIVEL_TRABAJADOR();
                o_GENM_NIVEL_TRABAJADOR.XID_NIVEL_TRABAJADOR = Index;
                o_GENM_NIVEL_TRABAJADOR.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_NIVEL_TRABAJADOR = new T_GENM_NIVEL_TRABAJADOR();
                o_GENM_NIVEL_TRABAJADOR.XID_NIVEL_TRABAJADOR = Index;
                o_GENM_NIVEL_TRABAJADOR = new T_GENM_NIVEL_TRABAJADOR_LN().PRD_DET_NIVEL_TRABAJADOR(o_GENM_NIVEL_TRABAJADOR);

            }

            return PartialView("_NivelTrabajador", o_GENM_NIVEL_TRABAJADOR);
        }

        public bool ValidaSaveNivelTrabajador(T_GENM_NIVEL_TRABAJADOR oNivelTrabajador)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = oNivelTrabajador.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveNivelTrabajador(T_GENM_NIVEL_TRABAJADOR oNivelTrabajador)
        {

            var valido = ValidaSaveNivelTrabajador(oNivelTrabajador);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    oNivelTrabajador.FEC_REG = DateTime.Now;
                    oNivelTrabajador.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(oNivelTrabajador.XID_NIVEL_TRABAJADOR).Trim().Equals(string.Empty))
                    {
                        oNivelTrabajador.FEC_REG = Variables.FechaHoy;
                        oNivelTrabajador.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oNivelTrabajador.FLG_ESTADO = true;
                        result = new T_GENM_NIVEL_TRABAJADOR_LN().PRD_INSERT_NIVEL_TRABAJADOR(oNivelTrabajador);
                    }
                    else
                    {
                        oNivelTrabajador.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        oNivelTrabajador.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_NIVEL_TRABAJADOR_LN().PRD_UPDATE_NIVEL_TRABAJADOR(oNivelTrabajador);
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
