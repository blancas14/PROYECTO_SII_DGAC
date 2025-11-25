using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    [DataContract]
    public partial class T_GENM_FORMATO_LISTA_EVA_RPAS : BEPaginacion
    {
        [DataMember]
        public int ID_FORMATO_LISTA { get; set; }
        [DataMember]
        [Display(Name = "Codigo")]
        public string CODIGO { get; set; }
        [DataMember]
        [Display(Name="Fec. Aprueba")]
        public DateTime? FEC_APRUEBA { get; set; }
        [DataMember]
        [Display(Name = "NTC")]
        public string NTC { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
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
