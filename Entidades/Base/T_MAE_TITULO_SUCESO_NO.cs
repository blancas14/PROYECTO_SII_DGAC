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
    public partial class T_MAE_TITULO_SUCESO_NO
    {
        [DataMember]
        public int ID_TITULO_SUCESO_NO { get; set; }

        [DataMember]
        public int ID_TIPO_SUCESO_NO { get; set; }

        [DataMember]
        public int ID_TITULO_ORIGEN { get; set; }

        [DataMember]
        [Display(Name = "Descripción")]
        public string DESCRIPCION { get; set; }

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
        public int FLG_VISTA { get; set; }

        [DataMember]
        public string CODIGO_SUCESO { get; set; }

        [DataMember]
        [Display(Name = "Categoría ADRED")]
        public int ID_CATEGORIA_ADRED { get; set; }

        [DataMember]
        [Display(Name = "Evento")]
        public int ID_EVENTO_SUCESO { get; set; }

    }
}
