using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_TIPO_AUTORIZACION
    {
        public T_MAE_TIPO_AUTORIZACION() { }

        [DataMember]
        public string XTIPO_AUTORIZACION_ORIGEN { get; set; }

        [DataMember]
        public string XTIPO_AUTORIZACION { get; set; }

        [DataMember]
        [Display(Name = "Tipo Actividad")]
        public string XTIPO_ACTIVIDAD { get; set; }

        [DataMember]
        public string DESCRIPCION_ORIGEN { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_AUTORIZACION> T_MAE_TIPO_AUTORIZACIONES { get; set; }

        [DataMember]
        public List<string> T_MAE_TIPO_ACTIVIDAD { get; set; }

        [DataMember]
        [Display(Name = "Sin Tipo de Autorizacón Origen?")]
        public bool FLG_AUTORIZACION_ORIGEN { get; set; }
    }
}
