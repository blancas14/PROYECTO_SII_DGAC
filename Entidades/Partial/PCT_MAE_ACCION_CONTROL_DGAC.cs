using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_ACCION_CONTROL_DGAC
    {

        public T_MAE_ACCION_CONTROL_DGAC() { }

        [DataMember]
        public string XID_ACCION_CONTROL { get; set; }

        [DataMember]
        public string XID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public string XID_UNIDAD_ACCION { get; set; }


        [DataMember]
        [Display(Name = "Notificacion?")]
        public bool FLG_NOTIFICACION { get; set; }

        [DataMember]
        public string CANT_DIAS_VENC_NOTIF { get; set; }

        [DataMember]
        [Display(Name = "Calendario?")]
        public bool FLG_CALENDARIO { get; set; }

        [DataMember]
        [Display(Name = "Correo?")]
        public bool FLG_CORREO { get; set; }

        [DataMember]
        [Display(Name = "Color:")]
        public string COLOR { get; set; }

    }
}
