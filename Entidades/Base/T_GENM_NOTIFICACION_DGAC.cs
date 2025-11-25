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
    public partial class T_GENM_NOTIFICACION_DGAC
    {
        [DataMember]
        public int ID_NOTIFICACION_DGAC { get; set; }

        [DataMember]
        public int ID_TIPO_NOTIFICACION { get; set; }

        [DataMember]
        public int ID_TIPO_ESTADO { get; set; }

        [DataMember]        
        public string MENSAJE { get; set; }

        [DataMember]
        public string RUTA { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime? FEC_ACT { get; set; }

        [DataMember] 
        public List<T_GENM_NOTIFICACION_DGAC> l_Notificaciones_Nuevas { get; set; }

        [DataMember] 
        public List<T_GENM_NOTIFICACION_DGAC> l_Notificaciones_Pendientes { get; set; }

        [DataMember]
        public List<T_GENM_NOTIFICACION_DGAC> l_Notificaciones_Procesadas { get; set; }

        [DataMember]
        public DateTime FECHA_ENVIO { get; set; }
        


    }
}
