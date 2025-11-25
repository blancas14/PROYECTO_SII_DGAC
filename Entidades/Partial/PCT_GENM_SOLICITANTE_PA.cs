using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_SOLICITANTE_PA : BEPaginacion
    {
        public T_GENM_SOLICITANTE_PA() { }

        [DataMember]
        public string XSOLICITANTE_PA { get; set; }

        [DataMember]
        public string XAERONAVE_PA { get; set; }

        [DataMember]
        public string XCONDICION_SOLIC_PA { get; set; }

        [DataMember]
        public string XPERSONA_JURIDICA { get; set; }

        [DataMember]
        public string XPERSONA_NATURAL_REPRE { get; set; }

        [DataMember]
        public string XCONTACTO { get; set; }

        [DataMember]
        public T_GENM_PERSONA_JURIDICA PersonaJuridica { get; set; }

        [DataMember]
        public T_GENM_PERSONA_NATURAL PersonaNaturalSolicitante{ get; set; }

        [DataMember]
        public T_GENM_CONTACTO ContactoRepre { get; set; }

        [DataMember]
        public List<T_MAE_CONDICION_SOLIC_PA> CondicionSolicitante { get; set; }
                
        [DataMember]
        public T_GENM_CAMBIO_PROPIETARIO_PA CambioPropietario { get; set; }


    }
}
