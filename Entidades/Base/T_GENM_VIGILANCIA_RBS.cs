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
    public partial class T_GENM_VIGILANCIA_RBS : BEPaginacion
    {
        [DataMember]
        public int ID_VIGILANCIA_RBS { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_GIRO { get; set; }

        [DataMember]
        public int ID_HABILITACION { get; set; }

        [DataMember]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Fecha Inicio")]
        public DateTime? FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Fin")]
        public DateTime? FECHA_FIN { get; set; }

        [DataMember]
        [Display(Name = "Nro Certificado")]
        public string NRO_CERTIFICADO { get; set; }

        [DataMember]
        public string DIRECCION { get; set; }

        [DataMember]
        [Display(Name = "Celular")]
        public string TELEFONO { get; set; }

        [DataMember]
        public string NOMBRE_RESPONSABLE { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }
                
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
