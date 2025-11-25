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
    public partial class T_GENM_INSPECCION_MEDICO
    {
        [DataMember]
        public int ID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public int ID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public int ID_PROGRAMACION_MEDICO { get; set; }

        [DataMember]
        public int ID_PLAN_MEDICO { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_TIPO_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public int ID_PROVINCIA { get; set; }

        [DataMember]
        public int ID_DISTRITO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_TIPO_LUGAR_DS { get; set; }

        [DataMember]
        public int ID_LUGAR_INICIO { get; set; }

        [DataMember]
        public string HORA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "La Inspección tiene discrepancias?")]
        public bool FLG_SATISFACTORIA { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inspección")]
        public DateTime? FECHA_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inicio")]
        public DateTime? FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")]
        public DateTime? FECHA_FIN { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public int NUMERO_OI { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }

        [DataMember]
        public string LATITUD_GD { get; set; }

        [DataMember]
        public string LONGITUD_GD { get; set; }

        [DataMember]
        public string LATITUD_GMS { get; set; }

        [DataMember]
        public string LONGITUD_GMS { get; set; }

        [DataMember]
        public byte[] CODGO_QR { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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
