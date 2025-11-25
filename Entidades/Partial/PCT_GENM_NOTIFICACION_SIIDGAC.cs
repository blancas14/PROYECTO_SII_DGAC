using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;


namespace Entidades
{
    public partial class T_GENM_NOTIFICACION_SIIDGAC
    {

        public T_GENM_NOTIFICACION_SIIDGAC()
        { }

        [DataMember]
        public string XID_NOTIFICACION_SII_DGAC { get; set; }

        [DataMember]
        public string XID_DEPENDENCIA { get; set; }

        [DataMember]
        public string XID_TIPO_NOTIFICACION { get; set; }

        [DataMember]
        public string XID_SITUACION_NOTIFICACION { get; set; }



    }
}
