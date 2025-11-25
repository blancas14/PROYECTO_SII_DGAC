using System.Runtime.Serialization;
using System.Collections.Generic;

namespace PDGAC_IntegradoWCF.Models
{
    /* Clases creadas para recibir los datos del JSON enviado por el sistema TUPA Digital a traves del web service
     * En la BD del SIIDGAC se guarda en:
     * T_GENM_SOL_PERMIS_INTERNACI_PV
     * T_GEND_PV_DATOS_OPERADOR
     * T_GEND_PV_DATOS_SOLICITANTE
     * T_GEND_PV_DATOS_FACTURACION
     * T_GEND_PV_INFORMACION_VUELO
     * T_GEND_PV_AERONAVE
     * T_GEND_PV_TRIPULANTE*/

    [DataContract]
    public class T_GENM_PV_SOLICITUD_PERMISO_VUELO_WCF
    {
        [DataMember]
        public string numeroExpediente { get; set; }
        [DataMember]
        public string fechaEnviado { get; set; }
        [DataMember]
        public MetaData metaData { get; set; }
        [DataMember]
        public string nombrePDF { get; set; }
        [DataMember]
        public string datosPDF { get; set; }
        [DataMember]
        public string OUT_FLG_RESULT { get; set; }
        [DataMember]
        public string OUT_MESSAGE { get; set; }
    }

    public class MetaData
    {
        [DataMember]
        public Seccion1 seccion1 { get; set; }
        [DataMember]
        public Seccion2 seccion2 { get; set; }
        [DataMember]
        public Seccion3 seccion3 { get; set; }
        [DataMember]
        public Seccion4 seccion4 { get; set; }
        [DataMember]
        public Seccion5 seccion5 { get; set; }
        [DataMember]
        public Seccion6 seccion6 { get; set; }
    }

    [DataContract]
    public class Seccion1
    {
        [DataMember]
        public string codigoProcedimientoTupa { get; set; }
        [DataMember]
        public string descProcedimientoTupa { get; set; }
        [DataMember]
        public string codigoFormulario { get; set; }
        [DataMember]
        public TipoSolicitud tipoSolicitud { get; set; }
        [DataMember]
        public DatosOperador datosOperador { get; set; }
        [DataMember]
        public DatosSolicitante datosSolicitante { get; set; }
        [DataMember]
        public FacturarA facturarA { get; set; }
        [DataMember]
        public DatosSolicitud datosSolicitud { get; set; }
    }

    [DataContract]
    public class Seccion2
    {
        [DataMember]
        public List<InformacionVuelo> listaInfoVuelo { get; set; }
    }

    [DataContract]
    public class Seccion3
    {
        [DataMember]
        public bool flotaAutorizada { get; set; }
        [DataMember]
        public List<Aeronave> listaAeronave { get; set; }
    }

    [DataContract]
    public class Seccion4
    {
        [DataMember]
        public bool tripulacionAutorizada { get; set; }
        [DataMember]
        public List<Tripulacion> listaTripulacion { get; set; }
    } 

    [DataContract]
    public class Seccion5
    {
        [DataMember]
        public string comentarios { get; set; }
    }

    [DataContract]
    public class Seccion6
    {
        [DataMember]
        public bool declaracion1 { get; set; }
        [DataMember]
        public bool declaracion2 { get; set; }
    }

    [DataContract]
    public class TipoSolicitud
    {
        public TipoSolicitud() { }
        [DataMember]
        public bool esActualizacion { get; set; }
        [DataMember]
        public string permisoVuelo { get; set; }
    }

    [DataContract]
    public class DatosOperador
    {
        [DataMember]
        public string nombreORazonSocial { get; set; }
        [DataMember]
        public string idPais { get; set; }
        [DataMember]
        public string pais { get; set; }
        [DataMember]
        public string domicilioLegal { get; set; }
        [DataMember]
        public string telefono { get; set; }
        [DataMember]
        public string email { get; set; }
        [DataMember]
        public string usuarioSiidgac { get; set; }
    }

    [DataContract]
    public class DatosSolicitante
    {
        [DataMember]
        public string nombreORazonSocial { get; set; }
        [DataMember]
        public string fbo { get; set; }
        [DataMember]
        public string cargo { get; set; }
        [DataMember]
        public string telefono { get; set; }
        [DataMember]
        public string email { get; set; }
        [DataMember]
        public bool notificar { get; set; }
    }

    [DataContract]
    public class FacturarA
    {
        [DataMember]
        public string nombreORazonSocial { get; set; }
        [DataMember]
        public string domicilioLegal { get; set; }
        [DataMember]
        public string telefono { get; set; }
        [DataMember]
        public string email { get; set; }
    }

    [DataContract]
    public class DatosSolicitud
    {
        [DataMember]
        public string idTipoAmbito { get; set; }
        [DataMember]
        public string idTipoAutorizacion { get; set; }
        [DataMember]
        public string idPvPermisoAmbito { get; set; }
        [DataMember]
        public string idPvMotivoVueloPorPermisoAmbito { get; set; }
        [DataMember]
        public string motivoVuelo { get; set; }   
        [DataMember]
        public string fechaPermisoInicio { get; set; }
        [DataMember]
        public string fechaPermisoFin { get; set; }
        [DataMember]
        public int cantidadDiasOperacion { get; set; }
        [DataMember]
        public string numeroPasajero { get; set; }
        [DataMember]
        public string adelantoDemora { get; set; }
    }

    [DataContract]
    public class InformacionVuelo
    {
        [DataMember]
        public string origen { get; set; }
        [DataMember]
        public string destino { get; set; }
        [DataMember]
        public string rutaPlanificada { get; set; }
        [DataMember]
        public string fechaEntrada { get; set; }
        [DataMember]
        public string fechaSalida { get; set; }
    }

    [DataContract]
    public class Aeronave
    {
        [DataMember]
        public string idPvPrevalidarAeronave { get; set; }
        [DataMember]
        public string idModeloTipoAeronavePa { get; set; }
        [DataMember]
        public string tipoAeronave { get; set; }
        [DataMember]
        public string matricula { get; set; }
        [DataMember]
        public string pesoBasicoVacio { get; set; }
        [DataMember]
        public string callSign { get; set; }
        [DataMember]
        public string numeroVuelo { get; set; }
        [DataMember]
        public string fechaVencimiento { get; set; }
    }

    [DataContract]
    public class Tripulacion
    {
        [DataMember]
        public string idPvPrevalidarTripu { get; set; }
        [DataMember]
        public string idPaisEmision { get; set; }
        [DataMember]
        public string paisEmision { get; set; }
        [DataMember]
        public string idTipoLicencia { get; set; }
        [DataMember]
        public string tipoLicenciaEsp { get; set; }
        [DataMember]
        public string tipoLicenciaEng { get; set; }
        [DataMember]
        public string numeroLicencia { get; set; }
        [DataMember]
        public string nombre { get; set; }
        [DataMember]
        public string apellidoPaterno { get; set; }
        [DataMember]
        public string apellidoMaterno { get; set; }
        [DataMember]
        public string fechaVencimiento { get; set; }
    } 
}