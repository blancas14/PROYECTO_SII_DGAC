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
    public partial class T_GENM_ORP_RBS : BEPaginacion
    {
        [DataMember]
        public int ID_ORP_RBS { get; set; }

        [DataMember]
        public int ITEM { get; set; }

        [DataMember]
        public string DESCRIPCION_RIESGO { get; set; }

        [DataMember]
        public string DESCRIPCION_NIVEL_01 { get; set; }

        [DataMember]
        public string DESCRIPCION_NIVEL_02 { get; set; }

        [DataMember]
        public string DESCRIPCION_NIVEL_03 { get; set; }

        [DataMember]
        public bool FLG_SELECCIONABLE { get; set; }

        [DataMember]
        public string TEXTO_AYUDA { get; set; }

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
    }
}
