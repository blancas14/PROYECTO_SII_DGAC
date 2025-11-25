using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_DIRECCION_LN
    {
        public List<T_GENM_DIRECCION> prd_pagina_Direccion(string Id_Persona)
        {
            return new T_GENM_DIRECCION_DA().prd_pagina_Direccion(Id_Persona);
        }
        public string prd_inserta_direccion(T_GENM_DIRECCION o_Genm_Direccion)
        {
            return new T_GENM_DIRECCION_DA().prd_inserta_Direccion(o_Genm_Direccion);
        }
        public bool prd_inserta_direccion_persona_natural(T_GENM_DIRECCION o_Genm_Direccion)
        {
            return new T_GENM_DIRECCION_DA().prd_inserta_direccion_persona_natural(o_Genm_Direccion);
        }
        public T_GENM_DIRECCION prd_detalle_direccion_pernat(T_GENM_DIRECCION o_Genm_Direccion)
        {
            return new T_GENM_DIRECCION_DA().prd_detalle_direccion_pernat(o_Genm_Direccion);
        }
        public bool prd_actualiza_direccion(T_GENM_DIRECCION o_Genm_Direccion)
        {
            return new T_GENM_DIRECCION_DA().prd_actualiza_Direccion(o_Genm_Direccion);
        }
        public bool prd_actualiza_direccion_persona_natural(T_GENM_DIRECCION o_Genm_Direccion)
        {
            return new T_GENM_DIRECCION_DA().prd_actualiza_direccion_persona_natural(o_Genm_Direccion);
        }

    }
}
