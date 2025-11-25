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
    public partial class T_GENM_CAPACITACION_PERSONAL : BEPaginacion
    {
        [DataMember]
        public int ID_CAPACITACION_PERSONAL { get; set; }

        [DataMember]
        public int ID_TRABAJADOR { get; set; }

        [DataMember]
        public int ID_ESFERA_INSTRUCCION { get; set; }

        [DataMember]
        public int ID_CURSO { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_CIUDAD { get; set; }

        [DataMember]
        [Display(Name = "HH:MM")]
        public int HORAS { get; set; }

        [DataMember]
        public int MINUTOS { get; set; }

        [DataMember]
        public int ID_INSTITUCION { get; set; }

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

        [DataMember]
        public StringBuilder ViewCategorias { get; set; }
    }
}
