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
    public partial class T_GEND_PERSONAL_PERMISO_AUT
    {
        [DataMember]
        public int ID_PERSONAL_AEREO { get; set; }

        [DataMember]
        public int ID_PERMISO_VUELO { get; set; }

        [DataMember]
        public int ID_PERSONAL_AERONAUTICO { get; set; }

        [DataMember]
        public int ID_LICENCIA { get; set; }

        [DataMember]
        public string NUMERO_LICENCIA { get; set; }

        [DataMember]
        public string NOMBRE_PERSONAL { get; set; }

        [DataMember]
        public string APELLIDO_PERSONAL { get; set; }

        [DataMember]
        public string NOMBRE_COMPLETO { get; set; }

        [DataMember]
        public int ID_TIPO_FUNCION { get; set; }

        [DataMember]
        public int ID_NACIONALIDAD { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }

        [DataMember]
        public string  ARCHIVO_FOTO { get; set; }

    }

}
