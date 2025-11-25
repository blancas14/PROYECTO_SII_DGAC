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
    public partial class T_GENM_TRANSACCION_RPAS
    {
        [DataMember]
        public int ID_TRANSACCION_RPAS { get; set; }

        [DataMember]
        public string ID_TRANSACCION_STD { get; set; }

        [DataMember]
        public int ID_TIPO_PERSONA { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

        [DataMember]
        public int ID_MODELO_RPAS { get; set; }

        [DataMember]
        public int ID_MARCA_RPAS { get; set; }

        [DataMember]
        public int ID_PAIS { get; set; }

        [DataMember]
        public int ID_TIPO_MOTOR_RPAS { get; set; }

        [DataMember]
        public string RUC { get; set; }

        [DataMember]
        public string RAZON_SOCIAL { get; set; }

        [DataMember]
        public string DIRECCION_EMPRESA { get; set; }

        [DataMember]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string NOMBRES { get; set; }

        [DataMember]
        public string APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string DIRECCION { get; set; }

        [DataMember]
        public string TELEFONO { get; set; }

        [DataMember]
        public string CORREO { get; set; }

        [DataMember]
        public string NUMERO_SERIE { get; set; }

        [DataMember]
        public string MARCA { get; set; }

        [DataMember]
        public string MODELO { get; set; }

        [DataMember]
        public int CANT_MOTOR { get; set; }

        [DataMember]
        public string FRECUENCIA { get; set; }

        [DataMember]
        public string PESO_MAX_DESPEGUE { get; set; }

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
        public bool FLG_CONDICIONES { get; set; }

        [DataMember]
        public string P_SOLICITUD { get; set; }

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
