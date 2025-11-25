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
    public class DocumentacionRPASController : Controller
    {
        //
        // GET: /DocumentacionRPAS/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_DOCUMENTACION_RPAS o_GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS();

            return View(o_GENM_DOCUMENTACION_RPAS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDocumento(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_GENM_DOCUMENTACION_RPAS> l_GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS_LN().PRD_PAGINA_DOCUMENTACION_RPAS(objDescripcion, page, pageSize);

            pageSize = l_GENM_DOCUMENTACION_RPAS.Count == 0 ? 0 : l_GENM_DOCUMENTACION_RPAS[0].TotalVirtual;

            return Json(new { l_DOCUMENTACION = l_GENM_DOCUMENTACION_RPAS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Documentacion(string Index = "")
        {
            T_GENM_DOCUMENTACION_RPAS o_GENM_DOCUMENTACION_RPAS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS();
                o_GENM_DOCUMENTACION_RPAS.XID_DOCUMENTACION = Index;
                o_GENM_DOCUMENTACION_RPAS.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS();
                o_GENM_DOCUMENTACION_RPAS.XID_DOCUMENTACION = Index;
                o_GENM_DOCUMENTACION_RPAS = new T_GENM_DOCUMENTACION_RPAS_LN().PRD_DET_DOCUMENTACION_RPAS(o_GENM_DOCUMENTACION_RPAS);

            }

            return PartialView("_Documentacion", o_GENM_DOCUMENTACION_RPAS);
        }

        public bool ValidaSave(T_GENM_DOCUMENTACION_RPAS objDocumentacion)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objDocumentacion.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveRequisito(T_GENM_DOCUMENTACION_RPAS objDocumentacion)
        {

            var valido = ValidaSave(objDocumentacion);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objDocumentacion.FEC_REG = DateTime.Now;
                    objDocumentacion.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objDocumentacion.XID_DOCUMENTACION).Trim().Equals(string.Empty))
                    {
                        objDocumentacion.FEC_REG = Variables.FechaHoy;
                        objDocumentacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDocumentacion.FLG_ESTADO = true;
                        objDocumentacion.FLG_ACTIVO = true;
                        result = new T_GENM_DOCUMENTACION_RPAS_LN().PRD_INSERTA_DOCUMENTACION_RPAS(objDocumentacion);
                    }
                    else
                    {
                        objDocumentacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objDocumentacion.FEC_ACT = Variables.FechaHoy;
                        result = new T_GENM_DOCUMENTACION_RPAS_LN().PRD_ACTUALIZA_DOCUMENTACION_RPAS(objDocumentacion);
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
