using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_POSICION_MOTOR_PA
    {
        public T_GEND_POSICION_MOTOR_PA() { }

        public T_GEND_POSICION_MOTOR_PA(IDataReader reader)
        {
            this.ID_POSICION_MOTOR_PA = Convert.ToInt32(reader["ID_POSICION_MOTOR_PA"].ToString());
            this.DESCRIPCION = reader["DESCRIPCION"].ToString().Trim();
        }

        [DataMember]
        public string XPOSICIONMOTORPA { get; set; }

        [DataMember]
        public string DESCRIPCION_POSICION { get; set; }
        
    }
}
