using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PROGRAMACION_IDE : BEPaginacion
    {
        public T_GENM_PROGRAMACION_IDE()
        {

        }

        [DataMember]
        public string XID_PROGRAMACION_IDE { get; set; }

        [DataMember]
        public string DESC_LISTA { get; set; }

        [DataMember]
        public string DESC_RAZON_SOCIAL { get; set; }
        
        [DataMember]
        public string DESC_MES { get; set; }

        [DataMember]
        public string DESC_ANIO { get; set; }

        [DataMember]
        public string FLG_VIEW { get; set; }

        [DataMember]
        public string DESC_GIRO { get; set; }

        [DataMember]
        public string DESC_HABILITACION { get; set; }

        [DataMember]
        public string DESC_TIPO_INSPECCION { get; set; }

        [DataMember]
        [Display(Name = "Inspector Encargado")]
        public string NOMBRE_INSPECTOR { get; set; }

        [DataMember]
        public int ID_USUARIO_EVAL { get; set; }

        [DataMember]
        [Display(Name = "Desde")]
        public int ID_MES_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Hasta")]
        public int ID_MES_FIN { get; set; }

        [DataMember]
        public bool FLG_VISTA { get; set; }

        [DataMember]
        public string CODIGO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Chequeo")]
        public string DESC_TIPO_CHEQUEO { get; set; }

        [DataMember]
        [Display(Name = "F. Prog. Inicio")]
        public DateTime? FECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "F. Prog. Fin")]
        public DateTime? FECHA_FIN { get; set; }

        [DataMember]
        [Display(Name = "Tipo Chequeo")]
        public string XFECHA_INICIO { get; set; }

        [DataMember]
        [Display(Name = "Tipo Chequeo")]
        public string XFECHA_FIN { get; set; }

        [DataMember]
        public string XFECHA_PROGRAMACION { get; set; }

        [DataMember]
        [Display(Name = "Fecha Cancelación")]
        public string XFECHA_CANCELACION { get; set; }

        [DataMember]
        public int DIA_PROGRAMACION { get; set; }

        [DataMember]
        public int page { get; set; }

        [DataMember]
        public int pageSize { get; set; }

        [DataMember]
        public int ID_TIPO_CONFIGURACION { get; set; }

        [DataMember]
        public string NOMBRE_EVALUADO { get; set; }

    }
}
