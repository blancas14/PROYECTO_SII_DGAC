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
    public partial class T_GENM_PERMISO_AMBITO_AUT : BEPaginacion
    {
        [DataMember]
        public int ID_PERMISO_AMBITO_AUT { get; set; }

        [DataMember]
        public int ID_TIPO_AUTORIZACION { get; set; }

        [DataMember]
        public int ID_TIPO_AMBITO { get; set; }

        [DataMember]
        public bool FLG_GPS { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get;set; }

        [DataMember]
        public string AuthKey { get; set; }

    }
}
