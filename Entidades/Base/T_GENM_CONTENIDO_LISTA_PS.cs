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
    public partial class T_GENM_CONTENIDO_LISTA_PS : BEPaginacion
    {
        [DataMember]
        public int ID_CONTENIDO_LISTA_PS { get; set; }

        [DataMember]
        public int ID_LISTA_PRUEBA_SEGURIDAD { get; set; }

        [DataMember]
        [Display(Name = "Pregunta")]
        public string REFERENCIA { get; set; }

        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public int ORDEN { get; set; }

        [DataMember]
        public int ORDEN_LISTA { get; set; }

        [DataMember]
        public int ID_CONTENIDO_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Tipo Contenido")]
        public int ID_TIPO_CONTENIDO_PS { get; set; }

        [DataMember]
        [Display(Name = "Factor")]
        public int ID_FACTOR_PS { get; set; }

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
    }
}
