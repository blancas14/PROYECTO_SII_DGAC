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
    public partial class T_GEND_ACTIVIDAD_OACI : BEPaginacion
    {
        [DataMember]
        public int ID_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public int ID_INFORME_OACI { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        [Display(Name = "Meta")]
        public string META { get; set; }

        [DataMember]
        [Display(Name = "Actividad")]
        public string ACTIVIDAD { get; set; }

        [DataMember]
        [Display(Name = "Producto / entregable programado")]
        public string ENTREGABLE { get; set; }

        [DataMember]
        [Display(Name = "Fecha Programada Inicio")]
        public DateTime? FECHA_PROGRAMA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Programada Fin")]
        public DateTime? FECHA_PROGRAMA_FINAL { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
        public int ID_EST_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        [Display(Name = "Fecha Cumplimiento")]
        public DateTime? FECHA_CUMPLIDO { get; set; }

        [DataMember]
        [Display(Name = "Medio utilizado / Evidencia")]
        public string EVIDENCIA { get; set; }

        [DataMember]
        [Display(Name = "Comentario")]
        public string COMENTARIO { get; set; }

        [DataMember]
        [Display(Name = "Dificultad")]
        public int ID_DIFICULTAD_OACI { get; set; }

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
        public List<T_MAE_EST_ACTIVIDAD_OACI> l_T_MAE_EST_ACTIVIDAD_OACI { get; set; }

        [DataMember]
        public List<T_MAE_DIFICULTAD_OACI> l_T_MAE_DIFICULTAD_OACI { get; set; }

        [DataMember]
        [Display(Name = "Observación del Jefe")]
        public string OBS_JEFE { get; set; }

        [DataMember]
        [Display(Name = "Dificultad")]
        public string DESC_DIFICULTAD { get; set; }

        [DataMember]
        public int ID_META_OACI { get; set; }

    }
}
