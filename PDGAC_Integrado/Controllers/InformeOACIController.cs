using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [Obsolete("Esta clase está obsoleto. Usa la clase BandejaInformeOACIController en su lugar.")]
    public class InformeOACIController : baseController
    {
        //
        // GET: /InformeOACI/

        string Link = "http://siidgac.mtc.gob.pe";
        string logo = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";

        [UserSystemAttribute]
        public ActionResult Index(string Index = "")
        {
            int cantidad = 0;
            int Id_Persona = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();
            o_Oaci.XID_INFORME_OACI = Index;
            o_Oaci.XID_TRABAJADOR = VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR;

            o_Oaci = new T_GENM_INFORME_OACI_LN().prd_get_informe_oaci(o_Oaci);

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            List<int> l_Id_Perfil = new List<int>();
            l_Id_Perfil.Add((int)EnumPerfil.Informe_Oaci);

            cantidad = oT_Genm_Usuario.T_GENM_PERFILES.Where(p => l_Id_Perfil.Any(cord => cord == p.ID_PERFIL)).Count();

            if (cantidad > 0)
            {
                o_Oaci.FLG_HABILITAR = true;
            }

            if (Id_Persona == o_Oaci.ID_PERSONA_NATURAL)
            {
                o_Oaci.FLG_USUARIO = true;
            }

            o_Oaci.FLG_META_CT = true;

            return View(o_Oaci);
        }

        [UserSystemAttribute]
        public ActionResult IndexDL(string Index = "")
        {
            int cantidad = 0;
            int Id_Persona = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();
            o_Oaci.XID_INFORME_OACI = Index;
            o_Oaci.XID_TRABAJADOR = VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR;

            o_Oaci = new T_GENM_INFORME_OACI_LN().prd_get_informe_oaci(o_Oaci);

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            List<int> l_Id_Perfil = new List<int>();
            l_Id_Perfil.Add((int)EnumPerfil.Informe_Oaci);

            cantidad = oT_Genm_Usuario.T_GENM_PERFILES.Where(p => l_Id_Perfil.Any(cord => cord == p.ID_PERFIL)).Count();

            if (cantidad > 0)
            {
                o_Oaci.FLG_HABILITAR = true;
            }

            if (Id_Persona == o_Oaci.ID_PERSONA_NATURAL)
            {
                o_Oaci.FLG_USUARIO = true;
            }
            o_Oaci.FLG_META_DL = true;

            return View(o_Oaci);
        }

        [UserSystemAttribute]
        public ActionResult IndexUser(string Index = "")
        {
            int cantidad = 0;
            int Id_Persona = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();
            o_Oaci.XID_INFORME_OACI = Index;
            o_Oaci.XID_TRABAJADOR = VariablesWeb.oT_Genm_Usuario.XID_TRABAJADOR;

            o_Oaci = new T_GENM_INFORME_OACI_LN().prd_get_informe_oaci(o_Oaci);

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            List<int> l_Id_Perfil = new List<int>();
            l_Id_Perfil.Add((int)EnumPerfil.Informe_Oaci);

            cantidad = oT_Genm_Usuario.T_GENM_PERFILES.Where(p => l_Id_Perfil.Any(cord => cord == p.ID_PERFIL)).Count();

            if (cantidad > 0)
            {
                o_Oaci.FLG_HABILITAR = true;
            }

            if (Id_Persona == o_Oaci.ID_PERSONA_NATURAL)
            {
                o_Oaci.FLG_USUARIO = true;
            }
            o_Oaci.FLG_META_USER = true;

            return View(o_Oaci);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarMeta(string Index)
        {
            List<T_GENM_META_OACI> l_Meta = new List<T_GENM_META_OACI>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Meta = new T_GENM_META_OACI_LN().prd_sel_meta_oaci(Index);

            }

            return Json(new { l_Meta = l_Meta });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarMetaDL(string Index)
        {
            List<T_GENM_META_OACI> l_Meta = new List<T_GENM_META_OACI>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Meta = new T_GENM_META_OACI_LN().prd_sel_meta_oaci(Index);

            }

            return Json(new { l_Meta = l_Meta });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarActividad(string Index)
        {
            List<T_GEND_ACTIVIDAD_OACI> l_Actividad = new List<T_GEND_ACTIVIDAD_OACI>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Actividad = new T_GEND_ACTIVIDAD_OACI_LN().prd_lista_actividad(Index);
            }

            return Json(new { l_Actividad = l_Actividad });
        }

        [UserSystemAttribute]
        public ActionResult Actividad(string Index = "", string InActividad = "")
        {
            T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();

            int Id_Persona = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            var Genm_Oaci = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);

            if (DataUtil.NullString(InActividad).Trim().Equals(string.Empty))
            {
                o_Actividad.XID_ACTIVIDAD_OACI = DataUtil.NullString(InActividad);

            }
            else
            {
                o_Actividad.XID_ACTIVIDAD_OACI = DataUtil.NullString(InActividad);
                o_Actividad = new T_GEND_ACTIVIDAD_OACI_LN().prd_get_actividad_oaci(o_Actividad);
                o_Actividad.FLG_MODIFICAR = o_Actividad.ID_PROPIETARIO == Id_Persona ? true : false;
            }
            //o_Actividad.ID_ESTADO_SEGUIMIENTO = Id_Seguimiento;
            o_Actividad.ID_OTRA_DIFICULTAD = (int)EnumOtroCampo.Otro;
            o_Actividad.l_T_MAE_EST_ACTIVIDAD_OACI = new T_MAE_EST_ACTIVIDAD_OACI_LN().prd_lista_estado();
            o_Actividad.l_T_MAE_DIFICULTAD_OACI = new T_MAE_DIFICULTAD_OACI_LN().prd_get_dificultad_oaci();

            o_Actividad.XID_META_OACI = Genm_Oaci.XID_META_OACI;
            o_Actividad.META = Genm_Oaci.META;
            o_Actividad.ANIO_MES_META = Genm_Oaci.ANIO_MES_META;
            o_Actividad.FLG_PROCESO = o_Actividad.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Proceso ? true : false;
            o_Actividad.FLG_COORDINADOR = Genm_Oaci.FLG_COORDINADOR;
            o_Actividad.FLG_DIRECTOR = Genm_Oaci.FLG_DIRECTOR;

            return PartialView("Actividad", o_Actividad);
        }

        [UserSystemAttribute]
        public ActionResult ActividadUser(string Index = "", string InActividad = "")
        {
            T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();

            int Id_Persona = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            var Genm_Oaci = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);

            if (DataUtil.NullString(InActividad).Trim().Equals(string.Empty))
            {
                o_Actividad.XID_ACTIVIDAD_OACI = DataUtil.NullString(InActividad);

            }
            else
            {
                o_Actividad.XID_ACTIVIDAD_OACI = DataUtil.NullString(InActividad);
                o_Actividad = new T_GEND_ACTIVIDAD_OACI_LN().prd_get_actividad_oaci(o_Actividad);
                o_Actividad.FLG_MODIFICAR = o_Actividad.ID_PROPIETARIO == Id_Persona ? true : false;
            }
            //o_Actividad.ID_ESTADO_SEGUIMIENTO = Id_Seguimiento;
            o_Actividad.ID_OTRA_DIFICULTAD = (int)EnumOtroCampo.Otro;
            o_Actividad.l_T_MAE_EST_ACTIVIDAD_OACI = new T_MAE_EST_ACTIVIDAD_OACI_LN().prd_lista_estado();
            o_Actividad.l_T_MAE_DIFICULTAD_OACI = new T_MAE_DIFICULTAD_OACI_LN().prd_get_dificultad_oaci();

            o_Actividad.XID_META_OACI = Genm_Oaci.XID_META_OACI;
            o_Actividad.META = Genm_Oaci.META;
            o_Actividad.ANIO_MES_META = Genm_Oaci.ANIO_MES_META;
            o_Actividad.FLG_PROCESO = o_Actividad.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Proceso ? true : false;
            o_Actividad.FLG_COORDINADOR = Genm_Oaci.FLG_COORDINADOR;
            o_Actividad.FLG_DIRECTOR = Genm_Oaci.FLG_DIRECTOR;

            return PartialView("ActividadUser", o_Actividad);
        }

        [UserSystemAttribute]
        public ActionResult ActividadDL(string Index = "", string InActividad = "")
        {
            T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();

            int Id_Persona = VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL;

            var Genm_Oaci = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);

            if (DataUtil.NullString(InActividad).Trim().Equals(string.Empty))
            {
                o_Actividad.XID_ACTIVIDAD_OACI = DataUtil.NullString(InActividad);

            }
            else
            {
                o_Actividad.XID_ACTIVIDAD_OACI = DataUtil.NullString(InActividad);
                o_Actividad = new T_GEND_ACTIVIDAD_OACI_LN().prd_get_actividad_oaci(o_Actividad);
                o_Actividad.FLG_MODIFICAR = o_Actividad.ID_PROPIETARIO == Id_Persona ? true : false;
            }
            //o_Actividad.ID_ESTADO_SEGUIMIENTO = Id_Seguimiento;
            o_Actividad.ID_OTRA_DIFICULTAD = (int)EnumOtroCampo.Otro;
            o_Actividad.l_T_MAE_EST_ACTIVIDAD_OACI = new T_MAE_EST_ACTIVIDAD_OACI_LN().prd_lista_estado();
            o_Actividad.l_T_MAE_DIFICULTAD_OACI = new T_MAE_DIFICULTAD_OACI_LN().prd_get_dificultad_oaci();

            o_Actividad.XID_META_OACI = Genm_Oaci.XID_META_OACI;
            o_Actividad.META = Genm_Oaci.META;
            o_Actividad.ANIO_MES_META = Genm_Oaci.ANIO_MES_META;
            o_Actividad.FLG_PROCESO = o_Actividad.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Proceso ? true : false;
            o_Actividad.FLG_COORDINADOR = Genm_Oaci.FLG_COORDINADOR;
            o_Actividad.FLG_DIRECTOR = Genm_Oaci.FLG_DIRECTOR;

            return PartialView("ActividadDL", o_Actividad);
        }

        [UserSystemAttribute]
        public ActionResult AsignarRespDL(string Index = "")
        {
            int Id_Persona = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);

            var Genm_Oaci = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);

            T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();

            o_Actividad.l_T_GENM_TRABAJADOR = new T_GENM_INFORME_OACI_LN().prd_lista_persona_dl(Id_Persona);

            o_Actividad.XID_META_OACI = Genm_Oaci.XID_META_OACI;
            o_Actividad.META = Genm_Oaci.META;

            return PartialView("AsignarRespDL", o_Actividad);
        }

        [UserSystemAttribute]
        public ActionResult AsignarRespCT(string Index = "")
        {
            int Id_Persona = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);

            var Genm_Oaci = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);

            T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();

            o_Actividad.l_T_GENM_TRABAJADOR = new T_GENM_INFORME_OACI_LN().prd_lista_persona_ct(Id_Persona);

            o_Actividad.XID_META_OACI = Genm_Oaci.XID_META_OACI;
            o_Actividad.META = Genm_Oaci.META;

            return PartialView("AsignarRespCT", o_Actividad);
        }

        [UserSystemAttribute]
        public ActionResult Meta(string Index = "")
        {
            T_GENM_META_OACI o_Meta = new T_GENM_META_OACI();

            o_Meta.XID_META_OACI = Index;

            if (!DataUtil.NullString(o_Meta.XID_META_OACI).Trim().Equals(string.Empty))
            {
                o_Meta = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);
                //o_Meta.FLG_VISTA = o_Meta.ID_PERSONA_NATURAL == VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL ? true : false;
            }
            return PartialView("Meta", o_Meta);
        }

        [UserSystemAttribute]
        public ActionResult MetaUser(string Index = "")
        {
            T_GENM_META_OACI o_Meta = new T_GENM_META_OACI();

            o_Meta.XID_META_OACI = Index;

            if (!DataUtil.NullString(o_Meta.XID_META_OACI).Trim().Equals(string.Empty))
            {
                o_Meta = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);
                //o_Meta.FLG_VISTA = o_Meta.ID_PERSONA_NATURAL == VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL ? true : false;
            }
            return PartialView("MetaUser", o_Meta);
        }

        [UserSystemAttribute]
        public ActionResult MetaDL(string Index = "")
        {
            T_GENM_META_OACI o_Meta = new T_GENM_META_OACI();

            o_Meta.XID_META_OACI = Index;

            if (!DataUtil.NullString(o_Meta.XID_META_OACI).Trim().Equals(string.Empty))
            {
                o_Meta = new T_GENM_META_OACI_LN().prd_get_meta_oaci(Index);
                //o_Meta.FLG_VISTA = o_Meta.ID_PERSONA_NATURAL == VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL ? true : false;
            }
            return PartialView("MetaDL", o_Meta);
        }

        [UserSystemAttribute]
        public ActionResult ListaActividad(string Index1, string Index2, string Index3)
        {
            T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();
            o_Actividad.META = Index1.Split('^')[0];
            o_Actividad.ACTIVIDAD = Index1.Split('^')[1];
            o_Actividad.ENTREGABLE = Index1.Split('^')[2];
            o_Actividad.FECHA_PROGRAMA_INICIO = DataUtil.ObjectToDateTimeNull(Index1.Split('^')[3]);

            o_Actividad.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(Index2.Split('^')[0]);
            o_Actividad.FECHA_CUMPLIDO = DataUtil.ObjectToDateTimeNull(Index2.Split('^')[1]);
            o_Actividad.EVIDENCIA = Index2.Split('^')[2];
            o_Actividad.COMENTARIO = Index2.Split('^')[3];
            //o_Actividad.ID_DIFICULTAD_OACI = Index2.Split('^')[3];
            o_Actividad.l_T_MAE_EST_ACTIVIDAD_OACI = new T_MAE_EST_ACTIVIDAD_OACI_LN().prd_lista_estado();
            o_Actividad.FLG_MODIFICAR = true;
            o_Actividad.XID_ACTIVIDAD_OACI = DataUtil.NullString(Index3);

            return PartialView("Actividad", o_Actividad);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveInforme(string oInforme, string lActividad, List<HttpPostedFileBase> Documento_Honorario)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string Id_Informe_Oaci = "";

            try
            {
                T_GENM_INFORME_OACI objInforme = JsonConvert.DeserializeObject<T_GENM_INFORME_OACI>(oInforme);
                List<T_GEND_ACTIVIDAD_OACI> list_Actividad = JsonConvert.DeserializeObject<List<T_GEND_ACTIVIDAD_OACI>>(lActividad);

                //if (DataUtil.NullString(objInforme.XID_INFORME_OACI).Trim().Equals(string.Empty))
                //{
                //    if (Documento_Honorario == null)
                //    {
                //        lista.Add("*", "Debe subir un archivo");
                //        return Json(new
                //        {
                //            rpta = false,
                //            errores = lista
                //        }, JsonRequestBehavior.AllowGet);
                //    }
                //}

                T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                //Datos del Informe
                o_Informe.ID_PERSONA_NATURAL = objInforme.XID_PERSONA_NATURAL == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_PERSONA_NATURAL.Trim(), VariablesWeb.AuthKey));
                o_Informe.ID_DIRECCION_MTC_RRHH = objInforme.XID_DIRECCION_MTC_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_DIRECCION_MTC_RRHH.Trim(), VariablesWeb.AuthKey));
                o_Informe.ID_COORDINACION_TECNICA_RRHH = objInforme.XID_COORDINACION_TECNICA_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_COORDINACION_TECNICA_RRHH.Trim(), VariablesWeb.AuthKey));
                o_Informe.DESC_ANIO = DataUtil.ObjectToStringTryParse(objInforme.DESC_ANIO).ToUpper();
                o_Informe.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(objInforme.DESC_DIRECCION_MTC).ToUpper();
                o_Informe.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(objInforme.DESC_COORDINACION).ToUpper();
                o_Informe.ID_MES = DataUtil.ObjectToIntTryParse(objInforme.ID_MES);
                o_Informe.FECHA_INFORME_INICIO = objInforme.FECHA_INFORME_INICIO;
                o_Informe.FECHA_INFORME_FINAL = objInforme.FECHA_INFORME_FINAL;
                o_Informe.DESC_MES = DataUtil.ObjectToStringTryParse(objInforme.DESC_MES);
                o_Informe.NOMBRES = DataUtil.ObjectToStringTryParse(objInforme.NOMBRES);
                o_Informe.FEC_REG = Variables.FechaHoy;
                o_Informe.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.FEC_ACT = Variables.FechaHoy;
                o_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.FLG_ESTADO = true;
                o_Informe.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(objInforme.ID_SEGUIMIENTO_OACI);

                //Datos de la Actividad
                List<T_GEND_ACTIVIDAD_OACI> l_Actividad = new List<T_GEND_ACTIVIDAD_OACI>();
                if (list_Actividad != null)
                {
                    foreach (T_GEND_ACTIVIDAD_OACI objActividad in list_Actividad)
                    {
                        T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();

                        if (DataUtil.NullString(objActividad.XID_ACTIVIDAD_OACI).Trim().Equals(string.Empty))
                        {
                            o_Actividad.ID_ACTIVIDAD_OACI = 0;
                        }
                        else
                        {
                            o_Actividad.ID_ACTIVIDAD_OACI = Convert.ToInt32(CShrapEncryption.DecryptString(objActividad.XID_ACTIVIDAD_OACI, VariablesWeb.AuthKey));
                        }

                        o_Actividad.ITEM = DataUtil.ObjectToIntTryParse(objActividad.ITEM);
                        o_Actividad.META = DataUtil.ObjectToStringTryParse(objActividad.META);
                        o_Actividad.ACTIVIDAD = DataUtil.ObjectToStringTryParse(objActividad.ACTIVIDAD);
                        o_Actividad.ENTREGABLE = DataUtil.ObjectToStringTryParse(objActividad.ENTREGABLE);
                        //o_Actividad.XFECHA_PROGRAMA = objActividad.XFECHA_PROGRAMA;
                        o_Actividad.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(objActividad.ID_EST_ACTIVIDAD_OACI);
                        o_Actividad.XFECHA_CUMPLE = DataUtil.NullString(objActividad.XFECHA_CUMPLE).Trim().Equals(string.Empty) == true ? "0" : Convert.ToDateTime(objActividad.XFECHA_CUMPLE).ToString("dd'/'MM'/'yyyy");
                        o_Actividad.EVIDENCIA = DataUtil.ObjectToStringTryParse(objActividad.EVIDENCIA);
                        o_Actividad.COMENTARIO = DataUtil.ObjectToStringTryParse(objActividad.COMENTARIO);
                        o_Actividad.ID_DIFICULTAD_OACI = DataUtil.ObjectToIntTryParse(objActividad.ID_DIFICULTAD_OACI);
                        o_Actividad.DESC_DIFICULTAD = o_Actividad.ID_DIFICULTAD_OACI == (int)EnumOtroCampo.Otro ? DataUtil.ObjectToStringTryParse(objActividad.DESC_DIFICULTAD).ToUpper() : DataUtil.ObjectToStringTryParse(objActividad.NOMBRE_DIFICULTAD).ToUpper();
                        o_Actividad.OBS_JEFE = DataUtil.ObjectToStringTryParse(objActividad.OBS_JEFE);
                        o_Actividad.FECHA_PROGRAMA_INICIO = objActividad.FECHA_PROGRAMA_INICIO;
                        o_Actividad.FECHA_PROGRAMA_FINAL = objActividad.FECHA_PROGRAMA_FINAL;
                        l_Actividad.Add(o_Actividad);
                    }
                }

                var xEleActividad = new XElement("ROW",
                            from emp in l_Actividad
                            select new XElement("T_GEND_ACTIVIDAD_OACI",
                                           new XElement("ID_ACTIVIDAD_OACI", emp.ID_ACTIVIDAD_OACI),
                                           new XElement("ITEM", emp.ITEM),
                                           new XElement("META", emp.META),
                                           new XElement("ACTIVIDAD", emp.ACTIVIDAD),
                                           new XElement("ENTREGABLE", emp.ENTREGABLE),
                                           new XElement("FECHA_PROGRAMA_INICIO", DataUtil.ObjectToDateTime(emp.FECHA_PROGRAMA_INICIO).ToString("dd'/'MM'/'yyyy")),
                                           new XElement("FECHA_PROGRAMA_FINAL", DataUtil.ObjectToDateTime(emp.FECHA_PROGRAMA_FINAL).ToString("dd'/'MM'/'yyyy")),
                                           new XElement("ID_EST_ACTIVIDAD_OACI", emp.ID_EST_ACTIVIDAD_OACI),
                                           new XElement("FECHA_CUMPLIDO", emp.XFECHA_CUMPLE),
                                           new XElement("EVIDENCIA", emp.EVIDENCIA),
                                           new XElement("COMENTARIO", emp.COMENTARIO),
                                           new XElement("ID_DIFICULTAD_OACI", emp.ID_DIFICULTAD_OACI),
                                           new XElement("OBS_JEFE", emp.OBS_JEFE),
                                           new XElement("DESC_DIFICULTAD", emp.DESC_DIFICULTAD)
                                       ));


                if (DataUtil.NullString(objInforme.XID_INFORME_OACI).Trim().Equals(string.Empty))
                {

                    result = new T_GENM_INFORME_OACI_LN().prd_insertar_informe(o_Informe, xEleActividad);
                    Id_Informe_Oaci = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(result["Id_Informe"]), VariablesWeb.AuthKey);
                }
                else
                {
                    o_Informe.ID_INFORME_OACI = Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_INFORME_OACI.Trim(), VariablesWeb.AuthKey));

                    result = new T_GENM_INFORME_OACI_LN().prd_update_informe(o_Informe);
                    Id_Informe_Oaci = objInforme.XID_INFORME_OACI;
                }


                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento_Honorario != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento_Honorario)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GENM_ARCHIVO_OACI o_T_Genm_Archivo = new T_GENM_ARCHIVO_OACI();

                                o_T_Genm_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Genm_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Genm_Archivo.FLG_ESTADO = true;
                                o_T_Genm_Archivo.ARCHIVO = message;
                                o_T_Genm_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Genm_Archivo.ID_INFORME_OACI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Informe_Oaci.ToString(), VariablesWeb.AuthKey));


                                resultArchivo = new T_GENM_ARCHIVO_OACI_LN().prd_inserta_file_oaci(o_T_Genm_Archivo);

                                if (!Convert.ToBoolean(resultArchivo["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

                                    lista.Add("*", resultArchivo["message"].ToString());
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }

                            }
                            else
                            {
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }


                        }

                    }

                    if (o_Informe.ID_SEGUIMIENTO_OACI == (int)EnumSeguimientoOaci.Enviado)
                    {
                        StringBuilder MailBody = new StringBuilder();

                        MailBody.Append("<h2><font color='#4B83C8' >Alerta de Envio de Informe OACI</font></h2>");
                        MailBody.Append("<p>Buen dia Estimad@: A continuación se detalla el envio de Infrorme OACI:<br><br>");
                        MailBody.Append("<table>");

                        MailBody.Append("<tr>");
                        MailBody.Append("<td><b>Nombres</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Informe.NOMBRES + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<tr>");
                        MailBody.Append("<td><b>Dirección MTC</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Informe.DESC_DIRECCION_MTC + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<tr>");
                        MailBody.Append("<td><b>Coordinación Técnica</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Informe.DESC_COORDINACION + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<tr>");
                        MailBody.Append("<td><b>Año</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Informe.DESC_ANIO + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<td><b>Mes</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Informe.DESC_MES + "</td>");
                        MailBody.Append("</tr>");


                        MailBody.Append("</table>");

                        MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                        MailBody.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección General de Aeronáutica Civil<br /></strong></font>");

                        CCorreo mail = new CCorreo();
                        result_correo = mail.EnviarArchivoAdjunto("gmauricio@mtc.gob.pe", "", "INFORME OACI", MailBody, "", "", "", null);

                        if (!(bool)result_correo["flag"])
                        {
                            lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);

                        }
                    }




                }
                else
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
                Id_Informe_Oaci = Id_Informe_Oaci
            }, JsonRequestBehavior.AllowGet);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInforme"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName.Split('^')[0];
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileNamex = Path.GetFileName(namefiles);
                string FileName = FileNamex.Substring(0, FileNamex.Length - 4) + extension;

                string NombreArchivopdf = Guid.NewGuid()
                                            + extension;


                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;

                Archivo.SaveAs(Ruta_Documento);

                message = NombreArchivopdf;
                ruta = Ruta_Documento;
                nombre_archivo = FileName;
                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                nombre_archivo = "";
                ruta = "";
            }
            return false;
        }

        public bool DeleteArchivoFisico(string fileName)
        {
            try
            {
                System.IO.File.Delete(fileName);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        [UserSystemAttribute]
        public ActionResult Bandeja()
        {
            int cantidad = 0;

            T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            List<int> l_Id_Perfil = new List<int>();
            l_Id_Perfil.Add((int)EnumPerfil.Informe_Oaci);

            cantidad = oT_Genm_Usuario.T_GENM_PERFILES.Where(p => l_Id_Perfil.Any(cord => cord == p.ID_PERFIL)).Count();

            if (cantidad > 0)
            {
                o_Informe.FLG_HABILITAR = true;
            }

            o_Informe.l_T_GENM_DIRECCION_MTC = new T_GENM_DIRECCION_MTC_LN().prd_lista_direccion_oaci();
            o_Informe.l_T_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();

            return View(o_Informe);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetCoordinacion(int Id_Direccion)
        {
            try
            {
                List<T_GENM_COORDINACION_TECNICA> l_T_GENM_CT = new List<T_GENM_COORDINACION_TECNICA>();

                l_T_GENM_CT = new T_GENM_COORDINACION_TECNICA_LN().prd_lista_coordinacion_oaci(Id_Direccion);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_CT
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

        [UserSystemAttribute]
        public ActionResult BandejaDL()
        {

            T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            ViewBag.Id_Persona = oT_Genm_Usuario.ID_PERSONA_NATURAL;

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            int Id_Ano = new T_MAE_ANO_LN().prd_cb_Ano().Where(p => p.DESCRIPCION == date.Year.ToString()).FirstOrDefault().ID_ANO;

            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(oT_Genm_Usuario.XID_TRABAJADOR);

            var Jefatura = new T_GEND_DIREC_COORDI_LN().prd_lista_encargado(o_Trabajador.ID_TRABAJADOR, Id_Ano);

            if (Jefatura == null)
            {
                o_Informe.l_T_GENM_COORDINACION_TECNICA = new List<T_GENM_COORDINACION_TECNICA>();
                ViewBag.DireccionMtc = null;
            }
            else
            {
                o_Informe.l_T_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA_LN().prd_lista_coordinacion(Id_Ano, Jefatura.ID_DIRECCION_MTC_RRHH);
                ViewBag.DireccionMtc = Jefatura.ID_DIRECCION_MTC_RRHH;
            }



            return View(o_Informe);
        }

        [UserSystemAttribute]
        public ActionResult BandejaUser()
        {

            T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;
            ViewBag.NOMBRE_COMPLETO = oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;

            return View(o_Informe);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaInforme(string Nombre_Completo = "", string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10, string Id_Direccion = "", string Id_CT = "")
        {
            DateTime hoy = DateTime.Now;
            int cantidad = 0;
            int Id_Ano = new T_MAE_ANO_LN().prd_cb_Ano().Where(p => p.DESCRIPCION == hoy.Year.ToString()).FirstOrDefault().ID_ANO;

            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            List<T_GENM_INFORME_OACI> l_Lista_Suceso = new List<T_GENM_INFORME_OACI>();

            List<int> l_Id_Perfil = new List<int>();
            l_Id_Perfil.Add((int)EnumPerfil.Informe_Oaci);

            cantidad = oT_Genm_Usuario.T_GENM_PERFILES.Where(p => l_Id_Perfil.Any(cord => cord == p.ID_PERFIL)).Count();

            if (cantidad > 0)
            {
                l_Lista_Suceso = new T_GENM_INFORME_OACI_LN().prd_pag_informe_admin(Nombre_Completo, oT_Genm_Usuario.ID_PERSONA_NATURAL, str_fec_ini, str_fec_fin, page, pageSize, Id_Direccion, Id_CT);
            }
            else
            {
                var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(oT_Genm_Usuario.XID_TRABAJADOR);

                var Jefatura = new T_GEND_DIREC_COORDI_LN().prd_lista_encargado(o_Trabajador.ID_TRABAJADOR, Id_Ano);
                if (Jefatura != null)
                {
                    if (o_Trabajador.ID_TRABAJADOR == Jefatura.ID_TRABAJADOR)
                    {
                        if (Jefatura.FLG_DIRECTOR)
                        {
                            l_Lista_Suceso = new List<T_GENM_INFORME_OACI>();
                        }
                        else
                        {
                            l_Lista_Suceso = new T_GENM_INFORME_OACI_LN().prd_pag_informe_dl_ct(Nombre_Completo, oT_Genm_Usuario.ID_PERSONA_NATURAL, o_Trabajador.ID_DIRECCION_MTC_RRHH, o_Trabajador.ID_COORDINACION_TECNICA_RRHH, str_fec_ini, str_fec_fin, page, pageSize);
                        }

                    }
                    else
                    {
                        l_Lista_Suceso = new T_GENM_INFORME_OACI_LN().prd_pag_informe_user(Nombre_Completo, oT_Genm_Usuario.ID_PERSONA_NATURAL, str_fec_ini, str_fec_fin, page, pageSize);
                    }

                }
                else
                {
                    l_Lista_Suceso = new T_GENM_INFORME_OACI_LN().prd_pag_informe_user(Nombre_Completo, oT_Genm_Usuario.ID_PERSONA_NATURAL, str_fec_ini, str_fec_fin, page, pageSize);
                }
            }

            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListaInformeDL(string Nombre_Completo = "", string In_CT = "", string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {


            T_GENM_USUARIO oT_Genm_Usuario = VariablesWeb.oT_Genm_Usuario;

            var o_Trabajador = new T_GENM_TRABAJADOR_LN().prd_detalle_personal(oT_Genm_Usuario.XID_TRABAJADOR);

            List<T_GENM_INFORME_OACI> l_Lista_Suceso = new List<T_GENM_INFORME_OACI>();

            int Id_Persona = oT_Genm_Usuario.ID_PERSONA_NATURAL;

            Id_Persona = In_CT.Equals(string.Empty) == true ? oT_Genm_Usuario.ID_PERSONA_NATURAL : 0;

            l_Lista_Suceso = new T_GENM_INFORME_OACI_LN().prd_pag_informe_dl(Nombre_Completo, Id_Persona, In_CT, o_Trabajador.ID_DIRECCION_MTC_RRHH, str_fec_ini, str_fec_fin, page, pageSize);


            pageSize = l_Lista_Suceso.Count == 0 ? 0 : l_Lista_Suceso[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_Suceso, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult DownloadArchivo(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInforme"];

            T_GENM_ARCHIVO_OACI o_Gend_Archivo = new T_GENM_ARCHIVO_OACI_LN().prd_det_files_oaci(Index);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Gend_Archivo.ARCHIVO;

            string ContentType = GetMimeType(o_Gend_Archivo.ARCHIVO.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                //var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO.Split('.')[0], Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + o_Gend_Archivo.DESCRIPCION.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetFechas(int Id_Ano, int Id_Mes)
        {
            DateTime fecha_inicio = new DateTime();
            DateTime fecha_fin = new DateTime();
            try
            {
                fecha_inicio = new DateTime(Id_Ano, Id_Mes, 1);
                fecha_fin = fecha_inicio.AddMonths(1).AddDays(-1);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    rpta = false,
                    errores = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                fecha_inicio = DataUtil.ObjectToDateTime(fecha_inicio).ToString("dd'/'MM'/'yyyy"),
                fecha_fin = DataUtil.ObjectToDateTime(fecha_fin).ToString("dd'/'MM'/'yyyy")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveActividad(T_GENM_INFORME_OACI objInforme, T_GEND_ACTIVIDAD_OACI objActividad)
        {


            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string message = "";
            try
            {
                T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                o_Informe.ID_INFORME_OACI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objInforme.XID_INFORME_OACI, VariablesWeb.AuthKey));
                o_Informe.ID_PERSONA_NATURAL = objInforme.XID_PERSONA_NATURAL == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_PERSONA_NATURAL.Trim(), VariablesWeb.AuthKey));
                o_Informe.ID_DIRECCION_MTC_RRHH = objInforme.XID_DIRECCION_MTC_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_DIRECCION_MTC_RRHH.Trim(), VariablesWeb.AuthKey));
                o_Informe.ID_COORDINACION_TECNICA_RRHH = objInforme.XID_COORDINACION_TECNICA_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_COORDINACION_TECNICA_RRHH.Trim(), VariablesWeb.AuthKey));
                o_Informe.DESC_ANIO = DataUtil.ObjectToStringTryParse(objInforme.DESC_ANIO).ToUpper();
                o_Informe.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(objInforme.DESC_DIRECCION_MTC).ToUpper();
                o_Informe.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(objInforme.DESC_COORDINACION).ToUpper();
                o_Informe.ID_MES = DataUtil.ObjectToIntTryParse(objInforme.ID_MES);
                o_Informe.FECHA_INFORME_INICIO = objInforme.FECHA_INFORME_INICIO;
                o_Informe.FECHA_INFORME_FINAL = objInforme.FECHA_INFORME_FINAL;
                o_Informe.DESC_MES = DataUtil.ObjectToStringTryParse(objInforme.DESC_MES);
                o_Informe.NOMBRES = DataUtil.ObjectToStringTryParse(objInforme.NOMBRES);
                o_Informe.FEC_REG = Variables.FechaHoy;
                o_Informe.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.FEC_ACT = Variables.FechaHoy;
                o_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.FLG_ESTADO = true;
                o_Informe.ID_SEGUIMIENTO_OACI = (int)EnumSeguimientoOaci.Por_Enviar;

                o_Informe.ANIO_MES_INF = DataUtil.ObjectToIntTryParse(o_Informe.DESC_ANIO + DataUtil.ObjectToStringTryParse(o_Informe.ID_MES).PadLeft(2, '0'));

                o_Informe.o_T_GEND_ACTIVIDAD_OACI = new T_GEND_ACTIVIDAD_OACI();

                o_Informe.o_T_GEND_ACTIVIDAD_OACI.FEC_REG = Variables.FechaHoy;
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.FEC_ACT = Variables.FechaHoy;
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.FLG_ESTADO = true;

                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objActividad.XID_ACTIVIDAD_OACI, VariablesWeb.AuthKey));
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_META_OACI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objActividad.XID_META_OACI, VariablesWeb.AuthKey));
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD = objActividad.ACTIVIDAD;
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE = objActividad.ENTREGABLE;
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO = objActividad.FECHA_PROGRAMA_INICIO;
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL = objActividad.FECHA_PROGRAMA_FINAL;

                o_Informe.o_T_GEND_ACTIVIDAD_OACI.XFECHA_CUMPLE = DataUtil.NullString(objActividad.XFECHA_CUMPLE).Trim().Equals(string.Empty) == true ? null : Convert.ToDateTime(objActividad.XFECHA_CUMPLE).ToString("dd'/'MM'/'yyyy");
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.DESC_DIFICULTAD = objActividad.ID_DIFICULTAD_OACI == (int)EnumOtroCampo.Otro ? DataUtil.ObjectToStringTryParse(objActividad.DESC_DIFICULTAD).ToUpper() : DataUtil.ObjectToStringTryParse(objActividad.NOMBRE_DIFICULTAD).ToUpper();
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.OBS_JEFE = DataUtil.ObjectToStringTryParse(objActividad.OBS_JEFE);
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_CUMPLIDO = Convert.ToDateTime(objActividad.XFECHA_CUMPLE);
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI = DataUtil.ObjectToIntTryParse(objActividad.ID_EST_ACTIVIDAD_OACI);
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.EVIDENCIA = DataUtil.ObjectToStringTryParse(objActividad.EVIDENCIA);
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.COMENTARIO = DataUtil.ObjectToStringTryParse(objActividad.COMENTARIO);
                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_DIFICULTAD_OACI = DataUtil.ObjectToIntTryParse(objActividad.ID_DIFICULTAD_OACI);

                o_Informe.o_T_GEND_ACTIVIDAD_OACI.ANIO_MES_META = DataUtil.ObjectToIntTryParse(objActividad.ANIO_MES_META);

                if (o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI != (int)EnumEstActiviOaci.Proceso && o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI != 0)
                {
                    if (!ValidaFechas(o_Informe, out message))
                    {
                        lista.Add("*", message);
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }


                if (DataUtil.NullString(objActividad.XID_ACTIVIDAD_OACI).Trim().Equals(string.Empty))
                {
                    result = new T_GEND_ACTIVIDAD_OACI_LN().prd_insert_actividad(o_Informe.o_T_GEND_ACTIVIDAD_OACI);
                }
                else
                {
                    if (objActividad.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Proceso)
                    {
                        if (o_Informe.ANIO_MES_INF == o_Informe.o_T_GEND_ACTIVIDAD_OACI.ANIO_MES_META)
                        {
                            result = new T_GENM_META_OACI_LN().prd_update_after_meta(o_Informe);
                        }
                        else
                        {
                            result = new T_GENM_META_OACI_LN().prd_update_before_meta(o_Informe);
                        }

                    }
                    else
                    {
                        result = new T_GEND_ACTIVIDAD_OACI_LN().prd_update_actividad(o_Informe.o_T_GEND_ACTIVIDAD_OACI);
                    }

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

        public bool ValidaFechas(T_GENM_INFORME_OACI o_Informe, out string message)
        {
            try
            {
                message = "";
                if (o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Cumplido_Dentro)
                {
                    if (o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_CUMPLIDO >= o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO && o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_CUMPLIDO <= o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL)
                    {
                        return true;
                    }
                    else
                    {
                        message = "La fecha de cumplimiento no coincide con lo seleccionado en el campo estado: CUMPLIDO DENTRO DEL PLAZO";
                        return false;
                    }
                }
                else
                {
                    if (o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_CUMPLIDO > o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL)
                    {
                        return true;
                    }
                    else
                    {
                        message = "La fecha de cumplimiento no coincide con lo seleccionado en el campo estado: CUMPLIDO FUERA DEL PLAZO";
                        return false;
                    }
                }

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAsignaResp(T_GENM_INFORME_OACI objInforme, T_GENM_META_OACI objMeta, T_GEND_ACTIVIDAD_OACI objActividad, List<T_GENM_TRABAJADOR> l_trabajador)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            try
            {
                if (l_trabajador != null)
                {
                    List<T_GENM_TRABAJADOR> l_trabajadores = new List<T_GENM_TRABAJADOR>();

                    foreach (var item in l_trabajador)
                    {
                        T_GENM_TRABAJADOR oTrabajo = new T_GENM_TRABAJADOR();

                        oTrabajo.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.XID_PERSONA_NATURAL, VariablesWeb.AuthKey));
                        oTrabajo.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                        oTrabajo.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                        l_trabajadores.Add(oTrabajo);
                    }

                    var xEleTrabajador = new XElement("ROW",
                           from emp in l_trabajadores
                           select new XElement("T_GENM_TRABAJADOR",
                               new XElement("ID_PERSONA_NATURAL", emp.ID_PERSONA_NATURAL),
                               new XElement("ID_DIRECCION_MTC_RRHH", emp.ID_DIRECCION_MTC_RRHH),
                               new XElement("ID_COORDINACION_TECNICA_RRHH", emp.ID_COORDINACION_TECNICA_RRHH)
                             ));

                    T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                    o_Informe.ID_INFORME_OACI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objInforme.XID_INFORME_OACI, VariablesWeb.AuthKey));
                    o_Informe.ID_DIRECCION_MTC_RRHH = objInforme.XID_DIRECCION_MTC_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_DIRECCION_MTC_RRHH.Trim(), VariablesWeb.AuthKey));
                    o_Informe.ID_COORDINACION_TECNICA_RRHH = objInforme.XID_COORDINACION_TECNICA_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_COORDINACION_TECNICA_RRHH.Trim(), VariablesWeb.AuthKey));
                    o_Informe.DESC_ANIO = DataUtil.ObjectToStringTryParse(objInforme.DESC_ANIO).ToUpper();
                    o_Informe.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(objInforme.DESC_DIRECCION_MTC).ToUpper();
                    o_Informe.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(objInforme.DESC_COORDINACION).ToUpper();
                    o_Informe.ID_MES = DataUtil.ObjectToIntTryParse(objInforme.ID_MES);
                    o_Informe.FECHA_INFORME_INICIO = objInforme.FECHA_INFORME_INICIO;
                    o_Informe.FECHA_INFORME_FINAL = objInforme.FECHA_INFORME_FINAL;
                    o_Informe.DESC_MES = DataUtil.ObjectToStringTryParse(objInforme.DESC_MES);
                    o_Informe.NOMBRES = DataUtil.ObjectToStringTryParse(objInforme.NOMBRES);
                    o_Informe.FEC_REG = Variables.FechaHoy;
                    o_Informe.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Informe.FEC_ACT = Variables.FechaHoy;
                    o_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Informe.FLG_ESTADO = true;
                    o_Informe.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(objInforme.ID_SEGUIMIENTO_OACI);

                    o_Informe.o_T_GENM_META_OACI = new T_GENM_META_OACI();
                    o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR = objMeta.FLG_DIRECTOR;
                    o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR = objMeta.FLG_COORDINADOR;

                    o_Informe.o_T_GEND_ACTIVIDAD_OACI = new T_GEND_ACTIVIDAD_OACI();
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.ID_META_OACI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objActividad.XID_META_OACI, VariablesWeb.AuthKey));
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD = objActividad.ACTIVIDAD;
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE = objActividad.ENTREGABLE;
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO = objActividad.FECHA_PROGRAMA_INICIO;
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL = objActividad.FECHA_PROGRAMA_FINAL;

                    result = new T_GENM_META_OACI_LN().prd_update_meta_resp(o_Informe, xEleTrabajador);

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
        public JsonResult ValidaFechaActividad(T_GEND_ACTIVIDAD_OACI o_Actividad)
        {
            int Id_Estado = 0;
            try
            {

                if (o_Actividad.FECHA_PROGRAMA_FINAL == o_Actividad.FECHA_CUMPLIDO)
                {
                    Id_Estado = (int)EnumEstActiviOaci.Cumplido_Dentro;
                }
                else if (o_Actividad.FECHA_PROGRAMA_FINAL < o_Actividad.FECHA_CUMPLIDO)
                {
                    Id_Estado = (int)EnumEstActiviOaci.Cumplido_Fuera;
                }
                else if (o_Actividad.FECHA_PROGRAMA_FINAL > o_Actividad.FECHA_CUMPLIDO)
                {
                    Id_Estado = (int)EnumEstActiviOaci.Cumplido_Dentro;
                }
                else
                {
                    Id_Estado = (int)EnumEstActiviOaci.Proceso;
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    rpta = false,
                    errores = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                Id_Estado = Id_Estado
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarActividad(string Index)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GEND_ACTIVIDAD_OACI o_Actividad = new T_GEND_ACTIVIDAD_OACI();
                o_Actividad.XID_ACTIVIDAD_OACI = Index;
                o_Actividad.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Actividad.FEC_ACT = Variables.FechaHoy;
                o_Actividad.ITEM = 0;
                o_Actividad.FLG_ESTADO = false;

                result = new T_GEND_ACTIVIDAD_OACI_LN().prd_delete_actividad(o_Actividad);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult EliminarMeta(string Index)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_META_OACI o_Meta = new T_GENM_META_OACI();
                o_Meta.XID_META_OACI = Index;
                o_Meta.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Meta.FEC_ACT = Variables.FechaHoy;
                o_Meta.ITEM = 0;
                o_Meta.FLG_ESTADO = false;

                result = new T_GENM_META_OACI_LN().prd_delete_meta(o_Meta);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult HabilitarInforme(string Index)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {

                T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                o_Informe.XID_INFORME_OACI = Index;
                o_Informe.ID_SEGUIMIENTO_OACI = (int)EnumSeguimientoOaci.Por_Enviar;
                o_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.FEC_ACT = Variables.FechaHoy;
                o_Informe.FLG_ESTADO = true;

                result = new T_GENM_INFORME_OACI_LN().prd_habilitar_informe(o_Informe);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    listaError.Add("*", result["message"].ToString());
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveMeta(T_GENM_INFORME_OACI objInforme, T_GENM_META_OACI objMeta)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string Id_Informe = "";

            try
            {
                T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                o_Informe.o_T_GENM_META_OACI = new T_GENM_META_OACI();

                o_Informe.ID_INFORME_OACI = objInforme.XID_INFORME_OACI == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_INFORME_OACI.Trim(), VariablesWeb.AuthKey));
                o_Informe.ID_PERSONA_NATURAL = objInforme.XID_PERSONA_NATURAL == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_PERSONA_NATURAL.Trim(), VariablesWeb.AuthKey));
                o_Informe.ID_DIRECCION_MTC_RRHH = objInforme.XID_DIRECCION_MTC_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_DIRECCION_MTC_RRHH.Trim(), VariablesWeb.AuthKey));
                o_Informe.ID_COORDINACION_TECNICA_RRHH = objInforme.XID_COORDINACION_TECNICA_RRHH == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objInforme.XID_COORDINACION_TECNICA_RRHH.Trim(), VariablesWeb.AuthKey));
                o_Informe.DESC_ANIO = DataUtil.ObjectToStringTryParse(objInforme.DESC_ANIO).ToUpper();
                o_Informe.DESC_DIRECCION_MTC = DataUtil.ObjectToStringTryParse(objInforme.DESC_DIRECCION_MTC).ToUpper();
                o_Informe.DESC_COORDINACION = DataUtil.ObjectToStringTryParse(objInforme.DESC_COORDINACION).ToUpper();
                o_Informe.ID_MES = DataUtil.ObjectToIntTryParse(objInforme.ID_MES);
                o_Informe.FECHA_INFORME_INICIO = objInforme.FECHA_INFORME_INICIO;
                o_Informe.FECHA_INFORME_FINAL = objInforme.FECHA_INFORME_FINAL;
                o_Informe.DESC_MES = DataUtil.ObjectToStringTryParse(objInforme.DESC_MES);
                o_Informe.NOMBRES = DataUtil.ObjectToStringTryParse(objInforme.NOMBRES);
                o_Informe.FEC_REG = Variables.FechaHoy;
                o_Informe.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.FEC_ACT = Variables.FechaHoy;
                o_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Informe.FLG_ESTADO = true;
                o_Informe.ID_SEGUIMIENTO_OACI = DataUtil.ObjectToIntTryParse(objInforme.ID_SEGUIMIENTO_OACI);

                o_Informe.o_T_GENM_META_OACI.META = objMeta.META;
                o_Informe.o_T_GENM_META_OACI.FECHA_META_INICIO = objMeta.FECHA_META_INICIO;
                o_Informe.o_T_GENM_META_OACI.FECHA_META_FINAL = objMeta.FECHA_META_FINAL;
                o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR = objMeta.FLG_COORDINADOR;
                o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR = objMeta.FLG_DIRECTOR;

                if (!DataUtil.NullString(o_Informe.o_T_GENM_META_OACI.XID_META_OACI).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_META_OACI_LN().prd_update_meta(o_Informe);
                    Id_Informe = objInforme.XID_INFORME_OACI;
                }
                else
                {
                    result = new T_GENM_META_OACI_LN().prd_inserta_meta(o_Informe);
                    Id_Informe = CShrapEncryption.EncryptString(result["Id_Informe"].ToString().Trim(), VariablesWeb.AuthKey);
                }



                /*
                if (DataUtil.NullString(objInforme.XID_INFORME_OACI).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_META_OACI_LN().prd_inserta_meta(o_Informe);
                    Id_Informe = CShrapEncryption.EncryptString(result["Id_Informe"].ToString().Trim(), VariablesWeb.AuthKey);
                    
                    if (DataUtil.ObjectToIntTryParse(objMeta.FLG_COORDINADOR) == 0 && DataUtil.ObjectToIntTryParse(objMeta.FLG_DIRECTOR) == 0)
                    {
                        result = new T_GENM_META_OACI_LN().prd_inserta_meta(o_Informe);
                        Id_Informe = CShrapEncryption.EncryptString(result["Id_Informe"].ToString().Trim(), VariablesWeb.AuthKey);
                    }
                    else
                    {
                        result = new T_GENM_META_OACI_LN().prd_inserta_meta_ct(o_Informe);
                        Id_Informe = CShrapEncryption.EncryptString(result["Id_Informe"].ToString().Trim(), VariablesWeb.AuthKey);
                    }
                }
                else
                {
                    if (DataUtil.NullString(objMeta.XID_META_OACI).Trim().Equals(string.Empty))
                    {
                        if (DataUtil.ObjectToIntTryParse(objMeta.FLG_COORDINADOR) == 0 && DataUtil.ObjectToIntTryParse(objMeta.FLG_DIRECTOR) == 0)
                        {
                            result = new T_GENM_META_OACI_LN().prd_inserta_meta(o_Informe);
                            Id_Informe = CShrapEncryption.EncryptString(result["Id_Informe"].ToString().Trim(), VariablesWeb.AuthKey);
                        }
                        else
                        {
                            result = new T_GENM_META_OACI_LN().prd_inserta_meta_ct(o_Informe);
                            Id_Informe = objInforme.XID_INFORME_OACI;
                        }
                    }
                    else
                    {
                        o_Informe.o_T_GENM_META_OACI.ID_META_OACI = objMeta.XID_META_OACI == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objMeta.XID_META_OACI.Trim(), VariablesWeb.AuthKey));
                        result = new T_GENM_META_OACI_LN().prd_update_meta(o_Informe);
                        Id_Informe = objInforme.XID_INFORME_OACI;
                    }
                    
                }*/


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }


                //CORREO COORDINADOR
                /*
                if (o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR == "1" || o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR == "1")
                {
                    StringBuilder MailBody = new StringBuilder();

                    if (o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR == "1")
                    {
                        MailBody.Append("<h2><font color='#4B83C8' >Alerta de Envio de Informe OACI</font></h2>");
                        MailBody.Append("<p>Buen dia Estimad@: A continuación se detalla la meta registrada por su Coordinador(a) Tecnico(a):<br><br>");
                        MailBody.Append("<table>");
                    }
                    else
                    {
                        MailBody.Append("<h2><font color='#4B83C8' >Alerta de Envio de Informe OACI</font></h2>");
                        MailBody.Append("<p>Buen dia Estimad@: A continuación se detalla la meta registrada por su Director de Línea:<br><br>");
                        MailBody.Append("<table>");
                    }
                    

                    MailBody.Append("<tr>");
                    MailBody.Append("<td><b>Meta</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + objMeta.META + "</td>");
                    MailBody.Append("</tr>");

                    MailBody.Append("<tr>");
                    MailBody.Append("<td><b>Dirección MTC</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + o_Informe.DESC_DIRECCION_MTC + "</td>");
                    MailBody.Append("</tr>");

                    MailBody.Append("<tr>");
                    MailBody.Append("<td><b>Coordinación Técnica</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + o_Informe.DESC_COORDINACION + "</td>");
                    MailBody.Append("</tr>");

                    MailBody.Append("<tr>");
                    MailBody.Append("<td><b>Fecha Meta Inicial</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + DataUtil.ObjectToDateTime(objMeta.FECHA_META_INICIO).ToString("dd'/'MM'/'yyyy") + "</td>");
                    MailBody.Append("</tr>");

                    MailBody.Append("<td><b>Fecha Meta Final</b></td>");
                    MailBody.Append("<td><b>:</b></td>");
                    MailBody.Append("<td>" + DataUtil.ObjectToDateTime(objMeta.FECHA_META_FINAL).ToString("dd'/'MM'/'yyyy") + "</td>");
                    MailBody.Append("</tr>");


                    MailBody.Append("</table>");

                    MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                    MailBody.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección General de Aeronáutica Civil<br /></strong></font>");

                    var Personal = new T_GENM_INFORME_OACI_LN().prd_lista_user_correo(o_Informe.ID_PERSONA_NATURAL, o_Informe.DESC_ANIO, o_Informe.ID_COORDINACION_TECNICA_RRHH, o_Informe.ID_DIRECCION_MTC_RRHH);
                    
                    CCorreo mail = new CCorreo();

                    if (o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR == "1")
                    {
                        result_correo = mail.EnviarArchivoAdjunto(Personal.LOGIN, Personal.CORREO_TRABAJADOR, "INFORME OACI", MailBody, "", "", "", null);
                    }else
                    {
                        result_correo = mail.EnviarArchivoAdjunto(Personal.LOGIN, Personal.NOMBRES, "INFORME OACI", MailBody, "", "", "", null);
                    }
                    

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                }
                */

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
                Id_Informe = Id_Informe,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveAsignaMeta(T_GENM_META_OACI objMeta, T_GEND_ACTIVIDAD_OACI objActividad, List<T_GENM_TRABAJADOR> l_trabajador)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string Id_Informe = "";

            try
            {
                if (l_trabajador != null)
                {
                    List<T_GENM_TRABAJADOR> l_trabajadores = new List<T_GENM_TRABAJADOR>();

                    foreach (var item in l_trabajador)
                    {
                        T_GENM_TRABAJADOR oTrabajo = new T_GENM_TRABAJADOR();

                        oTrabajo.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.XID_PERSONA_NATURAL, VariablesWeb.AuthKey));
                        oTrabajo.ID_DIRECCION_MTC_RRHH = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.XID_DIRECCION_COORDINACION, VariablesWeb.AuthKey));
                        oTrabajo.ID_COORDINACION_TECNICA_RRHH = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.XID_COORDINACION_TECNICA, VariablesWeb.AuthKey));
                        l_trabajadores.Add(oTrabajo);
                    }

                    var xEleTrabajador = new XElement("ROW",
                           from emp in l_trabajadores
                           select new XElement("T_GENM_TRABAJADOR",
                               new XElement("ID_PERSONA_NATURAL", emp.ID_PERSONA_NATURAL),
                               new XElement("ID_DIRECCION_MTC_RRHH", emp.ID_DIRECCION_MTC_RRHH),
                               new XElement("ID_COORDINACION_TECNICA_RRHH", emp.ID_COORDINACION_TECNICA_RRHH)
                             ));

                    T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                    o_Informe.o_T_GENM_META_OACI = new T_GENM_META_OACI();
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI = new T_GEND_ACTIVIDAD_OACI();

                    o_Informe.o_T_GENM_META_OACI.META = objMeta.META;
                    o_Informe.o_T_GENM_META_OACI.FECHA_META_INICIO = objMeta.FECHA_META_INICIO;
                    o_Informe.o_T_GENM_META_OACI.FECHA_META_FINAL = objMeta.FECHA_META_FINAL;

                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD = objActividad.ACTIVIDAD;
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE = objActividad.ENTREGABLE;
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_INICIO = objActividad.FECHA_PROGRAMA_INICIO;
                    o_Informe.o_T_GEND_ACTIVIDAD_OACI.FECHA_PROGRAMA_FINAL = objActividad.FECHA_PROGRAMA_FINAL;

                    o_Informe.FEC_REG = Variables.FechaHoy;
                    o_Informe.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Informe.FEC_ACT = Variables.FechaHoy;
                    o_Informe.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_Informe.FLG_ESTADO = true;
                    o_Informe.ID_SEGUIMIENTO_OACI = (int)EnumSeguimientoOaci.Por_Enviar;
                    o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR = DataUtil.ObjectToStringTryParse(objMeta.FLG_DIRECTOR);
                    o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR = DataUtil.ObjectToStringTryParse(objMeta.FLG_COORDINADOR);

                    result = new T_GENM_META_OACI_LN().prd_asigna_meta(o_Informe, xEleTrabajador);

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


                ////CORREO COORDINADOR
                //if (o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR == "1" || o_Informe.o_T_GENM_META_OACI.FLG_DIRECTOR == "1")
                //{
                //    StringBuilder MailBody = new StringBuilder();

                //    if (o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR == "1")
                //    {
                //        MailBody.Append("<h2><font color='#4B83C8' >Alerta de Envio de Informe OACI</font></h2>");
                //        MailBody.Append("<p>Buen dia Estimad@: A continuación se detalla la meta registrada por su Coordinador(a) Tecnico(a):<br><br>");
                //        MailBody.Append("<table>");
                //    }
                //    else
                //    {
                //        MailBody.Append("<h2><font color='#4B83C8' >Alerta de Envio de Informe OACI</font></h2>");
                //        MailBody.Append("<p>Buen dia Estimad@: A continuación se detalla la meta registrada por su Director de Línea:<br><br>");
                //        MailBody.Append("<table>");
                //    }


                //    MailBody.Append("<tr>");
                //    MailBody.Append("<td><b>Meta</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + objMeta.META + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("<tr>");
                //    MailBody.Append("<td><b>Dirección MTC</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + o_Informe.DESC_DIRECCION_MTC + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("<tr>");
                //    MailBody.Append("<td><b>Coordinación Técnica</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + o_Informe.DESC_COORDINACION + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("<tr>");
                //    MailBody.Append("<td><b>Fecha Meta Inicial</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + DataUtil.ObjectToDateTime(objMeta.FECHA_META_INICIO).ToString("dd'/'MM'/'yyyy") + "</td>");
                //    MailBody.Append("</tr>");

                //    MailBody.Append("<td><b>Fecha Meta Final</b></td>");
                //    MailBody.Append("<td><b>:</b></td>");
                //    MailBody.Append("<td>" + DataUtil.ObjectToDateTime(objMeta.FECHA_META_FINAL).ToString("dd'/'MM'/'yyyy") + "</td>");
                //    MailBody.Append("</tr>");


                //    MailBody.Append("</table>");

                //    MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                //    MailBody.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección General de Aeronáutica Civil<br /></strong></font>");

                //    var Personal = new T_GENM_INFORME_OACI_LN().prd_lista_user_correo(o_Informe.ID_PERSONA_NATURAL, o_Informe.DESC_ANIO, o_Informe.ID_COORDINACION_TECNICA_RRHH, o_Informe.ID_DIRECCION_MTC_RRHH);

                //    CCorreo mail = new CCorreo();

                //    if (o_Informe.o_T_GENM_META_OACI.FLG_COORDINADOR == "1")
                //    {
                //        result_correo = mail.EnviarArchivoAdjunto(Personal.LOGIN, Personal.CORREO_TRABAJADOR, "INFORME OACI", MailBody, "", "", "", null);
                //    }
                //    else
                //    {
                //        result_correo = mail.EnviarArchivoAdjunto(Personal.LOGIN, Personal.NOMBRES, "INFORME OACI", MailBody, "", "", "", null);
                //    }


                //    if (!(bool)result_correo["flag"])
                //    {
                //        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                //        return Json(new
                //        {
                //            rpta = false,
                //            errores = lista
                //        }, JsonRequestBehavior.AllowGet);

                //    }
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
                errores = Utiles.GetErrorsFromModelState(ModelState),
                Id_Informe = Id_Informe,
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult RegistrarMeta()
        {
            int Id_Persona = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);

            T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();
            o_Oaci.o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
            o_Oaci.l_T_GENM_TRABAJADOR = new T_GENM_INFORME_OACI_LN().prd_lista_persona_ct(Id_Persona);
            o_Oaci.o_T_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();

            DateTime hoy = DateTime.Now;
            o_Oaci.DESC_ANIO = hoy.Year.ToString();

            return View(o_Oaci);
        }

        [UserSystemAttribute]
        public ActionResult RegistrarMetaDL(string Index)
        {
            int Id_Persona = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);

            T_GENM_INFORME_OACI o_Oaci = new T_GENM_INFORME_OACI();

            o_Oaci.o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();
            o_Oaci.l_T_GENM_TRABAJADOR = new T_GENM_INFORME_OACI_LN().prd_lista_persona_dl(Id_Persona);
            o_Oaci.o_T_GENM_COORDINACION_TECNICA = new T_GENM_COORDINACION_TECNICA();

            DateTime hoy = DateTime.Now;
            o_Oaci.DESC_ANIO = hoy.Year.ToString();

            return View(o_Oaci);
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarPersonal(string In_Criterio)
        {
            string message = "";
            int Id_Persona = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL);

            In_Criterio = "%" + In_Criterio + "%";
            List<T_GENM_TRABAJADOR> l_Autocomplete = new List<T_GENM_TRABAJADOR>();

            try
            {
                l_Autocomplete = new T_GENM_INFORME_OACI_LN().prd_lista_personal(In_Criterio, Id_Persona);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult SearchPersonal(string In_Criterio)
        {
            string message = "";

            In_Criterio = "%" + In_Criterio + "%";
            List<T_GENM_TRABAJADOR> l_Autocomplete = new List<T_GENM_TRABAJADOR>();

            try
            {
                l_Autocomplete = new T_GENM_INFORME_OACI_LN().prd_search_personal(In_Criterio);
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                l_Autocomplete = l_Autocomplete
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult RptInformeOaci(string In_Id_Informe_Oaci)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "";

            try
            {
                T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();
                o_Informe = new T_GENM_INFORME_OACI_LN().prd_rpt_informe_oaci(In_Id_Informe_Oaci);

                name_excel = "Reporte_Actividades_Entregables_" + o_Informe.DESC_FECHA.ToUpper();
                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add(o_Informe.LOGIN);
                string color = "";
                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("REPORTE DE ACTIVIDADES / ENTREGABLES")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true)
                                  .Font.SetUnderline();

                HojaData.Range("A" + fila + ":J" + fila).Merge();

                //
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Dirección General de Aeronáutica Civil").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Font.SetBold(true);
                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Nombre y Apellido").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                HojaData.Cell("C" + fila).SetValue(o_Informe.NOMBRE_COMPLETO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                ++fila;
                HojaData.Cell("A" + fila).SetValue("Dirección de Línea/Area").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                HojaData.Cell("C" + fila).SetValue(o_Informe.DESC_DIRECCION_MTC + " / " + o_Informe.DESC_COORDINACION).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                ++fila;
                HojaData.Cell("A" + fila).SetValue("Mes").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                HojaData.Cell("C" + fila).SetValue(o_Informe.DESC_MES).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                ++fila;
                HojaData.Cell("A" + fila).SetValue("Fecha").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                HojaData.Cell("C" + fila).SetValue(o_Informe.DESC_FECHA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 35;
                HojaData.Range("A" + fila + ":C" + fila).Merge();
                HojaData.Range("A" + fila + ":C" + fila).SetValue("Distribución de metas programdas")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Range("D" + fila + ":F" + fila).Merge();

                HojaData.Range("D" + fila + ":F" + fila).SetValue("Distribución de actividades programdas")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Range("G" + fila + ":K" + fila).Merge();

                HojaData.Range("G" + fila + ":K" + fila).SetValue("Cumplimiento de actividades")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                ++fila;
                HojaData.Row(fila).Height = 70;
                HojaData.Column("A").Width = 5;
                HojaData.Column("B").Width = 30;
                HojaData.Column("C").Width = 15;
                HojaData.Column("D").Width = 30;
                HojaData.Column("E").Width = 30;
                HojaData.Column("F").Width = 15;
                HojaData.Column("G").Width = 25;
                HojaData.Column("H").Width = 15;
                HojaData.Column("I").Width = 30;
                HojaData.Column("J").Width = 40;
                HojaData.Column("K").Width = 30;

                HojaData.Cell("A" + fila).SetValue("Item").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("B" + fila).SetValue("Metas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("C" + fila).SetValue("Fecha \r\nMetas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);


                HojaData.Cell("D" + fila).SetValue("Actividad").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("E" + fila).SetValue("Producto / entregable \r\nprogramado").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("F" + fila).SetValue("Fecha \r\nProgramada ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("G" + fila).SetValue("Estado\r\n(Cumplido dentro del plazo, \r\nEn proceso, \r\nCumplido fuera del plazo)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("H" + fila).SetValue("Fecha de \r\ncumplimiento").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Cell("I" + fila).SetValue("Medio utilizado / \r\nEvidencia").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Cell("J" + fila).SetValue("Comentario \r\nResaltar en verde (Cumplido dentro del plazo), \r\namarillo (En proceso) o \r\nnaranja (Cumplido fuera del plazo)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Cell("K" + fila).SetValue("Dificultad").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                int contador = 0;
                foreach (var item in o_Informe.l_T_GEND_ACTIVIDAD_OACI)
                {
                    ++fila;
                    ++contador;

                    color = item.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Cumplido_Dentro ? "#92D050" : (item.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Proceso ? "#FFFF00" : "#FFFFFF");

                    HojaData.Row(fila).Height = 45;


                    HojaData.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("B" + fila).SetValue(item.META)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("C" + fila).SetValue(item.XFECHA_META_INICIO + " \r\n" + " al \r\n" + item.XFECHA_META_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("D" + fila).SetValue(item.ACTIVIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("E" + fila).SetValue(item.ENTREGABLE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    if (!DataUtil.ObjectToStringTryParse(item.XFECHA_INICIO).Equals(string.Empty))
                    {
                        HojaData.Cell("F" + fila).SetValue(item.XFECHA_INICIO + " \r\n" + " al \r\n" + item.XFECHA_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    }
                    else
                    {
                        HojaData.Cell("F" + fila).SetValue("")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    }


                    HojaData.Cell("G" + fila).SetValue(item.DESC_ESTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("H" + fila).SetValue(item.XFECHA_CUMPLE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("I" + fila).SetValue(item.EVIDENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("J" + fila).SetValue(item.COMENTARIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("K" + fila).SetValue(item.DESC_DIFICULTAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    //HojaData.Row(fila).AdjustToContents();
                    //HojaData.Column(2).AdjustToContents(fila);
                }


                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                IXLRange contents = HojaData.Range("A14:K100");
                contents.Style.Alignment.WrapText = true;
                /*
                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();*/

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        [UserSystem]
        public ActionResult RptInformeOaciDL(string NOMBRE_COMPLETO, string Id_Persona_Natural, string Id_Direccion, string Id_CT, string str_fec_ini, string str_fec_fin)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "";

            try
            {
                List<T_GENM_INFORME_OACI> o_Informe = new List<T_GENM_INFORME_OACI>();

                string Id_Persona = Id_CT.Equals(string.Empty) == true ? DataUtil.ObjectToStringTryParse(Id_Persona_Natural) : "0";

                o_Informe = new T_GENM_INFORME_OACI_LN().prd_rpt_informe_oaci_dl(NOMBRE_COMPLETO, Id_Persona, Id_Direccion, Id_CT, str_fec_ini, str_fec_fin);

                name_excel = "Reporte_Informes_OACI_" + o_Informe.FirstOrDefault().DESC_FECHA;
                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Informes");
                string color = "";
                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("REPORTE DE METAS / ACTIVIDADES / ENTREGABLES")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Font.SetBold(true)
                                  .Font.SetUnderline();

                HojaData.Range("A" + fila + ":J" + fila).Merge();

                //
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Dirección General de Aeronáutica Civil").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Font.SetBold(true);
                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("Fecha").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                HojaData.Cell("C" + fila).SetValue(o_Informe.FirstOrDefault().DESC_FECHA).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 35;
                HojaData.Range("A" + fila + ":D" + fila).Merge();
                HojaData.Range("A" + fila + ":D" + fila).SetValue("Datos de la Persona")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Range("E" + fila + ":F" + fila).Merge();
                HojaData.Range("E" + fila + ":F" + fila).SetValue("Distribución de metas programdas")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Range("G" + fila + ":I" + fila).Merge();
                HojaData.Range("G" + fila + ":I" + fila).SetValue("Distribución de actividades programdas")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Range("J" + fila + ":N" + fila).Merge();

                HojaData.Range("J" + fila + ":N" + fila).SetValue("Cumplimiento de actividades")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                ++fila;
                HojaData.Row(fila).Height = 70;


                HojaData.Column("A").Width = 5;
                HojaData.Column("B").Width = 45;
                HojaData.Column("C").Width = 40;
                HojaData.Column("D").Width = 40;
                HojaData.Column("E").Width = 30;
                HojaData.Column("F").Width = 15;
                HojaData.Column("G").Width = 30;
                HojaData.Column("H").Width = 30;
                HojaData.Column("I").Width = 15;
                HojaData.Column("J").Width = 30;
                HojaData.Column("K").Width = 15;
                HojaData.Column("L").Width = 30;
                HojaData.Column("M").Width = 40;
                HojaData.Column("N").Width = 30;


                HojaData.Cell("A" + fila).SetValue("Item").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("B" + fila).SetValue("Nombres").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("C" + fila).SetValue("Dirección MTC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("D" + fila).SetValue("Coordinación Tecnica").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Cell("E" + fila).SetValue("Metas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("F" + fila).SetValue("Fecha \r\nMetas").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#EEECE1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);


                HojaData.Cell("G" + fila).SetValue("Actividad").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("H" + fila).SetValue("Producto / entregable \r\nprogramado").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("I" + fila).SetValue("Fecha \r\nProgramada ").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#DBE5F1"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("J" + fila).SetValue("Estado\r\n(Cumplido dentro del plazo, \r\nEn proceso, \r\nCumplido fuera del plazo)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("K" + fila).SetValue("Fecha de \r\ncumplimiento").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Cell("L" + fila).SetValue("Medio utilizado / \r\nEvidencia").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Cell("M" + fila).SetValue("Comentario \r\nResaltar en verde (Cumplido dentro del plazo), \r\namarillo (En proceso) o \r\nnaranja (Cumplido fuera del plazo)").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                HojaData.Cell("N" + fila).SetValue("Dificultad").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D6E3BC"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                int contador = 0;

                foreach (var item in o_Informe)
                {
                    ++fila;
                    ++contador;

                    color = item.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Cumplido_Dentro ? "#92D050" : (item.o_T_GEND_ACTIVIDAD_OACI.ID_EST_ACTIVIDAD_OACI == (int)EnumEstActiviOaci.Proceso ? "#FFFF00" : "#FFFFFF");

                    HojaData.Row(fila).Height = 45;


                    HojaData.Cell("A" + fila).SetValue(contador)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("B" + fila).SetValue(item.NOMBRE_COMPLETO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("C" + fila).SetValue(item.DESC_DIRECCION_MTC)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("D" + fila).SetValue(item.DESC_COORDINACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("E" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.META)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("F" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.XFECHA_META_INICIO + " \r\n" + " al \r\n" + item.o_T_GEND_ACTIVIDAD_OACI.XFECHA_META_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("G" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.ACTIVIDAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("H" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.ENTREGABLE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    if (!DataUtil.ObjectToStringTryParse(item.o_T_GEND_ACTIVIDAD_OACI.XFECHA_INICIO).Equals(string.Empty))
                    {
                        HojaData.Cell("I" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.XFECHA_INICIO + " \r\n" + " al \r\n" + item.o_T_GEND_ACTIVIDAD_OACI.XFECHA_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    }
                    else
                    {
                        HojaData.Cell("I" + fila).SetValue("")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                    }


                    HojaData.Cell("J" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.DESC_ESTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("K" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.XFECHA_CUMPLE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("L" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.EVIDENCIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("M" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.COMENTARIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("N" + fila).SetValue(item.o_T_GEND_ACTIVIDAD_OACI.DESC_DIFICULTAD)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    //HojaData.Row(fila).AdjustToContents();
                    //HojaData.Column(2).AdjustToContents(fila);
                }


                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                IXLRange contents = HojaData.Range("A14:K100");
                contents.Style.Alignment.WrapText = true;
                /*
                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();*/

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }

        [UserSystem]
        public ActionResult RptInformeOaciAdmin(string NOMBRE_COMPLETO, string Id_Direccion, string Id_CT, string str_fec_ini, string str_fec_fin)
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "";

            try
            {
                T_GENM_INFORME_OACI o_Informe = new T_GENM_INFORME_OACI();

                //string Id_Persona = Id_CT.Equals(string.Empty) == true ? DataUtil.ObjectToStringTryParse(Id_Persona_Natural) : "0";

                o_Informe = new T_GENM_INFORME_OACI_LN().prd_rpt_informe_admin(NOMBRE_COMPLETO, Id_Direccion, Id_CT, str_fec_ini, str_fec_fin);

                name_excel = "Reporte_Informes_OACI";
                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("Informes");
                string color = "";

                string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                string[] Celda_Excel = new string[100];

                #region Generamos_Celdas_Alfabeto - EXCEL
                /*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

                int cont_vector = 0;
                int pos = 0;
                for (int i = 0; i <= Alfabeto.Length; i++)
                {
                    if (cont_vector >= Alfabeto.Length)
                    {
                        if (i == Alfabeto.Length)
                        {
                            i = 0;
                            Celda_Excel[cont_vector] = Celda_Excel[pos].ToString() + Alfabeto.Substring(i, 1);
                            pos++;
                        }
                        else
                            Celda_Excel[cont_vector] = Celda_Excel[pos - 1].ToString() + Alfabeto.Substring(i, 1);
                    }
                    else
                        Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

                    if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
                    else break;
                }

                #endregion


                var fila = 4;

                ++fila;
                HojaData.Range("A" + fila + ":D" + fila).Merge();
                HojaData.Range("A" + fila + ":D" + fila).SetValue("Reporte de Informes OACI - " + o_Informe.l_T_MAE_ANO[0].DESCRIPCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Font.SetBold(true);

                ++fila;
                ++fila;
                HojaData.Row(fila).Height = 35;


                HojaData.Column("A").Width = 5;
                HojaData.Column("B").Width = 45;
                HojaData.Column("C").Width = 45;
                HojaData.Column("D").Width = 55;
                HojaData.Column("E").Width = 15;
                HojaData.Column("F").Width = 15;
                HojaData.Column("G").Width = 15;
                HojaData.Column("H").Width = 15;
                HojaData.Column("I").Width = 15;
                HojaData.Column("J").Width = 15;
                HojaData.Column("K").Width = 15;
                HojaData.Column("L").Width = 15;
                HojaData.Column("M").Width = 15;
                HojaData.Column("N").Width = 15;
                HojaData.Column("O").Width = 15;
                HojaData.Column("P").Width = 15;
                HojaData.Column("Q").Width = 15;

                HojaData.Cell("A" + fila).SetValue("N°").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#BFBFBF"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("B" + fila).SetValue("DIRECCIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#BFBFBF"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("C" + fila).SetValue("AREA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#BFBFBF"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);
                HojaData.Cell("D" + fila).SetValue("APELLIDOS Y NOMBRES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#BFBFBF"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                //fila = 9;
                int columna = fila;
                int puntero_alfabeth = 3;

                foreach (var itemMes in o_Informe.l_T_MAE_MES)
                {
                    HojaData.Cell(Celda_Excel[puntero_alfabeth + 1] + columna.ToString()).SetValue(itemMes.DESCRIPCION).Style
                        .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#BFBFBF"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin); ;
                    puntero_alfabeth = puntero_alfabeth + 1;
                }


                int contador = 0;

                foreach (var item in o_Informe.l_T_GENM_TRABAJADOR)
                {
                    ++fila;
                    ++contador;

                    color = item.DESC_TIPO_CONTRATO == "D" ? "#9BC2E6" : (item.DESC_TIPO_CONTRATO == "C" ? "#C6E0B4" : "#FFFFFF");

                    HojaData.Cell("A" + fila).SetValue(contador).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("B" + fila).SetValue(item.DIRECCION_MTC_RRHH).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("C" + fila).SetValue(item.COORDINACION_TECNICA_RRHH).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    HojaData.Cell("D" + fila).SetValue(item.NOMBRE_COMPLETO).Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Thin);

                    columna = fila;
                    puntero_alfabeth = 3;

                    foreach (var itemMes in o_Informe.l_T_MAE_MES)
                    {
                        string estado = (o_Informe.l_T_GENM_INFORME_OACI.Where(p => p.ID_PERSONA_NATURAL == item.ID_PERSONA_NATURAL
                                                                                   && p.ID_MES == itemMes.ID_MES).Count()) == 0 ? "SIN REGISTRO"
                                               : ((o_Informe.l_T_GENM_INFORME_OACI.Where(p => p.ID_PERSONA_NATURAL == item.ID_PERSONA_NATURAL
                                                                                   && p.ID_MES == itemMes.ID_MES
                                                                                   && p.ID_SEGUIMIENTO_OACI == 1).Count() > 0) ? "POR ENVIAR" : "ENVIADO");

                        string color_estado = (o_Informe.l_T_GENM_INFORME_OACI.Where(p => p.ID_PERSONA_NATURAL == item.ID_PERSONA_NATURAL
                                                                                   && p.ID_MES == itemMes.ID_MES).Count()) == 0 ? "#FFFFFF"
                                               : ((o_Informe.l_T_GENM_INFORME_OACI.Where(p => p.ID_PERSONA_NATURAL == item.ID_PERSONA_NATURAL
                                                                                   && p.ID_MES == itemMes.ID_MES
                                                                                   && p.ID_SEGUIMIENTO_OACI == 1).Count() > 0) ? "#F8BDA8" : "#A7FBD1");

                        HojaData.Cell(Celda_Excel[puntero_alfabeth + 1] + columna.ToString()).SetValue(estado).Style
                            .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                      .Alignment.SetVertical(XLAlignmentVerticalValues.Center)
                                      .Fill.SetBackgroundColor(XLColor.FromHtml(color_estado))
                                      .Border.SetOutsideBorder(XLBorderStyleValues.Thin); ;
                        puntero_alfabeth = puntero_alfabeth + 1;
                    }

                }


                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                IXLRange contents = HojaData.Range("A14:K100");
                contents.Style.Alignment.WrapText = true;
                /*
                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();*/

            }
            catch
            {

            }

            using (MemoryStream stream = new MemoryStream())
            {
                HojaExcel.SaveAs(stream);

                return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", name_excel.ToString() + ".xlsx");
            }

        }
    }
}
