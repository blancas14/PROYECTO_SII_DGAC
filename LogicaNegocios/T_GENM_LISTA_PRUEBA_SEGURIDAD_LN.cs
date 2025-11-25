using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_LISTA_PRUEBA_SEGURIDAD_LN
    {
        public List<T_GENM_LISTA_PRUEBA_SEGURIDAD> prd_pag_lista_verificacion(string DESCRIPCION, int In_Id_CT, int page = 1, int pageSize = 10)
        {
            return new T_GENM_LISTA_PRUEBA_SEGURIDAD_DA().prd_pag_lista_ps(DESCRIPCION, In_Id_CT, page, pageSize);
        }
        public T_GENM_LISTA_PRUEBA_SEGURIDAD prd_detalle_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS, int Id_Coordinacion_Tecnica)
        {
            return new T_GENM_LISTA_PRUEBA_SEGURIDAD_DA().prd_detalle_lista_ps(o_ListaPS, Id_Coordinacion_Tecnica);
        }
        public Dictionary<string, object> prd_inserta_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            return new T_GENM_LISTA_PRUEBA_SEGURIDAD_DA().prd_inserta_lista_ps(o_ListaPS);
        }
        public Dictionary<string, object> prd_update_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            return new T_GENM_LISTA_PRUEBA_SEGURIDAD_DA().prd_update_lista_ps(o_ListaPS);
        }
        public T_GENM_LISTA_PRUEBA_SEGURIDAD prd_get_filtro_x_giro(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            return new T_GENM_LISTA_PRUEBA_SEGURIDAD_DA().prd_get_filtro_x_giro(o_ListaPS);
        }
        public Dictionary<string, object> prd_inserta_revision_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            return new T_GENM_LISTA_PRUEBA_SEGURIDAD_DA().prd_inserta_revision_ps(o_ListaPS);
        }
        public T_GENM_LISTA_PRUEBA_SEGURIDAD prd_get_lista_ps(T_GENM_LISTA_PRUEBA_SEGURIDAD o_ListaPS)
        {
            return new T_GENM_LISTA_PRUEBA_SEGURIDAD_DA().prd_get_lista_ps(o_ListaPS);
        }
    }
}
