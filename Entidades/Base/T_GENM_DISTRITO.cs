using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GENM_DISTRITO : BEPaginacion
    {
        [DataMember]
        public int ID_DISTRITO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ID_PROVINCIA { get; set; }
    }
}



