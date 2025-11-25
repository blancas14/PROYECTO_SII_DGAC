using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_AUX_CONFIGURACION_CERTI_OFI_LN
    {
        public List<T_AUX_CONFIGURACION_CERTI_OFI> prd_search_configuracion_certi_ofi(int NumPag, int CantRegxPag)
        {
            return new T_AUX_CONFIGURACION_CERTI_OFI_DA().prd_search_configuracion_certi_ofi(NumPag, CantRegxPag);
        }

        public T_AUX_CONFIGURACION_CERTI_OFI prd_get_configuracion_certi_ofi(string XID_CONFIGURACION_CERTI_OFI)
        {
            return new T_AUX_CONFIGURACION_CERTI_OFI_DA().prd_get_configuracion_certi_ofi(XID_CONFIGURACION_CERTI_OFI);
        }

        public Dictionary<string, object> prd_update_configuracion_certi_ofi(T_AUX_CONFIGURACION_CERTI_OFI oGenmCertificacionOficiales)
        {
            return new T_AUX_CONFIGURACION_CERTI_OFI_DA().prd_update_configuracion_certi_ofi(oGenmCertificacionOficiales);
        }

        public List<T_AUX_CONFIGURACION_CERTI_OFI> prd_select_configuracion_certi_ofi()
        {
            return new T_AUX_CONFIGURACION_CERTI_OFI_DA().prd_select_configuracion_certi_ofi();
        }
    }
}
