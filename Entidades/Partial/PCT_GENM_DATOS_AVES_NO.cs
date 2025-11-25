using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DATOS_AVES_NO
    {
        public T_GENM_DATOS_AVES_NO() { }

        [DataMember]
        public string XID_DATOS_AVES_NO { get; set; }

        [DataMember]
        public string XID_SUCESO_NO { get; set; }

        [DataMember]
        public string XID_TAMANO_AVE { get; set; }

        [DataMember]
        public string XID_ESPECIE_AVE { get; set; }

        [DataMember]
        public string XID_AVE_OBSERVADA { get; set; }

        [DataMember]
        public string XID_AVE_GOLPEADA { get; set; }

        [DataMember]
        public string XID_ZONA_GOLPEADA { get; set; }

        [DataMember]
        public string XID_ZONA_DANADA { get; set; }

        [DataMember]
        public string XID_CONSECUENCIA_VUELO { get; set; }

        [DataMember]
        public bool FLG_TRIPULACION_NOTIFICADA { get; set; }

        [DataMember]
        public string COD_SUCESO { get; set; }

        [DataMember]
        public string NOMBRE_ESPECIE { get; set; }

        [DataMember]
        public string DESC_TAMANO { get; set; }

        [DataMember]
        public string DESC_AVE_OBSERVADA { get; set; }

        [DataMember]
        public string DESC_AVE_GOLPEADA { get; set; }

        [DataMember]
        public int FLG_ENVIADO { get; set; }
        

    }
}
