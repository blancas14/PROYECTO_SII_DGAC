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
    public partial class T_GEND_ACCION_CONTROL_DGAC: BEPaginacion
    {
        [DataMember]
        public int ID_DACCION_CONTROL { get; set; }

        [DataMember]
        public int ID_ACCION_CONTROL { get; set; }

        [DataMember]
        public string TITULO { get; set; }

        [DataMember]
        public string DESCRIPCION { get; set; }

        [DataMember]
        public string CANT_DIAS { get; set; }

        [DataMember]
        public bool FLG_TIPO { get; set; }

        [DataMember]
        public string COLOR { get; set; }

        [DataMember]
        public bool FLG_CALENDARIO { get; set; }

        [DataMember]
        public bool FLG_CORREO { get; set; }

        [DataMember]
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
