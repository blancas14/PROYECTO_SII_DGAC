using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DIRECCION_MTC_LN
    {
        public List<T_GENM_DIRECCION_MTC> prd_pagina_direccion_mtc(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_GENM_DIRECCION_MTC_DA().prd_pagina_direccion_mtc(Filtro, NumPag, CantRegxPag);
        }
        public List<T_GENM_DIRECCION_MTC> prd_select_direccion_mtc()
        {
            return new T_GENM_DIRECCION_MTC_DA().prd_select_direccion_mtc();
        }
        public T_GENM_DIRECCION_MTC prd_detalle_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            return new T_GENM_DIRECCION_MTC_DA().prd_detalle_direccion_mtc(o_TGENM_DIRECCIONMTC);
        }
        public Dictionary<string, object> prd_inserta_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            return new T_GENM_DIRECCION_MTC_DA().prd_inserta_direccion_mtc(o_TGENM_DIRECCIONMTC);
        }
        public Dictionary<string, object> prd_actualiza_direccion_mtc(T_GENM_DIRECCION_MTC o_TGENM_DIRECCIONMTC)
        {
            return new T_GENM_DIRECCION_MTC_DA().prd_actualiza_direccion_mtc(o_TGENM_DIRECCIONMTC);
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion_tecnica(T_GENM_DIRECCION_MTC o_T_GENM_DIRECCION_MTC)
        {
            return new T_GENM_DIRECCION_MTC_DA().prd_select_coordinacion_tecnica(o_T_GENM_DIRECCION_MTC);
        }

        public List<T_GENM_DIRECCION_MTC> PRD_PAG_DIRECCION_BY_SEDE(string XID_SEDE)
        {
            return new T_GENM_DIRECCION_MTC_DA().PRD_PAG_DIRECCION_BY_SEDE(XID_SEDE);
        }
        public List<T_GENM_DIRECCION_MTC> prd_lista_direccion_oaci()
        {
            return new T_GENM_DIRECCION_MTC_DA().prd_lista_direccion_oaci();
        }
    }
}
