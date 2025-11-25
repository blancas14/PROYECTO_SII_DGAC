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
    public partial class T_GENM_DOCUMENTO_AMBIENTAL : BEPaginacion
    {
        [DataMember]
        public int ID_DOCUMENTO_AMBIENTAL { get; set; }

        [DataMember]
        public int ID_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        [Display(Name = "Gestor Aeropuertario")]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string DESC_PERSONA_JURIDICA { get; set; }

        [DataMember]
        [Display(Name = "Aeropuerto")]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public string DESC_DEPARTAMENTO { get; set; }

        [DataMember]
        public string NUMERO_GEN { get; set; }

        [DataMember]
        public string ANIO_GEN { get; set; }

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
