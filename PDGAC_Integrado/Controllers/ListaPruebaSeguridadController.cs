using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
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
    public class ListaPruebaSeguridadController : baseController
    {
        //
        // GET: /ListaPruebaSeguridad/
        
        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_LISTA_PRUEBA_SEGURIDAD o_Lista = new T_GENM_LISTA_PRUEBA_SEGURIDAD();

            return View(o_Lista);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult PageListaPruebaSeguridad(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

            List<T_GENM_LISTA_PRUEBA_SEGURIDAD> l_Lista_Prueba_Seguridad = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_pag_lista_verificacion(DESCRIPCION, Id_Coordinacion_Tecnica, page, pageSize);

            pageSize = l_Lista_Prueba_Seguridad.Count == 0 ? 0 : l_Lista_Prueba_Seguridad[0].TotalVirtual;

            return Json(new { l_Lista_Prueba_Seguridad = l_Lista_Prueba_Seguridad, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult ListaPruebaSeguridad(string Index = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

            T_GENM_LISTA_PRUEBA_SEGURIDAD o_Lista_Prueba = null;
                        
            
            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Lista_Prueba = new T_GENM_LISTA_PRUEBA_SEGURIDAD();
                o_Lista_Prueba.XID_LISTA_PRUEBA_SEGURIDAD = Index;
                o_Lista_Prueba.l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_select_giro();
                o_Lista_Prueba.l_T_MAE_TIPO_PRUEBA_SEGURIDAD = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();
                o_Lista_Prueba.l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                o_Lista_Prueba.FLG_ESTADO = true;
            }
            else
            {
                o_Lista_Prueba = new T_GENM_LISTA_PRUEBA_SEGURIDAD();
                o_Lista_Prueba.XID_LISTA_PRUEBA_SEGURIDAD = Index;
                o_Lista_Prueba = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_detalle_lista_ps(o_Lista_Prueba, Id_Coordinacion_Tecnica);
            }

            return PartialView(o_Lista_Prueba);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveListaPS(T_GENM_LISTA_PRUEBA_SEGURIDAD objListaPS)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

                objListaPS.FEC_REG = DateTime.Now;
                objListaPS.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objListaPS.XID_LISTA_PRUEBA_SEGURIDAD).Trim().Equals(string.Empty))
                {
                    objListaPS.FEC_REG = Variables.FechaHoy;
                    objListaPS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objListaPS.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                    result = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_inserta_lista_ps(objListaPS);
                }
                else
                {
                    objListaPS.FEC_ACT = Variables.FechaHoy;
                    objListaPS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objListaPS.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                    result = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_update_lista_ps(objListaPS);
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
        public ActionResult ListaRevision(string Index = "")
        {
            T_GENM_LISTA_PRUEBA_SEGURIDAD o_Lista_Prueba = null;


            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_Lista_Prueba = new T_GENM_LISTA_PRUEBA_SEGURIDAD();
                o_Lista_Prueba.XID_LISTA_PRUEBA_SEGURIDAD = Index;
                o_Lista_Prueba = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_get_lista_ps(o_Lista_Prueba);


                o_Lista_Prueba.XID_LISTA_PRUEBA_SEGURIDAD = Index;
                o_Lista_Prueba.REVISION = o_Lista_Prueba.REVISION + 1;
                o_Lista_Prueba.l_T_GENM_GIRO = new T_GENM_GIRO_LN().prd_select_giro();
                o_Lista_Prueba.l_T_MAE_TIPO_PRUEBA_SEGURIDAD = new List<T_MAE_TIPO_PRUEBA_SEGURIDAD>();
                o_Lista_Prueba.l_T_GENM_HABILITACION = new List<T_GENM_HABILITACION>();
                o_Lista_Prueba.FLG_ESTADO = true;
            }

            return PartialView(o_Lista_Prueba);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveRevisionPS(T_GENM_LISTA_PRUEBA_SEGURIDAD objListaPS)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

                objListaPS.FEC_REG = DateTime.Now;
                objListaPS.FEC_ACT = DateTime.Now;

                if (!DataUtil.NullString(objListaPS.XID_LISTA_PRUEBA_SEGURIDAD).Trim().Equals(string.Empty))
                {
                    objListaPS.FEC_REG = Variables.FechaHoy;
                    objListaPS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objListaPS.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;
                    result = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_inserta_revision_ps(objListaPS);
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
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetListaFiltros(string Id_Giro = "0")
        {
            try
            {
                T_GENM_LISTA_PRUEBA_SEGURIDAD o_Lista = new T_GENM_LISTA_PRUEBA_SEGURIDAD();
                o_Lista.XID_GIRO = Id_Giro;

                o_Lista = new T_GENM_LISTA_PRUEBA_SEGURIDAD_LN().prd_get_filtro_x_giro(o_Lista);

                return Json(new
                {
                    rpta = true,
                    o_Lista = o_Lista
                });

            }
            catch (Exception e)
            {
                return Json(new
                {
                    rpta = false,
                    data = e.Message,
                }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
