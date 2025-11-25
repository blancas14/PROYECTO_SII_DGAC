using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Helper;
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
    public class AccesosPideController : Controller
    {
        //
        // GET: /AccesosPide/

        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE();

            return View(o_GENM_ACCESO_WWSS_SERVICE);
        }

        [UserSystemAttribute]
        public ActionResult NewUser(string Index = "")
        {
            T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE = null;

            if(DataUtil.NullString(Index).Equals(string.Empty))
            {
                o_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE();
                o_GENM_ACCESO_WWSS_SERVICE.XID_ACCESO_WWSS_SERVICE = Index;
                o_GENM_ACCESO_WWSS_SERVICE.l_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE_LN().PRD_SEL_PAG_WWSS_SERVICE("", 1, 999).Where(p=>p.FLG_ESTADO == true).ToList();
            }
            else
            {
                o_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE();
                o_GENM_ACCESO_WWSS_SERVICE.XID_ACCESO_WWSS_SERVICE = Index;
                o_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE_LN().PRD_DET_ACCESO_WWSS_SERVICE(o_GENM_ACCESO_WWSS_SERVICE);
            }

            return PartialView("_NewUser", o_GENM_ACCESO_WWSS_SERVICE);
        }

        [UserSystemAttribute]
        public ActionResult SearchPersonaNatural(string FULL_NAME_PERSONA_NATURAL = "")
        {
            List<T_GENM_PERSONA_NATURAL> T_GENM_PERSONA_NATURALES = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Select_Colaborador(FULL_NAME_PERSONA_NATURAL);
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


        [UserSystem]
        public ActionResult SaveUsuario(string Id_Acceso, string Usuario, List<T_MAE_WWSS_SERVICE> listServicios)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                if(DataUtil.NullString(Id_Acceso).Equals(string.Empty))
                {
                    T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE();
                    o_GENM_ACCESO_WWSS_SERVICE.XID_USUARIO = Usuario;
                    o_GENM_ACCESO_WWSS_SERVICE.FEC_REG = Variables.FechaHoy;
                    o_GENM_ACCESO_WWSS_SERVICE.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    List<T_MAE_WWSS_SERVICE> LIST_MAE_WWSS_SERVICE = new List<T_MAE_WWSS_SERVICE>();
                    foreach (T_MAE_WWSS_SERVICE o_AE_WWSS_SERVICE in listServicios)
                    {
                        T_MAE_WWSS_SERVICE _O_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE();
                        _O_MAE_WWSS_SERVICE.ID_WWSS_SERVICE = Convert.ToInt32(CShrapEncryption.DecryptString(o_AE_WWSS_SERVICE.XID_WWSS_SERVICE, VariablesWeb.AuthKey));
                        LIST_MAE_WWSS_SERVICE.Add(_O_MAE_WWSS_SERVICE);
                    }

                    var xEleService = new XElement("ROW",
                               from emp in LIST_MAE_WWSS_SERVICE
                               select new XElement("T_MAE_WWSS_SERVICE",
                                              new XElement("ID_WWSS_SERVICE", emp.ID_WWSS_SERVICE)
                                          ));

                    result = new T_GENM_ACCESO_WWSS_SERVICE_LN().PRD_INSERTA_ACCESOS_USUARIO(o_GENM_ACCESO_WWSS_SERVICE, xEleService);

                }
                else
                {
                    T_GENM_ACCESO_WWSS_SERVICE o_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE();
                    o_GENM_ACCESO_WWSS_SERVICE.XID_USUARIO = Usuario;
                    o_GENM_ACCESO_WWSS_SERVICE.XID_ACCESO_WWSS_SERVICE = Id_Acceso;
                    o_GENM_ACCESO_WWSS_SERVICE.FEC_REG = Variables.FechaHoy;
                    o_GENM_ACCESO_WWSS_SERVICE.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                    List<T_MAE_WWSS_SERVICE> LIST_MAE_WWSS_SERVICE = new List<T_MAE_WWSS_SERVICE>();
                    foreach (T_MAE_WWSS_SERVICE o_AE_WWSS_SERVICE in listServicios)
                    {
                        T_MAE_WWSS_SERVICE _O_MAE_WWSS_SERVICE = new T_MAE_WWSS_SERVICE();
                        _O_MAE_WWSS_SERVICE.ID_WWSS_SERVICE = Convert.ToInt32(CShrapEncryption.DecryptString(o_AE_WWSS_SERVICE.XID_WWSS_SERVICE, VariablesWeb.AuthKey));
                        LIST_MAE_WWSS_SERVICE.Add(_O_MAE_WWSS_SERVICE);
                    }

                    var xEleService = new XElement("ROW",
                               from emp in LIST_MAE_WWSS_SERVICE
                               select new XElement("T_MAE_WWSS_SERVICE",
                                              new XElement("ID_WWSS_SERVICE", emp.ID_WWSS_SERVICE)
                                          ));

                    result = new T_GENM_ACCESO_WWSS_SERVICE_LN().PRD_UPDATE_ACCESOS_USUARIO(o_GENM_ACCESO_WWSS_SERVICE, xEleService);
                }

                

                if (!(bool)result["flag"])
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAccesosPermiso(string objNombreUsuario, int page = 0, int pageSize = 10)
        {
            List<T_GENM_ACCESO_WWSS_SERVICE> l_GENM_ACCESO_WWSS_SERVICE = new T_GENM_ACCESO_WWSS_SERVICE_LN().PRD_PAG_ACCESO_SERVICE(objNombreUsuario, page, pageSize);

            pageSize = l_GENM_ACCESO_WWSS_SERVICE.Count == 0 ? 0 : l_GENM_ACCESO_WWSS_SERVICE[0].TotalVirtual;

            return Json(new { l_GENM_ACCESO_WWSS_SERVICE = l_GENM_ACCESO_WWSS_SERVICE, pageSize = pageSize });
        }


        //DESHABILITAR AL USUARIO DE REALIZAR CONSULTA PIDE

        [UserSystem]
        [AjaxOnly]
        public ActionResult DisabledUser(string XID_ACCESO_WWSS_SERVICE)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_ACCESO_WWSS_SERVICE obj = new T_GENM_ACCESO_WWSS_SERVICE();
                obj.XID_ACCESO_WWSS_SERVICE = XID_ACCESO_WWSS_SERVICE;
                obj.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                obj.FEC_REG = Variables.FechaHoy;

                result = new T_GENM_ACCESO_WWSS_SERVICE_LN().PRD_DISABLED_ACCESO(obj);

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
