using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.EMMA;
using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Org.BouncyCastle.Bcpg.OpenPgp;
using PDGAC_Integrado.Controllers.Base;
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
using UtilFactoria.Log;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class BandejaRBSController : baseController
    {
        //
        // GET: /BandejaRBS/

        private static readonly ILogger _logger = LogHelper.GetLogger(typeof(BandejaRBSController));


        public ActionResult Index()
        {
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();

            ViewBag.PersonaJuridica = new T_GENM_VIGILANCIA_RBS_LN().prd_listar_empresa_rbs();
            ViewBag.CT = new T_GENM_VIGILANCIA_RBS_LN().prd_listar_ct_rbs();

            DateTime date = DateTime.Now;
            ViewBag.fecha1 = new DateTime(date.Year, date.Month, 1);
            ViewBag.fecha2 = ViewBag.fecha1.AddMonths(1).AddDays(-1);



            return View(o_RBS);
        }

        [HttpPost]
        public JsonResult ListarVigilanciaRBS(int Id_CT = 0, int Id_Persona_Juridica = 0, string str_fec_ini = "", string str_fec_fin = "", int page = 0, int pageSize = 10)
        {

            List<T_GENM_VIGILANCIA_RBS> l_Lista_RBS = new List<T_GENM_VIGILANCIA_RBS>();

            l_Lista_RBS = new T_GENM_VIGILANCIA_RBS_LN().prd_pag_vigilancia_rbs(Id_CT, Id_Persona_Juridica, str_fec_ini, str_fec_fin, page, pageSize);

           

            pageSize = l_Lista_RBS.Count == 0 ? 0 : l_Lista_RBS[0].TotalVirtual;

            return Json(new { l_Lista = l_Lista_RBS, pageSize = pageSize });
        }

        [HttpPost]
        public JsonResult ListarLibroRBS(string Index)
        {

            List<T_MAE_LIBRO_RBS> l_Libro_RBS = new List<T_MAE_LIBRO_RBS>();

            l_Libro_RBS = new T_MAE_LIBRO_RBS_LN().prd_get_libro_rbs();

            return Json(new { l_Libro_RBS = l_Libro_RBS, Index = Index });
        }

        public ActionResult addRegistroRBS(string Index ="")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();

            if (!Index.Trim().Equals(string.Empty))
            {
                o_RBS = new T_GENM_VIGILANCIA_RBS_LN().prd_get_datos_rbs(Index);

                o_RBS.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
                o_RBS.l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_air_ope_cord_tec_inter(Id_Coordinacion_Tecnica);
                o_RBS.l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_ct_inspector(Id_Coordinacion_Tecnica);

                o_RBS.XID_PERSONA_JURIDICA = o_RBS.l_T_Genm_Persona_Juridica.Where(p => p.ID_PERSONA_JURIDICA == o_RBS.ID_PERSONA_JURIDICA).FirstOrDefault().XPERSONAJURIDICA;
                var Id_Persona_Juridica = o_RBS.l_T_Genm_Persona_Juridica.Where(p => p.ID_PERSONA_JURIDICA == o_RBS.ID_PERSONA_JURIDICA).FirstOrDefault().XID_PERSONA_JURIDICA;
                var Anio = o_RBS.l_T_Mae_Ano.Where(p => p.ID_ANO == o_RBS.ID_ANO).FirstOrDefault().DESCRIPCION;
                
                o_RBS.l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_habi_per_j(Id_Coordinacion_Tecnica, Id_Persona_Juridica, Anio);
                foreach (var obj in new T_GENM_GIRO_LN().prd_sel_girhab_per_int(Id_Coordinacion_Tecnica, Id_Persona_Juridica, Anio))
                {
                    o_RBS.l_T_Genm_Giro.Add(obj);
                }

                o_RBS.XID_GIRO = o_RBS.l_T_Genm_Giro.Where(p => p.ID_GIRO == o_RBS.ID_GIRO && p.ID_HABILITACION == o_RBS.ID_HABILITACION).FirstOrDefault().XGIRO;
                
                
                o_RBS.l_T_Genm_Inspector_Otro = new T_GENM_INSPECTOR_LN().prd_get_ct_inspector(Id_Coordinacion_Tecnica).Where(p => p.ID_INSPECTOR != o_RBS.ID_INSPECTOR).ToList();

            }
            else
            {
                o_RBS.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
                o_RBS.l_T_Genm_Persona_Juridica = new T_GENM_PERSONA_JURIDICA_LN().prd_sel_air_ope_cord_tec_inter(Id_Coordinacion_Tecnica);
                o_RBS.l_T_Genm_Giro = new List<T_GENM_GIRO>();
                o_RBS.l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_ct_inspector(Id_Coordinacion_Tecnica);
                o_RBS.l_T_Genm_Inspector_Otro = new List<T_GENM_INSPECTOR>();
            }

            o_RBS.XID_VIGILANCIA_RBS = Index;

            return PartialView("addRegistroRBS", o_RBS);
        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GiroPJAirOpe(string Index, string Anio)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                List<T_GENM_GIRO> l_T_Genm_Giro = new List<T_GENM_GIRO>();

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Giro = new T_GENM_GIRO_LN().prd_sel_giro_habi_per_j(Id_Coordinacion_Tecnica, ArrayIndex[0], Anio);

                    foreach (var obj in new T_GENM_GIRO_LN().prd_sel_girhab_per_int(Id_Coordinacion_Tecnica, ArrayIndex[0], Anio))
                    {
                        l_T_Genm_Giro.Add(obj);
                    }

                }


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Giro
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult DetalleCertificado(string Index)
        {
            try
            {
                string[] ArrayIndex = Index.Split('^');
                string NumeroCertificacion = CShrapEncryption.DecryptString(ArrayIndex[3], VariablesWeb.AuthKey);
                
                return Json(new
                {
                    rpta = true,
                    NumeroCertificacion = NumeroCertificacion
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

        [HttpPost]
        [AjaxOnly]
        public JsonResult OtroInspectorAirOpe(int Id_Inspector)
        {
            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


                List<T_GENM_INSPECTOR> l_T_Genm_Inspector = new List<T_GENM_INSPECTOR>();

                l_T_Genm_Inspector = new T_GENM_INSPECTOR_LN().prd_get_ct_inspector(Id_Coordinacion_Tecnica).Where(p => p.ID_INSPECTOR != Id_Inspector).ToList();



                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Inspector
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

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveRBS(T_GENM_VIGILANCIA_RBS o_RBS)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                string[] ArrayIndexPersonaJuridica = o_RBS.XID_PERSONA_JURIDICA.Split('^');
                o_RBS.XID_PERSONA_JURIDICA = ArrayIndexPersonaJuridica[0];

                string[] ArrayIndexGiro = o_RBS.XID_GIRO.Split('^');
                o_RBS.XID_GIRO = ArrayIndexGiro[1];
                o_RBS.XID_HABILITACION = ArrayIndexGiro[2];

                


                o_RBS.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                o_RBS.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                o_RBS.ID_GIRO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_GIRO, VariablesWeb.AuthKey));
                o_RBS.ID_HABILITACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_HABILITACION, VariablesWeb.AuthKey));

                o_RBS.FEC_REG = Variables.FechaHoy;
                o_RBS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_RBS.FEC_ACT = Variables.FechaHoy;
                o_RBS.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_RBS.FLG_ESTADO = true;

                if (string.IsNullOrEmpty(o_RBS.XID_VIGILANCIA_RBS))
                {

                    result = new T_GENM_VIGILANCIA_RBS_LN().prd_inserta_rbs(o_RBS);
                }
                else
                {
                    o_RBS.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));
                    result = new T_GENM_VIGILANCIA_RBS_LN().prd_update_rbs(o_RBS);
                }


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);
                
            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Libro01(string Index)
        {
            T_GENM_ORP_RBS o_RBS = new T_GENM_ORP_RBS();
            o_RBS = new T_GENM_ORP_RBS_LN().prd_get_datos_orp(Index);
            o_RBS.XID_VIGILANCIA_RBS = Index;

            return View(o_RBS);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveORP(T_GENM_VIGILANCIA_RBS o_RBS, List<T_GEND_ORP_NIVEL_RBS> l_Contenido)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_ORP_NIVEL_RBS o_ORP_NIVEL = new T_GEND_ORP_NIVEL_RBS();
                o_ORP_NIVEL.FEC_REG = Variables.FechaHoy;
                o_ORP_NIVEL.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_ORP_NIVEL.FLG_ESTADO = true;
                o_ORP_NIVEL.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));

                List<T_GEND_ORP_NIVEL_RBS> list_Contenido = new List<T_GEND_ORP_NIVEL_RBS>();
                foreach (T_GEND_ORP_NIVEL_RBS objContenido in l_Contenido)
                {
                    T_GEND_ORP_NIVEL_RBS o_Contenido = new T_GEND_ORP_NIVEL_RBS();

                    if (DataUtil.NullString(objContenido.XID_ORP_NIVEL_RBS).Trim().Equals(string.Empty))
                    {
                        o_Contenido.ID_ORP_NIVEL_RBS = 0;
                    }
                    else
                    {
                        o_Contenido.ID_ORP_NIVEL_RBS = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ORP_NIVEL_RBS, VariablesWeb.AuthKey));
                    }
                    o_Contenido.ID_NIVEL_ORP_RBS = DataUtil.ObjectToIntTryParse(objContenido.ID_NIVEL_ORP_RBS);
                    o_Contenido.ID_ORP_RBS = DataUtil.ObjectToIntTryParse(objContenido.ID_ORP_RBS);
                    o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                    o_Contenido.PUNTAJE_X_PESO = DataUtil.ObjectToStringTryParse(objContenido.PUNTAJE_X_PESO).Replace(".", ",");
                    o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                    list_Contenido.Add(o_Contenido);
                }

                var xEleContenido = new XElement("ROW",
                        from emp in list_Contenido
                        select new XElement("T_GEND_ORP_NIVEL_RBS",
                                        new XElement("ID_ORP_NIVEL_RBS", emp.ID_ORP_NIVEL_RBS),
                                        new XElement("ID_NIVEL_ORP_RBS", emp.ID_NIVEL_ORP_RBS),
                                        new XElement("ID_ORP_RBS", emp.ID_ORP_RBS),
                                        new XElement("PESO", emp.PESO),
                                        new XElement("PUNTAJE_X_PESO", emp.PUNTAJE_X_PESO),
                                        new XElement("OBSERVACION", emp.OBSERVACION)
                                    ));

                List<T_GENM_RESULTADO_ORP_RBS> list_Resultado = new List<T_GENM_RESULTADO_ORP_RBS>();
                T_GENM_RESULTADO_ORP_RBS o_Resultado = new T_GENM_RESULTADO_ORP_RBS();
                o_Resultado.TOTAL_NIVEL_01 = DataUtil.ObjectToIntTryParse(o_RBS.TOTAL_NIVEL_01);
                o_Resultado.TOTAL_NIVEL_02 = DataUtil.ObjectToIntTryParse(o_RBS.TOTAL_NIVEL_02);
                o_Resultado.TOTAL_NIVEL_03 = DataUtil.ObjectToIntTryParse(o_RBS.TOTAL_NIVEL_03);
                o_Resultado.TOTAL_NIVEL_NA = DataUtil.ObjectToIntTryParse(o_RBS.TOTAL_NIVEL_NA);
                o_Resultado.TOTAL_PREGUNTA_NIVEL = DataUtil.ObjectToIntTryParse(o_RBS.TOTAL_PREGUNTA_NIVEL);
                o_Resultado.PUNTAJE_TOTAL = DataUtil.ObjectToStringTryParse(o_RBS.PUNTAJE_TOTAL).Replace(".", ",");
                o_Resultado.NUM_CATEGORIA = DataUtil.ObjectToIntTryParse(o_RBS.NUM_CATEGORIA);
                list_Resultado.Add(o_Resultado);

                var xEleResultado = new XElement("ROW",
                        from emp in list_Resultado
                        select new XElement("T_GENM_RESULTADO_ORP_RBS",
                                        new XElement("TOTAL_NIVEL_01", emp.TOTAL_NIVEL_01),
                                        new XElement("TOTAL_NIVEL_02", emp.TOTAL_NIVEL_02),
                                        new XElement("TOTAL_NIVEL_03", emp.TOTAL_NIVEL_03),
                                        new XElement("TOTAL_NIVEL_NA", emp.TOTAL_NIVEL_NA),
                                        new XElement("TOTAL_PREGUNTA_NIVEL", emp.TOTAL_PREGUNTA_NIVEL),
                                        new XElement("PUNTAJE_TOTAL", emp.PUNTAJE_TOTAL),
                                        new XElement("NUM_CATEGORIA", emp.NUM_CATEGORIA)
                                    ));


                result = new T_GEND_ORP_NIVEL_RBS_LN().prd_insertar_orp(o_ORP_NIVEL, xEleContenido, xEleResultado);


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Libro01_IDE(string Index)
        {
            T_GENM_CRITERIO_IDE_RBS o_Criterio = new T_GENM_CRITERIO_IDE_RBS();
            o_Criterio = new T_GENM_CRITERIO_IDE_RBS_LN().prd_get_datos_ide(Index);
            o_Criterio.XID_VIGILANCIA_RBS = Index;


            return View(o_Criterio);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveIDE(T_GENM_VIGILANCIA_RBS o_RBS, List<T_GEND_IDE_CRITERIO_RBS> l_Contenido)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_IDE_CRITERIO_RBS o_IDE_CRITERIO = new T_GEND_IDE_CRITERIO_RBS();
                o_IDE_CRITERIO.FEC_REG = Variables.FechaHoy;
                o_IDE_CRITERIO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_IDE_CRITERIO.FLG_ESTADO = true;
                o_IDE_CRITERIO.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_RBS.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));


                foreach (T_GEND_IDE_CRITERIO_RBS objContenido in l_Contenido)
                {
                    T_GEND_IDE_CRITERIO_RBS o_Contenido = new T_GEND_IDE_CRITERIO_RBS();

                    if (DataUtil.NullString(objContenido.XID_IDE_CRITERIO_RBS).Trim().Equals(string.Empty))
                    {
                        o_Contenido.ID_IDE_CRITERIO_RBS = 0;
                    }
                    else
                    {
                        o_Contenido.ID_IDE_CRITERIO_RBS = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_IDE_CRITERIO_RBS, VariablesWeb.AuthKey));
                    }
                    o_Contenido.ID_NIVEL_IDE_RBS = DataUtil.ObjectToIntTryParse(objContenido.ID_NIVEL_IDE_RBS);
                    o_Contenido.ID_CRITERIO_IDE_RBS = DataUtil.ObjectToIntTryParse(objContenido.ID_CRITERIO_IDE_RBS);
                    o_Contenido.PUNTAJE = DataUtil.ObjectToIntTryParse(objContenido.PUNTAJE);
                }

                var xEleContenido = new XElement("ROW",
                        from emp in l_Contenido
                        select new XElement("T_GEND_IDE_CRITERIO_RBS",
                                        new XElement("ID_IDE_CRITERIO_RBS", emp.ID_IDE_CRITERIO_RBS),
                                        new XElement("ID_NIVEL_IDE_RBS", emp.ID_NIVEL_IDE_RBS),
                                        new XElement("ID_CRITERIO_IDE_RBS", emp.ID_CRITERIO_IDE_RBS),
                                        new XElement("PUNTAJE", emp.PUNTAJE)
                                    ));

                List<T_GENM_RESULTADO_IDE_RBS> list_Resultado = new List<T_GENM_RESULTADO_IDE_RBS>();
                T_GENM_RESULTADO_IDE_RBS o_Resultado = new T_GENM_RESULTADO_IDE_RBS();
                o_Resultado.PUNTAJE_TOTAL_IDE = DataUtil.ObjectToIntTryParse(o_RBS.PUNTAJE_TOTAL_IDE);
                o_Resultado.CATEGORIA_IDE = DataUtil.ObjectToStringTryParse(o_RBS.CATEGORIA_IDE);
                list_Resultado.Add(o_Resultado);

                var xEleResultado = new XElement("ROW",
                        from emp in list_Resultado
                        select new XElement("T_GENM_RESULTADO_IDE_RBS",
                                        new XElement("PUNTAJE_TOTAL_IDE", emp.PUNTAJE_TOTAL_IDE),
                                        new XElement("CATEGORIA_IDE", emp.CATEGORIA_IDE)
                                    ));

                result = new T_GEND_IDE_CRITERIO_RBS_LN().prd_insertar_ide(o_IDE_CRITERIO, xEleContenido, xEleResultado);


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Libro01_Matriz(string Index)
        {
            T_GENM_MATRIZ_RBS o_Matriz = new T_GENM_MATRIZ_RBS();
            o_Matriz.FEC_REG = Variables.FechaHoy;
            o_Matriz.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_Matriz.FLG_ESTADO = true;
            o_Matriz.XID_VIGILANCIA_RBS = Index;

            

            try
            {
                bool flg_acceso = new T_GENM_MATRIZ_RBS_LN().prd_insertar_resultado_matriz(o_Matriz);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
            }

            o_Matriz = new T_GENM_MATRIZ_RBS_LN().prd_get_datos_matriz(Index);
            o_Matriz.XID_VIGILANCIA_RBS = Index;


            return View(o_Matriz);
        }

        public ActionResult Libro01_DatosEspecificos(string Index)
        {
            T_GENM_CRITERIO_ESPEC_RBS o_Matriz = new T_GENM_CRITERIO_ESPEC_RBS();
            o_Matriz = new T_GENM_CRITERIO_ESPEC_RBS_LN().prd_get_datos_especificos(Index);
            o_Matriz.XID_VIGILANCIA_RBS = Index;


            return View(o_Matriz);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveDatosEspecifico(T_GENM_VIGILANCIA_RBS o_DatoEspecifico, List<T_GEND_POBLA_CRITERIO_RBS> l_Contenido)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GEND_POBLA_CRITERIO_RBS o_POBLA_CRITERIO = new T_GEND_POBLA_CRITERIO_RBS();
                o_POBLA_CRITERIO.FEC_REG = Variables.FechaHoy;
                o_POBLA_CRITERIO.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_POBLA_CRITERIO.FLG_ESTADO = true;
                o_POBLA_CRITERIO.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_DatoEspecifico.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));


                foreach (T_GEND_POBLA_CRITERIO_RBS objContenido in l_Contenido)
                {
                    T_GEND_POBLA_CRITERIO_RBS o_Contenido = new T_GEND_POBLA_CRITERIO_RBS();

                    if (DataUtil.NullString(objContenido.XID_POBLA_CRITERIO_RBS).Trim().Equals(string.Empty))
                    {
                        o_Contenido.ID_POBLA_CRITERIO_RBS = 0;
                    }
                    else
                    {
                        o_Contenido.ID_POBLA_CRITERIO_RBS = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_POBLA_CRITERIO_RBS, VariablesWeb.AuthKey));
                    }
                    o_Contenido.ID_POBLACION_RBS = DataUtil.ObjectToIntTryParse(objContenido.ID_POBLACION_RBS);
                    o_Contenido.ID_CRITERIO_ESPEC_RBS = DataUtil.ObjectToIntTryParse(objContenido.ID_CRITERIO_ESPEC_RBS);

                }

                var xEleContenido = new XElement("ROW",
                        from emp in l_Contenido
                        select new XElement("T_GEND_POBLA_CRITERIO_RBS",
                                        new XElement("ID_POBLA_CRITERIO_RBS", emp.ID_POBLA_CRITERIO_RBS),
                                        new XElement("ID_POBLACION_RBS", emp.ID_POBLACION_RBS),
                                        new XElement("ID_CRITERIO_ESPEC_RBS", emp.ID_CRITERIO_ESPEC_RBS)
                                    ));

                result = new T_GEND_POBLA_CRITERIO_RBS_LN().prd_insertar_dato_especifico(o_POBLA_CRITERIO, xEleContenido);


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Libro01_Programacion(string Index)
        {
            T_MAE_ANIO_SEMANA_RBS o_Anio = new T_MAE_ANIO_SEMANA_RBS();
            o_Anio = new T_MAE_ANIO_SEMANA_RBS_LN().prd_get_programacion_rbs(Index);
            o_Anio.XID_VIGILANCIA_RBS = Index;


            return View(o_Anio);
        }

        public ActionResult ListaVerificacion(string Index)
        {
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();
            o_RBS = new T_GENM_VIGILANCIA_RBS_LN().prd_get_cumplimiento_lv(Index);
            o_RBS.XID_VIGILANCIA_RBS = Index;
            
            o_RBS.FEC_REG = Variables.FechaHoy;
            o_RBS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_RBS.FLG_ESTADO = true;
            o_RBS.CONDICION = o_RBS.l_T_Genm_Result_Impl_Idr_RBS.Last().Condicion;
            o_RBS.CONDICION_PORCENTUAL = o_RBS.l_T_Genm_Result_Est_Req_RBS.Last().Condicion;

            try
            {
                bool flg_lv = new T_GENM_VIGILANCIA_RBS_LN().prd_update_tipo_result_rbs(o_RBS);
            }
            catch (Exception ex)
            {
                _logger.Error(ex.Message, ex);
            }

            

            return View(o_RBS);
        }

        public ActionResult ListaSMS(string Index)
        {
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();
            

            o_RBS.FEC_REG = Variables.FechaHoy;
            o_RBS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_RBS.FLG_ESTADO = true;
            o_RBS.XID_VIGILANCIA_RBS = Index;
            bool flg_lv = new T_GENM_VIGILANCIA_RBS_LN().prd_update_resultado_sms(o_RBS);

            o_RBS = new T_GENM_VIGILANCIA_RBS_LN().prd_get_resultado_sms(Index);
            o_RBS.XID_VIGILANCIA_RBS = Index;

            return View(o_RBS);
        }

        public ActionResult ListaIndicador(string Index)
        {
            T_GEND_INDICADOR_ANIO_RBS o_RBS = new T_GEND_INDICADOR_ANIO_RBS();
            o_RBS.XID_VIGILANCIA_RBS = Index;

            return View(o_RBS);
        }

        public ActionResult Indicador(string Index, int Id_Indicador = 0)
        {

            T_GEND_INDICADOR_ANIO_RBS o_RBS = new T_GEND_INDICADOR_ANIO_RBS();
            o_RBS = new T_GEND_INDICADOR_ANIO_RBS_LN().prd_get_indicador_rbs(Index, Id_Indicador);

            o_RBS.ID_INDICADOR_RBS = Id_Indicador;

            return PartialView("_Indicador", o_RBS);
        }
               

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveIndicador(T_GENM_RESULT_INDICADOR_RBS o_Data, List<T_GENM_RESULT_INDICADOR_RBS> listaResutado, List<T_GEND_INDICADOR_ANIO_RBS> listaIndicadores)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Data.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Data.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));
                o_Data.FEC_REG = Variables.FechaHoy;
                o_Data.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Data.FLG_ESTADO = true;

                List<T_GENM_RESULT_INDICADOR_RBS> list_Resultado = new List<T_GENM_RESULT_INDICADOR_RBS>();
                foreach (T_GENM_RESULT_INDICADOR_RBS objResultado in listaResutado)
                {
                    T_GENM_RESULT_INDICADOR_RBS o_Resultado = new T_GENM_RESULT_INDICADOR_RBS();

                    o_Resultado.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objResultado.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));
                    o_Resultado.ID_INDICADOR_RBS = DataUtil.ObjectToIntTryParse(objResultado.ID_INDICADOR_RBS);
                    o_Resultado.PROMEDIO = DataUtil.ObjectToStringTryParse(objResultado.PROMEDIO) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objResultado.PROMEDIO);
                    o_Resultado.DESVIACION = DataUtil.ObjectToStringTryParse(objResultado.DESVIACION) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objResultado.DESVIACION);
                    o_Resultado.AVE_1SD = DataUtil.ObjectToStringTryParse(objResultado.AVE_1SD) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objResultado.AVE_1SD);
                    o_Resultado.AVE_2SD = DataUtil.ObjectToStringTryParse(objResultado.AVE_2SD) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objResultado.AVE_2SD);
                    o_Resultado.AVE_3SD = DataUtil.ObjectToStringTryParse(objResultado.AVE_3SD) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objResultado.AVE_3SD);
                    o_Resultado.TARGET_LINE = DataUtil.ObjectToStringTryParse(objResultado.TARGET_LINE) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objResultado.TARGET_LINE);
                    o_Resultado.NIVEL = DataUtil.ObjectToStringTryParse(objResultado.NIVEL) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objResultado.NIVEL);
                    list_Resultado.Add(o_Resultado);
                }

                var xEleResultadoIndicador = new XElement("ROW",
                        from emp in list_Resultado
                        select new XElement("T_GENM_RESULT_INDICADOR_RBS",
                                        new XElement("ID_VIGILANCIA_RBS", emp.ID_VIGILANCIA_RBS),
                                        new XElement("ID_INDICADOR_RBS", emp.ID_INDICADOR_RBS),
                                        new XElement("PROMEDIO", emp.PROMEDIO),
                                        new XElement("DESVIACION", emp.DESVIACION),
                                        new XElement("AVE_1SD", emp.AVE_1SD),
                                        new XElement("AVE_2SD", emp.AVE_2SD),
                                        new XElement("AVE_3SD", emp.AVE_3SD),
                                        new XElement("TARGET_LINE", emp.TARGET_LINE),
                                        new XElement("NIVEL", emp.NIVEL)
                                    ));



                List<T_GEND_INDICADOR_ANIO_RBS> list_Indicador = new List<T_GEND_INDICADOR_ANIO_RBS>();
                foreach (T_GEND_INDICADOR_ANIO_RBS objIndicador in listaIndicadores)
                {
                    T_GEND_INDICADOR_ANIO_RBS o_Indicador = new T_GEND_INDICADOR_ANIO_RBS();
                    
                    o_Indicador.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(objIndicador.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));
                    o_Indicador.ID_INDICADOR_RBS = DataUtil.ObjectToIntTryParse(objIndicador.ID_INDICADOR_RBS);
                    o_Indicador.ID_MES = DataUtil.ObjectToIntTryParse(objIndicador.ID_MES);
                    o_Indicador.CANT_REALIZADOS = DataUtil.ObjectToIntTryParse(objIndicador.CANT_REALIZADOS);
                    o_Indicador.CANT_RECHAZADOS = DataUtil.ObjectToIntTryParse(objIndicador.CANT_RECHAZADOS);
                    o_Indicador.INCIDENTE_RATE = DataUtil.ObjectToStringTryParse(objIndicador.INCIDENTE_RATE) == "0.00" ? "0" : DataUtil.ObjectToStringTryParse(objIndicador.INCIDENTE_RATE);
                    list_Indicador.Add(o_Indicador);
                }

                var xEleIndicador = new XElement("ROW",
                        from emp in list_Indicador
                        select new XElement("T_GEND_INDICADOR_ANIO_RBS",
                                        new XElement("ID_VIGILANCIA_RBS", emp.ID_VIGILANCIA_RBS),
                                        new XElement("ID_INDICADOR_RBS", emp.ID_INDICADOR_RBS),
                                        new XElement("ID_MES", emp.ID_MES),
                                        new XElement("CANT_REALIZADOS", emp.CANT_REALIZADOS),
                                        new XElement("CANT_RECHAZADOS", emp.CANT_RECHAZADOS),
                                        new XElement("INCIDENTE_RATE", emp.INCIDENTE_RATE)
                                    ));



                result = new T_GEND_INDICADOR_ANIO_RBS_LN().prd_insertar_indicador_rbs(o_Data, xEleResultadoIndicador, xEleIndicador);


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }
        public ActionResult GraficoIndicador(string Index)
        {
            T_GEND_INDICADOR_ANIO_RBS o_RBS = new T_GEND_INDICADOR_ANIO_RBS();
            o_RBS.l_T_MAE_INDICADOR_RBS = new T_MAE_INDICADOR_RBS_LN().prd_select_indicador_rbs(Index);
            o_RBS.XID_VIGILANCIA_RBS = Index;

            return View(o_RBS);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult Grafico(string Index, int Id_Indicador = 0)
        {

            T_GEND_INDICADOR_ANIO_RBS o_RBS = new T_GEND_INDICADOR_ANIO_RBS();
            o_RBS = new T_GEND_INDICADOR_ANIO_RBS_LN().prd_grafico_indicador_rbs(Index, Id_Indicador);

            var resultP = o_RBS.l_T_GEND_INDICADOR_ANIO_RBS_PRE.Select(x => new
            {
                DESC_MES = x.DESC_MES,
                INCIDENTE_RATE = x.INCIDENTE_RATE,
                PROMEDIO = x.PROMEDIO                
            }).ToArray();

            var resultA = o_RBS.l_T_GEND_INDICADOR_ANIO_RBS.Select(x => new
            {
                DESC_MES = x.DESC_MES,
                INCIDENTE_RATE = x.INCIDENTE_RATE,
                AVE_1SD = x.AVE_1SD,
                AVE_2SD = x.AVE_2SD,
                AVE_3SD = x.AVE_3SD,
                PROMEDIO = x.PROMEDIO,
                TARGET_LINE = x.TARGET_LINE
            }).ToArray();

            var resultadoTotal = new
            {
                ResultP = resultP,
                ResultA = resultA,
                ValorMeta = o_RBS.TARGET_LINE,
                ValorPromedio = o_RBS.PROMEDIO
            };

            return Json(resultadoTotal, JsonRequestBehavior.AllowGet);
        }

        public ActionResult DatosAdicionales(string Index)
        {
            T_GENM_DATOS_ADICIONALES_RBS o_Datos = new T_GENM_DATOS_ADICIONALES_RBS();
            o_Datos = new T_GENM_DATOS_ADICIONALES_RBS_LN().prd_get_datos_adicional_rbs(Index);
            o_Datos.XID_VIGILANCIA_RBS = Index;

            return View(o_Datos);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveDatosAdicionales(T_GENM_DATOS_ADICIONALES_RBS o_Datos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Datos.FEC_REG = Variables.FechaHoy;
                o_Datos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.FLG_ESTADO = true;
                o_Datos.ID_DATOS_ADICIONALES_RBS = DataUtil.NullString(o_Datos.XID_DATOS_ADICIONALES_RBS).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_DATOS_ADICIONALES_RBS, VariablesWeb.AuthKey));
                o_Datos.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));

                o_Datos.ID_TIPO_DOC_GERENTE = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_TIPO_DOC_GERENTE, VariablesWeb.AuthKey));
                o_Datos.ID_TIPO_DOC_SMS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_TIPO_DOC_SMS, VariablesWeb.AuthKey));
                o_Datos.ID_TIPO_DOC_QA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_TIPO_DOC_QA, VariablesWeb.AuthKey));
                o_Datos.ID_TIPO_DOC_SI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_TIPO_DOC_SI, VariablesWeb.AuthKey));
                o_Datos.ID_TIPO_DOC_SM = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_TIPO_DOC_SM, VariablesWeb.AuthKey));


                result = new T_GENM_DATOS_ADICIONALES_RBS_LN().prd_inserta_data_adicional_rbs(o_Datos);
                

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"], Id_Datos = result["Out_Id_Datos"].ToString() }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult GraficoConstatacion(string Index)
        {
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();
            o_RBS.XID_VIGILANCIA_RBS = Index;

            return View(o_RBS);
        }

        [HttpGet]
        [AjaxOnly]
        public ActionResult AjaxGraficoConstatacion(string Index)
        {
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS_LN().prd_grafico_constantacion_rbs(Index);

            var resultEstado = o_RBS.l_T_Mae_Estado_RBS.Select(x => new
            {
                DESCRIPCION = x.DESCRIPCION,
                TOTAL = x.TOTAL,
                COLOR = x.COLOR
            }).ToArray();

            var resultPeligro = o_RBS.l_T_GENM_PELIGRO_RBS.Select(x => new
            {
                CODIGO = x.CODIGO,
                TEXTO = x.TEXTO,
                TOTAL = x.TOTAL,
                COLOR = GetNextSoftColor()
            }).ToArray();

            var resultTipoPeligro = o_RBS.l_T_MAE_TIPO_PELIGRO_RBS.Select(x => new
            {
                DESCRIPCION = x.DESCRIPCION,
                ABREVIATURA = x.ABREVIATURA,
                TOTAL = x.TOTAL,
                COLOR = GetNextSoftColor()
            }).ToArray();



            var resultadoTotal = new
            {
                ResultadoEstado = resultEstado,
                ResultadoPeligro = resultPeligro,
                ResultadoTipoPeligro = resultTipoPeligro
            };

            return JsonData(resultadoTotal);
        }

        private string[] softColors = new string[]
        {
            "#E6E6FA", "#FFE4E1", "#FFDAB9", "#FFF0F5", "#E0FFFF", "#FFE4B5",
            "#FAEBD7", "#F0F8FF", "#FAF0E6", "#FFF5EE", "#FFF8DC", "#FFFFF0",
            "#F0FFF0", "#FFF0F5", "#F0E68C", "#FFFFE0", "#FFFACD", "#FDF5E6",
            "#FFEFD5", "#FFE4C4", "#F0FFFF", "#F0F8FF", "#F5F5F5", "#FAF0E6",
            "#FAEBD7", "#F5DEB3", "#FFE4E1", "#FAF0E6", "#F0FFFF", "#FFF5EE",
            "#F0F8FF", "#F0FFF0", "#FFE4B5", "#FDF5E6", "#FFDAB9", "#FFEFD5",
            "#FFF8DC", "#FFE4C4", "#F5F5DC", "#FFF0F5", "#E6E6FA", "#FFF0F5",
            "#F0FFF0", "#F0FFF0", "#FFE4E1", "#FFF0F5", "#FFDAB9", "#E0FFFF",
            "#F5F5DC", "#FFF0F5"
        };

        private int colorIndex = 0;

        private string GetNextSoftColor()
        {
            var color = softColors[colorIndex];
            colorIndex = (colorIndex + 1) % softColors.Length;
            return color;
        }

        public ActionResult DownloadIdE()
        {
            T_GENM_VIGILANCIA_RBS o_Datos = new T_GENM_VIGILANCIA_RBS();
            
            return PartialView("_DownloadIdE", o_Datos);
        }

        public ActionResult VerReporte(string XID_TRABAJADOR)
        {
            string message = "";
            BEReporte beReporte = new BEReporte();

            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaRBS"];

                beReporte.NOMBRE_REPORTE = "IdE_OMA.pdf";
                
                beReporte.RUTA_REPORTE = @"\\" + server
                + @"\" + carpeta
                + @"\" + beReporte.NOMBRE_REPORTE;

                

                if (System.IO.File.Exists(beReporte.RUTA_REPORTE))
                {
                    beReporte.REPORTE = System.IO.File.ReadAllBytes(beReporte.RUTA_REPORTE);
                }

            }
            catch (Exception ex)
            {
                message = ex.Message;
                beReporte.REPORTE = null;
            }

            if (beReporte.REPORTE == null)
            {
                return HttpNotFound();
            }
            else
            {
                return File(beReporte.REPORTE, "application/pdf");
            }

        }

        public ActionResult VerProgramacion(string Index = "")
        {
            
            T_GENM_VIGILANCIA_RBS o_RBS = new T_GENM_VIGILANCIA_RBS();
            o_RBS.l_T_Mae_Ano = new T_MAE_ANO_LN().prd_cb_Ano();
            o_RBS.l_T_Mae_Mes = new T_MAE_MES_LN().prd_select_mes();



            return PartialView("VerProgramacion", o_RBS);
        }
        public ActionResult GetProgrmaacionBaseOma(int In_Ano = 0, int In_Mes = 0)
        {
            T_GENM_PLAN_VIGI_ANUAL_DS o_Data = new T_GENM_PLAN_VIGI_ANUAL_DS();
            o_Data.ID_ANO = In_Ano;
            o_Data.ID_MES = In_Mes;
            o_Data.ID_TIPO_INSPECCION = (int)EnumTipoInspeccion.IdInspeccionOMA;

            o_Data = new T_GENM_PLAN_VIGI_ANUAL_DS_LN().prd_get_programacion_base(o_Data);
                        
            return PartialView("_ProgramacionBaseOma", o_Data);
        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveProgramacionRBS(T_GENM_VIGILANCIA_RBS o_Datos)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Datos.FEC_REG = Variables.FechaHoy;
                o_Datos.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Datos.FLG_ESTADO = true;
                o_Datos.ID_VIGILANCIA_RBS = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Datos.XID_VIGILANCIA_RBS, VariablesWeb.AuthKey));
                o_Datos.ID_TIPO_INSPECCION = (int)EnumTipoInspeccion.IdInspeccionOMA;

                result = new T_GENM_VIGILANCIA_RBS_LN().prd_insertar_programa_base_oma(o_Datos);


                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());

                    return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Rpta = true, Message = result["message"] }, JsonRequestBehavior.AllowGet);

            }
            catch (Exception ex)
            {
                lista.Add("*", ex.Message);

                return Json(new { Rpta = false, Errors = lista }, JsonRequestBehavior.AllowGet);
            }
        }

    }
}
