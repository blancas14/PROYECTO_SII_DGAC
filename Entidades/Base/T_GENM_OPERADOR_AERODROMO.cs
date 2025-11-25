using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_OPERADOR_AERODROMO : BEPaginacion
    {
        [DataMember]
        public int ID_OPERADOR_AERODROMO { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }
        [DataMember]
        public int ID_ESTADO_AUTO_CERT { get; set; }
        [DataMember]
        public string OBSERVACION { get; set; }
        [DataMember]
        public string RD { get; set; }
        [DataMember]
        public DateTime FEC_RD { get; set; }
        [DataMember]
        public DateTime FEC_INICIO { get; set; }
        [DataMember]
        public DateTime FEC_VENCIMIENTO { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public bool FLG_ACTIVO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }
        [DataMember]
        public string NOM_FILE { get; set; }

        [DataMember]
        public int ID_TITULARIDAD { get; set; }

        [DataMember]
        public int ID_USO { get; set; }

    }
}
