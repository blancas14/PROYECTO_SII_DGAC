using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class InspeccionMedicoController : baseController
    {
        public int coordinacion_tecnica_id = (int)EnumCoordinacionTecnica.Operaciones;
        public string x_coordinacion_tecnica_id = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse((int)EnumCoordinacionTecnica.Operaciones), VariablesWeb.AuthKey);

        [UserSystem]
        public ActionResult Index(string Index = "")
        {
            if (Index.Trim() == "")
            {
                return HttpNotFound("No se suministro el parámetro correcto.");
            }

            T_GENM_PLAN_ANUAL_MEDICO o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO();
            o_Plan_Anual.XID_PLAN_MEDICO = Index;
            o_Plan_Anual.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;

            o_Plan_Anual = new T_GENM_PLAN_ANUAL_MEDICO_LN().prd_get_data_plan_anual(o_Plan_Anual);

            o_Plan_Anual.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();

            var mes_pa = DateTime.Now.Month.ToString();
            o_Plan_Anual.ID_MES = Convert.ToInt32(mes_pa);

            return View(o_Plan_Anual);
        }

        [UserSystem]
        public ActionResult Calendario(T_GENM_PLAN_ANUAL_MEDICO o_Plan_Medico)
        {
            List<int> l_Id_Giro = new List<int>();
            List<int> l_Id_Habilitacion = new List<int>();
            foreach (string objg in o_Plan_Medico.XID_GIRO.Split(','))
            {
                l_Id_Giro.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[0], VariablesWeb.AuthKey)));
                l_Id_Habilitacion.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objg.Split('^')[1], VariablesWeb.AuthKey)));
            }

            List<int> l_Id_Persona_Juridica = new List<int>();
            foreach (string objp in o_Plan_Medico.XID_PERSONA_JURIDICA.Split(','))
            {
                l_Id_Persona_Juridica.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objp.Split('^')[0], VariablesWeb.AuthKey)));
            }

            List<int> l_Id_Aerodromo = new List<int>();
            if (DataUtil.ObjectToStringTryParse(o_Plan_Medico.XID_AERODROMO).Equals(string.Empty))
            {
                l_Id_Aerodromo.Add(0);
            }
            else
            {
                foreach (string objp in o_Plan_Medico.XID_AERODROMO.Split(','))
                {
                    l_Id_Aerodromo.Add(DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objp.Split('^')[0], VariablesWeb.AuthKey)));
                }
            }

            T_GENM_PROGRAMACION_MEDICO o_Programacion = new T_GENM_PROGRAMACION_MEDICO();

            o_Programacion.XID_GIRO = String.Join(",", l_Id_Giro.ToArray());
            o_Programacion.XID_HABILITACION = String.Join(",", l_Id_Habilitacion.ToArray());
            o_Programacion.XID_PERSONA_JURIDICA = String.Join(",", l_Id_Persona_Juridica.ToArray());
            o_Programacion.XID_AERODROMO = String.Join(",", l_Id_Aerodromo.ToArray());
            o_Programacion.ID_MES = o_Plan_Medico.ID_MES;
            o_Programacion.ID_PERSONA_NATURAL = o_Plan_Medico.ID_PERSONA_NATURAL;
            o_Programacion.l_T_Mae_Tipo_Actividad = new T_GEND_ACTIVIDAD_DS_LN().prd_sel_tipo_actividad_x_coord(x_coordinacion_tecnica_id).Where(item => item.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada || item.ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada).ToList();
            o_Programacion.l_T_Mae_Estado_Actividad = new T_MAE_ESTADO_ACTIVIDAD_DS_LN().prd_select_est_actividad_ds();

            return PartialView("_Calendario", o_Programacion);
        }

        [UserSystem]
        [AjaxOnly]
        public ActionResult GetActividades(T_GENM_PROGRAMACION_MEDICO o_Programacion)
        {
            var Actividades = new T_GENM_PROGRAMACION_MEDICO();
            
            Actividades = new T_GENM_PROGRAMACION_MEDICO_LN().prd_select_programacion(o_Programacion);
            Actividades.l_T_Genm_Programacion_Medico = Actividades.l_T_Genm_Programacion_Medico.Where(p => p.ID_ESTADO_ACTIVIDAD_DS == 2).ToList();

            T_GENM_PROGRAMACION_MEDICO o_Actividades = new T_GENM_PROGRAMACION_MEDICO();
            o_Actividades.l_T_Genm_Programacion_Medico = new List<T_GENM_PROGRAMACION_MEDICO>();
            foreach (T_GENM_PROGRAMACION_MEDICO o_Actividad in Actividades.l_T_Genm_Programacion_Medico)
            {
                o_Actividad.color = fn_ColorActividad(o_Actividad.FLG_CUMPLIDO, o_Actividad.ID_TIPO_ACTIVIDAD_DS, (DateTime)o_Actividad.FECHA_FIN, o_Actividad.XID_PROGRAMACION_MEDICO);
                o_Actividades.l_T_Genm_Programacion_Medico.Add(o_Actividad);
            }

            return Json(new { Actividades = o_Actividades }, JsonRequestBehavior.AllowGet);
        }

        private string fn_ColorActividad(bool FLG_CUMPLIDO, int ID_TIPO_ACTIVIDAD_DS, DateTime FECHA_FIN, string XID_ACTIVIDAD_DS)
        {
            bool levantamiento = new T_GENM_INSPECCION_MEDICO_LN().prd_get_inspeccion_levantada(XID_ACTIVIDAD_DS);

            string color;
            if (ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_Programada || ID_TIPO_ACTIVIDAD_DS == (int)EnumTipoActividad.Id_NoProgramada)
            {
                if (FLG_CUMPLIDO)
                {
                    if (levantamiento)
                    {
                        color = "#42855A";
                    }
                    else
                    {
                        color = "#FE9A2E";
                    }
                }
                else
                {
                    if (FECHA_FIN >= DateTime.Now)
                    {
                        color = "#DFE76F";
                    }
                    else
                    {
                        color = "#F83F51";
                    }
                }
            }
            else
            {
                color = "#777";
            }

            return color;
        }

        [UserSystemAttribute]
        public ActionResult InspeccionProgramada(string Index = "")
        {
            T_GENM_INSPECCION_MEDICO o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_MEDICO();
            o_INSPECCION_LISTA_DSA.XID_PROGRAMACION_MEDICO = Index;



            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_MEDICO_LN().prd_get_datos_medico(o_INSPECCION_LISTA_DSA);

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }
            
            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            /*if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            }*/


            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_MEDICO.l_T_GEND_FIRMA_INSP_MEDICO[0].FIRMA as byte[]);
            }
            
            switch (o_INSPECCION_LISTA_DSA.o_T_GENM_PROGRAMACION_MEDICO.ID_COORDINACION_TECNICA)
            {   
                case ((int)EnumCoordinacionTecnica.Operaciones): return View("InspeccionProgramada", o_INSPECCION_LISTA_DSA);                
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInspResponsable(string Index)
        {
            List<T_GEND_RESPONSABLE_INSP_MEDICO> l_RESPONSABLE = new List<T_GEND_RESPONSABLE_INSP_MEDICO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_RESPONSABLE = new T_GEND_RESPONSABLE_INSP_MEDICO_LN().prd_lista_responsable_medico(Index);
            }


            return Json(new { l_RESPONSABLE = l_RESPONSABLE });
        }

        [UserSystemAttribute]
        public ActionResult RegInspeccion(string Index = "")
        {
            T_GENM_INSPECCION_MEDICO o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_MEDICO();
            o_INSPECCION_LISTA_DSA.XID_PROGRAMACION_MEDICO = Index;



            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_MEDICO_LN().prd_get_datos_inspeccion(o_INSPECCION_LISTA_DSA);

            
            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual && p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero && p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Helipuerto).ToList();
            
            switch (o_INSPECCION_LISTA_DSA.o_T_GENM_PROGRAMACION_MEDICO.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.Operaciones): return View("RegInspeccion", o_INSPECCION_LISTA_DSA);
                default: return View("RegInspeccion", o_INSPECCION_LISTA_DSA);
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveInspeccion(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

           

            string message = "";

            try
            {


                /* Inspeccion Lista*/
                o_T_GENM_INSPECCION_MEDICO.ID_PROGRAMACION_MEDICO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_PROGRAMACION_MEDICO.Trim(), VariablesWeb.AuthKey));
                o_T_GENM_INSPECCION_MEDICO.ID_PLAN_MEDICO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_PLAN_MEDICO.Trim(), VariablesWeb.AuthKey));


                o_T_GENM_INSPECCION_MEDICO.FEC_REG = Variables.FechaHoy;
                o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_INSPECCION_MEDICO.FEC_ACT = Variables.FechaHoy;
                o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_INSPECCION_MEDICO.FLG_ESTADO = true;

                
                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS = Id_Tipo_Lugar;
                    o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_MEDICO.ID_AERODROMO_INICIO);
                    o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO = "";
                    o_T_GENM_INSPECCION_MEDICO.XPROVINCIA = "";
                    o_T_GENM_INSPECCION_MEDICO.XDISTRITO = "";                    
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS = Id_Tipo_Lugar;
                    o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_MEDICO.ID_HELIPUERTO_INICIO);
                    o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO = "";
                    o_T_GENM_INSPECCION_MEDICO.XPROVINCIA = "";
                    o_T_GENM_INSPECCION_MEDICO.XDISTRITO = "";
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS = Id_Tipo_Lugar;
                    o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO = 0;
                    o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO = o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_T_GENM_INSPECCION_MEDICO.XPROVINCIA = o_T_GENM_INSPECCION_MEDICO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_T_GENM_INSPECCION_MEDICO.XDISTRITO = o_T_GENM_INSPECCION_MEDICO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XDISTRITO.Trim(), VariablesWeb.AuthKey);                    
                }

               
                if (DataUtil.NullString(o_T_GENM_INSPECCION_MEDICO.XID_INSPECCION_MEDICO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_MEDICO_LN().prd_inserta_inspeccion(o_T_GENM_INSPECCION_MEDICO);
                }
                else
                {
                    o_T_GENM_INSPECCION_MEDICO.ID_INSPECCION_MEDICO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_INSPECCION_MEDICO.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_MEDICO_LN().prd_actualiza_inspeccion(o_T_GENM_INSPECCION_MEDICO);
                    result["Id_Inspeccion"] = o_T_GENM_INSPECCION_MEDICO.ID_INSPECCION_MEDICO;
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
                url = Url.Action("Index"),                
                message = message,                
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Discrepancia(string Index = "")
        {

            T_GENM_DISCREPANCIA_MEDICO o_GENM_DISCREPANCIA = null;
            /*
            int Tipo_Sustento = (int)EnumTipoSustentoDS.Norma_Afectada;
            int Tipo_Criticidad = (int)EnumTipoCriticidad.Uno;
            ViewData["X_TIPO_SUSTENTO"] = CShrapEncryption.EncryptString(Tipo_Sustento.ToString(), VariablesWeb.AuthKey);
            ViewData["X_NIVEL_GRAVEDAD"] = CShrapEncryption.EncryptString(Tipo_Criticidad.ToString(), VariablesWeb.AuthKey);
            */
            ViewBag.ListaEstadoDiscrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrepancia();
            int num_cord = (int)EnumCoordinacionTecnica.Operaciones;

            ViewBag.Listacripticidad = new T_MAE_DISCREP_CRITICIDAD_DS_LN().prd_sel_discep_criticidad(CShrapEncryption.EncryptString(num_cord.ToString(), VariablesWeb.AuthKey));
                        
            ViewBag.ListaTipoSustento = new T_MAE_TIPO_SUSTENTO_LN().prd_select_tipo_sustento_ds();

            if (Index.Trim().Equals(string.Empty))
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_MEDICO();
                o_GENM_DISCREPANCIA.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(((int)EnumEstadoDiscrepancia.Id_Pendiente).ToString().Trim(), VariablesWeb.AuthKey);

            }
            else
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_MEDICO();
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_MEDICO_LN().prd_det_discr_sel(Index);
            }
            return PartialView("Discrepancia", o_GENM_DISCREPANCIA);
        }

        [UserSystem]
        public ActionResult VerDiscrepancia(string Index = "")
        {

            T_GENM_DISCREPANCIA_MEDICO o_GENM_DISCREPANCIA = null;
            /*
            int Tipo_Sustento = (int)EnumTipoSustentoDS.Norma_Afectada;
            int Tipo_Criticidad = (int)EnumTipoCriticidad.Uno;
            ViewData["X_TIPO_SUSTENTO"] = CShrapEncryption.EncryptString(Tipo_Sustento.ToString(), VariablesWeb.AuthKey);
            ViewData["X_NIVEL_GRAVEDAD"] = CShrapEncryption.EncryptString(Tipo_Criticidad.ToString(), VariablesWeb.AuthKey);
            */
            ViewBag.ListaEstadoDiscrepancia = new T_MAE_ESTADO_DISCREPANCIA_DS_LN().prd_sel_estado_discrepancia();
            int num_cord = (int)EnumCoordinacionTecnica.Operaciones;

            ViewBag.Listacripticidad = new T_MAE_DISCREP_CRITICIDAD_DS_LN().prd_sel_discep_criticidad(CShrapEncryption.EncryptString(num_cord.ToString(), VariablesWeb.AuthKey));

            ViewBag.ListaTipoSustento = new T_MAE_TIPO_SUSTENTO_LN().prd_select_tipo_sustento_ds();

            if (Index.Trim().Equals(string.Empty))
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_MEDICO();
                o_GENM_DISCREPANCIA.XESTADO_DISCREPANCIA_DS = CShrapEncryption.EncryptString(((int)EnumEstadoDiscrepancia.Id_Pendiente).ToString().Trim(), VariablesWeb.AuthKey);

            }
            else
            {
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_MEDICO();
                o_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_MEDICO_LN().prd_det_discr_sel(Index);
            }
            return PartialView("VerDiscrepancia", o_GENM_DISCREPANCIA);
        }

        [UserSystem]
        [HttpGet]
        public ActionResult FileDiscrepancia(string file = "")
        {

            T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia = null;

            if (file.Trim().Equals(string.Empty))
            {
                o_T_Gend_Archivo_Discrepancia = new T_GEND_ARCHIVO_DIS_MEDICO();

            }

            return PartialView("_NuevoFileDiscrepancia", o_T_Gend_Archivo_Discrepancia);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDiscrepancias(string inspeccion)
        {
            List<T_GENM_DISCREPANCIA_MEDICO> l_Discrepancias = new T_GENM_DISCREPANCIA_MEDICO_LN().prd_detalle_Discrepancias(inspeccion);
            return Json(new { l_Discrepancias = l_Discrepancias }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SaveDiscrepancia(T_GENM_DISCREPANCIA_MEDICO Discrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            //Discrepancia.XTIPO_SUSTENTO = CShrapEncryption.EncryptString("1", VariablesWeb.AuthKey);
            Discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            Discrepancia.FEC_REG = Variables.FechaHoy;
            Discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            Discrepancia.FEC_ACT = Variables.FechaHoy;
            Discrepancia.FLG_ESTADO = true;

            if (DataUtil.ObjectToStringTryParse(Discrepancia.XID_DISCREPANCIA_MEDICO).Trim().Equals(string.Empty))
            {
                resultDiscrepancia = new T_GENM_DISCREPANCIA_MEDICO_LN().prd_inserta_discrepancia(Discrepancia);
            }
            else
            {
                resultDiscrepancia = new T_GENM_DISCREPANCIA_MEDICO_LN().prd_actualiza_discrepancia(Discrepancia);
            }

            if (!Convert.ToBoolean(resultDiscrepancia["flag"]))
            {
                lista.Add("*", resultDiscrepancia["message"].ToString());
                return Json(new
                {
                    rpta = false,
                    errores = lista
                }, JsonRequestBehavior.AllowGet);
            }

            return Json(new
            {
                rpta = true,
                discrepancia = resultDiscrepancia["Id_Discrepancia"]
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveFileDiscrepancia(T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo, List<HttpPostedFileBase> DOCUMENTO_ADJUNTO)
        {
            o_T_Gend_Archivo.FEC_ACT = DateTime.Now;
            o_T_Gend_Archivo.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string[] allowedExtensions = { ".pdf", ".docx", ".doc", ".jpg", ".png", ".jpeg" };
            long maxFileSize = 5 * 1024 * 1024; // 5MB

            try
            {
                string message = "";

                string mensajeError = ValidacionFile.ValidarArchivo(DOCUMENTO_ADJUNTO, allowedExtensions, maxFileSize);

                if (!string.IsNullOrEmpty(mensajeError))
                {
                    lista.Add("*", mensajeError);
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

                //o_T_Gend_Archivo.ID_ARCHIVO_DISCREPANCIA_DS = Convert.ToInt32(result["IdArchivo"].ToString());

                foreach (HttpPostedFileBase docfile in DOCUMENTO_ADJUNTO)
                {
                    if (SaveArchivoFisico(docfile, o_T_Gend_Archivo, out message))
                    {
                        if (DataUtil.NullString(o_T_Gend_Archivo.XID_ARCHIVO_DIS_MEDICO).Trim().Equals(string.Empty))
                        {
                            o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Archivo.FLG_ESTADO = true;
                            o_T_Gend_Archivo.ARCHIVO = message;
                            result = new T_GEND_ARCHIVO_DIS_MEDICO_LN().prd_insert_file_discr(o_T_Gend_Archivo);
                        }
                        else
                        {
                            o_T_Gend_Archivo.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Archivo.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Archivo.FLG_ESTADO = true;
                            o_T_Gend_Archivo.ARCHIVO = message;
                            result = new T_GEND_ARCHIVO_DIS_MEDICO_LN().prd_act_file_discr(o_T_Gend_Archivo);
                        }
                        if (!Convert.ToBoolean(result["flag"]))
                        {
                            DeleteArchivoFisico(message);

                            lista.Add("*", result["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                    }
                    else
                    {
                        lista.Add("*", message);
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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, T_GEND_ARCHIVO_DIS_MEDICO o_Genm_Documento, out string message)
        {
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDocMedico"];

                string Ruta_Documento = @"\\" + server
                    + @"\" + carpeta
                    ;

                if (!System.IO.Directory.Exists(Ruta_Documento))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento);
                }

                string nameArchivo = Archivo.FileName;
                string extension = Path.GetExtension(nameArchivo).ToLower();
                string NombreArchivopdf = Guid.NewGuid() + extension;

                Ruta_Documento = Ruta_Documento + @"\" + NombreArchivopdf;
                
                Archivo.SaveAs(Ruta_Documento);
                

                message = NombreArchivopdf;

                return true;
            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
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
        public JsonResult ConsultaArchivos(string Discrepancia)
        {
            T_GEND_ARCHIVO_DIS_MEDICO o_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DIS_MEDICO();
            o_T_Gend_Archivo_Discrepancia_DS.XID_DISCREPANCIA_MEDICO = Discrepancia;
            o_T_Gend_Archivo_Discrepancia_DS.XID_ARCHIVO_DIS_MEDICO = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);

            List<T_GEND_ARCHIVO_DIS_MEDICO> l_T_Gend_Archivo_Discrepancia_DS = new List<T_GEND_ARCHIVO_DIS_MEDICO>();

            if (!Discrepancia.Trim().Equals(string.Empty))
            {
                l_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DIS_MEDICO_LN().prd_sel_files_discr(o_T_Gend_Archivo_Discrepancia_DS);
            }

            return Json(new { lista = l_T_Gend_Archivo_Discrepancia_DS });
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SaveEstadoDiscrepancia(T_GENM_DISCREPANCIA_MEDICO objDiscrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (!DataUtil.NullString(objDiscrepancia.XID_DISCREPANCIA_MEDICO).Trim().Equals(string.Empty))
                {
                    objDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDiscrepancia.FEC_ACT = Variables.FechaHoy;

                    resultDiscrepancia = new T_GENM_DISCREPANCIA_MEDICO_LN().prd_actual_estado_discrepancia(objDiscrepancia);
                }
                if (!Convert.ToBoolean(resultDiscrepancia["flag"]))
                {
                    lista.Add("*", resultDiscrepancia["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new
                {
                    rpta = true
                }, JsonRequestBehavior.AllowGet);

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
        }

        [UserSystem]
        public ActionResult DownloadDocumento(string Id_file)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaDocMedico"];

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                ;
            

            T_GEND_ARCHIVO_DIS_MEDICO o_Genm_Documento = new T_GEND_ARCHIVO_DIS_MEDICO_LN().prd_det_archivo_discrepancia(Id_file);

            string ContentType = GetMimeType(o_Genm_Documento.ARCHIVO.Split('.')[1]);
            
            Ruta_Documento = Ruta_Documento + @"\" + o_Genm_Documento.ARCHIVO;

            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO, Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + cd.FileName.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        [UserSystem]
        [HttpPost]
        public JsonResult DeleteArchivo(string fileName)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                result = new T_GEND_ARCHIVO_DIS_MEDICO_LN().prd_delete_file_discrepancia(fileName);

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
                rpta = true
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult RegNoProgramada(string Index = "", string In_Anio = "", int In_Mes = 0)
        {
            T_GENM_INSPECCION_MEDICO o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_MEDICO();
            o_INSPECCION_LISTA_DSA.XID_INSPECCION_MEDICO = Index;
            


            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_MEDICO_LN().prd_get_datos_inspeccion_np(o_INSPECCION_LISTA_DSA);
            o_INSPECCION_LISTA_DSA.DESC_ANO = In_Anio;
            o_INSPECCION_LISTA_DSA.ID_MES = In_Mes;

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual && p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero && p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Helipuerto).ToList();

            return View("RegNoProgramada", o_INSPECCION_LISTA_DSA);
        }

        [UserSystem]
        public ActionResult ComboInspPlanVigiProgramada(string XID_GIRO = "", string XID_PERSONA_JURIDICA = "", string XID_PLAN_MEDICO = "", string XID_ANO = "", int ID_MES = 0, int ID_PERSONA_NATURAL = 0, string XID_AERODROMO = "0")
        {
            List<T_GENM_INSPECTOR> Inspectores = new List<T_GENM_INSPECTOR>();

            string XID_COORDINACION_TECNICA = x_coordinacion_tecnica_id;

            int ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[0], VariablesWeb.AuthKey));
            var ID_HABILITACION = (XID_GIRO.Trim() == "" ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey)));

            int IdPersonaJuridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey));
            int IdAerodromo = 0;

            List<int> Id_Persona_Juridica = new List<int>();
            Id_Persona_Juridica.Add(Convert.ToInt32(IdPersonaJuridica));

            List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_lista_aerodromo_medico(Id_Persona_Juridica);
            l_T_Mae_Aerodromo = l_T_Mae_Aerodromo.Where(p => XID_AERODROMO.Contains(p.ID_AERODROMO.ToString()) && p.ID_AERODROMO != 0).ToList();
            if (l_T_Mae_Aerodromo.Count > 0)
            {
                IdAerodromo = l_T_Mae_Aerodromo[0].ID_AERODROMO;
            }

            List<T_MAE_TIPO_INSPECCION_MEDICO> TiposInsp = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_tip_insp_x_planif(XID_PLAN_MEDICO, ID_GIRO, IdPersonaJuridica, XID_ANO, ID_MES, ID_HABILITACION, ID_PERSONA_NATURAL, IdAerodromo);


            return Json(new { T_MAE_TIPO_INSPECCION = TiposInsp, IdAerodromo = IdAerodromo }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetAerodromos(string Index, string Idx_Giro)
        {
            try
            {
                int Id_Persona_Juridica = Convert.ToInt32(CShrapEncryption.DecryptString(Index, VariablesWeb.AuthKey));
                int Id_Giro = Convert.ToInt32(CShrapEncryption.DecryptString(Idx_Giro.Split('^')[0], VariablesWeb.AuthKey));

                List<T_MAE_AERODROMO> l_T_Mae_Aerodromo = new T_GENM_GIRO_LN().prd_sel_aerodromo_medico(Id_Persona_Juridica);
                List<T_MAE_TIPO_INSPECCION_MEDICO> l_T_Mae_Tipo_Inspeccion = new T_MAE_TIPO_INSPECCION_MEDICO_LN().prd_get_tipo_insp_medico(Id_Giro);

                return Json(new
                {
                    rpta = true,
                    l_T_Mae_Aerodromo = l_T_Mae_Aerodromo,
                    l_T_Mae_Tipo_Inspeccion = l_T_Mae_Tipo_Inspeccion
                }, JsonRequestBehavior.AllowGet);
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
        [HttpPost]
        public JsonResult SaveInspNoPrgramada(T_GENM_INSPECCION_MEDICO o_T_GENM_INSPECCION_MEDICO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();



            string message = "";

            try
            {


                /* Inspeccion Lista*/
                o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_T_GENM_INSPECCION_MEDICO.ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_GIRO.Split('^')[0], VariablesWeb.AuthKey));
                o_T_GENM_INSPECCION_MEDICO.ID_HABILITACION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                o_T_GENM_INSPECCION_MEDICO.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_MEDICO.ID_AERODROMO);
                o_T_GENM_INSPECCION_MEDICO.ID_TIPO_INSPECCION_MEDICO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_MEDICO.ID_TIPO_INSPECCION_MEDICO);
                o_T_GENM_INSPECCION_MEDICO.ID_COORDINACION_TECNICA = coordinacion_tecnica_id;
                o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_NATURAL = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_MEDICO.ID_PERSONA_NATURAL);


                o_T_GENM_INSPECCION_MEDICO.FEC_REG = Variables.FechaHoy;
                o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_INSPECCION_MEDICO.FEC_ACT = Variables.FechaHoy;
                o_T_GENM_INSPECCION_MEDICO.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_GENM_INSPECCION_MEDICO.FLG_ESTADO = true;


                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS = Id_Tipo_Lugar;
                    o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_MEDICO.ID_AERODROMO_INICIO);
                    o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO = "";
                    o_T_GENM_INSPECCION_MEDICO.XPROVINCIA = "";
                    o_T_GENM_INSPECCION_MEDICO.XDISTRITO = "";
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_T_GENM_INSPECCION_MEDICO.ID_TIPO_LUGAR_DS = Id_Tipo_Lugar;
                    o_T_GENM_INSPECCION_MEDICO.ID_LUGAR_INICIO = 0;
                    o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO = o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_T_GENM_INSPECCION_MEDICO.XPROVINCIA = o_T_GENM_INSPECCION_MEDICO.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_T_GENM_INSPECCION_MEDICO.XDISTRITO = o_T_GENM_INSPECCION_MEDICO.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                }


                if (DataUtil.NullString(o_T_GENM_INSPECCION_MEDICO.XID_INSPECCION_MEDICO).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_MEDICO_LN().prd_inserta_insp_no_prog(o_T_GENM_INSPECCION_MEDICO);
                }
                else
                {
                    o_T_GENM_INSPECCION_MEDICO.ID_INSPECCION_MEDICO = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_MEDICO.XID_INSPECCION_MEDICO.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_MEDICO_LN().prd_actualiza_inspeccion(o_T_GENM_INSPECCION_MEDICO);
                    result["Id_Inspeccion"] = o_T_GENM_INSPECCION_MEDICO.ID_INSPECCION_MEDICO;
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
                url = Url.Action("Index"),
                message = message,
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }


    }
}
