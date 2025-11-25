using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ResponsableServicioController : Controller
    {
        //
        // GET: /ResponsableServicio/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_RESPONSABLE_SERVICIO o_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO();
            Llenar_Maestras();

            return View(o_GENM_RESPONSABLE_SERVICIO);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarResponsable(string Id_Servicio, string Str_Usuario, string Id_TipoAtención, int page = 0, int pageSize = 10)
        {
            List<T_GENM_RESPONSABLE_SERVICIO> l_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO_LN().PRD_SEL_PAG_RESPONSABLE(Id_Servicio, Str_Usuario,Id_TipoAtención, page, pageSize);

            pageSize = l_GENM_RESPONSABLE_SERVICIO.Count == 0 ? 0 : l_GENM_RESPONSABLE_SERVICIO[0].TotalVirtual;

            return Json(new { l_GENM_RESPONSABLE_SERVICIO = l_GENM_RESPONSABLE_SERVICIO, pageSize = pageSize });
        }

        public void Llenar_Maestras()
        {
            ViewBag.L_T_MAE_PANEL_SERVICIO = new T_MAE_PANEL_SERVICIO_LN().prd_pag_Servicios(1, 999, "").Where(p=>p.FLG_ESTADO==true).OrderBy(p=>p.TITULO_ESPANOL);
            ViewBag.L_T_MAE_TIPO_REGISTRO_SERVICIO = new T_MAE_TIPO_REGISTRO_SERVICIO_LN().PRD_PAGINA_TIPO_REG_SERVICIO("",1,999).OrderBy(p=>p.DESCRIPCION);
        }

        [UserSystemAttribute]
        public ActionResult Responsable(string Index = "")
        {
            T_GENM_RESPONSABLE_SERVICIO o_GENM_RESPONSABLE_SERVICIO = null;
            Llenar_Maestras();
            
            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO();
                o_GENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO = Index;
                o_GENM_RESPONSABLE_SERVICIO.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO();
                o_GENM_RESPONSABLE_SERVICIO.XID_RESPONSABLE_SERVICIO = Index;
                o_GENM_RESPONSABLE_SERVICIO = new T_GENM_RESPONSABLE_SERVICIO_LN().PRD_MSELECT_RESPONSABLET(o_GENM_RESPONSABLE_SERVICIO);
            }

            return PartialView("_Responsable", o_GENM_RESPONSABLE_SERVICIO);
        }

        [UserSystemAttribute]
        public ActionResult SearchPersonaNatural(string NOMBRE_EVALUADOR_AUT = "")
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Select_Colaborador(NOMBRE_EVALUADOR_AUT);
            List<Object> referenceObject = new List<Object>();

            foreach (var item in T_GENM_PERSONA_NATURALES)
            {
                var obj = new
                {
                    XID_USUARIO = item.XID_USUARIO,
                    NOMBRE_COMPLETO = item.NOMBRE_COMPLETO + " - " + item.NUMERO_DOCUMENTO
                };
                referenceObject.Add(obj);
            }

            return Json(new { T_GENM_PERSONA_NATURALES = referenceObject }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult GetColaborador(string xid_usuario = "")
        {
            T_GENM_TRABAJADOR o_GENM_TRABAJADOR = null;
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                o_GENM_TRABAJADOR = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Detalle_Colaborador(xid_usuario);
                DirectoryEntry DomainUser = ValidDirectory.UserEntry(o_GENM_TRABAJADOR.LOGIN);

                if (DomainUser != null)
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = DomainUser.Properties.Contains("thumbnailPhoto") == false ? System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString() : Convert.ToBase64String(DomainUser.Properties["thumbnailPhoto"][0] as byte[]) ?? String.Empty;
                    o_GENM_TRABAJADOR.CORREO_TRABAJADOR = DomainUser.Properties.Contains("mail") == false ? String.Empty : DomainUser.Properties["mail"][0].ToString();
                }
                else
                {
                    o_GENM_TRABAJADOR.ARCHIVO_FOTO = System.Configuration.ConfigurationManager.AppSettings["no_foto"].ToString();
                    o_GENM_TRABAJADOR.CORREO_TRABAJADOR = "";
                }



                result.Add("flag", true);
            }
            catch (Exception ex)
            {
                result.Add("flag", false);
                result.Add("message", ex.Message.ToString());
            }

            return Json(new { o_GENM_TRABAJADOR = o_GENM_TRABAJADOR, result = result }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public JsonResult SaveResponsable(T_GENM_RESPONSABLE_SERVICIO objResponsable)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                objResponsable.FEC_REG = DateTime.Now;
                objResponsable.FEC_ACT = DateTime.Now;

                if (DataUtil.NullString(objResponsable.XID_RESPONSABLE_SERVICIO).Trim().Equals(string.Empty))
                {
                    objResponsable.FEC_REG = Variables.FechaHoy;
                    objResponsable.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objResponsable.FLG_ESTADO = true;
                    objResponsable.FLG_ACTIVO = true;
                    result = new T_GENM_RESPONSABLE_SERVICIO_LN().PRD_INSERTA_RESPONSABLE_SERVICIO(objResponsable);
                }
                else
                {
                    objResponsable.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objResponsable.FEC_ACT = Variables.FechaHoy;

                    result = new T_GENM_RESPONSABLE_SERVICIO_LN().PRD_UPDATE_RESPONSABLE_SERVICIO(objResponsable);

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
        [AjaxOnly]
        public ActionResult Inhabilitar(string XID_RESPONSABLE_SERVICIO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_RESPONSABLE_SERVICIO obj = new T_GENM_RESPONSABLE_SERVICIO();
                obj.XID_RESPONSABLE_SERVICIO = XID_RESPONSABLE_SERVICIO;
                obj.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.FEC_ACT = Variables.FechaHoy;

                result = new T_GENM_RESPONSABLE_SERVICIO_LN().PRD_DISABLED_RESPONSABLE_SERVICIO(obj);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista,
                        url = Url.Action("Index")
                    }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message.ToString());
                return Json(new
                {
                    rpta = false,
                    errores = lista,
                    url = Url.Action("Index")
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
