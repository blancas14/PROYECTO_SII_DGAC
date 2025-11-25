using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PV_AERONAVE : BEPaginacion
    {
        [DataMember]
        public int ID_PV_AERONAVE { get; set; }
        [DataMember]
        public int ID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        public int ID_PV_PREVALIDAR_AERONAVE { get; set; }     
        [DataMember]
        [Display(Name = "Tipo de Aeronave")]
        public int ID_MODELO_TIPO_AERONAVE_PA { get; set; }        
        [DataMember]
        [Display(Name = "Matrícula")]
        public string MATRICULA { get; set; }
        [DataMember]
        [Display(Name = "Peso Básico Vacío")]
        public string PESO_BASICO_VACIO { get; set; }
        [DataMember]
        [Display(Name = "Call Sign")]
        public string CALLSIGN { get; set; }
        [DataMember]
        [Display(Name = "Numero de Vuelo")]
        public string NUMERO_VUELO { get; set; }
        [DataMember]
        [Display(Name = "Vigencia de la Documentación")]
        public string FECHA_VENCIMIENTO { get; set; }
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