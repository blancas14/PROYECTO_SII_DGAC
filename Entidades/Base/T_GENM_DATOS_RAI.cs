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
    public partial class T_GENM_DATOS_RAI : BEPaginacion
    {
        [DataMember]
        public int ID_DATOS_RAI { get; set; }

        [DataMember]
        public int ID_REPORTE_RAI { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }
        

        [DataMember]
        [Display(Name = "Fecha del Suceso")]
        public DateTime? FECHA_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "Hora UTC")]
        public string HORA_SUCESO { get; set; }

        [DataMember]
        public string LUGAR_OCURRENCIA { get; set; }

        [DataMember]
        public string OBS_SUCESO { get; set; }

        [DataMember]
        public int ID_PRECATEGORIZACION_RAI { get; set; }

        [DataMember]
        public int ID_FASE_VUELO_RAI { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_LUGAR_OCURRENCIA { get; set; }

        [DataMember]
        public bool FLG_OCURRENCIA { get; set; }

        [DataMember]
        public int ID_SITUACION_RAI { get; set; }

        [DataMember]
        public int ID_ESTADO_RAI { get; set; }

        [DataMember]
        public string DESC_MOTIVO { get; set; }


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
