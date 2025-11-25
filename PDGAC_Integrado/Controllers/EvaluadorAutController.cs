using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.DirectoryServices;
using UtilFactoria;
using UtilesWeb;
using UtilesMVC;

namespace PDGAC_Integrado.Controllers
{
    public class EvaluadorAutController : Controller
    {
        //
        // GET: /EvaluadorAut/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
            Llenar_Maestras();

            return View(o_GENM_AUTOR_EVALUACION_AUT);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarAutorEvaluador(string Id_AreaEvaluacionAUT, string Str_Usuario, int page = 0, int pageSize = 10)
        {
            List<T_GENM_PV_AUTOR_EVALUACION> l_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Pagina_Autor_Evaluacion(Id_AreaEvaluacionAUT, Str_Usuario, page, pageSize);

            pageSize = l_GENM_AUTOR_EVALUACION_AUT.Count == 0 ? 0 : l_GENM_AUTOR_EVALUACION_AUT[0].TotalVirtual;

            return Json(new { l_GENM_AUTOR_EVALUACION_AUT = l_GENM_AUTOR_EVALUACION_AUT, pageSize = pageSize });
        }

        [UserSystemAttribute]
        public ActionResult EvaluadorAut(string Index = "")
        {
            T_GENM_PV_AUTOR_EVALUACION o_GENM_AUTOR_EVALUACION_AUT = null;
            Llenar_Maestras();

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = Index;
                o_GENM_AUTOR_EVALUACION_AUT.FLG_ESTADO = true;
            }
            else
            {
                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION();
                o_GENM_AUTOR_EVALUACION_AUT.XID_PV_AUTOR_EVALUACION = Index;
                o_GENM_AUTOR_EVALUACION_AUT = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Detalle_Autor_Evaluacion(o_GENM_AUTOR_EVALUACION_AUT);
            }

            return PartialView("_EvaluadorAut", o_GENM_AUTOR_EVALUACION_AUT);
        }

        public void Llenar_Maestras()
        {
            ViewBag.L_T_MAE_AREA_EVALUACION_AUT = new T_MAE_PV_AREA_EVALUACION_LN().Prd_Select_Area_Evaluacion();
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


        public JsonResult SaveColaboradorAUT(T_GENM_PV_AUTOR_EVALUACION objColaboradorAUT)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

                try
                {
                    objColaboradorAUT.FEC_REG = DateTime.Now;
                    objColaboradorAUT.FEC_ACT = DateTime.Now;

                    if (DataUtil.NullString(objColaboradorAUT.XID_PV_AUTOR_EVALUACION).Trim().Equals(string.Empty))
                    {
                        objColaboradorAUT.FEC_REG = Variables.FechaHoy;
                        objColaboradorAUT.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objColaboradorAUT.FLG_ESTADO = true;
                        result = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Insertar_Autor_Evaluacion(objColaboradorAUT);
                    }
                    else
                    {
                        objColaboradorAUT.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objColaboradorAUT.FEC_ACT = Variables.FechaHoy;

                        result = new T_GENM_PV_AUTOR_EVALUACION_LN().Prd_Actualiza_Autor_Evaluacion(objColaboradorAUT);
                        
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
