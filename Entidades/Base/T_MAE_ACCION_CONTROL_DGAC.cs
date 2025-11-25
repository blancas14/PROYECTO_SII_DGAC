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
    public partial class T_MAE_ACCION_CONTROL_DGAC : BEPaginacion
    {
        [DataMember]
        public int ID_ACCION_CONTROL { get; set; }

        [DataMember]
        public int ID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public int ID_UNIDAD_ACCION { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string RUTA { get; set; }

        [DataMember]
        public string VIEW_RUTA { get; set; }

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
