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
    public partial class T_GENM_AERONAVE_POLIZA
    {
        [DataMember]
        public int ID_AERONAVE_POLIZA { get; set; }

        [DataMember]
        [Display(Name = "Compañia de Seguros")]
        public string ASEGURADORA { get; set; }

        [DataMember]
        [Display(Name = "Inicio de Vigencia")]
        public DateTime FEC_VIGENCIA { get; set; }

        [DataMember]
        [Display(Name = "Fin de Vigencia")]
        public DateTime FEC_FIN { get; set; }

        [DataMember]
        [Display(Name = "Estado Seguro")]
        public int ID_ESTADO_SEGURO { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Cobertura")]
        public int ID_TIPO_COBERTURA { get; set; }

        [DataMember]
        [Display(Name = "Páis")]
        public bool LIMITE_GEO_SEGURO_PAIS { get; set; }

        [DataMember]
        [Display(Name = "Hemisferios")]
        public bool LIMITE_GEO_SEGURO_HEMISFERIO { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Vencimiento Póliza")]
        public int ID_TIPO_VENCIMIENTO { get; set; }

        [DataMember]
        [Display(Name = "Tipo de Vencimiento Póliza")]
        public int ID_MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Nº Matricula")]
        public string NUMERO_MATRICULA { get; set; }

        [DataMember]
        [Display(Name = "Razon Social")]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        [Display(Name = "")]
        public string ESTADO_POLIZA { get; set; }

        [DataMember]
        [Display(Name = "Límite Geografico")]
        public string ID_LIMITE_GEOGRAFICO { get; set; }
    }
}
