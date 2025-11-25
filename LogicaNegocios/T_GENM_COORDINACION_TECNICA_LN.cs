using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_COORDINACION_TECNICA_LN
    {
        public List<T_GENM_COORDINACION_TECNICA> prd_pagina_coordinacion_tecnica(string Filtro_Descripcion, string Filtro_Direccion, int NumPag, int CantRegxPag)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_pagina_coordinacion_tecnica(Filtro_Descripcion, Filtro_Direccion, NumPag, CantRegxPag);
        }
        public T_GENM_COORDINACION_TECNICA prd_detalle_coordinacion_tecnica(T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_detalle_coordinacion_tecnica(o_TGENM_COORDINACIONTECNICA);
        }
        public bool prd_inserta_coordinacion_tecnica(T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_inserta_coordinacion_tecnica(o_TGENM_COORDINACIONTECNICA);
        }
        public bool prd_actualiza_coordinacion_tecnica(T_GENM_COORDINACION_TECNICA o_TGENM_COORDINACIONTECNICA)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_actualiza_coordinacion_tecnica(o_TGENM_COORDINACIONTECNICA);
        }
        public List<T_GENM_GIRO> prd_select_giro(T_GENM_COORDINACION_TECNICA o_T_GENM_COORDINACION_TECNICA)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_select_giro(o_T_GENM_COORDINACION_TECNICA);
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion2()
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_select_coordinacion2();
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordi_in_giro(string ID_GIRO)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_select_coordi_in_giro(ID_GIRO);
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_lista_ct_rpt()
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_lista_ct_rpt();
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_get_anio_pv_ct(string In_Id_Ano)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_get_anio_pv_ct(In_Id_Ano);
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_lista_coordinacion(int Id_Anio, int Id_Direccion)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_lista_coordinacion(Id_Anio, Id_Direccion);
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_lista_coordinacion_oaci(int Id_Direccion)
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_lista_coordinacion_oaci(Id_Direccion);
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_select_ct_rai()
        {
            return new T_GENM_COORDINACION_TECNICA_DA().prd_select_ct_rai();
        }
    }
}
