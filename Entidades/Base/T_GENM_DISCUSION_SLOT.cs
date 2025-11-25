using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_DISCUSION_SLOT : BEPaginacion
    {
        [DataMember]
        public int ID_DISCUSION_SLOT { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }        

        [DataMember]
        public int ID_AERODROMO_OD { get; set; }

        [DataMember]
        public int ID_TEMPORADA_SLOT { get; set; }

        [DataMember]
        public int ID_TIPO_OPERA_SLOT { get; set; }

        [DataMember]
        public int ID_SITUACION_SLOT { get; set; }

        [DataMember]
        public string NRO_VUELO { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public string OCURRENCIA { get; set; }

        [DataMember]
        public DateTime? FECHA_INICIO_PROG { get; set; }

        [DataMember]
        public DateTime? FECHA_FIN_PROG { get; set; }

        [DataMember]
        public DateTime? FECHA_INICIO_PLAZO { get; set; }

        [DataMember]
        public DateTime? FECHA_FIN_PLAZO { get; set; }

        [DataMember]
        public int? DIA_PLAZO { get; set; }

        [DataMember]
        public string LOGIN { get; set; }

        [DataMember]
        public string FLG_USUARIO { get; set; }

        
        [DataMember]
        public string NUM_GENERADO { get; set; }

        [DataMember]
        public string ANO_GENERADO { get; set; }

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
