using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_CRITERIO_IDE_RBS
    {
        public T_GENM_CRITERIO_IDE_RBS() { }

        [DataMember]
        public string XID_CRITERIO_IDE_RBS { get; set; }

        [DataMember]
        public string XID_IDE_CRITERIO_RBS { get; set; }

        [DataMember]
        public int ID_NIVEL_IDE_RBS { get; set; }

        [DataMember]
        public int PUNTAJE { get; set; }

        [DataMember]
        public string XID_VIGILANCIA_RBS { get; set; }        

        [DataMember]
        public List<T_GENM_CRITERIO_IDE_RBS> l_T_GENM_CRITERIO_IDE_RBS { get; set; }

        [DataMember]
        public List<T_MAE_NIVEL_IDE_RBS> l_T_MAE_NIVEL_IDE_RBS { get; set; }

        [DataMember]
        public List<T_MAE_LEYENDA_IDE_RBS> l_T_MAE_LEYENDA_IDE_RBS { get; set; }

        [DataMember]
        public T_GENM_RESULTADO_IDE_RBS o_T_GENM_RESULTADO_IDE_RBS { get; set; }

    }
}
