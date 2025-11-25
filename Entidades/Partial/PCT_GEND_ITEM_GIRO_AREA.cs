using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ITEM_GIRO_AREA 
    {
        public T_GEND_ITEM_GIRO_AREA()
        { }

        public T_GEND_ITEM_GIRO_AREA(IDataReader reader)
        {
            this.ID_ITEM_GIRO_AREA = Convert.ToInt32(reader["ID_ITEM_GIRO_AREA"].ToString());
            this.DESCRIPCION = reader["DESCRIPCION"].ToString().Trim();
            //this.STR_ACORDEON = reader["STR_ACORDEON"].ToString().Trim();
            //this.FLG_ACORDEON = (reader["FLG_ACORDEON"].ToString().Equals("1")) ? true : false;
            this.ORDEN = reader["ORDEN"].ToString().Trim();
            this.ID_ITEM_ORIGEN = Convert.ToInt32(reader["ID_ITEM_ORIGEN"].ToString().Trim());
            this.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(reader["FLG_ESTADO"].ToString().Trim()));
        }

        [DataMember]
        public string XID_ITEM_GIRO_AREA { get; set; }

        [DataMember]
        public string XID_GIRO_AREA_EVALUACION { get; set; }

        [DataMember]
        public string XID_ITEM_ORIGEN { get; set; }

        [DataMember]
        public string XID_AREA_EVALUACION { get; set; }

        [DataMember]
        public string DESC_AREA_EVALUACION { get; set; }

        [DataMember]
        public string DESC_ITEM { get; set; }
        
    }
}
