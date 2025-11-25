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
    public class AsociacionDocPermisoController : Controller
    {

        [UserSystem]
        public ActionResult Index()
        {
            T_GENM_PERMISO_AMBITO_AUT obj_PermisoAmbito = new T_GENM_PERMISO_AMBITO_AUT();
            ViewBag.ListaTipoAmbito = new T_GENM_PERMISO_AMBITO_AUT_LN().PRD_LISTA_AMBITO_AUT("");
            return View(obj_PermisoAmbito);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarPermisoAmbito(string XID_TIPO_AMBITO, int page, int pageSize)
        {
            List<T_GENM_PERMISO_AMBITO_AUT> l_GENM_PERMISO_AMBITO_AUT = new T_GENM_PERMISO_AMBITO_AUT_LN().PRD_PAG_TIPO_PERMISO_AMBITO(XID_TIPO_AMBITO, page, pageSize);
            pageSize = l_GENM_PERMISO_AMBITO_AUT.Count == 0 ? 0 : l_GENM_PERMISO_AMBITO_AUT[0].TotalVirtual;
            return Json(new { l_GENM_PERMISO_AMBITO_AUT = l_GENM_PERMISO_AMBITO_AUT, pageSize = pageSize });
        }
        
        [UserSystemAttribute]
        public ActionResult AsociacionDocPermiso(string Index = "")
        {
            T_GENM_TIPO_ADJUNTO_PERMISO o_GENM_TIPO_ADJUNTO_PERMISO = new T_GENM_TIPO_ADJUNTO_PERMISO();
            o_GENM_TIPO_ADJUNTO_PERMISO.XID_PERMISO_AMBITO = Index;
            List<T_GENM_TIPO_ADJUNTO_PERMISO> l_GENM_TIPO_ADJUNTO_PERMISO = new T_GENM_TIPO_ADJUNTO_PERMISO_LN().PRD_PAG_ADJUNTO_PERMISO(o_GENM_TIPO_ADJUNTO_PERMISO.XID_PERMISO_AMBITO);

            return PartialView("_Asociacion", l_GENM_TIPO_ADJUNTO_PERMISO);
        }

        [UserSystemAttribute]
        public ActionResult SaveListDoc(string XID_PERMISO_AMBITO, List<T_GENM_TIPO_ADJUNTO_PERMISO> listDocumentos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if(listDocumentos != null)
                {
                    List<T_GENM_TIPO_ADJUNTO_PERMISO> List_GENM_TIPO_ADJUNTO_PERMISO = new List<T_GENM_TIPO_ADJUNTO_PERMISO>();
                    foreach (T_GENM_TIPO_ADJUNTO_PERMISO o_GENM_TIPO_ADJUNTO_PERMISO in listDocumentos)
                    {
                        o_GENM_TIPO_ADJUNTO_PERMISO.ID_TIPO_ADJUNTO_AUT = Convert.ToInt32(CShrapEncryption.DecryptString(o_GENM_TIPO_ADJUNTO_PERMISO.XID_TIPO_ADJUNTO_AUT, VariablesWeb.AuthKey));

                        List_GENM_TIPO_ADJUNTO_PERMISO.Add(o_GENM_TIPO_ADJUNTO_PERMISO);
                    }

                    var xEleDocuments = new XElement("ROW",
                                   from emp in List_GENM_TIPO_ADJUNTO_PERMISO
                                   select new XElement("T_GENM_TIPO_ADJUNTO_PERMISO",
                                                  new XElement("ID_TIPO_ADJUNTO_AUT", emp.ID_TIPO_ADJUNTO_AUT)
                                              ));

                    result = new T_GENM_TIPO_ADJUNTO_PERMISO_LN().PRD_INSERT_ASOCIACION_DOCUMENTOS_PERMISO_AUT(XID_PERMISO_AMBITO,xEleDocuments);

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
                errores = Utiles.GetErrorsFromModelState(ModelState)

            }, JsonRequestBehavior.AllowGet);

        }
            
    }
}
