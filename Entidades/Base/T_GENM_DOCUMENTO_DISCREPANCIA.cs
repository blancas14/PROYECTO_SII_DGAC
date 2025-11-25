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
    public partial class T_GENM_DOCUMENTO_DISCREPANCIA : BEPaginacion
    {
        [DataMember]
        public int ID_DOCUMENTO_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_TIPO_DOCU_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_TIPO_DOCUMENTO_DS { get; set; }

        [DataMember]
        public int ID_OFICIO_REFERENCIA { get; set; }

        [DataMember]
        public int ID_DISCREPANCIA { get; set; }

        [DataMember]
        public int ID_INSPECCION { get; set; }

        [DataMember]
        public int ID_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_TIPO_ACTIVIDAD_DS { get; set; }

        [DataMember]
        public int ID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public int? NRO_DOC { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public DateTime FEC_DOCUMENTO { get; set; }

        [DataMember]
        public DateTime FEC_EXTENSION { get; set; }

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
        public int ORDEN { get; set; }

        [DataMember]
        public List<T_MAE_TIPO_DOCUMENTO_DS> T_MAE_TIPO_DOCUMENTO_DS { get; set; }

    }
}

