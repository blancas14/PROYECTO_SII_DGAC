using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_ACCIDENTES_AEREO_PA_LN
    {
        public List<T_GEND_ACCIDENTES_AEREO_PA> Prd_SelPag_Accidentes_Aeronave(string xid_aeronave_pa, string contregistro, int NumPag = 0, int CantRegxPag = 10)
        {
            return new T_GEND_ACCIDENTES_AEREO_PA_DA().Prd_SelPag_Accidentes_Aeronave(xid_aeronave_pa, contregistro, NumPag, CantRegxPag);
        }

        public T_GEND_ACCIDENTES_AEREO_PA prd_Cabecera_Accidente(string xbandeja, string xid_aeronave_pa, string contregistro)
        {
            return new T_GEND_ACCIDENTES_AEREO_PA_DA().prd_Cabecera_Accidente(xbandeja, xid_aeronave_pa, contregistro);
        }

        public Dictionary<string, object> prd_inserta_AccidenteAereo(T_GEND_ACCIDENTES_AEREO_PA objAcidentesAereo)
        {
            return new T_GEND_ACCIDENTES_AEREO_PA_DA().prd_inserta_AccidenteAereo(objAcidentesAereo);
        }

        public T_GEND_ACCIDENTES_AEREO_PA prd_detalle_Accidente(T_GEND_ACCIDENTES_AEREO_PA objAcidentesAereo)
        {
            return new T_GEND_ACCIDENTES_AEREO_PA_DA().prd_detalle_Accidente(objAcidentesAereo);
        }

        public Dictionary<string, object> prd_actualizar_AccidenteAereo(T_GEND_ACCIDENTES_AEREO_PA objAcidentesAereo)
        {
            return new T_GEND_ACCIDENTES_AEREO_PA_DA().prd_actualizar_AccidenteAereo(objAcidentesAereo);
        }

    }
}
