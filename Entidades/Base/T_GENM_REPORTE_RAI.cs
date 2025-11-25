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
    public partial class T_GENM_REPORTE_RAI :BEPaginacion
    {
        [DataMember]
        public int ID_REPORTE_RAI { get; set; }

        [DataMember]
        public string NOMBRE_ARCHIVO { get; set; }

        [DataMember]
        [Display(Name = "Hora Exportacion")]
        public string HORA_EXPORTACION { get; set; }

        [DataMember]
        [Display(Name = "Hora Registro")]
        public string HORA_REGISTRO { get; set; }

        [DataMember]
        [Display(Name = "Ubicación Registro")]
        public string UBICACION_REGISTRO { get; set; }

        [DataMember]
        [Display(Name = "Código Error")]
        public int CODIGO_ERROR { get; set; }

        [DataMember]
        [Display(Name = "IPM")]
        public string IPM { get; set; }

        [DataMember]
        [Display(Name = "Remitente")]
        public string REMITENTE { get; set; }

        [DataMember]
        [Display(Name = "PRI")]
        public string PRI { get; set; }

        [DataMember]
        [Display(Name = "FT")]
        public string FT { get; set; }

        [DataMember]
        [Display(Name = "1.- Operador Aeronave :")]
        public string OPERADOR_AERONAVE { get; set; }

        [DataMember]
        [Display(Name = "2.- Tipo Aeronave :")]
        public string TIPO_AERONAVE { get; set; }

        [DataMember]
        [Display(Name = "3.- Matricula Aeronave :")]
        public string MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "4.- Número de Vuelo :")]
        public string NUMERO_VUELO { get; set; }

        [DataMember]
        [Display(Name = "5.- Piloto al Mando Aeronave :")]
        public string PILOTO_MANDO { get; set; }

        [DataMember]
        [Display(Name = "6.- Personas a Bordo :")]
        public string PERSONAS_BORDO { get; set; }

        [DataMember]
        [Display(Name = "7.- Ruta :")]
        public string RUTA { get; set; }

        [DataMember]
        [Display(Name = "8.- Descripción del Evento :")]
        public string DESCRIPCION_EVENTO { get; set; }

        [DataMember]
        [Display(Name = "9.- Información Adicional :")]
        public string INFORMACION_ADICIONAL { get; set; }

        [DataMember]
        [Display(Name = "10 a.- Hora del Evento :")]
        public string HORA_EVENTO { get; set; }

        [DataMember]
        [Display(Name = "10 b.- Fecha del Evento :")]
        public string FECHA_EVENTO { get; set; }

        [DataMember]
        [Display(Name = "10.- Hora/Fecha del Evento :")]
        public string HORA_FECHA_EVENTO { get; set; }

        [DataMember]
        [Display(Name = "11.- Apellido/Nombre del personal ATS que confecciona/transmite Mensaje :")]
        public string NOMBRE_APELLIDO_MENSAJE { get; set; }

        [DataMember]
        [Display(Name = "13.- Apellido/Nombre del Supervisor/Jefe de Turno : ")]
        public string TIPO_SUPERVISOR { get; set; }

        [DataMember]
        [Display(Name = "Nombre del Supervisor:")]
        public string NOMBRE_SUPERVISOR { get; set; }

        [DataMember]
        [Display(Name = "12.- Apellido/Nombre del personal ATS que ocupaba la posicion en donde ocurrio el Evento :")]
        public string NOMBRE_APELLIDO_EVENTO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public string FECHA_HORA_RAI { get; set; }

        [DataMember]
        public int ID_SITUACION_RAI { get; set; }

        [DataMember]
        public string DESC_SITUACION_RAI { get; set; }

        [DataMember]
        public int ID_ESTADO_RAI { get; set; }

        [DataMember]
        public string DESC_ESTADO_RAI { get; set; }







    }
}
