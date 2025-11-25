using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LogicaNegocios
{
    public class T_MAE_ESTADO_AUTO_CERT_LN
    {
        public List<T_MAE_ESTADO_AUTO_CERT> prd_select_estado_autorizacion(string tipo)
        {
            return new T_MAE_ESTADO_AUTO_CERT_DA().prd_select_estado_autorizacion(tipo);
        }

        public List<T_MAE_ESTADO_AUTO_CERT> prd_pagina_estado_auto_cert(string DESCRIPCION)
        {
            return new T_MAE_ESTADO_AUTO_CERT_DA().prd_pagina_estado_auto_cert(DESCRIPCION);
        }

        public T_MAE_ESTADO_AUTO_CERT prd_get_estado_auto_cert(int ID_ESTADO_AUTO_CERT)
        {
            return new T_MAE_ESTADO_AUTO_CERT_DA().prd_get_estado_auto_cert(ID_ESTADO_AUTO_CERT);
        }

        public Dictionary<string, object> prd_create_estado_auto_cert(T_MAE_ESTADO_AUTO_CERT o_EstadoAutoCert)
        {
            return new T_MAE_ESTADO_AUTO_CERT_DA().prd_create_estado_auto_cert(o_EstadoAutoCert);
        }

        public Dictionary<string, object> prd_update_estado_auto_cert(T_MAE_ESTADO_AUTO_CERT o_EstadoAutoCert)
        {
            return new T_MAE_ESTADO_AUTO_CERT_DA().prd_update_estado_auto_cert(o_EstadoAutoCert);
        }
    }
}
