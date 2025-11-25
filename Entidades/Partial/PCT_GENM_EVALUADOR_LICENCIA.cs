using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_EVALUADOR_LICENCIA
    {
        public T_GENM_EVALUADOR_LICENCIA() { }

        [DataMember]
        public string XID_EVALUADOR_LICENCIA { get; set; }

        [DataMember]
        public string XID_EVALUACION_COMPLEMENTARIA { get; set; }
        
        [DataMember]
        public string XID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public string XID_TIPO_LICENCIA { get; set; }

        [DataMember]
        public string XID_LICENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_FUNCION { get; set; }

        [DataMember]
        public string XID_NACIONALIDAD { get; set; }

        [DataMember]
        [Display(Name = "Fecha Apto Medico")]
        public string XFECHA_APTO_MEDICO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Documento")]
        public string XID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Numero Documento")]
        public string NUMERO_DOCUMENTO { get; set; }
        
        [DataMember]
        [Display(Name = "Tipo Documento")]
        public string DESC_TIPO_DOCUMENTO { get; set; }

    }
}
