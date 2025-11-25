using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CODIGO_ATA
    {
        public T_MAE_CODIGO_ATA(){}

        [DataMember]
        public string XID_CODIGO_ATA { get; set; }

        [DataMember]
        public string ABREVIATURA { get; set; }

    }
}
