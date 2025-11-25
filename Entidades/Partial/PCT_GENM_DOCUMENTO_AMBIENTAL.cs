using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_DOCUMENTO_AMBIENTAL
    {
        public T_GENM_DOCUMENTO_AMBIENTAL()
        {
        }

        [DataMember]
        public string XID_DOCUMENTO_AMBIENTAL { get; set; }

        [DataMember]
        public string XID_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        public string XID_AERODROMO { get; set; }

        [DataMember]
        public string DESC_AERODROMO { get; set; }

        [DataMember]
        public string DESC_FORMATO { get; set; }

        [DataMember]
        public string DESC_FECHA_REG { get; set; }

        [DataMember]
        public T_GENM_FORMATO_AMBIENTAL o_T_GENM_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        public List<T_GENM_PERSONA_JURIDICA> l_T_GENM_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public List<T_MAE_AERODROMO> l_T_MAE_AERODROMO { get; set; }

        [DataMember]
        public T_GENM_INFORMACION_AMBIENTAL o_T_GENM_INFORMACION_AMBIENTAL { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_FORMATO> l_T_GENM_CONTENIDO_FORMATO { get; set; }

        [DataMember]
        public List<T_GENM_CONTENIDO_FORMATO> l_T_GEND_CONTENIDO_FORMATO { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_IMPACTO_AMBIENTAL> l_T_MAE_TIPO_IMPACTO_AMBIENTAL { get; set; }

        [DataMember]
        public List<T_MAE_GRADO_AMBIENTAL> l_T_MAE_GRADO_AMBIENTAL { get; set; }

        [DataMember]
        public bool FLG_EMPRESA { get; set; }

        [DataMember]
        public int ID_TIPO_FORMATO_AMBIENTAL { get; set; }

        [DataMember]
        public bool FLG_DOCUMENTO { get; set; }

        [DataMember]
        public bool FLG_EDITAR { get; set; }
    }
}
