using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_MAE_PV_TIPO_AMBITO 
    {
        [DataMember]
        public int ID_PV_TIPO_AMBITO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
        [DataMember]
        public string DESCRIPCION_ENG { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

    }
}
