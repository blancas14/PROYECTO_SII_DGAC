using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class ReiterativoController : baseController
    {
        //
        // GET: /Reiterativo/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult Reiterativo(string Reiterativo = "", string XINPECCION = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            T_GENM_OFICIO_INSPECCION o_GENM_OFICIO_INSPECCION = null;

            T_GENM_INSPECCION o_GENM_INSPECCION = new T_GENM_INSPECCION();
            //var o_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION();
            o_GENM_INSPECCION.XINSPECCION = XINPECCION;
            o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
            ViewBag.ListaAcronimo = new T_MAE_ACRONIMO_LN().prd_select_acronimo();
            ViewBag.ListaContacto = new T_GENM_CONTACTO_LN().prd_select_contacto_cargo(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);

           // o_Oficio_Inspeccion.T_OFICIOS_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_select_numero_oficio(o_GENM_INSPECCION.XINSPECCION);
           //

            
            
            //
            string Id_Oficio_Inspeccion = "";
            string Id_Inspeccion_Avsec = "";
            
            if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
            {
                 Id_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Ofi_Reite_Avse(o_GENM_INSPECCION.XINSPECCION);
                 Id_Inspeccion_Avsec = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_inspecciones_avsec(Id_Oficio_Inspeccion);

                 List<string> Id_Insp_Avsec = new List<string>();

                 foreach (var item in Id_Inspeccion_Avsec.Split(','))
                 {
                     var itemValue = CShrapEncryption.DecryptString(item.Trim(), VariablesWeb.AuthKey);

                     Id_Insp_Avsec.Add(itemValue);
                 }

                 ViewBag.ListaOficios = new T_GENM_OFICIO_INSPECCION_LN().prd_select_num_oficio_avsec(String.Join(",", Id_Insp_Avsec.ToArray()));
            }
            else
            {
                Id_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio_Reite(o_GENM_INSPECCION.XINSPECCION);
                Id_Inspeccion_Avsec = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_inspecciones_avsec(Id_Oficio_Inspeccion);
                ViewBag.ListaOficios = new T_GENM_OFICIO_INSPECCION_LN().prd_select_numero_oficio(o_GENM_INSPECCION.XINSPECCION);
            }

            var Id_DirectorDSA = ConfigurationManager.AppSettings["IdDirectorDSA"];

            string numero_oficio_completo = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Numero_Oficio(Id_Oficio_Inspeccion);
            ///Oficio = Id_Oficio_Inspeccion;
            //ViewData["ESTADO_PENDIENTE_"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumEstadoDiscrepancia.Id_Pendiente), VariablesWeb.AuthKey).ToString();
            //ViewData["ESTADO_DESC_PENDIENTE_"] = "PENDIENTE";
            ViewBag.ListaxContacto = new List<T_GENM_CONTACTO>();
           // ViewBag.ListaxTrabajador = new T_GENM_TRABAJADOR_LN().prd_sel_trabajador_copia(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
            ViewBag.ListaFirmaOficio = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_firma_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR), DataUtil.ObjectToIntTryParse(Id_DirectorDSA));
            ViewBag.ListaCargoFirma = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_cargo_firma_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, (int)EnumCargoTrabajador.Id_Cargo_DirectorDSA, (int)EnumCargoTrabajador.Id_Cargo_DirectorAvsec, (int)EnumCargoTrabajador.Id_Inspector, (int)EnumCargoTrabajador.Id_Cargo_IPM, (int)EnumCargoTrabajador.Id_Cargo_IPO, (int)EnumCargoTrabajador.Id_Cargo_CT_AVSEC);

            var Id_CT_AVSEC = ConfigurationManager.AppSettings["IdCT_AVSEC"];

            int Director = DataUtil.ObjectToIntTryParse(Id_CT_AVSEC);
            int Cargo_Dir_Avsec = (int)EnumCargoTrabajador.Id_Cargo_CT_AVSEC;
            ViewData["X_ID_DIRECTOR"] = CShrapEncryption.EncryptString(Director.ToString(), VariablesWeb.AuthKey);
            ViewData["X_CARGO_DIRECTOR"] = CShrapEncryption.EncryptString(Cargo_Dir_Avsec.ToString(), VariablesWeb.AuthKey);


            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            string siglas_abreviatura = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_sigla_coordinacion(anio, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            string direccion_oficio = new T_GENM_OFICIO_INSPECCION_LN().prd_oficio_direccion(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);

            if (Reiterativo.Trim().Equals(string.Empty))
            {
                
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "REITERATIVO";
                o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = " ";
                o_GENM_OFICIO_INSPECCION.XID_OFICIO_REFERENCIA = Id_Oficio_Inspeccion;
                o_GENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = numero_oficio_completo;
                o_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + siglas_abreviatura;
                o_GENM_OFICIO_INSPECCION.DIRECCION_OFICIO = direccion_oficio;
                o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.ToString("dd/MM/yyyy");
                o_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;

                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Es grato dirigirme a usted, a fin de informarle que el";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "del presente se ha efectuado una Inspección / Auditoría en la " + o_GENM_INSPECCION.DES_LUGAR_TRAMO + " encontrándose las siguientes discrepancias:";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto, es preciso indicar que para dar respuesta al presente oficio, su representada deberá remitir a esta DGAC, un plan de acciones correctivas dentro de ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "los diez (10) días útiles siguientes, contados a partir del día siguiente de la recepción del presente documento, utilizando el Formato del Plan de Acciones Correctivas ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "(PAC), que podrá descargar a través de la página Web de la DGAC (https://portal.mtc.gob.pe/transportes/aeronautica_civil/seguridad_aeronautica/seguridad_aviacion.html), ingresando en la sección ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Información Complementaria / Seguridad Aeronáutica / Seguridad de la Aviación y Mercancías Peligrosas, y dentro de esta sección ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "buscar el formato del Plan de Acciones Correctivas.";
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Tengo a bien dirigirme a usted, para comunicar que el";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "del presente se ha efectuado una Inspección a los Servicios de Navegación Aérea detectándose discrepancias que pueden afectar la seguridad o la eficiencia de los servicios, tales discrepancias se detallan en el Anexo Nro. 1 del presente.";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Al respecto, su representada, dentro de 10 días útiles después de la recepción del presente documento, deberá presentar un análisis de riesgo relacionado a las discrepancias encontradas, ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "así mismo deberá adjuntar el plan de acción para la subsanación de las mismas, detallando el plan de trabajo, el responsable y las fechas estimadas de resolución para cada uno de los puntos referidos en dicho anexo, ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "considerando plazos razonables que deberán estar acordes a la matriz de tolerabilidad del riesgo de acuerdo a lo definido en su Manual SMS 2016, para garantizar la seguridad y continuidad de los servicios.";
                }
                else
                {
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "del presente se realizó una Inspección de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada en un plazo no mayor a 10 días después de recibido el presente documento, deberá presentar a la DSA el levantamiento de la discrepancia, asimismo ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "deberá informar sobre las acciones preventivas que su representada ha tomado en relación a las discrepancias encontrada.";
                }
                o_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
                o_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";
                o_GENM_OFICIO_INSPECCION.XNOMBRECOMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_GENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, VariablesWeb.AuthKey);
                o_GENM_OFICIO_INSPECCION.XCARGOCOMPLETO = "Inspector de " + VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
                o_GENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA = VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA;
                o_GENM_OFICIO_INSPECCION.T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_sel_trabajador_copia(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
                o_GENM_OFICIO_INSPECCION.T_GENM_CONTACTO = new List<T_GENM_CONTACTO>();
                o_GENM_OFICIO_INSPECCION.IN_INSP_AVSEC = Id_Inspeccion_Avsec;
            }
            else
            {
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "REITERATIVO";
                //o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = Oficio;
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_det_oficio_inspec(o_GENM_OFICIO_INSPECCION);
                o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.ToString("dd/MM/yyyy");
                o_GENM_OFICIO_INSPECCION.XNOMBRECOMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_GENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, VariablesWeb.AuthKey);
                o_GENM_OFICIO_INSPECCION.XCARGOCOMPLETO = "Inspector de " + VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;

           
            }
            return PartialView("../OficioInspeccion/_EditarOficio", o_GENM_OFICIO_INSPECCION);


        }

        [UserSystem]
        public ActionResult ReiterativoInspeccionBase(string Reiterativo = "", string InspeccionBase = "", string TipoInspeccion = "")
        {
            string XINPECCION = "";
            string XINSPECCIONBASE = "";

            int COORD = (int)EnumCoordinacionTecnica.Sin_Coordinacion;
            int DIR_COORD = (int)EnumDireccionCoordinacion.Sin_Direccion_Coordinacion;
            
            string SINCOORDINACION = CShrapEncryption.EncryptString(COORD.ToString(), VariablesWeb.AuthKey);
            string SINDIRECCIONCOORDINACION = CShrapEncryption.EncryptString(DIR_COORD.ToString(), VariablesWeb.AuthKey);
            

            List<T_GEND_INSPECCION_BASE_DETALLE> l_GEND_INSPECCION_BASE_DETALLE = new T_GEND_INSPECCION_BASE_DETALLE_LN().prd_sel_pag_inspeccion_base(InspeccionBase, 1, 10);
            bool valida_inspeccion = false;

            foreach (T_GEND_INSPECCION_BASE_DETALLE o_T_GEND_INSPECCION_BASE_DETALLE in l_GEND_INSPECCION_BASE_DETALLE)
            {
                if (o_T_GEND_INSPECCION_BASE_DETALLE.PLAN_MENSUAL.Equals("SI") && o_T_GEND_INSPECCION_BASE_DETALLE.INSPECCION.Equals("SI"))
                {
                    valida_inspeccion = true;
                    XINPECCION = o_T_GEND_INSPECCION_BASE_DETALLE.XID_INSPECCION;
                    XINSPECCIONBASE = o_T_GEND_INSPECCION_BASE_DETALLE.XID_INSPECCION_BASE;


                }
                else
                {
                    valida_inspeccion = false;
                    break;
                }
            }

            if(valida_inspeccion == true){
            
            T_GENM_OFICIO_INSPECCION o_GENM_OFICIO_INSPECCION = null;
            T_GENM_INSPECCION o_GENM_INSPECCION = new T_GENM_INSPECCION();
            o_GENM_INSPECCION.XINSPECCION = XINPECCION;
            o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
            ViewBag.ListaAcronimo = new T_MAE_ACRONIMO_LN().prd_select_acronimo();
            ViewBag.ListaContacto = new T_GENM_CONTACTO_LN().prd_select_contacto_cargo(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);



            ViewBag.ListaOficios = new T_GENM_OFICIO_INSPECCION_LN().prd_select_numero_oficio_base(InspeccionBase);
            
            //string Id_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio_Reite(o_GENM_INSPECCION.XINSPECCION);
            //string numero_oficio_completo = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Numero_Oficio(Id_Oficio_Inspeccion);
            
            
            ViewBag.ListaxContacto = new List<T_GENM_CONTACTO>();

            var Id_DirectorDSA = ConfigurationManager.AppSettings["IdDirectorDSA"];

            ViewBag.ListaFirmaOficio = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_firma_ds(SINCOORDINACION, Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR), DataUtil.ObjectToIntTryParse(Id_DirectorDSA));
            ViewBag.ListaCargoFirma = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_cargo_firma_ds(SINCOORDINACION, (int)EnumCargoTrabajador.Id_Cargo_DirectorDSA, (int)EnumCargoTrabajador.Id_Cargo_DirectorAvsec, (int)EnumCargoTrabajador.Id_Inspector, (int)EnumCargoTrabajador.Id_Cargo_IPM, (int)EnumCargoTrabajador.Id_Cargo_IPO, (int)EnumCargoTrabajador.Id_Cargo_CT_AVSEC);
           

            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            string siglas_abreviatura = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_sigla_coordinacion(anio, SINCOORDINACION);
            string direccion_oficio = new T_GENM_OFICIO_INSPECCION_LN().prd_oficio_direccion(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);

            string fecha_inspeccion_base = new T_GENM_OFICIO_INSPECCION_LN().prd_fecha_Oficio_Base(InspeccionBase);


            if (Reiterativo.Trim().Equals(string.Empty))
            {
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                

                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION_BASE = new T_GENM_INSPECCION_BASE();
                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION = o_GENM_INSPECCION;
                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION_BASE.XID_INSPECCION_BASE = InspeccionBase;
                o_GENM_OFICIO_INSPECCION.XID_INSPECCION = o_GENM_INSPECCION.XINSPECCION; 
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "REITERATIVO";
                o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = " ";
                //o_GENM_OFICIO_INSPECCION.XID_OFICIO_REFERENCIA = Id_Oficio_Inspeccion;
                //o_GENM_OFICIO_INSPECCION.NUMERO_OFICIO_COMPLETO = numero_oficio_completo;
                o_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + siglas_abreviatura;
                o_GENM_OFICIO_INSPECCION.DIRECCION_OFICIO = direccion_oficio;
                //o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.ToString("dd/MM/yyyy");
                o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = fecha_inspeccion_base;
                o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
                o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "del presente se realizó una Inspección de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
                o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Por lo expuesto; su representada en un plazo no mayor a 10 días después de recibido el presente documento, deberá presentar a la DSA el levantamiento de la discrepancia, asimismo ";
                o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "deberá informar sobre las acciones preventivas que su representada ha tomado en relación a las discrepancias encontrada.";
                o_GENM_OFICIO_INSPECCION.CONCLUSION_2 = "Sin otro particular, quedo de usted.";
                o_GENM_OFICIO_INSPECCION.CONCLUSION_3 = "Atentamente,";
                o_GENM_OFICIO_INSPECCION.XNOMBRECOMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_GENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, VariablesWeb.AuthKey);
                o_GENM_OFICIO_INSPECCION.XID_DIRECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.ID_PERSONA_NATURAL.ToString(), VariablesWeb.AuthKey);
                o_GENM_OFICIO_INSPECCION.XCARGOCOMPLETO = "Inspector de " + VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
                o_GENM_OFICIO_INSPECCION.XID_DIRECCION_COORDINACION = SINDIRECCIONCOORDINACION;
                o_GENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA = SINCOORDINACION;
                o_GENM_OFICIO_INSPECCION.T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_sel_trabajador_copia(SINCOORDINACION, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
                o_GENM_OFICIO_INSPECCION.T_GENM_CONTACTO = new List<T_GENM_CONTACTO>();
                o_GENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = TipoInspeccion;
            }
            else
            {
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "REITERATIVO";
                //o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = Oficio;
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_det_oficio_inspec(o_GENM_OFICIO_INSPECCION);
                o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.ToString("dd/MM/yyyy");
                o_GENM_OFICIO_INSPECCION.XNOMBRECOMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_GENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, VariablesWeb.AuthKey);
                o_GENM_OFICIO_INSPECCION.XCARGOCOMPLETO = "Inspector de " + VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
                
                o_GENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = TipoInspeccion;

            }
            return PartialView("../OficioInspeccion/_EditarOficioBase", o_GENM_OFICIO_INSPECCION);
            }
            else
            {
                return Json(new
                {
                    rpta = "1",
                    errores = Utiles.GetErrorsFromModelState(ModelState)
                }, JsonRequestBehavior.AllowGet);
            }

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveOficio(T_GENM_OFICIO_INSPECCION oOficio, List<T_GEND_REFERENCIA_OFICIO> objDataReiterativo, List<T_GEND_REFERENCIA_OFICIO_DIRIG> objDataReferencia, List<T_GEND_COPIA_OFICIO> objDataTrabajador, string objInspAvsec = "")
        {
            oOficio.FEC_ACT = DateTime.Now;
            oOficio.FEC_REG = DateTime.Now;
            //oInspeccion.NRO_CERTIFICADO = DataUtil.NullString(oInspeccion.NRO_CERTIFICADO);
            //oInspeccion.NOMBRE_BASE_PRINCIPAL = DataUtil.NullString(oInspeccion.NOMBRE_BASE_PRINCIPAL);
            //oInspeccion.DIRECCION_CERTIFICACION = DataUtil.NullString(oInspeccion.DIRECCION_CERTIFICACION);

            var valido = TryUpdateModel<T_GENM_OFICIO_INSPECCION>(oOficio);
            List<T_GEND_OFICIO_DISCREPANCIA> objDiscrepancia = new List<T_GEND_OFICIO_DISCREPANCIA>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            string Id_Oficio_Inspeccion = "";

            //if (valido)
            //{
            try
            {
                int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            
                if (oOficio.XID_OFICIO_INSPECCION.Trim().Equals(string.Empty))
                {
                    //Inserta Oficio
                    oOficio.FEC_REG = Variables.FechaHoy;
                    oOficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oOficio.FLG_ESTADO = true;
                    oOficio.SEGUIMIENTO = 1;
                    oOficio.ID_OFICIO_REFERENCIA =  Convert.ToInt32(CShrapEncryption.DecryptString(oOficio.XID_OFICIO_REFERENCIA, VariablesWeb.AuthKey));
                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_inserta_oficio_inspec(oOficio);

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
                        Id_Oficio_Inspeccion = Convert.ToString(result["Id_Oficio_Inspeccion"]);
                    }
                    

                    //Inserta Referencia Oficio

                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                    {
                        if (objDataReiterativo != null)
                        {
                            foreach (string objInspeccion in objInspAvsec.Split(','))
                            {
                                foreach (T_GEND_REFERENCIA_OFICIO o_T_Gend_referencia_oficio in objDataReiterativo)
                                {
                                    o_T_Gend_referencia_oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Gend_referencia_oficio.FEC_REG = Variables.FechaHoy;
                                    o_T_Gend_referencia_oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Gend_referencia_oficio.FEC_ACT = Variables.FechaHoy;
                                    o_T_Gend_referencia_oficio.FLG_ESTADO = true;
                                    o_T_Gend_referencia_oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                                    o_T_Gend_referencia_oficio.XID_INSPECCION = objInspeccion;
                                    new T_GEND_REFERENCIA_OFICIO_LN().prd_inserta_referencia_oficio(o_T_Gend_referencia_oficio);
                                }
                            }
                        }
                        
                    }
                    else
                    {
                        if (objDataReiterativo != null)
                        {
                            foreach (T_GEND_REFERENCIA_OFICIO o_T_Gend_referencia_oficio in objDataReiterativo)
                            {
                                o_T_Gend_referencia_oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_referencia_oficio.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_referencia_oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_referencia_oficio.FEC_ACT = Variables.FechaHoy;
                                o_T_Gend_referencia_oficio.FLG_ESTADO = true;
                                o_T_Gend_referencia_oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                                o_T_Gend_referencia_oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                                new T_GEND_REFERENCIA_OFICIO_LN().prd_inserta_referencia_oficio(o_T_Gend_referencia_oficio);
                            }
                        }

                    }

                    //Inserta Referencia Oficio Dirigido

                    if (objDataReferencia != null)
                    {
                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                        {
                            foreach (string objInspeccion in objInspAvsec.Split(','))
                            {
                                foreach (T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig in objDataReferencia)
                                {
                                    o_T_Gend_referencia_oficio_dirig.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Gend_referencia_oficio_dirig.FEC_REG = Variables.FechaHoy;
                                    o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                                    o_T_Gend_referencia_oficio_dirig.FLG_ESTADO = true;
                                    o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                                    o_T_Gend_referencia_oficio_dirig.XID_INSPECCION = objInspeccion;
                                    new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_inserta_refe_ofic_dirigido(o_T_Gend_referencia_oficio_dirig);
                                }
                            }
                        }
                        else
                        {
                            foreach (T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig in objDataReferencia)
                            {
                                o_T_Gend_referencia_oficio_dirig.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_referencia_oficio_dirig.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                                o_T_Gend_referencia_oficio_dirig.FLG_ESTADO = true;
                                o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                                o_T_Gend_referencia_oficio_dirig.XID_INSPECCION = oOficio.XID_INSPECCION;
                                new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_inserta_refe_ofic_dirigido(o_T_Gend_referencia_oficio_dirig);
                            }
                        }
                        
                    }

                    //Inserta Copia Oficio
                    if (objDataTrabajador != null)
                    {
                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                        {
                            foreach (string objInspeccion in objInspAvsec.Split(','))
                            {
                                foreach (T_GEND_COPIA_OFICIO o_T_Gend_copia_oficio in objDataTrabajador)
                                {
                                    o_T_Gend_copia_oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Gend_copia_oficio.FEC_REG = Variables.FechaHoy;
                                    o_T_Gend_copia_oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                    o_T_Gend_copia_oficio.FEC_ACT = Variables.FechaHoy;
                                    o_T_Gend_copia_oficio.FLG_ESTADO = true;
                                    o_T_Gend_copia_oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                                    o_T_Gend_copia_oficio.XID_INSPECCION = objInspeccion;
                                    new T_GEND_COPIA_OFICIO_LN().prd_inserta_copia_oficio(o_T_Gend_copia_oficio);
                                }
                            }
                        }
                        else
                        {
                            foreach (T_GEND_COPIA_OFICIO o_T_Gend_copia_oficio in objDataTrabajador)
                            {
                                o_T_Gend_copia_oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_copia_oficio.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_copia_oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_copia_oficio.FEC_ACT = Variables.FechaHoy;
                                o_T_Gend_copia_oficio.FLG_ESTADO = true;
                                o_T_Gend_copia_oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                                o_T_Gend_copia_oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                                new T_GEND_COPIA_OFICIO_LN().prd_inserta_copia_oficio(o_T_Gend_copia_oficio);
                            }
                        }
                    }
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                    {
                        List<string> Id_Insp_Avsec = new List<string>();

                        foreach (var item in objInspAvsec.Split(','))
                        {
                            var itemValue = CShrapEncryption.DecryptString(item.Trim(), VariablesWeb.AuthKey);

                            Id_Insp_Avsec.Add(itemValue);
                        }
                        objDiscrepancia = new T_GENM_OFICIO_INSPECCION_LN().prd_list_dis_reite_avsec(String.Join(",", Id_Insp_Avsec.ToArray()));
                    }
                    else
                    {
                        objDiscrepancia = new T_GENM_OFICIO_INSPECCION_LN().prd_lista_discre_reite(oOficio.XID_INSPECCION);
                    }
                    
                }
                else
                {
                    oOficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oOficio.FEC_ACT = Variables.FechaHoy;
                    oOficio.FLG_ESTADO = true;
                    Id_Oficio_Inspeccion = CShrapEncryption.DecryptString(oOficio.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_oficio_inspec(oOficio);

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

                foreach (T_GEND_OFICIO_DISCREPANCIA o_T_Genm_discrepancia in objDiscrepancia)
                {
                    
                    o_T_Genm_discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_discrepancia.FEC_REG = Variables.FechaHoy;
                    o_T_Genm_discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Genm_discrepancia.FEC_ACT = Variables.FechaHoy;
                    o_T_Genm_discrepancia.FLG_ESTADO = true;
                    o_T_Genm_discrepancia.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                    resultDiscrepancia = new T_GEND_OFICIO_DISCREPANCIA_LN().prd_inserta_ofi_discrep(o_T_Genm_discrepancia);
                    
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                Oficio_Inspeccion = CShrapEncryption.EncryptString(result["Id_Oficio_Inspeccion"].ToString().Trim(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);

        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveOficioBase(T_GENM_OFICIO_INSPECCION oOficio, List<T_GEND_REFERENCIA_OFICIO> objDataReiterativo, List<T_GEND_REFERENCIA_OFICIO_DIRIG> objDataReferencia, List<T_GEND_COPIA_OFICIO> objDataTrabajador)
        {
            oOficio.FEC_ACT = DateTime.Now;
            oOficio.FEC_REG = DateTime.Now;
            //oInspeccion.NRO_CERTIFICADO = DataUtil.NullString(oInspeccion.NRO_CERTIFICADO);
            //oInspeccion.NOMBRE_BASE_PRINCIPAL = DataUtil.NullString(oInspeccion.NOMBRE_BASE_PRINCIPAL);
            //oInspeccion.DIRECCION_CERTIFICACION = DataUtil.NullString(oInspeccion.DIRECCION_CERTIFICACION);

            var valido = TryUpdateModel<T_GENM_OFICIO_INSPECCION>(oOficio);
            List<T_GEND_OFICIO_DISCREPANCIA> objDiscrepancia = new List<T_GEND_OFICIO_DISCREPANCIA>();
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultOficioInspeccionBase = new Dictionary<string, object>();
            string Id_Oficio_Inspeccion = "";

            //if (valido)
            //{
            try
            {

                if (oOficio.XID_OFICIO_INSPECCION.Trim().Equals(string.Empty))
                {
                    oOficio.FEC_REG = Variables.FechaHoy;
                    oOficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oOficio.FLG_ESTADO = true;
                    oOficio.SEGUIMIENTO = 2;
                    oOficio.XID_INSPECTOR = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    oOficio.XID_INSPECCION = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    //oOficio.ID_OFICIO_REFERENCIA = Convert.ToInt32(CShrapEncryption.DecryptString(oOficio.XID_OFICIO_REFERENCIA, VariablesWeb.AuthKey));
                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_inserta_oficio_inspec_Base(oOficio);
                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                    else {
                        Id_Oficio_Inspeccion = Convert.ToString(result["Id_Oficio_Inspeccion"]);
                    }
                    

                    if (objDataReiterativo != null)
                    {
                        foreach (T_GEND_REFERENCIA_OFICIO o_T_Gend_referencia_oficio in objDataReiterativo)
                        {
                            o_T_Gend_referencia_oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_referencia_oficio.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_referencia_oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_referencia_oficio.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_referencia_oficio.FLG_ESTADO = true;
                            o_T_Gend_referencia_oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                            o_T_Gend_referencia_oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                            new T_GEND_REFERENCIA_OFICIO_LN().prd_inserta_referencia_oficio(o_T_Gend_referencia_oficio);
                        }
                    }

                    if (objDataReferencia != null)
                    {
                        foreach (T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig in objDataReferencia)
                        {
                            o_T_Gend_referencia_oficio_dirig.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_referencia_oficio_dirig.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_referencia_oficio_dirig.FLG_ESTADO = true;
                            o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                            o_T_Gend_referencia_oficio_dirig.XID_INSPECCION = oOficio.XID_INSPECCION;
                            new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_inserta_refe_ofic_dirigido(o_T_Gend_referencia_oficio_dirig);
                        }
                    }

                    if (objDataTrabajador != null)
                    {
                        foreach (T_GEND_COPIA_OFICIO o_T_Gend_copia_oficio in objDataTrabajador)
                        {
                            o_T_Gend_copia_oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_copia_oficio.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_copia_oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_copia_oficio.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_copia_oficio.FLG_ESTADO = true;
                            o_T_Gend_copia_oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                            o_T_Gend_copia_oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                            new T_GEND_COPIA_OFICIO_LN().prd_inserta_copia_oficio(o_T_Gend_copia_oficio);
                        }
                    }

                    objDiscrepancia = new T_GENM_OFICIO_INSPECCION_LN().prd_lista_discre_reite(oOficio.XID_INSPECCION);
                }
                else
                {
                    oOficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oOficio.FEC_ACT = Variables.FechaHoy;
                    oOficio.FLG_ESTADO = true;
                    Id_Oficio_Inspeccion = CShrapEncryption.DecryptString(oOficio.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_oficio_inspec(oOficio);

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


                List<T_GEND_INSPECCION_BASE_DETALLE> l_GEND_INSPECCION_BASE_DETALLE = new T_GEND_INSPECCION_BASE_DETALLE_LN().prd_sel_pag_inspeccion_base(oOficio.XID_INSPECCION_BASE, 1, 10);


                //foreach (T_GEND_INSPECCION_BASE_DETALLE o_T_Gend_Oficio_Inspeccion_Base_Detalle in l_GEND_INSPECCION_BASE_DETALLE)
                //{
                T_GEND_OFICIO_INSPECCION_BASE o_t_Gend_Oficio_Inspeccion_Base = new T_GEND_OFICIO_INSPECCION_BASE();

                o_t_Gend_Oficio_Inspeccion_Base.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_t_Gend_Oficio_Inspeccion_Base.FEC_REG = Variables.FechaHoy;
                o_t_Gend_Oficio_Inspeccion_Base.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_t_Gend_Oficio_Inspeccion_Base.FEC_ACT = Variables.FechaHoy;
                o_t_Gend_Oficio_Inspeccion_Base.FLG_ESTADO = true;
                o_t_Gend_Oficio_Inspeccion_Base.XID_OFICIO_INSPECCION_BASE_REF = CShrapEncryption.EncryptString(oOficio.ID_OFICIO_REFERENCIA.ToString(), VariablesWeb.AuthKey);
                o_t_Gend_Oficio_Inspeccion_Base.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion.ToString(), VariablesWeb.AuthKey); ;
                o_t_Gend_Oficio_Inspeccion_Base.XID_INSPECCION_BASE = oOficio.XID_INSPECCION_BASE;
                resultOficioInspeccionBase = new T_GENM_OFICIO_INSPECCION_LN().prd_inserta_ofi_Inspeccion_Base(o_t_Gend_Oficio_Inspeccion_Base);
                //}

                if (!Convert.ToBoolean(resultOficioInspeccionBase["flag"]))
                {
                    lista.Add("*", resultOficioInspeccionBase["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }

                foreach (T_GEND_INSPECCION_BASE_DETALLE o_T_Gend_Oficio_Inspeccion_Base_Detalle in l_GEND_INSPECCION_BASE_DETALLE)
                {
                    List<T_GEND_OFICIO_DISCREPANCIA> l_Discrepancias = new T_GENM_OFICIO_INSPECCION_LN().prd_detalle_Discrepancias_Base(o_T_Gend_Oficio_Inspeccion_Base_Detalle.XID_INSPECCION);
                    l_Discrepancias = l_Discrepancias.Where(p => Convert.ToInt32(CShrapEncryption.DecryptString(p.XID_ESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey)) != 3 && Convert.ToInt32(CShrapEncryption.DecryptString(p.XID_ESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey)) != 4).ToList();

                    foreach (T_GEND_OFICIO_DISCREPANCIA o_T_Genm_discrepancia in l_Discrepancias)
                    {
                        o_T_Genm_discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_discrepancia.FEC_REG = Variables.FechaHoy;
                        o_T_Genm_discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Genm_discrepancia.FEC_ACT = Variables.FechaHoy;
                        o_T_Genm_discrepancia.FLG_ESTADO = true;
                        o_T_Genm_discrepancia.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                        resultDiscrepancia = new T_GEND_OFICIO_DISCREPANCIA_LN().prd_inserta_ofi_discrep(o_T_Genm_discrepancia);
                    }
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
                rpta = valido,
                errores = Utiles.GetErrorsFromModelState(ModelState),
                Oficio_Inspeccion = CShrapEncryption.EncryptString(result["Id_Oficio_Inspeccion"].ToString().Trim(), VariablesWeb.AuthKey)
            }, JsonRequestBehavior.AllowGet);

        }



        [UserSystemAttribute]
        [HttpPost]
        public JsonResult datoContacto(string XPERSONAJURIDICA, string XCONTACTO)
        {
            bool flag = true;
            string message = "";
            Dictionary<string, object> listaError = new Dictionary<string, object>();

            List<T_GENM_CONTACTO> l_Genm_Contacto = new List<T_GENM_CONTACTO>();

            try
            {
                l_Genm_Contacto = new T_GENM_CONTACTO_LN().prd_sel_dist_contacto_cargo(XPERSONAJURIDICA, XCONTACTO);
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
                l_Genm_Contacto = l_Genm_Contacto
            }, JsonRequestBehavior.AllowGet);

        }
        

    }
       
}


