using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_CONSOLIDADO_PI_LN
    {
        public List<T_GENM_CONSOLIDADO_PI> prd_select_proyecto_infra()
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_proyecto_infra();
        }

        public List<T_GENM_USUARIO> prd_select_registradores()
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_registradores();
        }

        public List<T_GENM_TRABAJADOR> prd_select_responsables()
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_responsables();
        }

        public List<T_GENM_TRABAJADOR> prd_select_evaluadores()
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_evaluadores();
        }

        public List<T_MAE_AERODROMO> prd_select_aerodromo(string ID_DEPARTAMENTO)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_aerodromo(ID_DEPARTAMENTO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_explotador_aerodromo(int ID_AERODROMO)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_explotador_aerodromo(ID_AERODROMO);
        }

        public List<T_GENM_CONSOLIDADO_PI> prd_consolidado_proyecto_infra(string ids)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_consolidado_proyecto_infra(ids);
        }

        public List<T_GENM_CONSOLIDADO_PI> prd_pagina_proyecto_infra(T_GENM_CONSOLIDADO_PI sConsolidadoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_pagina_proyecto_infra(sConsolidadoPI);
        }

        public List<T_GENM_CONSOLIDADO_PI> prd_pagina_proyecto_infra_admin(T_GENM_CONSOLIDADO_PI sConsolidadoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_pagina_proyecto_infra_admin(sConsolidadoPI);
        }

        public T_GENM_CONSOLIDADO_PI prd_obtener_proyecto_infra(int ID_CONSOLIDADO_PI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_obtener_proyecto_infra(ID_CONSOLIDADO_PI);
        }

        public Dictionary<string, object> prd_inserta_proyecto_infra(T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_inserta_proyecto_infra(oGenmConsolidadoPI);
        }

        public Dictionary<string, object> prd_modificar_proyecto_infra(T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_modificar_proyecto_infra(oGenmConsolidadoPI);
        }

        public List<T_GENM_ARCHIVO_PI> prd_pagina_consolidado_archivos_pi(T_GENM_ARCHIVO_PI sArchivoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_pagina_consolidado_archivos_pi(sArchivoPI);
        }

        public List<T_GENM_ARCHIVO_PI> prd_pagina_actividad_archivos_pi(T_GENM_ARCHIVO_PI sArchivoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_pagina_actividad_archivos_pi(sArchivoPI);
        }

        public List<T_GENM_ARCHIVO_PI> prd_pagina_archivo_versiones_pi(T_GENM_ARCHIVO_PI sArchivoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_pagina_archivo_versiones_pi(sArchivoPI);
        }

        public List<T_GENM_TRABAJADOR> prd_select_trabajador()
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_trabajador();
        }

        public Dictionary<string, object> prd_inserta_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_inserta_archivo_pi(oGenmArchivoPI);
        }

        public T_GENM_ARCHIVO_PI prd_obtener_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_obtener_archivo_pi(oGenmArchivoPI);
        }

        public Dictionary<string, object> prd_modificar_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_modificar_archivo_pi(oGenmArchivoPI);
        }

        public Dictionary<string, object> prd_eliminar_archivo_pi(T_GENM_ARCHIVO_PI oGenmArchivoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_eliminar_archivo_pi(oGenmArchivoPI);
        }

        public List<T_GEND_PARTICIPANTE_PI> prd_select_participante_pi(int ID_CONSOLIDADO_PI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_participante_pi(ID_CONSOLIDADO_PI);
        }

        public List<T_GENM_ACTIVIDAD_PI> prd_select_actividad_pi(int ID_CONSOLIDADO_PI, int VERSION)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_actividad_pi(ID_CONSOLIDADO_PI, VERSION);
        }

        public List<int> prd_select_versiones_pi(int ID_CONSOLIDADO_PI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_select_versiones_pi(ID_CONSOLIDADO_PI);
        }

        public Dictionary<string, object> prd_eliminar_actividad_pi(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_eliminar_actividad_pi(oGenmActividadPI);
        }

        public Dictionary<string, object> prd_save_version_pi(T_GENM_CONSOLIDADO_PI oGenmConsolidadoPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_save_version_pi(oGenmConsolidadoPI);
        }

        public T_GENM_ACTIVIDAD_PI prd_obtener_actividad_pi(int ID_ACTIVIDAD_PI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_obtener_actividad_pi(ID_ACTIVIDAD_PI);
        }

        public Dictionary<string, object> prd_inserta_actividad_pi(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_inserta_actividad_pi(oGenmActividadPI);
        }

        public Dictionary<string, object> prd_modificar_actividad_pi(T_GENM_ACTIVIDAD_PI oGenmActividadPI)
        {
            return new T_GENM_CONSOLIDADO_PI_DA().prd_modificar_actividad_pi(oGenmActividadPI);
        }
    }
}
