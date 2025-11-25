using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_BANCO_PREG_COMLING_PVE
    {
        public T_GENM_BANCO_PREG_COMLING_PVE()
        {
            XML_OPCION_01 = new BEXmlOption();
            XML_OPCION_02 = new BEXmlOption();
            XML_OPCION_03 = new BEXmlOption();
            XML_OPCION_04 = new BEXmlOption();
        }

        [DataMember]
        public string XID_BANCO_PREG_COMLING_PVE { get; set; }

        [DataMember]
        public string AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public bool FLG_AUDIO_ENUNCIADO { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_01 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_02 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_03 { get; set; }

        [DataMember]
        public BEXmlOption XML_OPCION_04 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_1 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_2 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_3 { get; set; }

        [DataMember]
        public bool FLG_RPTA_CORRECTA_4 { get; set; }
    }
}
