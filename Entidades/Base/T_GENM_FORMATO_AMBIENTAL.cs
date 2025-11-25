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
    public partial class T_GENM_FORMATO_AMBIENTAL : BEPaginacion
    {
        [DataMember]
        public int ID_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        [Display(Name = "Código")]
        public string CODIGO { get; set; }

        [DataMember]
        [Display(Name = "Nombre")]
        public string NOMBRE_FORMATO { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Revisión")]
        public int? REVISION { get; set; }

        [DataMember]
        [Display(Name = "Fecha Revisión")]
        public DateTime? FECHA_REVISION { get; set; }

        [DataMember]
        public int COD_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Formato")]
        public int ID_TIPO_FORMATO_AMBIENTAL { get; set; }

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
