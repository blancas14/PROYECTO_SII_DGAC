using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_CARPETA_USOAP_LN
    {
        public List<T_MAE_CARPETA_USOAP> prd_lista_carpeta_dgac()
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_lista_carpeta_dgac();
        }

        public T_MAE_CARPETA_USOAP prd_det_dependencia(T_MAE_CARPETA_USOAP o_MAE_CARPETA_DGAC)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_det_dependencia(o_MAE_CARPETA_DGAC);
        }

        public Dictionary<string, object> prd_inserta_carpeta(T_MAE_CARPETA_USOAP o_TMAE_CARPETA_DGAC)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_inserta_carpeta(o_TMAE_CARPETA_DGAC);
        }

        public Dictionary<string, object> prd_actualiza_carpeta(T_MAE_CARPETA_USOAP o_TMAE_CARPETA_DGAC)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_actualiza_carpeta(o_TMAE_CARPETA_DGAC);
        }

        public bool prd_actualizar_movimiento_menu(string IN_ID_MENU_ORIGEN, string IN_ID_MENU_DESTINO,
            string IN_MODO, int IN_ID_USUARIO, DateTime IN_FECHA)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_actualizar_movimiento_menu(IN_ID_MENU_ORIGEN, IN_ID_MENU_DESTINO
                    , IN_MODO, IN_ID_USUARIO, IN_FECHA);
        }

        public List<T_GEND_CARPETA_COMPARTE_USO> prd_lista_carpeta_compartida(string Index)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_lista_carpeta_compartida(Index);
        }

        public List<BEPersonal> prd_lista_personal(string In_Criterio)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_lista_personal(In_Criterio);
        }

        public Dictionary<string, object> prd_inserta_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_inserta_carpeta_compartida(o_TGEND_CARPETA_COMPARTIDA);
        }

        public Dictionary<string, object> prd_update_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_update_carpeta_compartida(o_TGEND_CARPETA_COMPARTIDA);
        }

        public Dictionary<string, object> prd_delete_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_delete_carpeta_compartida(o_TGEND_CARPETA_COMPARTIDA);
        }

        public List<T_MAE_CARPETA_USOAP> prd_sel_carpeta_x_colaborador(int ID_PERSONA_NATURAL, int ID_DIRECTORIO)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_sel_carpeta_x_colaborador(ID_PERSONA_NATURAL, ID_DIRECTORIO);
        }

        public List<T_MAE_CARPETA_USOAP> prd_sel_carpeta_colaboradores(int ID_PERSONA_NATURAL, int ID_DIRECTORIO)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_sel_carpeta_colaboradores(ID_PERSONA_NATURAL, ID_DIRECTORIO);
        }

        public List<T_MAE_CARPETA_USOAP> prd_lista_carpetas()
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_lista_carpetas();
        }

        public Dictionary<string, object> prd_quitar_carpeta_compartida(T_GEND_CARPETA_COMPARTE_USO o_TGEND_CARPETA_COMPARTIDA)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_quitar_carpeta_compartida(o_TGEND_CARPETA_COMPARTIDA);
        }
        public Dictionary<string, object> prd_delete_carpeta(T_MAE_CARPETA_USOAP o_TMAE_CARPETA_DGAC)
        {
            return new T_MAE_CARPETA_USOAP_DA().prd_delete_carpeta(o_TMAE_CARPETA_DGAC);
        }
    }
}
