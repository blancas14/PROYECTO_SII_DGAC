using Entidades.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    public partial class T_GENM_PERFIL
    {
        public T_GENM_PERFIL()
        {
            XIDS_MENU = new List<string>();
            List_Menu = new List<T_GENM_MENU> ();
            List_Perfil_Url = new List<T_GEND_PERFIL_URL> ();
        }

        [DataMember]
        public string XPERFIL { get; set; }

        [DataMember]
        public string XMENU_PERFIL { get; set; }

        [DataMember]
        public string XMENU { get; set; }

        [DataMember]
        public int ID_MENU_PERFIL { get; set; }
       
        [DataMember]
        public int ID_MENU { get; set; }

        #region V2
        [DataMember]
        public string XID_PERFIL { get; set; }

        [DataMember]
        public List<string> XIDS_MENU { get; set; }

        [DataMember]
        public List<T_GENM_MENU> List_Menu { get; set; }

        [DataMember]
        public List<T_GEND_PERFIL_URL> List_Perfil_Url { get; set; }
        #endregion
    }
}
