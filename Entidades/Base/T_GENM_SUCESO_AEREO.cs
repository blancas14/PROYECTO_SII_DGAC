using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_SUCESO_AEREO : BEPaginacion
    {
        [DataMember]
        public int ID_SUCESO_AEREO { get; set; }

        [DataMember]
        public int ID_CLASIFICACION_SUCESO { get; set; }

        [DataMember]
        public int ID_ESTADO_SUCESO { get; set; }

        [DataMember]
        public int ID_FASE_VUELO_SUCESO { get; set; }

        [DataMember]
        public int ID_TIPO_OPERACION_SUCESO { get; set; }

        [DataMember]
        public string ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string ID_PROVINCIA { get; set; }

        [DataMember]
        public string ID_DISTRITO { get; set; }

        [DataMember]
        public int ID_AUTORIDAD_REMITENTE { get; set; }

        [DataMember]
        public int ID_INVESTIGADOR_ENCARGADO { get; set; }

        [DataMember]
        public bool FLG_CONFIDENCIAS { get; set; }

        [DataMember]
        [Display(Name = "CODIGO CIAA")]
        [Required(ErrorMessage = "El campo codigo CIAA es obligatorio.")]
        [DataColumn("CÓDIGO CIAA", Order = 1)]
        public string CODIGO_CIAA { get; set; }

        [DataMember]
        [Display(Name = "Descripción del accidente o incidente y los daños que presenta la aeronave:")]
        [Required(ErrorMessage = "El campo informacion básica es obligatorio.")]
        public string INFORMACION_BASICA { get; set; }

        [DataMember]
        [Display(Name = "TRIPULACIÓN")]
        [Required]
        public int TRIPULACION { get; set; }

        [DataMember]
        [Display(Name = "PASAJEROS")]
        [Required]
        public int PASAJEROS { get; set; }

        [DataMember]
        [Display(Name = "OTROS")]
        [Required]
        public int OTROS { get; set; }

        [DataMember]
        [Display(Name = "UBICACIÓN")]
        [Required(ErrorMessage = "El campo ubicación es obligatorio.")]
        [DataColumn("UBICACIÓN", Order = 16)]
        public string UBICACION { get; set; }

        [DataMember]
        [DataColumn("LATITUD", Order = 17)]
        public string S { get; set; }

        [DataMember]
        [DataColumn("LONGITUD", Order = 18)]
        public string O { get; set; }

        [DataMember]
        [Display(Name = "FECHA UTC")]
        [Required(ErrorMessage = "El campo fecha UTC es obligatorio.")]
        [Date(ErrorMessage = "Ingrese una fecha UTC válida.")]
        public string FECHA_UTC { get; set; }

        [DataMember]
        [Display(Name = "HORA UTC")]
        [Required(ErrorMessage = "El campo hora UTC es obligatorio.")]
        public string HORA_UTC { get; set; }

        [DataMember]
        [Display(Name = "FECHA LOCAL")]
        [Required(ErrorMessage = "El campo fecha local es obligatorio.")]
        [Date(ErrorMessage = "Ingrese una fecha local válida.")]
        [DataColumn("FECHA", Order = 9)]
        public string FECHA_LOCAL { get; set; }

        [DataMember]
        [Display(Name = "HORA LOCAL")]
        [Required(ErrorMessage = "El campo hora local es obligatorio.")]
        public string HORA_LOCAL { get; set; }

        [DataMember]
        [Display(Name = "ULTIMO PUNTO DE SALIDA:")]
        [Required(ErrorMessage = "El campo punto de salida es obligatorio.")]
        [DataColumn("ÚLTIMO PUNTO DE SALIDA", Order = 12)]
        public string ULTIMO_PUNTO_SALIDA { get; set; }

        [DataMember]
        [Display(Name = "PUNTO DE ATERRIZAJE PREVISTO DE LA AERONAVE:")]
        [Required(ErrorMessage = "El campo punto de aterrizaje es obligatorio.")]
        [DataColumn("PUNTO DE ATERRIZAJE PREVISTO", Order = 14)]
        public string PUNTO_ATERRIZAJE_PREVISTO { get; set; }

        [DataMember]
        [DataColumn("T MUERTOS", Order = 28)]
        public int NUMERO_TRIPULANTES_MUERTOS { get; set; }

        [DataMember]
        [DataColumn("P MUERTOS", Order = 33)]
        public int NUMERO_PASAJEROS_MUERTOS { get; set; }

        [DataMember]
        [DataColumn("O MUERTOS", Order = 38)]
        public int NUMERO_OTROS_MUERTOS { get; set; }

        [DataMember]
        [DataColumn("T GRAVES", Order = 27)]
        public int NUMERO_TRIPULANTES_GRAVES { get; set; }

        [DataMember]
        [DataColumn("P GRAVES", Order = 32)]
        public int NUMERO_PASAJEROS_GRAVES { get; set; }

        [DataMember]
        [DataColumn("O GRAVES", Order = 37)]
        public int NUMERO_OTROS_GRAVES { get; set; }

        [DataMember]
        [DataColumn("T LEVES", Order = 26)]
        public int NUMERO_TRIPULANTES_LEVES { get; set; }

        [DataMember]
        [DataColumn("P LEVES", Order = 31)]
        public int NUMERO_PASAJEROS_LEVES { get; set; }

        [DataMember]
        [DataColumn("O LEVES", Order = 36)]
        public int NUMERO_OTROS_LEVES { get; set; }

        [DataMember]
        [DataColumn("T ILESOS", Order = 25)]
        public int NUMERO_TRIPULANTES_ILESOS { get; set; }

        [DataMember]
        [DataColumn("P ILESOS", Order = 30)]
        public int NUMERO_PASAJEROS_ILESOS { get; set; }

        [DataMember]
        [DataColumn("O ILESOS", Order = 35)]
        public int NUMERO_OTROS_ILESOS { get; set; }

        [DataMember]
        [Display(Name = "ALCANCE DE LA INVESTIGACIÓN REALIZADA:")]
        [Required(ErrorMessage = "El campo alcance de la investigación es obligatorio.")]
        public string ALCANCE_INVESTIGACION { get; set; }

        [DataMember]
        [Display(Name = "DELEGACIÓN AL ESTADO DEL SUCESO (DETALLAR):")]
        [Required(ErrorMessage = "El campo delegación al estado es obligatorio.")]
        public string DELEGACION_ESTADO_SUCESO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo características físicas es obligatorio.")]
        public string CARACTERISTICAS_FISICAS { get; set; }

        [DataMember]
        public string URL_ADJUNTAR_DOCUMENTO_1 { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo dificultades de acceso es obligatorio.")]
        public string DIFICULTADES_ACCESO { get; set; }

        [DataMember]
        public string URL_ADJUNTAR_DOCUMENTO_2 { get; set; }

        [DataMember]
        public bool FLG_MERCANCIAS_PELIGROSAS { get; set; }

        [DataMember]
        [Display(Name = "Descripción de las mismas (detallar):")]
        [RequiredIf("FLG_MERCANCIAS_PELIGROSAS", true, ErrorMessage = "El campo mercancías peligrosas es obligatorio.")]
        public string DETALLE_MERCANCIAS_PELIGROSAS { get; set; }

        [DataMember]
        [Display(Name = "FECHA")]
        [Required(ErrorMessage = "El campo fecha es obligatorio.")]
        public string FECHA_AUTORIDAD_REMITENTE { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
