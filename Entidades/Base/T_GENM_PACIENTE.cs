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
    public partial class T_GENM_PACIENTE : BEPaginacion
    {
        [DataMember]
        public int ID_PACIENTE { get; set; }

        [DataMember]
        public string PAC_APELLIDO_PATERNO { get; set; }

        [DataMember]
        public string PAC_APELLIDO_MATERNO { get; set; }

        [DataMember]
        public string PAC_NOMBRES { get; set; }

        [DataMember]
        public DateTime PAC_FEC_NAC { get; set; }

        [DataMember]
        public string PAC_NACIONALIDAD { get; set; }

        [DataMember]
        public string PAC_LUGAR_NAC { get; set; }

        [DataMember]
        public string PAC_DIRECCION { get; set; }

        [DataMember]
        public string PAC_TELEFONO { get; set; }

        [DataMember]
        public string PAC_CELULAR { get; set; }

        [DataMember]
        public string PAC_GRUPO_SANGUINEO { get; set; }

        [DataMember]
        public string PAC_NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        public string PAC_SEXO { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO { get; set; }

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

        [DataMember]
        public int ID_COLOR_CABELLO { get; set; }

        [DataMember]
        public int ID_COLOR_OJOS { get; set; }

        [DataMember]
        public int ID_TIPO_FISICO { get; set; }

        [Display(Name = "Fecha Carga")]
        public string XFECHA_CARGA { get; set; }
        
    }
}
