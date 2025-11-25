using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Entidades.Base;


namespace Entidades
{
    public partial class T_GEND_CALENDARIO_ALERTA_JIAC : BEPaginacion
    {
        [DataMember]
        public int ID_CALENDARIO_ALERTA { get; set; }

        [DataMember]
        public int ID_ALERTA { get; set; }

        [DataMember]
        public int ID_INFRACCION { get; set; }

        [DataMember]
        public bool FLG_ALERTA { get; set; }

        [DataMember]
        [Display(Name = "Color :")]
        public string COLOR { get; set; }

        [DataMember]
        public DateTime FEC_DESDE { get; set; }

        [DataMember]
        public DateTime FEC_HASTA { get; set; }

        [DataMember]
        [Display(Name = "Título :")]
        public string TITULO { get; set; }

        [DataMember]
        [Display(Name = "Descripción :")]
        public string OBSERVACION { get; set; }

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

        public string id { get; set; }
        public string title { get; set; }
        public string start { get; set; }
        public string color { get; set; }
        public string description { get; set; }
        public string end { get; set; }
        public string data_toogle { get; set; }

    }
}
