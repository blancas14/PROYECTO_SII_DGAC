using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Entidades;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;
using Entidades.Helpers;
using Entidades.Base;
using System.Xml.Linq;

namespace PDGAC_Integrado.Controllers
{
    public class EnvioCorreosSSPController : baseController
    {

        [UserSystemAttribute]
        public ActionResult Index()
        {
            return View();
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaProceso(string In_Descripcion = "", int page = 0, int pageSize = 10)
        {
            List<T_MAE_PROCESO_DGAC> l_Lista_Proceso = new List<T_MAE_PROCESO_DGAC>();

            l_Lista_Proceso = new T_MAE_PROCESO_DGAC_LN().prd_pag_proceso(In_Descripcion, page, pageSize);

            pageSize = l_Lista_Proceso.Count == 0 ? 0 : l_Lista_Proceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Proceso, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult NuevoProceso(string Id_Proceso = "")
        {
            T_MAE_PROCESO_DGAC o_Proceso = null;

            if (Id_Proceso.Trim().Equals(string.Empty))
            {
                o_Proceso = new T_MAE_PROCESO_DGAC();
                o_Proceso.XID_PROCESO_DGAC = Id_Proceso;
                o_Proceso.FLG_ESTADO = true;
            }
            else
            {
                o_Proceso = new T_MAE_PROCESO_DGAC();
                o_Proceso.XID_PROCESO_DGAC = Id_Proceso;
                o_Proceso = new T_MAE_PROCESO_DGAC_LN().prd_detalle_proceso(o_Proceso);
                
            }

            return PartialView("NuevoProceso", o_Proceso);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveProceso(T_MAE_PROCESO_DGAC objProceso)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            try
            {

                if (DataUtil.NullString(objProceso.XID_PROCESO_DGAC).Trim().Equals(string.Empty))
                {
                    objProceso.FEC_REG = Variables.FechaHoy;
                    objProceso.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objProceso.FLG_ESTADO = true;
                    result = new T_MAE_PROCESO_DGAC_LN().prd_inserta_proceso(objProceso);
                }
                else
                {
                    objProceso.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objProceso.FEC_ACT = Variables.FechaHoy;
                    result = new T_MAE_PROCESO_DGAC_LN().prd_actualiza_proceso(objProceso);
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
        public ActionResult ProgramarCorreo(string Index = "")
        {
            
            T_GEND_CORREO_PROCESO_DGAC o_Correo_Proceso = new T_GEND_CORREO_PROCESO_DGAC();


            o_Correo_Proceso = new T_GEND_CORREO_PROCESO_DGAC_LN().prd_det_correo_proceso(Index);
            if (o_Correo_Proceso == null)
            {
                T_MAE_PROCESO_DGAC o_Proceso = new T_MAE_PROCESO_DGAC();
                o_Proceso.XID_PROCESO_DGAC = Index;
                o_Proceso = new T_MAE_PROCESO_DGAC_LN().prd_detalle_proceso(o_Proceso);

                o_Correo_Proceso = new T_GEND_CORREO_PROCESO_DGAC();
                o_Correo_Proceso.DESCRIPCION = o_Proceso.DESCRIPCION;
            }
            o_Correo_Proceso.XID_PROCESO_DGAC = Index;
            o_Correo_Proceso.FLG_ESTADO = true;
            

            return PartialView("ProgramarCorreo", o_Correo_Proceso);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarCorreo(string Index = "")
        {
            List<T_GEND_CORREO_PROCESO_DGAC> l_Lista_Correo = new List<T_GEND_CORREO_PROCESO_DGAC>();

            l_Lista_Correo = new T_GEND_CORREO_PROCESO_DGAC_LN().prd_select_correo_cc(Index);
            
            return Json(new { l_CORREO = l_Lista_Correo });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveColaborador(T_GEND_CORREO_PROCESO_DGAC objCorreo, List<T_GEND_CORREO_PROCESO_DGAC> objCompartidos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objCorreo.FEC_REG = Variables.FechaHoy;
                objCorreo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                bool flg_email = DataUtil.IsValidEmail(objCorreo.DESTINATARIO);

                if (!flg_email)
                {
                    lista.Add("*", "El destinatario que recepcionará el correo (To) no tiene el formato válido");
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                
                    
                foreach (var correodestinatario in objCompartidos)
                {
                    flg_email = DataUtil.IsValidEmail(correodestinatario.CORREO);
                    if (!flg_email)
                    {
                        lista.Add("*", "El destinatario que recibirá una copia del correo (Cc) no tiene el formato válido");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                List<T_GEND_CORREO_PROCESO_DGAC> l_Correo = new List<T_GEND_CORREO_PROCESO_DGAC>();
                if (l_Correo != null)
                {
                    foreach (T_GEND_CORREO_PROCESO_DGAC obj_correo in objCompartidos)
                    {
                        T_GEND_CORREO_PROCESO_DGAC o_correo = new T_GEND_CORREO_PROCESO_DGAC();
                        if (DataUtil.NullString(obj_correo.XID_CORREO_PROCESO_DGAC).Trim().Equals(string.Empty))
                        {
                            o_correo.ID_CORREO_PROCESO_DGAC = 0;
                        }
                        else
                        {
                            o_correo.ID_CORREO_PROCESO_DGAC = Convert.ToInt32(CShrapEncryption.DecryptString(obj_correo.XID_CORREO_PROCESO_DGAC, VariablesWeb.AuthKey));
                        }

                        o_correo.CORREO = obj_correo.CORREO;
                        o_correo.ID_PROCESO_DGAC = Convert.ToInt32(CShrapEncryption.DecryptString(obj_correo.XID_PROCESO_DGAC, VariablesWeb.AuthKey));
                        l_Correo.Add(o_correo);
                    }
                }

                var xCorreo = new XElement("ROW",
                            from emp in l_Correo
                            select new XElement("T_GEND_CORREO_PROCESO_DGAC",
                                           new XElement("ID_CORREO_PROCESO_DGAC", emp.ID_CORREO_PROCESO_DGAC),
                                           new XElement("CORREO", emp.CORREO),
                                           new XElement("ID_PROCESO_DGAC", emp.ID_PROCESO_DGAC)
                                       ));
                
                result = new T_MAE_PROCESO_DGAC_LN().prd_inserta_detalle_proceso(objCorreo, xCorreo);
                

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
