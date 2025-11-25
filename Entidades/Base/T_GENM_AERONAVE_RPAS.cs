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
    public partial class T_GENM_AERONAVE_RPAS : BEPaginacion
    {
        [DataMember]
        public int ID_AERONAVE_RPAS { get; set; }

        [DataMember]
        public int ID_MODELO_RPAS { get; set; }

        [DataMember]
        public int ID_MARCA_RPAS { get; set; }

        [DataMember]
        public int ID_PAIS_FAB { get; set; }

        [DataMember]
        public int ID_TIPO_MOTOR_RPAS { get; set; }

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public string MARCA { get; set; }

        [DataMember]
        public string MODELO { get; set; }

        [DataMember]
        public int CANT_MOTOR { get; set; }

        [DataMember]
        public double FRECUENCIA { get; set; }

        [DataMember]
        public double PESO_MAX_DESPEGUE { get; set; }

        [DataMember]
        public int MIN_AUTONOMIA { get; set; }

        [DataMember]
        public string NOM_MAN_OPERACION { get; set; }

        [DataMember]
        public string URL_MAN_OPERACION { get; set; }

        [DataMember]
        public string URL_FOTO_AERONAVE { get; set; }

        [DataMember]
        public string URL_FOTO_PARACAIDAS { get; set; }

        [DataMember]
        public string INFO_ADICIONAL { get; set; }

        [DataMember]
        public bool FLG_PARACAIDAS { get; set; }

        [DataMember]
        public bool FLG_CAMARA { get; set; }

        [DataMember]
        public bool FLG_ESTADO { get; set; }

        [DataMember]
        public int ID_USUARIO_REG { get; set; }

        [DataMember]
        public DateTime FEC_REG { get; set; }

        [DataMember]
        public int ID_USUARIO_ACT { get; set; }

        [DataMember]
        public DateTime FEC_ACT { get; set; }
    }
}
