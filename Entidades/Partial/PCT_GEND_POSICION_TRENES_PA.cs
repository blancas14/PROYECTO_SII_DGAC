using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_POSICION_TRENES_PA
    {
        public T_GEND_POSICION_TRENES_PA() { }

        public T_GEND_POSICION_TRENES_PA(IDataReader reader)
        {
            this.ID_POSICION_TRENES_PA = Convert.ToInt32(reader["ID_POSICION_TRENES_PA"].ToString());
            this.DESCRIPCION = reader["DESCRIPCION"].ToString().Trim();
        }

        [DataMember]
        public string XPOSICIONTRENESPA { get; set; }
    }
}
