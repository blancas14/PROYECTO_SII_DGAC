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
    public partial class T_GENM_DEPARTAMENTO : BEPaginacion
    {
        [DataMember]
        public int ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
