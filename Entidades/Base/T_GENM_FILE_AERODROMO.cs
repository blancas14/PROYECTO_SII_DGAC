using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    [Serializable]
    public partial class T_GENM_FILE_AERODROMO : BEPaginacion
    {
        [DataMember]
        public int ID_FILE_AERODROMO { get; set; }
        [DataMember]
        public int ID_AERODROMO { get; set; }
        [DataMember]
        public string DESC_FILE { get; set; }
        [DataMember]
        public string NOM_ARCHIVO { get; set; }
        [DataMember]
        [Display(Name="Descripción")]
        public string DESCRIPCION { get; set; }
        [DataMember]
        [Display(Name = "Vigente?")]
        public bool FLG_ESTADO { get; set; }
        [DataMember]
        public int ID_USUARIO_REG { get; set; }
        [DataMember]
        public DateTime FEC_REG { get; set; }

    }
}
