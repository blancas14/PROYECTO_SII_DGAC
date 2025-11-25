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
    public partial class T_GENM_META_OACI : BEPaginacion
    {
        [DataMember]
        public int ID_META_OACI { get; set; }

        [DataMember]
        [Display(Name = "Meta")]
        public string META { get; set; }

        [DataMember]
        [Display(Name = "Fecha Meta Inicio")]
        public DateTime? FECHA_META_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Meta Fin")]
        public DateTime? FECHA_META_FINAL { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string FLG_COORDINADOR { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public string FLG_DIRECTOR { get; set; }

        [DataMember]
        public int FLG_VISTA { get; set; }
    }
}
