using Entidades;
using Entidades.Helpers;
using LogicaNegocios;
using Newtonsoft.Json;
using PDGAC_Integrado.Controllers.Base;
using PDGAC_Integrado.Helper;
using PDGAC_Integrado.Security;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Xml.Linq;
using UtilesMVC;
using UtilesWeb;
using UtilFactoria;

namespace PDGAC_Integrado.Controllers
{
    [UserSystem]
    public class GestionRaiController : baseController
    {
        //
        // GET: /GestionRai/

        bool flg_envio_correo = Convert.ToBoolean(Convert.ToInt16(ConfigurationManager.AppSettings["Flg_Correo"].ToString()));
        public ActionResult Index(string Index = "")
        {
            T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();

            int Id_Reporte_Rai = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

            o_Rai = new T_GENM_DATOS_RAI_LN().prd_get_datos_rai(Id_Reporte_Rai);
            o_Rai.XID_REPORTE_RAI = Index;
            o_Rai.ID_PERSONA_JURIDICA = (int)EnumEmpresaRai.Id_Corpac;
            o_Rai.FLG_MODIFCAR = true;


            var errores = new T_GEND_MENSAJE_ERROR_RAI_LN().prd_get_mensaje_error_rai(Id_Reporte_Rai);
            var dictErrores = errores.ToDictionary(e => e.CAMPO, e => e.MENSAJE_ERROR);
            ViewBag.Errores = dictErrores;



            if (!o_Rai.FLG_RAI)
            {
                o_Rai.FECHA_SUCESO = ObtenerFechaSuceso(o_Rai.o_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO);
                o_Rai.HORA_SUCESO = ObtenerHoraSuceso(o_Rai.o_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO);
                o_Rai.OBS_SUCESO = o_Rai.o_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO;
            }


            return View("Index", o_Rai);
        }

        public string ObtenerHoraSuceso(string horaFechaEvento)
        {
            // Expresión regular para capturar la hora en los formatos hhmm o hh:mm seguidos de UTC
            var horaRegex = new Regex(@"\b(\d{2}:\d{2}|\d{4})\s*UTC\b");

            // Buscar coincidencia de la hora en el string
            var matchHora = horaRegex.Match(horaFechaEvento);
            if (matchHora.Success)
            {
                var horaTexto = matchHora.Groups[1].Value;

                // Si la hora es en formato hhmm (sin dos puntos), convertirla a hh:mm
                if (horaTexto.Length == 4)
                {
                    horaTexto = horaTexto.Insert(2, ":"); // Insertar el ':' en medio de la cadena
                }

                return horaTexto;
            }

            return null; // Si no se encontró una hora válida
        }

        public DateTime? ObtenerFechaSuceso(string horaFechaEvento)
        {
            // Expresión regular mejorada para detectar fechas y evitar capturar la hora
            var fechaRegex = new Regex(@"\b(\d{2}[-/.]\d{2}[-/.]\d{4}|\d{2}[-/.]\d{2}[-/.]\d{2}|\d{4}[-/.]\d{2}[-/.]\d{2}|\d{2}[A-Z]{3,9}\d{4})\b");

            // Buscar coincidencia de la fecha en el string
            var matchFecha = fechaRegex.Match(horaFechaEvento);
            if (matchFecha.Success)
            {
                var fechaTexto = matchFecha.Value;
                DateTime fechaSuceso;

                // Intentar convertir usando diferentes formatos
                if (DateTime.TryParseExact(fechaTexto, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaSuceso) ||
                    DateTime.TryParseExact(fechaTexto, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaSuceso) ||
                    DateTime.TryParseExact(fechaTexto, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaSuceso) ||
                    DateTime.TryParseExact(fechaTexto, "dd-MM-yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaSuceso) ||
                    DateTime.TryParseExact(fechaTexto, "dd/MM/yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaSuceso) ||
                    DateTime.TryParseExact(fechaTexto, "dd.MM.yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaSuceso))
                {
                    return fechaSuceso;
                }
                else
                {
                    // Intentar manejar formatos con meses en texto (e.g., 19JUL2024 o 06 AGOSTO 2024)
                    fechaTexto = ReemplazarMesesTexto(fechaTexto);
                    if (DateTime.TryParseExact(fechaTexto, "ddMMyyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaSuceso) ||
                        DateTime.TryParseExact(fechaTexto, "dd MMMM yyyy", new CultureInfo("es-ES"), DateTimeStyles.None, out fechaSuceso))
                    {
                        return fechaSuceso;
                    }
                }
            }

            return null; // Si no se encontró una fecha válida
        }

        private string ReemplazarMesesTexto(string fechaTexto)
        {
            // Diccionario para reemplazar nombres de meses en español
            var meses = new Dictionary<string, string>
            {
                { "ENERO", "01" }, { "FEBRERO", "02" }, { "MARZO", "03" }, { "ABRIL", "04" },
                { "MAYO", "05" }, { "JUNIO", "06" }, { "JULIO", "07" }, { "AGOSTO", "08" },
                { "SEPTIEMBRE", "09" }, { "OCTUBRE", "10" }, { "NOVIEMBRE", "11" }, { "DICIEMBRE", "12" },
                { "ENE", "01" }, { "FEB", "02" }, { "MAR", "03" }, { "ABR", "04" },
                { "MAY", "05" }, { "JUN", "06" }, { "JUL", "07" }, { "AGO", "08" },
                { "SEPT", "09" }, { "OCT", "10" }, { "NOV", "11" }, { "DIC", "12" }
            };

            foreach (var mes in meses)
            {
                fechaTexto = fechaTexto.Replace(mes.Key, mes.Value);
            }

            return fechaTexto;
        }



        [HttpPost]
        public JsonResult ListarDatosAeroLic(string Index, string In_Reporte)
        {
            List<T_GENM_AERONAVE_RAI> l_DATOS_BASICO = new List<T_GENM_AERONAVE_RAI>();

            if (!Index.Trim().Equals(string.Empty))
            {
                l_DATOS_BASICO = new T_GENM_AERONAVE_RAI_LN().prd_lista_datos_aero_lic(Index);
            }
            else
            {
                l_DATOS_BASICO = new T_GENM_AERONAVE_RAI_LN().prd_lista_rai_aero_lic(In_Reporte);
            }


            return Json(new { l_DATOS_BASICO = l_DATOS_BASICO });
        }

        [HttpPost]
        public JsonResult SaveRai(string o_Datos_Rai, string o_Adicionales_Rai, string l_Basico, string l_Rap, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_DATOS_RAI o_T_GENM_DATOS_RAI = JsonConvert.DeserializeObject<T_GENM_DATOS_RAI>(o_Datos_Rai, settings);
                T_GENM_ADICIONALES_RAI o_T_GENM_ADICIONALES_RAI = JsonConvert.DeserializeObject<T_GENM_ADICIONALES_RAI>(o_Adicionales_Rai, settings);
                List<T_GENM_AERONAVE_RAI> list_Basico_Lic = JsonConvert.DeserializeObject<List<T_GENM_AERONAVE_RAI>>(l_Basico, settings);
                List<T_GEND_DET_RAP_RAI> list_Rap = JsonConvert.DeserializeObject<List<T_GEND_DET_RAP_RAI>>(l_Rap, settings);

                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                //Datos del Suceso                
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.NavegacionAerea;
                o_Rai.ID_PERSONA_JURIDICA = o_T_GENM_DATOS_RAI.ID_PERSONA_JURIDICA;
                o_Rai.FECHA_SUCESO = o_T_GENM_DATOS_RAI.FECHA_SUCESO;
                o_Rai.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.LUGAR_OCURRENCIA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.LUGAR_OCURRENCIA);

                o_Rai.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.MINUTES = string.Format("{0:00}", ExtraerMin(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO));

                o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.OBS_SUCESO);
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;

                o_Rai.ID_TIPO_OCURRENCIA_RAI_l = o_T_GENM_DATOS_RAI.ID_TIPO_OCURRENCIA_RAI_l;
                o_Rai.ID_AREA_RESTRICTIVA_RAI_l = o_T_GENM_DATOS_RAI.ID_AREA_RESTRICTIVA_RAI_l;
                o_Rai.ID_FASE_VUELO_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_PRECATEGORIZACION_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI, VariablesWeb.AuthKey));

                o_Rai.ID_LUGAR_OCURRENCIA = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_RAI.ID_LUGAR_OCURRENCIA);
                o_Rai.FLG_OCURRENCIA = o_T_GENM_DATOS_RAI.FLG_OCURRENCIA;
                //o_SUCESO_NO.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.FLG_DATA_AIR_PILOT);

                o_Rai.DESC_MOTIVO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.DESC_MOTIVO);

                o_Rai.ID_TAXONOMIA_SUCESO_l = o_T_GENM_DATOS_RAI.ID_TAXONOMIA_SUCESO_l;
                o_Rai.ID_BOTON_ESTADO = o_T_GENM_DATOS_RAI.ID_BOTON_ESTADO;

                //Datos del Notificador
                List<T_GENM_ADICIONALES_RAI> l_Notificador = new List<T_GENM_ADICIONALES_RAI>();
                if (o_T_GENM_ADICIONALES_RAI != null)
                {

                    foreach (var item in o_T_GENM_ADICIONALES_RAI.SUPERVISORES.Split(';'))
                    {
                        T_GENM_ADICIONALES_RAI o_Notificadores = new T_GENM_ADICIONALES_RAI();

                        string Id_Adicional = item.Split('^')[0];

                        if (Id_Adicional == "0")
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = 0;
                        }
                        else
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey));
                        }


                        o_Notificadores.ID_LICENCIA = DataUtil.ObjectToIntTryParse(item.Split('^')[1]);
                        o_Notificadores.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(item.Split('^')[2]).ToUpper();
                        o_Notificadores.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(o_T_GENM_ADICIONALES_RAI.OBS_ADICIONAL).ToUpper();
                        l_Notificador.Add(o_Notificadores);
                    }

                }
                var xEleNotificador = new XElement("ROW",
                            from emp in l_Notificador
                            select new XElement("T_GENM_ADICIONALES_RAI",
                                           new XElement("ID_ADICIONALES_RAI", emp.ID_ADICIONALES_RAI),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("NOMBRE_SUPERVISOR", emp.NOMBRE_SUPERVISOR),
                                           new XElement("OBS_ADICIONAL", emp.OBS_ADICIONAL)
                                       ));

                //Datos Basicos 
                List<T_GENM_AERONAVE_RAI> l_Datos_Basico = new List<T_GENM_AERONAVE_RAI>();
                /*
                if (o_SUCESO_NO.FLG_DATA_AIR_PILOT == 0)
                {
                    list_Basico_Lic = new List<T_GENM_DATOS_BASICO_NAV_NO>();
                }*/

                if (list_Basico_Lic != null)
                {
                    foreach (T_GENM_AERONAVE_RAI obj_Basico in list_Basico_Lic)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        if (DataUtil.NullString(obj_Basico.XID_AERONAVE_RAI).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_AERONAVE_RAI, VariablesWeb.AuthKey));
                        }

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONA_JURIDICA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_VUELO).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                        o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                        o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.FLG_ORIGEN = obj_Basico.FLG_ORIGEN;
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_ORIGEN).ToUpper();
                        o_Datos_Basico.FLG_DESTINO = obj_Basico.FLG_DESTINO;
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_DESTINO).ToUpper();
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_EMPRESA).ToUpper();
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(obj_Basico.RUTA).ToUpper();
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(obj_Basico.NRO_PASAJERO);

                        o_Datos_Basico.ID_LICENCIA_RAI = (obj_Basico.XID_LICENCIA_RAI == null || DataUtil.NullString(obj_Basico.XID_LICENCIA_RAI).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_LICENCIA_RAI, VariablesWeb.AuthKey));
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONAL_AERONAUTICO);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_LICENCIA);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_TIPO_LICENCIA);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_TIPO_LICENCIA);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_LICENCIA);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRE_COMPLETO);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRES);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_PATERNO);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_MATERNO);
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_AERONAVE_RAI",
                                           new XElement("ID_AERONAVE_RAI", emp.ID_AERONAVE_RAI),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("NRO_VUELO", emp.NRO_VUELO),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("FLG_ORIGEN", emp.FLG_ORIGEN),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("DESC_ORIGEN", emp.DESC_ORIGEN),
                                           new XElement("FLG_DESTINO", emp.FLG_DESTINO),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_DESTINO", emp.DESC_DESTINO),
                                           new XElement("DESC_EMPRESA", emp.DESC_EMPRESA),
                                           new XElement("RUTA", emp.RUTA),
                                           new XElement("NRO_PASAJERO", emp.NRO_PASAJERO),
                                            new XElement("ID_LICENCIA_RAI", emp.ID_LICENCIA_RAI),
                                            new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                            new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                            new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                            new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                            new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                            new XElement("NOMBRE_COMPLETO", emp.NOMBRE_COMPLETO),
                                            new XElement("NOMBRES", emp.NOMBRES),
                                            new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                            new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO)

                                       ));

                List<T_GEND_DET_RAP_RAI> l_Datos_Rap = new List<T_GEND_DET_RAP_RAI>();

                if (list_Rap != null)
                {
                    foreach (T_GEND_DET_RAP_RAI obj_Rap in list_Rap)
                    {
                        T_GEND_DET_RAP_RAI o_Datos_Rap = new T_GEND_DET_RAP_RAI();

                        if (DataUtil.NullString(obj_Rap.XID_DET_RAP_RAI).Trim().Equals(string.Empty))
                        {
                            o_Datos_Rap.ID_DET_RAP_RAI = 0;
                        }
                        else
                        {
                            o_Datos_Rap.ID_DET_RAP_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Rap.XID_DET_RAP_RAI, VariablesWeb.AuthKey));
                        }

                        o_Datos_Rap.ID_RAP_RAI = DataUtil.ObjectToIntTryParse(obj_Rap.ID_RAP_RAI);
                        o_Datos_Rap.ID_EDICION_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_EDICION_RAP);
                        o_Datos_Rap.ID_REVISION_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_REVISION_RAP);
                        o_Datos_Rap.ID_CAPITULO_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_CAPITULO_RAP);
                        o_Datos_Rap.ID_NUMERO_I_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_NUMERO_I_RAP);
                        o_Datos_Rap.PUNTO_RAP = DataUtil.ObjectToStringTryParse(obj_Rap.PUNTO_RAP);
                        o_Datos_Rap.ID_NUMERO_F_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_NUMERO_F_RAP);
                        o_Datos_Rap.ID_LETRA_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_LETRA_RAP);
                        o_Datos_Rap.ID_SECUENCIA_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_SECUENCIA_RAP);
                        l_Datos_Rap.Add(o_Datos_Rap);
                    }
                }

                var xEleDatosRap = new XElement("ROW",
                            from emp in l_Datos_Rap
                            select new XElement("T_GEND_DET_RAP_RAI",
                                           new XElement("ID_DET_RAP_RAI", emp.ID_DET_RAP_RAI),
                                           new XElement("ID_RAP_RAI", emp.ID_RAP_RAI),
                                           new XElement("ID_EDICION_RAP", emp.ID_EDICION_RAP),
                                           new XElement("ID_REVISION_RAP", emp.ID_REVISION_RAP),
                                           new XElement("ID_CAPITULO_RAP", emp.ID_CAPITULO_RAP),
                                           new XElement("ID_NUMERO_I_RAP", emp.ID_NUMERO_I_RAP),
                                           new XElement("PUNTO_RAP", emp.PUNTO_RAP),
                                           new XElement("ID_NUMERO_F_RAP", emp.ID_NUMERO_F_RAP),
                                           new XElement("ID_LETRA_RAP", emp.ID_LETRA_RAP),
                                           new XElement("ID_SECUENCIA_RAP", emp.ID_SECUENCIA_RAP)
                                       ));


                if (o_Rai.ID_BOTON_ESTADO == (int)EnumEstadoRai.Desaprobado)
                {
                    o_Rai.ID_SITUACION_RAI = (int)EnumSituacionRai.Procesado;
                    o_Rai.ID_ESTADO_RAI = (int)EnumEstadoRai.Desaprobado;
                }
                else
                {
                    o_Rai.ID_SITUACION_RAI = (int)EnumSituacionRai.Procesado;
                    o_Rai.ID_ESTADO_RAI = (int)EnumEstadoRai.Finalizado;
                }

                o_Rai.ID_PERFIL = (int)EnumPerfil.Bandeja_Plan_Accion_Rai;


                if (DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_DATOS_RAI_LN().prd_insertar_rai(o_Rai, xEleNotificador, xEleDatosBasico, xEleDatosRap);
                }
                //else
                //{
                //    o_Rai.ID_DATOS_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                //    result = new T_GENM_DATOS_RAI_LN().prd_update_rai(o_Rai, xEleNotificador, xEleDatosBasico);
                //    result["Id_Datos_Rai"] = o_Rai.ID_DATOS_RAI;
                //}

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_RAI o_T_Gend_Archivo = new T_GEND_ARCHIVO_RAI();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(result["Id_Datos_Rai"]);


                                resultArchivo = new T_GEND_ARCHIVO_RAI_LN().prd_inserta_archivo(o_T_Gend_Archivo);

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
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult VerRai(string Index = "")
        {
            T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();

            o_Rai.ID_REPORTE_RAI = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Rai.FEC_REG = Variables.FechaHoy;
            o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;

            bool flg_recepcion = new T_GENM_DATOS_RAI_LN().prd_actualiza_recepcion(o_Rai);

            o_Rai = new T_GENM_DATOS_RAI_LN().prd_get_datos_rai(o_Rai.ID_REPORTE_RAI);
            o_Rai.XID_REPORTE_RAI = Index;
            o_Rai.ID_PERSONA_JURIDICA = (int)EnumEmpresaRai.Id_Corpac;
            o_Rai.FLG_MODIFCAR = false;

            return View("Index", o_Rai);
        }

        private int ExtraerHora(string HORA, string HORA_SUCESO)
        {
            try
            {
                if (HORA_SUCESO != "")
                {
                    var result = Convert.ToDateTime(HORA);
                    string test = result.ToString("HH:mm");

                    var cnt = test.Split(':').Count();

                    if (cnt == 2)
                    {

                        int HOUR = Convert.ToInt32(test.Trim().Split(':')[0]);

                        if (HOUR > 25) throw new FormatoHoraNOException(HORA_SUCESO);

                        return HOUR;
                    }

                    throw new FormatoHoraNOException(HORA_SUCESO);
                }
                else
                {
                    throw new FormatoHoraNOException(HORA_SUCESO);
                }


            }
            catch (Exception)
            {
                throw new FormatoHoraNOException(HORA);
            }
        }
        private int ExtraerMin(string HORA, string HORA_SUCESO)
        {
            try
            {
                if (HORA_SUCESO != "")
                {
                    var result = Convert.ToDateTime(HORA);
                    string test = result.ToString("HH:mm");

                    var cnt = test.Split(':').Count();

                    if (cnt == 2)
                    {
                        int MIN = Convert.ToInt32(test.Trim().Split(':')[1]);

                        if (MIN > 59) throw new FormatoHoraNOException(HORA_SUCESO);

                        return MIN;
                    }

                    throw new FormatoHoraNOException(HORA_SUCESO);
                }
                else
                {
                    throw new FormatoHoraNOException(HORA_SUCESO);
                }

            }
            catch (Exception)
            {
                throw new FormatoHoraNOException(HORA_SUCESO);
            }
        }

        public class FormatoHoraNOException : Exception
        {
            public FormatoHoraNOException(string HORA)
                : base("Formato de Hora debe ser de 24 horas. Por favor corrija la hora ingresada: " + HORA)
            {

            }
        }

        public bool SaveArchivoFisico(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaReporteRai"];

                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName.Split('^')[0];
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileName = Path.GetFileName(namefiles);
                //string FileName = FileNamex.Substring(0, FileNamex.Length - 4) + extension;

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

        public ActionResult SaveBajaRai(string Index = "")
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {
                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();

                o_Rai.FEC_ACT = DateTime.Now;
                o_Rai.FEC_ACT = Variables.FechaHoy;
                o_Rai.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                result = new T_GENM_DATOS_RAI_LN().prd_baja_rai(o_Rai);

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

        public ActionResult DownloadRai(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta_notificacion = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaReporteRai"];

            var o_Documento = new T_GENM_REPORTE_RAI();
            o_Documento.XID_REPORTE_RAI = Index;
            o_Documento = new T_GENM_REPORTE_RAI_LN().prd_det_Reporte_Rai(o_Documento);

            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta_notificacion
                + @"\" + o_Documento.NOMBRE_ARCHIVO;

            byte[] bytes = System.IO.File.ReadAllBytes(Ruta_Documento);

            Response.ContentType = "application/force-download";
            Response.AddHeader("content-disposition", "attachment; filename=" + o_Documento.NOMBRE_ARCHIVO);

            return File(Ruta_Documento, "text/plain");

        }

        public ActionResult DownloadAdjuntos(string Index)
        {
            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaReporteRai"];

            T_GEND_ARCHIVO_RAI o_Gend_Archivo = new T_GEND_ARCHIVO_RAI_LN().prd_det_files_rai(Index);


            string Ruta_Documento = @"\\" + server
                + @"\" + carpeta
                + @"\" + o_Gend_Archivo.ARCHIVO;

            string ContentType = GetMimeType(o_Gend_Archivo.ARCHIVO.Split('.')[1]);

            if (System.IO.File.Exists(Ruta_Documento))
            {
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + o_Gend_Archivo.DESCRIPCION.ToString());

                return File(Ruta_Documento, ContentType);
            }
            else
            {
                return HttpNotFound();
            }


        }

        [HttpPost]
        public JsonResult SaveProcesarRai(string o_Datos_Rai, string o_Adicionales_Rai, string l_Basico, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_DATOS_RAI o_T_GENM_DATOS_RAI = JsonConvert.DeserializeObject<T_GENM_DATOS_RAI>(o_Datos_Rai, settings);
                T_GENM_ADICIONALES_RAI o_T_GENM_ADICIONALES_RAI = JsonConvert.DeserializeObject<T_GENM_ADICIONALES_RAI>(o_Adicionales_Rai, settings);
                List<T_GENM_AERONAVE_RAI> list_Basico_Lic = JsonConvert.DeserializeObject<List<T_GENM_AERONAVE_RAI>>(l_Basico, settings);

                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                //Datos del Suceso                
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.NavegacionAerea;
                o_Rai.ID_PERSONA_JURIDICA = o_T_GENM_DATOS_RAI.ID_PERSONA_JURIDICA;
                o_Rai.FECHA_SUCESO = o_T_GENM_DATOS_RAI.FECHA_SUCESO;
                o_Rai.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.LUGAR_OCURRENCIA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.LUGAR_OCURRENCIA);

                o_Rai.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.MINUTES = string.Format("{0:00}", ExtraerMin(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO));

                o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.OBS_SUCESO);
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;

                o_Rai.ID_TIPO_OCURRENCIA_RAI_l = o_T_GENM_DATOS_RAI.ID_TIPO_OCURRENCIA_RAI_l;
                o_Rai.ID_AREA_RESTRICTIVA_RAI_l = o_T_GENM_DATOS_RAI.ID_AREA_RESTRICTIVA_RAI_l;
                o_Rai.ID_FASE_VUELO_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_PRECATEGORIZACION_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI, VariablesWeb.AuthKey));

                o_Rai.ID_LUGAR_OCURRENCIA = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_RAI.ID_LUGAR_OCURRENCIA);
                o_Rai.FLG_OCURRENCIA = o_T_GENM_DATOS_RAI.FLG_OCURRENCIA;
                //o_SUCESO_NO.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.FLG_DATA_AIR_PILOT);
                o_Rai.DESC_MOTIVO = o_T_GENM_DATOS_RAI.DESC_MOTIVO;
                o_Rai.ID_TAXONOMIA_SUCESO_l = o_T_GENM_DATOS_RAI.ID_TAXONOMIA_SUCESO_l;

                //Datos del Notificador
                List<T_GENM_ADICIONALES_RAI> l_Notificador = new List<T_GENM_ADICIONALES_RAI>();
                if (o_T_GENM_ADICIONALES_RAI != null)
                {

                    foreach (var item in o_T_GENM_ADICIONALES_RAI.SUPERVISORES.Split(';'))
                    {
                        T_GENM_ADICIONALES_RAI o_Notificadores = new T_GENM_ADICIONALES_RAI();

                        string Id_Adicional = item.Split('^')[0];

                        if (Id_Adicional == "0")
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = 0;
                        }
                        else
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey));
                        }


                        o_Notificadores.ID_LICENCIA = DataUtil.ObjectToIntTryParse(item.Split('^')[1]);
                        o_Notificadores.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(item.Split('^')[2]).ToUpper();
                        o_Notificadores.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(o_T_GENM_ADICIONALES_RAI.OBS_ADICIONAL).ToUpper();
                        l_Notificador.Add(o_Notificadores);
                    }

                }
                var xEleNotificador = new XElement("ROW",
                            from emp in l_Notificador
                            select new XElement("T_GENM_ADICIONALES_RAI",
                                           new XElement("ID_ADICIONALES_RAI", emp.ID_ADICIONALES_RAI),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("NOMBRE_SUPERVISOR", emp.NOMBRE_SUPERVISOR),
                                           new XElement("OBS_ADICIONAL", emp.OBS_ADICIONAL)
                                       ));

                //Datos Basicos 
                List<T_GENM_AERONAVE_RAI> l_Datos_Basico = new List<T_GENM_AERONAVE_RAI>();
                /*
                if (o_SUCESO_NO.FLG_DATA_AIR_PILOT == 0)
                {
                    list_Basico_Lic = new List<T_GENM_DATOS_BASICO_NAV_NO>();
                }*/

                if (list_Basico_Lic != null)
                {
                    foreach (T_GENM_AERONAVE_RAI obj_Basico in list_Basico_Lic)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        if (DataUtil.NullString(obj_Basico.XID_AERONAVE_RAI).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_AERONAVE_RAI, VariablesWeb.AuthKey));
                        }

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONA_JURIDICA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_VUELO).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                        o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                        o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.FLG_ORIGEN = obj_Basico.FLG_ORIGEN;
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_ORIGEN).ToUpper();
                        o_Datos_Basico.FLG_DESTINO = obj_Basico.FLG_DESTINO;
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_DESTINO).ToUpper();
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_EMPRESA).ToUpper();
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(obj_Basico.RUTA).ToUpper();
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(obj_Basico.NRO_PASAJERO);

                        o_Datos_Basico.ID_LICENCIA_RAI = (obj_Basico.XID_LICENCIA_RAI == null || DataUtil.NullString(obj_Basico.XID_LICENCIA_RAI).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_LICENCIA_RAI, VariablesWeb.AuthKey));
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONAL_AERONAUTICO);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_LICENCIA);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_TIPO_LICENCIA);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_TIPO_LICENCIA);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_LICENCIA);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRE_COMPLETO);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRES);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_PATERNO);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_MATERNO);
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_AERONAVE_RAI",
                                           new XElement("ID_AERONAVE_RAI", emp.ID_AERONAVE_RAI),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("NRO_VUELO", emp.NRO_VUELO),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("FLG_ORIGEN", emp.FLG_ORIGEN),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("DESC_ORIGEN", emp.DESC_ORIGEN),
                                           new XElement("FLG_DESTINO", emp.FLG_DESTINO),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_DESTINO", emp.DESC_DESTINO),
                                           new XElement("DESC_EMPRESA", emp.DESC_EMPRESA),
                                           new XElement("RUTA", emp.RUTA),
                                           new XElement("NRO_PASAJERO", emp.NRO_PASAJERO),
                                            new XElement("ID_LICENCIA_RAI", emp.ID_LICENCIA_RAI),
                                            new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                            new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                            new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                            new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                            new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                            new XElement("NOMBRE_COMPLETO", emp.NOMBRE_COMPLETO),
                                            new XElement("NOMBRES", emp.NOMBRES),
                                            new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                            new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO)

                                       ));


                o_Rai.ID_SITUACION_RAI = (int)EnumSituacionRai.Procesado;
                o_Rai.ID_ESTADO_RAI = (int)EnumEstadoRai.Derivado;

                if (!DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI).Trim().Equals(string.Empty))
                {
                    o_Rai.ID_DATOS_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_DATOS_RAI_LN().prd_save_procesar_rai(o_Rai, xEleNotificador, xEleDatosBasico);
                    result["Id_Datos_Rai"] = o_Rai.ID_DATOS_RAI;
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_RAI o_T_Gend_Archivo = new T_GEND_ARCHIVO_RAI();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(result["Id_Datos_Rai"]);


                                resultArchivo = new T_GEND_ARCHIVO_RAI_LN().prd_inserta_archivo(o_T_Gend_Archivo);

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
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveDesaprobarRai(string o_Datos_Rai, string o_Adicionales_Rai, string l_Basico, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_DATOS_RAI o_T_GENM_DATOS_RAI = JsonConvert.DeserializeObject<T_GENM_DATOS_RAI>(o_Datos_Rai, settings);
                T_GENM_ADICIONALES_RAI o_T_GENM_ADICIONALES_RAI = JsonConvert.DeserializeObject<T_GENM_ADICIONALES_RAI>(o_Adicionales_Rai, settings);
                List<T_GENM_AERONAVE_RAI> list_Basico_Lic = JsonConvert.DeserializeObject<List<T_GENM_AERONAVE_RAI>>(l_Basico, settings);

                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                //Datos del Suceso                
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.NavegacionAerea;
                o_Rai.ID_PERSONA_JURIDICA = o_T_GENM_DATOS_RAI.ID_PERSONA_JURIDICA;
                o_Rai.FECHA_SUCESO = o_T_GENM_DATOS_RAI.FECHA_SUCESO;
                o_Rai.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.LUGAR_OCURRENCIA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.LUGAR_OCURRENCIA);

                o_Rai.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.MINUTES = string.Format("{0:00}", ExtraerMin(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO));

                o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.OBS_SUCESO);
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;

                o_Rai.ID_TIPO_OCURRENCIA_RAI_l = o_T_GENM_DATOS_RAI.ID_TIPO_OCURRENCIA_RAI_l;
                o_Rai.ID_AREA_RESTRICTIVA_RAI_l = o_T_GENM_DATOS_RAI.ID_AREA_RESTRICTIVA_RAI_l;
                o_Rai.ID_FASE_VUELO_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_PRECATEGORIZACION_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI, VariablesWeb.AuthKey));

                o_Rai.ID_LUGAR_OCURRENCIA = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_RAI.ID_LUGAR_OCURRENCIA);
                o_Rai.FLG_OCURRENCIA = o_T_GENM_DATOS_RAI.FLG_OCURRENCIA;
                //o_SUCESO_NO.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.FLG_DATA_AIR_PILOT);
                o_Rai.DESC_MOTIVO = o_T_GENM_DATOS_RAI.DESC_MOTIVO;
                o_Rai.ID_TAXONOMIA_SUCESO_l = o_T_GENM_DATOS_RAI.ID_TAXONOMIA_SUCESO_l;


                //Datos del Notificador
                List<T_GENM_ADICIONALES_RAI> l_Notificador = new List<T_GENM_ADICIONALES_RAI>();
                if (o_T_GENM_ADICIONALES_RAI != null)
                {

                    foreach (var item in o_T_GENM_ADICIONALES_RAI.SUPERVISORES.Split(';'))
                    {
                        T_GENM_ADICIONALES_RAI o_Notificadores = new T_GENM_ADICIONALES_RAI();

                        string Id_Adicional = item.Split('^')[0];

                        if (Id_Adicional == "0")
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = 0;
                        }
                        else
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey));
                        }


                        o_Notificadores.ID_LICENCIA = DataUtil.ObjectToIntTryParse(item.Split('^')[1]);
                        o_Notificadores.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(item.Split('^')[2]).ToUpper();
                        o_Notificadores.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(o_T_GENM_ADICIONALES_RAI.OBS_ADICIONAL).ToUpper();
                        l_Notificador.Add(o_Notificadores);
                    }

                }
                var xEleNotificador = new XElement("ROW",
                            from emp in l_Notificador
                            select new XElement("T_GENM_ADICIONALES_RAI",
                                           new XElement("ID_ADICIONALES_RAI", emp.ID_ADICIONALES_RAI),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("NOMBRE_SUPERVISOR", emp.NOMBRE_SUPERVISOR),
                                           new XElement("OBS_ADICIONAL", emp.OBS_ADICIONAL)
                                       ));

                //Datos Basicos 
                List<T_GENM_AERONAVE_RAI> l_Datos_Basico = new List<T_GENM_AERONAVE_RAI>();
                /*
                if (o_SUCESO_NO.FLG_DATA_AIR_PILOT == 0)
                {
                    list_Basico_Lic = new List<T_GENM_DATOS_BASICO_NAV_NO>();
                }*/

                if (list_Basico_Lic != null)
                {
                    foreach (T_GENM_AERONAVE_RAI obj_Basico in list_Basico_Lic)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        if (DataUtil.NullString(obj_Basico.XID_AERONAVE_RAI).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_AERONAVE_RAI, VariablesWeb.AuthKey));
                        }

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONA_JURIDICA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_VUELO).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                        o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                        o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.FLG_ORIGEN = obj_Basico.FLG_ORIGEN;
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_ORIGEN).ToUpper();
                        o_Datos_Basico.FLG_DESTINO = obj_Basico.FLG_DESTINO;
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_DESTINO).ToUpper();
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_EMPRESA).ToUpper();
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(obj_Basico.RUTA).ToUpper();
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(obj_Basico.NRO_PASAJERO);

                        o_Datos_Basico.ID_LICENCIA_RAI = (obj_Basico.XID_LICENCIA_RAI == null || DataUtil.NullString(obj_Basico.XID_LICENCIA_RAI).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_LICENCIA_RAI, VariablesWeb.AuthKey));
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONAL_AERONAUTICO);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_LICENCIA);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_TIPO_LICENCIA);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_TIPO_LICENCIA);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_LICENCIA);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRE_COMPLETO);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRES);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_PATERNO);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_MATERNO);
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_AERONAVE_RAI",
                                           new XElement("ID_AERONAVE_RAI", emp.ID_AERONAVE_RAI),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("NRO_VUELO", emp.NRO_VUELO),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("FLG_ORIGEN", emp.FLG_ORIGEN),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("DESC_ORIGEN", emp.DESC_ORIGEN),
                                           new XElement("FLG_DESTINO", emp.FLG_DESTINO),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_DESTINO", emp.DESC_DESTINO),
                                           new XElement("DESC_EMPRESA", emp.DESC_EMPRESA),
                                           new XElement("RUTA", emp.RUTA),
                                           new XElement("NRO_PASAJERO", emp.NRO_PASAJERO),
                                            new XElement("ID_LICENCIA_RAI", emp.ID_LICENCIA_RAI),
                                            new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                            new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                            new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                            new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                            new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                            new XElement("NOMBRE_COMPLETO", emp.NOMBRE_COMPLETO),
                                            new XElement("NOMBRES", emp.NOMBRES),
                                            new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                            new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO)

                                       ));


                o_Rai.ID_ESTADO_RAI = (int)EnumEstadoRai.Desaprobado;


                if (!DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI).Trim().Equals(string.Empty))
                {
                    o_Rai.ID_DATOS_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_DATOS_RAI_LN().prd_save_desaprobar_rai(o_Rai, xEleNotificador, xEleDatosBasico);
                    result["Id_Datos_Rai"] = o_Rai.ID_DATOS_RAI;
                }


                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_RAI o_T_Gend_Archivo = new T_GEND_ARCHIVO_RAI();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(result["Id_Datos_Rai"]);


                                resultArchivo = new T_GEND_ARCHIVO_RAI_LN().prd_inserta_archivo(o_T_Gend_Archivo);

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
            }, JsonRequestBehavior.AllowGet);
        }


        public ActionResult SaveHabilitarRai(T_GENM_DATOS_RAI o_Rai)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {

                o_Rai.FEC_ACT = DateTime.Now;
                o_Rai.FEC_ACT = Variables.FechaHoy;
                o_Rai.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Rai.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                o_Rai.ID_ESTADO_RAI = (int)EnumEstadoRai.PorDerivar;

                result = new T_GENM_DATOS_RAI_LN().prd_save_habilitar_rai(o_Rai);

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

        public ActionResult RegistrarAC(string Index = "", int Ident = 0)
        {
            T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();

            o_Rai.ID_REPORTE_RAI = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));
            o_Rai.FEC_REG = Variables.FechaHoy;
            o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
            o_Rai.IDENTIFICADOR = Ident;

            bool flg_recepcion = new T_GENM_DATOS_RAI_LN().prd_update_recepcion(o_Rai);

            o_Rai = new T_GENM_DATOS_RAI_LN().prd_view_datos_rai(o_Rai.ID_REPORTE_RAI, o_Rai.IDENTIFICADOR);
            o_Rai.XID_REPORTE_RAI = Index;
            o_Rai.ID_PERSONA_JURIDICA = (int)EnumEmpresaRai.Id_Corpac;
            o_Rai.FLG_MODIFCAR = false;
            o_Rai.l_T_MAE_TAXONOMIA_SUCESO = o_Rai.l_T_MAE_TAXONOMIA_SUCESO.Where(p => !o_Rai.l_ID_TAXONOMIA_SUCESO.Contains(p.CODIGO)).ToList();


            return View("RegistrarAC", o_Rai);
        }

        [HttpPost]
        public JsonResult ListarBandeja(string Index, string Ident)
        {
            List<T_GEND_BANDEJA_RAI> l_Bandeja = new List<T_GEND_BANDEJA_RAI>();

            if (!DataUtil.NullString(Index).Trim().Equals(string.Empty))
            {
                l_Bandeja = new T_GEND_BANDEJA_RAI_LN().prd_select_bandeja_rai(Index, Ident);

            }

            return Json(new { l_Observacion = l_Bandeja });
        }

        public ActionResult DatosAccionCorrectiva(string Index)
        {
            int Id_CT = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            int Id_Usuario = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
            int Id_Datos_Rai = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

            T_GEND_BANDEJA_RAI o_Mensaje = new T_GEND_BANDEJA_RAI();
            o_Mensaje.l_T_MAE_SITUACION_NOTIFICACION = new T_MAE_SITUACION_NOTIFICACION_LN().prd_select_situ_bandeja_rai().Where(p => p.ID_SITUACION_NOTIFICACION == 2 || p.ID_SITUACION_NOTIFICACION == 4).ToList(); ;
            o_Mensaje.l_T_GENM_COORDINACION_TECNICA = new T_GENM_TRABAJADOR_LN().prd_select_ct_area(Id_Datos_Rai, Id_CT);
            o_Mensaje.l_T_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_get_personal_rai(Id_CT).Where(p => p.ID_USUARIO != Id_Usuario).ToList();
            o_Mensaje.l_T_GENM_USUARIO_INSPECTOR = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_get_inspector_rai(Id_Datos_Rai, Id_CT).ToList();

            ViewBag.Inspectores = o_Mensaje.l_T_GENM_USUARIO_INSPECTOR;



            o_Mensaje.ID_COORDINACION_TECNICA = Id_CT;

            return PartialView("DatosAccionCorrectiva", o_Mensaje);

        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetPersonalRai(int Id_CT)
        {
            try
            {
                List<T_GENM_USUARIO> l_T_Genm_Usuario = new List<T_GENM_USUARIO>();

                l_T_Genm_Usuario = new T_GENM_USUARIO_LN().prd_get_personal_rai(Id_CT);


                return Json(new
                {
                    rpta = true,
                    data = l_T_Genm_Usuario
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
        public JsonResult GetInspectorRai(string Index = "", int Id_CT = 0)
        {
            try
            {
                int Id_Datos_Rai = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Inspector = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                if (Id_CT == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_CT == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Inspector = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_get_inspector_rai(Id_Datos_Rai, Id_CT);
                }
                else
                {
                    l_T_Genm_Inspector = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_get_otro_inspector_rai(Id_CT);
                }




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

        [HttpPost]
        public ActionResult SaveMensaje(T_GEND_BANDEJA_RAI o_T_Genm_Bandeja)
        {

            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];

            try
            {
                List<T_GEND_FILE_RESPUESTA_RAI> l_Archivo = new List<T_GEND_FILE_RESPUESTA_RAI>();

                string message = "";
                string nombre = "";
                string ruta = "";



                if (o_T_Genm_Bandeja.file_solicitud != null)
                {
                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in o_T_Genm_Bandeja.file_solicitud)
                    {

                        if (SaveArchivoAC(DOCUMENTO_ADJUNTO, out message, out nombre, out ruta))
                        {
                            T_GEND_FILE_RESPUESTA_RAI o_Archivo = new T_GEND_FILE_RESPUESTA_RAI();
                            o_Archivo.ARCHIVO = message;
                            o_Archivo.DESCRIPCION = nombre;
                            l_Archivo.Add(o_Archivo);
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

                var xEleArchivo = new XElement("ROW",
                        from emp in l_Archivo
                        select new XElement("T_GEND_FILE_RESPUESTA_RAI",
                                        new XElement("ARCHIVO", emp.ARCHIVO),
                                        new XElement("DESCRIPCION", emp.DESCRIPCION)
                                    ));

                o_T_Genm_Bandeja.FEC_ACT = DateTime.Now;
                o_T_Genm_Bandeja.FEC_REG = DateTime.Now;
                o_T_Genm_Bandeja.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_T_Genm_Bandeja.ID_CARGO_ENVIA = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCARGO.Trim(), VariablesWeb.AuthKey));
                o_T_Genm_Bandeja.ID_CT_ENVIA = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));


                result = new T_GEND_BANDEJA_RAI_LN().prd_registrar_mensaje_rai(o_T_Genm_Bandeja, xEleArchivo);

                if (!Convert.ToBoolean(result["flag"]))
                {
                    lista.Add("*", result["message"].ToString());
                    return Json(new
                    {
                        rpta = false,
                        errores = lista
                    }, JsonRequestBehavior.AllowGet);
                }
                //else
                //{
                //    string CorreoCia = ConfigurationManager.AppSettings["CorreoCIAA"].ToString();
                //    string CorreoPSA = new T_GENM_OBSERVACION_CIAA_LN().prd_get_email(o_T_Genm_Archivo.XID_SUCESO_AEREO);
                //    CCorreo mail = new CCorreo();
                //    StringBuilder MailBody = new StringBuilder();
                //    MailBody.Append("Buen Día Estimad@<br/><br/>");
                //    MailBody.Append(o_T_Genm_Archivo.RESPUESTA + "<br/><br/>");
                //    MailBody.Append("El código del suceso es: <b>" + DataUtil.ObjectToStringTryParse(o_T_Genm_Archivo.CODIGO_CIAA) + "</b>.<br/><br/>");
                //    MailBody.Append("Saludos.");
                //    mail.EnviarArchivoAdjuntoCiaa(CorreoCia, CorreoPSA, "Respuesta del Accidente Ocurrido", MailBody, "Formato de Formalizacion", "", "", ArrayReport, o_T_Genm_Archivo.file_solicitud);

                //}
                return Json(new
                {
                    rpta = true,
                    errores = "Enviado exitosamente.",
                    flg_situacion = DataUtil.ObjectToIntTryParse(o_T_Genm_Bandeja.ID_SITUACION_NOTIFICACION),
                    flg_mensaje = "0"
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

        [HttpPost]
        public JsonResult SaveRaiOld(string o_Datos_Rai, string o_Adicionales_Rai, string l_Basico, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_DATOS_RAI o_T_GENM_DATOS_RAI = JsonConvert.DeserializeObject<T_GENM_DATOS_RAI>(o_Datos_Rai, settings);
                T_GENM_ADICIONALES_RAI o_T_GENM_ADICIONALES_RAI = JsonConvert.DeserializeObject<T_GENM_ADICIONALES_RAI>(o_Adicionales_Rai, settings);
                List<T_GENM_AERONAVE_RAI> list_Basico_Lic = JsonConvert.DeserializeObject<List<T_GENM_AERONAVE_RAI>>(l_Basico, settings);

                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                //Datos del Suceso                
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.NavegacionAerea;
                o_Rai.ID_PERSONA_JURIDICA = o_T_GENM_DATOS_RAI.ID_PERSONA_JURIDICA;
                o_Rai.FECHA_SUCESO = o_T_GENM_DATOS_RAI.FECHA_SUCESO;
                o_Rai.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.LUGAR_OCURRENCIA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.LUGAR_OCURRENCIA);

                o_Rai.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.MINUTES = string.Format("{0:00}", ExtraerMin(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO));

                o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.OBS_SUCESO);
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;

                o_Rai.ID_TIPO_OCURRENCIA_RAI_l = o_T_GENM_DATOS_RAI.ID_TIPO_OCURRENCIA_RAI_l;
                o_Rai.ID_AREA_RESTRICTIVA_RAI_l = o_T_GENM_DATOS_RAI.ID_AREA_RESTRICTIVA_RAI_l;
                o_Rai.ID_FASE_VUELO_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_PRECATEGORIZACION_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI, VariablesWeb.AuthKey));

                o_Rai.ID_LUGAR_OCURRENCIA = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_RAI.ID_LUGAR_OCURRENCIA);
                o_Rai.FLG_OCURRENCIA = o_T_GENM_DATOS_RAI.FLG_OCURRENCIA;
                //o_SUCESO_NO.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.FLG_DATA_AIR_PILOT);

                o_Rai.ID_TAXONOMIA_SUCESO_l = o_T_GENM_DATOS_RAI.ID_TAXONOMIA_SUCESO_l;

                //Datos del Notificador
                List<T_GENM_ADICIONALES_RAI> l_Notificador = new List<T_GENM_ADICIONALES_RAI>();
                if (o_T_GENM_ADICIONALES_RAI != null)
                {

                    foreach (var item in o_T_GENM_ADICIONALES_RAI.SUPERVISORES.Split(';'))
                    {
                        T_GENM_ADICIONALES_RAI o_Notificadores = new T_GENM_ADICIONALES_RAI();

                        string Id_Adicional = item.Split('^')[0];

                        if (Id_Adicional == "0")
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = 0;
                        }
                        else
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey));
                        }


                        o_Notificadores.ID_LICENCIA = DataUtil.ObjectToIntTryParse(item.Split('^')[1]);
                        o_Notificadores.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(item.Split('^')[2]).ToUpper();
                        o_Notificadores.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(o_T_GENM_ADICIONALES_RAI.OBS_ADICIONAL).ToUpper();
                        l_Notificador.Add(o_Notificadores);
                    }

                }
                var xEleNotificador = new XElement("ROW",
                            from emp in l_Notificador
                            select new XElement("T_GENM_ADICIONALES_RAI",
                                           new XElement("ID_ADICIONALES_RAI", emp.ID_ADICIONALES_RAI),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("NOMBRE_SUPERVISOR", emp.NOMBRE_SUPERVISOR),
                                           new XElement("OBS_ADICIONAL", emp.OBS_ADICIONAL)
                                       ));

                //Datos Basicos 
                List<T_GENM_AERONAVE_RAI> l_Datos_Basico = new List<T_GENM_AERONAVE_RAI>();
                /*
                if (o_SUCESO_NO.FLG_DATA_AIR_PILOT == 0)
                {
                    list_Basico_Lic = new List<T_GENM_DATOS_BASICO_NAV_NO>();
                }*/

                if (list_Basico_Lic != null)
                {
                    foreach (T_GENM_AERONAVE_RAI obj_Basico in list_Basico_Lic)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        if (DataUtil.NullString(obj_Basico.XID_AERONAVE_RAI).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_AERONAVE_RAI, VariablesWeb.AuthKey));
                        }

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONA_JURIDICA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_VUELO).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                        o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                        o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.FLG_ORIGEN = obj_Basico.FLG_ORIGEN;
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_ORIGEN).ToUpper();
                        o_Datos_Basico.FLG_DESTINO = obj_Basico.FLG_DESTINO;
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_DESTINO).ToUpper();
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_EMPRESA).ToUpper();
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(obj_Basico.RUTA).ToUpper();
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(obj_Basico.NRO_PASAJERO);

                        o_Datos_Basico.ID_LICENCIA_RAI = (obj_Basico.XID_LICENCIA_RAI == null || DataUtil.NullString(obj_Basico.XID_LICENCIA_RAI).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_LICENCIA_RAI, VariablesWeb.AuthKey));
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONAL_AERONAUTICO);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_LICENCIA);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_TIPO_LICENCIA);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_TIPO_LICENCIA);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_LICENCIA);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRE_COMPLETO);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRES);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_PATERNO);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_MATERNO);
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_AERONAVE_RAI",
                                           new XElement("ID_AERONAVE_RAI", emp.ID_AERONAVE_RAI),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("NRO_VUELO", emp.NRO_VUELO),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("FLG_ORIGEN", emp.FLG_ORIGEN),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("DESC_ORIGEN", emp.DESC_ORIGEN),
                                           new XElement("FLG_DESTINO", emp.FLG_DESTINO),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_DESTINO", emp.DESC_DESTINO),
                                           new XElement("DESC_EMPRESA", emp.DESC_EMPRESA),
                                           new XElement("RUTA", emp.RUTA),
                                           new XElement("NRO_PASAJERO", emp.NRO_PASAJERO),
                                            new XElement("ID_LICENCIA_RAI", emp.ID_LICENCIA_RAI),
                                            new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                            new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                            new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                            new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                            new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                            new XElement("NOMBRE_COMPLETO", emp.NOMBRE_COMPLETO),
                                            new XElement("NOMBRES", emp.NOMBRES),
                                            new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                            new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO)

                                       ));




                if (DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI).Trim().Equals(string.Empty))
                {
                    XElement xEleDatosRap = new XElement("");
                    result = new T_GENM_DATOS_RAI_LN().prd_insertar_rai(o_Rai, xEleNotificador, xEleDatosBasico, xEleDatosRap);
                }
                else
                {
                    o_Rai.ID_DATOS_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                    result = new T_GENM_DATOS_RAI_LN().prd_update_rai(o_Rai, xEleNotificador, xEleDatosBasico);
                    result["Id_Datos_Rai"] = o_Rai.ID_DATOS_RAI;
                }

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_RAI o_T_Gend_Archivo = new T_GEND_ARCHIVO_RAI();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(result["Id_Datos_Rai"]);


                                resultArchivo = new T_GEND_ARCHIVO_RAI_LN().prd_inserta_archivo(o_T_Gend_Archivo);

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
            }, JsonRequestBehavior.AllowGet);
        }

        public bool SaveArchivoAC(HttpPostedFileBase Archivo, out string message, out string nombre_archivo, out string ruta)
        {
            try
            {


                string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
                string carpeta = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];


                string Ruta_Documento = @"\\" + server
                                    + @"\" + carpeta;



                string namefiles = Archivo.FileName;
                string extension = Path.GetExtension(namefiles).ToLower();

                string FileNamex = Path.GetFileName(namefiles);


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
                nombre_archivo = namefiles;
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

        public ActionResult _DownloadFileMain(string Index)
        {

            var o_Archivo = new T_GEND_FILE_RESPUESTA_RAI_LN().prd_get_archivo_main(Index);

            string server = System.Web.Configuration.WebConfigurationManager.AppSettings["ServidorArchivos"];
            string archivo = System.Web.Configuration.WebConfigurationManager.AppSettings["CarpetaACRai"];

            string Ruta_Documento = @"\\" + server + @"\" + archivo;

            Ruta_Documento = Ruta_Documento + @"\" + o_Archivo.ARCHIVO;
            string contentType = MimeMapping.GetMimeMapping(o_Archivo.ARCHIVO);

            Response.AddHeader("Content-Disposition", "inline; filename=" + o_Archivo.DESCRIPCION);

            return File(Ruta_Documento, contentType);
        }

        [AjaxOnly]
        public JsonResult ValidarMensaje(int Id_Identificador)
        {

            string message = "";
            string str_mensaje = "";

            try
            {
                str_mensaje = new T_GEND_BANDEJA_RAI_LN().prd_valida_envio(Id_Identificador);

            }
            catch (Exception ex)
            {
                message = ex.Message;
            }

            return Json(new
            {
                flg_mensaje = DataUtil.ObjectToStringTryParse(str_mensaje.Split('^')[0]),
                flg_situacion = DataUtil.ObjectToStringTryParse(str_mensaje.Split('^')[1]),
                message = message
            }, JsonRequestBehavior.AllowGet);

        }

        [AjaxOnly]
        [HttpPost]
        public ActionResult SaveAdrep(T_GENM_DATOS_RAI o_Rai)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();

            try
            {
                o_Rai.ID_DATOS_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(o_Rai.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FEC_ACT = Variables.FechaHoy;
                o_Rai.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;

                result = new T_GENM_DATOS_RAI_LN().prd_update_rai_adrep(o_Rai);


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

        [HttpPost]
        public JsonResult SaveTrasladarRai(string o_Datos_Rai)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_DATOS_RAI o_T_GENM_DATOS_RAI = JsonConvert.DeserializeObject<T_GENM_DATOS_RAI>(o_Datos_Rai, settings);

                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                //Datos del Suceso                
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.NavegacionAerea;
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;
                o_Rai.ID_AREA_RESTRICTIVA_RAI_l = o_T_GENM_DATOS_RAI.ID_AREA_RESTRICTIVA_RAI_l;

                o_Rai.ID_SITUACION_RAI = (int)EnumSituacionRai.Procesado;
                o_Rai.ID_ESTADO_RAI = (int)EnumEstadoRai.Derivado;
                o_Rai.ID_PERFIL = (int)EnumPerfil.Bandeja_Rai_Trasladados;

                result = new T_GENM_DATOS_RAI_LN().prd_save_trasladar_rai(o_Rai);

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
                    if (flg_envio_correo)
                    {
                        string codigo = new T_GENM_REPORTE_RAI_LN().prd_get_reporte_rai(o_Rai.ID_REPORTE_RAI).NOMBRE_ARCHIVO;
                        var l_Seguimiento = new T_GEND_TRASLADAR_RAI_LN().prd_get_pasos_rai(o_Rai.ID_REPORTE_RAI);
                        string CorreoMain = VariablesWeb.oT_Genm_Usuario.LOGIN.ToLower() + "@mtc.gob.pe";
                        string CorreoCC = new T_GENM_DATOS_RAI_LN().prd_correo_trasladar_rai(o_Rai.ID_REPORTE_RAI);
                        string UrlSoftware = "https://siidgac.mtc.gob.pe";
                        CCorreo mail = new CCorreo();
                        StringBuilder MailBody = new StringBuilder();

                        MailBody.Append("Buen Día Estimad@<br/><br/>");

                        MailBody.Append("El presente correo es para informarle sobre el seguimiento del Reporte RAI: " + codigo + ".<br/><br/>");

                        MailBody.Append("A continuación, se detalla el estado actual de los pasos realizados en el reporte:<br/><br/>");

                        MailBody.Append("<table border='1' style='border-collapse:collapse; width:100%;'>");
                        MailBody.Append("<thead>");
                        MailBody.Append("<tr>");
                        MailBody.Append("<th>Paso</th>");
                        MailBody.Append("<th>Descripción</th>");
                        MailBody.Append("<th>Usuario</th>");
                        MailBody.Append("<th>Mensaje</th>");
                        MailBody.Append("</tr>");
                        MailBody.Append("</thead>");
                        MailBody.Append("<tbody>");

                        foreach (var item in l_Seguimiento)
                        {
                            MailBody.Append("<tr>");
                            MailBody.Append("<td>" + item.PASO + "</td>");
                            MailBody.Append("<td>" + item.DESC_CT + "</td>");
                            MailBody.Append("<td>" + item.LOGIN + "</td>");
                            MailBody.Append("<td>" + item.MENSAJE + "</td>");
                            MailBody.Append("</tr>");
                        }

                        MailBody.Append("</tbody>");
                        MailBody.Append("</table>");

                        MailBody.Append("<br/><br/>");
                        MailBody.Append("Por favor, no dude en ingresar al sistema a través del siguiente <a href='" + UrlSoftware + "'>enlace</a> para más detalles.<br/><br/>");
                        MailBody.Append("Quedamos atentos a cualquier consulta.<br/><br/>");
                        MailBody.Append("Saludos cordiales.<br/><br/>");

                        mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Seguimiento Reporte RAI " + codigo, MailBody, "", "", "", null, null);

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
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }

        public ActionResult IndexRai(string Index = "")
        {
            T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();

            int Id_Reporte_Rai = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

            o_Rai = new T_GENM_DATOS_RAI_LN().prd_get_datos_rai(Id_Reporte_Rai);
            o_Rai.XID_REPORTE_RAI = Index;
            o_Rai.ID_PERSONA_JURIDICA = (int)EnumEmpresaRai.Id_Corpac;
            o_Rai.FLG_MODIFCAR = true;


            var errores = new T_GEND_MENSAJE_ERROR_RAI_LN().prd_get_mensaje_error_rai(Id_Reporte_Rai);
            var dictErrores = errores.ToDictionary(e => e.CAMPO, e => e.MENSAJE_ERROR);
            ViewBag.Errores = dictErrores;



            if (!o_Rai.FLG_RAI)
            {
                o_Rai.FECHA_SUCESO = ObtenerFechaSuceso(o_Rai.o_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO);
                o_Rai.HORA_SUCESO = ObtenerHoraSuceso(o_Rai.o_T_GENM_REPORTE_RAI.HORA_FECHA_EVENTO);
                o_Rai.OBS_SUCESO = o_Rai.o_T_GENM_REPORTE_RAI.DESCRIPCION_EVENTO;
            }

            o_Rai.FLG_USUARIO_BOTON = VariablesWeb.oT_Genm_Usuario.ID_USUARIO == o_Rai.ID_USUAIO_BOTON ? true : false;

            return View("IndexRai", o_Rai);
        }

        public ActionResult DatosTraslado(string Index)
        {
            int Id_CT = DataUtil.NullString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(VariablesWeb.oT_Genm_Usuario.XCOORDINACION_TECNICA, VariablesWeb.AuthKey));
            int Id_Usuario = DataUtil.ObjectToIntTryParse(VariablesWeb.oT_Genm_Usuario.ID_USUARIO);
            int Id_Reporte_Rai = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

            T_GEND_BANDEJA_RAI o_Mensaje = new T_GEND_BANDEJA_RAI();
            //o_Mensaje.l_T_MAE_SITUACION_NOTIFICACION = new T_MAE_SITUACION_NOTIFICACION_LN().prd_select_situ_bandeja_rai().Where(p => p.ID_SITUACION_NOTIFICACION == 2 || p.ID_SITUACION_NOTIFICACION == 4).ToList(); ;
            o_Mensaje.l_T_GENM_COORDINACION_TECNICA = new T_GENM_TRABAJADOR_LN().prd_select_ct_rai(Id_CT);
            //o_Mensaje.l_T_GENM_USUARIO = new T_GENM_USUARIO_LN().prd_get_personal_rai(Id_CT).Where(p => p.ID_USUARIO != Id_Usuario).ToList();
            o_Mensaje.l_T_GENM_USUARIO_INSPECTOR = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_get_data_inspector_rai(Id_Reporte_Rai, Id_CT).ToList();

            ViewBag.Inspectores = o_Mensaje.l_T_GENM_USUARIO_INSPECTOR.Where(inspector => inspector.ID_USUARIO != VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList(); ;



            o_Mensaje.ID_COORDINACION_TECNICA = Id_CT;

            return PartialView("DatosTraslado", o_Mensaje);

        }

        [HttpPost]
        [AjaxOnly]
        public JsonResult GetInspectorTrasladoRai(string Index = "", int Id_CT = 0)
        {
            try
            {
                int Id_Reporte = DataUtil.NullString(Index).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(Index.Trim(), VariablesWeb.AuthKey));

                List<T_GENM_TIPO_INSPECTOR_EMP_DS> l_T_Genm_Inspector = new List<T_GENM_TIPO_INSPECTOR_EMP_DS>();

                if (Id_CT == (int)EnumCoordinacionTecnica.Aeronavegavilidad || Id_CT == (int)EnumCoordinacionTecnica.Operaciones)
                {
                    l_T_Genm_Inspector = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_get_data_inspector_rai(Id_Reporte, Id_CT);
                }
                else
                {
                    l_T_Genm_Inspector = new T_GENM_TIPO_INSPECTOR_EMP_DS_LN().prd_get_otro_inspector_rai(Id_CT);
                }

                l_T_Genm_Inspector = l_T_Genm_Inspector.Where(inspector => inspector.ID_USUARIO != VariablesWeb.oT_Genm_Usuario.ID_USUARIO).ToList();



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

        public ActionResult SaveEnviarRai(T_GEND_TRASLADAR_RAI o_Rai)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();


            try
            {

                o_Rai.FEC_ACT = DateTime.Now;
                o_Rai.FEC_ACT = Variables.FechaHoy;
                o_Rai.ID_USUARIO_ACT = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_Rai.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;
                o_Rai.ID_PERFIL = (int)EnumPerfil.Bandeja_Rai_Trasladados;

                result = new T_GEND_TRASLADAR_RAI_LN().prd_save_enviar_rai(o_Rai);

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
                    if (flg_envio_correo)
                    {
                        string codigo = new T_GENM_REPORTE_RAI_LN().prd_get_reporte_rai(o_Rai.ID_REPORTE_RAI).NOMBRE_ARCHIVO;
                        var l_Seguimiento = new T_GEND_TRASLADAR_RAI_LN().prd_get_pasos_rai(o_Rai.ID_REPORTE_RAI);
                        string CorreoMain = VariablesWeb.oT_Genm_Usuario.LOGIN.ToLower() + "@mtc.gob.pe";
                        string CorreoCC = new T_GENM_DATOS_RAI_LN().prd_correo_trasladar_rai(o_Rai.ID_REPORTE_RAI);
                        string UrlSoftware = "https://siidgac.mtc.gob.pe";
                        CCorreo mail = new CCorreo();
                        StringBuilder MailBody = new StringBuilder();

                        MailBody.Append("Buen Día Estimad@<br/><br/>");

                        MailBody.Append("El presente correo es para informarle sobre el seguimiento del Reporte RAI: " + codigo + ".<br/><br/>");

                        MailBody.Append("A continuación, se detalla el estado actual de los pasos realizados en el reporte:<br/><br/>");

                        MailBody.Append("<table border='1' style='border-collapse:collapse; width:100%;'>");
                        MailBody.Append("<thead>");
                        MailBody.Append("<tr>");
                        MailBody.Append("<th>Paso</th>");
                        MailBody.Append("<th>Descripción</th>");
                        MailBody.Append("<th>Usuario</th>");
                        MailBody.Append("<th>Mensaje</th>");
                        MailBody.Append("</tr>");
                        MailBody.Append("</thead>");
                        MailBody.Append("<tbody>");

                        foreach (var item in l_Seguimiento)
                        {
                            MailBody.Append("<tr>");
                            MailBody.Append("<td>" + item.PASO + "</td>");
                            MailBody.Append("<td>" + item.DESC_CT + "</td>");
                            MailBody.Append("<td>" + item.LOGIN + "</td>");
                            MailBody.Append("<td>" + item.MENSAJE + "</td>");
                            MailBody.Append("</tr>");
                        }

                        MailBody.Append("</tbody>");
                        MailBody.Append("</table>");

                        MailBody.Append("<br/><br/>");
                        MailBody.Append("Por favor, no dude en ingresar al sistema a través del siguiente <a href='" + UrlSoftware + "'>enlace</a> para más detalles.<br/><br/>");
                        MailBody.Append("Quedamos atentos a cualquier consulta.<br/><br/>");
                        MailBody.Append("Saludos cordiales.<br/><br/>");

                        mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Seguimiento Reporte RAI " + codigo, MailBody, "", "", "", null, null);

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
                url = Url.Action("Index")
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveFinalizarRai(string o_Datos_Rai, string o_Adicionales_Rai, string l_Basico, string l_Rap, List<HttpPostedFileBase> Documento)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            Dictionary<string, object> lista = new Dictionary<string, object>();
            Dictionary<string, object> resultArchivo = new Dictionary<string, object>();

            try
            {
                if (Documento != null)
                {
                    int cant = 0;
                    int size_file = 0;


                    foreach (HttpPostedFileBase DOCUMENTO_ADJUNTO in Documento)
                    {
                        size_file = DOCUMENTO_ADJUNTO.ContentLength;
                        if (size_file > 5242880) //5MB
                        {
                            cant = cant + 1;

                        }
                    }

                    if (cant > 0)
                    {
                        lista.Add("*", "El tamaño máximo de cada archivo debe ser de 5MB");
                        return Json(new
                        {
                            rpta = false,
                            errores = lista
                        }, JsonRequestBehavior.AllowGet);
                    }
                }

                var settings = new JsonSerializerSettings
                {
                    NullValueHandling = NullValueHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore
                };

                T_GENM_DATOS_RAI o_T_GENM_DATOS_RAI = JsonConvert.DeserializeObject<T_GENM_DATOS_RAI>(o_Datos_Rai, settings);
                T_GENM_ADICIONALES_RAI o_T_GENM_ADICIONALES_RAI = JsonConvert.DeserializeObject<T_GENM_ADICIONALES_RAI>(o_Adicionales_Rai, settings);
                List<T_GENM_AERONAVE_RAI> list_Basico_Lic = JsonConvert.DeserializeObject<List<T_GENM_AERONAVE_RAI>>(l_Basico, settings);
                List<T_GEND_DET_RAP_RAI> list_Rap = JsonConvert.DeserializeObject<List<T_GEND_DET_RAP_RAI>>(l_Rap, settings);

                T_GENM_DATOS_RAI o_Rai = new T_GENM_DATOS_RAI();
                //Datos del Suceso                
                o_Rai.ID_REPORTE_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_REPORTE_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_COORDINACION_TECNICA = (int)EnumCoordinacionTecnica.NavegacionAerea;
                o_Rai.ID_PERSONA_JURIDICA = o_T_GENM_DATOS_RAI.ID_PERSONA_JURIDICA;
                o_Rai.FECHA_SUCESO = o_T_GENM_DATOS_RAI.FECHA_SUCESO;
                o_Rai.HORA_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.LUGAR_OCURRENCIA = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.LUGAR_OCURRENCIA);

                o_Rai.HOUR = ExtraerHora(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO);
                o_Rai.MINUTES = string.Format("{0:00}", ExtraerMin(DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.HORA_SUCESO), o_T_GENM_DATOS_RAI.HORA_SUCESO));

                o_Rai.OBS_SUCESO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.OBS_SUCESO);
                o_Rai.FEC_REG = Variables.FechaHoy;
                o_Rai.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                o_Rai.FLG_ESTADO = true;

                o_Rai.ID_TIPO_OCURRENCIA_RAI_l = o_T_GENM_DATOS_RAI.ID_TIPO_OCURRENCIA_RAI_l;
                //o_Rai.ID_AREA_RESTRICTIVA_RAI_l = o_T_GENM_DATOS_RAI.ID_AREA_RESTRICTIVA_RAI_l;
                o_Rai.ID_FASE_VUELO_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_FASE_VUELO_RAI, VariablesWeb.AuthKey));
                o_Rai.ID_PRECATEGORIZACION_RAI = DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI).Trim().Equals(string.Empty) ? 0 : DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_PRECATEGORIZACION_RAI, VariablesWeb.AuthKey));

                o_Rai.ID_LUGAR_OCURRENCIA = DataUtil.ObjectToIntTryParse(o_T_GENM_DATOS_RAI.ID_LUGAR_OCURRENCIA);
                o_Rai.FLG_OCURRENCIA = o_T_GENM_DATOS_RAI.FLG_OCURRENCIA;
                //o_SUCESO_NO.FLG_DATA_AIR_PILOT = DataUtil.ObjectToIntTryParse(o_T_GENM_SUCESO_NO.FLG_DATA_AIR_PILOT);

                o_Rai.DESC_MOTIVO = DataUtil.ObjectToStringTryParse(o_T_GENM_DATOS_RAI.DESC_MOTIVO);

                o_Rai.ID_TAXONOMIA_SUCESO_l = o_T_GENM_DATOS_RAI.ID_TAXONOMIA_SUCESO_l;
                o_Rai.ID_BOTON_ESTADO = o_T_GENM_DATOS_RAI.ID_BOTON_ESTADO;

                //Datos del Notificador
                List<T_GENM_ADICIONALES_RAI> l_Notificador = new List<T_GENM_ADICIONALES_RAI>();
                if (o_T_GENM_ADICIONALES_RAI != null)
                {

                    foreach (var item in o_T_GENM_ADICIONALES_RAI.SUPERVISORES.Split(';'))
                    {
                        T_GENM_ADICIONALES_RAI o_Notificadores = new T_GENM_ADICIONALES_RAI();

                        string Id_Adicional = item.Split('^')[0];

                        if (Id_Adicional == "0")
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = 0;
                        }
                        else
                        {
                            o_Notificadores.ID_ADICIONALES_RAI = DataUtil.ObjectToIntTryParse(CShrapEncryption.DecryptString(item.Split('^')[0], VariablesWeb.AuthKey));
                        }


                        o_Notificadores.ID_LICENCIA = DataUtil.ObjectToIntTryParse(item.Split('^')[1]);
                        o_Notificadores.NOMBRE_SUPERVISOR = DataUtil.ObjectToStringTryParse(item.Split('^')[2]).ToUpper();
                        o_Notificadores.OBS_ADICIONAL = DataUtil.ObjectToStringTryParse(o_T_GENM_ADICIONALES_RAI.OBS_ADICIONAL).ToUpper();
                        l_Notificador.Add(o_Notificadores);
                    }

                }
                var xEleNotificador = new XElement("ROW",
                            from emp in l_Notificador
                            select new XElement("T_GENM_ADICIONALES_RAI",
                                           new XElement("ID_ADICIONALES_RAI", emp.ID_ADICIONALES_RAI),
                                           new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                           new XElement("NOMBRE_SUPERVISOR", emp.NOMBRE_SUPERVISOR),
                                           new XElement("OBS_ADICIONAL", emp.OBS_ADICIONAL)
                                       ));

                //Datos Basicos 
                List<T_GENM_AERONAVE_RAI> l_Datos_Basico = new List<T_GENM_AERONAVE_RAI>();
                /*
                if (o_SUCESO_NO.FLG_DATA_AIR_PILOT == 0)
                {
                    list_Basico_Lic = new List<T_GENM_DATOS_BASICO_NAV_NO>();
                }*/

                if (list_Basico_Lic != null)
                {
                    foreach (T_GENM_AERONAVE_RAI obj_Basico in list_Basico_Lic)
                    {
                        T_GENM_AERONAVE_RAI o_Datos_Basico = new T_GENM_AERONAVE_RAI();
                        o_Datos_Basico.o_T_GENM_LICENCIA_RAI = new T_GENM_LICENCIA_RAI();

                        if (DataUtil.NullString(obj_Basico.XID_AERONAVE_RAI).Trim().Equals(string.Empty))
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = 0;
                        }
                        else
                        {
                            o_Datos_Basico.ID_AERONAVE_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_AERONAVE_RAI, VariablesWeb.AuthKey));
                        }

                        o_Datos_Basico.ID_AERONAVE_PA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERONAVE_PA);
                        o_Datos_Basico.ID_PERSONA_JURIDICA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONA_JURIDICA);
                        o_Datos_Basico.MATRICULA = DataUtil.ObjectToStringTryParse(obj_Basico.MATRICULA).ToUpper();
                        o_Datos_Basico.NRO_VUELO = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_VUELO).ToUpper();
                        o_Datos_Basico.FLG_MATRICULA_DGAC = obj_Basico.FLG_MATRICULA_DGAC;
                        o_Datos_Basico.ID_FABRICANTE_PA = (obj_Basico.XID_FABRICANTE_PA == null || DataUtil.NullString(obj_Basico.XID_FABRICANTE_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_FABRICANTE_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_FABRICANTE = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_FABRICANTE).ToUpper();
                        o_Datos_Basico.ID_MODELO_PA = (obj_Basico.XID_MODELO_PA == null || DataUtil.NullString(obj_Basico.XID_MODELO_PA).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_MODELO_PA, VariablesWeb.AuthKey));
                        o_Datos_Basico.DESC_MODELO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_MODELO).ToUpper();
                        o_Datos_Basico.NRO_SERIE = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_SERIE).ToUpper();
                        o_Datos_Basico.FLG_ORIGEN = obj_Basico.FLG_ORIGEN;
                        o_Datos_Basico.ID_AERODROMO_ORIGEN = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_ORIGEN);
                        o_Datos_Basico.DESC_ORIGEN = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_ORIGEN).ToUpper();
                        o_Datos_Basico.FLG_DESTINO = obj_Basico.FLG_DESTINO;
                        o_Datos_Basico.ID_AERODROMO_DESTINO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_AERODROMO_DESTINO);
                        o_Datos_Basico.DESC_DESTINO = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_DESTINO).ToUpper();
                        o_Datos_Basico.DESC_EMPRESA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_EMPRESA).ToUpper();
                        o_Datos_Basico.RUTA = DataUtil.ObjectToStringTryParse(obj_Basico.RUTA).ToUpper();
                        o_Datos_Basico.NRO_PASAJERO = DataUtil.ObjectToIntTryParse(obj_Basico.NRO_PASAJERO);

                        o_Datos_Basico.ID_LICENCIA_RAI = (obj_Basico.XID_LICENCIA_RAI == null || DataUtil.NullString(obj_Basico.XID_LICENCIA_RAI).Trim().Equals(string.Empty)) ? 0 : Convert.ToInt32(CShrapEncryption.DecryptString(obj_Basico.XID_LICENCIA_RAI, VariablesWeb.AuthKey));
                        o_Datos_Basico.ID_PERSONAL_AERONAUTICO = DataUtil.ObjectToIntTryParse(obj_Basico.ID_PERSONAL_AERONAUTICO);
                        o_Datos_Basico.ID_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_LICENCIA);
                        o_Datos_Basico.ID_TIPO_LICENCIA = DataUtil.ObjectToIntTryParse(obj_Basico.ID_TIPO_LICENCIA);
                        o_Datos_Basico.DESC_TIPO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.DESC_TIPO_LICENCIA);
                        o_Datos_Basico.NRO_LICENCIA = DataUtil.ObjectToStringTryParse(obj_Basico.NRO_LICENCIA);
                        o_Datos_Basico.NOMBRE_COMPLETO = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRE_COMPLETO);
                        o_Datos_Basico.NOMBRES = DataUtil.ObjectToStringTryParse(obj_Basico.NOMBRES);
                        o_Datos_Basico.APELLIDO_PATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_PATERNO);
                        o_Datos_Basico.APELLIDO_MATERNO = DataUtil.ObjectToStringTryParse(obj_Basico.APELLIDO_MATERNO);
                        l_Datos_Basico.Add(o_Datos_Basico);
                    }
                }

                var xEleDatosBasico = new XElement("ROW",
                            from emp in l_Datos_Basico
                            select new XElement("T_GENM_AERONAVE_RAI",
                                           new XElement("ID_AERONAVE_RAI", emp.ID_AERONAVE_RAI),
                                           new XElement("ID_AERONAVE_PA", emp.ID_AERONAVE_PA),
                                           new XElement("ID_PERSONA_JURIDICA", emp.ID_PERSONA_JURIDICA),
                                           new XElement("FLG_MATRICULA_DGAC", emp.FLG_MATRICULA_DGAC),
                                           new XElement("MATRICULA", emp.MATRICULA),
                                           new XElement("NRO_VUELO", emp.NRO_VUELO),
                                           new XElement("ID_FABRICANTE_PA", emp.ID_FABRICANTE_PA),
                                           new XElement("DESC_FABRICANTE", emp.DESC_FABRICANTE),
                                           new XElement("ID_MODELO_PA", emp.ID_MODELO_PA),
                                           new XElement("DESC_MODELO", emp.DESC_MODELO),
                                           new XElement("NRO_SERIE", emp.NRO_SERIE),
                                           new XElement("FLG_ORIGEN", emp.FLG_ORIGEN),
                                           new XElement("ID_AERODROMO_ORIGEN", emp.ID_AERODROMO_ORIGEN),
                                           new XElement("DESC_ORIGEN", emp.DESC_ORIGEN),
                                           new XElement("FLG_DESTINO", emp.FLG_DESTINO),
                                           new XElement("ID_AERODROMO_DESTINO", emp.ID_AERODROMO_DESTINO),
                                           new XElement("DESC_DESTINO", emp.DESC_DESTINO),
                                           new XElement("DESC_EMPRESA", emp.DESC_EMPRESA),
                                           new XElement("RUTA", emp.RUTA),
                                           new XElement("NRO_PASAJERO", emp.NRO_PASAJERO),
                                            new XElement("ID_LICENCIA_RAI", emp.ID_LICENCIA_RAI),
                                            new XElement("ID_PERSONAL_AERONAUTICO", emp.ID_PERSONAL_AERONAUTICO),
                                            new XElement("ID_LICENCIA", emp.ID_LICENCIA),
                                            new XElement("ID_TIPO_LICENCIA", emp.ID_TIPO_LICENCIA),
                                            new XElement("DESC_TIPO_LICENCIA", emp.DESC_TIPO_LICENCIA),
                                            new XElement("NRO_LICENCIA", emp.NRO_LICENCIA),
                                            new XElement("NOMBRE_COMPLETO", emp.NOMBRE_COMPLETO),
                                            new XElement("NOMBRES", emp.NOMBRES),
                                            new XElement("APELLIDO_PATERNO", emp.APELLIDO_PATERNO),
                                            new XElement("APELLIDO_MATERNO", emp.APELLIDO_MATERNO)

                                       ));



                List<T_GEND_DET_RAP_RAI> l_Datos_Rap = new List<T_GEND_DET_RAP_RAI>();

                if (list_Rap != null)
                {
                    foreach (T_GEND_DET_RAP_RAI obj_Rap in list_Rap)
                    {
                        T_GEND_DET_RAP_RAI o_Datos_Rap = new T_GEND_DET_RAP_RAI();

                        if (DataUtil.NullString(obj_Rap.XID_DET_RAP_RAI).Trim().Equals(string.Empty))
                        {
                            o_Datos_Rap.ID_DET_RAP_RAI = 0;
                        }
                        else
                        {
                            o_Datos_Rap.ID_DET_RAP_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(obj_Rap.XID_DET_RAP_RAI, VariablesWeb.AuthKey));
                        }

                        o_Datos_Rap.ID_RAP_RAI = DataUtil.ObjectToIntTryParse(obj_Rap.ID_RAP_RAI);
                        o_Datos_Rap.ID_EDICION_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_EDICION_RAP);
                        o_Datos_Rap.ID_REVISION_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_REVISION_RAP);
                        o_Datos_Rap.ID_CAPITULO_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_CAPITULO_RAP);
                        o_Datos_Rap.ID_NUMERO_I_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_NUMERO_I_RAP);
                        o_Datos_Rap.PUNTO_RAP = DataUtil.ObjectToStringTryParse(obj_Rap.PUNTO_RAP);
                        o_Datos_Rap.ID_NUMERO_F_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_NUMERO_F_RAP);
                        o_Datos_Rap.ID_LETRA_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_LETRA_RAP);
                        o_Datos_Rap.ID_SECUENCIA_RAP = DataUtil.ObjectToIntTryParse(obj_Rap.ID_SECUENCIA_RAP);
                        l_Datos_Rap.Add(o_Datos_Rap);
                    }
                }

                var xEleDatosRap = new XElement("ROW",
                            from emp in l_Datos_Rap
                            select new XElement("T_GEND_DET_RAP_RAI",
                                           new XElement("ID_DET_RAP_RAI", emp.ID_DET_RAP_RAI),
                                           new XElement("ID_RAP_RAI", emp.ID_RAP_RAI),
                                           new XElement("ID_EDICION_RAP", emp.ID_EDICION_RAP),
                                           new XElement("ID_REVISION_RAP", emp.ID_REVISION_RAP),
                                           new XElement("ID_CAPITULO_RAP", emp.ID_CAPITULO_RAP),
                                           new XElement("ID_NUMERO_I_RAP", emp.ID_NUMERO_I_RAP),
                                           new XElement("PUNTO_RAP", emp.PUNTO_RAP),
                                           new XElement("ID_NUMERO_F_RAP", emp.ID_NUMERO_F_RAP),
                                           new XElement("ID_LETRA_RAP", emp.ID_LETRA_RAP),
                                           new XElement("ID_SECUENCIA_RAP", emp.ID_SECUENCIA_RAP)
                                       ));

                o_Rai.ID_SITUACION_RAI = (int)EnumSituacionRai.Procesado;
                o_Rai.ID_ESTADO_RAI = (int)EnumEstadoRai.Finalizado;
                o_Rai.ID_PERFIL = (int)EnumPerfil.Bandeja_Plan_Accion_Rai;

                if (DataUtil.NullString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI).Trim().Equals(string.Empty))
                {
                    result = new T_GENM_DATOS_RAI_LN().prd_finalizar_rai(o_Rai, xEleNotificador, xEleDatosBasico, xEleDatosRap);
                }
                //else
                //{
                //    o_Rai.ID_DATOS_RAI = Convert.ToInt32(CShrapEncryption.DecryptString(o_T_GENM_DATOS_RAI.XID_DATOS_RAI.Trim(), VariablesWeb.AuthKey));
                //    result = new T_GENM_DATOS_RAI_LN().prd_actualiza_rai(o_Rai, xEleNotificador, xEleDatosBasico);
                //    result["Id_Datos_Rai"] = o_Rai.ID_DATOS_RAI;
                //}

                if (Convert.ToBoolean(result["flag"]))
                {
                    string message = "";
                    string nombre_archivo = "";
                    string ruta = "";

                    if (Documento != null)
                    {
                        foreach (HttpPostedFileBase Archivo in Documento)
                        {

                            message = "";
                            nombre_archivo = "";
                            ruta = "";


                            if (SaveArchivoFisico(Archivo, out message, out nombre_archivo, out ruta))
                            {
                                T_GEND_ARCHIVO_RAI o_T_Gend_Archivo = new T_GEND_ARCHIVO_RAI();

                                o_T_Gend_Archivo.FEC_REG = Variables.FechaHoy;
                                o_T_Gend_Archivo.ID_USUARIO_REG = VariablesWeb.oT_Genm_Usuario.ID_USUARIO;
                                o_T_Gend_Archivo.FLG_ESTADO = true;
                                o_T_Gend_Archivo.ARCHIVO = message;
                                o_T_Gend_Archivo.DESCRIPCION = nombre_archivo;
                                o_T_Gend_Archivo.ID_DATOS_RAI = DataUtil.ObjectToIntTryParse(result["Id_Datos_Rai"]);


                                resultArchivo = new T_GEND_ARCHIVO_RAI_LN().prd_inserta_archivo(o_T_Gend_Archivo);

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

                    if (flg_envio_correo)
                    {
                        string codigo = new T_GENM_REPORTE_RAI_LN().prd_get_reporte_rai(o_Rai.ID_REPORTE_RAI).NOMBRE_ARCHIVO;
                        string CorreoMain = VariablesWeb.oT_Genm_Usuario.LOGIN.ToLower() + "@mtc.gob.pe";
                        string CorreoCC = new T_GENM_DATOS_RAI_LN().prd_correo_finaliza_rai(o_Rai.ID_REPORTE_RAI);
                        string UrlSoftware = "https://siidgac.mtc.gob.pe";
                        CCorreo mail = new CCorreo();
                        StringBuilder MailBody = new StringBuilder();

                        MailBody.Append("Buen Día Estimad@<br/><br/>");
                        MailBody.Append("El procesamiento del reporte RAI: <b>" + codigo + "</b> ha sido procesado satisfactoriamente.<br/><br/>");
                        MailBody.Append("Como siguiente paso, es necesario ingresar al sistema para generar la Notificación del Plan de Acción destinada al Proveedor de Servicios Aeronáuticos.<br/><br/>");
                        MailBody.Append("Para continuar con este procedimiento, por favor acceda al sistema a través del siguiente <a href='" + UrlSoftware + "'>enlace</a>. Esta notificación se realizará a traves del menú del sistema <b>'Plan Acción RAI'</b>.<br/><br/>");

                        MailBody.Append("Saludos cordiales.<br/><br/>");

                        mail.EnviarArchivoAdjuntoCiaa(CorreoMain, CorreoCC, "Reporte RAI Procesado " + codigo + ": Siguiente Paso - Notificación de Plan de Acción", MailBody, "", "", "", null, null);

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
                url = Url.Action("Index"),
            }, JsonRequestBehavior.AllowGet);
        }



    }
}
