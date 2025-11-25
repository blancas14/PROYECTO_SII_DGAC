using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_TIPO_CONTRATO_LN
    {
        public List<T_MAE_TIPO_CONTRATO> prd_lista_tipo_contrato()
        {
            return new T_MAE_TIPO_CONTRATO_DA().prd_lista_tipo_contrato();
        }
        public List<T_MAE_TIPO_CONTRATO> prd_pagina_tipo_contrato(string In_Descripcion, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_MAE_TIPO_CONTRATO_DA().prd_pagina_tipo_contrato(In_Descripcion, NumPag, CantRegxPag);
        }
        public T_MAE_TIPO_CONTRATO prd_detalle_tipo_contrato(T_MAE_TIPO_CONTRATO o_MAE_INSTRUCCION)
        {
            return new T_MAE_TIPO_CONTRATO_DA().prd_detalle_tipo_contrato(o_MAE_INSTRUCCION);
        }
        public Dictionary<string, object> prd_inserta_tipo_contrato(T_MAE_TIPO_CONTRATO o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_TIPO_CONTRATO_DA().prd_inserta_tipo_contrato(o_MAE_ESFERA_INSTRUCCION);
        }
        public Dictionary<string, object> prd_update_tipo_contrato(T_MAE_TIPO_CONTRATO o_MAE_ESFERA_INSTRUCCION)
        {
            return new T_MAE_TIPO_CONTRATO_DA().prd_update_tipo_contrato(o_MAE_ESFERA_INSTRUCCION);
        }

        public List<T_MAE_TIPO_CONTRATO> PRD_GET_CONTRATO_BY_CLABORAL(string XID_CONDICION_LABORAL)
        {
            return new T_MAE_TIPO_CONTRATO_DA().PRD_GET_CONTRATO_BY_CLABORAL(XID_CONDICION_LABORAL);
        }

    }
}
