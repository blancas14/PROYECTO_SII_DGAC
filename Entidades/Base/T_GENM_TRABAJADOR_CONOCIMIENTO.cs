using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_TRABAJADOR_CONOCIMIENTO : BEPaginacion
    {
        [DataMember]
        public int ID_TRABAJADOR_CONOCIMIENTO { get; set; }
        [DataMember]
        public int ID_TIPO_CONOCIMIENTO { get; set; }
        [DataMember]
        public int ID_HTRABAJADOR { get; set; }
        [DataMember]
        public string ENTIDAD_CONOCIMIENTO { get; set; }
        [DataMember]
        public string REG_TITULO { get; set; }
        [DataMember]
        public int ID_TITULO_PROFESIONAL { get; set; }
        [DataMember]
        public string FECHA_INICIO { get; set; }
        [DataMember]
        public string FECHA_FIN { get; set; }
        [DataMember]
        public string NOMBRE_CARRERA { get; set; }
        [DataMember]
        public int ID_TIPO_MODALIDAD { get; set; }
        [DataMember]
        public string DESC_MODALIDAD { get; set; }
        [DataMember]
        public int ID_TIPO_PARTICIPACION { get; set; }
        [DataMember]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }
        [DataMember]
        public int ID_USUARIO_ACT { get; set; }
        [DataMember]
        public DateTime FEC_ACT { get; set; }

    }
}
