using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_CARPETA_AMBIENTAL
    {
        public T_MAE_CARPETA_AMBIENTAL()
        { }

        public T_MAE_CARPETA_AMBIENTAL(IDataReader reader)
        {
            this.ID_CARPETA_DGAC = Convert.ToInt32(reader["ID_CARPETA_AMBIENTAL"].ToString());
            this.DESCRIPCION = reader["DESCRIPCION"].ToString().Trim();
            this.ORDEN = reader["ORDEN"].ToString().Trim();
            this.ID_CARPETA_ORIGEN = Convert.ToInt32(reader["ID_CARPETA_ORIGEN"].ToString().Trim());
            this.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(reader["FLG_ESTADO"].ToString().Trim()));
        }

        [DataMember]
        public string XID_CARPETA_DGAC { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string XID_CARPETA_ORIGEN { get; set; }

        [DataMember]
        public int ID_PERSONA_NATURAL { get; set; }

        [DataMember]
        public bool SELECTED { get; set; }

    }
}
