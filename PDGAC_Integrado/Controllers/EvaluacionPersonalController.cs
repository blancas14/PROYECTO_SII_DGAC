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
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class EvaluacionPersonalController : baseController
    {
        //
        // GET: /EvaluacionPersonal/
        [UserSystemAttribute]
        public ActionResult Index()
        {
            int Id_Persona = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);

            T_GENM_EVALUACION_PER o_Evaluacion = new T_GENM_EVALUACION_PER();
            o_Evaluacion.ID_SUPERVISOR = Id_Persona;
            o_Evaluacion = new T_GENM_EVALUACION_PER_LN().prd_get_datos_personal(o_Evaluacion);

            //o_Evaluacion.ID_DIRECCION_MTC_RRHH = o_Evaluacion.l_T_GENM_DIRECCION_MTC[0].ID_DIRECCION_MTC;
            //o_Evaluacion.ID_COORDINACION_TECNICA_RRHH = o_Evaluacion.l_T_GENM_COORDINACION_TECNICA.Count == 0 ? 0 : o_Evaluacion.l_T_GENM_COORDINACION_TECNICA.FirstOrDefault().ID_COORDINACION_TECNICA;
            o_Evaluacion.DESC_DIRECCION = o_Evaluacion.l_T_GENM_DIRECCION_MTC[0].DESCRIPCION;
            o_Evaluacion.DESC_COORDINACION = o_Evaluacion.l_T_GENM_COORDINACION_TECNICA.Count == 0 ? "" : o_Evaluacion.l_T_GENM_COORDINACION_TECNICA.FirstOrDefault().DESCRIPCION;
            o_Evaluacion.ID_SUPERVISOR = Id_Persona;
            o_Evaluacion.NOMBRE_SUPERVISOR = o_Evaluacion.l_T_GENM_PERSONA_NATURAL[0].NOMBRE_COMPLETO;

            return View(o_Evaluacion);
        }

        [UserSystemAttribute]
        public ActionResult Formato(string Index)
        {
            T_GEND_EVAL_FORMATO_PER o_Formato = new T_GEND_EVAL_FORMATO_PER();
            o_Formato.XID_PERSONA_SUPERVISADA = Index.Split('^')[0];
            o_Formato.XID_ORGANIGRAMA_PER = Index.Split('^')[1];
            o_Formato = new T_GEND_EVAL_FORMATO_PER_LN().prd_get_formato_personal(o_Formato);
            o_Formato.XID_SUPERVISADO = Index.Split('^')[0];
            return PartialView("_Formato", o_Formato);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveEvaluacion(T_GENM_EVALUACION_PER o_T_GENM_EVALUACION_PER, List<T_GEND_EVAL_FORMATO_PER> list_Contenido)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string message = "";

            try
            {
                T_GENM_EVALUACION_PER o_Evaluacion = new T_GENM_EVALUACION_PER();

                o_Evaluacion.ID_EVALUACION_PER = (o_T_GENM_EVALUACION_PER.XID_EVALUACION_PER == null || DataUtil.NullString(o_T_GENM_EVALUACION_PER.XID_EVALUACION_PER).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_EVALUACION_PER.XID_EVALUACION_PER.Trim(), VariablesWeb.AuthKey));
                o_Evaluacion.ID_PERSONA_SUPERVISADA = (o_T_GENM_EVALUACION_PER.XID_PERSONA_SUPERVISADA == null || DataUtil.NullString(o_T_GENM_EVALUACION_PER.XID_PERSONA_SUPERVISADA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_EVALUACION_PER.XID_PERSONA_SUPERVISADA.Trim(), VariablesWeb.AuthKey));
                o_Evaluacion.ID_SUPERVISOR = DataUtil.ObjectToIntTryParse(o_T_GENM_EVALUACION_PER.ID_SUPERVISOR);
                o_Evaluacion.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToIntTryParse(o_T_GENM_EVALUACION_PER.ID_DIRECCION_MTC_RRHH);
                o_Evaluacion.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToIntTryParse(o_T_GENM_EVALUACION_PER.ID_COORDINACION_TECNICA_RRHH);
                o_Evaluacion.RESUMEN = DataUtil.ObjectToStringTryParse(o_T_GENM_EVALUACION_PER.RESUMEN);
                o_Evaluacion.ACCIONES = DataUtil.ObjectToStringTryParse(o_T_GENM_EVALUACION_PER.ACCIONES);
                o_Evaluacion.FEC_REG = Variables.FechaHoy;
                o_Evaluacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Evaluacion.FLG_ESTADO = true;
                o_Evaluacion.FLG_FINALIZADO = DataUtil.ObjectToStringTryParse(o_T_GENM_EVALUACION_PER.FLG_FINALIZADO);
                
                

                //Contenido
                List<T_GEND_EVAL_FORMATO_PER> l_Contenido = new List<T_GEND_EVAL_FORMATO_PER>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_EVAL_FORMATO_PER objContenido in list_Contenido)
                    {
                        T_GEND_EVAL_FORMATO_PER o_Contenido = new T_GEND_EVAL_FORMATO_PER();


                        o_Contenido.ID_EVALUACION_PER = DataUtil.ObjectToIntTryParse(objContenido.ID_EVALUACION_PER);
                        o_Contenido.ID_CALIFICACION_PER = DataUtil.ObjectToIntTryParse(objContenido.ID_CALIFICACION_PER);
                        o_Contenido.ID_FORMATO_PER = DataUtil.ObjectToIntTryParse(objContenido.ID_FORMATO_PER);
                        o_Contenido.ID_PERSONA_SUPERVISADA = (objContenido.XID_PERSONA_SUPERVISADA == null || DataUtil.NullString(objContenido.XID_PERSONA_SUPERVISADA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_PERSONA_SUPERVISADA.Trim(), VariablesWeb.AuthKey));
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_EVAL_FORMATO_PER",
                                           new XElement("ID_EVALUACION_PER", emp.ID_EVALUACION_PER),
                                           new XElement("ID_CALIFICACION_PER", emp.ID_CALIFICACION_PER),
                                           new XElement("ID_FORMATO_PER", emp.ID_FORMATO_PER),
                                           new XElement("ID_PERSONA_SUPERVISADA", emp.ID_PERSONA_SUPERVISADA)
                                       ));




                //if (DataUtil.NullString(o_T_GENM_DOCUMENTO_AMBIENTAL.XID_DOCUMENTO_AMBIENTAL).Trim().Equals(string.Empty))
                //{
                result = new T_GENM_EVALUACION_PER_LN().prd_insert_evaluacion_pesonal(o_Evaluacion, xEleContenido);
                //}
                //else
                //{
                //    o_DocumentoAmbiental.ID_DOCUMENTO_AMBIENTAL = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DOCUMENTO_AMBIENTAL.XID_DOCUMENTO_AMBIENTAL.Trim(), VariablesWeb.AuthKey));

                //    result = new T_GENM_DOCUMENTO_AMBIENTAL_LN().prd_actualiza_docu_ambiental(o_DocumentoAmbiental, xEleInformacion, xEleContenido);
                //}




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
                message = message,
                Id_Evaluacion_Per = CShrapEncryption.EncryptString(result["Id_Evaluacion_Per"].ToString(), VariablesWeb.AuthKey),
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult Resultado(string Index)
        {
            T_GENM_RESULTADO_EVAL_PER o_Evaluacion = new T_GENM_RESULTADO_EVAL_PER();
            o_Evaluacion.XID_PERSONA_SUPERVISADA = Index.Split('^')[0];
            o_Evaluacion.XID_ORGANIGRAMA_PER = Index.Split('^')[1];
            o_Evaluacion = new T_GENM_RESULTADO_EVAL_PER_LN().prd_get_resultado_personal(o_Evaluacion);

            //o_Meta.XID_META_OACI = Index;

            //if (!DataUtil.NullString(o_Meta.XID_META_OACI).Trim().Equals(string.Empty))
            //{
            //    o_Meta = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);
            //    //o_Meta.FLG_VISTA = o_Meta.ID_PERSONA_NATURAL == VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL ? true : false;
            //}
            return PartialView("Resultado", o_Evaluacion);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetTrabajador(string Id_Dependencia)
        {
            try
            {
                List<T_GENM_PERSONA_NATURAL> l_T_Genm_Persona = new List<T_GENM_PERSONA_NATURAL>();

                l_T_Genm_Persona = new T_GENM_EVALUACION_PER_LN().prd_get_trabajador(Id_Dependencia);

                return Json(new
                {
                    rpta = true,
                    l_T_Genm_Persona = l_T_Genm_Persona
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
