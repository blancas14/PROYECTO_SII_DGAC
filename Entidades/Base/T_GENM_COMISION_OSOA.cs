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
    public partial class T_GENM_COMISION_OSOA : BEPaginacion
    {
        [DataMember]
        public int ID_COMISION_OSOA { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public int ID_ANO { get; set; }

        [DataMember]
        [Display(Name = "Inspector")]
        public int ID_INSPECTOR { get; set; }

        [DataMember]
        [Display(Name = "Turno")]
        public int ID_TURNO_OSOA { get; set; }

        [DataMember]
        [Display(Name = "Departamento")]
        public int ID_DEPARTAMENTO { get; set; }

        [DataMember]
        [Display(Name = "Provincia")]
        public int ID_PROVINCIA { get; set; }

        [DataMember]
        [Display(Name = "Distrito")]
        public int ID_DISTRITO { get; set; }



        

    }
}
