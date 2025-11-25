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
    public partial class T_GEND_PERMISO_OPERACION_AUT
    {
        [DataMember]
        public int ID_PERMISO_OPERACION { get; set; }

        [DataMember]
        public string ID_DEPARTAMENTO { get; set; }

        [DataMember]
        public string ID_PROVINCIA { get; set; }

        [DataMember]
        public string ID_DISTRITO { get; set; }

        [DataMember]
        public int ID_TIPO_AERODROMO { get; set; }

        [DataMember]
        public int ID_AERODROMO { get; set; }

        [DataMember]
        public string F_DENOMINACION { get; set; }

        [DataMember]
        public string F_LAT_ORIENTACION { get; set; }

        [DataMember]
        public string F_LAT_GRADO { get; set; }

        [DataMember]
        public string F_LAT_MIN { get; set; }

        [DataMember]
        public string F_LAT_SEG { get; set; }

        [DataMember]
        public string F_LONG_ORIENTACION { get; set; }

        [DataMember]
        public string F_LONG_GRADO { get; set; }

        [DataMember]
        public string F_LONG_MIN { get; set; }

        [DataMember]
        public string F_LONG_SEG { get; set; }

        [DataMember]
        public string F_DIM_LARGO { get; set; }

        [DataMember]
        public string F_DIM_ANCHO { get; set; }

        [DataMember]
        public string F_ELEVACION { get; set; }

        [DataMember]
        public int ID_SUPERFICIE_AUT { get; set; }

        [DataMember]
        public string F_ORIENTACION_MAG_1 { get; set; }

        [DataMember]
        public string F_ORIENTACION_MAG_2 { get; set; }

        [DataMember]
        public bool FLG_BASE_OPERACION { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public List<T_MAE_OBSTRUCCION_AUT> l_MAE_OBSTRUCCION_AUT { get; set; }





    }
}
