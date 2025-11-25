using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    public class OficioInspeccionController : Controller
    {
        //
        // GET: /Oficio/

        public ActionResult Index()
        {
            return View();
        }

        [UserSystem]
        public ActionResult Oficio(string Oficio = "", string XINPECCION = "", string objInspAvsec = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            var Id_DirectorDSA = ConfigurationManager.AppSettings["IdDirectorDSA"];

            T_GENM_OFICIO_INSPECCION o_GENM_OFICIO_INSPECCION = null;
            T_GENM_INSPECCION o_GENM_INSPECCION = new T_GENM_INSPECCION();
            o_GENM_INSPECCION.XINSPECCION = XINPECCION;
            o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
            ViewBag.ListaAcronimo = new T_MAE_ACRONIMO_LN().prd_select_acronimo();
            ViewBag.ListaContacto = new T_GENM_CONTACTO_LN().prd_select_contacto_cargo(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);
            ViewBag.ListaFirmaOficio = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_firma_ds( VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR), DataUtil.ObjectToIntTryParse(Id_DirectorDSA));
            ViewBag.ListaCargoFirma = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_cargo_firma_ds(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, (int)EnumCargoTrabajador.Id_Cargo_DirectorDSA, (int)EnumCargoTrabajador.Id_Cargo_DirectorAvsec, (int)EnumCargoTrabajador.Id_Inspector, (int)EnumCargoTrabajador.Id_Cargo_IPM, (int)EnumCargoTrabajador.Id_Cargo_IPO, (int)EnumCargoTrabajador.Id_Cargo_CT_AVSEC);
            string Id_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio(o_GENM_INSPECCION.XINSPECCION);
            Oficio = Id_Oficio_Inspeccion;
            //ViewData["ESTADO_PENDIENTE_"] = CShrapEncryption.EncryptString(Convert.ToString((int)UtilFactoria.EnumEstadoDiscrepancia.Id_Pendiente), VariablesWeb.AuthKey).ToString();
            //ViewData["ESTADO_DESC_PENDIENTE_"] = "PENDIENTE";
            ViewBag.ListaOficios = new T_GENM_OFICIO_INSPECCION_LN().prd_select_numero_oficio(o_GENM_INSPECCION.XINSPECCION);
            ViewBag.ListaxContacto = new List<T_GENM_CONTACTO>();
            //ViewBag.ListaxTrabajador = new T_GENM_TRABAJADOR_LN().prd_sel_trabajador_copia(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);


            var Id_CT_AVSEC = ConfigurationManager.AppSettings["IdCT_AVSEC"];

            int Director = DataUtil.ObjectToIntTryParse(Id_CT_AVSEC);
            int Cargo_Dir_Avsec = (int)EnumCargoTrabajador.Id_Cargo_CT_AVSEC;
            ViewData["X_ID_DIRECTOR"] = CShrapEncryption.EncryptString(Director.ToString(), VariablesWeb.AuthKey);
            ViewData["X_CARGO_DIRECTOR"] = CShrapEncryption.EncryptString(Cargo_Dir_Avsec.ToString(), VariablesWeb.AuthKey);

            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            string siglas_abreviatura = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_sigla_coordinacion(anio, VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA);
            string direccion_oficio = new T_GENM_OFICIO_INSPECCION_LN().prd_oficio_direccion(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);

            if (Oficio.Trim().Equals(string.Empty))
            {
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();                
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "OFICIO"; 
                o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = " ";
                o_GENM_OFICIO_INSPECCION.SIGLAS_OFICIO = "-" + anio.ToString() + "-" + siglas_abreviatura;
                o_GENM_OFICIO_INSPECCION.DIRECCION_OFICIO = direccion_oficio;
                o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_GENM_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_GENM_INSPECCION.FECHA_INSPECCION.Year.ToString();
                o_GENM_OFICIO_INSPECCION.FECHA_OFICIO = DateTime.Now;

                if(Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Es grato dirigirme a usted, a fin de informarle que el";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "el Inspector ha efectuado una Auditoría en la " + o_GENM_INSPECCION.DES_LUGAR_TRAMO + " encontrándose las siguientes discrepancias, ";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 + "las mismas que fueron notificadas con el acta de fiscalización entregada el día ";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 + "XXXX, XX/XX/XX ";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 + "al señor/a ";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 + "XXXXXX ";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 + "al término de la Auditoría/Inspección:";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "En atención al presente documento debe enviar el Plan de Acciones Correctivas (PAC) de las discrepancias descritas y notificadas a través del Acta de Fiscalización, donde se establece el plazo máximo de respuesta.";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Para tal efecto, el PAC podrá ser descargado a través de la página Web de la DGAC ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "(https://www.gob.pe/institucion/mtc/informes-publicaciones/343733-guias), ingresando en la sección ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "Información Complementaria / Seguridad Aeronáutica / Seguridad de la Aviación y Mercancías Peligrosas, y dentro de esta sección ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "buscar el formato del Plan de Acciones Correctivas.";
                    
                }
                else if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.NavegacionAerea)
                {
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Tengo a bien dirigirme a usted, para comunicar que el ";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se ha efectuado una Inspección a los Servicios de Navegación Aérea detectándose discrepancias que pueden afectar la seguridad o la eficiencia de los servicios, tales discrepancias se detallan en el Anexo Nro. 1 del presente.";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = "Al respecto, su representada, dentro de 10 días útiles después de la recepción del presente documento, deberá presentar un Plan de acción según formato adjunto para todas las discrepancias encontradas, ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "así como un análisis de riesgo por cada discrepancia crítica. Los plazos de cumplimiento de las discrepancias críticas deben estar acordes a la matriz de tolerabilidad del riesgo de acuerdo a lo definido en su Manual SMS 2016, ";
                    o_GENM_OFICIO_INSPECCION.CONCLUSION_1 = o_GENM_OFICIO_INSPECCION.CONCLUSION_1 + "para garantizar la seguridad y continuidad de los servicios.";
                    o_GENM_OFICIO_INSPECCION.PARRAFO_1 = "De considerar su representada, que alguna de estas discrepancias se encuentra resuelta al momento de su respuesta, agradeceremos remitir los documentos sustentatorios correspondientes.";
                }
                else
                {
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_1 = "Dirijo a usted el presente a fin de poner de su conocimiento que el día";
                    o_GENM_OFICIO_INSPECCION.CONSIDERACION_2 = "se realizó una Inspección de su representada, encontrándose la(s) siguiente(s) discrepancia(s):";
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
                o_GENM_OFICIO_INSPECCION.IN_INSP_AVSEC = objInspAvsec;
            }
            else
            {
                //INSPECCION AVSEC
                string Id_Inspeccion_Avsec = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_inspecciones_avsec(Oficio);

                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
                o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = Oficio;
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_det_oficio_inspec(o_GENM_OFICIO_INSPECCION);
                o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.Day.ToString() + " de " + o_GENM_INSPECCION.FECHA_INSPECCION.ToString("MMMM") + " del " + o_GENM_INSPECCION.FECHA_INSPECCION.Year.ToString();
                //o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.ToString("dd/MM/yyyy");
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "OFICIO";
                o_GENM_OFICIO_INSPECCION.XNOMBRECOMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_GENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, VariablesWeb.AuthKey);
                o_GENM_OFICIO_INSPECCION.XCARGOCOMPLETO = "Inspector de " + VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
                o_GENM_OFICIO_INSPECCION.T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_sel_trabajador_copia(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
                o_GENM_OFICIO_INSPECCION.XID_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_sel_traba_copia_oficio(o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION);
                o_GENM_OFICIO_INSPECCION.T_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_sel_dist_contacto_cargo(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA, o_GENM_OFICIO_INSPECCION.XID_CONTACTO);
                o_GENM_OFICIO_INSPECCION.XCONTACTO = new T_GENM_CONTACTO_LN().prd_sel_contacto_ofic_refer(o_GENM_OFICIO_INSPECCION.XID_CONTACTO, o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION);
                o_GENM_OFICIO_INSPECCION.IN_INSP_AVSEC = Id_Inspeccion_Avsec;
                //o_GENM_DISCREPANCIA.ORDEN = ORDEN;
                //o_GENM_DISCREPANCIA.XESTADO_DISCREPANCIA_DS = XESTADO_DISCREPANCIA_DS;
                //o_GENM_DISCREPANCIA.XDISCREP_CRI_COORDI_DS = XDISCREP_CRI_COORDI_DS;
                //o_GENM_DISCREPANCIA.FECHA_VENCIMIENTO = Convert.ToDateTime(XFECHA_VENCIMIENTO);
                //o_GENM_DISCREPANCIA.DOCUMENTO_SUSTENTO = DOCUMENTO_SUSTENTO;
                //o_GENM_DISCREPANCIA.OBSERVACION_DISC = OBSERVACION_DISC;
                //o_GENM_OFICIO_INSPECCION.ACCION = "ACTUALIZAR";
            }
            return PartialView("_EditarOficio", o_GENM_OFICIO_INSPECCION);

            //LlenarCombos();
        }

        [UserSystem]
        public ActionResult OficioInspeccionBase(string InspeccionBase = "", string TipoInspeccion = "")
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


            if (valida_inspeccion == true)
            {

            string Id_inspeccion_base = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio_Base(InspeccionBase);

            string Oficio = "";
            Oficio = Id_inspeccion_base;

            T_GENM_OFICIO_INSPECCION o_GENM_OFICIO_INSPECCION = null;
            T_GENM_INSPECCION o_GENM_INSPECCION = new T_GENM_INSPECCION();
            o_GENM_INSPECCION.XINSPECCION = XINPECCION;
            o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);
            ViewBag.ListaAcronimo = new T_MAE_ACRONIMO_LN().prd_select_acronimo();
            ViewBag.ListaContacto = new T_GENM_CONTACTO_LN().prd_select_contacto_cargo(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);

            var Id_DirectorDSA = ConfigurationManager.AppSettings["IdDirectorDSA"];

            ViewBag.ListaFirmaOficio = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_firma_ds(SINCOORDINACION, Convert.ToInt32(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR), DataUtil.ObjectToIntTryParse(Id_DirectorDSA));
            ViewBag.ListaCargoFirma = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_cargo_firma_ds(SINCOORDINACION, (int)EnumCargoTrabajador.Id_Cargo_DirectorDSA, (int)EnumCargoTrabajador.Id_Cargo_DirectorAvsec, (int)EnumCargoTrabajador.Id_Inspector, (int)EnumCargoTrabajador.Id_Cargo_IPM, (int)EnumCargoTrabajador.Id_Cargo_IPO, (int)EnumCargoTrabajador.Id_Cargo_CT_AVSEC);
                
            string Id_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_Id_Oficio(o_GENM_INSPECCION.XINSPECCION);
            //Oficio = Id_Oficio_Inspeccion;
            ViewBag.ListaOficios = new T_GENM_OFICIO_INSPECCION_LN().prd_select_numero_oficio(o_GENM_INSPECCION.XINSPECCION);
            ViewBag.ListaxContacto = new List<T_GENM_CONTACTO>();


            DateTime hoy = DateTime.Now;
            int anio = hoy.Year;

            string siglas_abreviatura = new T_GENM_OFICIO_INSPECCION_LN().prd_dato_sigla_coordinacion(anio, SINCOORDINACION);
            string direccion_oficio = new T_GENM_OFICIO_INSPECCION_LN().prd_oficio_direccion(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA);

            string fecha_inspeccion_base = new T_GENM_OFICIO_INSPECCION_LN().prd_fecha_Oficio_Base(InspeccionBase);

            if (Oficio.Trim().Equals(string.Empty))
            {
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();
              
                o_GENM_OFICIO_INSPECCION.XID_INSPECCION = o_GENM_INSPECCION.XINSPECCION; 
                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION_BASE = new T_GENM_INSPECCION_BASE();
                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION = o_GENM_INSPECCION;
                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION_BASE.XID_INSPECCION_BASE = InspeccionBase;
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "OFICIO";
                o_GENM_OFICIO_INSPECCION.XID_INSPECCION_BASE = XINSPECCIONBASE;
                o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = " ";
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
                o_GENM_OFICIO_INSPECCION.DESCRIPCION_CARGO = "Inspector de " + VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
                o_GENM_OFICIO_INSPECCION.XID_DIRECCION_COORDINACION = SINDIRECCIONCOORDINACION;
                o_GENM_OFICIO_INSPECCION.XID_COORDINACION_TECNICA = SINCOORDINACION;
                o_GENM_OFICIO_INSPECCION.T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_sel_trabajador_copia(SINCOORDINACION, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
                o_GENM_OFICIO_INSPECCION.T_GENM_CONTACTO = new List<T_GENM_CONTACTO>();
                o_GENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = TipoInspeccion;
            }
            else
            {
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();

                

                o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION = Oficio;
                o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_det_oficio_inspec(o_GENM_OFICIO_INSPECCION);

                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION_BASE = new T_GENM_INSPECCION_BASE();
                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION = o_GENM_INSPECCION;
                o_GENM_OFICIO_INSPECCION.CT_GENM_INSPECCION_BASE.XID_INSPECCION_BASE = InspeccionBase;
                o_GENM_OFICIO_INSPECCION.XID_INSPECCION_BASE = XINSPECCIONBASE;
                o_GENM_OFICIO_INSPECCION.XFECHAINSPECCION = o_GENM_INSPECCION.FECHA_INSPECCION.ToString("dd/MM/yyyy");
                o_GENM_OFICIO_INSPECCION.XTIPO_OFICIO = "OFICIO";
                o_GENM_OFICIO_INSPECCION.XNOMBRECOMPLETO = VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.NOMBRE_COMPLETO;
                o_GENM_OFICIO_INSPECCION.XID_INSPECTOR = CShrapEncryption.EncryptString(VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR, VariablesWeb.AuthKey);
                o_GENM_OFICIO_INSPECCION.XCARGOCOMPLETO = "Inspector de " + VariablesWeb.oT_Genm_Usuario.DE_COORDINACION_TECNICA;
                o_GENM_OFICIO_INSPECCION.T_GENM_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_sel_trabajador_copia(SINCOORDINACION, VariablesWeb.oT_Genm_Usuario.o_T_GENM_PERSONA_NATURAL.ID_PERSONA_NATURAL);
                o_GENM_OFICIO_INSPECCION.XID_TRABAJADOR = new T_GENM_TRABAJADOR_LN().prd_sel_traba_copia_oficio(o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION);
                o_GENM_OFICIO_INSPECCION.T_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_sel_dist_contacto_cargo(o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.XID_PERSONA_JURIDICA, o_GENM_OFICIO_INSPECCION.XID_CONTACTO);
                o_GENM_OFICIO_INSPECCION.XCONTACTO = new T_GENM_CONTACTO_LN().prd_sel_contacto_ofic_refer(o_GENM_OFICIO_INSPECCION.XID_CONTACTO, o_GENM_OFICIO_INSPECCION.XID_OFICIO_INSPECCION);
                o_GENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = TipoInspeccion;
                //o_GENM_DISCREPANCIA.ORDEN = ORDEN;
                //o_GENM_DISCREPANCIA.XESTADO_DISCREPANCIA_DS = XESTADO_DISCREPANCIA_DS;
                //o_GENM_DISCREPANCIA.XDISCREP_CRI_COORDI_DS = XDISCREP_CRI_COORDI_DS;
                //o_GENM_DISCREPANCIA.FECHA_VENCIMIENTO = Convert.ToDateTime(XFECHA_VENCIMIENTO);
                //o_GENM_DISCREPANCIA.DOCUMENTO_SUSTENTO = DOCUMENTO_SUSTENTO;
                //o_GENM_DISCREPANCIA.OBSERVACION_DISC = OBSERVACION_DISC;
                //o_GENM_OFICIO_INSPECCION.ACCION = "ACTUALIZAR";

            }

            
            return PartialView("_EditarOficioBase", o_GENM_OFICIO_INSPECCION);


            //LlenarCombos();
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
        public JsonResult SaveOficio(T_GENM_OFICIO_INSPECCION oOficio, List<T_GEND_REFERENCIA_OFICIO_DIRIG> objDataReferencia, List<T_GEND_COPIA_OFICIO> objDataTrabajador, List<T_GEND_OFICIO_DISCREPANCIA> objDiscrepancia, string objInspAvsec = "")
        {
            oOficio.FEC_ACT = DateTime.Now;
            oOficio.FEC_REG = DateTime.Now;
            //oInspeccion.NRO_CERTIFICADO = DataUtil.NullString(oInspeccion.NRO_CERTIFICADO);
            //oInspeccion.NOMBRE_BASE_PRINCIPAL = DataUtil.NullString(oInspeccion.NOMBRE_BASE_PRINCIPAL);
            //oInspeccion.DIRECCION_CERTIFICACION = DataUtil.NullString(oInspeccion.DIRECCION_CERTIFICACION);

            var valido = TryUpdateModel<T_GENM_OFICIO_INSPECCION>(oOficio);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            string Id_Oficio_Inspeccion = "";
            string Oficio_Inspeccion = "";
            string Num_Oficio_Insp = "";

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
                        Oficio_Inspeccion = CShrapEncryption.EncryptString(result["Id_Oficio_Inspeccion"].ToString().Trim(), VariablesWeb.AuthKey);
                        Num_Oficio_Insp = oOficio.NUMERO_OFICIO.ToString();
                    }

                    

                    //Inserta Referencia Oficio

                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                    {
                        foreach (string objInspeccion in objInspAvsec.Split(','))
                        {
                            T_GEND_REFERENCIA_OFICIO o_T_Gend_Referencia_Oficio = new T_GEND_REFERENCIA_OFICIO();
                            o_T_Gend_Referencia_Oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Referencia_Oficio.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Referencia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Referencia_Oficio.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Referencia_Oficio.FLG_ESTADO = true;
                            o_T_Gend_Referencia_Oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                            o_T_Gend_Referencia_Oficio.ID_OFICIO_REFERENCIA = oOficio.ID_OFICIO_REFERENCIA;
                            o_T_Gend_Referencia_Oficio.XID_INSPECCION = objInspeccion;
                            new T_GEND_REFERENCIA_OFICIO_LN().prd_inserta_referencia_oficio(o_T_Gend_Referencia_Oficio);
                        }


                    }
                    else
                    {
                        T_GEND_REFERENCIA_OFICIO o_T_Gend_Referencia_Oficio = new T_GEND_REFERENCIA_OFICIO();
                        o_T_Gend_Referencia_Oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Referencia_Oficio.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Referencia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Referencia_Oficio.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Referencia_Oficio.FLG_ESTADO = true;
                        o_T_Gend_Referencia_Oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                        o_T_Gend_Referencia_Oficio.ID_OFICIO_REFERENCIA = oOficio.ID_OFICIO_REFERENCIA;
                        o_T_Gend_Referencia_Oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                        new T_GEND_REFERENCIA_OFICIO_LN().prd_inserta_referencia_oficio(o_T_Gend_Referencia_Oficio);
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

                }
                else
                {

                    
                    //Actualiza Oficio
                    oOficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oOficio.FEC_ACT = Variables.FechaHoy;
                    oOficio.FLG_ESTADO = true;
                    Id_Oficio_Inspeccion = CShrapEncryption.DecryptString(oOficio.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_oficio_inspec(oOficio);

                    Oficio_Inspeccion = oOficio.XID_OFICIO_INSPECCION;
                    Num_Oficio_Insp = oOficio.NUMERO_OFICIO.ToString();


                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    //Actualiza Referencia Oficio
                    T_GEND_REFERENCIA_OFICIO o_T_Gend_Referencia_Oficio = new T_GEND_REFERENCIA_OFICIO();
                    o_T_Gend_Referencia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Referencia_Oficio.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Referencia_Oficio.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                    new T_GEND_REFERENCIA_OFICIO_LN().prd_actual_referencia_oficio(o_T_Gend_Referencia_Oficio);
                    

                    //Actualiza Referencia Oficio Dirigido
                    if (objDataReferencia != null)
                    {
                        string varDatoContacto = "";

                        foreach (T_GEND_REFERENCIA_OFICIO_DIRIG Contacto in objDataReferencia)
                        {
                            varDatoContacto = varDatoContacto + "," + CShrapEncryption.DecryptString(Contacto.XCONTACTO, VariablesWeb.AuthKey);
                        }

                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                        {
                            foreach (string objInspeccion in objInspAvsec.Split(','))
                            {
                                T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig = new T_GEND_REFERENCIA_OFICIO_DIRIG();
                                o_T_Gend_referencia_oficio_dirig.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_referencia_oficio_dirig.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                                o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                                o_T_Gend_referencia_oficio_dirig.XID_INSPECCION = objInspeccion;
                                o_T_Gend_referencia_oficio_dirig.XCONTACTO = varDatoContacto.TrimStart(',');
                                new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_actual_refer_oficio_dirig(o_T_Gend_referencia_oficio_dirig);
                            }
                        }
                        else
                        {
                            T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig = new T_GEND_REFERENCIA_OFICIO_DIRIG();
                            o_T_Gend_referencia_oficio_dirig.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_referencia_oficio_dirig.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                            o_T_Gend_referencia_oficio_dirig.XID_INSPECCION = oOficio.XID_INSPECCION;
                            o_T_Gend_referencia_oficio_dirig.XCONTACTO = varDatoContacto.TrimStart(',');
                            new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_actual_refer_oficio_dirig(o_T_Gend_referencia_oficio_dirig);
                        }

                    }
                    else
                    {
                        T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig = new T_GEND_REFERENCIA_OFICIO_DIRIG();
                        o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                        new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_actual_estado_ofi_dirig(o_T_Gend_referencia_oficio_dirig);                        
                    }

                    //Actualiza Copia Oficio 

                    if (objDataTrabajador != null)
                    {
                        string varDatoTrabajador = "";

                        foreach (T_GEND_COPIA_OFICIO Trabajador in objDataTrabajador)
                        {
                            varDatoTrabajador = varDatoTrabajador + "," + CShrapEncryption.DecryptString(Trabajador.XID_TRABAJADOR, VariablesWeb.AuthKey);
                        }

                        if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                        {
                            foreach (string objInspeccion in objInspAvsec.Split(','))
                            {
                                T_GEND_COPIA_OFICIO o_T_Gend_Copia_Oficio = new T_GEND_COPIA_OFICIO();
                                o_T_Gend_Copia_Oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Copia_Oficio.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Copia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Copia_Oficio.FEC_ACT = Variables.FechaHoy;
                                o_T_Gend_Copia_Oficio.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                                o_T_Gend_Copia_Oficio.XID_INSPECCION = objInspeccion;
                                o_T_Gend_Copia_Oficio.XID_TRABAJADOR = varDatoTrabajador.TrimStart(',');
                                new T_GEND_COPIA_OFICIO_LN().prd_actualiza_copia_oficio(o_T_Gend_Copia_Oficio);
                            }
                        }
                        else
                        {
                            T_GEND_COPIA_OFICIO o_T_Gend_Copia_Oficio = new T_GEND_COPIA_OFICIO();
                            o_T_Gend_Copia_Oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Copia_Oficio.FEC_REG = Variables.FechaHoy;
                            o_T_Gend_Copia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Gend_Copia_Oficio.FEC_ACT = Variables.FechaHoy;
                            o_T_Gend_Copia_Oficio.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                            o_T_Gend_Copia_Oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                            o_T_Gend_Copia_Oficio.XID_TRABAJADOR = varDatoTrabajador.TrimStart(',');
                            new T_GEND_COPIA_OFICIO_LN().prd_actualiza_copia_oficio(o_T_Gend_Copia_Oficio);
                        }

                        

                    }
                    else
                    {
                        T_GEND_COPIA_OFICIO o_T_Gend_Copia_Oficio = new T_GEND_COPIA_OFICIO();
                        o_T_Gend_Copia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Copia_Oficio.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Copia_Oficio.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                        new T_GEND_COPIA_OFICIO_LN().prd_actual_estado_cop_ofi(o_T_Gend_Copia_Oficio);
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
                    
                    

                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                    {
                        foreach (string objInspeccion in objInspAvsec.Split(','))
                        {
                            T_GEND_OFICIO_DISCREPANCIA o_T_Genm_discrepancia = new T_GEND_OFICIO_DISCREPANCIA();
                            o_T_Genm_discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_discrepancia.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_discrepancia.FEC_ACT = Variables.FechaHoy;
                            o_T_Genm_discrepancia.FLG_ESTADO = true;
                            o_T_Genm_discrepancia.XID_INSPECCION_AVSEC = objInspeccion;
                            o_T_Genm_discrepancia.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);

                            resultDiscrepancia = new T_GEND_OFICIO_DISCREPANCIA_LN().prd_inserta_ofi_discrep_avsec(o_T_Genm_discrepancia);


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
                        
                    }
                    else
                    {

                        foreach (T_GEND_OFICIO_DISCREPANCIA o_T_Genm_discrepancia in objDiscrepancia)
                        {
                            //if (Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_discrepancia.XID_ESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey)) != 3 && Convert.ToInt32(CShrapEncryption.DecryptString(o_T_Genm_discrepancia.XID_ESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey)) != 4)
                            //{
                            o_T_Genm_discrepancia.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_discrepancia.FEC_REG = Variables.FechaHoy;
                            o_T_Genm_discrepancia.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                            o_T_Genm_discrepancia.FEC_ACT = Variables.FechaHoy;
                            o_T_Genm_discrepancia.FLG_ESTADO = true;
                            o_T_Genm_discrepancia.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                            resultDiscrepancia = new T_GEND_OFICIO_DISCREPANCIA_LN().prd_inserta_ofi_discrep(o_T_Genm_discrepancia);
                            //}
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
                Oficio_Inspeccion = Oficio_Inspeccion,
                Num_Oficio_Insp = Num_Oficio_Insp
            }, JsonRequestBehavior.AllowGet);

        }




        [UserSystemAttribute]
        [HttpPost]
        public JsonResult SaveOficioBase(T_GENM_OFICIO_INSPECCION oOficio, List<T_GEND_REFERENCIA_OFICIO_DIRIG> objDataReferencia, List<T_GEND_COPIA_OFICIO> objDataTrabajador)
        {
            oOficio.FEC_ACT = DateTime.Now;
            oOficio.FEC_REG = DateTime.Now;
            //oInspeccion.NRO_CERTIFICADO = DataUtil.NullString(oInspeccion.NRO_CERTIFICADO);
            //oInspeccion.NOMBRE_BASE_PRINCIPAL = DataUtil.NullString(oInspeccion.NOMBRE_BASE_PRINCIPAL);
            //oInspeccion.DIRECCION_CERTIFICACION = DataUtil.NullString(oInspeccion.DIRECCION_CERTIFICACION);

            var valido = TryUpdateModel<T_GENM_OFICIO_INSPECCION>(oOficio);
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultDiscrepancia = new Dictionary<string, object>();
            Dictionary<string, object> resultOficioInspeccionBase = new Dictionary<string, object>();
            string Id_Oficio_Inspeccion = "";
            string Oficio_Inspeccion = "";

            //if (valido)
            //{
            try
            {

                if (oOficio.XID_OFICIO_INSPECCION.Trim().Equals(string.Empty))
                {
                    oOficio.FEC_REG = Variables.FechaHoy;
                    oOficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oOficio.FLG_ESTADO = true;
                    oOficio.SEGUIMIENTO = 1;
                    oOficio.XID_INSPECTOR = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    oOficio.XID_INSPECCION = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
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
                    else
                    {
                        Id_Oficio_Inspeccion = Convert.ToString(result["Id_Oficio_Inspeccion"]);
                        Oficio_Inspeccion = CShrapEncryption.EncryptString(result["Id_Oficio_Inspeccion"].ToString().Trim(), VariablesWeb.AuthKey);
                    }


                    T_GEND_REFERENCIA_OFICIO o_T_Gend_Referencia_Oficio = new T_GEND_REFERENCIA_OFICIO();
                    o_T_Gend_Referencia_Oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Referencia_Oficio.FEC_REG = Variables.FechaHoy;
                    o_T_Gend_Referencia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Referencia_Oficio.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Referencia_Oficio.FLG_ESTADO = true;
                    o_T_Gend_Referencia_Oficio.XID_OFICIO_INSPECCION = CShrapEncryption.EncryptString(Id_Oficio_Inspeccion, VariablesWeb.AuthKey);
                    o_T_Gend_Referencia_Oficio.ID_OFICIO_REFERENCIA = oOficio.ID_OFICIO_REFERENCIA;
                    o_T_Gend_Referencia_Oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                    new T_GEND_REFERENCIA_OFICIO_LN().prd_inserta_referencia_oficio(o_T_Gend_Referencia_Oficio);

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

                }
                else
                {
                    oOficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    oOficio.FEC_ACT = Variables.FechaHoy;
                    oOficio.FLG_ESTADO = true;
                    Id_Oficio_Inspeccion = CShrapEncryption.DecryptString(oOficio.XID_OFICIO_INSPECCION, VariablesWeb.AuthKey);
                    oOficio.XID_INSPECTOR = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    oOficio.XID_INSPECCION = CShrapEncryption.EncryptString("0", VariablesWeb.AuthKey);
                    result = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_oficio_inspec(oOficio);

                    Oficio_Inspeccion = oOficio.XID_OFICIO_INSPECCION;

                    if (!Convert.ToBoolean(result["flag"]))
                    {
                        lista.Add("*", result["message"].ToString());
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }

                    T_GEND_REFERENCIA_OFICIO o_T_Gend_Referencia_Oficio = new T_GEND_REFERENCIA_OFICIO();
                    o_T_Gend_Referencia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                    o_T_Gend_Referencia_Oficio.FEC_ACT = Variables.FechaHoy;
                    o_T_Gend_Referencia_Oficio.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                    new T_GEND_REFERENCIA_OFICIO_LN().prd_actual_referencia_oficio(o_T_Gend_Referencia_Oficio);

                    if (objDataReferencia != null)
                    {
                        string varDatoContacto = "";

                        foreach (T_GEND_REFERENCIA_OFICIO_DIRIG Contacto in objDataReferencia)
                        {
                            varDatoContacto = varDatoContacto + "," + CShrapEncryption.DecryptString(Contacto.XCONTACTO, VariablesWeb.AuthKey);
                        }

                        T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig = new T_GEND_REFERENCIA_OFICIO_DIRIG();
                        o_T_Gend_referencia_oficio_dirig.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_referencia_oficio_dirig.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                        o_T_Gend_referencia_oficio_dirig.XID_INSPECCION = oOficio.XID_INSPECCION;
                        o_T_Gend_referencia_oficio_dirig.XCONTACTO = varDatoContacto.TrimStart(',');
                        new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_actual_refer_oficio_dirig(o_T_Gend_referencia_oficio_dirig);

                    }
                    else
                    {
                        T_GEND_REFERENCIA_OFICIO_DIRIG o_T_Gend_referencia_oficio_dirig = new T_GEND_REFERENCIA_OFICIO_DIRIG();
                        o_T_Gend_referencia_oficio_dirig.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_referencia_oficio_dirig.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_referencia_oficio_dirig.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                        new T_GEND_REFERENCIA_OFICIO_DIRIG_LN().prd_actual_estado_ofi_dirig(o_T_Gend_referencia_oficio_dirig);
                    }

                    if (objDataTrabajador != null)
                    {
                        string varDatoTrabajador = "";

                        foreach (T_GEND_COPIA_OFICIO Trabajador in objDataTrabajador)
                        {
                            varDatoTrabajador = varDatoTrabajador + "," + CShrapEncryption.DecryptString(Trabajador.XID_TRABAJADOR, VariablesWeb.AuthKey);
                        }

                        T_GEND_COPIA_OFICIO o_T_Gend_Copia_Oficio = new T_GEND_COPIA_OFICIO();
                        o_T_Gend_Copia_Oficio.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Copia_Oficio.FEC_REG = Variables.FechaHoy;
                        o_T_Gend_Copia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Copia_Oficio.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Copia_Oficio.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                        o_T_Gend_Copia_Oficio.XID_INSPECCION = oOficio.XID_INSPECCION;
                        o_T_Gend_Copia_Oficio.XID_TRABAJADOR = varDatoTrabajador.TrimStart(',');
                        new T_GEND_COPIA_OFICIO_LN().prd_actualiza_copia_oficio(o_T_Gend_Copia_Oficio);

                    }
                    else
                    {
                        T_GEND_COPIA_OFICIO o_T_Gend_Copia_Oficio = new T_GEND_COPIA_OFICIO();
                        o_T_Gend_Copia_Oficio.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                        o_T_Gend_Copia_Oficio.FEC_ACT = Variables.FechaHoy;
                        o_T_Gend_Copia_Oficio.XID_OFICIO_INSPECCION = oOficio.XID_OFICIO_INSPECCION;
                        new T_GEND_COPIA_OFICIO_LN().prd_actual_estado_cop_ofi(o_T_Gend_Copia_Oficio);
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
                   // l_Discrepancias = l_Discrepancias.Where(p => Convert.ToInt32(CShrapEncryption.DecryptString(p.XID_ESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey)) != 3 && Convert.ToInt32(CShrapEncryption.DecryptString(p.XID_ESTADO_DISCREPANCIA_DS, VariablesWeb.AuthKey)) != 4).ToList();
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



                //List<T_GENM_DISCREPANCIA> l_Discrepancias = new T_GENM_INSPECCION_LN().prd_detalle_Discrepancias(inspeccion);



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
                Oficio_Inspeccion = Oficio_Inspeccion
            }, JsonRequestBehavior.AllowGet);

        }




        [UserSystem]
        public ActionResult VerOficios(string Index = "")
        {
            T_GENM_OFICIO_INSPECCION o_GENM_OFICIO_INSPECCION = null;
            return PartialView("VerOficios", o_GENM_OFICIO_INSPECCION);
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarVerOficios(string objInspeccionBase, string objInspeccion, int page = 0, int pageSize = 10)
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            List<T_GENM_OFICIO_INSPECCION> l_T_GENM_VER_OFICIOS = new List<T_GENM_OFICIO_INSPECCION>();

            if (DataUtil.NullString(objInspeccionBase).Trim().Equals(string.Empty))
            {
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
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
                l_T_GENM_VER_OFICIOS = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_pag_ver_ofi_base(objInspeccionBase, page, pageSize);
            }
            
            pageSize = l_T_GENM_VER_OFICIOS.Count == 0 ? 0 : l_T_GENM_VER_OFICIOS[0].TotalVirtual;
            return Json(new { l_T_GENM_VER_OFICIOS = l_T_GENM_VER_OFICIOS, pageSize = pageSize });
        }

        [UserSystem]
        public ActionResult VerOficiosBase(string Index = "")
        {
            T_GENM_OFICIO_INSPECCION o_GENM_OFICIO_INSPECCION = null;
            string Tipo_Inspeccion = Convert.ToString((int)UtilFactoria.EnumTipoInspeccion.IdInspeccionBase);
            
            o_GENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION =  CShrapEncryption.EncryptString(Tipo_Inspeccion.Trim(), VariablesWeb.AuthKey);                        
            
            return PartialView("VerOficiosBase", o_GENM_OFICIO_INSPECCION);
        }

        [UserSystem]
        public ActionResult VerOficiosInspeccionBase(string InspeccionBase = "", string TipoInspeccion = "")
        {
            T_GENM_OFICIO_INSPECCION o_GENM_OFICIO_INSPECCION = new T_GENM_OFICIO_INSPECCION();

            //string Tipo_Inspeccion = Convert.ToString((int)UtilFactoria.EnumTipoInspeccion.IdInspeccionBase);
            o_GENM_OFICIO_INSPECCION.XID_INSPECCION_BASE = InspeccionBase;
            o_GENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = TipoInspeccion;
            //o_GENM_OFICIO_INSPECCION.XID_TIPO_INSPECCION = CShrapEncryption.EncryptString(TipoInspeccion.Trim(), VariablesWeb.AuthKey);                        
            

            return PartialView("VerOficiosBase", o_GENM_OFICIO_INSPECCION);
        }


        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ListarVerOficiosBase(string objInspeccionBase, int page = 0, int pageSize = 10)
        {
            List<T_GENM_OFICIO_INSPECCION> l_T_GENM_VER_OFICIOS = new T_GENM_OFICIO_INSPECCION_LN().prd_sel_pag_ver_ofi_base(objInspeccionBase, page, pageSize);
            pageSize = l_T_GENM_VER_OFICIOS.Count == 0 ? 0 : l_T_GENM_VER_OFICIOS[0].TotalVirtual;

            return Json(new { l_T_GENM_VER_OFICIOS = l_T_GENM_VER_OFICIOS, pageSize = pageSize });
        }


        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ActualizarFlgValidar(string Inspeccion_Base)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                List<T_GEND_INSPECCION_BASE_DETALLE> l_GEND_INSPECCION_BASE_DETALLE = new T_GEND_INSPECCION_BASE_DETALLE_LN().prd_sel_pag_inspeccion_base(Inspeccion_Base, 1, 10);

                foreach (T_GEND_INSPECCION_BASE_DETALLE o_T_Genm_Inspeccion_Base in l_GEND_INSPECCION_BASE_DETALLE)
                {
                    T_GENM_INSPECCION oInspeccion = new T_GENM_INSPECCION();
                    oInspeccion.XINSPECCION = o_T_Genm_Inspeccion_Base.XID_INSPECCION;
                    oInspeccion.FLG_VALIDAR = true;
                    result = new T_GENM_INSPECCION_LN().prd_actualiza_flg_validar_Base(oInspeccion, Inspeccion_Base);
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
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpGet]
        public ActionResult VerOficioReporte(string XID_OFICIO_INSPECCION = "", string XID_TIPO_INSPECCION = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


            BEReporte beReporte = new BEReporte();
            if (XID_TIPO_INSPECCION.Equals(string.Empty))
            {
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    beReporte.NOMBRE_REPORTE = "Planvigilancia/rptOficioVigilanciaAvsec.rdl";
                }
                else
                {
                    beReporte.NOMBRE_REPORTE = "Planvigilancia/rptOficioVigilancia.rdl";
                }

            }
            else
            {
                int Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
                int Id_Inspec_Base = (int)EnumTipoInspeccion.IdInspeccionBase;
                int Id_Inspec_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
                int Id_Inspec_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
                int Id_Inspec_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
                int Id_Inspec_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
                int Id_Inspec_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
                int Id_Inspec_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;

                if (Id_Tipo_Inspeccion == Id_Inspec_Base || Id_Tipo_Inspeccion == Id_Inspec_CIAC || Id_Tipo_Inspeccion == Id_Inspec_OMA || Id_Tipo_Inspeccion == Id_Inspec_OMAE || Id_Tipo_Inspeccion == Id_Inspec_CITM || Id_Tipo_Inspeccion == Id_Inspec_CIAC1 || Id_Tipo_Inspeccion == Id_Inspec_CIAC2)
                {
                    beReporte.NOMBRE_REPORTE = "Planvigilancia/rptOficioBases.rdl";
                }
                else
                {
                    if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                    {
                        beReporte.NOMBRE_REPORTE = "Planvigilancia/rptOficioVigilanciaAvsec.rdl";
                    }
                    else
                    {
                        beReporte.NOMBRE_REPORTE = "Planvigilancia/rptOficioVigilancia.rdl";
                    }
                }
            }

            beReporte.RUTA_REPORTE = "";

            List<BEParameter> lParameter = new List<BEParameter>();

            lParameter.Add(new BEParameter() { str_Nombre = "IN_ID_OFICIO_INSPECCION", Str_Value = CShrapEncryption.DecryptString(XID_OFICIO_INSPECCION, VariablesWeb.AuthKey) });

            beReporte.REPORT_VIEW = ReportLibrary.DescargaArchivosString(lParameter, beReporte.NOMBRE_REPORTE);

            return PartialView("VerOficioReporte", beReporte);
        }


        [UserSystem]
        public ActionResult ListarInspeccionAvsec(string Oficio = "", string XINPECCION = "")
        {
            
            T_GENM_INSPECCION o_GENM_INSPECCION = new T_GENM_INSPECCION();
            o_GENM_INSPECCION.XINSPECCION = XINPECCION;

            o_GENM_INSPECCION = new T_GENM_INSPECCION_LN().prd_detalle_Inspeccion(o_GENM_INSPECCION);

            ViewData["XDES_TIP_ACTIVIDAD_AVSEC"] = o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_TIPO_ACTIVIDAD;
            ViewData["XDES_CIUDAD_AVSEC"] = o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.DESC_CIUDAD;
            ViewData["XEMPRESA_AVSEC"] = o_GENM_INSPECCION.CT_GENM_ACTIVIDAD_DS.RAZON_SOCIAL_AVSEC;

            return PartialView("ListarInspeccionAvsec", o_GENM_INSPECCION);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConsultaInspeccionesAvsec( string In_Tipo_Actividad_DS, string In_Ciudad, string In_Persona_Juridica, string In_Giro, string In_Habilitacion,string In_Ano, string In_Mes )
        {
            var In_Inspector = VariablesWeb.oT_Genm_Usuario.XID_INSPECTOR;

            List<T_GENM_INSPECCION> l_T_Genm_Inspeccion_Avsec = new T_GENM_INSPECCION_LN().prd_detalle_tipo_inspeccion(In_Tipo_Actividad_DS, In_Ciudad, In_Persona_Juridica, In_Giro, In_Habilitacion, In_Inspector, In_Ano, In_Mes);

            return Json(new { l_T_Genm_Inspeccion_Avsec = l_T_Genm_Inspeccion_Avsec });
        }

        [UserSystem]
        public ActionResult RptOficioPV(string XID_OFICIO_INSPECCION = "", string XID_TIPO_INSPECCION = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            int Id_Tipo_Inspeccion = Convert.ToInt32(CShrapEncryption.DecryptString(XID_TIPO_INSPECCION, VariablesWeb.AuthKey));
            int Id_Inspec_Base = (int)EnumTipoInspeccion.IdInspeccionBase;
            int Id_Inspec_CIAC = (int)EnumTipoInspeccion.IdInspeccionCiac;
            int Id_Inspec_OMA = (int)EnumTipoInspeccion.IdInspeccionOMA;
            int Id_Inspec_OMAE = (int)EnumTipoInspeccion.IdInspeccionOMAE;
            int Id_Inspec_CITM = (int)EnumTipoInspeccion.IdInspeccionCITM;
            int Id_Inspec_CIAC1 = (int)EnumTipoInspeccion.IdInspeccionCiac1;
            int Id_Inspec_CIAC2 = (int)EnumTipoInspeccion.IdInspeccionCiac2;
            
            T_GENM_OFICIO_INSPECCION oficioInspeccion = new T_GENM_OFICIO_INSPECCION();

            if (Id_Tipo_Inspeccion == Id_Inspec_Base || Id_Tipo_Inspeccion == Id_Inspec_CIAC || Id_Tipo_Inspeccion == Id_Inspec_OMA || Id_Tipo_Inspeccion == Id_Inspec_OMAE || Id_Tipo_Inspeccion == Id_Inspec_CITM || Id_Tipo_Inspeccion == Id_Inspec_CIAC1 || Id_Tipo_Inspeccion == Id_Inspec_CIAC2)
            {
                var T_Genm_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(XID_OFICIO_INSPECCION);
                oficioInspeccion.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;

                return PartialView(T_Genm_Inspeccion);
            }
            else
            {
                if (Id_Coordinacion_Tecnica == (int)EnumCoordinacionTecnica.AVSEC)
                {
                    var T_Genm_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(XID_OFICIO_INSPECCION);
                    oficioInspeccion.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;

                    return PartialView("RptOficioAVPV", T_Genm_Inspeccion);
                }
                else
                {
                    var T_Genm_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_plan_vigilancia(XID_OFICIO_INSPECCION);
                    oficioInspeccion.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;

                    return PartialView("RptOficioPV", T_Genm_Inspeccion);
                }
            }

        }

        [UserSystem]
        public ActionResult RptOficioAVPV(string XID_OFICIO_INSPECCION = "", string XID_TIPO_INSPECCION = "")
        {
            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            T_GENM_OFICIO_INSPECCION oficioInspeccion = new T_GENM_OFICIO_INSPECCION();

            var T_Genm_Inspeccion = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_PV_Oficio_AVSEC(XID_OFICIO_INSPECCION);

            oficioInspeccion.ID_COORDINACION_TECNICA = Id_Coordinacion_Tecnica;

            return PartialView(T_Genm_Inspeccion);

        }

        [UserSystem]
        [HttpGet]
        public ActionResult MostrarOficioPV(string XID_OFICIO_INSPECCION = "", string XID_TIPO_INSPECCION = "")
        {
            
            StringBuilder Str = new StringBuilder();

            int Id_Coordinacion_Tecnica = Convert.ToInt32(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));

            T_GENM_OFICIO_INSPECCION oficioInspeccion = new T_GENM_OFICIO_INSPECCION();
                
            Str = new T_GENM_OFICIO_INSPECCION_LN().prd_rpt_oficio_pv(XID_OFICIO_INSPECCION, Id_Coordinacion_Tecnica);

            ViewBag.strHtml = Str.ToString().Trim();
            
            return PartialView("RptOficios", null);
        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult GetContactoPV(string Id_Persona_Juridica)
        {
            try
            {
                List<T_GENM_CONTACTO> l_T_GENM_CONTACTO = new List<T_GENM_CONTACTO>();

                l_T_GENM_CONTACTO = new T_GENM_CONTACTO_LN().prd_select_contacto_cargo(Id_Persona_Juridica);

                return Json(new
                {

                    rpta = true,
                    data = l_T_GENM_CONTACTO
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

        [UserSystem]
        [HttpGet]
        public ActionResult EditarFechDiscrepancia(string Index = "")
        {

            T_GENM_OFICIO_INSPECCION o_T_Genm_Oficio_Inspeccion = new T_GENM_OFICIO_INSPECCION();

            o_T_Genm_Oficio_Inspeccion.XID_OFICIO_INSPECCION = Index;
            
            if (Request.IsAjaxRequest())
            {
                return PartialView("EditarFechDiscrepancia", o_T_Genm_Oficio_Inspeccion);
            }

            return View(o_T_Genm_Oficio_Inspeccion);
        }
        
        [UserSystemAttribute]
        [HttpPost]
        public JsonResult ActualizaFechaDiscrep(T_GENM_OFICIO_INSPECCION objOficioInspeccion)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {

                objOficioInspeccion.FEC_ACT = Variables.FechaHoy;
                objOficioInspeccion.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

                result = new T_GENM_OFICIO_INSPECCION_LN().prd_actualiza_fech_discrep(objOficioInspeccion);
                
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
                errores = Utiles.GetErrorsFromModelState(ModelState)
            }, JsonRequestBehavior.AllowGet);

        }

        [UserSystem]
        [HttpPost]
        [AjaxOnly]
        public JsonResult ConclusionParrafo(bool Index)
        {
            try
            {
                string Parrafo = "";
                if(Index)
                {
                    Parrafo = "Al respecto, su representada, dentro de 10 días útiles después de la recepción del presente documento, deberá presentar un Plan de acción para la subsanación de las discrepancias, detallando un plan de trabajo, el responsable y las fechas estimadas de resolución para cada uno de los puntos referidos en dicho anexo, considerando plazos razonables para garantizar la seguridad y continuidad de los servicios.";
                }
                else
                {
                    Parrafo = "Al respecto, su representada, dentro de 10 días útiles después de la recepción del presente documento, deberá presentar un Plan de acción según formato adjunto para todas las discrepancias encontradas, así como un análisis de riesgo por cada discrepancia crítica. Los plazos de cumplimiento de las discrepancias críticas deben estar acordes a la matriz de tolerabilidad del riesgo de acuerdo a lo definido en su Manual SMS 2016, para garantizar la seguridad y continuidad de los servicios.";
                }

               
                return Json(new
                {

                    rpta = true,
                    data = Parrafo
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
