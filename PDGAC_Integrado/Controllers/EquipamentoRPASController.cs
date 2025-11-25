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
    public class EquipamentoRPASController : Controller
    {
        //
        // GET: /EquipamentoRPAS/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_MAE_EQUIPAMENTO_RPAS o_MAE_EQUIPAMENTO_RPAS = new T_MAE_EQUIPAMENTO_RPAS();

            return View(o_MAE_EQUIPAMENTO_RPAS);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEquipamento(string objDescripcion, int page = 0, int pageSize = 10)
        {
            List<T_MAE_EQUIPAMENTO_RPAS> l_MAE_EQUIPAMENTO_RPAS = new T_MAE_EQUIPAMENTO_RPAS_LN().PRD_PAG_EQUIPAMENTO_RPAS(objDescripcion, page, pageSize);

            pageSize = l_MAE_EQUIPAMENTO_RPAS.Count == 0 ? 0 : l_MAE_EQUIPAMENTO_RPAS[0].TotalVirtual;

            return Json(new { l_MAE_EQUIPAMENTO_RPAS = l_MAE_EQUIPAMENTO_RPAS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Equipamento(string Index = "")
        {
            T_MAE_EQUIPAMENTO_RPAS o_MAE_EQUIPAMENTO_RPAS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_MAE_EQUIPAMENTO_RPAS = new T_MAE_EQUIPAMENTO_RPAS();
                o_MAE_EQUIPAMENTO_RPAS.XID_EQUIPAMENTO_RPAS = Index;
                o_MAE_EQUIPAMENTO_RPAS.FLG_ESTADO = true;
            }
            else
            {
                o_MAE_EQUIPAMENTO_RPAS = new T_MAE_EQUIPAMENTO_RPAS();
                o_MAE_EQUIPAMENTO_RPAS.XID_EQUIPAMENTO_RPAS = Index;
                o_MAE_EQUIPAMENTO_RPAS = new T_MAE_EQUIPAMENTO_RPAS_LN().PRD_DET_EQUIPAMENTO_RPAS(o_MAE_EQUIPAMENTO_RPAS);

            }

            return PartialView("_Equipamento", o_MAE_EQUIPAMENTO_RPAS);
        }

        public bool ValidaSave(T_MAE_EQUIPAMENTO_RPAS objEquipamento)
        {
            ModelState.Clear();
            //declaramos las variables
            string descripcion = objEquipamento.DESCRIPCION;

            //evaluamos mensajes de dsalida segun Condicion
            if (descripcion == null)
            {
                ModelState.AddModelError("DESCRIPCION", "Debe Ingresar una Descripcion");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveEquipamento(T_MAE_EQUIPAMENTO_RPAS objEquipamento)
        {

            var valido = ValidaSave(objEquipamento);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objEquipamento.FEC_REG = DateTime.Now;
                    objEquipamento.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objEquipamento.XID_EQUIPAMENTO_RPAS).Trim().Equals(string.Empty))
                    {
                        objEquipamento.FEC_REG = Variables.FechaHoy;
                        objEquipamento.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objEquipamento.FLG_ESTADO = true;
                        objEquipamento.FLG_ACTIVO = true;
                        result = new T_MAE_EQUIPAMENTO_RPAS_LN().PRD_INSERTA_EQUIPAMENTO_RPAS(objEquipamento);
                    }
                    else
                    {
                        objEquipamento.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objEquipamento.FEC_ACT = Variables.FechaHoy;
                        result = new T_MAE_EQUIPAMENTO_RPAS_LN().PRD_ACTUALIZA_EQUIPAMENTO_RPAS(objEquipamento);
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
