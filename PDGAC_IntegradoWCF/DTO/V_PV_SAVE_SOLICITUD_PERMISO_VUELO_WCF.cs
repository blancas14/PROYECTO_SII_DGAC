using System;
using System.Runtime.Serialization;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Entidades.Helpers;
using PDGAC_IntegradoWCF.Filters;
using System.Globalization;

namespace PDGAC_IntegradoWCF.DTO
{
    /* Clases creadas para recibir los datos del JSON enviado por el sistema TUPA Digital a traves del web service
     * En la BD del SIIDGAC se guarda en:
     * T_GENM_PV_SOLICITUD_PERMISO
     * T_GEND_PV_DATOS_OPERADOR
     * T_GEND_PV_DATOS_SOLICITANTE
     * T_GEND_PV_DATOS_FACTURACION
     * T_GEND_PV_INFORMACION_VUELO
     * T_GEND_PV_AERONAVE
     * T_GEND_PV_TRIPULANTE*/

    [DataContract]
    public class V_PV_SAVE_SOLICITUD_PERMISO_VUELO_WCF 
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Número de Expediente es obligatorio.")]
        public string numeroExpediente { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Enviado es obligatorio.")]
        public string fechaEnviado { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Metadata es obligatorio.")]
        public MetaData metaData { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Nombre PDF es obligatorio.")]
        public string nombrePDF { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Datos PDF es obligatorio.")]
        public string datosPDF { get; set; }
    }

    public class MetaData
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Sección 1 es obligatorio.")]
        public Seccion1 seccion1 { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Sección 2 es obligatorio.")]
        public Seccion2 seccion2 { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Sección 3 es obligatorio.")]
        public Seccion3 seccion3 { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Sección 4 es obligatorio.")]
        public Seccion4 seccion4 { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Sección 5 es obligatorio.")]
        public Seccion5 seccion5 { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Sección 6 es obligatorio.")]
        public Seccion6 seccion6 { get; set; }
    }

    [DataContract]
    public class Seccion1
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Código de Procedimiento TUPA es obligatorio.")]
        public string codigoProcedimientoTupa { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Descripción Procedimiento TUPA es obligatorio.")]
        public string descProcedimientoTupa { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Código Formulario es obligatorio.")]
        public string codigoFormulario { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Solicitud es obligatorio.")]
        public TipoSolicitud tipoSolicitud { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Datos del Operador es obligatorio.")]
        public DatosOperador datosOperador { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Datos del Solicitante es obligatorio.")]
        public DatosSolicitante datosSolicitante { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Facturar A es obligatorio.")]
        public FacturarA facturarA { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Datos de la Solicitud es obligatorio.")]
        public DatosSolicitud datosSolicitud { get; set; }
    }

    [DataContract]
    public class Seccion2
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Lista de Información de Vuelo es obligatorio.")]
        public List<InformacionVuelo> listaInfoVuelo { get; set; }
    }

    [DataContract]
    public class Seccion3
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Flota Autorizada es obligatorio.")]
        public bool flotaAutorizada { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Lista de Aeronave es obligatorio.")]
        public List<Aeronave> listaAeronave { get; set; }
    }

    [DataContract]
    public class Seccion4
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Tripulación Autorizada es obligatorio.")]
        public bool tripulacionAutorizada { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Lista de Tripulanción es obligatorio.")]
        public List<Tripulacion> listaTripulacion { get; set; }
    }    

    [DataContract]
    public class Seccion5
    {
        [DataMember]
        [MaxLength(2000, ErrorMessage = "El campo Comentarios no debe contener más de 2000 caracteres.")]
        public string comentarios { get; set; }
    }

    [DataContract]
    public class Seccion6
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Declaración 1 es obligatorio.")]
        public bool declaracion1 { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Declaración 2 es obligatorio.")]
        public bool declaracion2 { get; set; }
    }

    [DataContract]
    public class TipoSolicitud
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Es Actualización es obligatorio.")]
        public bool esActualizacion { get; set; }
        [DataMember]
        [ValidRegistration(ErrorMessage = "El Permiso de vuelo tiene un formato incorrecto.")]
        public string permisoVuelo { get; set; }
    }

    [DataContract]
    public class DatosOperador
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        public string nombreORazonSocial { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo ID País es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Pais es inválido.")]
        public string idPais { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo País es obligatorio.")]
        public string pais { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Domicilio Legal es obligatorio.")]
        public string domicilioLegal { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Teléfono es obligatorio.")]
        public string telefono { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Email es obligatorio.")]
        public string email { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Usuario SIIDGAC es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo Usuario SIIDGAC no debe contener más de 50 caracteres.")]
        [ValidRegistration(ErrorMessage = "El campo Usuario SIIDGAC tiene un formato incorrecto.")]
        public string usuarioSiidgac { get; set; }
    }

    [DataContract]
    public class DatosSolicitante
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        public string nombreORazonSocial { get; set; }
        [DataMember]
        public string fbo { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Cargo es obligatorio.")]
        public string cargo { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Teléfono es obligatorio.")]
        public string telefono { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Email es obligatorio.")]
        public string email { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Notificar es obligatorio.")]
        public bool notificar { get; set; }
    }

    [DataContract]
    public class FacturarA
    {
        [DataMember]
        [Required(ErrorMessage = "El campo Nombre o Razon Social es obligatorio.")]
        public string nombreORazonSocial { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Domicilio Legal es obligatorio.")]
        public string domicilioLegal { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Teléfono es obligatorio.")]
        public string telefono { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Email es obligatorio.")]
        public string email { get; set; }
    }

    [DataContract]
    public class DatosSolicitud : IValidatableObject
    {
        [DataMember]
        [Required(ErrorMessage = "El campo ID Tipo Ambito es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Tipo Ambito es inválido.")]
        public string idTipoAmbito { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo ID Tipo Autorización es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Tipo Autorización es inválido.")]
        public string idTipoAutorizacion { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo ID Tipo Permiso Ambito es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Tipo Permiso Ambito es inválido.")]
        public string idPvPermisoAmbito { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo ID Motivo Vuelo Por Permiso Ambio es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Motivo Vuelo Por Permiso Ambio es inválido.")]
        public string idPvMotivoVueloPorPermisoAmbito { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Tipo Vuelo es obligatorio.")]
        public string motivoVuelo { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Permiso Inicio es obligatorio.")]
        public string fechaPermisoInicio { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Permiso Fin es obligatorio.")]
        public string fechaPermisoFin { get; set; }
        [DataMember]
        public int cantidadDiasOperacion { get; set; }
        [DataMember]
        public string numeroPasajero { get; set; }
        [DataMember]
        public string adelantoDemora { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validationResults = new List<ValidationResult>();

            DateTime fechaInicio;
            DateTime fechaFin;

            bool parsedInicio = DateTime.TryParseExact(fechaPermisoInicio, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaInicio);
            bool parsedFin = DateTime.TryParseExact(fechaPermisoFin, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaFin);

            var oneYearDifference = fechaInicio.AddYears(1);
            if (fechaFin > oneYearDifference)
                validationResults.Add(new ValidationResult("La diferencia entre la Fecha de Inicio del permiso y la Fecha de Término no debe exceder un año."));

            if (fechaFin < fechaInicio)
                validationResults.Add(new ValidationResult("La Fecha de Término no puede ser más próxima que la Fecha de Inicio."));

            return validationResults;
        }
    } 

    [DataContract]
    public class InformacionVuelo : IValidatableObject
    {
        [DataMember]
        public string origen { get; set; }
        [DataMember]
        public string destino { get; set; }
        [DataMember]
        public string rutaPlanificada { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Entrada es obligatorio.")]
        public string fechaEntrada { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Salida es obligatorio.")]
        public string fechaSalida { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var validationResults = new List<ValidationResult>();

            DateTime fechaInicio;
            DateTime fechaFin;

            bool parsedInicio = DateTime.TryParseExact(fechaEntrada, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaInicio);
            bool parsedFin = DateTime.TryParseExact(fechaSalida, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out fechaFin);

            var oneYearDifference = fechaInicio.AddYears(1);
            if (fechaFin > oneYearDifference)
                validationResults.Add(new ValidationResult("La diferencia entre la Fecha de Inicio del permiso y la Fecha de Término no debe exceder un año."));

            if (fechaFin < fechaInicio)
                validationResults.Add(new ValidationResult("La Fecha de Término no puede ser más próxima que la Fecha de Inicio."));

            return validationResults;
        }
    }

    [DataContract]
    public class Aeronave
    {
        [DataMember]
        [Required(ErrorMessage = "El campo ID PV Prevalidar Aeronave es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID PV Prevalidar Aeronave es inválido.")]
        public string idPvPrevalidarAeronave { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo ID Modelo Tipo Aeronave PA es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID Modelo Tipo Aeronave PA es inválido.")]
        public string idModeloTipoAeronavePa { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Aeronave es obligatorio.")]
        public string tipoAeronave { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Matrícula es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo Usuario SIIDGAC no debe contener más de 50 caracteres.")]
        [ValidRegistration(ErrorMessage = "La matrícula tiene un formato incorrecto.")]
        public string matricula { get; set; }
        [DataMember]
        public string pesoBasicoVacio { get; set; }
        [DataMember]
        public string callSign { get; set; }
        [DataMember]
        public string numeroVuelo { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Vencimiento es obligatorio en los datos de la aeronave.")]
        public string fechaVencimiento { get; set; }
    }

    [DataContract]
    public class Tripulacion
    {
        [DataMember]
        [Required(ErrorMessage = "El campo ID PV Prevalidar Tripu es obligatorio.")]
        [EncryptedString(ErrorMessage = "El campo ID PV Prevalidar Tripu es inválido.")]
        public string idPvPrevalidarTripu { get; set; }
        [DataMember]
        [EncryptedString(ErrorMessage = "El campo País de Emisión es inválido.")]
        [Required(ErrorMessage = "El campo País de Emisión es obligatorio.")]
        public string idPaisEmision { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo País de Emisión es obligatorio.")]
        public string paisEmision { get; set; }
        
        [DataMember]
        [EncryptedString(ErrorMessage = "El campo Tipo Licencia es inválido.")]
        [Required(ErrorMessage = "El campo ID Tipo Licencia es obligatorio.")]
        public string idTipoLicencia { get; set; }  
        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Licencia Español es obligatorio.")]
        public string tipoLicenciaEsp { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Tipo de Licencia Ingles es obligatorio.")]
        public string tipoLicenciaEng { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Número de Licencia es obligatorio.")]
        [ValidRegistration(ErrorMessage = "El Número de Licencia tiene un formato incorrecto.")]
        public string numeroLicencia { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Nombre es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo Nombre no debe contener más de 50 caracteres.")]
        public string nombre { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Apellido Paterno es obligatorio.")]
        [MaxLength(50, ErrorMessage = "El campo Apellido Paterno no debe contener más de 50 caracteres.")]
        public string apellidoPaterno { get; set; }
        [DataMember]
        [MaxLength(50, ErrorMessage = "El campo Apellido Materno no debe contener más de 50 caracteres.")]
        public string apellidoMaterno { get; set; }
        [DataMember]
        [Required(ErrorMessage = "El campo Fecha de Vencimiento es obligatorio.")]
        public string fechaVencimiento { get; set; }
    }
}