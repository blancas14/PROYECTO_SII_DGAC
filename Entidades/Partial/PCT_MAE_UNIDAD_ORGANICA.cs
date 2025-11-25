using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_MAE_UNIDAD_ORGANICA
    {
        public T_MAE_UNIDAD_ORGANICA()
        { }

        public T_MAE_UNIDAD_ORGANICA( IDataReader reader)
        {
            this.ID_UNIDAD_ORGANICA = Convert.ToInt32(reader["ID_UNIDAD_ORGANICA"].ToString());
            this.DESCRIPCION = reader["DESCRIPCION"].ToString().Trim();
            this.STR_ACORDEON = reader["STR_ACORDEON"].ToString().Trim();
            this.FLG_ACORDEON = (reader["FLG_ACORDEON"].ToString().Equals("1"))?true :false;
            this.ORDEN = reader["ORDEN"].ToString().Trim();
            this.ID_UNIDAD_ORIGEN = Convert.ToInt32(reader["ID_UNIDAD_ORIGEN"].ToString().Trim());
            this.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(reader["FLG_ESTADO"].ToString().Trim()));
        }

        [DataMember]
        [Display(Name = "Tipo de Documento:")]
        public string XID_UNIDAD_ORGANICA { get; set; }

        [DataMember]
        public string DESCRIPCION_ESTADO { get; set; }

        [DataMember]
        public string XID_UNIDAD_ORIGEN { get; set; }

        [DataMember]
        public string XID_UNIDAD_ACCION { get; set; }
    }
}
