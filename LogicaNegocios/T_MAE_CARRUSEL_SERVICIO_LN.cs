using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CARRUSEL_SERVICIO_LN
    {
        public List<T_MAE_CARRUSEL_SERVICIO> prd_pag_Carrusel(int PAGE, int PAGESIZE, string DESCRIPCION)
        {
            return new T_MAE_CARRUSEL_SERVICIO_DA().prd_pag_Carrusel(PAGE, PAGESIZE, DESCRIPCION);
        }

        public Dictionary<string, object> prd_Inserta_Carrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO)
        {
            return new T_MAE_CARRUSEL_SERVICIO_DA().prd_Inserta_Carrusel(o_MAE_CARRUSEL_SERVICIO);
        }

        public Dictionary<string, object> prd_modificar_Carrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO)
        {
            return new T_MAE_CARRUSEL_SERVICIO_DA().prd_modificar_Carrusel(o_MAE_CARRUSEL_SERVICIO);
        }

        public T_MAE_CARRUSEL_SERVICIO prd_det_Carrusel(T_MAE_CARRUSEL_SERVICIO o_MAE_CARRUSEL_SERVICIO)
        {
            return new T_MAE_CARRUSEL_SERVICIO_DA().prd_det_Carrusel(o_MAE_CARRUSEL_SERVICIO);
        }


        
    }
}
