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
    public class DimensionIDEController : baseController
    {
        //
        // GET: /Dimensiones/

        public ActionResult Index()
        {
            return View();
        }
        public ActionResult IndexDimension()
        {
            T_MAE_DIMENSION_IDE o_DimensionIde = new T_MAE_DIMENSION_IDE();
            return View(o_DimensionIde);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaDimension(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            List<T_MAE_DIMENSION_IDE> l_Lista_Dimension = new T_MAE_DIMENSION_IDE_LN().prd_pag_lista_dimension(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_Dimension.Count == 0 ? 0 : l_Lista_Dimension[0].TotalVirtual;

            return Json(new { l_Lista_Dimension = l_Lista_Dimension, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult DimensionIDE(string Index = "")
        {
            T_MAE_DIMENSION_IDE o_DimensionIDE = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_DimensionIDE = new T_MAE_DIMENSION_IDE();
                o_DimensionIDE.XID_DIMENSION_IDE = Index;
                o_DimensionIDE.FLG_ESTADO = true;
            }
            else
            {
                o_DimensionIDE = new T_MAE_DIMENSION_IDE();
                o_DimensionIDE.XID_DIMENSION_IDE = Index;
                o_DimensionIDE = new T_MAE_DIMENSION_IDE_LN().prd_detalle_dimension(o_DimensionIDE);                
            }

            return PartialView(o_DimensionIDE);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDimensionIDE(T_MAE_DIMENSION_IDE objDimension)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objDimension.FEC_REG = DateTime.Now;
                objDimension.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDimension.XID_DIMENSION_IDE).Trim().Equals(string.Empty))
                {
                    objDimension.FEC_REG = Variables.FechaHoy;
                    objDimension.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_DIMENSION_IDE_LN().prd_inserta_dimension(objDimension);
                }
                else
                {
                    objDimension.FEC_ACT = Variables.FechaHoy;
                    objDimension.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_DIMENSION_IDE_LN().prd_actualiza_dimension(objDimension);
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

        public ActionResult IndexSubDimension()
        {
            T_MAE_SUBDIMENSION_IDE o_SubDimensionIde = new T_MAE_SUBDIMENSION_IDE();
            return View(o_SubDimensionIde);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaSubDimension(string DESCRIPCION, int page = 0, int pageSize = 10)
        {
            List<T_MAE_SUBDIMENSION_IDE> l_Lista_SubDimension = new T_MAE_SUBDIMENSION_IDE_LN().prd_pag_lista_subdimension(DESCRIPCION, page, pageSize);

            pageSize = l_Lista_SubDimension.Count == 0 ? 0 : l_Lista_SubDimension[0].TotalVirtual;

            return Json(new { l_Lista_SubDimension = l_Lista_SubDimension, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult SubDimensionIDE(string Index = "")
        {
            T_MAE_SUBDIMENSION_IDE o_SubDimensionIDE = null;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_SubDimensionIDE = new T_MAE_SUBDIMENSION_IDE();
                o_SubDimensionIDE.XID_SUBDIMENSION_IDE = Index;
                o_SubDimensionIDE.FLG_ESTADO = true;
            }
            else
            {
                o_SubDimensionIDE = new T_MAE_SUBDIMENSION_IDE();
                o_SubDimensionIDE.XID_SUBDIMENSION_IDE = Index;
                o_SubDimensionIDE = new T_MAE_SUBDIMENSION_IDE_LN().prd_detalle_subdimension(o_SubDimensionIDE);
            }

            return PartialView(o_SubDimensionIDE);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveSubDimensionIDE(T_MAE_SUBDIMENSION_IDE objSubDimension)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objSubDimension.FEC_REG = DateTime.Now;
                objSubDimension.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objSubDimension.XID_SUBDIMENSION_IDE).Trim().Equals(string.Empty))
                {
                    objSubDimension.FEC_REG = Variables.FechaHoy;
                    objSubDimension.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_SUBDIMENSION_IDE_LN().prd_inserta_subdimension(objSubDimension);
                }
                else
                {
                    objSubDimension.FEC_ACT = Variables.FechaHoy;
                    objSubDimension.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_MAE_SUBDIMENSION_IDE_LN().prd_actualiza_subdimension(objSubDimension);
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
        public ActionResult IndexDimSubDimension()
        {
            T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimensionIde = new T_GEND_DIMENSION_SUBDIMENSION();
            //o_DimSubDimensionIde.l_T_MAE_DIMENSION_IDE = new T_MAE_DIMENSION_IDE_LN().prd_select_dimension();

            return View(o_DimSubDimensionIde);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaDimSubDimension(int In_Id_Lista = 0, int In_Id_Dimension = 0, int In_Id_SubDimension = 0, int page = 0, int pageSize = 10)
        {
            List<T_GEND_DIMENSION_SUBDIMENSION> l_Lista_Dimension = new T_GEND_DIMENSION_SUBDIMENSION_LN().prd_pag_lista_dimsubdim(In_Id_Lista, In_Id_Dimension, In_Id_SubDimension, page, pageSize);

            pageSize = l_Lista_Dimension.Count == 0 ? 0 : l_Lista_Dimension[0].TotalVirtual;

            return Json(new { l_Lista_Dimension = l_Lista_Dimension, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult DimSubDimensionIDE(string Index = "")
        {
            T_GEND_DIMENSION_SUBDIMENSION o_DimSubDimensionIDE = null;

            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
            int tipoactividad = (int)EnumTipoActividad.Id_Complementaria;
             

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_DimSubDimensionIDE = new T_GEND_DIMENSION_SUBDIMENSION();
                o_DimSubDimensionIDE.XID_DET_DIMENSION = Index;
                o_DimSubDimensionIDE.FLG_ESTADO = true;
                o_DimSubDimensionIDE.l_T_MAE_DIMENSION_IDE = new T_MAE_DIMENSION_IDE_LN().prd_lista_dimension_ide();
                o_DimSubDimensionIDE.l_T_MAE_SUBDIMENSION_IDE = new T_MAE_SUBDIMENSION_IDE_LN().prd_lista_subdimension_ide();
                o_DimSubDimensionIDE.l_T_GENM_LISTA_VERIFICACION_DSA = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica_ide(tipoactividad, coordinacion_tecnica);
            }
            else
            {
                o_DimSubDimensionIDE = new T_GEND_DIMENSION_SUBDIMENSION();
                o_DimSubDimensionIDE.XID_DET_DIMENSION = Index;
                o_DimSubDimensionIDE = new T_GEND_DIMENSION_SUBDIMENSION_LN().prd_det_dimsubdimension(o_DimSubDimensionIDE);
                o_DimSubDimensionIDE.l_T_MAE_DIMENSION_IDE = new T_MAE_DIMENSION_IDE_LN().prd_lista_dimension_ide();
                o_DimSubDimensionIDE.l_T_MAE_SUBDIMENSION_IDE = new T_MAE_SUBDIMENSION_IDE_LN().prd_lista_subdimension_ide();
                o_DimSubDimensionIDE.l_T_GENM_LISTA_VERIFICACION_DSA = new T_GENM_LISTA_VERIFICACION_DSA_LN().prd_get_lista_verifica_ide(tipoactividad, coordinacion_tecnica);
            }

            return PartialView(o_DimSubDimensionIDE);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDimSubDimensionIDE(T_GEND_DIMENSION_SUBDIMENSION objDetDimension)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objDetDimension.FEC_REG = DateTime.Now;
                objDetDimension.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objDetDimension.XID_DET_DIMENSION).Trim().Equals(string.Empty))
                {
                    objDetDimension.FEC_REG = Variables.FechaHoy;
                    objDetDimension.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GEND_DIMENSION_SUBDIMENSION_LN().prd_inserta_dimsubdimension(objDetDimension);
                }
                else
                {
                    objDetDimension.FEC_ACT = Variables.FechaHoy;
                    objDetDimension.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    result = new T_GEND_DIMENSION_SUBDIMENSION_LN().prd_actualiza_dimsubdimension(objDetDimension);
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
