using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using Novacode;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.pe.gob.wsCE.wwss;
using PDGAC_Integrado.pe.gob.wsconsultadni.wwss;
using PDGAC_Integrado.Security;
using PDGAC_Integrado.ServiceAgents;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Drawing;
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

using iTextSharp.text;
using Paragraph = Novacode.Paragraph;
using iTextSharp.text.pdf;
using System.Threading.Tasks;
using DocumentFormat.OpenXml.EMMA;
using System.Text.RegularExpressions;
using DocumentFormat.OpenXml.Bibliography;
using static Entidades.BEListaAsientos;

namespace PDGAC_Integrado.Controllers
{
    public class InspeccionListaDSAController : baseController
    {
        //
        // GET: /InspeccionListaDSA/

        public T_GENM_INSPECCION_LISTA_DSA o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

        public int Id_TipoUnidadConsumoCombustible = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadConsumoCombustible;
        public int Id_TipoUnidadPeso = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadPeso;
        public int Id_TipoUnidadFrecuencia = (int)UtilFactoria.EnumMaestras.Id_TipoUnidadFrecuencia;

        string logo = "https://siidgac.mtc.gob.pe/upload/foto_percard?img=logo_MTC.png";
        string Link = "https://siidgac.mtc.gob.pe";

        bool flg_envio_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));


        [UserSystemAttribute]
        public ActionResult Index(string Index = "")
        {
            //12830, 12834, 12835, 12836, 12831, 12838, 12837, 12839, 12840, 12841, 12850, 12854
            //12859,12860,12861,12862,12863,12864
            //BASE OMA 12865
            //12868
            //12875
            //Index = CShrapEncryption.EncryptString("12829", VariablesWeb.AuthKey);
            //T_GENM_INSPECCION_LISTA_DSA o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();


            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;


            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lista_verifica(o_INSPECCION_LISTA_DSA);


            //Fecha Cierre
            //T_MAE_ANO o_Cierre = new T_MAE_ANO();
            //o_Cierre = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_cierre_pv(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_MES);

            //if (o_Cierre.FLG_CIERRE)
            //{
            //    if (o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            //    {
            //        if (o_Cierre.o_T_MAE_CIERRE_PV == null)
            //        {
            //            ViewBag.MensajeFechaCierre = "No se ha configurado una fecha de cierre para este período. Comuníquese con CTSIG.";
            //            return View("_MensajeCierre");
            //        }
            //        else if (o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date < DateTime.Now.Date)
            //        {
            //            ViewBag.MensajeFechaCierre = "La fecha de cierre (" + o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date.ToString("dd/MM/yyyy") + ") ya ha pasado. No puede registrar la inspección.";
            //            return View("_MensajeCierre");
            //        }
            //    }
            //}




            if (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_INSPECCION == (int)EnumTipoInspeccion.IdInspeccionOMA)
            {                
                return RedirectToAction("IndexRBS", new { Index = Index });
            }

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadConsumoCombustible).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadPeso).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadFrecuencia).ToList();

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            }


            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_datos_discrepancia(Index);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_datos_oficio(Index);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se realizó la Inspección de " + o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_TIPO_INSPECCION + " de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada deberá presentar a la DSA el levantamiento de la(s) discrepancia(s) encontradas dentro de los plazos arriba indicado(s). ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Asimismo, deberá informar sobre las acciones preventivas que ha tomado.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return View("Index", o_INSPECCION_LISTA_DSA);
                case ((int)EnumCoordinacionTecnica.Operaciones): return View("Index", o_INSPECCION_LISTA_DSA);
                case ((int)EnumCoordinacionTecnica.NavegacionAerea): return View("IndexNav", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }


        }

        [UserSystemAttribute]
        public ActionResult IndexNav(string Index = "")
        {
            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;



            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lv_nav(o_INSPECCION_LISTA_DSA);

            //Fecha Cierre
            //T_MAE_ANO o_Cierre = new T_MAE_ANO();
            //o_Cierre = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_cierre_pv(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_MES);

            //if (o_Cierre.FLG_CIERRE)
            //{
            //    if (o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            //    {
            //        if (o_Cierre.o_T_MAE_CIERRE_PV == null)
            //        {
            //            ViewBag.MensajeFechaCierre = "No se ha configurado una fecha de cierre para este período. Comuníquese con CTSIG.";
            //            return View("_MensajeCierre");
            //        }
            //        else if (o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date < DateTime.Now.Date)
            //        {
            //            ViewBag.MensajeFechaCierre = "La fecha de cierre (" + o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date.ToString("dd/MM/yyyy") + ") ya ha pasado. No puede registrar la inspección.";
            //            return View("_MensajeCierre");
            //        }
            //    }
            //}

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
            }

            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_datos_discrepancia(Index);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_datos_oficio(Index);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Tengo a bien dirigirme a usted, para comunicar que el ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se ha efectuado una Inspección a los Servicios de Navegación Aérea detectándose discrepancias que pueden afectar la seguridad o la eficiencia de los servicios, tales discrepancias se detallan en el Anexo Nro. 1 del presente.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Al respecto, su representada, dentro de 10 días útiles después de la recepción del presente documento, deberá presentar un Plan de acción según formato adjunto para todas las discrepancias encontradas, ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "así como un análisis de riesgo por cada discrepancia crítica. Los plazos de cumplimiento de las discrepancias críticas deben estar acordes a la matriz de tolerabilidad del riesgo de acuerdo a lo definido en su Manual SMS 2016, ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "para garantizar la seguridad y continuidad de los servicios.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.PARRAFO_1 = "De considerar su representada, que alguna de estas discrepancias se encuentra resuelta al momento de su respuesta, agradeceremos remitir los documentos sustentatorios correspondientes.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.NavegacionAerea): return View("IndexNav", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        public ActionResult IndexAerodromo(string Index = "")
        {
            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;



            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lv_aga(o_INSPECCION_LISTA_DSA);

            //Fecha Cierre
            //T_MAE_ANO o_Cierre = new T_MAE_ANO();
            //o_Cierre = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_cierre_pv(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_MES);

            //if (o_Cierre.FLG_CIERRE)
            //{
            //    if (o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            //    {
            //        if (o_Cierre.o_T_MAE_CIERRE_PV == null)
            //        {
            //            ViewBag.MensajeFechaCierre = "No se ha configurado una fecha de cierre para este período. Comuníquese con CTSIG.";
            //            return View("_MensajeCierre");
            //        }
            //        else if (o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date < DateTime.Now.Date)
            //        {
            //            ViewBag.MensajeFechaCierre = "La fecha de cierre (" + o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date.ToString("dd/MM/yyyy") + ") ya ha pasado. No puede registrar la inspección.";
            //            return View("_MensajeCierre");
            //        }
            //    }
            //}

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
            }

            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_datos_discrepancia(Index);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_datos_oficio(Index);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se realizó una Inspección de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada en un plazo no mayor a 10 días después de recibido el presente documento, deberá presentar a la DSA el levantamiento de la discrepancia, asimismo ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "deberá informar sobre las acciones preventivas que su representada ha tomado en relación a las discrepancias encontrada.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.Aerodromos): return View("IndexAerodromo", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        public ActionResult IndexAvsec(string Index = "")
        {
            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;



            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lista_verifica(o_INSPECCION_LISTA_DSA);

            //Fecha Cierre
            //T_MAE_ANO o_Cierre = new T_MAE_ANO();
            //o_Cierre = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_cierre_pv(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_MES);

            //if (o_Cierre.FLG_CIERRE)
            //{
            //    if (o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            //    {
            //        if (o_Cierre.o_T_MAE_CIERRE_PV == null)
            //        {
            //            ViewBag.MensajeFechaCierre = "No se ha configurado una fecha de cierre para este período. Comuníquese con CTSIG.";
            //            return View("_MensajeCierre");
            //        }
            //        else if (o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date < DateTime.Now.Date)
            //        {
            //            ViewBag.MensajeFechaCierre = "La fecha de cierre (" + o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date.ToString("dd/MM/yyyy") + ") ya ha pasado. No puede registrar la inspección.";
            //            return View("_MensajeCierre");
            //        }
            //    }
            //}

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ubigeo).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;


            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
            }

            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_datos_discrepancia(Index);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_datos_oficio(Index);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Es grato dirigirme a usted, a fin de informarle que el";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se ha efectuado una Inspección / Auditoría en la " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.DES_CIUDAD + " encontrándose las siguientes discrepancias:";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto, es preciso indicar que para dar respuesta al presente oficio, su representada deberá remitir a esta DGAC, un plan de acciones correctivas dentro de ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "los diez (10) días útiles siguientes, contados a partir del día siguiente de la recepción del presente documento, utilizando el Formato del Plan de Acciones Correctivas ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "utilizando el Formato del Plan de Acciones Correctivas ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "(PAC), que podrá descargar a través de la página Web de la DGAC (https://portal.mtc.gob.pe/transportes/aeronautica_civil/seguridad_aeronautica/seguridad_aviacion.html), ingresando en la sección ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Información Complementaria / Seguridad Aeronáutica / Seguridad de la Aviación y Mercancías Peligrosas, y dentro de esta sección ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "buscar el formato del Plan de Acciones Correctivas.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.AVSEC): return View("IndexAvsec", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInspPersonal(string Index)
        {
            List<T_GEND_TRIPULANTE_INSPECCION> l_TRIPULANTE = new List<T_GEND_TRIPULANTE_INSPECCION>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_TRIPULANTE = new T_GEND_TRIPULANTE_INSPECCION_LN().prd_lista_inspeccion_personal(Index);
            }

            return Json(new { l_TRIPULANTE = l_TRIPULANTE });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInspResponsable(string Index)
        {
            List<T_GEND_RESPONSABLE_INSPECCION> l_RESPONSABLE = new List<T_GEND_RESPONSABLE_INSPECCION>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_RESPONSABLE = new T_GEND_RESPONSABLE_INSPECCION_LN().prd_lista_inspeccion_responsa(Index);
            }


            return Json(new { l_RESPONSABLE = l_RESPONSABLE });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarPersonal(string Index)
        {
            List<T_GEND_PERSONAL_INSPECCION> l_PERSONAL = new List<T_GEND_PERSONAL_INSPECCION>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_PERSONAL = new T_GEND_PERSONAL_INSPECCION_LN().prd_lista_personal_insp(Index);
            }

            return Json(new { l_PERSONAL = l_PERSONAL });
        }

        [UserSystem]
        [AjaxOnly]
        public JsonResult ComboProvincia(string XDEPARTAMENTO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_PROVINCIA> Provincias = new List<T_GENM_PROVINCIA>();

            try
            {
                Provincias = new T_GENM_PROVINCIA_LN().prd_select_provicnia(XDEPARTAMENTO);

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
                T_GENM_PROVINCIA = Provincias
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [AjaxOnly]
        public JsonResult ComboDistrito(string XPROVINCIA = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_DISTRITO> Distritos = new List<T_GENM_DISTRITO>();

            try
            {
                Distritos = new T_GENM_DISTRITO_LN().prd_select_distrito(XPROVINCIA);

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
                T_GENM_DISTRITO = Distritos
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [AjaxOnly]
        public JsonResult CargarCiudad(string XPAIS)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_CIUDAD> l_GENM_CIUDAD = new List<T_GENM_CIUDAD>();

            try
            {
                l_GENM_CIUDAD = new T_GENM_CIUDAD_LN().prd_select_cb_ciudad(XPAIS);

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
                T_GENM_CIUDAD = l_GENM_CIUDAD
            }, JsonRequestBehavior.AllowGet);
        }

        //GET DATOS DE LA EMPRESA
        [UserSystemAttribute]
        [HttpGet]
        public JsonResult GetDatosMatricula(string MATRICULA)
        {
            T_GENM_AERONAVE_PA o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA();
            o_TGENM_AERONAVE_PA.MATRICULA = MATRICULA;

            string message = "";
            bool valid = true;

            try
            {
                o_TGENM_AERONAVE_PA = new T_GENM_AERONAVE_PA_LN().prd_get_datos_aeronave(MATRICULA);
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

        //GET DATOS DEL REPRESENTANTE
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

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveListaVerificacion(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, T_GENM_INSPECCION_AERONAVE o_T_GENM_INSPECCION_AERONAVE, List<T_GEND_TRIPULANTE_INSPECCION> list_Personal_Aeronautico, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_MODELO_AERO_INSPECCION> list_Modelo, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, bool flg_correo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Aeronave Inspeccion
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_LISTA_DSA = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.MATRICULA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_SERIE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA = o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_MODELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);

                //Personal Aeronautico
                List<T_GEND_TRIPULANTE_INSPECCION> l_Personal_Aeronautico = new List<T_GEND_TRIPULANTE_INSPECCION>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GEND_TRIPULANTE_INSPECCION objTripulante in list_Personal_Aeronautico)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();

                        if (DataUtil.NullString(objTripulante.XID_TRIPULANTE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TRIPULANTE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_INSPECCION_LISTA_DSA = objTripulante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_TRIP);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_TRIP);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_TRIP);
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
                            select new XElement("T_GEND_TRIPULANTE_INSPECCION",
                                           new XElement("ID_TRIPULANTE_INSPECCION", emp.ID_TRIPULANTE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_TRIP", emp.NOMBRES_TRIP),
                                           new XElement("APELLIDO_PATERNO_TRIP", emp.APELLIDO_PATERNO_TRIP),
                                           new XElement("APELLIDO_MATERNO_TRIP", emp.APELLIDO_MATERNO_TRIP),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));


                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        o_Contenido.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RAP_LISTA_DSA);
                        o_Contenido.OBS_LOGRO = DataUtil.ObjectToStringTryParse(objContenido.OBS_LOGRO);
                        o_Contenido.P_PRESENTE = DataUtil.ObjectToStringTryParse(objContenido.P_PRESENTE).Replace(".", ",");
                        o_Contenido.P_ADECUADO = DataUtil.ObjectToStringTryParse(objContenido.P_ADECUADO).Replace(".", ",");
                        o_Contenido.P_OPERATIVO = DataUtil.ObjectToStringTryParse(objContenido.P_OPERATIVO).Replace(".", ",");
                        o_Contenido.P_EFICAZ = DataUtil.ObjectToStringTryParse(objContenido.P_EFICAZ).Replace(".", ",");
                        o_Contenido.P_NINGUNO = DataUtil.ObjectToStringTryParse(objContenido.P_NINGUNO).Replace(".", ",");
                        o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                        o_Contenido.PUNTOS = DataUtil.ObjectToStringTryParse(objContenido.PUNTOS).Replace(".", ",");
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION),
                                           new XElement("ID_RAP_LISTA_DSA", emp.ID_RAP_LISTA_DSA),
                                           new XElement("OBS_LOGRO", emp.OBS_LOGRO),
                                           new XElement("P_PRESENTE", emp.P_PRESENTE),
                                           new XElement("P_ADECUADO", emp.P_ADECUADO),
                                           new XElement("P_OPERATIVO", emp.P_OPERATIVO),
                                           new XElement("P_EFICAZ", emp.P_EFICAZ),
                                           new XElement("P_NINGUNO", emp.P_NINGUNO),
                                           new XElement("PESO", emp.PESO),
                                           new XElement("PUNTOS", emp.PUNTOS),
                                           new XElement("ID_TIPO_CUMPLIMIENTO", emp.ID_TIPO_CUMPLIMIENTO)
                                       ));

                //Modelos Aeronaves
                List<T_GEND_MODELO_AERO_INSPECCION> l_ModeloAeronave = new List<T_GEND_MODELO_AERO_INSPECCION>();
                if (list_Modelo != null)
                {
                    foreach (T_GEND_MODELO_AERO_INSPECCION objModelo in list_Modelo)
                    {
                        T_GEND_MODELO_AERO_INSPECCION o_Modelo = new T_GEND_MODELO_AERO_INSPECCION();
                        o_Modelo.ID_INSPECCION_LISTA_DSA = objModelo.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objModelo.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Modelo.ID_MODELO_TIPO_AERONAVE = DataUtil.ObjectToIntTryParse(objModelo.ID_MODELO_TIPO_AERONAVE);
                        l_ModeloAeronave.Add(o_Modelo);
                    }
                }

                var xEleModeloAeronave = new XElement("ROW",
                            from emp in l_ModeloAeronave
                            select new XElement("T_GEND_MODELO_AERO_INSPECCION",
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_MODELO_TIPO_AERONAVE", emp.ID_MODELO_TIPO_AERONAVE)
                                       ));

                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));

                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_insertar_list_verifica(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_actualiza_list_verifica(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    result["Id_Inspeccion_Aeronave"] = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                }

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    //}
                    /*else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion_Aeronave = CShrapEncryption.EncryptString(result["Id_Inspeccion_Aeronave"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarDiscrepancias(string Index)
        {
            List<T_GENM_DISCREPANCIA> l_Discrepancias = new List<T_GENM_DISCREPANCIA>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_Discrepancias = new T_GENM_INSPECCION_LN().prd_det_discrepancia_lista_dsa(Index);
            }

            return Json(new { l_Discrepancias = l_Discrepancias });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ListarInspReiteAvsec(string In_Inspeccion, string In_Tipo_Inspeccion)
        {
            List<T_GENM_DISCREPANCIA> l_Discrepancias = new List<T_GENM_DISCREPANCIA>();

            if (!In_Inspeccion.Trim().Equals(string.Empty))
            {
                l_Discrepancias = new T_GENM_INSPECCION_LN().prd_get_insp_reitera_avsec(In_Inspeccion, In_Tipo_Inspeccion);
            }

            return Json(new { l_Discrepancias = l_Discrepancias });
        }

        [UserSystemAttribute]
        [HttpPost]
        public ActionResult SaveDiscrepancia(T_GENM_DISCREPANCIA Discrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                Discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Discrepancia.FEC_REG = Variables.FechaHoy;
                Discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Discrepancia.FEC_ACT = Variables.FechaHoy;
                Discrepancia.FLG_ESTADO = true;

                if (DataUtil.ObjectToStringTryParse(Discrepancia.XDISCREPANCIA).Trim().Equals(string.Empty))
                {
                    resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_inserta_discrepancia_lista(Discrepancia);
                }
                else
                {
                    resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_update_discrepancia_lista(Discrepancia);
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
        [HttpPost]
        public ActionResult SaveEstadoDiscrepancia(T_GENM_DISCREPANCIA objDiscrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (!DataUtil.NullString(objDiscrepancia.XDISCREPANCIA).Trim().Equals(string.Empty))
                {
                    objDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDiscrepancia.FEC_ACT = Variables.FechaHoy;

                    resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_actual_estado_discrepancia(objDiscrepancia);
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
        [HttpPost]
        [AjaxOnly]
        public JsonResult EditarDiscrepancia(string Index)
        {
            T_GENM_DISCREPANCIA l_Discrepancia = new T_GENM_DISCREPANCIA_LN().prd_editar_discrep_lista_dsa(Index);

            return Json(new { rpta = true, l_Discrepancia = l_Discrepancia }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarVerOficios(string objInspeccionBase, string objInspeccion, int objCT, int page = 0, int pageSize = 10)
        {
            //int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<T_GENM_OFICIO_INSPECCION> l_T_GENM_VER_OFICIOS = new List<T_GENM_OFICIO_INSPECCION>();

            if (!objInspeccion.Trim().Equals(string.Empty))
            {
                //if (DataUtil.NullString(objInspeccionBase).Trim().Equals(string.Empty))
                if (objInspeccionBase == "0")
                {
                    if (objCT == (int)EnumCoordinacionTecnica.AVSEC)
                    {
                        l_T_GENM_VER_OFICIOS = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_ver_oficios_avsec(objInspeccion, page, pageSize);
                    }
                    else
                    {
                        l_T_GENM_VER_OFICIOS = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_pag_ver_oficios(objInspeccion, page, pageSize);
                    }

                }
                else
                {
                    objInspeccionBase = CShrapEncryption.EncryptString(objInspeccionBase.Trim(), VariablesWeb.AuthKey);
                    l_T_GENM_VER_OFICIOS = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_pag_ver_ofi_base(objInspeccionBase, page, pageSize);
                }
            }



            pageSize = l_T_GENM_VER_OFICIOS.Count == 0 ? 0 : l_T_GENM_VER_OFICIOS[0].TotalVirtual;
            return Json(new { l_T_GENM_VER_OFICIOS = l_T_GENM_VER_OFICIOS, pageSize = pageSize });
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveOficio(T_GENM_OFICIO_INSPECCION Oficios, List<T_GEND_REFERENCIA_OFICIO> ListOficios, List<T_GEND_OFICIO_DISCREPANCIA> ListDiscrepancia)
        {
            Oficios.FEC_ACT = DateTime.Now;
            Oficios.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();

            string Id_Oficio_Inspeccion = "";
            //string Oficio_Inspeccion = "";
            //string Num_Oficio_Insp = "";

            /*Generar Oficio*/
            string Id_Tipo_Reporte = "";
            //bool flag = true;
            string error_mensaje = "";
            string message = "";
            /**/

            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Oficios.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                Oficios.FEC_REG = Variables.FechaHoy;
                Oficios.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Oficios.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Oficios.FEC_ACT = Variables.FechaHoy;
                Oficios.FLG_ESTADO = true;
                Oficios.SEGUIMIENTO = 1;

                //Oficio Reiterativo
                List<T_GEND_REFERENCIA_OFICIO> l_Referencia_Oficio = new List<T_GEND_REFERENCIA_OFICIO>();
                if (ListOficios != null)
                {
                    foreach (T_GEND_REFERENCIA_OFICIO obj_referencia_oficio in ListOficios)
                    {
                        T_GEND_REFERENCIA_OFICIO o_referencia_oficio = new T_GEND_REFERENCIA_OFICIO();
                        o_referencia_oficio.ID_OFICIO_REFERENCIA = Convert.ToInt32(obj_referencia_oficio.ID_OFICIO_REFERENCIA);
                        o_referencia_oficio.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(obj_referencia_oficio.XID_INSPECCION, VariablesWeb.AuthKey));
                        l_Referencia_Oficio.Add(o_referencia_oficio);
                    }
                }

                var xReferenciaOficio = new XElement("ROW",
                            from emp in l_Referencia_Oficio
                            select new XElement("T_GEND_REFERENCIA_OFICIO",
                                           new XElement("ID_OFICIO_REFERENCIA", emp.ID_OFICIO_REFERENCIA),
                                           new XElement("ID_INSPECCION", emp.ID_INSPECCION)
                                       ));


                //Oficio Discrepancia
                List<T_GEND_OFICIO_DISCREPANCIA> l_Oficio_Discrepancia = new List<T_GEND_OFICIO_DISCREPANCIA>();

                if (ListDiscrepancia != null)
                {
                    foreach (T_GEND_OFICIO_DISCREPANCIA objDiscrepancia in ListDiscrepancia)
                    {
                        T_GEND_OFICIO_DISCREPANCIA o_Discrepancia = new T_GEND_OFICIO_DISCREPANCIA();

                        o_Discrepancia.ID_DISCREPANCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_DISCREPANCIA, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_INSPECCION, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                        l_Oficio_Discrepancia.Add(o_Discrepancia);
                    }

                }

                var xOficioDiscrepancia = new XElement("ROW",
                            from emp in l_Oficio_Discrepancia
                            select new XElement("T_GEND_OFICIO_DISCREPANCIA",
                                           new XElement("ID_DISCREPANCIA", emp.ID_DISCREPANCIA),
                                           new XElement("ID_INSPECCION", emp.ID_INSPECCION),
                                           new XElement("ID_ACTIVIDAD_DS", emp.ID_ACTIVIDAD_DS),
                                           new XElement("ID_TIPO_ACTIVIDAD_DS", emp.ID_TIPO_ACTIVIDAD_DS),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA)
                                       ));


                if (DataUtil.NullString(Oficios.XID_OFICIO_INSPECCION).Trim().Equals(string.Empty))
                {
                    //Inserta Oficio
                    if (Oficios.FLG_BASE_OFICIO)
                    {

                        result = new T_GENM_OFICIO_INSPECCION_LN().prd_inserta_oficio_base_lista(Oficios, xReferenciaOficio);

                    }
                    else
                    {

                        result = new T_GENM_OFICIO_INSPECCION_LN().prd_inserta_oficio_lista(Oficios, xReferenciaOficio, xOficioDiscrepancia);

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
                    else
                    {
                        //Id_Oficio_Inspeccion = Convert.ToString(result["Id_Oficio_Inspeccion"]);
                        Id_Oficio_Inspeccion = CShrapEncryption.EncryptString(result["Id_Oficio_Inspeccion"].ToString().Trim(), VariablesWeb.AuthKey);
                        //Num_Oficio_Insp = Oficios.NUMERO_OFICIO.ToString();
                    }


                }
                else
                {
                    //Actualiza Oficio

                    //Id_Oficio_Inspeccion = CShrapEncryption.DecryptString(Oficios.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    if (Oficios.FLG_BASE_OFICIO)
                    {
                        result = new T_GENM_OFICIO_INSPECCION_LN().prd_update_oficio_base_lista(Oficios, xReferenciaOficio);
                    }
                    else
                    {
                        result = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_oficio_lista(Oficios, xReferenciaOficio, xOficioDiscrepancia);
                    }


                    Id_Oficio_Inspeccion = Oficios.XID_OFICIO_INSPECCION;
                    //Num_Oficio_Insp = Oficios.NUMERO_OFICIO.ToString();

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

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {

                    Id_Tipo_Reporte = "1,2";

                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                    {
                        foreach (string objTipoReporte in Id_Tipo_Reporte.Split(','))
                        {
                            if (Oficios.FLG_BASE_OFICIO)
                            {

                                if (SaveWordOficioBase(Id_Oficio_Inspeccion, Convert.ToInt32(objTipoReporte), Oficios.FLG_BASE_OFICIO, Oficios.ID_TIPO_INSP, out message))
                                {
                                    error_mensaje = "Exito al generar el Ofico";
                                }
                                else
                                {
                                    error_mensaje = "Se genero el Oficio sin el Word " + message;
                                    lista.Add("*", error_mensaje);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);

                                }

                            }
                            else
                            {
                                if (SaveWordOficio(Id_Oficio_Inspeccion, Convert.ToInt32(objTipoReporte), Oficios.FLG_BASE_OFICIO, out message))
                                {
                                    error_mensaje = "Exito al generar el Ofico";
                                }
                                else
                                {
                                    error_mensaje = "Se genero el Oficio sin el Word " + message;
                                    lista.Add("*", error_mensaje);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);

                                }
                            }

                        }
                    }
                    else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        foreach (string objTipoReporte in Id_Tipo_Reporte.Split(','))
                        {
                            if (SaveOficioNavAerea(Id_Oficio_Inspeccion, Convert.ToInt32(objTipoReporte), Oficios.FLG_BASE_OFICIO, out message))
                            {
                                error_mensaje = "Exito al generar el Ofico";
                            }
                            else
                            {
                                error_mensaje = "Se genero el Oficio sin el Word " + message;
                                lista.Add("*", error_mensaje);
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
                        foreach (string objTipoReporte in Id_Tipo_Reporte.Split(','))
                        {
                            if (SaveWordOficio(Id_Oficio_Inspeccion, Convert.ToInt32(objTipoReporte), Oficios.FLG_BASE_OFICIO, out message))
                            {
                                error_mensaje = "Exito al generar el Ofico";
                            }
                            else
                            {
                                error_mensaje = "Se genero el Oficio sin el Word " + message;
                                lista.Add("*", error_mensaje);
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);

                            }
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


            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState)/*,
                Oficio_Inspeccion = Oficio_Inspeccion,
                Num_Oficio_Insp = Num_Oficio_Insp*/
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveOficioAvsec(T_GENM_OFICIO_INSPECCION Oficios, List<T_GEND_REFERENCIA_OFICIO> ListOficios, List<T_GEND_OFICIO_DISCREPANCIA> ListDiscrepancia, List<string> Inspecciones)
        {
            Oficios.FEC_ACT = DateTime.Now;
            Oficios.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();

            string Id_Oficio_Inspeccion = "";
            //string Oficio_Inspeccion = "";
            //string Num_Oficio_Insp = "";
            string Var_Dato_Inspeccion = String.Join(",", Inspecciones.ToArray());
            /*Generar Oficio*/
            string Id_Tipo_Reporte = "";
            //bool flag = true;
            string error_mensaje = "";
            string message = "";
            /**/

            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Oficios.ID_INSPECTOR = Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
                Oficios.FEC_REG = Variables.FechaHoy;
                Oficios.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Oficios.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Oficios.FEC_ACT = Variables.FechaHoy;
                Oficios.FLG_ESTADO = true;
                Oficios.SEGUIMIENTO = 1;

                //Oficio Reiterativo
                List<T_GEND_REFERENCIA_OFICIO> l_Referencia_Oficio = new List<T_GEND_REFERENCIA_OFICIO>();
                if (ListOficios != null)
                {
                    foreach (string objInspeccion in Var_Dato_Inspeccion.Split(','))
                    {
                        foreach (T_GEND_REFERENCIA_OFICIO obj_referencia_oficio in ListOficios)
                        {
                            T_GEND_REFERENCIA_OFICIO o_referencia_oficio = new T_GEND_REFERENCIA_OFICIO();
                            o_referencia_oficio.ID_OFICIO_REFERENCIA = Convert.ToInt32(obj_referencia_oficio.ID_OFICIO_REFERENCIA);
                            o_referencia_oficio.ID_INSPECCION = Convert.ToInt32(objInspeccion);
                            l_Referencia_Oficio.Add(o_referencia_oficio);
                        }
                    }

                }

                var xReferenciaOficio = new XElement("ROW",
                            from emp in l_Referencia_Oficio
                            select new XElement("T_GEND_REFERENCIA_OFICIO",
                                           new XElement("ID_OFICIO_REFERENCIA", emp.ID_OFICIO_REFERENCIA),
                                           new XElement("ID_INSPECCION", emp.ID_INSPECCION)
                                       ));


                //Oficio Discrepancia
                List<T_GEND_OFICIO_DISCREPANCIA> l_Oficio_Discrepancia = new List<T_GEND_OFICIO_DISCREPANCIA>();

                if (ListDiscrepancia != null)
                {
                    foreach (T_GEND_OFICIO_DISCREPANCIA objDiscrepancia in ListDiscrepancia)
                    {
                        T_GEND_OFICIO_DISCREPANCIA o_Discrepancia = new T_GEND_OFICIO_DISCREPANCIA();

                        o_Discrepancia.ID_DISCREPANCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_DISCREPANCIA, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_INSPECCION, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_PERSONA_JURIDICA, VariablesWeb.AuthKey));
                        o_Discrepancia.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(objDiscrepancia.XID_TIPO_ACTIVIDAD_DS, VariablesWeb.AuthKey));
                        l_Oficio_Discrepancia.Add(o_Discrepancia);
                    }

                }

                var xOficioDiscrepancia = new XElement("ROW",
                            from emp in l_Oficio_Discrepancia
                            select new XElement("T_GEND_OFICIO_DISCREPANCIA",
                                           new XElement("ID_DISCREPANCIA", emp.ID_DISCREPANCIA),
                                           new XElement("ID_INSPECCION", emp.ID_INSPECCION),
                                           new XElement("ID_ACTIVIDAD_DS", emp.ID_ACTIVIDAD_DS),
                                           new XElement("ID_TIPO_ACTIVIDAD_DS", emp.ID_TIPO_ACTIVIDAD_DS),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA)
                                       ));


                if (DataUtil.NullString(Oficios.XID_OFICIO_INSPECCION).Trim().Equals(string.Empty))
                {
                    //Inserta Oficio
                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_inserta_ofi_avsec_lista(Oficios, xReferenciaOficio, xOficioDiscrepancia, Var_Dato_Inspeccion);

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        //Id_Oficio_Inspeccion = Convert.ToString(result["Id_Oficio_Inspeccion"]);
                        Id_Oficio_Inspeccion = CShrapEncryption.EncryptString(result["Id_Oficio_Inspeccion"].ToString().Trim(), VariablesWeb.AuthKey);
                        //Num_Oficio_Insp = Oficios.NUMERO_OFICIO.ToString();
                    }


                }
                else
                {
                    //Actualiza Oficio

                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_ofi_avsec_lista(Oficios, xReferenciaOficio, xOficioDiscrepancia, Var_Dato_Inspeccion);

                    Id_Oficio_Inspeccion = Oficios.XID_OFICIO_INSPECCION;
                    //Num_Oficio_Insp = Oficios.NUMERO_OFICIO.ToString();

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

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    Id_Tipo_Reporte = "1,2";

                    foreach (string objTipoReporte in Id_Tipo_Reporte.Split(','))
                    {
                        if (SaveWordOficioAvsec(Id_Oficio_Inspeccion, Convert.ToInt32(objTipoReporte), Oficios.FLG_BASE_OFICIO, out message))
                        {
                            error_mensaje = "Exito al generar el Ofico";
                        }
                        else
                        {
                            error_mensaje = "Se genero el Oficio sin el Word " + message;
                            lista.Add("*", error_mensaje);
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


            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState)/*,
                Oficio_Inspeccion = Oficio_Inspeccion,
                Num_Oficio_Insp = Num_Oficio_Insp*/
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult EditarOficio(string Index, string Id_Inspeccion)
        {
            T_GENM_OFICIO_INSPECCION Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION();
            Oficio_Inspeccion.XID_OFICIO_INSPECCION = Index;
            Oficio_Inspeccion.XID_INSPECCION = Id_Inspeccion;

            Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_detalle_oficio_inspec(Oficio_Inspeccion);

            return Json(new { rpta = true, l_Oficio = Oficio_Inspeccion }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveDocDiscrep(List<T_GENM_DOCUMENTO_DISCREPANCIA> listDiscrepancia, T_GENM_DOCUMENTO_DISCREPANCIA objDocDiscrepancia, bool objFlgBase = false)
        {


            Dictionary<string, object> listaError = new Dictionary<string, object>();
            Dictionary<string, object> listaDocumentoDiscrepancia = new Dictionary<string, object>();

            try
            {
                if (listDiscrepancia != null)
                {
                    string varDato = "";

                    foreach (T_GENM_DOCUMENTO_DISCREPANCIA DocDiscrep in listDiscrepancia)
                    {
                        varDato = varDato + "," + CShrapEncryption.DecryptString(DocDiscrep.XID_DISCREPANCIA, VariablesWeb.AuthKey);
                    }


                    objDocDiscrepancia.FEC_REG = Variables.FechaHoy;
                    objDocDiscrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDocDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    objDocDiscrepancia.FEC_ACT = Variables.FechaHoy;
                    objDocDiscrepancia.XID_DISCREPANCIA = varDato.TrimStart(',');
                    objDocDiscrepancia.FLG_ESTADO = true;
                    objDocDiscrepancia.XID_TIPO_DOCU_DISCREPANCIA = CShrapEncryption.EncryptString(objDocDiscrepancia.ID_TIPO_DOCU_DISCREPANCIA.ToString(), VariablesWeb.AuthKey);

                    /*
                    if (DataUtil.NullString(objTGenmDocumentoDiscrepancia.XINSPECCION_BASE).Trim().Equals(string.Empty))
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docuemnto_discrep(objTGenmDocumentoDiscrepancia);
                    }
                    else
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docu_discrep_base(objTGenmDocumentoDiscrepancia);
                    }*/
                    if (objFlgBase)
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docu_discrep_base(objDocDiscrepancia);
                    }
                    else
                    {
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_inserta_docuemnto_discrep(objDocDiscrepancia);
                    }

                    if (!(bool)listaDocumentoDiscrepancia["flag"])
                    {
                        listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }
                }
                /*else
                {
                    if (!DataUtil.NullString(objTGenmDocumentoDiscrepancia.XID_DOCUMENTO_DISCREPANCIA).Trim().Equals(string.Empty))
                    {
                        objTGenmDocumentoDiscrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        objTGenmDocumentoDiscrepancia.FEC_ACT = Variables.FechaHoy;
                        listaDocumentoDiscrepancia = new T_GENM_DOCUMENTO_DISCREPANCIA_LN().prd_actual_docu_discrepancia(objTGenmDocumentoDiscrepancia);
                    }
                    if (!(bool)listaDocumentoDiscrepancia["flag"])
                    {
                        listaError.Add("*", listaDocumentoDiscrepancia["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = listaError
                        }, JsonRequestBehavior.AllowGet);
                    }
                }*/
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

        [UserSystem]
        public bool SaveWordOficio(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(Id_Oficio_Inspeccion);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));



                    DataTable datatable = new DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Sustento"), new DataColumn("Detalle"), new DataColumn("Fecha"), new DataColumn("Flag") });

                    datatable.Rows.Add
                    (
                        "N°",
                        "SUSTENTO",
                        "DISCREPANCIA",
                        "FECHA VENCIMIENTO",
                        "1"
                    );

                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA)
                    {
                        int splitcant = 0;
                        foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                        {
                            splitcant = splitcant + 1;
                            if (splitcant == 1)
                            {
                                datatable.Rows.Add
                                (
                                    objDiscrepancia.NUM_ORDEN,
                                    objDiscrepancia.DOCUMENTO_SUSTENTO,
                                    obj,
                                    objDiscrepancia.XFECHA_VENCIMIENTO,
                                    "1"
                                );
                            }
                            else
                            {
                                datatable.Rows.Add
                                (
                                    "",
                                    "",
                                    obj,
                                    "",
                                    "0"
                                );
                            }


                        }
                        /*
                        datatable.Rows.Add
                        (
                            objDiscrepancia.NUM_ORDEN,
                            objDiscrepancia.DOCUMENTO_SUSTENTO,
                            objDiscrepancia.OBSERVACION_DISC,
                            objDiscrepancia.XFECHA_VENCIMIENTO

                        );*/
                    }

                    Table t = document.Tables[0];

                    Border b = new Border(BorderStyle.Tcbs_single, BorderSize.one, 0, Color.Black);

                    Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count - 1);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;

                    table.SetColumnWidth(0, 567.0);
                    table.SetColumnWidth(1, 1387);
                    table.SetColumnWidth(2, 5571);
                    table.SetColumnWidth(3, 1377);

                    for (int row = 0; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            bool flg = Convert.ToBoolean(Convert.ToInt16(datatable.Rows[row].ItemArray[4].ToString()));

                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 37.8;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else if (cell == 1)
                            {
                                table.Rows[row].Cells[cell].Width = 92.47;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }
                            else if (cell == 2)
                            {
                                table.Rows[row].Cells[cell].Width = 371.4;
                                table.Rows[row].Paragraphs[2].Alignment = Alignment.both;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 91.8;
                                table.Rows[row].Paragraphs[3].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                            if (flg)
                            {
                                //table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Left, b);
                                table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Top, b);
                            }

                            table.Rows[0].Paragraphs[cell].Alignment = Alignment.center;
                        }



                    }
                    /*
                    table.MergeCellsInColumn(0, 0, 2);
                    table.MergeCellsInColumn(1, 0, 2);
                    table.MergeCellsInColumn(2, 0, 2);
                    */

                    table.SetBorder(TableBorderType.InsideV, b);
                    table.SetBorder(TableBorderType.Top, b);
                    table.SetBorder(TableBorderType.Bottom, b);
                    table.SetBorder(TableBorderType.Right, b);
                    table.SetBorder(TableBorderType.Left, b);

                    t.Remove();

                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            if (oficio_inspeccion.ID_CARGO_OFICIO == (int)EnumCargoTrabajador.Id_Cargo_IPM)
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("AIR").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            else
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("AIR").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }

                        }
                        else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            if (oficio_inspeccion.ID_CARGO_OFICIO == (int)EnumCargoTrabajador.Id_Cargo_IPO)
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            else
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("IPO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }

                        }
                        else
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }

                        document.AddCustomProperty(new CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new CustomProperty("_DES_CARGO_INS_FIRMA", oficio_inspeccion.DES_CARG_INSPEC));
                        document.AddCustomProperty(new CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new CustomProperty("_DES_CARGO_INS_FIRMA", ""));
                        document.AddCustomProperty(new CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;                    
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                    //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.


                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool SaveWordOficioBase(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, int Id_Tipo_Insp, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Base = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosBase"];


                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;

                //Ruta_Documento_Carga = @"D:\AAA";

                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_BASE(Id_Oficio_Inspeccion);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Base + ".docx";

                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));


                    int Id_Tipo_Inspeccion = Id_Tipo_Insp;

                    if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                    {

                        int cont_tabla = -1;

                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {
                            cont_tabla = cont_tabla + 1;

                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Sustento"), new DataColumn("Detalle"), new DataColumn("Fecha"), new DataColumn("Flag") });

                            datatable.Rows.Add
                            (
                                "",
                                "",
                                "",
                                "",
                                "0"
                            );

                            datatable.Rows.Add
                            (
                                "N°",
                                "SUSTENTO",
                                "DISCREPANCIA",
                                "FECHA VENCIMIENTO",
                                "1"
                            );

                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {

                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN,
                                            objDiscrepancia.DOCUMENTO_SUSTENTO,
                                            obj,
                                            objDiscrepancia.XFECHA_VENCIMIENTO,
                                            "1"
                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            "",
                                            obj,
                                            "",
                                            "0"
                                        );
                                    }


                                }
                                /*
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );
                                */
                            }

                            Novacode.Table t = document.Tables[0];

                            Border b = new Border(BorderStyle.Tcbs_single, BorderSize.one, 0, Color.Black);

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count - 1);
                            table.Design = t.Design;
                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 567.0);
                            table.SetColumnWidth(1, 1387.0);
                            table.SetColumnWidth(2, 5571.0);
                            table.SetColumnWidth(3, 1377.0);

                            //table.SetTableCellMargin(TableCellMarginType.left, 0);
                            //table.SetTableCellMargin(TableCellMarginType.right, 0);

                            table.Rows[0].Cells[0].Paragraphs.First().Append(objCoordTecnica.DESCRIPCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).Bold();
                            table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                            table.Rows[0].Cells[0].Width = 585.6;
                            table.Rows[0].Height = 21.333333333333332;
                            table.Rows[0].MinHeight = 21.333333333333332;
                            table.Rows[0].MergeCells(0, 3);
                            table.Rows[0].Cells[0].RemoveParagraphAt(3);
                            table.Rows[0].Cells[0].RemoveParagraphAt(2);
                            table.Rows[0].Cells[0].RemoveParagraphAt(1);

                            table.Rows[0].Cells[0].SetBorder(TableCellBorderType.Top, b);


                            for (int row = 1; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    bool flg = Convert.ToBoolean(Convert.ToInt16(datatable.Rows[row].ItemArray[4].ToString()));

                                    if (cell == 0)
                                    {
                                        table.Rows[row].Cells[cell].Width = 37.8;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else if (cell == 1)
                                    {
                                        table.Rows[row].Cells[cell].Width = 92.47;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }
                                    else if (cell == 2)
                                    {
                                        table.Rows[row].Cells[cell].Width = 371.4;
                                        table.Rows[row].Paragraphs[2].Alignment = Alignment.both;
                                    }
                                    else
                                    {
                                        table.Rows[row].Cells[cell].Width = 91.8;
                                        table.Rows[row].Paragraphs[3].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                    if (flg)
                                    {
                                        //table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Left, b);
                                        table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Top, b);
                                    }

                                    table.Rows[1].Paragraphs[cell].Alignment = Alignment.center;

                                }
                            }

                            table.SetBorder(TableBorderType.InsideV, b);
                            table.SetBorder(TableBorderType.Top, b);
                            table.SetBorder(TableBorderType.Bottom, b);
                            table.SetBorder(TableBorderType.Right, b);
                            table.SetBorder(TableBorderType.Left, b);

                            if (cont_tabla == 0)
                            {
                                t.Remove();

                            }

                        }


                    }
                    else
                    {

                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {

                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Sustento"), new DataColumn("Detalle"), new DataColumn("Fecha"), new DataColumn("Flag") });

                            datatable.Rows.Add
                            (
                                "N°",
                                "SUSTENTO",
                                "DISCREPANCIA",
                                "FECHA VENCIMIENTO",
                                "1"
                            );

                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {
                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN,
                                            objDiscrepancia.DOCUMENTO_SUSTENTO,
                                            obj,
                                            objDiscrepancia.XFECHA_VENCIMIENTO,
                                            "1"
                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            "",
                                            obj,
                                            "",
                                            "0"
                                        );
                                    }


                                }
                                /*                                
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );
                                */
                            }

                            Novacode.Table t = document.Tables[0];

                            Border b = new Border(BorderStyle.Tcbs_single, BorderSize.one, 0, Color.Black);

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count);

                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 567.0);
                            table.SetColumnWidth(1, 1387);
                            table.SetColumnWidth(2, 5571);
                            table.SetColumnWidth(3, 1377);

                            for (int row = 0; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    bool flg = Convert.ToBoolean(Convert.ToInt16(datatable.Rows[row].ItemArray[4].ToString()));

                                    if (cell == 0)
                                    {
                                        table.Rows[row].Cells[cell].Width = 37.8;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else if (cell == 1)
                                    {
                                        table.Rows[row].Cells[cell].Width = 92.47;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }
                                    else if (cell == 2)
                                    {
                                        table.Rows[row].Cells[cell].Width = 371.4;
                                        table.Rows[row].Paragraphs[2].Alignment = Alignment.both;
                                    }
                                    else
                                    {
                                        table.Rows[row].Cells[cell].Width = 91.8;
                                        table.Rows[row].Paragraphs[3].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                    if (flg)
                                    {
                                        //table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Left, b);
                                        table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Top, b);
                                    }

                                    table.Rows[0].Paragraphs[cell].Alignment = Alignment.center;

                                }
                            }

                            table.SetBorder(TableBorderType.InsideV, b);
                            table.SetBorder(TableBorderType.Top, b);
                            table.SetBorder(TableBorderType.Bottom, b);
                            table.SetBorder(TableBorderType.Right, b);
                            table.SetBorder(TableBorderType.Left, b);

                            t.Remove();


                        }

                    }




                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    Novacode.Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.l_GENM_TIPO_INSPECCION[0].XID_COORDITECGIRO_TIPINSPEC));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {

                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTA").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }
                        else
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTA").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        name_reporte = "_OPERADOR";
                    }

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + oficio_inspeccion.XID_OFICIO_INSPECCION;
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                    //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.

                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));

                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool SaveOficioNavAerea(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, out string message)
        {
            try
            {
                string cod_oficio = "";
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(Id_Oficio_Inspeccion);

                cod_oficio = CShrapEncryption.DecryptString(Id_Oficio_Inspeccion.Trim(), VariablesWeb.AuthKey);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Programa de Vigilancia – Navegación Aérea"));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DEPENDENCIA", oficio_inspeccion.DEPENDENCIA));


                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));

                    document.AddCustomProperty(new Novacode.CustomProperty("_PARRAFO_1", oficio_inspeccion.PARRAFO_1));

                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    System.Data.DataTable datatable = new System.Data.DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Sustento"), new DataColumn("Detalle"), new DataColumn("Fecha"), new DataColumn("Flag") });

                    datatable.Rows.Add
                    (
                        "",
                        "",
                        "",
                        "",
                        "0"
                    );

                    datatable.Rows.Add
                    (
                        "N°",
                        "SUSTENTO",
                        "DISCREPANCIA",
                        "FECHA VENCIMIENTO",
                        "1"
                    );
                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA)
                    {
                        int splitcant = 0;
                        foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                        {
                            splitcant = splitcant + 1;
                            if (splitcant == 1)
                            {
                                datatable.Rows.Add
                                (
                                    objDiscrepancia.NUM_ORDEN,
                                    objDiscrepancia.DOCUMENTO_SUSTENTO,
                                    obj,
                                    objDiscrepancia.XFECHA_VENCIMIENTO,
                                    "1"
                                );
                            }
                            else
                            {
                                datatable.Rows.Add
                                (
                                    "",
                                    "",
                                    obj,
                                    "",
                                    "0"
                                );
                            }


                        }
                    }

                    Novacode.Table t = document.Tables[0];

                    Border b = new Border(BorderStyle.Tcbs_single, BorderSize.one, 0, Color.Black);

                    Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count - 1);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;
                    /*
                    table.SetColumnWidth(0, 494.0);
                    table.SetColumnWidth(1, 1323.0);
                    table.SetColumnWidth(2, 5935.0);
                    table.SetColumnWidth(3, 1150.0);
                    */
                    table.SetColumnWidth(0, 567.0);
                    table.SetColumnWidth(1, 1387.0);
                    table.SetColumnWidth(2, 5571.0);
                    table.SetColumnWidth(3, 1377.0);

                    //table.SetTableCellMargin(TableCellMarginType.left, 0);
                    //table.SetTableCellMargin(TableCellMarginType.right, 0);

                    table.Rows[0].Cells[0].Paragraphs.First().Append(oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).Bold();
                    table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.left;
                    table.Rows[0].Cells[0].Width = 585.6;
                    table.Rows[0].Height = 21.333333333333332;
                    table.Rows[0].MinHeight = 21.333333333333332;
                    table.Rows[0].MergeCells(0, 3);
                    table.Rows[0].Cells[0].RemoveParagraphAt(3);
                    table.Rows[0].Cells[0].RemoveParagraphAt(2);
                    table.Rows[0].Cells[0].RemoveParagraphAt(1);
                    //table.Rows[0].Cells[0].Paragraphs.Last().Remove(false);

                    for (int row = 1; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            bool flg = Convert.ToBoolean(Convert.ToInt16(datatable.Rows[row].ItemArray[4].ToString()));

                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 37.8;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else if (cell == 1)
                            {
                                table.Rows[row].Cells[cell].Width = 92.47;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }
                            else if (cell == 2)
                            {
                                table.Rows[row].Cells[cell].Width = 371.4;
                                table.Rows[row].Paragraphs[2].Alignment = Alignment.both;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 91.8;
                                table.Rows[row].Paragraphs[3].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                            if (flg)
                            {
                                //table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Left, b);
                                table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Top, b);
                            }

                            table.Rows[1].Paragraphs[cell].Alignment = Alignment.center;

                        }
                    }

                    table.SetBorder(TableBorderType.InsideV, b);
                    table.SetBorder(TableBorderType.Top, b);
                    table.SetBorder(TableBorderType.Bottom, b);
                    table.SetBorder(TableBorderType.Right, b);
                    table.SetBorder(TableBorderType.Left, b);

                    t.Remove();

                    Novacode.Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        copia.AppendLine("CTNAV").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        name_reporte = "_OPERADOR";
                    }

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                    //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.


                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", cod_oficio + "_" + oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool SaveWordOficioAvsec(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosBase"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(Id_Oficio_Inspeccion);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));


                    int cont_tabla = -1;

                    foreach (var objTipoInspeccion in oficio_inspeccion.l_GENM_TIPO_INSPECCION)
                    {
                        cont_tabla = cont_tabla + 1;

                        System.Data.DataTable datatable = new System.Data.DataTable();

                        datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Sustento"), new DataColumn("Detalle"), new DataColumn("Fecha"), new DataColumn("Flag") });

                        datatable.Rows.Add
                        (
                            "",
                            "",
                            "",
                            "",
                            "0"
                        );

                        datatable.Rows.Add
                        (
                            "N°",
                            "SUSTENTO",
                            "DISCREPANCIA",
                            "FECHA VENCIMIENTO",
                            "1"
                        );

                        foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_TIPO_INSP_AVSEC == objTipoInspeccion.ID_TIPO_INSPECCION).ToList())
                        {
                            int splitcant = 0;
                            foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                            {
                                splitcant = splitcant + 1;
                                if (splitcant == 1)
                                {
                                    datatable.Rows.Add
                                    (
                                        objDiscrepancia.NUM_ORDEN,
                                        objDiscrepancia.DOCUMENTO_SUSTENTO,
                                        obj,
                                        objDiscrepancia.XFECHA_VENCIMIENTO,
                                        "1"
                                    );
                                }
                                else
                                {
                                    datatable.Rows.Add
                                    (
                                        "",
                                        "",
                                        obj,
                                        "",
                                        "0"
                                    );
                                }


                            }

                            /*datatable.Rows.Add
                            (
                                "",
                                "",
                                "",
                                "",
                                ""

                            );*/

                        }

                        Novacode.Table t = document.Tables[0];

                        Border b = new Border(BorderStyle.Tcbs_single, BorderSize.one, 0, Color.Black);

                        Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count - 1);
                        table.Design = t.Design;
                        table.AutoFit = AutoFit.ColumnWidth;

                        table.SetColumnWidth(0, 567.0);
                        table.SetColumnWidth(1, 1387.0);
                        table.SetColumnWidth(2, 5571.0);
                        table.SetColumnWidth(3, 1377.0);

                        //table.SetTableCellMargin(TableCellMarginType.left, 0);
                        //table.SetTableCellMargin(TableCellMarginType.right, 0);

                        table.Rows[0].Cells[0].Paragraphs.First().Append(objTipoInspeccion.DESCRIPCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).Bold();
                        table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                        table.Rows[0].Cells[0].Width = 585.6;
                        table.Rows[0].Height = 21.333333333333332;
                        table.Rows[0].MinHeight = 21.333333333333332;
                        table.Rows[0].MergeCells(0, 3);
                        table.Rows[0].Cells[0].RemoveParagraphAt(3);
                        table.Rows[0].Cells[0].RemoveParagraphAt(2);
                        table.Rows[0].Cells[0].RemoveParagraphAt(1);
                        table.Rows[0].Cells[0].SetBorder(TableCellBorderType.Top, b);



                        for (int row = 1; row < table.RowCount; row++)
                        {
                            for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                            {
                                bool flg = Convert.ToBoolean(Convert.ToInt16(datatable.Rows[row].ItemArray[4].ToString()));

                                if (cell == 0)
                                {
                                    table.Rows[row].Cells[cell].Width = 37.8;
                                    table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                }
                                else if (cell == 1)
                                {
                                    table.Rows[row].Cells[cell].Width = 92.47;
                                    table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                }
                                else if (cell == 2)
                                {
                                    table.Rows[row].Cells[cell].Width = 371.4;
                                    table.Rows[row].Paragraphs[2].Alignment = Alignment.both;
                                }
                                else
                                {
                                    table.Rows[row].Cells[cell].Width = 91.8;
                                    table.Rows[row].Paragraphs[3].Alignment = Alignment.both;
                                }

                                table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                if (flg)
                                {
                                    //table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Left, b);
                                    table.Rows[row].Cells[cell].SetBorder(TableCellBorderType.Top, b);
                                }

                                table.Rows[1].Paragraphs[cell].Alignment = Alignment.center;

                            }
                        }

                        table.SetBorder(TableBorderType.InsideV, b);
                        table.SetBorder(TableBorderType.Top, b);
                        table.SetBorder(TableBorderType.Bottom, b);
                        table.SetBorder(TableBorderType.Right, b);
                        table.SetBorder(TableBorderType.Left, b);

                        if (cont_tabla == 0)
                        {
                            t.Remove();

                        }

                    }

                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));



                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }

                    Paragraph copia = document.InsertParagraph();


                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                    //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.

                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));

                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public string Carpeta_Coordinacion(int Id_Coordinacion_Tecnica, bool Id_Flg_Base, out string carpeta)
        {

            carpeta = "";

            if (Id_Flg_Base)
            {
                carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosBASE"];
            }
            else
            {
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosAir"];
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosAVS"];
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aerodromos)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosAGA"];
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosNAV"];
                }
                else
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaOficiosOPE"];
                }


            }


            return carpeta;
        }

        [UserSystemAttribute]
        public ActionResult DescargarOficio(string Index = "", int Id_Tipo_Reporte = 0, bool Flg_Base = false)
        {
            string carpeta = "";
            string cod_oficio = "";
            string Ruta_Documento = "";

            cod_oficio = CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey);

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Flg_Base, out carpeta);

            string carpeta_coord = carpeta;
            string type = "docx";
            string ContentType = GetMimeType(type);
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];


            string name_reporte = "";

            if (Id_Tipo_Reporte == 1)
            {
                name_reporte = "_ARCHIVO";
            }
            else
            {
                name_reporte = "_OPERADOR";
            }

            string anio_pv = "";
            int tam_var = 0;
            string anio = "";
            string Ruta_Documento_Carga_Oficio = "";

            T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION();

            if (Flg_Base)
            {
                oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_BASE(Index);

                anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                tam_var = anio_pv.Length;
                anio = anio_pv.Substring((tam_var - 4), 4);

                Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\"
                            + oficio_inspeccion.REFERENCIA_5
                            + name_reporte
                            + "." + type;

            }
            else
            {
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(Index);

                    anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                    tam_var = anio_pv.Length;
                    anio = anio_pv.Substring((tam_var - 4), 4);

                    Ruta_Documento_Carga_Oficio = @"\\" + server
                                + @"\" + carpeta_coord + @"\" + anio;

                    Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\"
                                + oficio_inspeccion.REFERENCIA_5
                                + name_reporte
                                + "." + type;
                }
                else
                {
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                    {
                        oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(Index);

                        anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                        tam_var = anio_pv.Length;
                        anio = anio_pv.Substring((tam_var - 4), 4);

                        Ruta_Documento_Carga_Oficio = @"\\" + server
                        + @"\" + carpeta_coord + @"\" + anio;

                        if (anio == "2017")
                        {
                            Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\" + oficio_inspeccion.REFERENCIA_5 + name_reporte + "." + type;
                        }
                        else
                        {
                            Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\" + cod_oficio + "_" + oficio_inspeccion.REFERENCIA_5 + name_reporte + "." + type;
                        }

                    }
                    else
                    {
                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                        {
                            oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(Index);

                            anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                            tam_var = anio_pv.Length;
                            anio = anio_pv.Substring((tam_var - 4), 4);

                            Ruta_Documento_Carga_Oficio = @"\\" + server
                                + @"\" + carpeta_coord + @"\" + anio;

                            Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\"
                                        + oficio_inspeccion.REFERENCIA_5
                                        + name_reporte
                                        + "." + type;

                        }
                        else
                        {
                            oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(Index);

                            anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                            tam_var = anio_pv.Length;
                            anio = anio_pv.Substring((tam_var - 4), 4);

                            Ruta_Documento_Carga_Oficio = @"\\" + server
                                + @"\" + carpeta_coord + @"\" + anio;

                            Ruta_Documento = Ruta_Documento_Carga_Oficio + @"\"
                                        + oficio_inspeccion.REFERENCIA_5
                                        + name_reporte
                                        + "." + type;

                        }
                    }
                }

            }




            if (System.IO.File.Exists(Ruta_Documento))
            {
                var cd = new System.Net.Mime.ContentDisposition { FileName = oficio_inspeccion.REFERENCIA_5 + name_reporte, Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + cd.FileName.ToString() + ".docx");

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ValidarOficio(string Index = "", string Inspeccion = "", bool Flg_Base = false, int ID_TIPO_INSP = 0)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            string Id_Tipo_Reporte = "";
            string message = "";
            string error_mensaje = "";

            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                T_GENM_OFICIO_INSPECCION o_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION();
                o_Oficio_Inspeccion.XID_OFICIO_INSPECCION = Index;

                result = new T_GENM_OFICIO_INSPECCION_LN().prd_update_flg_oficio(o_Oficio_Inspeccion);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {

                    Id_Tipo_Reporte = "1,2";
                    foreach (string objTipoReporte in Id_Tipo_Reporte.Split(','))
                    {

                        if (Flg_Base)
                        {

                            if (SaveWordOficioBase(Index, Convert.ToInt32(objTipoReporte), Flg_Base, ID_TIPO_INSP, out message))
                            {
                                error_mensaje = "Exito al generar el Ofico";
                            }
                            else
                            {
                                error_mensaje = "Se genero el Oficio sin el Word " + message;
                                lista.Add("*", error_mensaje);
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);

                            }

                        }
                        else
                        {

                            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                            {
                                if (SaveWordOficio(Index, Convert.ToInt32(objTipoReporte), Flg_Base, out message))
                                {
                                    error_mensaje = "Exito al generar el Ofico";
                                }
                                else
                                {
                                    error_mensaje = "Se genero el Oficio sin el Word " + message;
                                    lista.Add("*", error_mensaje);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);

                                }
                            }
                            else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                            {
                                if (SaveOficioNavAerea(Index, Convert.ToInt32(objTipoReporte), Flg_Base, out message))
                                {
                                    error_mensaje = "Exito al generar el Ofico";
                                }
                                else
                                {
                                    error_mensaje = "Se genero el Oficio sin el Word " + message;
                                    lista.Add("*", error_mensaje);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);

                                }
                            }
                            else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                            {
                                if (SaveWordOficioAvsec(Index, Convert.ToInt32(objTipoReporte), Flg_Base, out message))
                                {
                                    error_mensaje = "Exito al generar el Ofico";
                                }
                                else
                                {
                                    error_mensaje = "Se genero el Oficio sin el Word " + message;
                                    lista.Add("*", error_mensaje);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);
                                }
                            }
                            else
                            {
                                if (SaveWordOficio(Index, Convert.ToInt32(objTipoReporte), Flg_Base, out message))
                                {
                                    error_mensaje = "Exito al generar el Ofico";
                                }
                                else
                                {
                                    error_mensaje = "Se genero el Oficio sin el Word " + message;
                                    lista.Add("*", error_mensaje);
                                    return Json(new
                                    {
                                        rpta = false,
                                        errores = lista
                                    }, JsonRequestBehavior.AllowGet);

                                }
                            }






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

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [AjaxOnly]
        public JsonResult ValidaGenOficio(string In_Flag, string Index)
        {
            bool flag = true;
            string result = "";

            Dictionary<string, object> listaError = new Dictionary<string, object>();

            try
            {
                result = new T_GENM_DISCREPANCIA_LN().prd_valida_oficio(In_Flag, Index);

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
                result = result
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        public ActionResult FileDiscrepancia(List<HttpPostedFileBase> Documento_Adjunto, string l_Discrepancia)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultupdate = new Dictionary<string, object>();

            try
            {
                List<T_GENM_DISCREPANCIA> objDiscrepancia = JsonConvert.DeserializeObject<List<T_GENM_DISCREPANCIA>>(l_Discrepancia);

                T_GENM_DISCREPANCIA Lista_Discrepancia = new T_GENM_DISCREPANCIA();
                Lista_Discrepancia.XID_INSPECCION_LISTA_DSA = objDiscrepancia[0].XID_INSPECCION_LISTA_DSA;
                Lista_Discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Lista_Discrepancia.FEC_ACT = Variables.FechaHoy;

                resultupdate = new T_GENM_DISCREPANCIA_LN().prd_update_lista_discrep(Lista_Discrepancia);

                if (!Convert.ToBoolean(resultupdate["flag"]))
                {
                    lista.Add("*", resultupdate["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    foreach (T_GENM_DISCREPANCIA o_Discrepancia in objDiscrepancia)
                    {
                        T_GENM_DISCREPANCIA Discrepancia = new T_GENM_DISCREPANCIA();

                        Discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Discrepancia.FEC_REG = Variables.FechaHoy;
                        Discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        Discrepancia.FEC_ACT = Variables.FechaHoy;
                        Discrepancia.FLG_ESTADO = true;
                        Discrepancia.XINSPECCION = o_Discrepancia.XINSPECCION;
                        Discrepancia.XACTIVIDAD_DS = o_Discrepancia.XACTIVIDAD_DS;
                        Discrepancia.XPERSONA_JURIDICA = o_Discrepancia.XPERSONA_JURIDICA;
                        Discrepancia.XTIPO_SUSTENTO = o_Discrepancia.XTIPO_SUSTENTO;
                        Discrepancia.DOCUMENTO_SUSTENTO = o_Discrepancia.DOCUMENTO_SUSTENTO;
                        Discrepancia.XDISCREP_CRI_COORDI_DS = o_Discrepancia.XDISCREP_CRI_COORDI_DS;
                        Discrepancia.OBSERVACION_DISC = o_Discrepancia.OBSERVACION_DISC;
                        Discrepancia.XTIPO_ACTIVIDAD_DS = o_Discrepancia.XTIPO_ACTIVIDAD_DS;
                        Discrepancia.ORDEN = o_Discrepancia.ORDEN;
                        Discrepancia.FECHA_VENCIMIENTO = DataUtil.ObjectToDateTimeNull(o_Discrepancia.XFECHA_VENCIMIENTO);
                        Discrepancia.XID_INSPECCION_LISTA_DSA = o_Discrepancia.XID_INSPECCION_LISTA_DSA;
                        Discrepancia.ID_CONTENIDO_LISTA_DSA = o_Discrepancia.ID_CONTENIDO_LISTA_DSA;

                        resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_inserta_discrepancia_lista(Discrepancia);

                        if (!Convert.ToBoolean(resultDiscrepancia["flag"]))
                        {
                            lista.Add("*", resultDiscrepancia["message"].ToString());
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }
                        else
                        {

                            if (Documento_Adjunto != null)
                            {
                                foreach (HttpPostedFileBase Archivo in Documento_Adjunto)
                                {
                                    int orden = DataUtil.ObjectToIntTryParse(Archivo.FileName.Split('^')[1]);

                                    if (Discrepancia.ORDEN == orden)
                                    {
                                        string message = "";
                                        string nombre_archivo = "";
                                        string ruta = "";


                                        if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                                        {
                                            T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo = new T_GEND_ARCHIVO_DISCREPANCIA_DS();

                                            o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                            o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                            o_T_Gend_Archivo.FLG_ESTADO = true;
                                            o_T_Gend_Archivo.ARCHIVO = message;
                                            o_T_Gend_Archivo.XID_ACTIVIDAD_DS = Discrepancia.XACTIVIDAD_DS;
                                            o_T_Gend_Archivo.XID_INSPECCION = Discrepancia.XINSPECCION;
                                            o_T_Gend_Archivo.XID_TIPO_ACTIVIDAD_DS = Discrepancia.XTIPO_ACTIVIDAD_DS;
                                            o_T_Gend_Archivo.XID_PERSONA_JURIDICA = Discrepancia.XPERSONA_JURIDICA;
                                            o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                            o_T_Gend_Archivo.XID_DISCREPANCIA = resultDiscrepancia["Id_Discrepancia"].ToString();


                                            result = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_insert_file_discr(o_T_Gend_Archivo);

                                            if (!Convert.ToBoolean(result["flag"]))
                                            {
                                                DeleteArchivoFisico(ruta);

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
                                            lista.Add("*", "Error al subir el archivo");
                                            return Json(new
                                            {
                                                rpta = false,
                                                errores = lista
                                            }, JsonRequestBehavior.AllowGet);
                                        }
                                    }

                                }
                            }


                        }

                    }
                }


                return Json(new
                {
                    rpta = true,
                    discrepancia = resultDiscrepancia["Id_Discrepancia"]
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
        [HttpPost]
        public ActionResult FileDiscrepanciaOld(T_GENM_DISCREPANCIA o_Discrepancia, List<HttpPostedFileBase> Documento_Adjunto)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                T_GENM_DISCREPANCIA Discrepancia = new T_GENM_DISCREPANCIA();

                Discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Discrepancia.FEC_REG = Variables.FechaHoy;
                Discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                Discrepancia.FEC_ACT = Variables.FechaHoy;
                Discrepancia.FLG_ESTADO = true;
                Discrepancia.XINSPECCION = o_Discrepancia.XINSPECCION;
                Discrepancia.XACTIVIDAD_DS = o_Discrepancia.XACTIVIDAD_DS;
                Discrepancia.XPERSONA_JURIDICA = o_Discrepancia.XPERSONA_JURIDICA;
                Discrepancia.FECHA_VENCIMIENTO = o_Discrepancia.FECHA_VENCIMIENTO;
                Discrepancia.XTIPO_SUSTENTO = o_Discrepancia.XTIPO_SUSTENTO;
                Discrepancia.DOCUMENTO_SUSTENTO = o_Discrepancia.DOCUMENTO_SUSTENTO;
                Discrepancia.XDISCREP_CRI_COORDI_DS = o_Discrepancia.XDISCREP_CRI_COORDI_DS;
                Discrepancia.OBSERVACION_DISC = o_Discrepancia.OBSERVACION_DISC;
                Discrepancia.XTIPO_ACTIVIDAD_DS = o_Discrepancia.XTIPO_ACTIVIDAD_DS;
                Discrepancia.ORDEN = o_Discrepancia.ORDEN;

                resultDiscrepancia = new T_GENM_DISCREPANCIA_LN().prd_inserta_discrepancia_lista(Discrepancia);


                if (!Convert.ToBoolean(resultDiscrepancia["flag"]))
                {
                    lista.Add("*", resultDiscrepancia["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    if (Documento_Adjunto != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento_Adjunto)
                        {
                            string message = "";
                            string nombre_archivo = "";
                            string ruta = "";

                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo = new T_GEND_ARCHIVO_DISCREPANCIA_DS();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.XID_ACTIVIDAD_DS = Discrepancia.XACTIVIDAD_DS;
                                o_T_Gend_Archivo.XID_INSPECCION = Discrepancia.XINSPECCION;
                                o_T_Gend_Archivo.XID_TIPO_ACTIVIDAD_DS = Discrepancia.XTIPO_ACTIVIDAD_DS;
                                o_T_Gend_Archivo.XID_PERSONA_JURIDICA = Discrepancia.XPERSONA_JURIDICA;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.XID_DISCREPANCIA = resultDiscrepancia["Id_Discrepancia"].ToString();


                                result = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_insert_file_discr(o_T_Gend_Archivo);

                                if (!Convert.ToBoolean(result["flag"]))
                                {
                                    DeleteArchivoFisico(ruta);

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
                                lista.Add("*", "Error al subir el archivo");
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }

                        }
                    }
                }

                return Json(new
                {
                    rpta = true,
                    discrepancia = resultDiscrepancia["Id_Discrepancia"]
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

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInspecciones"];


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
        [HttpGet]
        public ActionResult SubirArchivo(string Id_Inspeccion_Lista = "", string Id_Contenido = "", string Id_Discrepancia = "")
        {

            T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia = null;

            if (!Id_Inspeccion_Lista.Trim().Equals(string.Empty))
            {
                o_T_Gend_Archivo_Discrepancia = new T_GEND_ARCHIVO_DISCREPANCIA_DS();
                o_T_Gend_Archivo_Discrepancia.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Id_Inspeccion_Lista.Trim(), VariablesWeb.AuthKey));
                o_T_Gend_Archivo_Discrepancia.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(Id_Contenido);
                o_T_Gend_Archivo_Discrepancia.XID_DISCREPANCIA = Id_Discrepancia;
            }

            return PartialView("_SubirArchivo", o_T_Gend_Archivo_Discrepancia);
        }

        [UserSystemAttribute]
        public JsonResult ConsultaArchivos(string Id_Inspeccion_Lista = "", string Id_Contenido = "")
        {

            T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DISCREPANCIA_DS();
            o_T_Gend_Archivo_Discrepancia_DS.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(Id_Inspeccion_Lista);
            o_T_Gend_Archivo_Discrepancia_DS.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(Id_Contenido);

            List<T_GEND_ARCHIVO_DISCREPANCIA_DS> l_T_Gend_Archivo_Discrepancia_DS = new List<T_GEND_ARCHIVO_DISCREPANCIA_DS>();

            if (!Id_Inspeccion_Lista.Trim().Equals(string.Empty))
            {
                l_T_Gend_Archivo_Discrepancia_DS = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_sel_files_adjuntos(o_T_Gend_Archivo_Discrepancia_DS);
            }

            return Json(new { lista = l_T_Gend_Archivo_Discrepancia_DS });
        }

        [UserSystem]
        [HttpPost]
        public ActionResult SubirFileDiscrepancia(T_GEND_ARCHIVO_DISCREPANCIA_DS o_T_GEND_ARCHIVO_DISCREPANCIA_DS)
        {
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                if (o_T_GEND_ARCHIVO_DISCREPANCIA_DS.file_archivo != null)
                {
                    foreach (HttpPostedFileBase Archivo in o_T_GEND_ARCHIVO_DISCREPANCIA_DS.file_archivo)
                    {
                        string message = "";
                        string nombre_archivo = "";
                        string ruta = "";

                        if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                        {

                            o_T_GEND_ARCHIVO_DISCREPANCIA_DS.FEC_REG = Variables.FechaHoy;
                            o_T_GEND_ARCHIVO_DISCREPANCIA_DS.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_GEND_ARCHIVO_DISCREPANCIA_DS.FLG_ESTADO = true;
                            o_T_GEND_ARCHIVO_DISCREPANCIA_DS.ARCHIVO = message;
                            o_T_GEND_ARCHIVO_DISCREPANCIA_DS.DESCRIPCION = nombre_archivo;

                            result = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_insert_file_discr(o_T_GEND_ARCHIVO_DISCREPANCIA_DS);

                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                DeleteArchivoFisico(ruta);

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
                            lista.Add("*", "Error al subir el archivo");
                            return Json(new
                            {
                                rpta = false,
                                errores = lista
                            }, JsonRequestBehavior.AllowGet);
                        }

                    }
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
        [HttpPost]
        public JsonResult DeleteArchivo(string fileName = "", string flg_archivo = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = "";

                if (flg_archivo == "1")
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInspecciones"];
                    result = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_del_file_discr(fileName);
                }
                else
                {
                    carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaListaVerificacion"];
                    result = new T_GEND_ARCHIVO_LISTA_DSA_LN().prd_delete_files_lista_dsa(fileName);
                }



                string Ruta_Documento = "";


                Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta
                                    + @"\" + result["ruta"].ToString();

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    System.IO.File.Delete(Ruta_Documento);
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
        public ActionResult DownloadDocumento(string Index = "", string flg_archivo = "")
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = "";

            T_GEND_ARCHIVO_DISCREPANCIA_DS o_Genm_Documento = new T_GEND_ARCHIVO_DISCREPANCIA_DS();
            T_GEND_ARCHIVO_LISTA_DSA o_Genm_Archivo = new T_GEND_ARCHIVO_LISTA_DSA();
            var filename = "";
            var namedocumento = "";
            if (flg_archivo == "1")
            {
                carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaInspecciones"];
                o_Genm_Documento = new T_GEND_ARCHIVO_DISCREPANCIA_DS_LN().prd_det_files(Index);
                filename = o_Genm_Documento.ARCHIVO;
                namedocumento = o_Genm_Documento.DESCRIPCION;
            }
            else
            {
                carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaListaVerificacion"];
                o_Genm_Archivo = new T_GEND_ARCHIVO_LISTA_DSA_LN().prd_det_files_lista_dsa(Index);
                filename = o_Genm_Archivo.ARCHIVO;
                namedocumento = o_Genm_Archivo.DESCRIPCION;
            }


            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + filename;

            string ContentType = GetMimeType(filename.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                //var cd = new System.Net.Mime.ContentDisposition { FileName = o_Genm_Documento.ARCHIVO.Split('.')[0], Inline = false };

                Response.AppendHeader("Content-Disposition", "attachment; filename=" + namedocumento.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }
        /*
        [UserSystemAttribute]
        public ActionResult PrintListaVerificacion(string Index = "")
        {
            T_GENM_INSPECCION_LISTA_DSA o_Inspeccion_Lista = new T_GENM_INSPECCION_LISTA_DSA();
            o_Inspeccion_Lista.XID_INSPECCION_LISTA_DSA = Index;
            return PartialView("_PrintListaVerificacion", o_Inspeccion_Lista);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult VerRptListaVerificacion(string Id_Inspeccion_Lista)
        {
            bool flag = true;
            string message = "";

            BEReporte beReporte = new BEReporte();

            try
            {
                beReporte.NOMBRE_REPORTE = "PlanVigilancia/ListaVerificacion.rdl";
                beReporte.RUTA_REPORTE = "";

                Id_Inspeccion_Lista = CShrapEncryption.DecryptString(Id_Inspeccion_Lista, VariablesWeb.AuthKey);

                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECCION_LISTA", Str_Value = Id_Inspeccion_Lista });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                flag = false;
            }

            return Json(new
            {
                beReporte = Convert.ToBase64String(beReporte.REPORTE),
                rpta = flag
            }, JsonRequestBehavior.AllowGet);

        }
        */

        /*
        [UserSystemAttribute]
        public ActionResult PrintListaVerificacionBase(string In_Inspeccion_Lista, string In_Lista_Verificacion)
        {
            try
            {

                byte[] ArrayReporte = ReportArrayBase(In_Inspeccion_Lista, In_Lista_Verificacion);

                if (ArrayReporte != null)
                {

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }

        }
        */

        [UserSystemAttribute]
        public ActionResult PrintListaVerificacionBase(string In_Inspeccion_Lista, string In_Lista_Verificacion)
        {
            try
            {
                var listado = GetlistadoRBS(In_Inspeccion_Lista, In_Lista_Verificacion);
                byte[] buffer = CreatePDFRBS(listado);

                Response.Clear();
                MemoryStream ms = new MemoryStream(buffer);
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                Response.Buffer = true;
                ms.WriteTo(Response.OutputStream);
                Response.End();

                return new FileStreamResult(Response.OutputStream, "application/pdf");
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                return HttpNotFound();
            }
        }

        [UserSystemAttribute]
        public ActionResult PrintListaVerificacion(string Index = "")
        {
            try
            {

                byte[] ArrayReporte = ReportArray(Index);

                if (ArrayReporte != null)
                {

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }

            }
            catch (Exception)
            {
                return HttpNotFound();
            }


        }

        [UserSystemAttribute]
        public ActionResult PrintListaVerificacionNav(string Index = "")
        {
            try
            {

                byte[] ArrayReporte = ReportArrayNav(Index);

                if (ArrayReporte != null)
                {

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }

            }
            catch (Exception)
            {
                return HttpNotFound();
            }


        }


        /*
        [UserSystemAttribute]
        public ActionResult PrintListaVerificacionSMS(string Index = "")
        {
            try
            {

                byte[] ArrayReporte = ReportArraySMS(Index);

                if (ArrayReporte != null)
                {

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }
            }
            catch (Exception)
            {
                return HttpNotFound();
            }
         
        }
        */

        // Método que genera el PDF
        [UserSystemAttribute]
        public ActionResult PrintListaVerificacionSMS(string Index = "")
        {
            try
            {
                var listado = GetListadoSMS(Index);
                byte[] buffer = CreatePDFSMS(listado);

                Response.Clear();
                MemoryStream ms = new MemoryStream(buffer);
                Response.ContentType = "application/pdf";
                Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                Response.Buffer = true;
                ms.WriteTo(Response.OutputStream);
                Response.End();

                return new FileStreamResult(Response.OutputStream, "application/pdf");
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                return HttpNotFound();
            }
        }

        private byte[] CreatePDFSMS(T_GENM_INSPECCION_LISTA_DSA listado)
        {

            MemoryStream memStream = new MemoryStream();
            byte[] pdfBytes;

            Document document = new Document(iTextSharp.text.PageSize.A4, 20, 20, 60, 25);
            PdfWriter wri = PdfWriter.GetInstance(document, memStream);

            // Asignar el manejador de eventos personalizado para el encabezado
            wri.PageEvent = new ManejadorEncabezado(listado);

            document.Open();

            try
            {
                // Fuente con tamaño reducido 
                var fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 7); // Tamaño reducido

                int cantidad = 0;
                decimal puntos = 0;

                var table = new iTextSharp.text.pdf.PdfPTable(4);
                table.WidthPercentage = 100;

                //E-SMS-OMA
                // -
                //SMS - OMA
                AddTableHeader(table, $"MODELO DE LV - {listado.o_T_GENM_LISTA_VERIFICACION_DSA.DESCRIPCION} - {listado.o_T_GEND_ACTIVIDAD_DS.DESC_TIPO_INSPECCION}", 4);

                AddTableHeader(table, "1. Nombre del PSA:", 2);
                AddTableHeader(table, "2. Lugar:", 2);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.o_T_GEND_ACTIVIDAD_DS.RAZON_SOCIAL + " " + listado.o_T_GEND_ACTIVIDAD_DS.DESC_GIRO, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.T_MAE_AERODROMO.Where(x => x.ID_AERODROMO == listado.ID_AERODROMO_INICIO).Select(y => y.DESCRIPCION).FirstOrDefault(), fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                AddTableHeader(table, "3. Representante del PSA:", 2);
                AddTableHeader(table, "4. Teléfono:", 1);
                AddTableHeader(table, "5. Email:", 1);

                string representantes = string.Join(", ",
                  listado.T_GENM_INSPECTOR
                         .Where(item => listado.ID_INSPECTOR_COLABORADOR.Contains(item.ID_INSPECTOR_USUARIO))
                         .Select(item => item.XNOMBRECOMPLETO));


                List<T_GEND_RESPONSABLE_INSPECCION> l_RESPONSABLE = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (!listado.XID_INSPECCION_LISTA_DSA.Equals(string.Empty))
                {
                    l_RESPONSABLE = new T_GEND_RESPONSABLE_INSPECCION_LN().prd_lista_inspeccion_responsa(listado.XID_INSPECCION_LISTA_DSA);
                }

                foreach (var item in l_RESPONSABLE)
                {
                    table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(item.NOMBRES_RESP + ", " + item.APELLIDO_PATERNO_RESP + " " + item.APELLIDO_MATERNO_RESP, fontNormal))
                    {
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Colspan = 2
                    });

                    table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(item.NUMERO_TELEFONO, fontNormal))
                    {
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Colspan = 1
                    });

                    table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(item.CORREO, fontNormal))
                    {
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Colspan = 1
                    });
                }

                AddTableHeader(table, "6. Fecha:", 1);
                AddTableHeader(table, "7. Inspector(es) DGAC:", 3);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.FECHA_INSPECCION.HasValue ? listado.FECHA_INSPECCION.Value.ToString("MM/dd/yyyy") : string.Empty, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });


                string inspectores = string.Join(", ",
                    listado.T_GENM_INSPECTOR
                           .Where(item => listado.ID_INSPECTOR_COLABORADOR.Contains(item.ID_INSPECTOR_USUARIO))
                           .Select(item => item.XNOMBRECOMPLETO));

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(inspectores, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                });

                document.Add(table);

                document.Add(new iTextSharp.text.Paragraph(" "));

                foreach (var lista_asociada in listado.l_T_GEND_LISTA_ASOCIADA_DSA)
                {
                    var listaContenido1 = listado.l_T_GENM_CONTENIDO_LISTA_DSA.Where(o => o.ID_LISTA_VERIFICACION_DSA == lista_asociada.ID_LISTA_ASOCIADA_DSA && o.ID_CONTENIDO_ORIGEN == 0).OrderBy(o => o.ORDEN).ToList();
                    var listaContenido2 = listado.l_T_GENM_CONTENIDO_LISTA_DSA.Where(o => o.ID_LISTA_VERIFICACION_DSA == lista_asociada.ID_LISTA_ASOCIADA_DSA && o.ID_CONTENIDO_ORIGEN != 0).OrderBy(o => o.ORDEN).ToList();

                    foreach (var item1 in listaContenido1)
                    {
                        // Tabla principal
                        var table1 = new iTextSharp.text.pdf.PdfPTable(1);
                        table1.WidthPercentage = 100;

                        AddTableHeader(table1, RemoveHtmlTags(item1.REFERENCIA), 2);

                        document.Add(table1);

                        foreach (var item2 in listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item1.ID_CONTENIDO_LISTA_DSA).ToList())
                        {
                            // Tabla secundaria
                            var table2 = new iTextSharp.text.pdf.PdfPTable(1);
                            table2.WidthPercentage = 100;

                            AddTableHeader(table2, RemoveHtmlTags(item2.REFERENCIA), 2);

                            document.Add(table2);

                            // Tabla de evaluación 
                            foreach (var item3 in listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item2.ID_CONTENIDO_LISTA_DSA && p.FLG_ORIENTACION == true).ToList())
                            {
                                int rowspan = listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item3.ID_CONTENIDO_LISTA_DSA).Count() + 1;

                                var table3 = new iTextSharp.text.pdf.PdfPTable(9); // Número de columnas según sea necesario
                                float[] columnWidths = { 0.7f, 0.2f, 0.5f, 1.7f, 0.47f, 0.38f, 0.38f, 1f, 1f }; // Ajusta las proporciones de las columnas
                                table3.SetWidths(columnWidths);

                                table3.WidthPercentage = 100;

                                // Añadir celdas de encabezado con color de fondo gris
                                AddTableHeader(table3, "Evaluación", 1, rowspan);
                                AddTableHeader(table3, "Indicadores de cumplimiento y rendimiento", 3);
                                AddTableHeader(table3, "Eficacia", 1);
                                AddTableHeader(table3, "Peso", 1);
                                AddTableHeader(table3, "Puntos", 1);
                                AddTableHeader(table3, "¿Cómo se logra?", 1);
                                AddTableHeader(table3, "Comentarios", 1);

                                // Agregar filas con los datos
                                foreach (var item4 in listaContenido2.Where(p => p.ID_CONTENIDO_ORIGEN == item3.ID_CONTENIDO_LISTA_DSA).ToList())
                                {
                                    cantidad = cantidad + 1;
                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.REFERENCIA), fontNormal))
                                    {
                                        HorizontalAlignment = Element.ALIGN_CENTER
                                    });

                                    var phrase = new iTextSharp.text.Phrase();
                                    if (!string.IsNullOrWhiteSpace(item4.INDICE))
                                    {
                                        phrase.Add(new iTextSharp.text.Chunk(item4.INDICE + "\n", fontNormal));
                                    }
                                    phrase.Add(new iTextSharp.text.Chunk(item4.DESC_RAP_LISTA, fontNormal));
                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(phrase)
                                    {
                                        HorizontalAlignment = Element.ALIGN_CENTER
                                    });


                                    //table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.DESC_RAP_LISTA), fontNormal))
                                    //{
                                    //    HorizontalAlignment = Element.ALIGN_CENTER
                                    //});


                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.DESCRIPCION), fontNormal))
                                    {
                                        HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                    });

                                    foreach (var itemResultado in listado.l_T_MAE_TIPO_ORIENTACION_LV)
                                    {
                                        BaseColor colorCelda = BaseColor.WHITE; // Color por defecto

                                        if (item4.ID_TIPO_ORIENTACION_LV == 0)
                                        {
                                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(itemResultado.ABREVIATURA, fontNormal))
                                            {
                                                BackgroundColor = colorCelda,
                                                HorizontalAlignment = Element.ALIGN_CENTER
                                            });
                                            break;
                                        }

                                        if (itemResultado.COLOR != "")
                                        {
                                            var rgb = HexToRGB(itemResultado.COLOR);
                                            colorCelda = new BaseColor(rgb.r, rgb.g, rgb.b);
                                        } 

                                        if (itemResultado.ID_TIPO_ORIENTACION_LV == item4.ID_TIPO_ORIENTACION_LV)
                                        { 
                                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(itemResultado.ABREVIATURA, fontNormal))
                                            {
                                                BackgroundColor = colorCelda,
                                                HorizontalAlignment = Element.ALIGN_CENTER
                                            });

                                        }
                                    }

                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.PESO), fontNormal))
                                    {
                                        HorizontalAlignment = Element.ALIGN_CENTER
                                    });
                                    puntos = puntos + decimal.Parse(item4.PUNTOS);
                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.PUNTOS), fontNormal))
                                    {
                                        HorizontalAlignment = Element.ALIGN_CENTER
                                    });
                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.OBS_LOGRO), fontNormal))
                                    {
                                        HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                    });
                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item4.OBSERVACION), fontNormal))
                                    {
                                        HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                    });
                                }

                                document.Add(table3);

                                // Buscar el texto de la búsqueda 
                                var texto_busqueda = listado.l_T_MAE_BUSQUEDA_LV.Where(o => o.ID_CONTENIDO_LISTA_DSA == item3.ID_CONTENIDO_LISTA_DSA).Count() == 0 ? "" :
                                    listado.l_T_MAE_BUSQUEDA_LV.Where(o => o.ID_CONTENIDO_LISTA_DSA == item3.ID_CONTENIDO_LISTA_DSA).FirstOrDefault().DESCRIPCION;

                                var table4 = new iTextSharp.text.pdf.PdfPTable(9);
                                table4.WidthPercentage = 100;

                                // Fila de Orientación y Subencabezados
                                AddTableHeader(table4, "Orientación", 1, 4);
                                AddTableHeader(table4, "¿Qué buscar?", 8);

                                // Dividir el texto en base al carácter '-'
                                string removedHtml = RemoveHtmlTags(texto_busqueda);
                                string[] items = removedHtml.Split('-');
                                items = items.Skip(1).ToArray();
                                string resultado = string.Join(Environment.NewLine, items.Select(item => "- " + item));

                                // Mostrar la lista
                                table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(resultado), fontNormal))
                                {
                                    Colspan = 8
                                });

                                string[] subHeaders = { "Presente (P)", "Adecuado (A)", "Operativo (O)", "Eficaz (E)" };
                                foreach (var header in subHeaders)
                                {
                                    AddTableHeader(table4, header, 2);
                                }

                                //// Agregar filas con los datos
                                foreach (var orientacion in listado.l_T_GENM_ORIENTACION_LV.Where(o => o.ID_CONTENIDO_LISTA_DSA == item3.ID_CONTENIDO_LISTA_DSA).ToList())
                                {
                                    table4.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(orientacion.DESCRIPCION), fontNormal))
                                    {
                                        Colspan = 2,
                                        HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                    }
                                    );
                                }

                                document.Add(table4);
                            }
                        }
                    }
                }

                var table5 = new iTextSharp.text.pdf.PdfPTable(3);
                table5.WidthPercentage = 40;

                AddTableHeader(table5, "TOTALES", 1);
                AddTableHeader(table5, cantidad.ToString(), 1);
                AddTableHeader(table5, puntos.ToString(), 1);

                document.Add(new iTextSharp.text.Paragraph(" "));
                document.Add(table5);


                //Tabla Leyenda
                var tableLeyenda = new iTextSharp.text.pdf.PdfPTable(2);
                AddTableHeader(tableLeyenda, "Nivel de madurez de los procesos de sistema de gestión de seguridad operacional (SMS)", 2);
                List<(string Col1, string Col2, BaseColor Color)> filas = new List<(string, string, BaseColor)>
                {
                    ("<= 184.5 Puntos", "Nivel 3 (Menos deseable)", new BaseColor(255, 102, 102)), // Rojo
                    ("> 184.5 <= 369 Puntos", "Nivel 2 (Promedio)", new BaseColor(173, 216, 230)), // Azul
                    ("> 369 Puntos", "Nivel 1 (Más deseable)", new BaseColor(144, 238, 144))  // Verde
                };
                foreach (var fila in filas)
                {
                    AddLeyendaRow(tableLeyenda, fila.Col1, fila.Color);
                    AddLeyendaRow(tableLeyenda, fila.Col2, fila.Color);
                }
                document.Add(new iTextSharp.text.Paragraph(" "));
                document.Add(tableLeyenda);

                //Tabla Nivel
                var tableNivel = new iTextSharp.text.pdf.PdfPTable(2);
                
                string nivel;
                BaseColor color;

                if (puntos <= 184.5m)
                {
                    nivel = "Nivel 3 (Menos deseable)";
                    color = new BaseColor(255, 102, 102); // Rojo
                }
                else if (puntos > 184.5m && puntos <= 369m)
                {
                    nivel = "Nivel 2 (Promedio)";
                    color = new BaseColor(173, 216, 230); // Azul
                }
                else
                {
                    nivel = "Nivel 1 (Más deseable)";
                    color = new BaseColor(144, 238, 144); // Verde
                }
                AddLeyendaRow(tableNivel, $"Puntos: {puntos}", color);
                AddLeyendaRow(tableNivel, nivel, color);
                document.Add(new iTextSharp.text.Paragraph(" "));
                document.Add(tableNivel);


                var table6 = new iTextSharp.text.pdf.PdfPTable(3);
                table6.WidthPercentage = 100;

                AddTableHeader(table6, "FECHA", 1);
                AddTableHeader(table6, "NOMBRE DEL INSPECTOR", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.FECHA_INSPECCION.HasValue ? listado.FECHA_INSPECCION.Value.ToString("MM/dd/yyyy") : string.Empty, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                string inspector = listado.T_GENM_INSPECTOR.Where(x => x.ID_INSPECTOR_USUARIO == listado.ID_INSPECTOR_REGISTRA).Select(y => y.XNOMBRECOMPLETO).FirstOrDefault();
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(inspector, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                // Crear una imagen desde un archivo o bytes 
                iTextSharp.text.Image firmaInspector = iTextSharp.text.Image.GetInstance(listado.l_GEND_FIRMA_INSP_LISTA_DSA.First().FIRMA);
                firmaInspector.ScaleToFit(100f, 100f); // Ajustar tamaño de la imagen

                // Crear una celda y añadir la imagen
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(firmaInspector)
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });

                 
                AddTableHeader(table6, "NOMBRE DEL AUDITADO RESPONSABLE", 1);
                AddTableHeader(table6, "OBSERVACIÓN", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP + ", " + listado.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP + " " + listado.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                // Crear una imagen desde un archivo o bytes 
                iTextSharp.text.Image firmaAuditado = iTextSharp.text.Image.GetInstance(listado.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.First().FIRMA);
                firmaAuditado.ScaleToFit(100f, 100f); // Ajustar tamaño de la imagen

                // Crear una celda y añadir la imagen
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(firmaAuditado)
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });

                document.Add(new iTextSharp.text.Paragraph(" "));
                document.Add(table6);

                var table7 = new iTextSharp.text.pdf.PdfPTable(3);
                table7.WidthPercentage = 100; 

                // Crear una imagen desde un archivo o bytes 
                iTextSharp.text.Image codQR = iTextSharp.text.Image.GetInstance(listado.CODGO_QR);
                codQR.ScaleToFit(70f, 70f); // Ajustar tamaño de la imagen

                // Crear una celda y añadir el QE
                table7.AddCell(new iTextSharp.text.pdf.PdfPCell(codQR)
                {
                    HorizontalAlignment = Element.ALIGN_RIGHT, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Rowspan = 1,
                    Colspan = 3,
                    Border = iTextSharp.text.pdf.PdfPCell.NO_BORDER // Sin bordes
                });

                document.Add(new iTextSharp.text.Paragraph(" "));
                document.Add(table7);

                document.Close(); //Close 
                wri.Close();
                pdfBytes = memStream.ToArray();

                return pdfBytes;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private T_GENM_INSPECCION_LISTA_DSA GetListadoSMS(string Index = "")
        {

            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;

            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lista_sms(o_INSPECCION_LISTA_DSA);

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return null;
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            //Generar QR
            string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

            o_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

            //Fin Generar QR
             
            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;


            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Aerodromos || o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                    else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                }

                if (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    }
                    else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                    else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                }

            }


            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            return o_INSPECCION_LISTA_DSA;


        }

        private byte[] CreatePDFRBS(T_GENM_INSPECCION_LISTA_DSA listado)
        {  
            MemoryStream memStream = new MemoryStream();
            byte[] pdfBytes;

            Document document = new Document(iTextSharp.text.PageSize.A4, 20, 20, 60, 25);
            PdfWriter wri = PdfWriter.GetInstance(document, memStream);

            // Asignar el manejador de eventos personalizado para el encabezado
            wri.PageEvent = new ManejadorEncabezado(listado);

            document.Open();

            try
            {
                // Fuente con tamaño reducido 
                var fontNormal = FontFactory.GetFont(FontFactory.HELVETICA, 7); // Tamaño reducido

                int cantidad = 0;
                decimal puntos = 0;

                var table = new iTextSharp.text.pdf.PdfPTable(4);
                table.WidthPercentage = 100;

                AddTableHeader(table, $"MODELO DE LV - {listado.o_T_GENM_LISTA_VERIFICACION_DSA.DESCRIPCION} - {listado.o_T_GEND_ACTIVIDAD_DS.DESC_TIPO_INSPECCION}", 4);
                 
                AddTableHeader(table, "1. Nombre del PSA:", 2);
                AddTableHeader(table, "2. Lugar:", 2);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.o_T_GEND_ACTIVIDAD_DS.RAZON_SOCIAL + " " + listado.o_T_GEND_ACTIVIDAD_DS.DESC_GIRO, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.T_MAE_AERODROMO.Where(x => x.ID_AERODROMO == listado.ID_AERODROMO_INICIO).Select(y => y.DESCRIPCION).FirstOrDefault(), fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 2
                });

                AddTableHeader(table, "3. Representante del PSA:", 2);
                AddTableHeader(table, "4. Teléfono:", 1);
                AddTableHeader(table, "5. Email:", 1);

                List<T_GEND_RESPONSABLE_INSPECCION> l_RESPONSABLE = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (!listado.XID_INSPECCION_LISTA_DSA.Equals(string.Empty))
                {
                    l_RESPONSABLE = new T_GEND_RESPONSABLE_INSPECCION_LN().prd_lista_inspeccion_responsa(listado.XID_INSPECCION_LISTA_DSA);
                }

                foreach (var item in l_RESPONSABLE)
                {
                    table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(item.NOMBRES_RESP + ", " + item.APELLIDO_PATERNO_RESP + " " + item.APELLIDO_MATERNO_RESP, fontNormal))
                    {
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Colspan = 2
                    });

                    table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(item.NUMERO_TELEFONO, fontNormal))
                    {
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Colspan = 1
                    });

                    table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(item.CORREO, fontNormal))
                    {
                        HorizontalAlignment = Element.ALIGN_CENTER,
                        Colspan = 1
                    });
                }

                AddTableHeader(table, "6. Fecha:", 1);
                AddTableHeader(table, "7. Inspector(es) DGAC:", 3);

                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.FECHA_INSPECCION.HasValue ? listado.FECHA_INSPECCION.Value.ToString("MM/dd/yyyy") : string.Empty, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 1
                });


                string inspectores = string.Join(", ",
                    listado.T_GENM_INSPECTOR
                          .Where(item => item.ID_INSPECTOR_USUARIO == listado.ID_INSPECTOR_REGISTRA) //.Where(item => listado.ID_INSPECTOR_COLABORADOR.Contains(item.ID_INSPECTOR_USUARIO))
                           .Select(item => item.XNOMBRECOMPLETO));


                table.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(inspectores, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Colspan = 3
                });

                document.Add(table); 
                document.Add(new iTextSharp.text.Paragraph(" "));

                if (listado.XID_LISTA_ASOCIADA_DSA != "0") { 
                    listado.l_T_GEND_LISTA_ASOCIADA_DSA = listado.l_T_GEND_LISTA_ASOCIADA_DSA.Where(x => x.XID_LISTA_ASOCIADA_DSA == listado.XID_LISTA_ASOCIADA_DSA).ToList();
                }
          
                foreach (var lista_asociada in listado.l_T_GEND_LISTA_ASOCIADA_DSA)
                {
                    var listaContenido1 = listado.l_T_GENM_CONTENIDO_LISTA_DSA
                                         .Where(o => o.ID_LISTA_VERIFICACION_DSA == lista_asociada.ID_LISTA_ASOCIADA_DSA && o.ID_CONTENIDO_ORIGEN == 0)
                                         .OrderBy(o => o.ORDEN)
                                         .ToList();
              
                    var table3 = new iTextSharp.text.pdf.PdfPTable(7); // Número de columnas según sea necesario
                    float[] columnWidths = { 0.5f, 2f, 0.5f, 2f, 1f, 1f, 1f }; // Ajusta las proporciones de las columnas
                    table3.SetWidths(columnWidths);

                    table3.WidthPercentage = 100;

                    // Añadir celdas de encabezado con color de fondo gris 
                    AddTableHeader(table3, "Referencia", 1);
                    AddTableHeader(table3, "Pregunta del requisito", 1);
                    AddTableHeader(table3, "Estado de cumplimiento del requisito", 1);
                    AddTableHeader(table3, "Orientación para el examen de pruebas o evidencias", 1);
                    AddTableHeader(table3, "Codificación /Código de peligro", 1);
                    AddTableHeader(table3, "Estado de implementación / IdR", 1);
                    AddTableHeader(table3, "Pruebas / Notas / Comentarios", 1);
                    //AddTableHeader(table3, "Archivos", 1);

                    foreach (var item in listaContenido1)
                    {
                        if (item.FLG_TITULO)
                        {
                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item.REFERENCIA), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER,
                                Colspan = 7
                            });

                        }

                        // Obtener los hijos de este item (item1)
                        var hijosNivel2 = listado.l_T_GENM_CONTENIDO_LISTA_DSA
                            .Where(o => o.ID_LISTA_VERIFICACION_DSA == lista_asociada.ID_LISTA_ASOCIADA_DSA && o.ID_CONTENIDO_ORIGEN == item.ID_CONTENIDO_LISTA_DSA)
                            .OrderBy(o => o.ORDEN)
                            .ToList();

                        foreach (var item2 in hijosNivel2)
                        {
                            var cant_rowspan = listado.l_T_GENM_CONTENIDO_LISTA_DSA
                                               .Where(p => p.ID_CONTENIDO_ORIGEN == item2.ID_CONTENIDO_LISTA_DSA)
                                               .Count();
                            var hijosNivel3 = listado.l_T_GENM_CONTENIDO_LISTA_DSA
                                .Where(p => p.ID_CONTENIDO_ORIGEN == item2.ID_CONTENIDO_LISTA_DSA)
                                .OrderBy(o => o.ORDEN)
                                .ToList();

                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item2.REFERENCIA), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_CENTER,
                                Rowspan = cant_rowspan
                            });

                            table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item2.DESCRIPCION), fontNormal))
                            {
                                HorizontalAlignment = Element.ALIGN_JUSTIFIED,
                                Rowspan = cant_rowspan
                            });

                            foreach (var itemResultado in listado.l_MAE_RESULTADO_LISTA_DSA)
                            {
                                BaseColor colorCelda = BaseColor.WHITE; // Color por defecto
                                 
                                if (item2.ID_RESULTADO_LISTA_DSA == 0)
                                {
                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(" ", fontNormal))
                                    {
                                        BackgroundColor = colorCelda,
                                        HorizontalAlignment = Element.ALIGN_CENTER,
                                        Rowspan = cant_rowspan
                                    }); 
                                    break;
                                }

                                if (itemResultado.COLOR != "")
                                {
                                    var rgb = HexToRGB(itemResultado.COLOR);
                                    colorCelda = new BaseColor(rgb.r, rgb.g, rgb.b);
                                }

                                if (itemResultado.ID_RESULTADO_LISTA_DSA == item2.ID_RESULTADO_LISTA_DSA)
                                {
                                    table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(itemResultado.ABREVIATURA), fontNormal))
                                    {
                                        BackgroundColor = colorCelda,
                                        HorizontalAlignment = Element.ALIGN_CENTER,
                                        Rowspan = cant_rowspan
                                    });
                                } 
                            }

                            if (hijosNivel3.Any())
                            {
                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(hijosNivel3.First().DESCRIPCION), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                });

                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(hijosNivel3.First().CODIFICACION_PELIGRO), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                foreach (var itemEstado in listado.l_T_GEND_ORI_PEL_IDR.Where(p => p.ID_CONTENIDO_LISTA_DSA == hijosNivel3.First().ID_CONTENIDO_LISTA_DSA))
                                {
                                    BaseColor colorCelda = BaseColor.WHITE; // Color por defecto
                                     
                                    if (hijosNivel3.First().ID_ORI_PEL_IDR == 0)
                                    {
                                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(" ", fontNormal))
                                        {
                                            BackgroundColor = colorCelda,
                                            HorizontalAlignment = Element.ALIGN_CENTER
                                        });
                                        break;
                                    }
                                     
                                    if (itemEstado.COLOR != "")
                                    {
                                        var rgb = HexToRGB(itemEstado.COLOR);
                                        colorCelda = new BaseColor(rgb.r, rgb.g, rgb.b);
                                    }

                                    if (itemEstado.ID_ORI_PEL_IDR == hijosNivel3.First().ID_ORI_PEL_IDR)
                                    {
                                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(itemEstado.DESC_ESTADO_RBS), fontNormal))
                                        {
                                            BackgroundColor = colorCelda,
                                            HorizontalAlignment = Element.ALIGN_CENTER
                                        });
                                    }
                                }


                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(hijosNivel3.First().OBSERVACION), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                //table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(hijosNivel3.First().OBSERVACION), fontNormal))
                                //{
                                //    HorizontalAlignment = Element.ALIGN_CENTER
                                //});
                            }

                            foreach (var item3 in hijosNivel3.Skip(1))
                            {
                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item3.DESCRIPCION), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_JUSTIFIED
                                });

                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item3.CODIFICACION_PELIGRO), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                foreach (var itemEstado in listado.l_T_GEND_ORI_PEL_IDR.Where(p => p.ID_CONTENIDO_LISTA_DSA == hijosNivel3.First().ID_CONTENIDO_LISTA_DSA))
                                {
                                    BaseColor colorCelda = BaseColor.WHITE; // Color por defecto
                                     
                                    if (hijosNivel3.First().ID_ORI_PEL_IDR == 0)
                                    {
                                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(" ", fontNormal))
                                        {
                                            BackgroundColor = colorCelda,
                                            HorizontalAlignment = Element.ALIGN_CENTER
                                        });
                                        break;
                                    }

                                    if (itemEstado.COLOR != "")
                                    {
                                        var rgb = HexToRGB(itemEstado.COLOR);
                                        colorCelda = new BaseColor(rgb.r, rgb.g, rgb.b);
                                    }

                                    if (itemEstado.ID_ORI_PEL_IDR == hijosNivel3.First().ID_ORI_PEL_IDR)
                                    {
                                        table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(itemEstado.DESC_ESTADO_RBS), fontNormal))
                                        {
                                            BackgroundColor = colorCelda,
                                            HorizontalAlignment = Element.ALIGN_CENTER
                                        });
                                    }
                                }


                                table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item3.OBSERVACION), fontNormal))
                                {
                                    HorizontalAlignment = Element.ALIGN_CENTER
                                });

                                //table3.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(RemoveHtmlTags(item3.OBSERVACION), fontNormal))
                                //{
                                //    HorizontalAlignment = Element.ALIGN_CENTER
                                //});
                            }

                        }

                    }
                    document.Add(table3);
                     
                }
                  
                var table6 = new iTextSharp.text.pdf.PdfPTable(3);
                table6.WidthPercentage = 100;

                AddTableHeader(table6, "FECHA", 1);
                AddTableHeader(table6, "NOMBRE DEL INSPECTOR", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.FECHA_INSPECCION.HasValue ? listado.FECHA_INSPECCION.Value.ToString("MM/dd/yyyy") : string.Empty, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                string inspector = listado.T_GENM_INSPECTOR.Where(x => x.ID_INSPECTOR_USUARIO == listado.ID_INSPECTOR_REGISTRA).Select(y => y.XNOMBRECOMPLETO).FirstOrDefault();
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(inspector, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                // Crear una imagen desde un archivo o bytes 
                iTextSharp.text.Image firmaInspector = iTextSharp.text.Image.GetInstance(listado.l_GEND_FIRMA_INSP_LISTA_DSA.First().FIRMA);
                firmaInspector.ScaleToFit(100f, 100f); // Ajustar tamaño de la imagen

                // Crear una celda y añadir la imagen
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(firmaInspector)
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });


                document.Add(new iTextSharp.text.Paragraph(" "));

                AddTableHeader(table6, "NOMBRE DEL AUDITADO RESPONSABLE", 1);
                AddTableHeader(table6, "OBSERVACIÓN", 1);
                AddTableHeader(table6, "FIRMA", 1);

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP + ", " + listado.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP + " " + listado.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(listado.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP, fontNormal))
                {
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    VerticalAlignment = Element.ALIGN_MIDDLE,
                    Colspan = 1
                });

                // Crear una imagen desde un archivo o bytes 
                iTextSharp.text.Image firmaAuditado = iTextSharp.text.Image.GetInstance(listado.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.First().FIRMA);
                firmaAuditado.ScaleToFit(100f, 100f); // Ajustar tamaño de la imagen

                // Crear una celda y añadir la imagen
                table6.AddCell(new iTextSharp.text.pdf.PdfPCell(firmaAuditado)
                {
                    HorizontalAlignment = Element.ALIGN_CENTER, // Alineación horizontal
                    VerticalAlignment = Element.ALIGN_MIDDLE,   // Alineación vertical
                    Colspan = 1                                 // Número de columnas que ocupa
                });

                document.Add(table6);

                document.Close(); //Close 
                wri.Close();
                pdfBytes = memStream.ToArray();

                return pdfBytes;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private T_GENM_INSPECCION_LISTA_DSA GetlistadoRBS(string Index = "", string In_Lista_Verificacion = "")
        {

            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;
             
            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lista_rbs(o_INSPECCION_LISTA_DSA);
            o_INSPECCION_LISTA_DSA.XID_LISTA_ASOCIADA_DSA = In_Lista_Verificacion;

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return null;
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadConsumoCombustible).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadPeso).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadFrecuencia).ToList();

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            }


            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            return o_INSPECCION_LISTA_DSA;
        }

        // Método para agregar encabezados de tabla
        private void AddTableHeader(iTextSharp.text.pdf.PdfPTable table, string text, int colspan, int rowspan = 1)
        {
            var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(text, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD)))
            {
                BackgroundColor = new iTextSharp.text.BaseColor(192, 192, 192), // Gris claro
                HorizontalAlignment = iTextSharp.text.Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                Colspan = colspan,
                Rowspan = rowspan,
            };
            table.AddCell(cell);
        }

        private static void AddLeyendaRow(iTextSharp.text.pdf.PdfPTable table, string text, BaseColor backgroundColor)
        {
            var cell = new iTextSharp.text.pdf.PdfPCell(new iTextSharp.text.Paragraph(text, new iTextSharp.text.Font(iTextSharp.text.Font.FontFamily.HELVETICA, 8, iTextSharp.text.Font.BOLD)))
            {
                BackgroundColor = backgroundColor,
                HorizontalAlignment = Element.ALIGN_CENTER,
                VerticalAlignment = Element.ALIGN_MIDDLE,
            };
            table.AddCell(cell);
        }

        public string RemoveHtmlTags(string input)
        {
            return Regex.Replace(input, @"<p[^>]*>|</p>|<br>|<.*?>", string.Empty, RegexOptions.IgnoreCase)
                .Replace("&nbsp;", " ");
        }

        static (int r, int g, int b) HexToRGB(string hex)
        {
            // Validar si empieza con #
            if (hex.StartsWith("#"))
            {
                hex = hex.TrimStart('#');
            }

            // Validar longitud del hex
            if (hex.Length != 6)
            {
                throw new ArgumentException("El color hexadecimal debe tener 6 caracteres.");
            }

            // Convertir cada componente
            int r = Convert.ToInt32(hex.Substring(0, 2), 16); // Rojo
            int g = Convert.ToInt32(hex.Substring(2, 2), 16); // Verde
            int b = Convert.ToInt32(hex.Substring(4, 2), 16); // Azul

            return (r, g, b);
        }

        public class ManejadorEncabezado : PdfPageEventHelper
        {
            private readonly T_GENM_INSPECCION_LISTA_DSA _objInspeccion;

            // Constructor para inicializar los datos dinámicos
            public ManejadorEncabezado(T_GENM_INSPECCION_LISTA_DSA objInspeccion)
            {
                _objInspeccion = objInspeccion;
            }

            public override void OnEndPage(PdfWriter writer, Document document)
            {
                PdfContentByte cb = writer.DirectContent;
                iTextSharp.text.Rectangle pageSize = document.PageSize;

                // Agregar el encabezado
                AgregarEncabezado(cb, pageSize);
            }

            private void AgregarEncabezado(PdfContentByte cb, iTextSharp.text.Rectangle pageSize)
            {
                try
                {
                    // Ruta de la imagen (cambia esto por la ruta de tu logo)
                    string rutaImagen = AppDomain.CurrentDomain.BaseDirectory + "/Images/logo_mtc.jpg";
                    iTextSharp.text.Image logo = iTextSharp.text.Image.GetInstance(rutaImagen);

                    // Ajustar tamaño y posición de la imagen
                    logo.ScaleToFit(200f, 150f); // Cambia el tamaño de la imagen
                    logo.SetAbsolutePosition(pageSize.GetLeft(25), pageSize.GetTop(10) - logo.ScaledHeight); // Posición

                    cb.AddImage(logo); // Añadir la imagen al contenido

                    // Agregar texto al encabezado
                    BaseFont fuenteBase = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                    cb.BeginText();
                    cb.SetFontAndSize(fuenteBase, 8);

                    // Texto dinámico (hora, fecha, etc.)
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, $"Hora: {System.DateTime.Now.ToString("HH:mm")}", pageSize.GetRight(40), pageSize.GetTop(10), 0);
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, $"Fecha: {System.DateTime.Now.ToString("dd/MM/yyyy")}", pageSize.GetRight(40), pageSize.GetTop(25), 0);
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, _objInspeccion.NUMERO_GEN + " - " + _objInspeccion.ANIO_GEN, pageSize.GetRight(40), pageSize.GetTop(40), 0);
                    cb.ShowTextAligned(Element.ALIGN_RIGHT, "O.I. : " + _objInspeccion.NUMERO_OI, pageSize.GetRight(40), pageSize.GetTop(55), 0);

                    cb.EndText();
                }
                catch
                {
                    Console.WriteLine("Error al agregar el encabezado.");
                }
            }
        }


        [UserSystemAttribute]
        public ActionResult PrintListaVerificacionAga(string Index = "", int In_Tipo_Inspeccion = 0, int In_Aerodromo = 0)
        {
            try
            {

                byte[] ArrayReporte = ReportArrayAga(Index, In_Tipo_Inspeccion, In_Aerodromo);

                if (ArrayReporte != null)
                {

                    Response.Clear();
                    MemoryStream ms = new MemoryStream(ArrayReporte);
                    Response.ContentType = "application/pdf";
                    Response.AddHeader("content-disposition", "attachment;filename=ListaVerificacion.pdf");
                    Response.Buffer = true;
                    ms.WriteTo(Response.OutputStream);
                    Response.End();

                    //return File(Ruta_Documento, "application/pdf", o_ExpedienteRD.NOM_FILE);

                    return new FileStreamResult(Response.OutputStream, "application/pdf");
                }
                else
                {
                    return HttpNotFound();
                }

            }
            catch (Exception)
            {
                return HttpNotFound();
            }


        }

        private byte[] ReportArrayBase(string In_Inspeccion_Lista, string In_Lista_Verificacion)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptListaVerificacionBase.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Inspeccion_Lista = CShrapEncryption.DecryptString(In_Inspeccion_Lista, VariablesWeb.AuthKey);
                string Id_Lista_Verificacion = CShrapEncryption.DecryptString(In_Lista_Verificacion, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECCION_LISTA", Str_Value = Id_Inspeccion_Lista });
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_LISTA_VERIFICACION", Str_Value = Id_Lista_Verificacion });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        private byte[] ReportArray(string In_Inspeccion_Lista)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptListaVerificacion.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Inspeccion_Lista = CShrapEncryption.DecryptString(In_Inspeccion_Lista, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECCION_LISTA", Str_Value = Id_Inspeccion_Lista });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        private byte[] ReportArrayNav(string In_Inspeccion_Lista)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptListaVerificacionNav.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Inspeccion_Lista = CShrapEncryption.DecryptString(In_Inspeccion_Lista, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECCION_LISTA", Str_Value = Id_Inspeccion_Lista });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        private byte[] ReportArraySMS(string In_Inspeccion_Lista)
        {
            //bool flag = true;
            string message = "";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = "PlanVigilancia/rptListaSMS.rdl";
                beReporte.RUTA_REPORTE = "";
                string Id_Inspeccion_Lista = CShrapEncryption.DecryptString(In_Inspeccion_Lista, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECCION_LISTA", Str_Value = Id_Inspeccion_Lista });
                beReporte.REPORTE = ReportLibrary.DescargaArchivosReporting(lParameter, beReporte.NOMBRE_REPORTE);

            }
            catch (Exception ex)
            {
                beReporte.REPORTE = null;
                message = "Error al descargar el reporte." + ex.ToString();
            }

            return beReporte.REPORTE;

        }

        private byte[] ReportArrayAga(string In_Inspeccion_Lista, int In_Tipo_Inspeccion, int In_Aerodromo)
        {
            //bool flag = true;
            string message = "";
            string namerpt = In_Tipo_Inspeccion == (int)EnumTipoInspeccionPV.IdAyudaVisual ? (In_Aerodromo == (int)EnumAerodromo.Id_SPJC ? "PlanVigilancia/rptListaVerificacionAga_3.rdl" : "PlanVigilancia/rptListaVerificacionAga_2.rdl") : "PlanVigilancia/rptListaVerificacionAga_1.rdl";
            BEReporte beReporte = new BEReporte();
            try
            {
                beReporte.NOMBRE_REPORTE = namerpt;
                beReporte.RUTA_REPORTE = "";
                string Id_Inspeccion_Lista = CShrapEncryption.DecryptString(In_Inspeccion_Lista, VariablesWeb.AuthKey);
                //Generamos los parametros
                List<BEParameter> lParameter = new List<BEParameter>();
                lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_INSPECCION_LISTA", Str_Value = Id_Inspeccion_Lista });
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
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConsultaInspeccionesAvsec(T_GENM_INSPECCION objInspeccion)
        {
            objInspeccion.INSPECTOR_PROGRAMA = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

            List<T_GENM_INSPECCION> l_T_Genm_Inspeccion_Avsec = new T_GENM_INSPECCION_LN().prd_det_inspeccion_avsec(objInspeccion);

            return Json(new { l_T_Genm_Inspeccion_Avsec = l_T_Genm_Inspeccion_Avsec });
        }

        public string GetMimeType(string extension)
        {
            if (extension == null)
                throw new ArgumentNullException("extension");

            if (extension.StartsWith("."))
                extension = extension.Substring(1);

            switch (extension.ToLower())
            {
                #region Big freaking list of mime types
                case "323": return "text/h323";
                case "3g2": return "video/3gpp2";
                case "3gp": return "video/3gpp";
                case "3gp2": return "video/3gpp2";
                case "3gpp": return "video/3gpp";
                case "7z": return "application/x-7z-compressed";
                case "aa": return "audio/audible";
                case "aac": return "audio/aac";
                case "aaf": return "application/octet-stream";
                case "aax": return "audio/vnd.audible.aax";
                case "ac3": return "audio/ac3";
                case "aca": return "application/octet-stream";
                case "accda": return "application/msaccess.addin";
                case "accdb": return "application/msaccess";
                case "accdc": return "application/msaccess.cab";
                case "accde": return "application/msaccess";
                case "accdr": return "application/msaccess.runtime";
                case "accdt": return "application/msaccess";
                case "accdw": return "application/msaccess.webapplication";
                case "accft": return "application/msaccess.ftemplate";
                case "acx": return "application/internet-property-stream";
                case "addin": return "text/xml";
                case "ade": return "application/msaccess";
                case "adobebridge": return "application/x-bridge-url";
                case "adp": return "application/msaccess";
                case "adt": return "audio/vnd.dlna.adts";
                case "adts": return "audio/aac";
                case "afm": return "application/octet-stream";
                case "ai": return "application/postscript";
                case "aif": return "audio/x-aiff";
                case "aifc": return "audio/aiff";
                case "aiff": return "audio/aiff";
                case "air": return "application/vnd.adobe.air-application-installer-package+zip";
                case "amc": return "application/x-mpeg";
                case "application": return "application/x-ms-application";
                case "art": return "image/x-jg";
                case "asa": return "application/xml";
                case "asax": return "application/xml";
                case "ascx": return "application/xml";
                case "asd": return "application/octet-stream";
                case "asf": return "video/x-ms-asf";
                case "ashx": return "application/xml";
                case "asi": return "application/octet-stream";
                case "asm": return "text/plain";
                case "asmx": return "application/xml";
                case "aspx": return "application/xml";
                case "asr": return "video/x-ms-asf";
                case "asx": return "video/x-ms-asf";
                case "atom": return "application/atom+xml";
                case "au": return "audio/basic";
                case "avi": return "video/x-msvideo";
                case "axs": return "application/olescript";
                case "bas": return "text/plain";
                case "bcpio": return "application/x-bcpio";
                case "bin": return "application/octet-stream";
                case "bmp": return "image/bmp";
                case "c": return "text/plain";
                case "cab": return "application/octet-stream";
                case "caf": return "audio/x-caf";
                case "calx": return "application/vnd.ms-office.calx";
                case "cat": return "application/vnd.ms-pki.seccat";
                case "cc": return "text/plain";
                case "cd": return "text/plain";
                case "cdda": return "audio/aiff";
                case "cdf": return "application/x-cdf";
                case "cer": return "application/x-x509-ca-cert";
                case "chm": return "application/octet-stream";
                case "class": return "application/x-java-applet";
                case "clp": return "application/x-msclip";
                case "cmx": return "image/x-cmx";
                case "cnf": return "text/plain";
                case "cod": return "image/cis-cod";
                case "config": return "application/xml";
                case "contact": return "text/x-ms-contact";
                case "coverage": return "application/xml";
                case "cpio": return "application/x-cpio";
                case "cpp": return "text/plain";
                case "crd": return "application/x-mscardfile";
                case "crl": return "application/pkix-crl";
                case "crt": return "application/x-x509-ca-cert";
                case "cs": return "text/plain";
                case "csdproj": return "text/plain";
                case "csh": return "application/x-csh";
                case "csproj": return "text/plain";
                case "css": return "text/css";
                case "csv": return "text/csv";
                case "cur": return "application/octet-stream";
                case "cxx": return "text/plain";
                case "dat": return "application/octet-stream";
                case "datasource": return "application/xml";
                case "dbproj": return "text/plain";
                case "dcr": return "application/x-director";
                case "def": return "text/plain";
                case "deploy": return "application/octet-stream";
                case "der": return "application/x-x509-ca-cert";
                case "dgml": return "application/xml";
                case "dib": return "image/bmp";
                case "dif": return "video/x-dv";
                case "dir": return "application/x-director";
                case "disco": return "text/xml";
                case "dll": return "application/x-msdownload";
                case "dll.config": return "text/xml";
                case "dlm": return "text/dlm";
                case "doc": return "application/msword";
                case "docm": return "application/vnd.ms-word.document.macroenabled.12";
                case "docx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                case "dot": return "application/msword";
                case "dotm": return "application/vnd.ms-word.template.macroenabled.12";
                case "dotx": return "application/vnd.openxmlformats-officedocument.wordprocessingml.template";
                case "dsp": return "application/octet-stream";
                case "dsw": return "text/plain";
                case "dtd": return "text/xml";
                case "dtsconfig": return "text/xml";
                case "dv": return "video/x-dv";
                case "dvi": return "application/x-dvi";
                case "dwf": return "drawing/x-dwf";
                case "dwp": return "application/octet-stream";
                case "dxr": return "application/x-director";
                case "eml": return "message/rfc822";
                case "emz": return "application/octet-stream";
                case "eot": return "application/octet-stream";
                case "eps": return "application/postscript";
                case "etl": return "application/etl";
                case "etx": return "text/x-setext";
                case "evy": return "application/envoy";
                case "exe": return "application/octet-stream";
                case "exe.config": return "text/xml";
                case "fdf": return "application/vnd.fdf";
                case "fif": return "application/fractals";
                case "filters": return "application/xml";
                case "fla": return "application/octet-stream";
                case "flr": return "x-world/x-vrml";
                case "flv": return "video/x-flv";
                case "fsscript": return "application/fsharp-script";
                case "fsx": return "application/fsharp-script";
                case "generictest": return "application/xml";
                case "gif": return "image/gif";
                case "group": return "text/x-ms-group";
                case "gsm": return "audio/x-gsm";
                case "gtar": return "application/x-gtar";
                case "gz": return "application/x-gzip";
                case "h": return "text/plain";
                case "hdf": return "application/x-hdf";
                case "hdml": return "text/x-hdml";
                case "hhc": return "application/x-oleobject";
                case "hhk": return "application/octet-stream";
                case "hhp": return "application/octet-stream";
                case "hlp": return "application/winhlp";
                case "hpp": return "text/plain";
                case "hqx": return "application/mac-binhex40";
                case "hta": return "application/hta";
                case "htc": return "text/x-component";
                case "htm": return "text/html";
                case "html": return "text/html";
                case "htt": return "text/webviewhtml";
                case "hxa": return "application/xml";
                case "hxc": return "application/xml";
                case "hxd": return "application/octet-stream";
                case "hxe": return "application/xml";
                case "hxf": return "application/xml";
                case "hxh": return "application/octet-stream";
                case "hxi": return "application/octet-stream";
                case "hxk": return "application/xml";
                case "hxq": return "application/octet-stream";
                case "hxr": return "application/octet-stream";
                case "hxs": return "application/octet-stream";
                case "hxt": return "text/html";
                case "hxv": return "application/xml";
                case "hxw": return "application/octet-stream";
                case "hxx": return "text/plain";
                case "i": return "text/plain";
                case "ico": return "image/x-icon";
                case "ics": return "application/octet-stream";
                case "idl": return "text/plain";
                case "ief": return "image/ief";
                case "iii": return "application/x-iphone";
                case "inc": return "text/plain";
                case "inf": return "application/octet-stream";
                case "inl": return "text/plain";
                case "ins": return "application/x-internet-signup";
                case "ipa": return "application/x-itunes-ipa";
                case "ipg": return "application/x-itunes-ipg";
                case "ipproj": return "text/plain";
                case "ipsw": return "application/x-itunes-ipsw";
                case "iqy": return "text/x-ms-iqy";
                case "isp": return "application/x-internet-signup";
                case "ite": return "application/x-itunes-ite";
                case "itlp": return "application/x-itunes-itlp";
                case "itms": return "application/x-itunes-itms";
                case "itpc": return "application/x-itunes-itpc";
                case "ivf": return "video/x-ivf";
                case "jar": return "application/java-archive";
                case "java": return "application/octet-stream";
                case "jck": return "application/liquidmotion";
                case "jcz": return "application/liquidmotion";
                case "jfif": return "image/pjpeg";
                case "jnlp": return "application/x-java-jnlp-file";
                case "jpb": return "application/octet-stream";
                case "jpe": return "image/jpeg";
                case "jpeg": return "image/jpeg";
                case "jpg": return "image/jpeg";
                case "js": return "application/x-javascript";
                case "jsx": return "text/jscript";
                case "jsxbin": return "text/plain";
                case "latex": return "application/x-latex";
                case "library-ms": return "application/windows-library+xml";
                case "lit": return "application/x-ms-reader";
                case "loadtest": return "application/xml";
                case "lpk": return "application/octet-stream";
                case "lsf": return "video/x-la-asf";
                case "lst": return "text/plain";
                case "lsx": return "video/x-la-asf";
                case "lzh": return "application/octet-stream";
                case "m13": return "application/x-msmediaview";
                case "m14": return "application/x-msmediaview";
                case "m1v": return "video/mpeg";
                case "m2t": return "video/vnd.dlna.mpeg-tts";
                case "m2ts": return "video/vnd.dlna.mpeg-tts";
                case "m2v": return "video/mpeg";
                case "m3u": return "audio/x-mpegurl";
                case "m3u8": return "audio/x-mpegurl";
                case "m4a": return "audio/m4a";
                case "m4b": return "audio/m4b";
                case "m4p": return "audio/m4p";
                case "m4r": return "audio/x-m4r";
                case "m4v": return "video/x-m4v";
                case "mac": return "image/x-macpaint";
                case "mak": return "text/plain";
                case "man": return "application/x-troff-man";
                case "manifest": return "application/x-ms-manifest";
                case "map": return "text/plain";
                case "master": return "application/xml";
                case "mda": return "application/msaccess";
                case "mdb": return "application/x-msaccess";
                case "mde": return "application/msaccess";
                case "mdp": return "application/octet-stream";
                case "me": return "application/x-troff-me";
                case "mfp": return "application/x-shockwave-flash";
                case "mht": return "message/rfc822";
                case "mhtml": return "message/rfc822";
                case "mid": return "audio/mid";
                case "midi": return "audio/mid";
                case "mix": return "application/octet-stream";
                case "mk": return "text/plain";
                case "mmf": return "application/x-smaf";
                case "mno": return "text/xml";
                case "mny": return "application/x-msmoney";
                case "mod": return "video/mpeg";
                case "mov": return "video/quicktime";
                case "movie": return "video/x-sgi-movie";
                case "mp2": return "video/mpeg";
                case "mp2v": return "video/mpeg";
                case "mp3": return "audio/mpeg";
                case "mp4": return "video/mp4";
                case "mp4v": return "video/mp4";
                case "mpa": return "video/mpeg";
                case "mpe": return "video/mpeg";
                case "mpeg": return "video/mpeg";
                case "mpf": return "application/vnd.ms-mediapackage";
                case "mpg": return "video/mpeg";
                case "mpp": return "application/vnd.ms-project";
                case "mpv2": return "video/mpeg";
                case "mqv": return "video/quicktime";
                case "ms": return "application/x-troff-ms";
                case "msi": return "application/octet-stream";
                case "mso": return "application/octet-stream";
                case "mts": return "video/vnd.dlna.mpeg-tts";
                case "mtx": return "application/xml";
                case "mvb": return "application/x-msmediaview";
                case "mvc": return "application/x-miva-compiled";
                case "mxp": return "application/x-mmxp";
                case "nc": return "application/x-netcdf";
                case "nsc": return "video/x-ms-asf";
                case "nws": return "message/rfc822";
                case "ocx": return "application/octet-stream";
                case "oda": return "application/oda";
                case "odc": return "text/x-ms-odc";
                case "odh": return "text/plain";
                case "odl": return "text/plain";
                case "odp": return "application/vnd.oasis.opendocument.presentation";
                case "ods": return "application/oleobject";
                case "odt": return "application/vnd.oasis.opendocument.text";
                case "one": return "application/onenote";
                case "onea": return "application/onenote";
                case "onepkg": return "application/onenote";
                case "onetmp": return "application/onenote";
                case "onetoc": return "application/onenote";
                case "onetoc2": return "application/onenote";
                case "orderedtest": return "application/xml";
                case "osdx": return "application/opensearchdescription+xml";
                case "p10": return "application/pkcs10";
                case "p12": return "application/x-pkcs12";
                case "p7b": return "application/x-pkcs7-certificates";
                case "p7c": return "application/pkcs7-mime";
                case "p7m": return "application/pkcs7-mime";
                case "p7r": return "application/x-pkcs7-certreqresp";
                case "p7s": return "application/pkcs7-signature";
                case "pbm": return "image/x-portable-bitmap";
                case "pcast": return "application/x-podcast";
                case "pct": return "image/pict";
                case "pcx": return "application/octet-stream";
                case "pcz": return "application/octet-stream";
                case "pdf": return "application/pdf";
                case "pfb": return "application/octet-stream";
                case "pfm": return "application/octet-stream";
                case "pfx": return "application/x-pkcs12";
                case "pgm": return "image/x-portable-graymap";
                case "pic": return "image/pict";
                case "pict": return "image/pict";
                case "pkgdef": return "text/plain";
                case "pkgundef": return "text/plain";
                case "pko": return "application/vnd.ms-pki.pko";
                case "pls": return "audio/scpls";
                case "pma": return "application/x-perfmon";
                case "pmc": return "application/x-perfmon";
                case "pml": return "application/x-perfmon";
                case "pmr": return "application/x-perfmon";
                case "pmw": return "application/x-perfmon";
                case "png": return "image/png";
                case "pnm": return "image/x-portable-anymap";
                case "pnt": return "image/x-macpaint";
                case "pntg": return "image/x-macpaint";
                case "pnz": return "image/png";
                case "pot": return "application/vnd.ms-powerpoint";
                case "potm": return "application/vnd.ms-powerpoint.template.macroenabled.12";
                case "potx": return "application/vnd.openxmlformats-officedocument.presentationml.template";
                case "ppa": return "application/vnd.ms-powerpoint";
                case "ppam": return "application/vnd.ms-powerpoint.addin.macroenabled.12";
                case "ppm": return "image/x-portable-pixmap";
                case "pps": return "application/vnd.ms-powerpoint";
                case "ppsm": return "application/vnd.ms-powerpoint.slideshow.macroenabled.12";
                case "ppsx": return "application/vnd.openxmlformats-officedocument.presentationml.slideshow";
                case "ppt": return "application/vnd.ms-powerpoint";
                case "pptm": return "application/vnd.ms-powerpoint.presentation.macroenabled.12";
                case "pptx": return "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                case "prf": return "application/pics-rules";
                case "prm": return "application/octet-stream";
                case "prx": return "application/octet-stream";
                case "ps": return "application/postscript";
                case "psc1": return "application/powershell";
                case "psd": return "application/octet-stream";
                case "psess": return "application/xml";
                case "psm": return "application/octet-stream";
                case "psp": return "application/octet-stream";
                case "pub": return "application/x-mspublisher";
                case "pwz": return "application/vnd.ms-powerpoint";
                case "qht": return "text/x-html-insertion";
                case "qhtm": return "text/x-html-insertion";
                case "qt": return "video/quicktime";
                case "qti": return "image/x-quicktime";
                case "qtif": return "image/x-quicktime";
                case "qtl": return "application/x-quicktimeplayer";
                case "qxd": return "application/octet-stream";
                case "ra": return "audio/x-pn-realaudio";
                case "ram": return "audio/x-pn-realaudio";
                case "rar": return "application/octet-stream";
                case "ras": return "image/x-cmu-raster";
                case "rat": return "application/rat-file";
                case "rc": return "text/plain";
                case "rc2": return "text/plain";
                case "rct": return "text/plain";
                case "rdlc": return "application/xml";
                case "resx": return "application/xml";
                case "rf": return "image/vnd.rn-realflash";
                case "rgb": return "image/x-rgb";
                case "rgs": return "text/plain";
                case "rm": return "application/vnd.rn-realmedia";
                case "rmi": return "audio/mid";
                case "rmp": return "application/vnd.rn-rn_music_package";
                case "roff": return "application/x-troff";
                case "rpm": return "audio/x-pn-realaudio-plugin";
                case "rqy": return "text/x-ms-rqy";
                case "rtf": return "application/rtf";
                case "rtx": return "text/richtext";
                case "ruleset": return "application/xml";
                case "s": return "text/plain";
                case "safariextz": return "application/x-safari-safariextz";
                case "scd": return "application/x-msschedule";
                case "sct": return "text/scriptlet";
                case "sd2": return "audio/x-sd2";
                case "sdp": return "application/sdp";
                case "sea": return "application/octet-stream";
                case "searchconnector-ms": return "application/windows-search-connector+xml";
                case "setpay": return "application/set-payment-initiation";
                case "setreg": return "application/set-registration-initiation";
                case "settings": return "application/xml";
                case "sgimb": return "application/x-sgimb";
                case "sgml": return "text/sgml";
                case "sh": return "application/x-sh";
                case "shar": return "application/x-shar";
                case "shtml": return "text/html";
                case "sit": return "application/x-stuffit";
                case "sitemap": return "application/xml";
                case "skin": return "application/xml";
                case "sldm": return "application/vnd.ms-powerpoint.slide.macroenabled.12";
                case "sldx": return "application/vnd.openxmlformats-officedocument.presentationml.slide";
                case "slk": return "application/vnd.ms-excel";
                case "sln": return "text/plain";
                case "slupkg-ms": return "application/x-ms-license";
                case "smd": return "audio/x-smd";
                case "smi": return "application/octet-stream";
                case "smx": return "audio/x-smd";
                case "smz": return "audio/x-smd";
                case "snd": return "audio/basic";
                case "snippet": return "application/xml";
                case "snp": return "application/octet-stream";
                case "sol": return "text/plain";
                case "sor": return "text/plain";
                case "spc": return "application/x-pkcs7-certificates";
                case "spl": return "application/futuresplash";
                case "src": return "application/x-wais-source";
                case "srf": return "text/plain";
                case "ssisdeploymentmanifest": return "text/xml";
                case "ssm": return "application/streamingmedia";
                case "sst": return "application/vnd.ms-pki.certstore";
                case "stl": return "application/vnd.ms-pki.stl";
                case "sv4cpio": return "application/x-sv4cpio";
                case "sv4crc": return "application/x-sv4crc";
                case "svc": return "application/xml";
                case "swf": return "application/x-shockwave-flash";
                case "t": return "application/x-troff";
                case "tar": return "application/x-tar";
                case "tcl": return "application/x-tcl";
                case "testrunconfig": return "application/xml";
                case "testsettings": return "application/xml";
                case "tex": return "application/x-tex";
                case "texi": return "application/x-texinfo";
                case "texinfo": return "application/x-texinfo";
                case "tgz": return "application/x-compressed";
                case "thmx": return "application/vnd.ms-officetheme";
                case "thn": return "application/octet-stream";
                case "tif": return "image/tiff";
                case "tiff": return "image/tiff";
                case "tlh": return "text/plain";
                case "tli": return "text/plain";
                case "toc": return "application/octet-stream";
                case "tr": return "application/x-troff";
                case "trm": return "application/x-msterminal";
                case "trx": return "application/xml";
                case "ts": return "video/vnd.dlna.mpeg-tts";
                case "tsv": return "text/tab-separated-values";
                case "ttf": return "application/octet-stream";
                case "tts": return "video/vnd.dlna.mpeg-tts";
                case "txt": return "text/plain";
                case "u32": return "application/octet-stream";
                case "uls": return "text/iuls";
                case "user": return "text/plain";
                case "ustar": return "application/x-ustar";
                case "vb": return "text/plain";
                case "vbdproj": return "text/plain";
                case "vbk": return "video/mpeg";
                case "vbproj": return "text/plain";
                case "vbs": return "text/vbscript";
                case "vcf": return "text/x-vcard";
                case "vcproj": return "application/xml";
                case "vcs": return "text/plain";
                case "vcxproj": return "application/xml";
                case "vddproj": return "text/plain";
                case "vdp": return "text/plain";
                case "vdproj": return "text/plain";
                case "vdx": return "application/vnd.ms-visio.viewer";
                case "vml": return "text/xml";
                case "vscontent": return "application/xml";
                case "vsct": return "text/xml";
                case "vsd": return "application/vnd.visio";
                case "vsi": return "application/ms-vsi";
                case "vsix": return "application/vsix";
                case "vsixlangpack": return "text/xml";
                case "vsixmanifest": return "text/xml";
                case "vsmdi": return "application/xml";
                case "vspscc": return "text/plain";
                case "vss": return "application/vnd.visio";
                case "vsscc": return "text/plain";
                case "vssettings": return "text/xml";
                case "vssscc": return "text/plain";
                case "vst": return "application/vnd.visio";
                case "vstemplate": return "text/xml";
                case "vsto": return "application/x-ms-vsto";
                case "vsw": return "application/vnd.visio";
                case "vsx": return "application/vnd.visio";
                case "vtx": return "application/vnd.visio";
                case "wav": return "audio/wav";
                case "wave": return "audio/wav";
                case "wax": return "audio/x-ms-wax";
                case "wbk": return "application/msword";
                case "wbmp": return "image/vnd.wap.wbmp";
                case "wcm": return "application/vnd.ms-works";
                case "wdb": return "application/vnd.ms-works";
                case "wdp": return "image/vnd.ms-photo";
                case "webarchive": return "application/x-safari-webarchive";
                case "webtest": return "application/xml";
                case "wiq": return "application/xml";
                case "wiz": return "application/msword";
                case "wks": return "application/vnd.ms-works";
                case "wlmp": return "application/wlmoviemaker";
                case "wlpginstall": return "application/x-wlpg-detect";
                case "wlpginstall3": return "application/x-wlpg3-detect";
                case "wm": return "video/x-ms-wm";
                case "wma": return "audio/x-ms-wma";
                case "wmd": return "application/x-ms-wmd";
                case "wmf": return "application/x-msmetafile";
                case "wml": return "text/vnd.wap.wml";
                case "wmlc": return "application/vnd.wap.wmlc";
                case "wmls": return "text/vnd.wap.wmlscript";
                case "wmlsc": return "application/vnd.wap.wmlscriptc";
                case "wmp": return "video/x-ms-wmp";
                case "wmv": return "video/x-ms-wmv";
                case "wmx": return "video/x-ms-wmx";
                case "wmz": return "application/x-ms-wmz";
                case "wpl": return "application/vnd.ms-wpl";
                case "wps": return "application/vnd.ms-works";
                case "wri": return "application/x-mswrite";
                case "wrl": return "x-world/x-vrml";
                case "wrz": return "x-world/x-vrml";
                case "wsc": return "text/scriptlet";
                case "wsdl": return "text/xml";
                case "wvx": return "video/x-ms-wvx";
                case "x": return "application/directx";
                case "xaf": return "x-world/x-vrml";
                case "xaml": return "application/xaml+xml";
                case "xap": return "application/x-silverlight-app";
                case "xbap": return "application/x-ms-xbap";
                case "xbm": return "image/x-xbitmap";
                case "xdr": return "text/plain";
                case "xht": return "application/xhtml+xml";
                case "xhtml": return "application/xhtml+xml";
                case "xla": return "application/vnd.ms-excel";
                case "xlam": return "application/vnd.ms-excel.addin.macroenabled.12";
                case "xlc": return "application/vnd.ms-excel";
                case "xld": return "application/vnd.ms-excel";
                case "xlk": return "application/vnd.ms-excel";
                case "xll": return "application/vnd.ms-excel";
                case "xlm": return "application/vnd.ms-excel";
                case "xls": return "application/vnd.ms-excel";
                case "xlsb": return "application/vnd.ms-excel.sheet.binary.macroenabled.12";
                case "xlsm": return "application/vnd.ms-excel.sheet.macroenabled.12";
                case "xlsx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                case "xlt": return "application/vnd.ms-excel";
                case "xltm": return "application/vnd.ms-excel.template.macroenabled.12";
                case "xltx": return "application/vnd.openxmlformats-officedocument.spreadsheetml.template";
                case "xlw": return "application/vnd.ms-excel";
                case "xml": return "text/xml";
                case "xmta": return "application/xml";
                case "xof": return "x-world/x-vrml";
                case "xoml": return "text/plain";
                case "xpm": return "image/x-xpixmap";
                case "xps": return "application/vnd.ms-xpsdocument";
                case "xrm-ms": return "text/xml";
                case "xsc": return "application/xml";
                case "xsd": return "text/xml";
                case "xsf": return "text/xml";
                case "xsl": return "text/xml";
                case "xslt": return "text/xml";
                case "xsn": return "application/octet-stream";
                case "xss": return "application/xml";
                case "xtp": return "application/octet-stream";
                case "xwd": return "image/x-xwindowdump";
                case "z": return "application/x-compress";
                case "zip": return "application/x-zip-compressed";
                #endregion
                default: return "application/octet-stream";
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
                else if (response.ListaConsulta.coResultado == "1003")
                {
                    error = "Se ha alcanzado el límite de consultas permitidas por día. Por favor ingrese los datos manualmente.";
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

        [UserSystem]
        public bool SaveWordOficio_AIROPS_2017(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(Id_Oficio_Inspeccion);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));



                    DataTable datatable = new DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA)
                    {
                        int splitcant = 0;
                        foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                        {
                            splitcant = splitcant + 1;
                            if (splitcant == 1)
                            {
                                datatable.Rows.Add
                                (
                                    objDiscrepancia.NUM_ORDEN + ".",
                                    obj

                                );
                            }
                            else
                            {
                                datatable.Rows.Add
                                (
                                    "",
                                    obj

                                );
                            }


                        }

                        datatable.Rows.Add
                        (
                            "",
                            objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                        );
                    }

                    Table t = document.Tables[0];


                    Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;

                    table.SetColumnWidth(0, 425.0);
                    table.SetColumnWidth(1, 8477.0);

                    for (int row = 0; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 28.4;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 577.0;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                        }
                    }

                    t.Remove();

                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Aeronavegavilidad)
                        {
                            if (oficio_inspeccion.ID_CARGO_OFICIO == (int)EnumCargoTrabajador.Id_Cargo_IPM)
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("AIR").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            else
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("AIR").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }

                        }
                        else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.Operaciones)
                        {
                            if (oficio_inspeccion.ID_CARGO_OFICIO == (int)EnumCargoTrabajador.Id_Cargo_IPO)
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }
                            else
                            {
                                copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("OPS").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("IPO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                                copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            }

                        }
                        else
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }

                        document.AddCustomProperty(new CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new CustomProperty("_DES_CARGO_INS_FIRMA", oficio_inspeccion.DES_CARG_INSPEC));
                        document.AddCustomProperty(new CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new CustomProperty("_DES_CARGO_INS_FIRMA", ""));
                        document.AddCustomProperty(new CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                                                            //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.


                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool SaveOficioNavAerea_2017(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, out string message)
        {
            try
            {
                string cod_oficio = "";
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosAirOpe1"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(Id_Oficio_Inspeccion);

                cod_oficio = CShrapEncryption.DecryptString(Id_Oficio_Inspeccion.Trim(), VariablesWeb.AuthKey);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Programa de Vigilancia – Navegación Aérea"));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DEPENDENCIA", oficio_inspeccion.DEPENDENCIA));


                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));

                    document.AddCustomProperty(new Novacode.CustomProperty("_PARRAFO_1", oficio_inspeccion.PARRAFO_1));

                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    System.Data.DataTable datatable = new System.Data.DataTable();

                    datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                    foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA)
                    {
                        int splitcant = 0;
                        foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                        {
                            splitcant = splitcant + 1;
                            if (splitcant == 1)
                            {
                                datatable.Rows.Add
                                (
                                    objDiscrepancia.NUM_ORDEN + ".",
                                    obj

                                );
                            }
                            else
                            {
                                datatable.Rows.Add
                                (
                                    "",
                                    obj

                                );
                            }


                        }

                        datatable.Rows.Add
                        (
                            "",
                            objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO
                        );
                        datatable.Rows.Add
                        (
                            "",
                            ""
                        );
                    }

                    Novacode.Table t = document.Tables[0];


                    Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count + 1, datatable.Columns.Count);

                    table.Design = t.Design;

                    table.AutoFit = AutoFit.ColumnWidth;

                    table.SetColumnWidth(0, 422.0);
                    table.SetColumnWidth(1, 8362.0);

                    table.SetTableCellMargin(TableCellMarginType.left, 0);
                    table.SetTableCellMargin(TableCellMarginType.right, 0);

                    table.Rows[0].Cells[0].Paragraphs.First().Append(oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).Bold();
                    table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                    table.Rows[0].Cells[0].Width = 585.6;
                    table.Rows[0].Height = 21.333333333333332;
                    table.Rows[0].MinHeight = 21.333333333333332;
                    table.Rows[0].MergeCells(0, 1);

                    for (int row = 1; row < table.RowCount; row++)
                    {
                        for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                        {
                            if (cell == 0)
                            {
                                table.Rows[row].Cells[cell].Width = 28.133333333333333;
                                table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                            }
                            else
                            {
                                table.Rows[row].Cells[cell].Width = 557.4666666666667;
                                table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                            }

                            table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row - 1].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                        }
                    }


                    t.Remove();

                    Novacode.Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        copia.AppendLine("CTNAV").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        name_reporte = "_OPERADOR";
                    }

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                                                            //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.


                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", cod_oficio + "_" + oficio_inspeccion.REFERENCIA_5 + name_reporte));


                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool SaveWordOficioAvsec_2018(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosBase"];

                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;



                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(Id_Oficio_Inspeccion);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Archivo + ".docx";


                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));


                    int cont_tabla = -1;

                    foreach (var objTipoInspeccion in oficio_inspeccion.l_GENM_TIPO_INSPECCION)
                    {
                        cont_tabla = cont_tabla + 1;

                        System.Data.DataTable datatable = new System.Data.DataTable();

                        datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                        foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_TIPO_INSP_AVSEC == objTipoInspeccion.ID_TIPO_INSPECCION).ToList())
                        {
                            int splitcant = 0;
                            foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                            {
                                splitcant = splitcant + 1;
                                if (splitcant == 1)
                                {
                                    datatable.Rows.Add
                                    (
                                        objDiscrepancia.NUM_ORDEN + ".",
                                        obj

                                    );
                                }
                                else
                                {
                                    datatable.Rows.Add
                                    (
                                        "",
                                        obj

                                    );
                                }


                            }
                            /*
                            datatable.Rows.Add
                            (
                                objDiscrepancia.NUM_ORDEN + ".",
                                objDiscrepancia.OBSERVACION_DISC

                            );
                             * */
                            datatable.Rows.Add
                            (
                                "",
                                objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                            );
                            /*datatable.Rows.Add
                            (
                                "",
                                "Fecha Vencimiento: " + objDiscrepancia.XFECHA_VENCIMIENTO + "."

                            );*/
                            datatable.Rows.Add
                            (
                                "",
                                ""

                            );

                        }

                        Novacode.Table t = document.Tables[0];

                        Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count + 1, datatable.Columns.Count);
                        table.Design = t.Design;
                        table.AutoFit = AutoFit.ColumnWidth;

                        table.SetColumnWidth(0, 422.0);
                        table.SetColumnWidth(1, 8362.0);

                        table.SetTableCellMargin(TableCellMarginType.left, 0);
                        table.SetTableCellMargin(TableCellMarginType.right, 0);

                        table.Rows[0].Cells[0].Paragraphs.First().Append(objTipoInspeccion.DESCRIPCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).Bold();
                        table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                        table.Rows[0].Cells[0].Width = 585.6;
                        table.Rows[0].Height = 21.333333333333332;
                        table.Rows[0].MinHeight = 21.333333333333332;
                        table.Rows[0].MergeCells(0, 1);



                        for (int row = 1; row < table.RowCount; row++)
                        {
                            for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                            {
                                if (cell == 0)
                                {

                                    table.Rows[row].Cells[cell].Width = 28.133333333333333;
                                    table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                }
                                else
                                {

                                    table.Rows[row].Cells[cell].Width = 557.4666666666667;
                                    table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                }

                                table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row - 1].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                            }
                        }
                        if (cont_tabla == 0)
                        {
                            t.Remove();

                        }

                    }

                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.ABREV_NOMBRE));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", oficio_inspeccion.COPIA));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", oficio_inspeccion.ABREV_COORDI));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", oficio_inspeccion.REFERENCIA_6));



                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_COPIA", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_COORDI", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ARCHIVO", ""));
                        name_reporte = "_OPERADOR";
                    }

                    Paragraph copia = document.InsertParagraph();


                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + Id_Oficio_Inspeccion;
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                                                            //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.

                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));

                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public bool SaveWordOficioBase_2018(string Id_Oficio_Inspeccion, int TIPO_REPORTE, bool Id_Flg_Base, int Id_Tipo_Insp, out string message)
        {
            try
            {
                string fileName = "";
                string carpeta = "";
                string Tipo_Letra = "Frutiger-Light";

                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

                Carpeta_Coordinacion(Id_Coordinacion_Tecnica, Id_Flg_Base, out carpeta);

                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];

                string carpeta_coord = carpeta;

                string Plantilla_Base = System.Web.Configuration.WebConfigurationManager.AppSettings["ArchivoOficiosBase"];


                string Ruta_Documento_Carga = @"\\" + server
                    + @"\" + carpeta_coord
                    ;

                //Ruta_Documento_Carga = @"D:\AAA";

                T_GENM_OFICIO_INSPECCION oficio_inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_BASE(Id_Oficio_Inspeccion);

                string anio_pv = oficio_inspeccion.XFECHA_OFICIO;
                int tam_var = anio_pv.Length;
                string anio = anio_pv.Substring((tam_var - 4), 4);

                string Ruta_Documento_Carga_Oficio = @"\\" + server
                    + @"\" + carpeta_coord + @"\" + anio;

                if (!System.IO.Directory.Exists(Ruta_Documento_Carga_Oficio))
                {
                    System.IO.Directory.CreateDirectory(Ruta_Documento_Carga_Oficio);
                }

                fileName = Ruta_Documento_Carga + @"\" + Plantilla_Base + ".docx";

                if (!System.IO.File.Exists(fileName))
                {
                    message = "No existe la plantilla para generar el documento de Oficio";
                    return false;
                }
                else
                {

                    var document = DocX.Load(fileName);

                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_DECENIO", oficio_inspeccion.DESC_DECENIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESC_ANIO", oficio_inspeccion.DESC_ANIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_VALIDACION", oficio_inspeccion.VALIDACION));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XFECHA_OFICIO", oficio_inspeccion.XFECHA_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_SIGLAS_OFICIO", oficio_inspeccion.SIGLAS_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_ACRONIMO", oficio_inspeccion.DESCRIPCION_ACRONIMO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_NOMBRE_COMPLETO_CONTACTO", oficio_inspeccion.NOMBRE_COMPLETO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_CARGO_CONTACTO", oficio_inspeccion.DESCRIPCION_CARGO_CONTACTO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_RAZON_SOCIAL", oficio_inspeccion.RAZON_SOCIAL));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DIRECCION_OFICIO", oficio_inspeccion.DIRECCION_OFICIO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_DESCRIPCION_TIPO_INSPECCION", "Inspección " + oficio_inspeccion.DESCRIPCION_TIPO_INSPECCION));
                    if (oficio_inspeccion.NUMERO_OFICIO_REFERENCIA.Trim().Equals(string.Empty))
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", oficio_inspeccion.XREFERENCIA));
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_XREFERENCIA", "Oficio: " + oficio_inspeccion.NUMERO_OFICIO_REFERENCIA));
                    }
                    document.AddCustomProperty(new Novacode.CustomProperty("_CUERPO", oficio_inspeccion.CUERPO));


                    int Id_Tipo_Inspeccion = Id_Tipo_Insp;

                    if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                    {

                        int cont_tabla = -1;

                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {
                            cont_tabla = cont_tabla + 1;

                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {

                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN + ".",
                                            obj

                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            obj

                                        );
                                    }


                                }

                                datatable.Rows.Add
                                (
                                    "",
                                    objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                                );
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );

                            }

                            Novacode.Table t = document.Tables[0];

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count + 1, datatable.Columns.Count);
                            table.Design = t.Design;
                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 562.0);
                            table.SetColumnWidth(1, 8222.0);

                            table.SetTableCellMargin(TableCellMarginType.left, 0);
                            table.SetTableCellMargin(TableCellMarginType.right, 0);

                            table.Rows[0].Cells[0].Paragraphs.First().Append(objCoordTecnica.DESCRIPCION).Font(new FontFamily(Tipo_Letra)).FontSize(11).UnderlineStyle(UnderlineStyle.singleLine).Bold();
                            table.Rows[0].Cells[0].Paragraphs.First().Alignment = Alignment.both;
                            table.Rows[0].Cells[0].Width = 585.6;
                            table.Rows[0].Height = 21.333333333333332;
                            table.Rows[0].MinHeight = 21.333333333333332;
                            table.Rows[0].MergeCells(0, 1);



                            for (int row = 1; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    if (cell == 0)
                                    {

                                        table.Rows[row].Cells[cell].Width = 37.466666666666669;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else
                                    {

                                        table.Rows[row].Cells[cell].Width = 548.13333333333333;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row - 1].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                }
                            }
                            if (cont_tabla == 0)
                            {
                                t.Remove();

                            }

                        }


                    }
                    else
                    {

                        foreach (var objCoordTecnica in oficio_inspeccion.l_GENM_COORDINACION_TECNICA)
                        {

                            System.Data.DataTable datatable = new System.Data.DataTable();

                            datatable.Columns.AddRange(new DataColumn[] { new DataColumn("Item"), new DataColumn("Detalle") });

                            foreach (var objDiscrepancia in oficio_inspeccion.l_GENM_DISCREPANCIA.Where(p => p.ID_COORDINACION_TECNICA == objCoordTecnica.ID_COORDINACION_TECNICA).ToList())
                            {
                                int splitcant = 0;
                                foreach (var obj in objDiscrepancia.OBSERVACION_DISC.Split('\n'))
                                {
                                    splitcant = splitcant + 1;
                                    if (splitcant == 1)
                                    {
                                        datatable.Rows.Add
                                        (
                                            objDiscrepancia.NUM_ORDEN + ".",
                                            obj

                                        );
                                    }
                                    else
                                    {
                                        datatable.Rows.Add
                                        (
                                            "",
                                            obj

                                        );
                                    }


                                }

                                datatable.Rows.Add
                                (
                                    "",
                                    objDiscrepancia.DESCRIPCION_NORMA + ": " + objDiscrepancia.DOCUMENTO_SUSTENTO

                                );
                                datatable.Rows.Add
                                (
                                    "",
                                    ""

                                );

                            }

                            Novacode.Table t = document.Tables[0];

                            Novacode.Table table = t.InsertTableAfterSelf(datatable.Rows.Count, datatable.Columns.Count);

                            table.AutoFit = AutoFit.ColumnWidth;

                            table.SetColumnWidth(0, 425.0);
                            table.SetColumnWidth(1, 8477.0);

                            for (int row = 0; row < table.RowCount; row++)
                            {
                                for (int cell = 0; cell < table.Rows[row].Cells.Count; cell++)
                                {
                                    if (cell == 0)
                                    {
                                        table.Rows[row].Cells[cell].Width = 28.4;
                                        table.Rows[row].Paragraphs[0].Alignment = Alignment.left;
                                    }
                                    else
                                    {
                                        table.Rows[row].Cells[cell].Width = 567.0;
                                        table.Rows[row].Paragraphs[1].Alignment = Alignment.both;
                                    }

                                    table.Rows[row].Cells[cell].Paragraphs.First().Append(datatable.Rows[row].ItemArray[cell].ToString()).Font(new FontFamily(Tipo_Letra)).FontSize(11);

                                }
                            }


                            t.Remove();


                        }

                    }




                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_1", oficio_inspeccion.CONCLUSION_1));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_2", oficio_inspeccion.CONCLUSION_2));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CONCLUSION_3", oficio_inspeccion.CONCLUSION_3));
                    document.AddCustomProperty(new Novacode.CustomProperty("_XNOMBRECOMPLETO", oficio_inspeccion.XNOMBRECOMPLETO));
                    document.AddCustomProperty(new Novacode.CustomProperty("_CARGO_FIRMA_2", oficio_inspeccion.CARGO_FIRMA_2));

                    Novacode.Paragraph copia = document.InsertParagraph();

                    string name_reporte = "";
                    if (TIPO_REPORTE == 1)
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", oficio_inspeccion.l_GENM_TIPO_INSPECCION[0].XID_COORDITECGIRO_TIPINSPEC));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", oficio_inspeccion.ABREV_FECHA));

                        if (Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionBase || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac || Id_Tipo_Inspeccion == (int)EnumTipoInspeccion.IdInspeccionCiac2)
                        {

                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTA").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPO").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }
                        else
                        {
                            copia.Append("Cc:").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("CTA").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("IPM").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                            copia.AppendLine("Archivo").Font(new FontFamily(Tipo_Letra)).FontSize(8);
                        }

                        name_reporte = "_ARCHIVO";
                    }
                    else
                    {
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_NOMBRE", ""));
                        document.AddCustomProperty(new Novacode.CustomProperty("_ABREV_FECHA", ""));
                        name_reporte = "_OPERADOR";
                    }

                    //Generar QR
                    //string UrlSoftware = Variables.UrlSoft + "?Index=" + oficio_inspeccion.XID_OFICIO_INSPECCION;
                    string UrlSoftware = Link;
                    byte[] imageBytes = Convert.FromBase64String(GenerateQR.DownloadQR(UrlSoftware));
                    MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);
                    ms.Write(imageBytes, 0, imageBytes.Length);

                    System.Drawing.Image myImg = System.Drawing.Image.FromStream(ms, true);
                    myImg.Save(ms, myImg.RawFormat); // Save your picture in a memory stream.
                    ms.Seek(0, SeekOrigin.Begin);

                    Novacode.Image img = document.AddImage(ms); // Create image.

                    Picture pic1 = img.CreatePicture();     // Create picture.
                                                            //pic1.SetPictureShape(BasicShapes.cube); // Set picture shape (if needed)
                    copia.InsertPicture(pic1, 0); // Insert picture into paragraph.

                    document.SaveAs(string.Format(Ruta_Documento_Carga_Oficio + @"\{0}.docx", oficio_inspeccion.REFERENCIA_5 + name_reporte));

                    message = "";
                }

                return true;

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }
            return false;
        }

        [UserSystem]
        public ActionResult ArchivosListaDSA(string In_Contenido = "", string In_Inspeccion = "")
        {
            T_GEND_ARCHIVO_LISTA_DSA o_Archivo_Lista = null;

            if (!In_Inspeccion.Trim().Equals(string.Empty))
            {
                o_Archivo_Lista = new T_GEND_ARCHIVO_LISTA_DSA();
                o_Archivo_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(In_Contenido);
                o_Archivo_Lista.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Inspeccion.Trim(), VariablesWeb.AuthKey));
            }

            return PartialView("ArchivosListaDSA", o_Archivo_Lista);
        }

        [UserSystemAttribute]
        public JsonResult ConsultaArchivosLista(string In_Contenido, string In_Inspeccion)
        {
            List<T_GEND_ARCHIVO_LISTA_DSA> l_T_Gend_Archivo_Lista = new List<T_GEND_ARCHIVO_LISTA_DSA>();
            if (!In_Inspeccion.Trim().Equals(string.Empty))
            {
                T_GEND_ARCHIVO_LISTA_DSA o_T_Gend_Archivo_Lista = new T_GEND_ARCHIVO_LISTA_DSA();
                o_T_Gend_Archivo_Lista.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(In_Contenido);
                o_T_Gend_Archivo_Lista.ID_INSPECCION_LISTA_DSA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Inspeccion.Trim(), VariablesWeb.AuthKey));

                l_T_Gend_Archivo_Lista = new T_GEND_ARCHIVO_LISTA_DSA_LN().prd_sel_files_lista_dsa(o_T_Gend_Archivo_Lista);
            }

            return Json(new { lista = l_T_Gend_Archivo_Lista });
        }

        [UserSystem]
        [HttpPost]
        public JsonResult SaveFileLista(T_GEND_ARCHIVO_LISTA_DSA o_T_GEND_ARCHIVO_LISTA_DSA)
        {
            o_T_GEND_ARCHIVO_LISTA_DSA.FEC_ACT = DateTime.Now;
            o_T_GEND_ARCHIVO_LISTA_DSA.FEC_REG = DateTime.Now;

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            int cnt = 0;
            try
            {

                if (o_T_GEND_ARCHIVO_LISTA_DSA.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase Archivo in o_T_GEND_ARCHIVO_LISTA_DSA.file_solicitud)
                    {
                        string message = "";
                        string nombre_archivo = "";
                        string ruta = "";
                        if (SaveArchivoListaDSA(Archivo, out message, out nombre_archivo, out ruta))
                        {
                            T_GEND_ARCHIVO_LISTA_DSA o_T_Gend_Archivo_Lista = new T_GEND_ARCHIVO_LISTA_DSA();
                            o_T_Gend_Archivo_Lista.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Archivo_Lista.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Archivo_Lista.FLG_ESTADO = true;
                            o_T_Gend_Archivo_Lista.ARCHIVO = message;
                            o_T_Gend_Archivo_Lista.DESCRIPCION = nombre_archivo;
                            o_T_Gend_Archivo_Lista.ID_INSPECCION_LISTA_DSA = o_T_GEND_ARCHIVO_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                            o_T_Gend_Archivo_Lista.ID_CONTENIDO_LISTA_DSA = o_T_GEND_ARCHIVO_LISTA_DSA.ID_CONTENIDO_LISTA_DSA;

                            result = new T_GEND_ARCHIVO_LISTA_DSA_LN().prd_inserta_file_lista_dsa(o_T_Gend_Archivo_Lista);

                            if (!Convert.ToBoolean(result["flag"]))
                            {
                                DeleteArchivoFisico(ruta);

                                lista.Add("*", result["message"].ToString());
                                return Json(new
                                {
                                    rpta = false,
                                    errores = lista
                                }, JsonRequestBehavior.AllowGet);
                            }
                            else
                            {
                                cnt = new T_GEND_ARCHIVO_LISTA_DSA_LN().prd_get_cantidad_file(o_T_Gend_Archivo_Lista);
                            }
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

            return Json(new
            {
                rpta = true,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                cantidad = cnt,
            }, JsonRequestBehavior.AllowGet);

        }

        public bool SaveArchivoListaDSA(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaListaVerificacion"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName;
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

        [UserSystem]
        [HttpPost]
        public JsonResult DeleteArchivoLista(string Index)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            int cnt = 0;
            try
            {
                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaListaVerificacion"];


                string Ruta_Documento = "";
                result = new T_GEND_ARCHIVO_LISTA_DSA_LN().prd_delete_files_lista_dsa(Index);
                cnt = DataUtil.ObjectToIntTryParse(result["cantidad"].ToString());

                Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta
                                    + @"\" + result["ruta"].ToString();

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    System.IO.File.Delete(Ruta_Documento);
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
                cantidad = cnt,
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystem]
        public ActionResult DownloadArchivoLista(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaListaVerificacion"];

            T_GEND_ARCHIVO_LISTA_DSA o_Gend_Archivo = new T_GEND_ARCHIVO_LISTA_DSA_LN().prd_det_files_lista_dsa(Index);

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
        public JsonResult EnviarCorreo(T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            string message = "";

            try
            {

                if (flg_envio_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);

                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = o_T_GEND_FIRMA_INSPECCIONADO.XID_ACTIVIDAD_DS;
                    o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lista_verifica(o_GENM_GENM_INSPECCION_LISTA_DSA);

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = o_T_GEND_FIRMA_INSPECCIONADO.XID_INSPECCION_LISTA_DSA;
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "ES UNA PRUEBA NO CONSIDERAR - CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    /*}
                    else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                message = message
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult IndexNoProg(string In_Persona_Juridica, string In_Giro, string In_Tipo_Inspeccion, string In_Mes)
        {
            //12830, 12834, 12835, 12836, 12831, 12838, 12837, 12839, 12840, 12841, 12850, 12854
            //12859,12860,12861,12862,12863,12864
            //BASE OMA 12865
            //12868
            //12875
            //Index = CShrapEncryption.EncryptString("12829", VariablesWeb.AuthKey);
            //T_GENM_INSPECCION_LISTA_DSA o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

            o_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Persona_Juridica.Split('^')[0], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_GIRO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Giro.Split('^')[1], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_HABILITACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Giro.Split('^')[2], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(In_Tipo_Inspeccion);
            o_INSPECCION_LISTA_DSA.ID_MES = DataUtil.ObjectToIntTryParse(In_Mes);
            o_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(EnumTipoActividad.Id_NoProgramada);
            o_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_INSPECCION_LISTA_DSA.DESC_ANIO_PV = DataUtil.ObjectToIntTryParse(DateTime.Now.Year.ToString());
            //o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;
            o_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION);
            o_INSPECCION_LISTA_DSA.ID_AERODROMO = 0;
            o_INSPECCION_LISTA_DSA.ID_HELIPUERTO = 0;
            o_INSPECCION_LISTA_DSA.ID_CIUDAD = 0;

            o_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = 0;



            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_list_ver_no_prog(o_INSPECCION_LISTA_DSA);

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadConsumoCombustible).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadPeso).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadFrecuencia).ToList();

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            }


            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }


            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_discrep_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_oficio_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_CIUDAD);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se realizó la Inspección de " + o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_TIPO_INSPECCION + " de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada deberá presentar a la DSA el levantamiento de la(s) discrepancia(s) encontradas dentro de los plazos arriba indicado(s). ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Asimismo, deberá informar sobre las acciones preventivas que ha tomado.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return View("IndexNoProg", o_INSPECCION_LISTA_DSA);
                case ((int)EnumCoordinacionTecnica.Operaciones): return View("IndexNoProg", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveListVerifNoProgramada(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, T_GENM_INSPECCION_AERONAVE o_T_GENM_INSPECCION_AERONAVE, List<T_GEND_TRIPULANTE_INSPECCION> list_Personal_Aeronautico, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_MODELO_AERO_INSPECCION> list_Modelo, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, bool flg_correo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                //NUEVO
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_GIRO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_GIRO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_MES = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_MES);
                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV);

                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Aeronave Inspeccion
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_LISTA_DSA = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.MATRICULA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_SERIE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA = o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_MODELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);

                //Personal Aeronautico
                List<T_GEND_TRIPULANTE_INSPECCION> l_Personal_Aeronautico = new List<T_GEND_TRIPULANTE_INSPECCION>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GEND_TRIPULANTE_INSPECCION objTripulante in list_Personal_Aeronautico)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();

                        if (DataUtil.NullString(objTripulante.XID_TRIPULANTE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TRIPULANTE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_INSPECCION_LISTA_DSA = objTripulante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_TRIP);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_TRIP);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_TRIP);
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
                            select new XElement("T_GEND_TRIPULANTE_INSPECCION",
                                           new XElement("ID_TRIPULANTE_INSPECCION", emp.ID_TRIPULANTE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_TRIP", emp.NOMBRES_TRIP),
                                           new XElement("APELLIDO_PATERNO_TRIP", emp.APELLIDO_PATERNO_TRIP),
                                           new XElement("APELLIDO_MATERNO_TRIP", emp.APELLIDO_MATERNO_TRIP),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));


                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        o_Contenido.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RAP_LISTA_DSA);
                        o_Contenido.OBS_LOGRO = DataUtil.ObjectToStringTryParse(objContenido.OBS_LOGRO);
                        o_Contenido.P_PRESENTE = DataUtil.ObjectToStringTryParse(objContenido.P_PRESENTE).Replace(".", ",");
                        o_Contenido.P_ADECUADO = DataUtil.ObjectToStringTryParse(objContenido.P_ADECUADO).Replace(".", ",");
                        o_Contenido.P_OPERATIVO = DataUtil.ObjectToStringTryParse(objContenido.P_OPERATIVO).Replace(".", ",");
                        o_Contenido.P_EFICAZ = DataUtil.ObjectToStringTryParse(objContenido.P_EFICAZ).Replace(".", ",");
                        o_Contenido.P_NINGUNO = DataUtil.ObjectToStringTryParse(objContenido.P_NINGUNO).Replace(".", ",");
                        o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                        o_Contenido.PUNTOS = DataUtil.ObjectToStringTryParse(objContenido.PUNTOS).Replace(".", ",");

                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION),
                                           new XElement("ID_RAP_LISTA_DSA", emp.ID_RAP_LISTA_DSA),
                                           new XElement("OBS_LOGRO", emp.OBS_LOGRO),
                                           new XElement("P_PRESENTE", emp.P_PRESENTE),
                                           new XElement("P_ADECUADO", emp.P_ADECUADO),
                                           new XElement("P_OPERATIVO", emp.P_OPERATIVO),
                                           new XElement("P_EFICAZ", emp.P_EFICAZ),
                                           new XElement("P_NINGUNO", emp.P_NINGUNO),
                                           new XElement("PESO", emp.PESO),
                                           new XElement("PUNTOS", emp.PUNTOS)
                                       ));

                //Modelos Aeronaves
                List<T_GEND_MODELO_AERO_INSPECCION> l_ModeloAeronave = new List<T_GEND_MODELO_AERO_INSPECCION>();
                if (list_Modelo != null)
                {
                    foreach (T_GEND_MODELO_AERO_INSPECCION objModelo in list_Modelo)
                    {
                        T_GEND_MODELO_AERO_INSPECCION o_Modelo = new T_GEND_MODELO_AERO_INSPECCION();
                        o_Modelo.ID_INSPECCION_LISTA_DSA = objModelo.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objModelo.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Modelo.ID_MODELO_TIPO_AERONAVE = DataUtil.ObjectToIntTryParse(objModelo.ID_MODELO_TIPO_AERONAVE);
                        l_ModeloAeronave.Add(o_Modelo);
                    }
                }

                var xEleModeloAeronave = new XElement("ROW",
                            from emp in l_ModeloAeronave
                            select new XElement("T_GEND_MODELO_AERO_INSPECCION",
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_MODELO_TIPO_AERONAVE", emp.ID_MODELO_TIPO_AERONAVE)
                                       ));

                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));

                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_inserta_list_veri_no_prog(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));

                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_actualiza_list_verifica(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    result["Id_Inspeccion_Aeronave"] = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                    result["Id_Actividad"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                }

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    //}
                    /*else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion_Aeronave = CShrapEncryption.EncryptString(result["Id_Inspeccion_Aeronave"].ToString(), VariablesWeb.AuthKey),
                Id_Actividad = CShrapEncryption.EncryptString(result["Id_Actividad"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult IndexNoProgNav(string In_Persona_Juridica, string In_Giro, string In_Tipo_Inspeccion, string In_Mes, string Index)
        {

            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;

            o_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Persona_Juridica.Split('^')[0], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_GIRO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Giro.Split('^')[1], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_HABILITACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Giro.Split('^')[2], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(In_Tipo_Inspeccion);
            o_INSPECCION_LISTA_DSA.ID_MES = DataUtil.ObjectToIntTryParse(In_Mes);
            o_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(EnumTipoActividad.Id_NoProgramada);
            o_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_INSPECCION_LISTA_DSA.DESC_ANIO_PV = DataUtil.ObjectToIntTryParse(DateTime.Now.Year.ToString());

            o_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION);
            o_INSPECCION_LISTA_DSA.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Persona_Juridica.Split('^')[1], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_HELIPUERTO = 0;
            o_INSPECCION_LISTA_DSA.ID_CIUDAD = 0;

            o_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = 0;

            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_lv_no_prog_nav(o_INSPECCION_LISTA_DSA);

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_AERODROMO;

                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_HELIPUERTO;

                }
            }

            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_discrep_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_oficio_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_CIUDAD);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Tengo a bien dirigirme a usted, para comunicar que el ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se ha efectuado una Inspección a los Servicios de Navegación Aérea detectándose discrepancias que pueden afectar la seguridad o la eficiencia de los servicios, tales discrepancias se detallan en el Anexo Nro. 1 del presente.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Al respecto, su representada, dentro de 10 días útiles después de la recepción del presente documento, deberá presentar un Plan de acción según formato adjunto para todas las discrepancias encontradas, ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "así como un análisis de riesgo por cada discrepancia crítica. Los plazos de cumplimiento de las discrepancias críticas deben estar acordes a la matriz de tolerabilidad del riesgo de acuerdo a lo definido en su Manual SMS 2016, ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "para garantizar la seguridad y continuidad de los servicios.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.PARRAFO_1 = "De considerar su representada, que alguna de estas discrepancias se encuentra resuelta al momento de su respuesta, agradeceremos remitir los documentos sustentatorios correspondientes.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.NavegacionAerea): return View("IndexNoProgNav", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        public ActionResult IndexNoProgAerodromo(string In_Persona_Juridica, string In_Giro, string In_Tipo_Inspeccion, string In_Mes, string In_Aerodromo, string Index)
        {
            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;

            o_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Persona_Juridica.Trim(), VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_GIRO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Giro.Split('^')[1], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_HABILITACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Giro.Split('^')[2], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(In_Tipo_Inspeccion);
            o_INSPECCION_LISTA_DSA.ID_MES = DataUtil.ObjectToIntTryParse(In_Mes);
            o_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(EnumTipoActividad.Id_NoProgramada);
            o_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_INSPECCION_LISTA_DSA.DESC_ANIO_PV = DataUtil.ObjectToIntTryParse(DateTime.Now.Year.ToString());

            o_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION);
            o_INSPECCION_LISTA_DSA.ID_AERODROMO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Aerodromo.Split('^')[1], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Aerodromo.Split('^')[2], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_CIUDAD = 0;

            o_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = 0;


            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_lv_ver_no_prog_aga(o_INSPECCION_LISTA_DSA);

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_AERODROMO;

                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_HELIPUERTO;

                }
            }

            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_discrep_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_oficio_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_CIUDAD);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se realizó una Inspección de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada en un plazo no mayor a 10 días después de recibido el presente documento, deberá presentar a la DSA el levantamiento de la discrepancia, asimismo ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "deberá informar sobre las acciones preventivas que su representada ha tomado en relación a las discrepancias encontrada.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.Aerodromos): return View("IndexNoProgAerodromo", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        public ActionResult IndexNoProgAvsec(string In_Persona_Juridica, string In_Ciudad, string In_Tipo_Inspeccion, string In_Mes, string In_Aerodromo, string Index)
        {
            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;

            o_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Persona_Juridica.Split('^')[0], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_GIRO = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Persona_Juridica.Split('^')[1], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_HABILITACION = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Persona_Juridica.Split('^')[2], VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(In_Tipo_Inspeccion);
            o_INSPECCION_LISTA_DSA.ID_MES = DataUtil.ObjectToIntTryParse(In_Mes);
            o_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS = DataUtil.ObjectToIntTryParse(EnumTipoActividad.Id_NoProgramada);
            o_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            o_INSPECCION_LISTA_DSA.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            o_INSPECCION_LISTA_DSA.DESC_ANIO_PV = DataUtil.ObjectToIntTryParse(DateTime.Now.Year.ToString());

            o_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_DIRECCION_COORDINACION);
            o_INSPECCION_LISTA_DSA.ID_AERODROMO = 0;
            o_INSPECCION_LISTA_DSA.ID_HELIPUERTO = 0;
            o_INSPECCION_LISTA_DSA.ID_CIUDAD = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(In_Ciudad.Split('^')[1], VariablesWeb.AuthKey));

            o_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = 0;

            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_list_ver_no_prog(o_INSPECCION_LISTA_DSA);

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ubigeo).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;


            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                }
            }

            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_discrep_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_oficio_no_prog(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_PERSONA_JURIDICA, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_CIUDAD);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Es grato dirigirme a usted, a fin de informarle que el";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se ha efectuado una Inspección / Auditoría en la " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.DES_CIUDAD + " encontrándose las siguientes discrepancias:";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto, es preciso indicar que para dar respuesta al presente oficio, su representada deberá remitir a esta DGAC, un plan de acciones correctivas dentro de ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "los diez (10) días útiles siguientes, contados a partir del día siguiente de la recepción del presente documento, utilizando el Formato del Plan de Acciones Correctivas ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "utilizando el Formato del Plan de Acciones Correctivas ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "(PAC), que podrá descargar a través de la página Web de la DGAC (https://portal.mtc.gob.pe/transportes/aeronautica_civil/seguridad_aeronautica/seguridad_aviacion.html), ingresando en la sección ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Información Complementaria / Seguridad Aeronáutica / Seguridad de la Aviación y Mercancías Peligrosas, y dentro de esta sección ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "buscar el formato del Plan de Acciones Correctivas.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.AVSEC): return View("IndexNoProgAvsec", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult CargarTipoInspeccion(string XID_GIRO = "")
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_MAE_TIPO_INSPECCION> l_MAE_TIPO_INSPECCION = new List<T_MAE_TIPO_INSPECCION>();

            var excludedIds = Enum.GetValues(typeof(Enum_Lista_Tipo_SMS)).Cast<int>();

            try
            {

                if (XID_GIRO != "")
                {
                    var ID_GIRO = Convert.ToInt32(CShrapEncryption.DecryptString(XID_GIRO.Split('^')[1], VariablesWeb.AuthKey));
                    l_MAE_TIPO_INSPECCION = new T_MAE_TIPO_INSPECCION_LN().prd_lista_tip_ins_cordi(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, "1", ID_GIRO);
                    l_MAE_TIPO_INSPECCION = l_MAE_TIPO_INSPECCION.Where(p => p.FLG_BASE == false).ToList();
                    l_MAE_TIPO_INSPECCION = l_MAE_TIPO_INSPECCION.Where(p => !excludedIds.Contains(p.ID_TIPO_INSPECCION)).ToList();
                }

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
                l_MAE_TIPO_INSPECCION = l_MAE_TIPO_INSPECCION
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetInspeccionNoProgramada(T_GENM_PLAN_VIGI_ANUAL_DS objPlanVigi)
        {
            bool flag = true;
            string message = "";

            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, 1, 100);
            l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.Where(x => x.DESCRIPCION_ANO == DateTime.Now.Year.ToString()).ToList();

            string XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey);
            string XID_PLAN_VIGILANCIA_DS = l_T_Genm_PlanVigilancia_DS[0].XID_PLAN_VIGILANCIA_DS;
            //string XID_GIRO = "";
            string XID_ANO = l_T_Genm_PlanVigilancia_DS[0].XID_ANO;
            int ID_MES = objPlanVigi.ID_MES;
            string XID_DIRECCION_COORDINACION = l_T_Genm_PlanVigilancia_DS[0].XID_DIRECCION_COORDINACION;
            //int ID_HABILITACION = 0;
            string DESC_ANO = l_T_Genm_PlanVigilancia_DS[0].DESCRIPCION_ANO; ;
            string XID_AERODROMO = "0";
            string XID_HELIPUERTO = "0";
            //string XCIUDAD = "";
            //string XID_HABILITACION = "";
            string XDES_RAZON_SOCIAL = objPlanVigi.XID_PERSONA_JURIDICA;
            string XID_GIROS = CShrapEncryption.DecryptString(objPlanVigi.XID_GIRO.Split('^')[1], VariablesWeb.AuthKey);
            string XID_HABILITACIONES = CShrapEncryption.DecryptString(objPlanVigi.XID_GIRO.Split('^')[2], VariablesWeb.AuthKey);

            return Json(new
            {
                rpta = flag,
                message = message,
                XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA,
                XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS,
                XID_ANO = XID_ANO,
                ID_MES = ID_MES,
                XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION,
                DESC_ANO = DESC_ANO,
                XID_AERODROMO = XID_AERODROMO,
                XID_HELIPUERTO = XID_HELIPUERTO,
                XDES_RAZON_SOCIAL = XDES_RAZON_SOCIAL,
                XID_GIROS = XID_GIROS,
                XID_HABILITACIONES = XID_HABILITACIONES
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetInspNoProgNav(T_GENM_PLAN_VIGI_ANUAL_DS objPlanVigi)
        {
            bool flag = true;
            string message = "";

            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, 1, 100);
            l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.Where(x => x.DESCRIPCION_ANO == DateTime.Now.Year.ToString()).ToList();

            string XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey);
            string XID_PLAN_VIGILANCIA_DS = l_T_Genm_PlanVigilancia_DS[0].XID_PLAN_VIGILANCIA_DS;
            string XID_GIRO = objPlanVigi.XID_GIRO;
            string XID_ANO = l_T_Genm_PlanVigilancia_DS[0].XID_ANO;
            int ID_MES = objPlanVigi.ID_MES;
            string XID_DIRECCION_COORDINACION = l_T_Genm_PlanVigilancia_DS[0].XID_DIRECCION_COORDINACION;
            //int ID_HABILITACION = 0;
            string DESC_ANO = l_T_Genm_PlanVigilancia_DS[0].DESCRIPCION_ANO; ;
            string XID_AERODROMO = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey);
            string XID_HELIPUERTO = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[2], VariablesWeb.AuthKey); ;
            //string XCIUDAD = "";
            //string XID_HABILITACION = "";
            //string XDES_RAZON_SOCIAL = "";
            //string XID_GIROS = "";
            //string XID_HABILITACIONES = "";

            return Json(new
            {
                rpta = flag,
                message = message,
                XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA,
                XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS,
                XID_ANO = XID_ANO,
                ID_MES = ID_MES,
                XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION,
                DESC_ANO = DESC_ANO,
                XID_AERODROMO = XID_AERODROMO,
                XID_HELIPUERTO = XID_HELIPUERTO,
                XID_GIRO = XID_GIRO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetInspNoProgAga(T_GENM_PLAN_VIGI_ANUAL_DS objPlanVigi)
        {
            bool flag = true;
            string message = "";

            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, 1, 100);
            l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.Where(x => x.DESCRIPCION_ANO == DateTime.Now.Year.ToString()).ToList();

            string XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey);
            string XID_PLAN_VIGILANCIA_DS = l_T_Genm_PlanVigilancia_DS[0].XID_PLAN_VIGILANCIA_DS;
            string XID_GIRO = objPlanVigi.XID_GIRO;
            string XID_ANO = l_T_Genm_PlanVigilancia_DS[0].XID_ANO;
            int ID_MES = objPlanVigi.ID_MES;
            string XID_DIRECCION_COORDINACION = l_T_Genm_PlanVigilancia_DS[0].XID_DIRECCION_COORDINACION;
            //int ID_HABILITACION = 0;
            string DESC_ANO = l_T_Genm_PlanVigilancia_DS[0].DESCRIPCION_ANO; ;
            string XID_AERODROMO = CShrapEncryption.DecryptString(objPlanVigi.XAERODROMO.Split('^')[1], VariablesWeb.AuthKey);
            string XID_HELIPUERTO = CShrapEncryption.DecryptString(objPlanVigi.XAERODROMO.Split('^')[2], VariablesWeb.AuthKey); ;
            //string XCIUDAD = "";
            //string XID_HABILITACION = "";
            //string XDES_RAZON_SOCIAL = "";
            //string XID_GIROS = "";
            //string XID_HABILITACIONES = "";

            return Json(new
            {
                rpta = flag,
                message = message,
                XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA,
                XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS,
                XID_ANO = XID_ANO,
                ID_MES = ID_MES,
                XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION,
                DESC_ANO = DESC_ANO,
                XID_AERODROMO = XID_AERODROMO,
                XID_HELIPUERTO = XID_HELIPUERTO,
                XID_GIRO = XID_GIRO
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult GetInspNoProgAvsec(T_GENM_PLAN_VIGI_ANUAL_DS objPlanVigi)
        {
            bool flag = true;
            string message = "";

            List<T_GENM_PLAN_VIGILANCIA_DS> l_T_Genm_PlanVigilancia_DS = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_sel_pag_plan_vigilancia_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, 1, 100);
            l_T_Genm_PlanVigilancia_DS = l_T_Genm_PlanVigilancia_DS.Where(x => x.DESCRIPCION_ANO == DateTime.Now.Year.ToString()).ToList();

            string XID_PERSONA_JURIDICA = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[0], VariablesWeb.AuthKey);
            string XID_PLAN_VIGILANCIA_DS = l_T_Genm_PlanVigilancia_DS[0].XID_PLAN_VIGILANCIA_DS;
            string XID_GIRO = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[1], VariablesWeb.AuthKey);
            string XID_ANO = l_T_Genm_PlanVigilancia_DS[0].XID_ANO;
            int ID_MES = objPlanVigi.ID_MES;
            string XID_DIRECCION_COORDINACION = l_T_Genm_PlanVigilancia_DS[0].XID_DIRECCION_COORDINACION;
            //int ID_HABILITACION = 0;
            string DESC_ANO = l_T_Genm_PlanVigilancia_DS[0].DESCRIPCION_ANO; ;
            string XID_AERODROMO = "";
            string XID_HELIPUERTO = "";
            string XCIUDAD = CShrapEncryption.DecryptString(objPlanVigi.XID_CIUDAD.Split('^')[1], VariablesWeb.AuthKey);
            string XID_HABILITACION = CShrapEncryption.DecryptString(objPlanVigi.XID_PERSONA_JURIDICA.Split('^')[2], VariablesWeb.AuthKey);
            //string XDES_RAZON_SOCIAL = "";
            //string XID_GIROS = "";
            //string XID_HABILITACIONES = "";

            return Json(new
            {
                rpta = flag,
                message = message,
                XID_PERSONA_JURIDICA = XID_PERSONA_JURIDICA,
                XID_PLAN_VIGILANCIA_DS = XID_PLAN_VIGILANCIA_DS,
                XID_ANO = XID_ANO,
                ID_MES = ID_MES,
                XID_DIRECCION_COORDINACION = XID_DIRECCION_COORDINACION,
                DESC_ANO = DESC_ANO,
                XID_AERODROMO = XID_AERODROMO,
                XID_HELIPUERTO = XID_HELIPUERTO,
                XID_GIRO = XID_GIRO,
                XID_HABILITACION = XID_HABILITACION,
                XCIUDAD = XCIUDAD
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult IndexSMS(string Index = "")
        {

            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;

            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lista_sms(o_INSPECCION_LISTA_DSA);

            //Fecha Cierre
            //T_MAE_ANO o_Cierre = new T_MAE_ANO();
            //o_Cierre = new T_GENM_PLAN_VIGILANCIA_DS_LN().prd_get_cierre_pv(o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_ANO, o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_MES);

            //if (o_Cierre.FLG_CIERRE)
            //{
            //    if (o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            //    {
            //        if (o_Cierre.o_T_MAE_CIERRE_PV == null)
            //        {
            //            ViewBag.MensajeFechaCierre = "No se ha configurado una fecha de cierre para este período. Comuníquese con CTSIG.";
            //            return View("_MensajeCierre");
            //        }
            //        else if (o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date < DateTime.Now.Date)
            //        {
            //            ViewBag.MensajeFechaCierre = "La fecha de cierre (" + o_Cierre.o_T_MAE_CIERRE_PV.FECHA_CIERRE.Date.ToString("dd/MM/yyyy") + ") ya ha pasado. No puede registrar la inspección.";
            //            return View("_MensajeCierre");
            //        }
            //    }
            //}

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }


            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            int Id_Tipo_Lugar = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_TIPO_LUGAR_DS;


            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);

                if (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Aerodromos || o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                    else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                }

                if (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    }
                    else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                    else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                    {
                        o_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                        o_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO = o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_LUGAR;

                    }
                }

            }


            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }




            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return View("IndexSMS", o_INSPECCION_LISTA_DSA);
                case ((int)EnumCoordinacionTecnica.Operaciones): return View("IndexSMS", o_INSPECCION_LISTA_DSA);
                case ((int)EnumCoordinacionTecnica.NavegacionAerea): return View("IndexSMS", o_INSPECCION_LISTA_DSA);
                case ((int)EnumCoordinacionTecnica.Aerodromos): return View("IndexSMS", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveListaSMS(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, List<T_GEND_LISTA_TIPO_ORI_SMS> l_Tipo_Orientacion, bool flg_correo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            //bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            bool flg_discre = true;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";
            string urlx = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = true; //o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                o_GENM_GENM_INSPECCION_LISTA_DSA.XID_INSPECTOR_COLABORADOR = String.Join(",", o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_COLABORADOR.ToArray());


                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_TIPO_ORIENTACION_LV = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        o_Contenido.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RAP_LISTA_DSA);
                        o_Contenido.OBS_LOGRO = DataUtil.ObjectToStringTryParse(objContenido.OBS_LOGRO);
                        o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                        o_Contenido.PUNTOS = DataUtil.ObjectToStringTryParse(objContenido.PUNTOS).Replace(".", ",");
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_ORIENTACION_LV", emp.ID_TIPO_ORIENTACION_LV),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION),
                                           new XElement("ID_RAP_LISTA_DSA", emp.ID_RAP_LISTA_DSA),
                                           new XElement("OBS_LOGRO", emp.OBS_LOGRO),
                                           new XElement("PESO", emp.PESO),
                                           new XElement("PUNTOS", emp.PUNTOS)
                                       ));


                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));


                //Calculo Tipo Orientacion
                List<T_GEND_LISTA_TIPO_ORI_SMS> list_Tipo_Orientacion = new List<T_GEND_LISTA_TIPO_ORI_SMS>();
                if (l_Tipo_Orientacion != null)
                {
                    foreach (T_GEND_LISTA_TIPO_ORI_SMS objDatos in l_Tipo_Orientacion)
                    {
                        T_GEND_LISTA_TIPO_ORI_SMS o_Datos = new T_GEND_LISTA_TIPO_ORI_SMS();

                        o_Datos.ID_TIPO_ORIENTACION_LV = objDatos.ID_TIPO_ORIENTACION_LV;
                        o_Datos.TOTAL = objDatos.TOTAL;
                        o_Datos.TOTAL_PESO = objDatos.TOTAL_PESO;
                        o_Datos.TOTAL_PUNTOS = objDatos.TOTAL_PUNTOS;
                        list_Tipo_Orientacion.Add(o_Datos);
                    }
                }

                var xEleTipoOrientacion = new XElement("ROW",
                            from emp in list_Tipo_Orientacion
                            select new XElement("T_GEND_LISTA_TIPO_ORI_SMS",
                                           new XElement("ID_TIPO_ORIENTACION_LV", emp.ID_TIPO_ORIENTACION_LV),
                                           new XElement("TOTAL", emp.TOTAL),
                                           new XElement("TOTAL_PESO", emp.TOTAL_PESO),
                                           new XElement("TOTAL_PUNTOS", emp.TOTAL_PUNTOS)
                                       ));


                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                //string Urlx = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Aeronavegavilidad ? "" : (o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Operaciones ? "" : (o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA == (int)EnumCoordinacionTecnica.Operaciones ? "" : ""));


                Dictionary<EnumCoordinacionTecnica, string> mensajes = new Dictionary<EnumCoordinacionTecnica, string>
                {
                    { EnumCoordinacionTecnica.Aeronavegavilidad, "/PlanVigilanciaAnualAir/IndexInspectorAirOpe" },
                    { EnumCoordinacionTecnica.Aerodromos, "/PlanVigilanciaAnualAerodro/IndexInspector" },
                    { EnumCoordinacionTecnica.Operaciones, "/PlanVigilanciaAnualAir/IndexInspectorAirOpe" },
                    { EnumCoordinacionTecnica.NavegacionAerea, "/PlanVigilanciaAnualAir/IndexInspector" }
                };
                urlx = mensajes.ContainsKey((EnumCoordinacionTecnica)o_T_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA) ? mensajes[(EnumCoordinacionTecnica)o_T_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA] : "/PlanVigilanciaAnualAir/IndexInspectorAirOpe";


                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_insertar_lista_sms(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleRepresentante, xEleContenido, xEleItemContenedor, xEleTipoOrientacion);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_actualiza_lista_sms(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleRepresentante, xEleContenido, xEleItemContenedor, xEleTipoOrientacion);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;

                }


                message = flg_envio_correo ? "" : "Se procedió a enviar una constancia a su correo";

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    //messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }

                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                url = urlx,
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveListaVerificacionNav(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, T_GENM_INSPECCION_AERONAVE o_T_GENM_INSPECCION_AERONAVE, List<T_GEND_TRIPULANTE_INSPECCION> list_Personal_Aeronautico, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_PERSONAL_INSPECCION> list_Personal, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_MODELO_AERO_INSPECCION> list_Modelo, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, bool flg_correo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_MODALIDAD = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_MODALIDAD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.NRO_PERSONAL = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NRO_PERSONAL);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ENTREVISTA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ENTREVISTA);


                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Aeronave Inspeccion
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_LISTA_DSA = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.MATRICULA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_SERIE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA = o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_MODELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);

                //Personal Aeronautico
                List<T_GEND_TRIPULANTE_INSPECCION> l_Personal_Aeronautico = new List<T_GEND_TRIPULANTE_INSPECCION>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GEND_TRIPULANTE_INSPECCION objTripulante in list_Personal_Aeronautico)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();

                        if (DataUtil.NullString(objTripulante.XID_TRIPULANTE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TRIPULANTE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_INSPECCION_LISTA_DSA = objTripulante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_TRIP);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_TRIP);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_TRIP);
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
                            select new XElement("T_GEND_TRIPULANTE_INSPECCION",
                                           new XElement("ID_TRIPULANTE_INSPECCION", emp.ID_TRIPULANTE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_TRIP", emp.NOMBRES_TRIP),
                                           new XElement("APELLIDO_PATERNO_TRIP", emp.APELLIDO_PATERNO_TRIP),
                                           new XElement("APELLIDO_MATERNO_TRIP", emp.APELLIDO_MATERNO_TRIP),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));


                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Personal
                List<T_GEND_PERSONAL_INSPECCION> l_Personal = new List<T_GEND_PERSONAL_INSPECCION>();

                if (list_Personal != null)
                {
                    foreach (T_GEND_PERSONAL_INSPECCION objPersonal in list_Personal)
                    {
                        T_GEND_PERSONAL_INSPECCION o_Personal = new T_GEND_PERSONAL_INSPECCION();

                        if (DataUtil.NullString(objPersonal.XID_PERSONAL_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Personal.ID_PERSONAL_INSPECCION = 0;
                        }
                        else
                        {
                            o_Personal.ID_PERSONAL_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objPersonal.XID_PERSONAL_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Personal.ID_INSPECCION_LISTA_DSA = objPersonal.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objPersonal.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Personal.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objPersonal.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Personal.NOMBRES = DataUtil.ObjectToStringTryParse(objPersonal.NOMBRES).ToUpper();
                        o_Personal.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(objPersonal.APELLIDO_PATERNO).ToUpper();
                        o_Personal.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(objPersonal.APELLIDO_MATERNO).ToUpper();
                        o_Personal.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objPersonal.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Personal.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objPersonal.NUMERO_DOCUMENTO);
                        o_Personal.DESC_CARGO = DataUtil.ObjectToStringTryParse(objPersonal.DESC_CARGO);
                        o_Personal.CORREO = DataUtil.ObjectToStringTryParse(objPersonal.CORREO);
                        l_Personal.Add(o_Personal);
                    }

                }

                var xElePersonal = new XElement("ROW",
                            from emp in l_Personal
                            select new XElement("T_GEND_PERSONAL_INSPECCION",
                                           new XElement("ID_PERSONAL_INSPECCION", emp.ID_PERSONAL_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("NOMBRES", emp.NOMBRES),
                                           new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                           new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        o_Contenido.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RAP_LISTA_DSA);
                        o_Contenido.OBS_LOGRO = DataUtil.ObjectToStringTryParse(objContenido.OBS_LOGRO);
                        o_Contenido.P_PRESENTE = DataUtil.ObjectToStringTryParse(objContenido.P_PRESENTE).Replace(".", ",");
                        o_Contenido.P_ADECUADO = DataUtil.ObjectToStringTryParse(objContenido.P_ADECUADO).Replace(".", ",");
                        o_Contenido.P_OPERATIVO = DataUtil.ObjectToStringTryParse(objContenido.P_OPERATIVO).Replace(".", ",");
                        o_Contenido.P_EFICAZ = DataUtil.ObjectToStringTryParse(objContenido.P_EFICAZ).Replace(".", ",");
                        o_Contenido.P_NINGUNO = DataUtil.ObjectToStringTryParse(objContenido.P_NINGUNO).Replace(".", ",");
                        o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                        o_Contenido.PUNTOS = DataUtil.ObjectToStringTryParse(objContenido.PUNTOS).Replace(".", ",");
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION),
                                           new XElement("ID_RAP_LISTA_DSA", emp.ID_RAP_LISTA_DSA),
                                           new XElement("OBS_LOGRO", emp.OBS_LOGRO),
                                           new XElement("P_PRESENTE", emp.P_PRESENTE),
                                           new XElement("P_ADECUADO", emp.P_ADECUADO),
                                           new XElement("P_OPERATIVO", emp.P_OPERATIVO),
                                           new XElement("P_EFICAZ", emp.P_EFICAZ),
                                           new XElement("P_NINGUNO", emp.P_NINGUNO),
                                           new XElement("PESO", emp.PESO),
                                           new XElement("PUNTOS", emp.PUNTOS),
                                           new XElement("ID_TIPO_CUMPLIMIENTO", emp.ID_TIPO_CUMPLIMIENTO)
                                       ));

                //Modelos Aeronaves
                List<T_GEND_MODELO_AERO_INSPECCION> l_ModeloAeronave = new List<T_GEND_MODELO_AERO_INSPECCION>();
                if (list_Modelo != null)
                {
                    foreach (T_GEND_MODELO_AERO_INSPECCION objModelo in list_Modelo)
                    {
                        T_GEND_MODELO_AERO_INSPECCION o_Modelo = new T_GEND_MODELO_AERO_INSPECCION();
                        o_Modelo.ID_INSPECCION_LISTA_DSA = objModelo.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objModelo.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Modelo.ID_MODELO_TIPO_AERONAVE = DataUtil.ObjectToIntTryParse(objModelo.ID_MODELO_TIPO_AERONAVE);
                        l_ModeloAeronave.Add(o_Modelo);
                    }
                }

                var xEleModeloAeronave = new XElement("ROW",
                            from emp in l_ModeloAeronave
                            select new XElement("T_GEND_MODELO_AERO_INSPECCION",
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_MODELO_TIPO_AERONAVE", emp.ID_MODELO_TIPO_AERONAVE)
                                       ));

                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));

                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_insertar_list_verifica_nav(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xElePersonal, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_update_list_verifica_nav(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xElePersonal, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    result["Id_Inspeccion_Aeronave"] = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                }

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    //}
                    /*else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion_Aeronave = CShrapEncryption.EncryptString(result["Id_Inspeccion_Aeronave"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveLVNoProgNav(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, T_GENM_INSPECCION_AERONAVE o_T_GENM_INSPECCION_AERONAVE, List<T_GEND_TRIPULANTE_INSPECCION> list_Personal_Aeronautico, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_PERSONAL_INSPECCION> list_Personal, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_MODELO_AERO_INSPECCION> list_Modelo, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, bool flg_correo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_MODALIDAD = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_MODALIDAD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.NRO_PERSONAL = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NRO_PERSONAL);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ENTREVISTA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ENTREVISTA);


                //NUEVO
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_GIRO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_GIRO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_MES = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_MES);
                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV);

                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Aeronave Inspeccion
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_LISTA_DSA = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.MATRICULA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_SERIE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA = o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_MODELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);

                //Personal Aeronautico
                List<T_GEND_TRIPULANTE_INSPECCION> l_Personal_Aeronautico = new List<T_GEND_TRIPULANTE_INSPECCION>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GEND_TRIPULANTE_INSPECCION objTripulante in list_Personal_Aeronautico)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();

                        if (DataUtil.NullString(objTripulante.XID_TRIPULANTE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TRIPULANTE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_INSPECCION_LISTA_DSA = objTripulante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_TRIP);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_TRIP);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_TRIP);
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
                            select new XElement("T_GEND_TRIPULANTE_INSPECCION",
                                           new XElement("ID_TRIPULANTE_INSPECCION", emp.ID_TRIPULANTE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_TRIP", emp.NOMBRES_TRIP),
                                           new XElement("APELLIDO_PATERNO_TRIP", emp.APELLIDO_PATERNO_TRIP),
                                           new XElement("APELLIDO_MATERNO_TRIP", emp.APELLIDO_MATERNO_TRIP),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));


                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Personal
                List<T_GEND_PERSONAL_INSPECCION> l_Personal = new List<T_GEND_PERSONAL_INSPECCION>();

                if (list_Personal != null)
                {
                    foreach (T_GEND_PERSONAL_INSPECCION objPersonal in list_Personal)
                    {
                        T_GEND_PERSONAL_INSPECCION o_Personal = new T_GEND_PERSONAL_INSPECCION();

                        if (DataUtil.NullString(objPersonal.XID_PERSONAL_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Personal.ID_PERSONAL_INSPECCION = 0;
                        }
                        else
                        {
                            o_Personal.ID_PERSONAL_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objPersonal.XID_PERSONAL_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Personal.ID_INSPECCION_LISTA_DSA = objPersonal.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objPersonal.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Personal.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objPersonal.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Personal.NOMBRES = DataUtil.ObjectToStringTryParse(objPersonal.NOMBRES).ToUpper();
                        o_Personal.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(objPersonal.APELLIDO_PATERNO).ToUpper();
                        o_Personal.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(objPersonal.APELLIDO_MATERNO).ToUpper();
                        o_Personal.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objPersonal.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Personal.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objPersonal.NUMERO_DOCUMENTO);
                        o_Personal.DESC_CARGO = DataUtil.ObjectToStringTryParse(objPersonal.DESC_CARGO);
                        o_Personal.CORREO = DataUtil.ObjectToStringTryParse(objPersonal.CORREO);
                        l_Personal.Add(o_Personal);
                    }

                }

                var xElePersonal = new XElement("ROW",
                            from emp in l_Personal
                            select new XElement("T_GEND_PERSONAL_INSPECCION",
                                           new XElement("ID_PERSONAL_INSPECCION", emp.ID_PERSONAL_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("NOMBRES", emp.NOMBRES),
                                           new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                           new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        o_Contenido.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RAP_LISTA_DSA);
                        o_Contenido.OBS_LOGRO = DataUtil.ObjectToStringTryParse(objContenido.OBS_LOGRO);
                        o_Contenido.P_PRESENTE = DataUtil.ObjectToStringTryParse(objContenido.P_PRESENTE).Replace(".", ",");
                        o_Contenido.P_ADECUADO = DataUtil.ObjectToStringTryParse(objContenido.P_ADECUADO).Replace(".", ",");
                        o_Contenido.P_OPERATIVO = DataUtil.ObjectToStringTryParse(objContenido.P_OPERATIVO).Replace(".", ",");
                        o_Contenido.P_EFICAZ = DataUtil.ObjectToStringTryParse(objContenido.P_EFICAZ).Replace(".", ",");
                        o_Contenido.P_NINGUNO = DataUtil.ObjectToStringTryParse(objContenido.P_NINGUNO).Replace(".", ",");
                        o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                        o_Contenido.PUNTOS = DataUtil.ObjectToStringTryParse(objContenido.PUNTOS).Replace(".", ",");

                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION),
                                           new XElement("ID_RAP_LISTA_DSA", emp.ID_RAP_LISTA_DSA),
                                           new XElement("OBS_LOGRO", emp.OBS_LOGRO),
                                           new XElement("P_PRESENTE", emp.P_PRESENTE),
                                           new XElement("P_ADECUADO", emp.P_ADECUADO),
                                           new XElement("P_OPERATIVO", emp.P_OPERATIVO),
                                           new XElement("P_EFICAZ", emp.P_EFICAZ),
                                           new XElement("P_NINGUNO", emp.P_NINGUNO),
                                           new XElement("PESO", emp.PESO),
                                           new XElement("PUNTOS", emp.PUNTOS)
                                       ));

                //Modelos Aeronaves
                List<T_GEND_MODELO_AERO_INSPECCION> l_ModeloAeronave = new List<T_GEND_MODELO_AERO_INSPECCION>();
                if (list_Modelo != null)
                {
                    foreach (T_GEND_MODELO_AERO_INSPECCION objModelo in list_Modelo)
                    {
                        T_GEND_MODELO_AERO_INSPECCION o_Modelo = new T_GEND_MODELO_AERO_INSPECCION();
                        o_Modelo.ID_INSPECCION_LISTA_DSA = objModelo.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objModelo.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Modelo.ID_MODELO_TIPO_AERONAVE = DataUtil.ObjectToIntTryParse(objModelo.ID_MODELO_TIPO_AERONAVE);
                        l_ModeloAeronave.Add(o_Modelo);
                    }
                }

                var xEleModeloAeronave = new XElement("ROW",
                            from emp in l_ModeloAeronave
                            select new XElement("T_GEND_MODELO_AERO_INSPECCION",
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_MODELO_TIPO_AERONAVE", emp.ID_MODELO_TIPO_AERONAVE)
                                       ));

                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));

                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_inserta_lv_no_prog_nav(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xElePersonal, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));

                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_update_list_verifica_nav(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xElePersonal, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    result["Id_Inspeccion_Aeronave"] = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                    result["Id_Actividad"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                }

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    //}
                    /*else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion_Aeronave = CShrapEncryption.EncryptString(result["Id_Inspeccion_Aeronave"].ToString(), VariablesWeb.AuthKey),
                Id_Actividad = CShrapEncryption.EncryptString(result["Id_Actividad"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveListaVerificacionAga(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, T_GENM_INSPECCION_AERONAVE o_T_GENM_INSPECCION_AERONAVE, List<T_GEND_TRIPULANTE_INSPECCION> list_Personal_Aeronautico, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_MODELO_AERO_INSPECCION> list_Modelo, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, bool flg_correo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Umbral
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_01 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_01).ToUpper();
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_02 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_02).ToUpper();
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_03 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_03).ToUpper();
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_04 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_04).ToUpper();

                //Aeronave Inspeccion
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_LISTA_DSA = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.MATRICULA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_SERIE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA = o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_MODELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);

                //Personal Aeronautico
                List<T_GEND_TRIPULANTE_INSPECCION> l_Personal_Aeronautico = new List<T_GEND_TRIPULANTE_INSPECCION>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GEND_TRIPULANTE_INSPECCION objTripulante in list_Personal_Aeronautico)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();

                        if (DataUtil.NullString(objTripulante.XID_TRIPULANTE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TRIPULANTE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_INSPECCION_LISTA_DSA = objTripulante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_TRIP);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_TRIP);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_TRIP);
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
                            select new XElement("T_GEND_TRIPULANTE_INSPECCION",
                                           new XElement("ID_TRIPULANTE_INSPECCION", emp.ID_TRIPULANTE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_TRIP", emp.NOMBRES_TRIP),
                                           new XElement("APELLIDO_PATERNO_TRIP", emp.APELLIDO_PATERNO_TRIP),
                                           new XElement("APELLIDO_MATERNO_TRIP", emp.APELLIDO_MATERNO_TRIP),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));


                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        o_Contenido.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RAP_LISTA_DSA);
                        o_Contenido.OBS_LOGRO = DataUtil.ObjectToStringTryParse(objContenido.OBS_LOGRO);
                        o_Contenido.P_PRESENTE = DataUtil.ObjectToStringTryParse(objContenido.P_PRESENTE).Replace(".", ",");
                        o_Contenido.P_ADECUADO = DataUtil.ObjectToStringTryParse(objContenido.P_ADECUADO).Replace(".", ",");
                        o_Contenido.P_OPERATIVO = DataUtil.ObjectToStringTryParse(objContenido.P_OPERATIVO).Replace(".", ",");
                        o_Contenido.P_EFICAZ = DataUtil.ObjectToStringTryParse(objContenido.P_EFICAZ).Replace(".", ",");
                        o_Contenido.P_NINGUNO = DataUtil.ObjectToStringTryParse(objContenido.P_NINGUNO).Replace(".", ",");
                        o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                        o_Contenido.PUNTOS = DataUtil.ObjectToStringTryParse(objContenido.PUNTOS).Replace(".", ",");
                        o_Contenido.ID_TIPO_CUMPLIMIENTO_02 = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO_02);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO_03 = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO_03);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO_04 = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO_04);
                        o_Contenido.DESC_UMBRAL_01 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_01);
                        o_Contenido.DESC_UMBRAL_02 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_02);
                        o_Contenido.DESC_UMBRAL_03 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_03);
                        o_Contenido.DESC_UMBRAL_04 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_04);
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION),
                                           new XElement("ID_RAP_LISTA_DSA", emp.ID_RAP_LISTA_DSA),
                                           new XElement("OBS_LOGRO", emp.OBS_LOGRO),
                                           new XElement("P_PRESENTE", emp.P_PRESENTE),
                                           new XElement("P_ADECUADO", emp.P_ADECUADO),
                                           new XElement("P_OPERATIVO", emp.P_OPERATIVO),
                                           new XElement("P_EFICAZ", emp.P_EFICAZ),
                                           new XElement("P_NINGUNO", emp.P_NINGUNO),
                                           new XElement("PESO", emp.PESO),
                                           new XElement("PUNTOS", emp.PUNTOS),
                                           new XElement("ID_TIPO_CUMPLIMIENTO", emp.ID_TIPO_CUMPLIMIENTO),
                                           new XElement("ID_TIPO_CUMPLIMIENTO_02", emp.ID_TIPO_CUMPLIMIENTO_02),
                                           new XElement("ID_TIPO_CUMPLIMIENTO_03", emp.ID_TIPO_CUMPLIMIENTO_03),
                                           new XElement("ID_TIPO_CUMPLIMIENTO_04", emp.ID_TIPO_CUMPLIMIENTO_04),
                                           new XElement("DESC_UMBRAL_01", emp.DESC_UMBRAL_01),
                                           new XElement("DESC_UMBRAL_02", emp.DESC_UMBRAL_02),
                                           new XElement("DESC_UMBRAL_03", emp.DESC_UMBRAL_03),
                                           new XElement("DESC_UMBRAL_04", emp.DESC_UMBRAL_04)
                                       ));

                //Modelos Aeronaves
                List<T_GEND_MODELO_AERO_INSPECCION> l_ModeloAeronave = new List<T_GEND_MODELO_AERO_INSPECCION>();
                if (list_Modelo != null)
                {
                    foreach (T_GEND_MODELO_AERO_INSPECCION objModelo in list_Modelo)
                    {
                        T_GEND_MODELO_AERO_INSPECCION o_Modelo = new T_GEND_MODELO_AERO_INSPECCION();
                        o_Modelo.ID_INSPECCION_LISTA_DSA = objModelo.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objModelo.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Modelo.ID_MODELO_TIPO_AERONAVE = DataUtil.ObjectToIntTryParse(objModelo.ID_MODELO_TIPO_AERONAVE);
                        l_ModeloAeronave.Add(o_Modelo);
                    }
                }

                var xEleModeloAeronave = new XElement("ROW",
                            from emp in l_ModeloAeronave
                            select new XElement("T_GEND_MODELO_AERO_INSPECCION",
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_MODELO_TIPO_AERONAVE", emp.ID_MODELO_TIPO_AERONAVE)
                                       ));

                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));

                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_insertar_list_verifica_aga(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_update_list_verifica_aga(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    result["Id_Inspeccion_Aeronave"] = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                }

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    //}
                    /*else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion_Aeronave = CShrapEncryption.EncryptString(result["Id_Inspeccion_Aeronave"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveLVNoProgramadaAga(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, T_GENM_INSPECCION_AERONAVE o_T_GENM_INSPECCION_AERONAVE, List<T_GEND_TRIPULANTE_INSPECCION> list_Personal_Aeronautico, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_MODELO_AERO_INSPECCION> list_Modelo, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, bool flg_correo)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                //NUEVO
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PERSONA_JURIDICA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PERSONA_JURIDICA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_GIRO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_GIRO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HABILITACION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_CIUDAD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_COORDINACION_TECNICA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_DIRECCION_COORDINACION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_MES = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_MES);
                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.DESC_ANIO_PV);

                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Umbral
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_01 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_01).ToUpper();
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_02 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_02).ToUpper();
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_03 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_03).ToUpper();
                o_GENM_GENM_INSPECCION_LISTA_DSA.UMBRAL_04 = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.UMBRAL_04).ToUpper();


                //Aeronave Inspeccion
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_LISTA_DSA = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.MATRICULA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_SERIE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA = o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_MODELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);

                //Personal Aeronautico
                List<T_GEND_TRIPULANTE_INSPECCION> l_Personal_Aeronautico = new List<T_GEND_TRIPULANTE_INSPECCION>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GEND_TRIPULANTE_INSPECCION objTripulante in list_Personal_Aeronautico)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();

                        if (DataUtil.NullString(objTripulante.XID_TRIPULANTE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TRIPULANTE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_INSPECCION_LISTA_DSA = objTripulante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_TRIP);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_TRIP);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_TRIP);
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
                            select new XElement("T_GEND_TRIPULANTE_INSPECCION",
                                           new XElement("ID_TRIPULANTE_INSPECCION", emp.ID_TRIPULANTE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_TRIP", emp.NOMBRES_TRIP),
                                           new XElement("APELLIDO_PATERNO_TRIP", emp.APELLIDO_PATERNO_TRIP),
                                           new XElement("APELLIDO_MATERNO_TRIP", emp.APELLIDO_MATERNO_TRIP),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));


                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        o_Contenido.ID_RAP_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RAP_LISTA_DSA);
                        o_Contenido.OBS_LOGRO = DataUtil.ObjectToStringTryParse(objContenido.OBS_LOGRO);
                        o_Contenido.P_PRESENTE = DataUtil.ObjectToStringTryParse(objContenido.P_PRESENTE).Replace(".", ",");
                        o_Contenido.P_ADECUADO = DataUtil.ObjectToStringTryParse(objContenido.P_ADECUADO).Replace(".", ",");
                        o_Contenido.P_OPERATIVO = DataUtil.ObjectToStringTryParse(objContenido.P_OPERATIVO).Replace(".", ",");
                        o_Contenido.P_EFICAZ = DataUtil.ObjectToStringTryParse(objContenido.P_EFICAZ).Replace(".", ",");
                        o_Contenido.P_NINGUNO = DataUtil.ObjectToStringTryParse(objContenido.P_NINGUNO).Replace(".", ",");
                        o_Contenido.PESO = DataUtil.ObjectToStringTryParse(objContenido.PESO).Replace(".", ",");
                        o_Contenido.PUNTOS = DataUtil.ObjectToStringTryParse(objContenido.PUNTOS).Replace(".", ",");
                        o_Contenido.ID_TIPO_CUMPLIMIENTO = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO_02 = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO_02);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO_03 = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO_03);
                        o_Contenido.ID_TIPO_CUMPLIMIENTO_04 = DataUtil.ObjectToIntTryParse(objContenido.ID_TIPO_CUMPLIMIENTO_04);
                        o_Contenido.DESC_UMBRAL_01 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_01);
                        o_Contenido.DESC_UMBRAL_02 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_02);
                        o_Contenido.DESC_UMBRAL_03 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_03);
                        o_Contenido.DESC_UMBRAL_04 = DataUtil.ObjectToStringTryParse(objContenido.DESC_UMBRAL_04);
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION),
                                           new XElement("ID_RAP_LISTA_DSA", emp.ID_RAP_LISTA_DSA),
                                           new XElement("OBS_LOGRO", emp.OBS_LOGRO),
                                           new XElement("P_PRESENTE", emp.P_PRESENTE),
                                           new XElement("P_ADECUADO", emp.P_ADECUADO),
                                           new XElement("P_OPERATIVO", emp.P_OPERATIVO),
                                           new XElement("P_EFICAZ", emp.P_EFICAZ),
                                           new XElement("P_NINGUNO", emp.P_NINGUNO),
                                           new XElement("PESO", emp.PESO),
                                           new XElement("PUNTOS", emp.PUNTOS),
                                           new XElement("ID_TIPO_CUMPLIMIENTO", emp.ID_TIPO_CUMPLIMIENTO),
                                           new XElement("ID_TIPO_CUMPLIMIENTO_02", emp.ID_TIPO_CUMPLIMIENTO_02),
                                           new XElement("ID_TIPO_CUMPLIMIENTO_03", emp.ID_TIPO_CUMPLIMIENTO_03),
                                           new XElement("ID_TIPO_CUMPLIMIENTO_04", emp.ID_TIPO_CUMPLIMIENTO_04),
                                           new XElement("DESC_UMBRAL_01", emp.DESC_UMBRAL_01),
                                           new XElement("DESC_UMBRAL_02", emp.DESC_UMBRAL_02),
                                           new XElement("DESC_UMBRAL_03", emp.DESC_UMBRAL_03),
                                           new XElement("DESC_UMBRAL_04", emp.DESC_UMBRAL_04)
                                       ));

                //Modelos Aeronaves
                List<T_GEND_MODELO_AERO_INSPECCION> l_ModeloAeronave = new List<T_GEND_MODELO_AERO_INSPECCION>();
                if (list_Modelo != null)
                {
                    foreach (T_GEND_MODELO_AERO_INSPECCION objModelo in list_Modelo)
                    {
                        T_GEND_MODELO_AERO_INSPECCION o_Modelo = new T_GEND_MODELO_AERO_INSPECCION();
                        o_Modelo.ID_INSPECCION_LISTA_DSA = objModelo.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objModelo.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Modelo.ID_MODELO_TIPO_AERONAVE = DataUtil.ObjectToIntTryParse(objModelo.ID_MODELO_TIPO_AERONAVE);
                        l_ModeloAeronave.Add(o_Modelo);
                    }
                }

                var xEleModeloAeronave = new XElement("ROW",
                            from emp in l_ModeloAeronave
                            select new XElement("T_GEND_MODELO_AERO_INSPECCION",
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_MODELO_TIPO_AERONAVE", emp.ID_MODELO_TIPO_AERONAVE)
                                       ));

                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));

                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_inserta_lv_no_prog_aga(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));

                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_actualiza_list_verifica(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    result["Id_Inspeccion_Aeronave"] = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                    result["Id_Actividad"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS;
                }

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    //}
                    /*else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion_Aeronave = CShrapEncryption.EncryptString(result["Id_Inspeccion_Aeronave"].ToString(), VariablesWeb.AuthKey),
                Id_Actividad = CShrapEncryption.EncryptString(result["Id_Actividad"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }

        [UserSystemAttribute]
        public ActionResult IndexRBS(string Index = "")
        {
            //12830, 12834, 12835, 12836, 12831, 12838, 12837, 12839, 12840, 12841, 12850, 12854
            //12859,12860,12861,12862,12863,12864
            //BASE OMA 12865
            //12868
            //12875
            //Index = CShrapEncryption.EncryptString("12829", VariablesWeb.AuthKey);
            //T_GENM_INSPECCION_LISTA_DSA o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

            o_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS = Index;



            o_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_get_datos_lista_rbs(o_INSPECCION_LISTA_DSA);

            if (DataUtil.NullString(o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA).Trim().Equals(string.Empty))
            {
                return View("IndexDefault", o_INSPECCION_LISTA_DSA);
            }
            else
            {
                o_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA = o_INSPECCION_LISTA_DSA.o_T_GENM_LISTA_VERIFICACION_DSA.XID_LISTA_VERIFICACION_DSA;
            }

            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_COMBUSTIBLE.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadConsumoCombustible).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_PESO.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadPeso).ToList();
            o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA = o_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.T_MAE_UNIDAD_TEMPERATURA.Where(p => p.ID_TIPO_UNIDAD_MEDIDA == Id_TipoUnidadFrecuencia).ToList();

            o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS = o_INSPECCION_LISTA_DSA.T_MAE_TIPO_LUGAR_DS.Where(p => p.ID_TIPO_LUGAR_DS != (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual).ToList();

            if (!o_INSPECCION_LISTA_DSA.FLG_INSPECCION_LISTA)
            {
                o_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR);
            }


            if (o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FOTO_INSPECTOR = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.l_GEND_FIRMA_INSP_LISTA_DSA[0].FIRMA as byte[]);
            }

            if (o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO.Count() > 0)
            {
                o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FOTO_INSPECCIONADO = Convert.ToBase64String(o_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.l_T_GEND_FIRMA_INSPECCIONADO[0].FIRMA as byte[]);
            }

            /* AGREGAR TODOS A LISTA DE VERIFICACION*/
            T_GEND_LISTA_ASOCIADA_DSA o_Lista_Verificacion = new T_GEND_LISTA_ASOCIADA_DSA();
            o_Lista_Verificacion.XID_LISTA_ASOCIADA_DSA = "0";
            o_Lista_Verificacion.ID_LISTA_ASOCIADA_DSA = 0;
            o_Lista_Verificacion.DESCRIPCION = "TODOS";
            o_Lista_Verificacion.NOMBRE_LISTA = "";
            o_INSPECCION_LISTA_DSA.l_T_GEND_LISTA_ASOCIADA_DSA.Add(o_Lista_Verificacion);
             
            /* DATOS DISCREPANCIA*/
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA();
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA = new T_GENM_DISCREPANCIA_LN().prd_get_datos_discrepancia(Index);
            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.FLG_HABILITA_DISCREPANCIA = o_INSPECCION_LISTA_DSA.FLG_HAB_DISCREPANCIA;


            /* DATOS OFICIO*/
            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_get_datos_oficio(Index);

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            //o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_INSPECCION_LISTA_DSA.FECHA_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.FECHA_INSPECCION.Year.ToString();
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se realizó la Inspección de " + o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.DESC_TIPO_INSPECCION + " de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada deberá presentar a la DSA el levantamiento de la(s) discrepancia(s) encontradas dentro de los plazos arriba indicado(s). ";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Asimismo, deberá informar sobre las acciones preventivas que ha tomado.";

            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
            o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";

            o_INSPECCION_LISTA_DSA.o_T_GENM_DISCREPANCIA.o_T_GENM_DOC_DISCREP.DESCRIPCION = o_INSPECCION_LISTA_DSA.o_T_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO;

            switch (o_INSPECCION_LISTA_DSA.o_T_GEND_ACTIVIDAD_DS.ID_COORDINACION_TECNICA)
            {
                case ((int)EnumCoordinacionTecnica.Aeronavegavilidad): return View("IndexRBS", o_INSPECCION_LISTA_DSA);
                case ((int)EnumCoordinacionTecnica.Operaciones): return View("IndexRBS", o_INSPECCION_LISTA_DSA);
                default: return View("IndexDefault", o_INSPECCION_LISTA_DSA);

            }
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveListaRBS(T_GENM_INSPECCION_LISTA_DSA o_T_GENM_INSPECCION_LISTA_DSA, T_GENM_INSPECCION_AERONAVE o_T_GENM_INSPECCION_AERONAVE, List<T_GEND_TRIPULANTE_INSPECCION> list_Personal_Aeronautico, List<T_GEND_RESPONSABLE_INSPECCION> list_Representante, List<T_GEND_ITEM_INSP_LISTA_DSA> list_Contenido, List<T_GEND_MODELO_AERO_INSPECCION> list_Modelo, List<T_GEND_ITEM_LIST_CONTENEDOR> list_Detalle_Contenido, List<string> l_Firma, T_GEND_FIRMA_INSPECCIONADO o_T_GEND_FIRMA_INSPECCIONADO, string flg_Insertar, bool flg_correo, List<T_GENM_RESULT_EST_REQ_RBS> l_Cumplimiento, List<T_GENM_RESULT_IMPL_IDR_RBS> l_Implementacion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> result_correo = new Dictionary<string, object>();

            bool flg_discre = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
            string Id_Plan = o_T_GENM_INSPECCION_LISTA_DSA.XID_PLAN_VIGILANCIA_DS;
            byte[] imageBytes = null;
            byte[] imageBytesInspec = null;

            string message = "";

            try
            {
                string firma = l_Firma[1];

                //MemoryStream ms = new MemoryStream(imageBytes, 0, imageBytes.Length);

                T_GENM_INSPECCION_LISTA_DSA o_GENM_GENM_INSPECCION_LISTA_DSA = new T_GENM_INSPECCION_LISTA_DSA();

                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA = new T_GEND_FIRMA_INSP_LISTA_DSA();



                //FIRMA       
                if (o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA)
                {
                    imageBytes = Convert.FromBase64String(firma);
                }
                else
                {
                    imageBytes = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSP_LISTA_DSA.FIRMA = imageBytes;

                //FIRMA INSPECCIONADO
                if (o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO)
                {
                    imageBytesInspec = Convert.FromBase64String(o_T_GEND_FIRMA_INSPECCIONADO.FOTO_INSPECCIONADO);
                }
                else
                {
                    imageBytesInspec = Convert.FromBase64String(System.Configuration.ConfigurationManager.AppSettings["no_firma_inspeccion"].ToString());
                }


                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO = new T_GEND_FIRMA_INSPECCIONADO();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.ID_TIPO_DOCUMENTO = o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GEND_FIRMA_INSPECCIONADO.XID_TIPO_DOCUMENTO.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP = o_T_GEND_FIRMA_INSPECCIONADO.NOMBRE_INSP;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_PATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.APELLIDO_MATERNO_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_TIPO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.DESC_CARGO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_DOCUMENTO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.NUMERO_TELEFONO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.OBSERVACION_INSP);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO = DataUtil.ObjectToStringTryParse(o_T_GEND_FIRMA_INSPECCIONADO.CORREO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMO_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO = o_T_GEND_FIRMA_INSPECCIONADO.FLG_FIRMA_INSPECCIONADO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.FIRMA = imageBytesInspec;

                /* Inspeccion Lista*/
                o_GENM_GENM_INSPECCION_LISTA_DSA.FEC_REG = Variables.FechaHoy;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_ESTADO = true;
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR = o_T_GENM_INSPECCION_LISTA_DSA.FLG_INSERTAR;

                o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION;
                //o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_ACTIVIDAD_DS = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_ACTIVIDAD_DS.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION = o_T_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.HORA_INICIO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.HORA_INICIO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_APROBACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_APROBACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_CALIFICACION = o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_TIPO_CALIFICACION.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.OBSERVACION_INSPECCION);
                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_SATISFACTORIA;
                o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LISTA_VERIFICACION_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LISTA_VERIFICACION_DSA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.NUMERO_OI = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.NUMERO_OI);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LATITUD_GMS);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GD);
                o_GENM_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.LONGITUD_GMS);

                o_GENM_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA = o_T_GENM_INSPECCION_LISTA_DSA.FLG_FIRMA_LISTA;

                int Id_Tipo_Lugar = o_T_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR;

                if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Aerodromo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_AERODROMO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Helipuerto)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_INICIO);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_LISTA_DSA.ID_HELIPUERTO_FIN);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ubigeo)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XPROVINCIA.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO == null ? "" : CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XDISTRITO.Trim(), VariablesWeb.AuthKey);
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = 0;
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Lugar_Extranjero)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }
                else if (Id_Tipo_Lugar == (int)EnumInspeccionTipoLugar.Id_Ciudad_Actual)
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_TIPO_LUGAR = Id_Tipo_Lugar;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_INICIO = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_FIN = 0;
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDEPARTAMENTO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XPROVINCIA = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.XDISTRITO = "";
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_PAIS = o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_PAIS.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_LUGAR_CIUDAD = o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_LUGAR_CIUDAD.Trim(), VariablesWeb.AuthKey));
                }

                //Aeronave Inspeccion
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE = new T_GENM_INSPECCION_AERONAVE();
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_AERONAVE, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_LISTA_DSA = o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.MATRICULA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_SERIE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_SERIE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_FABRICANTE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_FABRICANTE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_MODELO_PA = o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_MODELO_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_TIPO_AERONAVE_PA = o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_AERONAVE.XID_TIPO_AERONAVE_PA.Trim(), VariablesWeb.AuthKey));
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_FABRICANTE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_MODELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.DESC_TIPO_AERONAVE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.NRO_VUELO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.NRO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.COMBUSTIBLE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.PESO_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE = Convert.ToDecimal(o_T_GENM_INSPECCION_AERONAVE.TEMPERATURA_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_COMBUSTIBLE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_PESO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.ID_UNIDAD_DESPEGUE);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MINUTO_VUELO = DataUtil.ObjectToIntTryParse(o_T_GENM_INSPECCION_AERONAVE.MINUTO_VUELO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_SALIDA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_SALIDA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.HORA_LLEGADA = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.HORA_LLEGADA);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO) == "" ? "01/01/1900" : DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.XFECHA_CERTIFICADO);
                o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE = DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_AERONAVE.FLG_VENCIDO_AERONAVE);

                //Personal Aeronautico
                List<T_GEND_TRIPULANTE_INSPECCION> l_Personal_Aeronautico = new List<T_GEND_TRIPULANTE_INSPECCION>();

                if (list_Personal_Aeronautico != null)
                {
                    foreach (T_GEND_TRIPULANTE_INSPECCION objTripulante in list_Personal_Aeronautico)
                    {
                        T_GEND_TRIPULANTE_INSPECCION o_Tripulante = new T_GEND_TRIPULANTE_INSPECCION();

                        if (DataUtil.NullString(objTripulante.XID_TRIPULANTE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Tripulante.ID_TRIPULANTE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TRIPULANTE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Tripulante.ID_INSPECCION_LISTA_DSA = objTripulante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_PERSONAL_AERONAUTICO = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_PERSONAL_AERONAUTICO, VariablesWeb.AuthKey));
                        o_Tripulante.ID_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.ID_NACIONALIDAD = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_NACIONALIDAD, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_FUNCION = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_FUNCION, VariablesWeb.AuthKey));
                        o_Tripulante.ID_TIPO_LICENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(objTripulante.XID_TIPO_LICENCIA, VariablesWeb.AuthKey));
                        o_Tripulante.NOMBRES_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.NOMBRES_TRIP);
                        o_Tripulante.APELLIDO_PATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_PATERNO_TRIP);
                        o_Tripulante.APELLIDO_MATERNO_TRIP = DataUtil.ObjectToStringTryParse(objTripulante.APELLIDO_MATERNO_TRIP);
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
                            select new XElement("T_GEND_TRIPULANTE_INSPECCION",
                                           new XElement("ID_TRIPULANTE_INSPECCION", emp.ID_TRIPULANTE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("ID_NACIONALIDAD", emp.ID_NACIONALIDAD),
                                           new XElement("ID_TIPO_FUNCION", emp.ID_TIPO_FUNCION),
                                           new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                           new XElement("NOMBRES_TRIP", emp.NOMBRES_TRIP),
                                           new XElement("APELLIDO_PATERNO_TRIP", emp.APELLIDO_PATERNO_TRIP),
                                           new XElement("APELLIDO_MATERNO_TRIP", emp.APELLIDO_MATERNO_TRIP),
                                           new XElement("DESC_NACIONALIDAD", emp.DESC_NACIONALIDAD),
                                           new XElement("DESC_TIPO_FUNCION", emp.DESC_TIPO_FUNCION),
                                           new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                           new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                           new XElement("XFECHA_APTO_MEDICO", emp.XFECHA_APTO_MEDICO),
                                           new XElement("FLG_VENCIDO_TRIPULANTE", emp.FLG_VENCIDO_TRIPULANTE)
                                       ));


                //Representante
                List<T_GEND_RESPONSABLE_INSPECCION> l_Representante = new List<T_GEND_RESPONSABLE_INSPECCION>();

                if (list_Representante != null)
                {
                    foreach (T_GEND_RESPONSABLE_INSPECCION objRepresentante in list_Representante)
                    {
                        T_GEND_RESPONSABLE_INSPECCION o_Representante = new T_GEND_RESPONSABLE_INSPECCION();

                        if (DataUtil.NullString(objRepresentante.XID_RESPONSABLE_INSPECCION).Trim().Equals(string.Empty))
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = 0;
                        }
                        else
                        {
                            o_Representante.ID_RESPONSABLE_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_RESPONSABLE_INSPECCION, VariablesWeb.AuthKey));
                        }

                        o_Representante.ID_INSPECCION_LISTA_DSA = objRepresentante.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Representante.ID_TIPO_DOCUMENTO = Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_TIPO_DOCUMENTO, VariablesWeb.AuthKey));
                        o_Representante.ID_CARGO = 0;//Convert.ToInt32(CShrapEncryption.DecryptString(objRepresentante.XID_CARGO, VariablesWeb.AuthKey));
                        o_Representante.NOMBRES_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.NOMBRES_RESP).ToUpper();
                        o_Representante.APELLIDO_PATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_PATERNO_RESP).ToUpper();
                        o_Representante.APELLIDO_MATERNO_RESP = DataUtil.ObjectToStringTryParse(objRepresentante.APELLIDO_MATERNO_RESP).ToUpper();
                        o_Representante.DESC_TIPO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_TIPO_DOCUMENTO).ToUpper();
                        o_Representante.DESC_CARGO = DataUtil.ObjectToStringTryParse(objRepresentante.DESC_CARGO).ToUpper();
                        o_Representante.NUMERO_DOCUMENTO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_DOCUMENTO);
                        o_Representante.NUMERO_TELEFONO = DataUtil.ObjectToStringTryParse(objRepresentante.NUMERO_TELEFONO);
                        o_Representante.CORREO = DataUtil.ObjectToStringTryParse(objRepresentante.CORREO);
                        l_Representante.Add(o_Representante);
                    }

                }

                var xEleRepresentante = new XElement("ROW",
                            from emp in l_Representante
                            select new XElement("T_GEND_RESPONSABLE_INSPECCION",
                                           new XElement("ID_RESPONSABLE_INSPECCION", emp.ID_RESPONSABLE_INSPECCION),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_TIPO_DOCUMENTO", emp.ID_TIPO_DOCUMENTO),
                                           new XElement("ID_CARGO", emp.ID_CARGO),
                                           new XElement("NOMBRES_RESP", emp.NOMBRES_RESP),
                                           new XElement("APELLIDO_PATERNO_RESP", emp.APELLIDO_PATERNO_RESP),
                                           new XElement("APELLIDO_MATERNO_RESP", emp.APELLIDO_MATERNO_RESP),
                                           new XElement("DESC_TIPO_DOCUMENTO", emp.DESC_TIPO_DOCUMENTO),
                                           new XElement("DESC_CARGO", emp.DESC_CARGO),
                                           new XElement("NUMERO_DOCUMENTO", emp.NUMERO_DOCUMENTO),
                                           new XElement("NUMERO_TELEFONO", emp.NUMERO_TELEFONO),
                                           new XElement("CORREO", emp.CORREO)
                                       ));

                //Contenido
                List<T_GEND_ITEM_INSP_LISTA_DSA> l_Contenido = new List<T_GEND_ITEM_INSP_LISTA_DSA>();
                if (list_Contenido != null)
                {
                    foreach (T_GEND_ITEM_INSP_LISTA_DSA objContenido in list_Contenido)
                    {
                        T_GEND_ITEM_INSP_LISTA_DSA o_Contenido = new T_GEND_ITEM_INSP_LISTA_DSA();

                        if (DataUtil.NullString(objContenido.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Contenido.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Contenido.ID_INSPECCION_LISTA_DSA = objContenido.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objContenido.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Contenido.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_RESULTADO_LISTA_DSA);
                        o_Contenido.ID_ORI_PEL_IDR = DataUtil.ObjectToIntTryParse(objContenido.ID_ORI_PEL_IDR);
                        o_Contenido.ID_CONTENIDO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objContenido.ID_CONTENIDO_LISTA_DSA);
                        o_Contenido.OBSERVACION = DataUtil.ObjectToStringTryParse(objContenido.OBSERVACION);
                        l_Contenido.Add(o_Contenido);
                    }
                }

                var xEleContenido = new XElement("ROW",
                            from emp in l_Contenido
                            select new XElement("T_GEND_ITEM_INSP_LISTA_DSA",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("ID_ORI_PEL_IDR", emp.ID_ORI_PEL_IDR),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA),
                                           new XElement("OBSERVACION", emp.OBSERVACION)
                                       ));

                //Modelos Aeronaves
                List<T_GEND_MODELO_AERO_INSPECCION> l_ModeloAeronave = new List<T_GEND_MODELO_AERO_INSPECCION>();
                if (list_Modelo != null)
                {
                    foreach (T_GEND_MODELO_AERO_INSPECCION objModelo in list_Modelo)
                    {
                        T_GEND_MODELO_AERO_INSPECCION o_Modelo = new T_GEND_MODELO_AERO_INSPECCION();
                        o_Modelo.ID_INSPECCION_LISTA_DSA = objModelo.XID_INSPECCION_LISTA_DSA == null ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(objModelo.XID_INSPECCION_LISTA_DSA, VariablesWeb.AuthKey));
                        o_Modelo.ID_MODELO_TIPO_AERONAVE = DataUtil.ObjectToIntTryParse(objModelo.ID_MODELO_TIPO_AERONAVE);
                        l_ModeloAeronave.Add(o_Modelo);
                    }
                }

                var xEleModeloAeronave = new XElement("ROW",
                            from emp in l_ModeloAeronave
                            select new XElement("T_GEND_MODELO_AERO_INSPECCION",
                                           new XElement("ID_INSPECCION_LISTA_DSA", emp.ID_INSPECCION_LISTA_DSA),
                                           new XElement("ID_MODELO_TIPO_AERONAVE", emp.ID_MODELO_TIPO_AERONAVE)
                                       ));

                //Detalle del Contenido
                List<T_GEND_ITEM_LIST_CONTENEDOR> l_Item_List_Contenedor = new List<T_GEND_ITEM_LIST_CONTENEDOR>();
                if (list_Detalle_Contenido != null)
                {
                    foreach (T_GEND_ITEM_LIST_CONTENEDOR objItemContenedor in list_Detalle_Contenido)
                    {
                        T_GEND_ITEM_LIST_CONTENEDOR o_Item_List_Contenedor = new T_GEND_ITEM_LIST_CONTENEDOR();

                        if (DataUtil.NullString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA).Trim().Equals(string.Empty))
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = 0;
                        }
                        else
                        {
                            o_Item_List_Contenedor.ID_ITEM_INSP_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_ITEM_INSP_LISTA_DSA, VariablesWeb.AuthKey));
                        }

                        o_Item_List_Contenedor.ID_DET_CONTENEDOR_DSA = objItemContenedor.ID_DET_CONTENEDOR_DSA;
                        o_Item_List_Contenedor.ID_CONTENIDO_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(objItemContenedor.XID_CONTENIDO_LISTA_DSA, VariablesWeb.AuthKey));
                        l_Item_List_Contenedor.Add(o_Item_List_Contenedor);
                    }
                }

                var xEleItemContenedor = new XElement("ROW",
                            from emp in l_Item_List_Contenedor
                            select new XElement("T_GEND_ITEM_LIST_CONTENEDOR",
                                           new XElement("ID_ITEM_INSP_LISTA_DSA", emp.ID_ITEM_INSP_LISTA_DSA),
                                           new XElement("ID_DET_CONTENEDOR_DSA", emp.ID_DET_CONTENEDOR_DSA),
                                           new XElement("ID_CONTENIDO_LISTA_DSA", emp.ID_CONTENIDO_LISTA_DSA)
                                       ));

                //Cumplimiento
                List<T_GENM_RESULT_EST_REQ_RBS> lista_Estado_Requisito = new List<T_GENM_RESULT_EST_REQ_RBS>();
                if (l_Cumplimiento != null)
                {
                    foreach (var objDatos in l_Cumplimiento)
                    {
                        T_GENM_RESULT_EST_REQ_RBS o_Datos = new T_GENM_RESULT_EST_REQ_RBS();
                        o_Datos.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(objDatos.ID_LISTA_VERIFICACION_DSA);
                        o_Datos.ID_RESULTADO_LISTA_DSA = DataUtil.ObjectToIntTryParse(objDatos.ID_RESULTADO_LISTA_DSA);
                        o_Datos.TOTAL = DataUtil.ObjectToIntTryParse(objDatos.TOTAL);
                        lista_Estado_Requisito.Add(o_Datos);
                    }
                }

                var xEleEstadoReq = new XElement("ROW",
                            from emp in lista_Estado_Requisito
                            select new XElement("T_GENM_RESULT_EST_REQ_RBS",
                                           new XElement("ID_LISTA_VERIFICACION_DSA", emp.ID_LISTA_VERIFICACION_DSA),
                                           new XElement("ID_RESULTADO_LISTA_DSA", emp.ID_RESULTADO_LISTA_DSA),
                                           new XElement("TOTAL", emp.TOTAL)
                                       ));

                //Implementacion
                List<T_GENM_RESULT_IMPL_IDR_RBS> lista_Implementa_Idr = new List<T_GENM_RESULT_IMPL_IDR_RBS>();
                if (l_Implementacion != null)
                {
                    foreach (var objDatos in l_Implementacion)
                    {
                        T_GENM_RESULT_IMPL_IDR_RBS o_Datos = new T_GENM_RESULT_IMPL_IDR_RBS();
                        o_Datos.ID_LISTA_VERIFICACION_DSA = DataUtil.ObjectToIntTryParse(objDatos.ID_LISTA_VERIFICACION_DSA);
                        o_Datos.ID_ESTADO_RBS = DataUtil.ObjectToIntTryParse(objDatos.ID_ESTADO_RBS);
                        o_Datos.TOTAL = DataUtil.ObjectToIntTryParse(objDatos.TOTAL);
                        lista_Implementa_Idr.Add(o_Datos);
                    }
                }

                var xEleImpleIdr = new XElement("ROW",
                            from emp in lista_Implementa_Idr
                            select new XElement("T_GENM_RESULT_IMPL_IDR_RBS",
                                           new XElement("ID_LISTA_VERIFICACION_DSA", emp.ID_LISTA_VERIFICACION_DSA),
                                           new XElement("ID_ESTADO_RBS", emp.ID_ESTADO_RBS),
                                           new XElement("TOTAL", emp.TOTAL)
                                       ));

                //Generar QR
                string UrlInspeccionLista = Variables.UrlSoft + "?Index=" + DataUtil.ObjectToStringTryParse(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA);

                o_GENM_GENM_INSPECCION_LISTA_DSA.CODGO_QR = Convert.FromBase64String(GenerateQR.DownloadQR(UrlInspeccionLista));

                if (DataUtil.NullString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_insertar_list_rbs(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor, xEleEstadoReq, xEleImpleIdr);
                }
                else
                {
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION_LISTA_DSA.Trim(), VariablesWeb.AuthKey));
                    o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_INSPECCION_LISTA_DSA.XID_INSPECCION.Trim(), VariablesWeb.AuthKey));


                    result = new T_GENM_INSPECCION_LISTA_DSA_LN().prd_actualiza_list_rbs(o_GENM_GENM_INSPECCION_LISTA_DSA, xEleTripulante, xEleRepresentante, xEleContenido, xEleModeloAeronave, xEleItemContenedor, xEleEstadoReq, xEleImpleIdr);
                    result["Id_Inspeccion_Lista"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA;
                    result["Id_Inspeccion"] = o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION;
                    result["Id_Inspeccion_Aeronave"] = o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.ID_INSPECCION_AERONAVE;
                }

                if (flg_envio_correo && flg_correo)
                {
                    //bool flg_email = DataUtil.IsValidEmail(o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO);


                    //if (flg_email)
                    //{
                    string EmailToAddress = "";

                    StringBuilder messageCorreo = new StringBuilder();
                    messageCorreo.Append("<p>Buen dia Estimad@, <br>");
                    messageCorreo.Append("Se hace conocimiento que el día " + DataUtil.DateToStrDMY(o_GENM_GENM_INSPECCION_LISTA_DSA.FECHA_INSPECCION) + " se realizó la Inspeccion de " + o_GENM_GENM_INSPECCION_LISTA_DSA.DESC_TIPO_INSPECCION);
                    messageCorreo.Append(DataUtil.ObjectToStringTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA).Equals(string.Empty) == true ? "." : "(a la aeronave:  Matricula: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.MATRICULA + "; Modelo: " + o_GENM_GENM_INSPECCION_LISTA_DSA.o_GENM_INSPECCION_AERONAVE.DESC_MODELO + ").");
                    messageCorreo.Append("<br><br><img src=" + logo + " /><p align='left'><font size='2px'><strong>Dirección de Seguridad Aeronautica<br />Dirección General de Aeronáutica Civil<br /></strong></font> </p>");

                    int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
                    List<T_GENM_USUARIO> l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_mail_inspector_dsa(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECTOR_REGISTRA, Id_Coordinacion_Tecnica);

                    CCorreo mail = new CCorreo();
                    EmailToAddress = o_GENM_GENM_INSPECCION_LISTA_DSA.o_T_GEND_FIRMA_INSPECCIONADO.CORREO.Trim();

                    string Id_Inspeccion_Lista = CShrapEncryption.EncryptString(DataUtil.ObjectToIntTryParse(o_GENM_GENM_INSPECCION_LISTA_DSA.ID_INSPECCION_LISTA_DSA).ToString(), VariablesWeb.AuthKey);
                    byte[] ArrayReport = ReportArray(Id_Inspeccion_Lista);

                    result_correo = mail.EnviarArchivoAdjuntoMultiplesDestinatarios(EmailToAddress.ToLower().Trim(), mail.CorreoSerializado(l_T_Genm_Usuario), "CHECK LIST", messageCorreo, "CHECKLIST.pdf", "", "", ArrayReport);

                    if (!(bool)result_correo["flag"])
                    {
                        lista.Add("*", "Se detectó un error al enviar el correo." + result_correo["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);

                    }
                    else
                    {
                        message = "Se procedió a enviar una constancia a su correo";
                    }


                    //}
                    /*else
                    {
                        lista.Add("*", "El correo electronico es incorrecto");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }*/
                }
                else
                {
                    message = "Se procedió a enviar una constancia a su correo";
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
                flag_satis = flg_discre,
                Id_Plan_DS = Id_Plan,
                message = message,
                Id_Inspeccion_Lista = CShrapEncryption.EncryptString(result["Id_Inspeccion_Lista"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion = CShrapEncryption.EncryptString(result["Id_Inspeccion"].ToString(), VariablesWeb.AuthKey),
                Id_Inspeccion_Aeronave = CShrapEncryption.EncryptString(result["Id_Inspeccion_Aeronave"].ToString(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);
        }


    }
}
