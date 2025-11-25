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
    public partial class T_GENM_EJECUTOR_PS
    {
        [DataMember]
        public int ID_EJECUTOR_PS { get; set; }

        [DataMember]
        public int ID_INSPECCION_PS { get; set; }

        [DataMember]
        [Display(Name = "Tipo Documento")]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nro Documento")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Nombres")]
        public string NOMBRES { get; set; }

        [DataMember]
        [Display(Name = "Ape. Paterno")]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        [Display(Name = "Ape. Materno")]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public bool FLG_EJECUTOR { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }
    }
}
