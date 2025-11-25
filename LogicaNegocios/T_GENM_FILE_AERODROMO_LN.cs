using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_FILE_AERODROMO_LN
    {
        public List<T_GENM_FILE_AERODROMO> prd_pag_Carrusel(int PAGE, int PAGESIZE, string XID_AERODROMO,string TIPO_FILE)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_pag_Carrusel(PAGE, PAGESIZE, XID_AERODROMO, TIPO_FILE);
        }
        public Dictionary<string, object> prd_Inserta_Carrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_Inserta_Carrusel(o_GENM_FILE_AERODROMO);
        }
        public Dictionary<string, object> prd_modificar_Carrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_modificar_Carrusel(o_GENM_FILE_AERODROMO);
        }
        public T_GENM_FILE_AERODROMO prd_det_Carrusel(T_GENM_FILE_AERODROMO o_GENM_FILE_AERODROMO)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_det_Carrusel(o_GENM_FILE_AERODROMO);
        }
        public T_GENM_FILE_AERODROMO prd_detalle_Documento(string XID_FILE_AERODROMO)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_detalle_Documento(XID_FILE_AERODROMO);
        }
        public Dictionary<string, object> prd_InsertAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_InsertAyudaVisual(o_GENM_TIPO_SERVICIO_AYUDA);
        }
        public Dictionary<string, object> prd_UpdateAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_UpdateAyudaVisual(o_GENM_TIPO_SERVICIO_AYUDA);
        }
        public T_GENM_TIPO_SERVICIO_AYUDA prd_MselectAyudaVisual(T_GENM_TIPO_SERVICIO_AYUDA o_GENM_TIPO_SERVICIO_AYUDA)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_MselectAyudaVisual(o_GENM_TIPO_SERVICIO_AYUDA);
        }

        public List<T_GENM_TIPO_SERVICIO_AYUDA> prd_ListaAyudaVisual(int PAGE, int PAGESIZE, string XID_AERODROMO, string TIPO_FILE)
        {
            return new T_GENM_FILE_AERODROMO_DA().prd_ListaAyudaVisual(PAGE, PAGESIZE, XID_AERODROMO, TIPO_FILE);
        }
    }
}
