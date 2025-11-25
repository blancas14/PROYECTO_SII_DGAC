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
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class DocumentoDiscrepanciaController : baseController
    {
        //
        // GET: /DoumentoDiscrepancia/
        public int Id_Lenvantamiento = (int)UtilFactoria.EnumTipDocDiscrepancia.Levantamiento;
        public int Id_Extension = (int)UtilFactoria.EnumTipDocDiscrepancia.Extension;

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult DocumentoDiscrepancia(List<T_GENM_DISCREPANCIA> objDiscrepancia, string Opcion="")
        {
            T_GENM_DOCUMENTO_DISCREPANCIA o_GENM_DOCUMENTO_DISCREPANCIA = null;

            ViewData["XLEVANTAMIENTO_"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.ToString(), VariablesWeb.AuthKey).ToString();
            ViewData["XOPCION_"] = Opcion;

            ViewBag.ListaTipDocDiscrepancia = new T_MAE_TIPO_DOCU_DISCREPANCIA_LN().prd_sel_tip_doc_discrepancia();
            ViewBag.ListaTipDocDS = new T_MAE_TIPO_DOCUMENTO_DS_LN().prd_sel_tip_doc_ds();

            o_GENM_DOCUMENTO_DISCREPANCIA = new T_GENM_DOCUMENTO_DISCREPANCIA();
            o_GENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA = Opcion;

            return PartialView("DocumentoDiscrepancia", o_GENM_DOCUMENTO_DISCREPANCIA);
           
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarDocumentoDiscrepancia(string objInspeccion, string objTipoDocuDiscrep, int page = 0, int pageSize = 10)
        {
            List<T_GENM_DOCUMENTO_DISCREPANCIA> l_T_GENM_DOCUMENTO_DISCREPANCIA = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_sel_pag_docu_discrep(objInspeccion, objTipoDocuDiscrep, page, pageSize);
            pageSize = l_T_GENM_DOCUMENTO_DISCREPANCIA.Count == 0 ? 0 : l_T_GENM_DOCUMENTO_DISCREPANCIA[0].TotalVirtual;

            return Json(new { l_T_GENM_DOCUMENTO_DISCREPANCIA = l_T_GENM_DOCUMENTO_DISCREPANCIA, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDocumentoDiscrepancia(List<T_GENM_DOCUMENTO_DISCREPANCIA> objDocumentoDiscrepancia, T_GENM_DOCUMENTO_DISCREPANCIA objTGenmDocumentoDiscrepancia)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaDocumentoDiscrepancia = new Dictionary<string, object>();

            try
            {
                if (objDocumentoDiscrepancia != null)
                {
                    string varDato = "";

                    foreach (T_GENM_DOCUMENTO_DISCREPANCIA DocDiscrep in objDocumentoDiscrepancia)
                    {
                        varDato = varDato + "," + CShrapEncryption.DecryptString(DocDiscrep.XID_DISCREPANCIA, VariablesWeb.AuthKey);                         
                    }


                    objTGenmDocumentoDiscrepancia.FEC_REG = Variables.FechaHoy;
                    objTGenmDocumentoDiscrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTGenmDocumentoDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTGenmDocumentoDiscrepancia.FEC_ACT = Variables.FechaHoy;
                    objTGenmDocumentoDiscrepancia.XID_DISCREPANCIA = varDato.TrimStart(',');
                    objTGenmDocumentoDiscrepancia.FLG_ESTADO = true;

                    if (DataUtil.NullString(objTGenmDocumentoDiscrepancia.XINSPECCION_BASE).Trim().Equals(string.Empty))
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docuemnto_discrep(objTGenmDocumentoDiscrepancia);
                    }
                    else
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docu_discrep_base(objTGenmDocumentoDiscrepancia);
                    }
                    if (!(bool)listaDocumentoDiscrepancia["flag"])
                    {
                        listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);                        
                    }                     
                }
                else
                {
                    if (!DataUtil.NullString(objTGenmDocumentoDiscrepancia.XID_DOCUMENTO_DISCREPANCIA).Trim().Equals(string.Empty))
                    {
                        objTGenmDocumentoDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTGenmDocumentoDiscrepancia.FEC_ACT = Variables.FechaHoy;
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_actual_docu_discrepancia(objTGenmDocumentoDiscrepancia);
                    }
                    if (!(bool)listaDocumentoDiscrepancia["flag"])
                    {
                        listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }                    
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [UserSystem]
        public ActionResult VerDocumentoDiscrepancia(string Index = "")
        {
            T_GENM_DOCUMENTO_DISCREPANCIA o_GENM_DOCUMENTO_DISCREPANCIA = null;

            ViewBag.ListaTipDocDiscrepancia = new T_MAE_TIPO_DOCU_DISCREPANCIA_LN().prd_sel_tip_doc_discrepancia();

            return PartialView("VerDocumentoDiscrepancia", o_GENM_DOCUMENTO_DISCREPANCIA);


        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarVerDocumentoDiscrepancia(string objInspeccion, string objNroOficio, string objTipoDocuDiscrep, int page = 0, int pageSize = 10)
        {
            List<T_GENM_DOCUMENTO_DISCREPANCIA> l_T_GENM_VER_DOCUMENTO_DISCREPANCIA = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_sel_pag_docu_oficio(objInspeccion, objNroOficio, objTipoDocuDiscrep, page, pageSize);
            pageSize = l_T_GENM_VER_DOCUMENTO_DISCREPANCIA.Count == 0 ? 0 : l_T_GENM_VER_DOCUMENTO_DISCREPANCIA[0].TotalVirtual;

            return Json(new { l_T_GENM_VER_DOCUMENTO_DISCREPANCIA = l_T_GENM_VER_DOCUMENTO_DISCREPANCIA, pageSize = pageSize });
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult CargarDocumentoDiscrepancia(string ObjIdDocumentoDiscrepancia)
        {
            List<T_GENM_DOCUMENTO_DISCREPANCIA> l_CargarDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_select_docu_discrepancia(ObjIdDocumentoDiscrepancia);

            return Json(new { l_CargarDocumentoDiscrepancia = l_CargarDocumentoDiscrepancia }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DocumentoDiscrepanciaAvsec(List<T_GENM_DISCREPANCIA> objDiscrepancia, string Opcion = "")
        {
            T_GENM_DOCUMENTO_DISCREPANCIA o_GENM_DOCUMENTO_DISCREPANCIA = null;

            int parte_diario = (int)EnumTipoDocumentoDS.Parte_Diario ;

            string Tipo_Doc_DS = CShrapEncryption.EncryptString(parte_diario.ToString(),VariablesWeb.AuthKey);

            ViewData["XLEVANTAMIENTO_"] = CShrapEncryption.EncryptString(Id_Lenvantamiento.ToString(), VariablesWeb.AuthKey).ToString();
            ViewData["XOPCION_"] = Opcion;

            ViewBag.ListaTipDocDiscrepancia = new T_MAE_TIPO_DOCU_DISCREPANCIA_LN().prd_sel_tip_doc_discrepancia();
            ViewBag.ListaTipDocDS = new T_MAE_TIPO_DOCUMENTO_DS_LN().prd_sel_tip_doc_ds();

            o_GENM_DOCUMENTO_DISCREPANCIA = new T_GENM_DOCUMENTO_DISCREPANCIA();
            o_GENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCU_DISCREPANCIA = Opcion;
            o_GENM_DOCUMENTO_DISCREPANCIA.DESCRIPCION = ".AVSEC - PV";
            o_GENM_DOCUMENTO_DISCREPANCIA.XNRO_DOC = "0";
            o_GENM_DOCUMENTO_DISCREPANCIA.XID_TIPO_DOCUMENTO_DS = Tipo_Doc_DS;

            return PartialView("DocDiscrepanciaAvs", o_GENM_DOCUMENTO_DISCREPANCIA);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarDiscrepanciaAvsec(string objOficioInspeccion, string objTipoInspeccion, string objTipoDocuDiscrep)
        {
            var valida_ti = DataUtil.ObjectToInt32(objTipoInspeccion);
            string tipo_inspeccion = "";

            if( Convert.ToInt32(valida_ti) == 0)
            {
                tipo_inspeccion = objTipoInspeccion;
            }
            else
            {
                tipo_inspeccion = CShrapEncryption.EncryptString(objTipoInspeccion.Trim(),VariablesWeb.AuthKey);
            }

            List<T_GENM_DISCREPANCIA> l_Discrepancias_Avsec = new T_GENM_INSPECCION_LN().prd_det_discrepancia_avsec(objOficioInspeccion, tipo_inspeccion);
            return Json(new { l_Discrepancias_Avsec = l_Discrepancias_Avsec }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDocumentoDiscrepanciaAvsec(List<T_GENM_DOCUMENTO_DISCREPANCIA> objDocumentoDiscrepancia, T_GENM_DOCUMENTO_DISCREPANCIA objTGenmDocumentoDiscrepancia)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaDocumentoDiscrepancia = new Dictionary<string, object>();

            try
            {
                if (objDocumentoDiscrepancia != null)
                {
                    string varDato = "";

                    foreach (T_GENM_DOCUMENTO_DISCREPANCIA DocDiscrep in objDocumentoDiscrepancia)
                    {
                        varDato = varDato + "," + CShrapEncryption.DecryptString(DocDiscrep.XID_DISCREPANCIA, VariablesWeb.AuthKey);
                    }


                    objTGenmDocumentoDiscrepancia.FEC_REG = Variables.FechaHoy;
                    objTGenmDocumentoDiscrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTGenmDocumentoDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objTGenmDocumentoDiscrepancia.FEC_ACT = Variables.FechaHoy;
                    objTGenmDocumentoDiscrepancia.XID_DISCREPANCIA = varDato.TrimStart(',');
                    objTGenmDocumentoDiscrepancia.FLG_ESTADO = true;

                    if (DataUtil.NullString(objTGenmDocumentoDiscrepancia.XINSPECCION_BASE).Trim().Equals(string.Empty))
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docuemnto_discrep(objTGenmDocumentoDiscrepancia);
                    }
                    else
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docu_discrep_base(objTGenmDocumentoDiscrepancia);
                    }
                    if (!(bool)listaDocumentoDiscrepancia["flag"])
                    {
                        listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    if (!DataUtil.NullString(objTGenmDocumentoDiscrepancia.XID_DOCUMENTO_DISCREPANCIA).Trim().Equals(string.Empty))
                    {
                        objTGenmDocumentoDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTGenmDocumentoDiscrepancia.FEC_ACT = Variables.FechaHoy;
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_actual_docu_discrepancia(objTGenmDocumentoDiscrepancia);
                    }
                    if (!(bool)listaDocumentoDiscrepancia["flag"])
                    {
                        listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ActualizarDocDiscrepancia(string XID_OFICIO_INSPECCION)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaDocumentoDiscrepancia = new Dictionary<string, object>();

            try
            {

                listaDocumentoDiscrepancia = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_nro_doc_discrep(XID_OFICIO_INSPECCION);
                    
                if (!(bool)listaDocumentoDiscrepancia["flag"])
                {
                    listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = listaError
                    }, JsonRequestBehavior.AllowGet);
                }
                
                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {

                listaError.Add("*", ex.Message);
                return Json(new
                {
                    rpta = false,
                    errores = listaError
                }, JsonRequestBehavior.AllowGet);
            }

        }

    }
}
