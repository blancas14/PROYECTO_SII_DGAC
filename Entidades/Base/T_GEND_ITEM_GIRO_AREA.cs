using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_ITEM_GIRO_AREA : BEPaginacion
    {
        [DataMember]
        public int ID_ITEM_GIRO_AREA { get; set; }

        [DataMember]
        public int ID_GIRO_AREA_EVALUACION { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string STR_ACORDEON { get; set; }

        [DataMember]
        public bool FLG_ACORDEON { get; set; }

        [DataMember]
        public string ORDEN { get; set; }

        [DataMember]
        public int ID_ITEM_ORIGEN { get; set; }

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
