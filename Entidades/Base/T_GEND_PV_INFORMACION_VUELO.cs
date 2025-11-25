using System;
using System.Runtime.Serialization;
using System.ComponentModel.DataAnnotations;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_GEND_PV_INFORMACION_VUELO : BEPaginacion
    {
        [DataMember]
        public int ID_PV_INFORMACION_VUELO { get; set; }
        [DataMember]
        public int ID_PV_SOLICITUD_PERMISO { get; set; }
        [DataMember]
        [Display(Name = "Origen")]
        public string ORIGEN { get; set; }
        [DataMember]
        [Display(Name = "Destino")]
        public string DESTINO { get; set; }
        [DataMember]
        [Display(Name = "Ruta Planificada")]
        public string RUTA_PLANIFICADA { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Entrada")]
        public string FECHA_ENTRADA { get; set; }
        [DataMember]
        [Display(Name = "Fecha de Salida")]
        public string FECHA_SALIDA { get; set; }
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