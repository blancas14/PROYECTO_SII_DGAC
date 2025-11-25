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
    public partial class T_GENM_OFICIO_MEDICO
    {
        [DataMember]
        public int ID_OFICIO_MEDICO { get; set; }

        [DataMember]
        public int ID_INSPECCION_MEDICO { get; set; }

        [DataMember]
        public int ID_OFICIO_REFERENCIA { get; set; }
        

        [DataMember]
        public int NUMERO_OFICIO { get; set; }

        [DataMember]
        public string NUMERO_OFICIO_COMPLETO { get; set; }

        [DataMember]
        public string SIGLAS_OFICIO { get; set; }

        [DataMember]
        public DateTime FECHA_INSPECCION { get; set; }

        [DataMember]
        public DateTime FECHA_OFICIO { get; set; }

        [DataMember]
        public int ID_ACRONIMO { get; set; }

        [DataMember]
        public int ID_CONTACTO { get; set; }

        [DataMember]
        public int SEGUIMIENTO { get; set; }

        [DataMember]
        public string DIRECCION { get; set; }

        [DataMember]
        public string CONSIDERACION_1 { get; set; }

        [DataMember]
        public string CONSIDERACION_2 { get; set; }

        [DataMember]
        public string CONCLUSION_1 { get; set; }

        [DataMember]
        public string CONCLUSION_2 { get; set; }

        [DataMember]
        public string CONCLUSION_3 { get; set; }

        [DataMember]
        public int ID_FIRMA_OFICIO { get; set; }

        [DataMember]
        public int ID_CARGO_OFICIO { get; set; }

        [DataMember]
        public bool FLG_VALIDAR { get; set; }

        [DataMember]
        [Display(Name = "Activo?")]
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
