using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GEND_ASIG_INSPECTOR_PA
    {
        public T_GEND_ASIG_INSPECTOR_PA()
        { }

        public T_GEND_ASIG_INSPECTOR_PA(IDataReader reader)
        {
            this.ID_ASIG_INSPECTOR_PA = Convert.ToInt32(reader["ID_ASIG_INSPECTOR_PA"].ToString());
            this.ID_INSPECTOR = Convert.ToInt32(reader["ID_INSPECTOR"].ToString());
            this.ID_ASIG_INSPECCION_PA = Convert.ToInt32(reader["ID_ASIG_INSPECCION_PA"].ToString());
            this.FLG_ESTADO = Convert.ToBoolean(reader["FLG_ESTADO"]);
        }

        [DataMember]
        public string XIDASIGINSPECTORPA { get; set; }

        [DataMember]
        public string XIDASIGINSPECCIONPA { get; set; }
        
        [DataMember]
        public string XIDINSPECTOR { get; set; }

        [DataMember]
        public string XNOMBRES { get; set; }

        [DataMember]
        public int ID_USUARIO { get; set; }
        
    }
}
