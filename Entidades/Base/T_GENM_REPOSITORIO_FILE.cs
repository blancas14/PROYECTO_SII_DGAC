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
    public partial class T_GENM_REPOSITORIO_FILE : BEPaginacion
    {
        [DataMember]
        public int ID_REPOSITORIO_FILE { get; set; }

        [DataMember]
        [Display(Name = "Descripcion")]
        public string DESCRIPCION { get; set; }
        
        [DataMember]
        public int ORDEN { get; set; }

        public int ID_REPOSITORIO_ORIGEN { get; set; }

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
        public List<T_GENM_REPOSITORIO_FILE> l_T_GENM_REPOSITORIO_FILE { get; set; }

    }
}
