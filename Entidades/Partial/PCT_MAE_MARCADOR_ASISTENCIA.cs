using Entidades.Base;
using System.Runtime.Serialization;

namespace Entidades
{
    public partial class T_MAE_MARCADOR_ASISTENCIA
    {
        public T_MAE_MARCADOR_ASISTENCIA()
        {
            o_BeDevice = new BEDevice();
        }

        [DataMember]
        public string XID_MARCADOR_ASISTENCIA { get; set; }

        [DataMember]
        public BEDevice o_BeDevice { get; set; }
    }
}
