using ClosedXML.Excel;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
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
    public class EvaluacionComplementariaController : baseController
    {
        //
        // GET: /EvaluacionComplementaria/

        string logo = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";

        [UserSystem]
        public ActionResult Bandeja()
        {
            int coordinacion_tecnica = (int)EnumCoordinacionTecnica.Operaciones;
            int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));
            T_GENM_PROGRAMACION_IDE o_Programacion = new T_GENM_PROGRAMACION_IDE();
            o_Programacion = new T_GENM_PROGRAMACION_IDE_LN().prd_filtros_lista_evaluacion(coordinacion_tecnica);
            o_Programacion.ID_PERSONA_JURIDICA = Id_Persona_Juridica;

            var mes_pa = DateTime.Now.Month.ToString();
            o_Programacion.ID_MES_INICIO = Convert.ToInt32(1);
            o_Programacion.ID_MES_FIN = Convert.ToInt32(mes_pa);

            DateTime hoy = DateTime.Now;
            o_Programacion.ID_ANIO = hoy.Year;
            ViewBag.fecha1 = new DateTime(hoy.Year, hoy.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);
            o_Programacion.FECHA_INICIO = ViewBag.fecha1;
            o_Programacion.FECHA_FIN = ViewBag.fecha2;
            o_Programacion.ID_USUARIO_EVAL = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            return View(o_Programacion);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarSolicitudEval(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            
            List<T_GENM_PROGRAMACION_IDE> l_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();
            string message = "";
            
            try
            {
                l_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE_LN().prd_listar_evaluaciones_IDE(o_Programacion.ID_PERSONA_JURIDICA, o_Programacion.ID_INSPECTOR, o_Programacion.ID_PERSONA_NATURAL, o_Programacion.ID_LISTA_VERIFICACION_DSA, o_Programacion.ID_ESTADO_PROGRAMACION, o_Programacion.ID_TIPO_CHEQUEO, o_Programacion.XFECHA_INICIO, o_Programacion.XFECHA_FIN, o_Programacion.page, o_Programacion.pageSize);
                o_Programacion.pageSize = l_GENM_PROGRAMACION_IDE.Count == 0 ? 0 : l_GENM_PROGRAMACION_IDE[0].TotalVirtual;
                //l_GENM_PROGRAMACION_IDE = l_GENM_PROGRAMACION_IDE.Where(p => p.ID_ESTADO_PROGRAMACION != (int)EnumEstadoEvalIDE.Id_Cancelada).ToList();

                //pageSize = l_GENM_PROGRAMACION_IDE.Count;

            }
            catch (Exception ex)
            {

                message = ex.Message;

            }
            return Json(new
            {
                TOTAL = o_Programacion.pageSize,
                DATA = l_GENM_PROGRAMACION_IDE
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        public ActionResult BandejaAdmin()
        {
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
            int Id_Inspector = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            T_GENM_PROGRAMACION_IDE o_Programacion = new T_GENM_PROGRAMACION_IDE();
            o_Programacion = new T_GENM_PROGRAMACION_IDE_LN().prd_filtros_lista_evaluacion(coordinacion_tecnica);
            o_Programacion.ID_INSPECTOR = Id_Inspector;

            var mes_pa = DateTime.Now.Month.ToString();
            o_Programacion.ID_MES_INICIO = Convert.ToInt32(1);
            o_Programacion.ID_MES_FIN = Convert.ToInt32(mes_pa);

            DateTime hoy = DateTime.Now;
            o_Programacion.ID_ANIO = hoy.Year;
            ViewBag.fecha1 = new DateTime(hoy.Year, hoy.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);
            o_Programacion.FECHA_INICIO = ViewBag.fecha1;
            o_Programacion.FECHA_FIN = ViewBag.fecha2;

            return View(o_Programacion);

        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarSolicitudEvalGen(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            List<T_GENM_PROGRAMACION_IDE> l_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();
            string message = "";
            
            try
            {
                l_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE_LN().prd_listar_evaluaciones_IDE(o_Programacion.ID_PERSONA_JURIDICA, o_Programacion.ID_INSPECTOR, o_Programacion.ID_PERSONA_NATURAL, o_Programacion.ID_LISTA_VERIFICACION_DSA, o_Programacion.ID_ESTADO_PROGRAMACION, o_Programacion.ID_TIPO_CHEQUEO, o_Programacion.XFECHA_INICIO, o_Programacion.XFECHA_FIN, o_Programacion.page, o_Programacion.pageSize);
                o_Programacion.pageSize = l_GENM_PROGRAMACION_IDE.Count == 0 ? 0 : l_GENM_PROGRAMACION_IDE[0].TotalVirtual;
                

            }
            catch (Exception ex)
            {

                message = ex.Message;

            }
            return Json(new
            {
                TOTAL = o_Programacion.pageSize,
                DATA = l_GENM_PROGRAMACION_IDE
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult Evaluacion(string Index = "", int Id_Tipo = 0)
        {
            //Index = CShrapEncryption.EncryptString("4", VariablesWeb.AuthKey);
            List<int> l_resultado = new List<int>();
            l_resultado.Add((int)EnumResultadoLista.Insatisfactorio);
            l_resultado.Add((int)EnumResultadoLista.SatisObservacion);
            l_resultado.Add((int)EnumResultadoLista.NoAplicable);
            l_resultado.Add((int)EnumResultadoLista.NoObservado);

            T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA();
            o_Evaluacion.XID_EVALUACION_COMPLEMENTARIA = Index;

            o_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_get_datos_evaluacion(o_Evaluacion);
            o_Evaluacion.o_T_GEND_EVALUACION_RESULTADO.l_T_MAE_RESULTADO_LISTA_DSA = o_Evaluacion.o_T_GEND_EVALUACION_RESULTADO.l_T_MAE_RESULTADO_LISTA_DSA.Where(p => l_resultado.Any(ta => ta == p.ID_RESULTADO_LISTA_DSA)).ToList();

            o_Evaluacion.V_TIPO_CHEQUEO = (int)EnumTipoEvaluacion.Id_Ruta;
            o_Evaluacion.ID_TIPO = Id_Tipo;
            return View(o_Evaluacion);
        }

        [UserSystem]
        public ActionResult EvaluacionComplementaria(string Index = "", int Id_Tipo = 0)
        {
            //Index = CShrapEncryption.EncryptString("4", VariablesWeb.AuthKey);
            List<int> l_resultado = new List<int>();
            l_resultado.Add((int)EnumResultadoLista.Insatisfactorio);
            l_resultado.Add((int)EnumResultadoLista.SatisObservacion);
            l_resultado.Add((int)EnumResultadoLista.NoAplicable);
            l_resultado.Add((int)EnumResultadoLista.NoObservado);

            T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA();
            o_Evaluacion.XID_EVALUACION_COMPLEMENTARIA = Index;

            o_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_get_datos_evaluacion(o_Evaluacion);
            o_Evaluacion.o_T_GEND_EVALUACION_RESULTADO.l_T_MAE_RESULTADO_LISTA_DSA = o_Evaluacion.o_T_GEND_EVALUACION_RESULTADO.l_T_MAE_RESULTADO_LISTA_DSA.Where(p => l_resultado.Any(ta => ta == p.ID_RESULTADO_LISTA_DSA)).ToList();

            o_Evaluacion.V_TIPO_CHEQUEO = (int)EnumTipoEvaluacion.Id_Ruta;
            o_Evaluacion.ID_TIPO = Id_Tipo;
            return View(o_Evaluacion);
        }

        //LISTAR MATRICULA
        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarMatricula(string Index)
        {
            T_GENM_AERONAVE_PA o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            //o_TGENM_AERONAVE_PA.MATRICULA = MATRICULA;

            string message = "";
            bool valid = true;

            try
            {
                o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA_LN().prd_listar_matricula(Index);
                /*if (o_TGENM_AERONAVE_PA.ID_ESTADO_AERONAVE_PA != 1)
                {
                    valid = false;
                    message = "La matrícula no puede ser incluida porque se encuentra con estado : " + o_TGENM_AERONAVE_PA.XID_SITUACION.Trim();
                }*/

            }
            catch (Exception)
            {
                o_TGENM_AERONAVE_PA = null;
            }

            return Json(new
            {
                dato = o_TGENM_AERONAVE_PA,
                valid = valid,
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        //GET DATOS DEL PERSONAL AERONAUTICO
        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetDatosPersonal(string XID_TIPO_LICENCIA, string NUMERO_LICENCIA)
        {
            T_GENM_PERSONAL_AERONAUTICO o_TGENM_PERSONAL_AERONAUTICO = new T_GENM_PERSONAL_AERONAUTICO();
            try
            {
                o_TGENM_PERSONAL_AERONAUTICO = new T_GENM_LICENCIA_LN().prd_consulta_licencia(2, XID_TIPO_LICENCIA, NUMERO_LICENCIA);
            }
            catch (Exception)
            {
                o_TGENM_PERSONAL_AERONAUTICO = null;
            }
            return Json(new
            {
                dato = o_TGENM_PERSONAL_AERONAUTICO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInspPersonal(string Index)
        {
            List<T_GENM_EVALUADOR_LICENCIA> l_TRIPULANTE = new List<T_GENM_EVALUADOR_LICENCIA>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_TRIPULANTE = new T_GENM_EVALUADOR_LICENCIA_LN().prd_lista_evaluador_licencia(Index);
            }

            return Json(new { l_TRIPULANTE = l_TRIPULANTE });
        }

        //[UserSystem]
        //[HttpPost]
        //public JsonResult GetSubDimensionIDE(int Id_Lista_Verificacion = 0, int Id_Dimension = 0)
        //{
        //    bool flag = true;
        //    string message = "";
        //    Dictionary<string, object> listaError = new Dictionary<string, object>();

        //    List<T_MAE_SUBDIMENSION_IDE> l_SubDimension = new List<T_MAE_SUBDIMENSION_IDE>();

        //    try
        //    {
        //        l_SubDimension = new T_MAE_SUBDIMENSION_IDE_LN().prd_get_subdimension_ide(Id_Lista_Verificacion, Id_Dimension);
        //    }
        //    catch (Exception ex)
        //    {
        //        listaError.Add("*", ex.Message);
        //        return Json(new
        //        {
        //            rpta = false,
        //            errores = listaError
        //        }, JsonRequestBehavior.AllowGet);
        //    }

        //    return Json(new
        //    {
        //        rpta = flag,
        //        message = message,
        //        data = l_SubDimension
        //    }, JsonRequestBehavior.AllowGet);

        //}

        [UserSystem]
        [HttpPost]
        public JsonResult GetSubDimensionIDE(int Id_Lista_Verificacion = 0, int Id_Dimension = 0)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_CONTENIDO_LISTA_DSA> l_Contenido = new List<T_GENM_CONTENIDO_LISTA_DSA>();

            try
            {
                l_Contenido = new T_GENM_CONTENIDO_LISTA_DSA_LN().prd_get_subdimension_ide(Id_Lista_Verificacion, Id_Dimension);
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

            return Json(new
            {
                rpta = flag,
                message = message,
                data = l_Contenido
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarEvaluacionResultado(string Index)
        {
            List<T_GEND_EVALUACION_RESULTADO> l_EVALUACION_RESULTADO = new List<T_GEND_EVALUACION_RESULTADO>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_EVALUACION_RESULTADO = new T_GEND_EVALUACION_RESULTADO_LN().prd_lista_evaluacion_resultado(Index);
            }

            return Json(new { l_EVALUACION_RESULTADO = l_EVALUACION_RESULTADO });
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveEvaluacion(List<HttpPostedFileBase> Documento_Adjunto, string oEvaluacion_Complementaria, string oAeronave_Evaluacion, string lPersonal_Aeronautico, string lEvaluacion_Resultado, string lArchivo)
        {
            //o_T_GENM_EVALUACION_COMPLEMENTARIA.FEC_ACT = DateTime.Now;
            //o_T_GENM_EVALUACION_COMPLEMENTARIA.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();
            
            T_GENM_EVALUACION_COMPLEMENTARIA objEvaluacionComplementaria = JsonConvert.DeserializeObject<T_GENM_EVALUACION_COMPLEMENTARIA>(oEvaluacion_Complementaria);
            T_GENM_AERONAVE_EVALUACION objAeronaveEvaluacion = JsonConvert.DeserializeObject<T_GENM_AERONAVE_EVALUACION>(oAeronave_Evaluacion);
            List<T_GENM_EVALUADOR_LICENCIA> list_Personal_Aeronautico = JsonConvert.DeserializeObject<List<T_GENM_EVALUADOR_LICENCIA>>(lPersonal_Aeronautico);
            List<T_GEND_EVALUACION_RESULTADO> list_Evaluacion_Resultado = JsonConvert.DeserializeObject<List<T_GEND_EVALUACION_RESULTADO>>(lEvaluacion_Resultado);

            string Link = "http://siidgac.mtc.gob.pe";
           

            //var valido = ValidarCalendarActividad(o_T_Genm_Archivo_Extranet);

            //if (valido)
            //{
            try
            {
                if (DataUtil.NullString(objEvaluacionComplementaria.XID_EVALUACION_COMPLEMENTARIA).Trim().Equals(string.Empty))
                {
                    if (Documento_Adjunto == null)
                    {
                        lista.Add("*", "Debe subir un archivo");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                


                //Datos Evaluacion
                T_GENM_EVALUACION_COMPLEMENTARIA o_Genm_Evaluacion_Complementaria = new T_GENM_EVALUACION_COMPLEMENTARIA();
                o_Genm_Evaluacion_Complementaria.FEC_REG = Variables.FechaHoy;
                o_Genm_Evaluacion_Complementaria.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Genm_Evaluacion_Complementaria.FEC_ACT = Variables.FechaHoy;
                o_Genm_Evaluacion_Complementaria.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Genm_Evaluacion_Complementaria.FLG_ESTADO = true;
                o_Genm_Evaluacion_Complementaria.ID_PROGRAMACION_IDE = DataUtil.ObjectToIntTryParse(objEvaluacionComplementaria.ID_PROGRAMACION_IDE);
                o_Genm_Evaluacion_Complementaria.ID_TIPO_EVALUACION =  DataUtil.ObjectToIntTryParse(objEvaluacionComplementaria.ID_TIPO_EVALUACION);
                o_Genm_Evaluacion_Complementaria.ID_TIPO_CHEQUEO = DataUtil.ObjectToIntTryParse(objEvaluacionComplementaria.ID_TIPO_CHEQUEO);
                o_Genm_Evaluacion_Complementaria.ID_TIPO_LUGAR = (int)EnumInspeccionTipoLugar.Id_Aerodromo;
                

                if (o_Genm_Evaluacion_Complementaria.ID_TIPO_EVALUACION == (int)EnumTipoEvaluacion.Id_Ruta)
                {
                    o_Genm_Evaluacion_Complementaria.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(objEvaluacionComplementaria.ID_AERODROMO_ORIGEN);
                    o_Genm_Evaluacion_Complementaria.ID_AERODROMO_FIN = DataUtil.ObjectToIntTryParse(objEvaluacionComplementaria.ID_AERODROMO_FIN);
                }
                else
                {
                    o_Genm_Evaluacion_Complementaria.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(objEvaluacionComplementaria.ID_AERODROMO_ORIGEN);
                    o_Genm_Evaluacion_Complementaria.ID_AERODROMO_FIN = 0;
                }

                
                o_Genm_Evaluacion_Complementaria.FECHA_INSPECCION = objEvaluacionComplementaria.FECHA_INSPECCION;
                o_Genm_Evaluacion_Complementaria.OBSERVACION_EVALUACION = DataUtil.ObjectToStringTryParse(objEvaluacionComplementaria.OBSERVACION_EVALUACION);
                o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA = DataUtil.ObjectToStringTryParse(objEvaluacionComplementaria.FLG_SATISFACTORIA);
                o_Genm_Evaluacion_Complementaria.DESC_TIPO_EVALUACION = DataUtil.ObjectToStringTryParse(objEvaluacionComplementaria.DESC_TIPO_EVALUACION);

                //Datos Aeronave
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION = new T_GENM_AERONAVE_EVALUACION();
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.ID_AERONAVE_EVALUACION = (objAeronaveEvaluacion.XID_AERONAVE_EVALUACION == null || objAeronaveEvaluacion.XID_AERONAVE_EVALUACION.Equals(string.Empty) == true) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAeronaveEvaluacion.XID_AERONAVE_EVALUACION, VariablesWeb.AuthKey));
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.ID_EVALUACION_COMPLEMENTARIA = (objAeronaveEvaluacion.XID_EVALUACION_COMPLEMENTARIA == null || objAeronaveEvaluacion.XID_EVALUACION_COMPLEMENTARIA.Equals(string.Empty) == true) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAeronaveEvaluacion.XID_EVALUACION_COMPLEMENTARIA, VariablesWeb.AuthKey));
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.MATRICULA = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.MATRICULA);
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.ID_AERONAVE_PA = objAeronaveEvaluacion.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAeronaveEvaluacion.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.NRO_SERIE = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.NRO_SERIE);
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.ID_FABRICANTE_PA = objAeronaveEvaluacion.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAeronaveEvaluacion.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.ID_MODELO_PA = objAeronaveEvaluacion.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAeronaveEvaluacion.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.ID_TIPO_AERONAVE_PA = objAeronaveEvaluacion.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objAeronaveEvaluacion.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.DESC_FABRICANTE);
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_MODELO = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.DESC_MODELO);
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.DESC_TIPO_AERONAVE);
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.NRO_VUELO = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.NRO_VUELO);
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.XFECHA_CERTIFICADO);
                o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(objAeronaveEvaluacion.FLG_VENCIDO_AERONAVE);

                int Anio = Convert.ToDateTime(o_Genm_Evaluacion_Complementaria.FECHA_INSPECCION).Year;
                //Personal Aeronautico
                List<T_GENM_EVALUADOR_LICENCIA> l_Personal_Aeronautico = new List<T_GENM_EVALUADOR_LICENCIA>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GENM_EVALUADOR_LICENCIA objTripulante in list_Personal_Aeronautico)
                    {
                        T_GENM_EVALUADOR_LICENCIA o_Tripulante = new T_GENM_EVALUADOR_LICENCIA();

                        if (DataUtil.NullString(objTripulante.XID_EVALUADOR_LICENCIA).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_EVALUADOR_LICENCIA = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_EVALUADOR_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_EVALUADOR_LICENCIA, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_EVALUACION_COMPLEMENTARIA = (objTripulante.XID_EVALUACION_COMPLEMENTARIA == null || objTripulante.XID_EVALUACION_COMPLEMENTARIA.Equals(string.Empty) == true) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_EVALUACION_COMPLEMENTARIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_EVAL);
                        o_Tripulante.APELLIDO_PATERNO_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_EVAL);
                        o_Tripulante.APELLIDO_MATERNO_EVAL = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_EVAL);
                        o_Tripulante.DESC_NACIONALIDAD = DataUtil.ObjectToStringTryParse(objTripulante.DESC_NACIONALIDAD);
                        o_Tripulante.DESC_TIPO_FUNCION = DataUtil.ObjectToStringTryParse(objTripulante.DESC_TIPO_FUNCION);
                        o_Tripulante.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(objTripulante.DESC_TIPO_LICENCIA);
                        o_Tripulante.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(objTripulante.NRO_LICENCIA);
                        o_Tripulante.XFECHA_APTO_MEDICO = DataUtil.ObjectToStringTryParse(objTripulante.XFECHA_APTO_MEDICO);
                        o_Tripulante.FLG_VENCIDO_TRIPULANTE = DataUtil.ObjectToStringTryParse(objTripulante.FLG_VENCIDO_TRIPULANTE);
                        l_Personal_Aeronautico.Add(o_Tripulante);
                    }

                }

                var xEleTripulante = new XElement("ROW",
                            from emp in l_Personal_Aeronautico
                            select new XElement("T_GENM_EVALUADOR_LICENCIA",
                                           new XElement("ID_EVALUADOR_LICENCIA", emp.ID_EVALUADOR_LICENCIA),
                                           new XElement("ID_EVALUACION_COMPLEMENTARIA", emp.ID_EVALUACION_COMPLEMENTARIA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_EVAL", emp.NOMBRES_EVAL),
                                           new XElement("APELLIDO_PATERNO_EVAL", emp.APELLIDO_PATERNO_EVAL),
                                           new XElement("APELLIDO_MATERNO_EVAL", emp.APELLIDO_MATERNO_EVAL),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));

                //Resultado Evaluacion
                List<T_GEND_EVALUACION_RESULTADO> l_Evaluacion_Resultado = new List<T_GEND_EVALUACION_RESULTADO>();

                if (list_Evaluacion_Resultado != null)
                {
                    foreach (T_GEND_EVALUACION_RESULTADO objEvaluacionResultado in list_Evaluacion_Resultado)
                    {
                        T_GEND_EVALUACION_RESULTADO o_EvaluacionResultado = new T_GEND_EVALUACION_RESULTADO();

                        if (DataUtil.NullString(objEvaluacionResultado.XID_EVALUACION_RESULTADO).Trim().Equals(string.Empty))
                        {
                            o_EvaluacionResultado.ID_EVALUACION_RESULTADO = 0;
                        }
                        else
                        {
                            o_EvaluacionResultado.ID_EVALUACION_RESULTADO = Convert.ToInt32(CShrapEncryption.DecryptString(objEvaluacionResultado.XID_EVALUACION_RESULTADO, VariablesWeb.AuthKey));
                        }

                        o_EvaluacionResultado.ID_EVALUACION_COMPLEMENTARIA = (objEvaluacionResultado.XID_EVALUACION_COMPLEMENTARIA == null || objEvaluacionResultado.XID_EVALUACION_COMPLEMENTARIA.Equals(string.Empty) == true) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objEvaluacionResultado.XID_EVALUACION_COMPLEMENTARIA, VariablesWeb.AuthKey));
                        o_EvaluacionResultado.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(objEvaluacionResultado.ID_LISTA_VERIFICACION_DSA);
                        o_EvaluacionResultado.ID_DIMENSION_IDE = DataUtil.ObjectToIntTryParse(objEvaluacionResultado.ID_DIMENSION_IDE);
                        o_EvaluacionResultado.ID_SUBDIMENSION_IDE = DataUtil.ObjectToIntTryParse(objEvaluacionResultado.ID_SUBDIMENSION_IDE);
                        o_EvaluacionResultado.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objEvaluacionResultado.ID_RESULTADO_LISTA_DSA);
                        o_EvaluacionResultado.OBSERVACION = DataUtil.ObjectToStringTryParse(objEvaluacionResultado.OBSERVACION);
                        o_EvaluacionResultado.DESC_DIMENSION = DataUtil.ObjectToStringTryParse(objEvaluacionResultado.DESC_DIMENSION);
                        o_EvaluacionResultado.DESC_SUBDIMENSION = DataUtil.ObjectToStringTryParse(objEvaluacionResultado.DESC_SUBDIMENSION);
                        o_EvaluacionResultado.DESC_RESULTADO = DataUtil.ObjectToStringTryParse(objEvaluacionResultado.DESC_RESULTADO);


                        l_Evaluacion_Resultado.Add(o_EvaluacionResultado);
                    }

                }

                var xEleResultado = new XElement("ROW",
                            from emp in l_Evaluacion_Resultado
                            select new XElement("T_GEND_EVALUACION_RESULTADO",
                                           new XElement("ID_EVALUACION_RESULTADO", emp.ID_EVALUACION_RESULTADO),
                                           new XElement("ID_EVALUACION_COMPLEMENTARIA", emp.ID_EVALUACION_COMPLEMENTARIA),
                                           new XElement("ID_LISTA_VERIFICACION_DSA", emp.ID_LISTA_VERIFICACION_DSA),
                                           new XElement("ID_DIMENSION_IDE", emp.ID_DIMENSION_IDE),
                                           new XElement("ID_SUBDIMENSION_IDE", emp.ID_SUBDIMENSION_IDE),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION)
                                       ));

                List<int> l_Resultado = new List<int>();
                l_Resultado.Add((int)EnumResultadoLista.Insatisfactorio);
                l_Resultado.Add((int)EnumResultadoLista.SatisObservacion);

                string Id_Programacion_IDE = CShrapEncryption.EncryptString(o_Genm_Evaluacion_Complementaria.ID_PROGRAMACION_IDE.ToString(), VariablesWeb.AuthKey);

                var obsEvaluacion = new T_GENM_PROGRAMACION_IDE_LN().prd_view_programa_ide(Id_Programacion_IDE);

                o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<P>Se realizo el chequeo " + "<b>"+ obsEvaluacion.DESC_TIPO_CHEQUEO + "</b>" + " en " + "<b>" + o_Genm_Evaluacion_Complementaria.DESC_TIPO_EVALUACION + "</b>";
                if(obsEvaluacion.ID_TIPO_CHEQUEO == (int)EnumTipoChequeo.Inicial)
                {
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += " a <b>" + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL + " " + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL + " " + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL + "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += ", con resultado";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? "INSATISFACTORIO " : "SATISFACTORIO ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "quedando";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? " no apto(a) " : " apto(a) ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "para obtener la licencia de Tripulante de Cabina y Habilitación en el equipo <b>" + o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_MODELO + "</b>.";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</P>";
                }
                else if (obsEvaluacion.ID_TIPO_CHEQUEO == (int)EnumTipoChequeo.Competencia)
                {
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += " a T.C. <b>" + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL + " " + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL + " " + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL + "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += " con Licencia N° " + "<b>" + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA + "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += " en el equipo <b>" + o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_MODELO + "</b>";                    
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += ", con resultado ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? " INSATISFACTORIO " : " SATISFACTORIO ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "quedando";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? " no apto(a) " : " apto(a) ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "para continuar con sus funciones de tripulante de cabina.";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</P>";
                }
                else
                {
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += " a T.C. <b>" + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.NOMBRES_EVAL + " " + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_PATERNO_EVAL + " " + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.APELLIDO_MATERNO_EVAL + "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += " con Licencia N° " + "<b>" + obsEvaluacion.o_T_GENM_EVALUADOR_LICENCIA.NRO_LICENCIA + "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += ", con resultado ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? " INSATISFACTORIO " : " SATISFACTORIO ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "quedando";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? " no apto(a) " : " apto(a) ";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</b>";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "para obtener la habilitacion en el equipo <b>" + o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.DESC_MODELO + "</b>.";
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "</P>";
                }

                
                
                


                if (l_Evaluacion_Resultado.Where(p => l_Resultado.Any( q => q== p.ID_RESULTADO_LISTA_DSA)).Count() > 0)
                {
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<P>Observaciones encontradas en la Evaluación:";

                    foreach (var item in l_Evaluacion_Resultado.Where(p => l_Resultado.Any(q => q == p.ID_RESULTADO_LISTA_DSA)).ToList())
                    {
                        o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<P><B>" + item.DESC_DIMENSION + "  " + item.DESC_SUBDIMENSION + " (" + item.DESC_RESULTADO + "):</B></P>";
                        o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<P>" + item.OBSERVACION + "</P>";                        
                    }
                }
                else
                {
                    o_Genm_Evaluacion_Complementaria.OBSERVACION_GENERAL += "<P>No se encontraro observaciones en la Evaluación</P>";
                }

                

                if (DataUtil.NullString(objEvaluacionComplementaria.XID_EVALUACION_COMPLEMENTARIA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_insertar_evaluacion(o_Genm_Evaluacion_Complementaria, xEleTripulante, xEleResultado);
                }
                else
                {
                    o_Genm_Evaluacion_Complementaria.ID_EVALUACION_COMPLEMENTARIA = Convert.ToInt32(CShrapEncryption.DecryptString(objEvaluacionComplementaria.XID_EVALUACION_COMPLEMENTARIA.Trim(), VariablesWeb.AuthKey));
                    //o_Genm_Evaluacion_Complementaria.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objEvaluacionComplementaria.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));
                    

                    result = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_actualizar_evaluacion(o_Genm_Evaluacion_Complementaria, xEleTripulante, xEleResultado);
                    result["Id_Evaluacion"] = o_Genm_Evaluacion_Complementaria.ID_EVALUACION_COMPLEMENTARIA;
                    result["Id_Inspeccion"] = o_Genm_Evaluacion_Complementaria.ID_INSPECCION;
                    result["Id_Evaluacion_Aeronave"] = o_Genm_Evaluacion_Complementaria.o_T_GENM_AERONAVE_EVALUACION.ID_AERONAVE_EVALUACION;
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    T_GEND_EVALUACION_ARCHIVO o_Archivo = new T_GEND_EVALUACION_ARCHIVO();
                    o_Archivo.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(result["Id_Evaluacion"]);
                    o_Archivo.FEC_REG = Variables.FechaHoy;
                    o_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    resultArchivo = new T_GEND_EVALUACION_ARCHIVO_LN().prd_delete_file_eval(o_Archivo);

                    if (!string.IsNullOrEmpty(lArchivo))
                    {
                        foreach (var archivo in lArchivo.Split(','))
                        {
                            o_Archivo.ID_EVALUACION_ARCHIVO = DataUtil.ObjectToIntTryParse(archivo);
                            o_Archivo.FEC_REG = Variables.FechaHoy;
                            o_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            resultArchivo = new T_GEND_EVALUACION_ARCHIVO_LN().prd_update_file_eval(o_Archivo);
                        }
                    }
                    

                    if (Documento_Adjunto != null)
                    {
                        

                        foreach (HttpPostedFileBase Archivo in Documento_Adjunto)
                        {

                            string message = "";
                            string nombre_archivo = "";
                            string ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_EVALUACION_ARCHIVO o_T_Gend_Archivo = new T_GEND_EVALUACION_ARCHIVO();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(result["Id_Evaluacion"]);


                                resultArchivo = new T_GEND_EVALUACION_ARCHIVO_LN().prd_inserta_file_eval(o_T_Gend_Archivo);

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

                    if (o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0")
                    {
                        string Id_Programacion = CShrapEncryption.EncryptString(DataUtil.ObjectToStringTryParse(o_Genm_Evaluacion_Complementaria.ID_PROGRAMACION_IDE), VariablesWeb.AuthKey);

                        T_GENM_PROGRAMACION_IDE o_Programacion = new T_GENM_PROGRAMACION_IDE();
                        o_Programacion = new T_GENM_PROGRAMACION_IDE_LN().prd_detalle_programa_ide(Id_Programacion);

                        StringBuilder MailBody = new StringBuilder();
                        MailBody.Append("<h2><font color='#4B83C8' >Alerta de Cumplimiento de Evaluaciones IDE- DGAC</font></h2>");
                        MailBody.Append("<p>Buen dia Estimad@: <b>" + o_Programacion.NOMBRE_INSPECTOR + "</b>, a continuación se detalla el cumplimiento de la evaluación:<br><br>");
                        MailBody.Append("<table>");
                        MailBody.Append("<tr>");

                        MailBody.Append("<td><b>Empresa</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Programacion.DESC_RAZON_SOCIAL + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<td><b>IDE-TC</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<tr>");
                        MailBody.Append("<td><b>Mes</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Programacion.DESC_MES + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("<tr>");
                        MailBody.Append("<td><b>Tipo de Inspeccion</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td>" + o_Programacion.DESC_TIPO_INSPECCION + "</td>");
                        MailBody.Append("</tr>");

                        string color = o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? "#FF3933" : "#1AA17F";
                        string resultado = o_Genm_Evaluacion_Complementaria.FLG_SATISFACTORIA == "0" ? "INSATISFACTORIO" : "SATISFACTORIO";

                        MailBody.Append("<tr>");
                        MailBody.Append("<td><b>Resultado</b></td>");
                        MailBody.Append("<td><b>:</b></td>");
                        MailBody.Append("<td><font color='" + color + "'>" + resultado + "</td>");
                        MailBody.Append("</tr>");

                        MailBody.Append("</table>");

                        MailBody.Append("<p>Para mayor información <a href='" + Link + "'>Iniciar Sesión</a></p>");
                        MailBody.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font>");

                        int Idx = DataUtil.ObjectToIntTryParse(result["Id_Evaluacion"]);

                        List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_ide(o_Programacion.ID_INSPECTOR, o_Programacion.ID_COORDINACION_TECNICA);
                        List<string> l_Archivos = new T_GEND_EVALUACION_ARCHIVO_LN().prd_listar_archivos_ide(Idx);

                        CCorreo mail = new CCorreo();
                        byte[] ArrayReport = ReportArray(Idx, o_Programacion.ID_TIPO_CONFIGURACION);                        
                        result_correo = mail.EnviarConArchivosAdjuntos(mail.CorreoSerializado(l_T_Genm_Usuario), "", "CUMPLIMIENTO EVALUACIÓN IDE", MailBody, "EvaluacionIDE.pdf", "", "", ArrayReport, l_Archivos);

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
            //}


            return Json(new
            {
                rpta = true,//valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
            }, JsonRequestBehavior.AllowGet);
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvalComplementaria"];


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

        [UserSystem]
        public ActionResult Programacion(string Index = "")
        {
            //int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
            
            int coordinacion_tecnica = (int)EnumCoordinacionTecnica.Operaciones;
            int tipo_actividad = (int)EnumTipoActividad.Id_Complementaria;
            int Id_Usuario_Eval = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
            int Id_Persona_Juridica = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XPERSONA_JURIDICA, VariablesWeb.AuthKey));

            T_GENM_PROGRAMACION_IDE o_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();

            o_PROGRAMACION_IDE.ID_COORDINACION_TECNICA = coordinacion_tecnica;
            o_PROGRAMACION_IDE.ID_TIPO_ACTIVIDAD_DS = tipo_actividad;
            o_PROGRAMACION_IDE.ID_USUARIO_EVAL = Id_Usuario_Eval;
            o_PROGRAMACION_IDE.ID_PERSONA_JURIDICA = Id_Persona_Juridica;

            if (DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                
                o_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE_LN().prd_get_datos_programacion(o_PROGRAMACION_IDE);
                o_PROGRAMACION_IDE.l_T_GENM_INSPECTOR = o_PROGRAMACION_IDE.l_T_GENM_INSPECTOR.Where(p => p.ID_TIPO_INSPECTOR == (int)EnumTipoInspector.Id_IPO_TC).ToList();
            }else
            {
                o_PROGRAMACION_IDE.XID_PROGRAMACION_IDE = Index;
                o_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE_LN().prd_edit_programa_ide(o_PROGRAMACION_IDE);
                o_PROGRAMACION_IDE.l_T_GENM_INSPECTOR = o_PROGRAMACION_IDE.l_T_GENM_INSPECTOR.Where(p => p.ID_TIPO_INSPECTOR == (int)EnumTipoInspector.Id_IPO_TC).ToList();
            }
            

            return PartialView("Programacion", o_PROGRAMACION_IDE);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult EvaluarResultado(List<T_GEND_EVALUACION_RESULTADO> list_Resultado)
        {
            bool flag = false;
            string message = "";
            int cantInsatisfactorio = 0;
            int cantObsInsatisfactorio = 0;
            int cantDimensionI = 0;
            int cantDimensionSO = 0;
            int cantTotalSO = 0;
            int cantMultiplo = 0;
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            int Id_Insatisfactorio = (int)EnumResultadoLista.Insatisfactorio;
            int Id_ObsInsatisfactorio = (int)EnumResultadoLista.SatisObservacion;
            int Id_Dimension = (int)EnumDimensionIDE.M_Situaciones;

            try
            {
                if (list_Resultado == null)
                {
                    return Json(new
                    {
                        rpta = true,
                        message = message,
                        data = flag
                    }, JsonRequestBehavior.AllowGet);
                }
                
                cantInsatisfactorio = list_Resultado.Where(p => p.ID_RESULTADO_LISTA_DSA == Id_Insatisfactorio && p.ID_DIMENSION_IDE != Id_Dimension).Count();
                cantObsInsatisfactorio = list_Resultado.Where(p => p.ID_RESULTADO_LISTA_DSA == Id_ObsInsatisfactorio && p.ID_DIMENSION_IDE != Id_Dimension).Count();
                cantDimensionI = list_Resultado.Where(p => p.ID_RESULTADO_LISTA_DSA == Id_Insatisfactorio && p.ID_DIMENSION_IDE == Id_Dimension).Count();
                cantDimensionSO = list_Resultado.Where(p => p.ID_RESULTADO_LISTA_DSA == Id_ObsInsatisfactorio && p.ID_DIMENSION_IDE == Id_Dimension).Count();
                cantTotalSO = cantObsInsatisfactorio + cantDimensionSO;

                if (cantDimensionI >= 1 || cantDimensionSO >=2)
                {
                    return Json(new
                    {
                        rpta = true,
                        message = message,
                        data = true
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (cantTotalSO % 2 == 0)
                    {
                        cantMultiplo = cantTotalSO / 2;

                        cantInsatisfactorio = cantInsatisfactorio + cantMultiplo;
                    }
                    else
                    {
                        if (cantTotalSO >=2)
                        {
                            cantInsatisfactorio = cantInsatisfactorio + 1;
                        }
                    }


                    if (cantInsatisfactorio >= 2 || cantTotalSO >= 4)
                    {
                        return Json(new
                        {
                            rpta = true,
                            message = message,
                            data = true
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                return Json(new
                {
                    rpta = true,
                    message = message,
                    data = flag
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
        public ActionResult DownloadDocumento(string Index = "")
        {            
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvaluacion"];

            int Id_Evaluacion = DataUtil.ObjectToIntTryParse(Index);

            T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA();

            o_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_rpt_eval_complementaria(Id_Evaluacion);

            //string Ruta_Documento = @"\\" + server
            //    + @"\" + carpeta
            //    + @"\" + o_Evaluacion.NUMERO_GEN;

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Evaluacion.DESC_ANIO;

            if (!System.IO.Directory.Exists(Ruta_Documento))
            {
                System.IO.Directory.CreateDirectory(Ruta_Documento);
            }

            Ruta_Documento = Ruta_Documento + @"\" + o_Evaluacion.NUMERO_GEN;

            //string ContentType = "application/pdf";

            //if (System.IO.File.Exists(Ruta_Documento))
            //{                
            //    Response.AppendHeader("Content-Disposition", "attachment; filename=Evaluacion.pdf" );

            //    return File(Ruta_Documento, ContentType);
            //}
            //else
            //{
                byte[] ArrayReporte = ReportArray(o_Evaluacion.ID_EVALUACION_COMPLEMENTARIA, o_Evaluacion.ID_TIPO_CONFIGURACION);

                if (ArrayReporte != null)
                {


                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //System.IO.File.WriteAllBytes
                    System.IO.File.WriteAllBytes(Ruta_Documento, ArrayReporte);

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            //}


                

        }

        private byte[] ReportArray(int Id_Evaluacion, int Id_Tipo_Configuracion)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "";
                if (Id_Tipo_Configuracion == (int)Enum_Lista_Tipo_Configuracion.IdTipoEval_08)
                {
                    beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptEvalComplementaria.rdl";
                }
                else if(Id_Tipo_Configuracion == (int)Enum_Lista_Tipo_Configuracion.IdTipoEval_10) {
                    beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptEvalComplementaria02.rdl";
                }
                else
                {
                    beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptEvalComplementaria03.rdl";
                }
                
                beReporte.RUTA_REPORTE = "";
                string Id_Eval = DataUtil.ObjectToStringTryParse(Id_Evaluacion);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_EVAL_COMPLEMENTARIA", Str_Value = Id_Eval });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        [UserSystem]
        public ActionResult DownloadArchivo(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvalComplementaria"];

            T_GEND_EVALUACION_ARCHIVO o_Gend_Archivo = new T_GEND_EVALUACION_ARCHIVO_LN().prd_det_files_evaluacion(Index);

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

        [UserSystem]
        public ActionResult BajaProgramacion(string Index = "", bool Flg = false)
        {
            //int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));

            T_GENM_PROGRAMACION_IDE o_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE();
                        
            if (Flg)
            {
                Index = CShrapEncryption.EncryptString(Index.Trim(), VariablesWeb.AuthKey);
                o_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE_LN().prd_view_programa_ide(Index);
                o_PROGRAMACION_IDE.FLG_VISTA = Flg;
            }

            o_PROGRAMACION_IDE.XID_PROGRAMACION_IDE = Index;

            return PartialView("BajaProgramacion", o_PROGRAMACION_IDE);
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveBajaProgramacionIDE(T_GENM_PROGRAMACION_IDE objProgramacion)
        {
            //o_T_GENM_EVALUACION_COMPLEMENTARIA.FEC_ACT = DateTime.Now;
            //o_T_GENM_EVALUACION_COMPLEMENTARIA.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                objProgramacion.FEC_REG = Variables.FechaHoy;
                objProgramacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objProgramacion.FEC_ACT = Variables.FechaHoy;
                objProgramacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                if (!DataUtil.NullString(objProgramacion.XID_PROGRAMACION_IDE).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_PROGRAMACION_IDE_LN().prd_baja_programa_ide(objProgramacion);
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
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult VerManual(string xid_aeronave_pa = "")
        {
            
            return View();
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ViewManual()
        {
            bool flag = true;
            string message = "";
            string pdfBase64 = "";
            BEReporte beReporte = new BEReporte();

            try
            {
                string NOMBRE_PDF = "ManuaL_IDE.pdf";
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvaluacion"];

                string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + NOMBRE_PDF;

                if (System.IO.File.Exists(Ruta_Documento))
                {
                    byte[] pdfBytes = System.IO.File.ReadAllBytes(Ruta_Documento);
                    pdfBase64 = Convert.ToBase64String(pdfBytes);
                }

            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = pdfBase64,
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }
        public ActionResult ObtenerArchivoFisico()
        {
            string NOMBRE_PDF = "ManuaL_IDE.pdf";
            string ContentType = GetMimeType(Path.GetExtension(NOMBRE_PDF));

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvaluacion"];

            string Ruta_Documento = @"\\"
                                    + server
                                    + @"\"
                                    + carpeta
                                    + @"\"
                                    + NOMBRE_PDF;



            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = NOMBRE_PDF, Inline = false };

                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystem]
        public ActionResult ReporteIDE(int In_Anio = 0, int In_Mes_Inicio = 0, int In_Mes_Fin = 0, int In_Tipo = 0)
        {
            int Id_Usuario_Eval = 0;
            int Id_Inspector = 0;

            if (In_Tipo == 0)
            {
                Id_Usuario_Eval = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
                Id_Inspector = 0;
            }
            else
            {
                Id_Usuario_Eval = 0;
                Id_Inspector = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            }

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_Evaluaciones";
            string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string[] Celda_Excel = new string[100];

            #region Generamos_Celdas_Alfabeto - EXCEL
            /*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            int cont_vector = 0;
            int p = 0;
            for (int i = 0; i <= Alfabeto.Length; i++)
            {
                if (cont_vector >= Alfabeto.Length)
                {
                    if (i == Alfabeto.Length)
                    {
                        i = 0;
                        Celda_Excel[cont_vector] = Celda_Excel[p].ToString() + Alfabeto.Substring(i, 1);
                        p++;
                    }
                    else
                        Celda_Excel[cont_vector] = Celda_Excel[p - 1].ToString() + Alfabeto.Substring(i, 1);
                }
                else
                    Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

                if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
                else break;
            }

            #endregion

            try
            {
                List<T_GENM_EVALUACION_COMPLEMENTARIA> l_Evaluacion = new List<T_GENM_EVALUACION_COMPLEMENTARIA>();
                l_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_rpt_bandeja_eval(In_Anio, In_Mes_Inicio, In_Mes_Fin, Id_Usuario_Eval, Id_Inspector);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("EVALUACIONES");
                
                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("LISTADO DE EVALUACIONES REALIZADAS")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Range("A" + fila +":M" + fila).Merge();

                //
                ++fila;

                HojaData.Cell("A" + fila).SetValue("NUMERO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("MES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("GIRO - HABILITACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("TIPO EVALUACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("TIPO CHEQUEO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).SetValue("AERODROMO ORIGEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).SetValue("AERODROMO DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("I" + fila).SetValue("FECHA INSPECCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).SetValue("RESULTADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("K" + fila).SetValue("AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("L" + fila).SetValue("INSPECTOR ENCARGADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Cell("M" + fila).SetValue("INSTRUCTOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in l_Evaluacion)
                {
                    ++fila;
                    HojaData.Cell("A" + fila).SetValue(item.NUMERO_GEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    
                    HojaData.Cell("B" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("C" + fila).SetValue(item.DESC_EMPRESA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("D" + fila).SetValue(item.DESC_GIRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("E" + fila).SetValue(item.DESC_TIPO_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("F" + fila).SetValue(item.DESC_TIPO_CHEQUEO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("G" + fila).SetValue(item.DESC_AERODROMO_INICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("H" + fila).SetValue(item.DESC_AERODROMO_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("I" + fila).SetValue(item.DESC_FECHA_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("J" + fila).SetValue(item.DESC_ESTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("K" + fila).SetValue(item.DESC_MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("L" + fila).SetValue(item.NOMBRE_INSPECTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("M" + fila).SetValue(item.NOMBRE_INSTRUCTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#F1EED8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }
                                
                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();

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
        public ActionResult DownloadManual()
        {
            string NOMBRE_PDF = "ManuaL_IDE.pdf";
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaEvaluacion"];

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + NOMBRE_PDF;

            string ContentType = GetMimeType(NOMBRE_PDF.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                //var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO.Split('.')[0], Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + NOMBRE_PDF);

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetDatosRepresentante(string XID_TIPO_DOCUMENTO, string NUMERO_DOCUMENTO)
        {
            bool valido = true;
            string error = "";
            bool flg_conexion = true;
            int t_document = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));

            T_GENM_PERSONA_NATURAL o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL();

            try
            {
                o_T_GENM_PERSONA_NATURAL = new T_GENM_PERSONA_NATURAL_LN().prd_lista_persona_dni(t_document, NUMERO_DOCUMENTO);

                if (o_T_GENM_PERSONA_NATURAL == null)
                {
                    switch (t_document)
                    {
                        case (int)EnumTipoDocumentoIdentidad.DNI:
                            var response = new mResponse();
                            o_T_GENM_PERSONA_NATURAL = new ReniecSvcAgent().ConsultarPorNumeroDeDocumento(NUMERO_DOCUMENTO, out response);
                            error = response.Mensaje;
                            break;
                        case (int)EnumTipoDocumentoIdentidad.CE:
                            o_T_GENM_PERSONA_NATURAL = wwss_detalle_persona_CE(NUMERO_DOCUMENTO, out error, out flg_conexion);
                            break;
                        case (int)EnumTipoDocumentoIdentidad.PASAPORTE:
                            error = "El servicio no esta disponible para el Tipo Documento: Pasaporte. Ingrese los datos manualmente";
                            flg_conexion = false;
                            break;
                    }

                    if (o_T_GENM_PERSONA_NATURAL == null)
                    {
                        return Json(new
                        {
                            rpta = !valido,
                            errores = error,
                            flg_conexion = flg_conexion
                        }, JsonRequestBehavior.AllowGet);
                    }

                }



            }
            catch (Exception)
            {
                o_T_GENM_PERSONA_NATURAL = null;
            }
            return Json(new
            {
                rpta = valido,
                dato = o_T_GENM_PERSONA_NATURAL,
                flg_conexion = flg_conexion
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult EvaluacionAdmin()
        {
            int coordinacion_tecnica = Convert.ToInt32(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Equals(string.Empty) == true ? "0" : CShrapEncryption.DecryptString(DataUtil.ObjectToStringTryParse(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA), VariablesWeb.AuthKey));
            T_GENM_PROGRAMACION_IDE o_Programacion = new T_GENM_PROGRAMACION_IDE();

            o_Programacion = new T_GENM_PROGRAMACION_IDE_LN().prd_filtros_lista_evaluacion(coordinacion_tecnica);

            var mes_pa = DateTime.Now.Month.ToString();
            o_Programacion.ID_MES_INICIO = Convert.ToInt32(1);
            o_Programacion.ID_MES_FIN = Convert.ToInt32(mes_pa);

            DateTime hoy = DateTime.Now;
            o_Programacion.ID_ANIO = hoy.Year;
            ViewBag.fecha1 = new DateTime(hoy.Year, hoy.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);
            o_Programacion.FECHA_INICIO = ViewBag.fecha1;
            o_Programacion.FECHA_FIN = ViewBag.fecha2;

            return View(o_Programacion);
        }

        [UserSystem]
        [HttpPost]
        public JsonResult ListarEvaluaciones(T_GENM_PROGRAMACION_IDE o_Programacion)
        {
            List<T_GENM_PROGRAMACION_IDE> l_GENM_PROGRAMACION_IDE = new List<T_GENM_PROGRAMACION_IDE>();
            string message = "";
            int pageSize = 0;
            try
            {
                l_GENM_PROGRAMACION_IDE = new T_GENM_PROGRAMACION_IDE_LN().prd_listar_evaluaciones_IDE(o_Programacion.ID_PERSONA_JURIDICA, o_Programacion.ID_INSPECTOR, o_Programacion.ID_PERSONA_NATURAL, o_Programacion.ID_LISTA_VERIFICACION_DSA, o_Programacion.ID_ESTADO_PROGRAMACION, o_Programacion.ID_TIPO_CHEQUEO, o_Programacion.XFECHA_INICIO, o_Programacion.XFECHA_FIN, o_Programacion.page, o_Programacion.pageSize);
                o_Programacion.pageSize = l_GENM_PROGRAMACION_IDE.Count == 0 ? 0 : l_GENM_PROGRAMACION_IDE[0].TotalVirtual;

            }
            catch (Exception ex)
            {

                message = ex.Message;

            }
            return Json(new
            {
                TOTAL = o_Programacion.pageSize,
                DATA = l_GENM_PROGRAMACION_IDE
            }, JsonRequestBehavior.AllowGet);

            
        }

        [UserSystemAttribute]
        [HttpGet]
        public JsonResult ListarInstructor(string In_Criterio, int Id_Persona_Juridica = 0)
        {
            string message = "";

            In_Criterio = "%" + In_Criterio + "%";
            List<BEPersonal> l_Autocomplete = new List<BEPersonal>();

            try
            {
                l_Autocomplete = new T_GENM_PROGRAMACION_IDE_LN().prd_lista_instructor(In_Criterio, Id_Persona_Juridica);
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
        public ActionResult ReporteGeneralIDE(int In_Id_Persona_Juridica = 0, int In_Id_Inspector = 0, int In_Id_Persona_Natural = 0, int In_Id_Lista = 0, int In_Id_Tipo_Chequeo = 0, int In_Id_Estado_Programacion = 0, string In_Fecha_Inicio = "", string In_Fecha_Fin = "")
        {
            
            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_Evaluaciones";
            //string Alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            //string[] Celda_Excel = new string[100];

            //#region Generamos_Celdas_Alfabeto - EXCEL
            ///*GENERAMOS UN VECTOR PARA PINTAR EN LAS HOJAS DE EXCEL*/

            //int cont_vector = 0;
            //int p = 0;
            //for (int i = 0; i <= Alfabeto.Length; i++)
            //{
            //    if (cont_vector >= Alfabeto.Length)
            //    {
            //        if (i == Alfabeto.Length)
            //        {
            //            i = 0;
            //            Celda_Excel[cont_vector] = Celda_Excel[p].ToString() + Alfabeto.Substring(i, 1);
            //            p++;
            //        }
            //        else
            //            Celda_Excel[cont_vector] = Celda_Excel[p - 1].ToString() + Alfabeto.Substring(i, 1);
            //    }
            //    else
            //        Celda_Excel[cont_vector] = Alfabeto.Substring(i, 1);

            //    if (cont_vector < Celda_Excel.Count() - 1) cont_vector++;
            //    else break;
            //}

            //#endregion

            try
            {
                List<T_GENM_EVALUACION_COMPLEMENTARIA> l_Evaluacion = new List<T_GENM_EVALUACION_COMPLEMENTARIA>();
                l_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_rpt_evaluaciones(In_Id_Persona_Juridica, In_Id_Inspector, In_Id_Persona_Natural, In_Id_Lista, In_Id_Tipo_Chequeo, In_Id_Estado_Programacion, In_Fecha_Inicio, In_Fecha_Fin);

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("EVALUACIONES");
                string color= "";
                var fila = 4;

                HojaData.Cell("A" + fila).SetValue("LISTADO DE EVALUACIONES REALIZADAS")
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                HojaData.Range("A" + fila + ":R" + fila).Merge();

                //
                ++fila;

                HojaData.Cell("A" + fila).SetValue("AÑO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("MES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("EMPRESA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("GIRO - HABILITACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);                
                HojaData.Cell("E" + fila).SetValue("TIPO CHEQUEO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("FECHA PROGRMACIÓN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).SetValue("IPO-TC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).SetValue("IDE-TC").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("I" + fila).SetValue("DATOS EVALUADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).SetValue("ESTADO EVALUACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("K" + fila).SetValue("NUMERO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("L" + fila).SetValue("TIPO EVALUACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);                
                HojaData.Cell("M" + fila).SetValue("AERODROMO ORIGEN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("N" + fila).SetValue("AERODROMO DESTINO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("O" + fila).SetValue("FECHA INSPECCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("P" + fila).SetValue("RESULTADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("Q" + fila).SetValue("AERONAVE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("R" + fila).SetValue("MDOELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                foreach (var item in l_Evaluacion)
                {
                    ++fila;

                    color = item.ID_ESTADO_PROGRAMACION == (int)EnumEstadoEvalIDE.Id_Cumplida ? "#20B2AA" : (item.ID_ESTADO_PROGRAMACION == (int)EnumEstadoEvalIDE.Id_Programada ? "#D8F781" : (item.ID_ESTADO_PROGRAMACION == (int)EnumEstadoEvalIDE.Id_No_Cumplida ? "#FE2E2E" : "#FFE933"));
                    

                    HojaData.Cell("A" + fila).SetValue(item.DESC_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("B" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("C" + fila).SetValue(item.DESC_EMPRESA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("D" + fila).SetValue(item.DESC_GIRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("E" + fila).SetValue(item.DESC_TIPO_CHEQUEO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("F" + fila).SetValue(item.XFECHA_PROGRAMACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("G" + fila).SetValue(item.NOMBRE_INSPECTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("H" + fila).SetValue(item.NOMBRE_INSTRUCTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("I" + fila).SetValue(item.NOMBRE_EVALUADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("J" + fila).SetValue(item.DESC_ESTADO_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("K" + fila).SetValue(item.NUMERO_GEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("L" + fila).SetValue(item.DESC_TIPO_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("M" + fila).SetValue(item.DESC_AERODROMO_INICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                    HojaData.Cell("N" + fila).SetValue(item.DESC_AERODROMO_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("O" + fila).SetValue(item.DESC_FECHA_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("P" + fila).SetValue(item.DESC_ESTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("Q" + fila).SetValue(item.DESC_MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                    HojaData.Cell("R" + fila).SetValue(item.DESC_MODELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml(color))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);

                }

                /*Imagen*/
                WebClient wc = new WebClient();
                byte[] bytes = wc.DownloadData("https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC_xs.png");
                MemoryStream ms_image = new MemoryStream(bytes);

                HojaData.AddPicture(ms_image)
                    .MoveTo(HojaData.Cell("A1").Address)
                    .Scale(0.7);

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();
                HojaData.Column(14).AdjustToContents();
                HojaData.Column(15).AdjustToContents();
                HojaData.Column(16).AdjustToContents();
                HojaData.Column(17).AdjustToContents();
                HojaData.Column(18).AdjustToContents();
                HojaData.Column(19).AdjustToContents();
                HojaData.Column(20).AdjustToContents();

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

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult EliminarEval(T_GENM_PROGRAMACION_IDE objProgramacion)
        {            
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            
            try
            {               
                objProgramacion.FEC_REG = Variables.FechaHoy;
                objProgramacion.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                objProgramacion.FEC_ACT = Variables.FechaHoy;
                objProgramacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                if (!DataUtil.NullString(objProgramacion.XID_PROGRAMACION_IDE).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_PROGRAMACION_IDE_LN().prd_eliminar_evaluacion_ide(objProgramacion);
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
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult SaveHabilitarEval(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_EVALUACION_COMPLEMENTARIA o_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA();

                o_Evaluacion.ID_EVALUACION_COMPLEMENTARIA = DataUtil.ObjectToIntTryParse(Index);
                o_Evaluacion.FEC_ACT = DateTime.Now;
                o_Evaluacion.FEC_ACT = Variables.FechaHoy;
                o_Evaluacion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                

                result = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_habilitar_evaluacion(o_Evaluacion);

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
        public ActionResult ReporteDataIDE()
        {

            var HojaExcel = new XLWorkbook();

            var name_excel = "Reporte_Evaluaciones";
            

            try
            {
                List<T_GENM_EVALUACION_COMPLEMENTARIA> l_Evaluacion = new List<T_GENM_EVALUACION_COMPLEMENTARIA>();
                l_Evaluacion = new T_GENM_EVALUACION_COMPLEMENTARIA_LN().prd_rpt_data_evalaucion();

                //PONEMOS EL NOMBRE DE LA HOJA
                var HojaData = HojaExcel.Worksheets.Add("EVALUACIONES");
                string color = "";
                var fila = 2;

                HojaData.Cell("A" + fila).SetValue("LISTADO TOTAL DE EVALUACIONES")
                                  .Style                                  
                                  .Font.SetBold(true);

                //HojaData.Range("A" + fila + ":Z" + fila).Merge();

                //
                ++fila;
                ++fila;

                HojaData.Cell("A" + fila).SetValue("ID_PROGRAMACION_IDE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("B" + fila).SetValue("NOMBRE_INSPECTOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("C" + fila).SetValue("DESC_LISTA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("D" + fila).SetValue("DESC_ANIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("E" + fila).SetValue("DESC_MES").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("F" + fila).SetValue("ID_ESTADO_PROGRAMACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("G" + fila).SetValue("ID_USUARIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("H" + fila).SetValue("ID_EVALUACION_COMPLEMENTARIA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("I" + fila).SetValue("DESC_TIPO_EVALUACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("J" + fila).SetValue("DESC_TIPO_CHEQUEO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("K" + fila).SetValue("DESCRIPCION_GIRO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("L" + fila).SetValue("DESC_ESTADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("M" + fila).SetValue("NUM_GENERADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("N" + fila).SetValue("RAZON_SOCIAL").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("O" + fila).SetValue("DESC_AERODROMO_INICIO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("P" + fila).SetValue("DESC_AERODROMO_FIN").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("Q" + fila).SetValue("MATRICULA").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("R" + fila).SetValue("MODELO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("S" + fila).SetValue("FECHA_INSPECCION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("T" + fila).SetValue("NOMBRE_INSTRUCTOR").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("U" + fila).SetValue("NOMBRE_EVALUADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("V" + fila).SetValue("DESC_ESTADO_EVALUACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("W" + fila).SetValue("FECHA_PROGRAMACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("X" + fila).SetValue("DESC_DIMENSION_IDE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("Y" + fila).SetValue("DESC_SUB_DIMENSION_IDE").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("Z" + fila).SetValue("DESC_RESULTADO").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                HojaData.Cell("AA" + fila).SetValue("OBSERVACION").Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center)
                                  .Fill.SetBackgroundColor(XLColor.FromHtml("#D8D8D8"))
                                  .Font.SetBold(true)
                                  .Border.SetOutsideBorder(XLBorderStyleValues.Medium);


                foreach (var item in l_Evaluacion)
                {
                    ++fila;

                    color = "";


                    HojaData.Cell("A" + fila).SetValue(item.ID_PROGRAMACION_IDE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("B" + fila).SetValue(item.NOMBRE_INSPECTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("C" + fila).SetValue(item.DESC_LISTA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("D" + fila).SetValue(item.DESC_ANIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("E" + fila).SetValue(item.DESC_MES)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("F" + fila).SetValue(item.ID_ESTADO_PROGRAMACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("G" + fila).SetValue(item.ID_USUARIO_ACT)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("H" + fila).SetValue(item.ID_EVALUACION_COMPLEMENTARIA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("I" + fila).SetValue(item.DESC_TIPO_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("J" + fila).SetValue(item.DESC_TIPO_CHEQUEO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("K" + fila).SetValue(item.DESC_GIRO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("L" + fila).SetValue(item.DESC_ESTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("M" + fila).SetValue(item.NUMERO_GEN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("N" + fila).SetValue(item.DESC_EMPRESA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("O" + fila).SetValue(item.DESC_AERODROMO_INICIO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("P" + fila).SetValue(item.DESC_AERODROMO_FIN)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("Q" + fila).SetValue(item.DESC_MATRICULA)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("R" + fila).SetValue(item.DESC_MODELO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("S" + fila).SetValue(item.DESC_FECHA_INSPECCION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("T" + fila).SetValue(item.NOMBRE_INSTRUCTOR)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("U" + fila).SetValue(item.NOMBRE_EVALUADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("V" + fila).SetValue(item.DESC_ESTADO_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("W" + fila).SetValue(item.XFECHA_PROGRAMACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("X" + fila).SetValue(item.DESC_DIMENSION_IDE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("Y" + fila).SetValue(item.DESC_SUB_DIMENSION_IDE)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("Z" + fila).SetValue(item.DESC_RESULTADO)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
                    HojaData.Cell("AA" + fila).SetValue(item.OBSERVACION_EVALUACION)
                                  .Style
                                  .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);

                }

              

                HojaData.Column(1).AdjustToContents();
                HojaData.Column(2).AdjustToContents();
                HojaData.Column(3).AdjustToContents();
                HojaData.Column(4).AdjustToContents();
                HojaData.Column(5).AdjustToContents();
                HojaData.Column(6).AdjustToContents();
                HojaData.Column(7).AdjustToContents();
                HojaData.Column(8).AdjustToContents();
                HojaData.Column(9).AdjustToContents();
                HojaData.Column(10).AdjustToContents();
                HojaData.Column(11).AdjustToContents();
                HojaData.Column(12).AdjustToContents();
                HojaData.Column(13).AdjustToContents();
                HojaData.Column(14).AdjustToContents();
                HojaData.Column(15).AdjustToContents();
                HojaData.Column(16).AdjustToContents();
                HojaData.Column(17).AdjustToContents();
                HojaData.Column(18).AdjustToContents();
                HojaData.Column(19).AdjustToContents();
                HojaData.Column(20).AdjustToContents();
                HojaData.Column(21).AdjustToContents();
                HojaData.Column(22).AdjustToContents();
                HojaData.Column(23).AdjustToContents();
                HojaData.Column(24).AdjustToContents();
                HojaData.Column(25).AdjustToContents();
                HojaData.Column(26).AdjustToContents();
                HojaData.Column(27).AdjustToContents();
                HojaData.Column(28).AdjustToContents();
                HojaData.Column(29).AdjustToContents();
                HojaData.Column(30).AdjustToContents();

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

        #region CONSULTA RENIEC
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_natural(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            WSReniecConsultaDNIHttpService wsReniecConsultaDNI = new WSReniecConsultaDNIHttpService();
            wsReniecConsultaDNI.Timeout = 20000;
            wsReniecConsultaDNI.Proxy = _webP;
            wsReniecConsultaDNI.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {
                var consultaDNI = new objConsultaDNI()
                {
                    usuario = Variables.usuario_RENIEC,
                    password = Variables.password_RENIEC,
                    nuDniConsulta = (NUMERO_DOCUMENTO ?? "")
                };
                var response = wsReniecConsultaDNI.ReniecConsultDni(new ReniecConsultDni() { consultaDNI = consultaDNI });

                if (response.ListaConsulta.coResultado == "0000")
                {
                    var datosPersona = response.ListaConsulta.datosPersona;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.prenombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.apPrimer;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.apSegundo;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else if (response.ListaConsulta.coResultado == "1002")
                {
                    error = "La contraseña para consultar el servicio del DNI está caducada. Por favor ingrese los datos manualmente.";
                    flg_conexion = false;
                }
                else
                {
                    error = "DNI consultado no válido";
                }
            }
            catch
            {
                error = "El servicio con la reniec no esta operativo, por favor continue rellenando lo campos maunalmente";
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }

        #endregion

        #region CONSULTA CE
        private T_GENM_PERSONA_NATURAL wwss_detalle_persona_CE(string NUMERO_DOCUMENTO, out string error, out bool flg_conexion)
        {
            string proxy = ConfigurationManager.AppSettings["Proxy"].ToString();
            string nproxy = ConfigurationManager.AppSettings["NProxy"].ToString();

            WebProxy _webP = new System.Net.WebProxy(proxy, Convert.ToInt32(nproxy));
            ServiciosOngeiMTC wsServiceOngei = new ServiciosOngeiMTC();
            wsServiceOngei.Timeout = 20000;
            wsServiceOngei.Proxy = _webP;
            wsServiceOngei.Proxy.Credentials = CredentialCache.DefaultNetworkCredentials;

            error = "";
            flg_conexion = true;

            T_GENM_PERSONA_NATURAL o_Persona_Natural = null;

            try
            {

                CarnetExtranjeria o_CarnetExt = new CarnetExtranjeria();
                o_CarnetExt = wsServiceOngei.MigraciogetCarnetExt(NUMERO_DOCUMENTO, "CE");


                var response = o_CarnetExt.numRespuesta;

                if (response == "0000")
                {
                    var datosPersona = o_CarnetExt;

                    o_Persona_Natural = new T_GENM_PERSONA_NATURAL();
                    o_Persona_Natural.NOMBRE = datosPersona.nombres;
                    o_Persona_Natural.APELLIDO_PATERNO = datosPersona.primerApellido;
                    o_Persona_Natural.APELLIDO_MATERNO = datosPersona.segundoApellido;
                    o_Persona_Natural.NUMERO_DOCUMENTO = NUMERO_DOCUMENTO;
                }
                else
                {
                    error = "Carnet Ext. consultado no válido";
                }
            }
            catch
            {
                error = "El servicio de consulta no esta operativo, por favor continue rellenando lo campos maunalmente";
                flg_conexion = false;
            }

            return o_Persona_Natural;
        }

        #endregion

    }
}
