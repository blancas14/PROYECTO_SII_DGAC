using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_HELICES_PA
    {
        [DataMember]
        public string XHELICES_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XITEM { get; set; }

        [DataMember]
        public string XPOSICION_HELICES_PA { get; set; }

        [DataMember]
        public string XMODELO_PA { get; set; }

        [DataMember]
        public string XFABRICANTE_PA { get; set; }

        [DataMember]
        public string DESCRIPCION_FABRICANTE { get; set; }

        [DataMember]
        public string DESCRIPCION_MODELO { get; set; }

        [DataMember]
        public string DESCRIPCION_POSICION { get; set; }

        [DataMember]
        public string DESCRIPCION_TIPO { get; set; }

        [DataMember]
        public string XMATRICULA { get; set; }

        [DataMember]
        public List<T_GEND_POSICION_HELICES_PA> PosicionHelices { get; set; }

        [DataMember]
        public string XFECHA_TURNM { get; set; }

        [DataMember]
        public string XUNIDAD_MED_CALEND_HELICE { get; set; }

        [DataMember]
        public string DESCRIPCION_INSPECCION { get; set; }

        [DataMember]
        public string XID_SITUACION_HELICE_LAST_PARTE { get; set; }

        [DataMember]
        public string XMES { get; set; }

        [DataMember]
        public string XANO { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string MATRICULA { get; set; }

    }
}
