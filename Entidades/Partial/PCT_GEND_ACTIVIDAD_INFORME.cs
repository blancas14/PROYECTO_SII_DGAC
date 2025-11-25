using Entidades.Helpers;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_GEND_ACTIVIDAD_INFORME
    {
        [DataMember]
        public string XID_ACTIVIDAD_INFORME { get; set; }

        [DataMember]
        public string XID_INFORME_OACI { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Trabajador es obligatorio.")]
        public string XID_TRABAJADOR { get; set; }

        [DataMember]
        public string XID_EST_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public string XID_EVIDENCIA_OACI { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha Programada Inicio es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Programada Inicio no corresponde con una fecha válida.")]
        public string XFECHA_PROGRAMA_INICIO { get; set; }

        [DataMember]
        [Required(ErrorMessage = "El campo Fecha Programada Fin es obligatorio.")]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Programada Fin no corresponde con una fecha válida.")]
        public string XFECHA_PROGRAMA_FINAL { get; set; }

        [DataMember]
        [Date("dd/MM/yyyy", ErrorMessage = "El campo Fecha Cumplimiento no corresponde con una fecha válida.")]
        public string XFECHA_CUMPLIDO { get; set; }

        [DataMember]
        public string DESC_EST_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public string DESC_EVIDENCIA_OACI { get; set; }

        [DataMember]
        public string XFECHA_INFORME_INICIO { get; set; }

        [DataMember]
        public string XFECHA_INFORME_FINAL { get; set; }

        [DataMember]
        public bool FLG_CUMPLIDO { get; set; }
    }
}
