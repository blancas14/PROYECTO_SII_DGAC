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
    public partial class T_GENM_LISTA_PRUEBA_SEGURIDAD : BEPaginacion
    {
        [DataMember]
        public int ID_LISTA_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        [Display(Name = "Coordinación Técnica")]
        public int ID_COORDINACION_TECNICA { get; set; }

        [DataMember]
        [Display(Name = "Código")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string NOMBRE_LISTA { get; set; }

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

        [DataMember]
        [Required]
        [Display(Name = "Giro")]
        public List<int> ID_GIROS { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Habilitación")]
        public List<int> ID_HABILITACIONES { get; set; }

        [DataMember]
        [Required]
        [Display(Name = "Tipo Prueba")]
        public List<int> ID_TIPO_PRUEBA_SEGURIDADES { get; set; }

        [DataMember]
        public List<T_GENM_GIRO> l_T_GENM_GIRO { get; set; }

        [DataMember]
        public List<T_GENM_HABILITACION> l_T_GENM_HABILITACION { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_PRUEBA_SEGURIDAD> l_T_MAE_TIPO_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        [Display(Name = "Revisión")]
        public int? REVISION { get; set; }

        [DataMember]
        [Display(Name = "Fecha Revisión")]
        public DateTime? FECHA_REVISION { get; set; }

        [DataMember]        
        public int COD_LISTA_PS { get; set; }

        [DataMember]
        public bool FLG_ACTIVO { get; set; }

    }
}
