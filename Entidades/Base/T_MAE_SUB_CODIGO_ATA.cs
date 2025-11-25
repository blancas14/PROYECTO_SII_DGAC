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
    public partial class T_MAE_SUB_CODIGO_ATA : BEPaginacion
    {
        [DataMember]
        public int ID_SUB_CODIGO_ATA { get; set; }

        [DataMember]
        public int ID_CODIGO_ATA { get; set; }

        [DataMember]
        [Display(Name = "Sub Código")]
        public string SUB_CODIGO { get; set; }

        [DataMember]
        [Display(Name = "Descripción Español")]
        public string DESCRIPCION_SPANISH { get; set; }

        [DataMember]
        [Display(Name = "Descripción Inglés")]
        public string DESCRIPCION_ENGLISH { get; set; }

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
