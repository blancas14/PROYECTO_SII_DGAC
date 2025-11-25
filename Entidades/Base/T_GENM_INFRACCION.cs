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
    public partial class T_GENM_INFRACCION : BEPaginacion
    {
        [DataMember]
        public int ID_INFRACCION { get; set;}

        [DataMember]
        public int ID_TIPO_DOC_TRAMITE { get; set; }

        [DataMember]
        [Display(Name="Numero de Tramite")]
        public string NUM_DOC_TRAMITE { get; set; }

        [DataMember]
        public int ID_ANO {get; set;}

        [DataMember]
        [Display(Name="Tipo de Infractor")]
        public int ID_TIPO_INFRACTOR {get; set;}

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        [Display(Name = "Palabras Clave")]
        public string PALABRAS { get; set; }

        [DataMember]
        [Display(Name="Descripcion")]
        public string DESC_INFRACCION { get; set; }

        [DataMember]
        [Display(Name = "Lugar")]
        public string UBIGEO { get; set; }

        [DataMember]
        [Display(Name = "Aerodromo")]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Fecha del Hecho")]
        public DateTime FEC_HECHO { get; set; }

        [DataMember]
        [Display(Name = "Fecha del Sometimiento")]
        public DateTime FEC_SOMETIMIENTO { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Solicitante")]
        public int ID_SOLICITANTE { get; set; }

        [DataMember]
        [Display(Name = "Unidad Organica")]
        public int ID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        [Display(Name = "Empresa Solicitante")]
        public int ID_PERSONA_JURIDICA_SOL { get; set; }

        [DataMember]
        [Display(Name = "Personal Solicitante")]
        public int ID_PERSONAL_AERONAUTICO_SOL { get; set; }

        [DataMember]
        public int ID_TIPO_DOC_ORIGEN_SOME { get; set; }

        [DataMember]
        public string NUM_DOC_ORIGEN_SOME {get; set;}
 
        [DataMember]
        public int ID_ANO_ORIGEN_SOME {get; set;}

        [DataMember]
        public string SEGMENT_DOC_OIGEN_SOME {get; set;}

        [DataMember]
        public DateTime FEC_ORIGEN_SOM {get; set;}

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
