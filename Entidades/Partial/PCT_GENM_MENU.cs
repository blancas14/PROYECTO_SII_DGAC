using Entidades.Helpers;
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
    public partial class T_GENM_MENU
    {
        public T_GENM_MENU()
        {
            XIDS_MENU_ORIGEN = new List<string>();
            XIDS_MENU_DESTINO = new List<string>();
        }

        public T_GENM_MENU(IDataReader reader)
        {
            this.ID_MENU = Convert.ToInt32(reader["ID_MENU"].ToString());
            this.DESCRIPCION = reader["DESCRIPCION"].ToString().Trim();
            this.ORDEN = Convert.ToInt32(reader["ORDEN"].ToString().Trim());
            this.URL = reader["URL"].ToString().Trim();
            this.RUTA_MENU = reader["RUTA_MENU"].ToString().Trim();
            this.ID_MENU_ORIGEN = Convert.ToInt32(reader["ID_MENU_ORIGEN"].ToString());
            this.FLG_ESTADO = Convert.ToBoolean(Convert.ToInt16(reader["FLG_ESTADO"].ToString().Trim()));
            this.FLG_EXTERNO = Convert.ToBoolean(Convert.ToInt16(reader["FLG_EXTERNO"].ToString().Trim()));
        }

        [DataMember]
        public string Controladora { get; set; }

        [DataMember]
        public string Accion { get; set; }

        [DataMember]
        public string Area { get; set; }

        #region V2
        [DataMember]
        public string XID_MENU { get; set; }

        [DataMember]
        public string XID_MENU_ORIGEN { get; set; }

        [DataMember]
        public List<string> XIDS_MENU_ORIGEN { get; set; }

        [DataMember]
        public List<string> XIDS_MENU_DESTINO { get; set; }

        [DataMember]
        public string dropPosition { get; set; }
        #endregion
    }
}
