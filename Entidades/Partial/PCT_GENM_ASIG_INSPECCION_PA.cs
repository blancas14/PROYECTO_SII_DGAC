using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_ASIG_INSPECCION_PA
    {
        public T_GENM_ASIG_INSPECCION_PA()
        { }

       /* public T_GENM_ASIG_INSPECCION_PA(IDataReader reader)
        {
            this.ID_ASIG_INSPECCION_PA = Convert.ToInt32(reader["ID_ASIG_INSPECCION_PA"].ToString());
            this.ID_AERONAVE_PA = Convert.ToInt32(reader["ID_AERONAVE_PA"].ToString());
            this.FECHA_ASIGNACION = Convert.ToDateTime(reader["FECHA_INSCRIPCION"]);
            this.OBSERVACION = reader["OBSERVACION"].ToString();
            this.FLG_ESTADO = Convert.ToBoolean(reader["FLG_ESTADO"]);
        }
        */

        [DataMember]
        public string XIDASIGINSPECCIONPA { get; set; }

        [DataMember]
        public string XIDINSPECTOR { get; set; }

        [DataMember]
        public string XIDAERONAVEPA { get; set; }

        [DataMember]
        public string XCONTREGISTRO { get; set; }
        
    }
}
