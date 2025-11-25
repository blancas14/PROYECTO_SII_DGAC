using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_VUELO_PERTUBADOR
    {
        public T_GENM_VUELO_PERTUBADOR()
        {
        }

        [DataMember]
        public string XID_VUELO_PERTUBADOR { get; set; }

        [DataMember]
        public string XID_PERSONA_JURIDICA { get; set; }

        [DataMember]
        public bool FLG_EMPRESA { get; set; }

        [DataMember]
        public string XFECHA_INCIDENTE { get; set; }

        [DataMember]
        public string NOMBRE_PASAJERO { get; set; }

        [DataMember]
        public bool FLG_VUELO { get; set; }

        [DataMember]
        public string DESC_CIUDAD_ORIGEN { get; set; }

        [DataMember]
        public string DESC_CIUDAD_DESTINO { get; set; }

        [DataMember]
        public string DESC_TIPIFICACION { get; set; }

        [DataMember]
        public string XID_TIPIFICA { get; set; }

        [DataMember]
        public string OTRO_CAMPO { get; set; }

        [DataMember]
        public string DESC_ACCION { get; set; }

        [DataMember]
        public string OTRA_TIPIFICACION { get; set; }

        [DataMember]
        public string OTRA_ACCION { get; set; }

        [DataMember]
        public List<T_GENM_VUELO_PERTUBADOR> l_T_GENM_VUELO_PERTUBADOR { get; set; }

        [DataMember]
        public List<int> l_T_Genm_Persona_Juridica_Idx { get; set; }
    }
}
