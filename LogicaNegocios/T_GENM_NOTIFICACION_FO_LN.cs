using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_NOTIFICACION_FO_LN
    {
        public List<T_GENM_NOTIFICACION_FO> prd_pag_notificacion_fo(int Id_Persona_Juridica, int Id_Tipo_Suceso, string Id_Numero, int Id_Anio, int NumPag, int CantRegxPag)
        {
            return new T_GENM_NOTIFICACION_FO_DA().prd_pag_notificacion_fo(Id_Persona_Juridica, Id_Tipo_Suceso, Id_Numero, Id_Anio, NumPag, CantRegxPag);
        }
        public T_GENM_NOTIFICACION_FO prd_detalle_notificacion_fo(string Index)
        {
            return new T_GENM_NOTIFICACION_FO_DA().prd_detalle_notificacion_fo(Index);
        }

    }
}
