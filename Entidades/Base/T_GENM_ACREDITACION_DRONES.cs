using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ACREDITACION_DRONES : BEPaginacion
    {
        [DataMember]
        [Display(Name = "Número Acreditación")]
        public int NUMERO_ACREDITACION { get; set; }

        [DataMember]
        [Display(Name = "Número Acreditación")]
        public string XNUMERO_ACREDITACION { get; set; }

        [DataMember]
        [Display(Name = "Número Acreditación")]
        public string DES_NUMERO_ACREDITACION { get; set; }

        [DataMember]
        [Display(Name = "Número Documento")]
        public string NUMERO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Fecha Acreditación")]
        public DateTime? FECHA_ACREDITACION { get; set; }

        [DataMember]
        [Display(Name = "Número de Reverso")]
        public string NUMERO_TARJETA { get; set; }

        [DataMember]
        [Display(Name = "Nota Examen")]
        public string NOTA_EXAMEN { get; set; }

        [DataMember]
        [Display(Name = "Fecha Examen")]
        public DateTime? FECHA_EXAMEN { get; set; }

        [DataMember]
        public int ID_OPERADOR_DRONES { get; set; }

        [DataMember]
        [Display(Name = "Seleccionar Operador")]
        public string XID_OPERADOR_DRONES { get; set; }

        [DataMember]
        [Display(Name = "Nombre Operador")]
        public string NOMBRE_OPERADOR { get; set; }

        [DataMember]
        [Display(Name = "Tipo Documento")]
        public string TIPO_DOCUMENTO { get; set; }

        [DataMember]
        [Display(Name = "Estado")]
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
