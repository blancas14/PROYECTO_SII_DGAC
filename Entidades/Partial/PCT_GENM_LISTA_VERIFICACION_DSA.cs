using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_LISTA_VERIFICACION_DSA
    {
        public T_GENM_LISTA_VERIFICACION_DSA()
        {
        }

        [DataMember]
        public string XID_LISTA_VERIFICACION_DSA { get; set; }

        [DataMember]
        public string XID_TIPO_INSPECCION { get; set; }

        [DataMember]
        public string XID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public string XID_GIRO { get; set; }

        [DataMember]
        public string XID_HABILITACION { get; set; }

        [DataMember]
        public string XID_LISTA_ASOCIADA { get; set; }

        [DataMember]
        public string XID_DATOS_LISTA_DSA { get; set; }

        [DataMember]
        [DataColumn("LISTA VERIFICACION", Order =1)]
        public string DESC_LISTA { get; set; }

        [DataMember]
        [DataColumn("TIPO INSPECCION", Order = 2)]
        public string DESC_TIPO_INSPECCION { get; set; }

        [DataMember]
        [DataColumn("COORDINACION TECNICA", Order = 3)]
        public string DESC_CT { get; set; }

        [DataMember]
        [DataColumn("GIRO", Order = 4)]
        public string DESC_GIRO { get; set; }

        [DataMember]
        [DataColumn("HABILITACION", Order = 5)]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        public string XID_TIPO_ACTIVIDAD { get; set; }

        [DataMember]
        public string VALOR { get; set; }

        [DataMember]
        public string COLOR { get; set; }


    }
}
