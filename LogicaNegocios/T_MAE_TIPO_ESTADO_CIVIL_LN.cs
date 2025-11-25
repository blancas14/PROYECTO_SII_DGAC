using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_ESTADO_CIVIL_LN
    {
        public List<T_MAE_TIPO_ESTADO_CIVIL> prd_pagina_tipo_estado_civil(string Filtro, int NumPag, int CantRegxPag)
        {
            return new T_MAE_TIPO_ESTADO_CIVIL_DA().prd_pagina_tipo_estado_civil(Filtro, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_ESTADO_CIVIL prd_detalle_tipo_estado_civil(T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL)
        {
            return new T_MAE_TIPO_ESTADO_CIVIL_DA().prd_detalle_tipo_estado_civil(o_TMAE_TIPOESTADOCIVIL);
        }
        public Dictionary<string, object> prd_inserta_tipo_estado_civil(T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL)
        {
            return new T_MAE_TIPO_ESTADO_CIVIL_DA().prd_inserta_tipo_estado_civil(o_TMAE_TIPOESTADOCIVIL);
        }
        public Dictionary<string, object> prd_actualiza_tipo_estado_civil(T_MAE_TIPO_ESTADO_CIVIL o_TMAE_TIPOESTADOCIVIL)
        {
            return new T_MAE_TIPO_ESTADO_CIVIL_DA().prd_actualiza_tipo_estado_civil(o_TMAE_TIPOESTADOCIVIL);
        }
    }
}
