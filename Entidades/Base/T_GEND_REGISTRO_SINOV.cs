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
    public partial class T_GEND_REGISTRO_SINOV
    {
        [DataMember]
        public int ID_REGISTRO_SINOV { get; set; }

        [DataMember]
        public int ID_SINOV_DGAC { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        public string NOTIFICADOR { get; set; }

        [DataMember]
        public string FECHAOCURRENCIA { get; set; }

        [DataMember]
        public string HORAOCURRENCIA { get; set; }

        [DataMember]
        public string AERODROMO { get; set; }

        [DataMember]
        public string CIUDAD { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string NUMEROGENERADO { get; set; }

        [DataMember]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public string FLG_PLAN_ACCION { get; set; }

        [DataMember]
        public string FLG_REGISTRO { get; set; }

        [DataMember]
        public string OBSERVACION { get; set; }

        [DataMember]
        public bool FLG_RESPUESTA { get; set; }

        [DataMember]
        [Display(Name = "Activo")]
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
        public string DESC_CT { get; set; }

        [DataMember]
        public List<T_GEND_REGISTRO_SINOV> l_T_GEND_REGISTRO_SINOV { get; set; }

        [DataMember]
        public List<T_GENM_COORDINACION_TECNICA> l_T_GENM_COORDINACION_TECNICA { get; set; }

        [DataMember]
        public List<T_GEND_ENVIOS_SINOV> l_T_GEND_ENVIOS_SINOV { get; set; }

    }
}
