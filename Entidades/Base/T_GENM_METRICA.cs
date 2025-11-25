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
    public partial class T_GENM_METRICA
    {
        [DataMember]
        public int ID_METRICA { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public bool FLG_USUARIO_INTERNO { get; set; }

        [DataMember]
        public int ID_ANIO { get; set; }

        [DataMember]
        public int ID_MES { get; set; }

        [DataMember]
        public DateTime FECHA_INGRESO { get; set; }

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
        public List<T_GENM_USUARIO> l_T_GENM_USUARIOS { get; set; }

        [DataMember]
        public List<int> l_Id_Usuarios { get; set; }
    }
}
