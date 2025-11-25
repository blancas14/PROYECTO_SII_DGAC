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
    public partial class T_MAE_TAXONOMIA_SUCESO : BEPaginacion
    {
        [DataMember]
        public int ID_TAXONOMIA_SUCESO { get; set; }

        [DataMember]
        public string ID_EASA { get; set; }

        [DataMember]
        public string ID_ECCAIRS { get; set; }

        [DataMember]
        public string GRUPO { get; set; }

        [DataMember]
        public string ADREP { get; set; }

        [Display(Name = "Código")]
        public string CODIGO { get; set; }

        [DataMember]
        public string CATEGORIA_SNS { get; set; }

        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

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
