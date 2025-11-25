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
    public partial class T_GENM_NOTIFICACION_FO
    {
        [DataMember]
        public int ID_NOTIFICACION_FO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Notificación")]
        public DateTime? FECHA_NOTIFICACION { get; set; }

        [DataMember]        
        public string ANIO_NOTIFICACION { get; set; }

        [DataMember]
        public string NUM_NOTIFICACION { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public int ID_CODIGO_SUCESO { get; set; }

        [DataMember]
        public int ID_GRUPO_SUCESO { get; set; }
    }
}
