using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_PROYECTO_CHIN_LN
    {
        public List<T_MAE_AERODROMO> prd_select_aerodromo(string ID_DEPARTAMENTO)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_select_aerodromo(ID_DEPARTAMENTO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_explotador_aerodromo(int ID_AERODROMO)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_select_explotador_aerodromo(ID_AERODROMO);
        }

        #region proyecto

        public List<T_GENM_PROYECTO_GANTT> prd_pagina_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_pagina_proyecto_gantt(oGenmProyectoGantt);
        }

        public T_GENM_PROYECTO_GANTT prd_obtener_proyecto_gantt(int ID_PROYECTO_GANTT)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_obtener_proyecto_gantt(ID_PROYECTO_GANTT);
        }

        public T_GENM_PROYECTO_INFRA_GANTT prd_obtener_proyecto_infra_gantt(int ID_PROYECTO_INFRA_GANTT)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_obtener_proyecto_infra_gantt(ID_PROYECTO_INFRA_GANTT);
        }

        public Dictionary<string, object> prd_inserta_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_proyecto_gantt(oGenmProyectoGantt);
        }

        public Dictionary<string, object> prd_inserta_proyecto_infra_gantt(T_GENM_PROYECTO_INFRA_GANTT oGenmProyectoInfraGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_proyecto_infra_gantt(oGenmProyectoInfraGantt);
        }

        public Dictionary<string, object> prd_modifica_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_modifica_proyecto_gantt(oGenmProyectoGantt);
        }

        public Dictionary<string, object> prd_modifica_proyecto_gantt(T_GENM_PROYECTO_INFRA_GANTT oGenmProyectoInfraGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_modifica_proyecto_infra_gantt(oGenmProyectoInfraGantt);
        }

        public Dictionary<string, object> prd_inserta_version_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_version_gantt(oGenmProyectoGantt);
        }

        public Dictionary<string, object> prd_check_version_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_check_version_gantt(oGenmProyectoGantt);
        }

        public Dictionary<string, object> prd_copiar_proyecto_gantt(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_copiar_proyecto_gantt(oGenmProyectoGantt);
        }

        #endregion

        public List<T_MAE_PRIORIDAD_GANTT> prd_select_prioridad_gantt()
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_select_prioridad_gantt();
        }

        #region prioridad

        public List<T_MAE_PRIORIDAD_GANTT> prd_pagina_prioridad_gantt(T_MAE_PRIORIDAD_GANTT objPrioridad)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_pagina_prioridad_gantt(objPrioridad);
        }

        public T_MAE_PRIORIDAD_GANTT prd_obtener_prioridad_gantt(int ID_PRIORIDAD_GANTT)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_obtener_prioridad_gantt(ID_PRIORIDAD_GANTT);
        }

        public Dictionary<string, object> prd_inserta_prioridad_gantt(T_MAE_PRIORIDAD_GANTT objPrioridad)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_prioridad_gantt(objPrioridad);
        }

        public Dictionary<string, object> prd_modifica_prioridad_gantt(T_MAE_PRIORIDAD_GANTT objPrioridad)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_modifica_prioridad_gantt(objPrioridad);
        }

        #endregion

        public List<T_GENM_ACTIVIDAD_GANTT> prd_select_actividad_gantt(int ID_PROYECTO_GANTT, int VERSION)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_select_actividad_gantt(ID_PROYECTO_GANTT, VERSION);
        }

        #region Update gantt tasks

        public Dictionary<string, object> prd_inserta_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt, XElement xEleRecurso)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_actividad_gantt(oGenmActividadGantt, xEleRecurso);
        }

        public Dictionary<string, object> prd_modifica_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt, XElement xEleRecurso)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_modifica_actividad_gantt(oGenmActividadGantt, xEleRecurso);
        }

        public Dictionary<string, object> prd_elimina_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_elimina_actividad_gantt(oGenmActividadGantt);
        }

        public Dictionary<string, object> prd_ordena_actividad_gantt(T_GENM_ACTIVIDAD_GANTT oGenmActividadGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_ordena_actividad_gantt(oGenmActividadGantt);
        }

        #endregion

        public List<T_GENM_ENLACE_GANTT> prd_select_enlace_gantt(int ID_PROYECTO_GANTT)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_select_enlace_gantt(ID_PROYECTO_GANTT);
        }

        #region Update gantt links

        public Dictionary<string, object> prd_inserta_enlace_gantt(T_GENM_ENLACE_GANTT oGenmEnlaceGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_enlace_gantt(oGenmEnlaceGantt);
        }

        public Dictionary<string, object> prd_modifica_enlace_gantt(T_GENM_ENLACE_GANTT oGenmEnlaceGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_modifica_enlace_gantt(oGenmEnlaceGantt);
        }

        public Dictionary<string, object> prd_elimina_enlace_gantt(T_GENM_ENLACE_GANTT oGenmEnlaceGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_elimina_enlace_gantt(oGenmEnlaceGantt);
        }

        #endregion

        public List<T_GENM_ARCHIVO_GANTT> prd_pagina_archivo_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_pagina_archivo_gantt(oGenmArchivoGantt);
        }

        #region files

        public Dictionary<string, object> prd_inserta_archivo_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_archivo_gantt(oGenmArchivoGantt);
        }

        public Dictionary<string, object> prd_elimina_archivo_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_elimina_archivo_gantt(oGenmArchivoGantt);
        }

        #endregion

        public List<T_GENM_RECURSO_GANTT> prd_select_recurso_gantt(int ID_PROYECTO_GANTT)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_select_recurso_gantt(ID_PROYECTO_GANTT);
        }

        #region recursos

        public List<T_GENM_RECURSO_GANTT> prd_pagina_recurso_gantt(T_GENM_RECURSO_GANTT oGenmRecursoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_pagina_recurso_gantt(oGenmRecursoGantt);
        }

        public Dictionary<string, object> prd_inserta_recurso_gantt(T_GENM_RECURSO_GANTT oGenmRecursoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_recurso_gantt(oGenmRecursoGantt);
        }

        public Dictionary<string, object> prd_elimina_recurso_gantt(T_GENM_RECURSO_GANTT oGenmRecursoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_elimina_recurso_gantt(oGenmRecursoGantt);
        }

        #endregion

        public List<T_GENM_LECCION_GANTT> prd_select_leccion_gantt(int ID_PROYECTO_GANTT)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_select_leccion_gantt(ID_PROYECTO_GANTT);
        }

        #region Lecciones Aprendidas

        public T_GENM_LECCION_GANTT prd_obtener_leccion_gantt(int ID_LECCION_GANTT)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_obtener_leccion_gantt(ID_LECCION_GANTT);
        }

        public Dictionary<string, object> prd_inserta_leccion_gantt(T_GENM_LECCION_GANTT oGenmLeccionGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_leccion_gantt(oGenmLeccionGantt);
        }

        public Dictionary<string, object> prd_modifica_leccion_gantt(T_GENM_LECCION_GANTT oGenmLeccionGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_modifica_leccion_gantt(oGenmLeccionGantt);
        }

        #endregion

        #region aerodromo
        public List<T_MAE_AERODROMO> PRD_SELECT_OACI_BY_DEP(string XDEPARTAMENTO)
        {
            return new T_GENM_PROYECTO_CHIN_DA().PRD_SELECT_OACI_BY_DEP(XDEPARTAMENTO);
        }
        #endregion

        #region AYUDA_MEMORIA
        public List<T_GENM_ARCHIVO_GANTT> prd_pagina_file_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_pagina_file_gantt(oGenmArchivoGantt);
        }
        public Dictionary<string, object> prd_elimina_file_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_elimina_file_gantt(oGenmArchivoGantt);
        }
        public Dictionary<string, object> prd_inserta_file_gantt(T_GENM_ARCHIVO_GANTT oGenmArchivoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_inserta_file_gantt(oGenmArchivoGantt);
        }
        #endregion
        #region REMOVE PROYECTO
        public Dictionary<string, object> prd_Remove_Proyecto(T_GENM_PROYECTO_GANTT oGenmProyectoGantt)
        {
            return new T_GENM_PROYECTO_CHIN_DA().prd_Remove_Proyecto(oGenmProyectoGantt);
        }
        #endregion
    }
}
