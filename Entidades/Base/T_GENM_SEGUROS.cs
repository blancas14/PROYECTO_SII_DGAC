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
    public partial class T_GENM_SEGUROS : BEPaginacion
    {
        [DataMember]
        public int ID_SEGUROS { get; set; }
        [DataMember]
        public int ID_COMPANIA_SEGUROS { get; set; }
        [DataMember]
        [Display(Name = "Fecha Inicio")]
        public DateTime FECHA_INICIO_VIGENCIA { get; set; }
        [DataMember]
        [Display(Name = "Fecha Fin")]
        public DateTime FECHA_FIN_VIGENICIA { get; set; }
        [DataMember]
        public string MATRICULA { get; set; }
        [DataMember]
        public int ID_AERONAVE_PA { get; set; }
        [DataMember]
        public int CONTREGISTRO { get; set; }
        [DataMember]
        public int ID_TIPO_COBERTURA { get; set; }
        [DataMember]
        [Display(Name = "Límite Geográfico")]
        public string LIMITE_GEOGRAFICO { get; set; }
        [DataMember]
        public int ID_TIPO_VENCIMIENTO_POLIZA { get; set; }
        [DataMember]
        [Display(Name = "Observación")]
        public string OBSERVACION { get; set; } 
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
