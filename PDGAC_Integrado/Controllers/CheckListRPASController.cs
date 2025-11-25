using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class CheckListRPASController : Controller
    {
        //
        // GET: /CheckListRPAS/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_FORMATO_LISTA_EVA_RPAS o_GENM_FORMATO = new T_GENM_FORMATO_LISTA_EVA_RPAS();

            return View(o_GENM_FORMATO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarFormato(string Codigo, string Ntc, int page = 0, int pageSize = 10)
        {
            List<T_GENM_FORMATO_LISTA_EVA_RPAS> l_GENM_FORMATO_LISTA = new T_GENM_FORMATO_LISTA_EVA_RPAS_LN().PRD_PAG_FORMATO_LISTA_RPAS(Codigo, Ntc, page, pageSize);

            pageSize = l_GENM_FORMATO_LISTA.Count == 0 ? 0 : l_GENM_FORMATO_LISTA[0].TotalVirtual;

            return Json(new { l_GENM_FORMATO_LISTA = l_GENM_FORMATO_LISTA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult Formato(string Index = "")
        {
            T_GENM_FORMATO_LISTA_EVA_RPAS oGENM_FORMATO_LISTA_EVA_RPAS = null;


            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                oGENM_FORMATO_LISTA_EVA_RPAS = new T_GENM_FORMATO_LISTA_EVA_RPAS();
                oGENM_FORMATO_LISTA_EVA_RPAS.XID_FORMATO_LISTA = Index;
                oGENM_FORMATO_LISTA_EVA_RPAS.FLG_ESTADO = true;
                oGENM_FORMATO_LISTA_EVA_RPAS.FLG_ACTIVO = true;
                oGENM_FORMATO_LISTA_EVA_RPAS.FEC_APRUEBA = null;//DateTime.Now;
            }
            else
            {
                oGENM_FORMATO_LISTA_EVA_RPAS = new T_GENM_FORMATO_LISTA_EVA_RPAS();
                oGENM_FORMATO_LISTA_EVA_RPAS.XID_FORMATO_LISTA = Index;
                oGENM_FORMATO_LISTA_EVA_RPAS = new T_GENM_FORMATO_LISTA_EVA_RPAS_LN().PRD_DET_FORMATO_LISTA(oGENM_FORMATO_LISTA_EVA_RPAS);

            }

            return PartialView("_Formato", oGENM_FORMATO_LISTA_EVA_RPAS);
        }

        public bool ValidaSaveFormato(T_GENM_FORMATO_LISTA_EVA_RPAS oFormato)
        {
            ModelState.Clear();

            //evaluamos mensajes de dsalida segun Condicion
            if (oFormato.CODIGO == null)
            {
                ModelState.AddModelError("CODIGO", "Debe Ingresar el codigo");
            }
            if (oFormato.NTC == null)
            {
                ModelState.AddModelError("NTC", "Debe Ingresar la NTC");
            }
            if (oFormato.FEC_APRUEBA == null)
            {
                ModelState.AddModelError("FEC_APRUEBA", "Debe Ingresar la fecha de aprobación");
            }

            return ModelState.IsValid;
        }

        public JsonResult SaveFormato(T_GENM_FORMATO_LISTA_EVA_RPAS objFormato)
        {

            var valido = ValidaSaveFormato(objFormato);

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            if (valido)
            {
                try
                {
                    objFormato.FEC_REG = DateTime.Now;
                    objFormato.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objFormato.XID_FORMATO_LISTA).Trim().Equals(string.Empty))
                    {
                        objFormato.FEC_REG = Variables.FechaHoy;
                        objFormato.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objFormato.FLG_ESTADO = true;
                        objFormato.FLG_ACTIVO = true;
                        result = new T_GENM_FORMATO_LISTA_EVA_RPAS_LN().PRD_INSERT_FORMATO_LISTA(objFormato);
                    }
                    else
                    {
                        objFormato.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objFormato.FEC_ACT = Variables.FechaHoy;
                        objFormato.FLG_ESTADO = true;
                        objFormato.FLG_ACTIVO = true;
                        result = new T_GENM_FORMATO_LISTA_EVA_RPAS_LN().PRD_ACTUALIZA_FORMATO_LISTA(objFormato);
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


        [UserSystemAttribute]
        public ActionResult ListaValidacion(string Index = "")
        {
            T_GEND_ITEM_LISTA_EVA_RPAS o_ListaItem = new T_GEND_ITEM_LISTA_EVA_RPAS();
            o_ListaItem.XID_FORMATO_LISTA = Index;

            ViewBag.FlgActivo = new T_GENM_FORMATO_LISTA_EVA_RPAS_LN().PRD_DET_FORMATO_LISTA(new T_GENM_FORMATO_LISTA_EVA_RPAS() { XID_FORMATO_LISTA = o_ListaItem.XID_FORMATO_LISTA}).FLG_ACTIVO;
            return PartialView("_ListaValidacion", o_ListaItem);
        }

        [UserSystemAttribute]
        public JsonResult ListaItemEvaluacion(string XID_FORMATO_LISTA)
        {
            List<T_GEND_ITEM_LISTA_EVA_RPAS> l_GEND_ITEM_LISTA_EVA_RPA = new List<T_GEND_ITEM_LISTA_EVA_RPAS>();

            try
            {
                l_GEND_ITEM_LISTA_EVA_RPA = new T_GEND_ITEM_LISTA_EVA_RPAS_LN().PRD_SELECT_ITEM_BY_FORMATO(XID_FORMATO_LISTA);
            }
            catch (Exception)
            {
                l_GEND_ITEM_LISTA_EVA_RPA = null;
            }

            return Json(new { L_GEND_ITEM = l_GEND_ITEM_LISTA_EVA_RPA }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveLista(string XID_HFORMATO_LISTA, List<T_GEND_ITEM_LISTA_EVA_RPAS> lItem)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string _message = string.Empty;

            try
            {
                T_GEND_ITEM_LISTA_EVA_RPAS objItem = new T_GEND_ITEM_LISTA_EVA_RPAS();

                objItem.FEC_REG = DateTime.Now;
                objItem.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objItem.XID_FORMATO_LISTA = XID_HFORMATO_LISTA;
                //SERIALIZAMOS LAS LISTAS
                var xEleItem = new XElement("EmptyElement");

                if (xEleItem != null)
                {
                    if (lItem.Count() > 0)
                        xEleItem = new XElement("ROW",
                                   from Item in lItem
                                   select new XElement("T_GEND_ITEM_LISTA_EVA_RPAS",
                                       new XElement("ID_ITEM_LISTA_EVA_RPAS", DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Item.XID_ITEM_LISTA_EVA_RPAS, VariablesWeb.AuthKey))),
                                       new XElement("ID_FORMATO_LISTA", DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Item.XID_FORMATO_LISTA, VariablesWeb.AuthKey))),
                                       new XElement("ID_ITEM_ORIGEN_LISTA_EVA",DataUtil.ObjectToInt32(CShrapEncryption.DecryptString(Item.XID_ITEM_ORIGEN_LISTA_EVA, VariablesWeb.AuthKey))),
                                       new XElement("ITEM", DataUtil.NullString(Item.ITEM)),
                                       new XElement("NORMA", DataUtil.NullString(Item.NORMA)),
                                       new XElement("DETALLE", DataUtil.NullString(Item.DETALLE)),
                                       new XElement("FLG_CALIFICACION", Convert.ToInt16(Item.FLG_CALIFICACION).ToString()),
                                       new XElement("ORDEN", DataUtil.ObjectToInt32(Item.ORDEN))
                                     ));
                }


                result = new T_GEND_ITEM_LISTA_EVA_RPAS_LN().PRD_INSERT_LISTA_VERIFICACION_RPAS(objItem, xEleItem);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    _message = result["message"].ToString();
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
                message = _message
            }, JsonRequestBehavior.AllowGet);
        }


    }
}
