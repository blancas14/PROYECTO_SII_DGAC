using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_MAE_TIEMPO_SANCION
    {
        public T_MAE_TIEMPO_SANCION()
        { }

        [DataMember]
        public string XID_TIEMPO_SANCION { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }
    }
}
