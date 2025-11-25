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
    public partial class T_MAE_UNIDAD_MEDIDA_NO
    {
        [DataMember]
        public int ID_UNIDAD_MEDIDA_NO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }
    }
}
