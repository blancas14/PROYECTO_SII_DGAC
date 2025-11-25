using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_PROYECTO_CTNED_LN
    {
        public List<T_MAE_AERODROMO> prd_select_aerodromo(string ID_DEPARTAMENTO)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_select_aerodromo(ID_DEPARTAMENTO);
        }

        public List<T_GENM_PERSONA_JURIDICA> prd_select_explotador_aerodromo(int ID_AERODROMO)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_select_explotador_aerodromo(ID_AERODROMO);
        }

        #region proyecto

        public List<T_GENM_PROYECTO_CTNED> prd_pagina_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_pagina_proyecto_ctned(oGenmProyectoCtned);
        }

        public T_GENM_PROYECTO_CTNED prd_obtener_proyecto_ctned(int ID_PROYECTO_CTNED)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_obtener_proyecto_ctned(ID_PROYECTO_CTNED);
        }

        public Dictionary<string, object> prd_inserta_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_proyecto_ctned(oGenmProyectoCtned);
        }

        public Dictionary<string, object> prd_modifica_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_modifica_proyecto_ctned(oGenmProyectoCtned);
        }

        public Dictionary<string, object> prd_inserta_version_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_version_ctned(oGenmProyectoCtned);
        }

        public Dictionary<string, object> prd_check_version_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_check_version_ctned(oGenmProyectoCtned);
        }

        public Dictionary<string, object> prd_copiar_proyecto_ctned(T_GENM_PROYECTO_CTNED oGenmProyectoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_copiar_proyecto_ctned(oGenmProyectoCtned);
        }

        #endregion

        public List<T_MAE_PRIORIDAD_CTNED> prd_select_prioridad_ctned()
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_select_prioridad_ctned();
        }

        #region prioridad

        public List<T_MAE_PRIORIDAD_CTNED> prd_pagina_prioridad_ctned(T_MAE_PRIORIDAD_CTNED objPrioridad)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_pagina_prioridad_ctned(objPrioridad);
        }

        public T_MAE_PRIORIDAD_CTNED prd_obtener_prioridad_ctned(int ID_PRIORIDAD_CTNED) 
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_obtener_prioridad_ctned(ID_PRIORIDAD_CTNED);
        }

        public Dictionary<string, object> prd_inserta_prioridad_ctned(T_MAE_PRIORIDAD_CTNED objPrioridad)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_prioridad_ctned(objPrioridad);
        }

        public Dictionary<string, object> prd_modifica_prioridad_ctned(T_MAE_PRIORIDAD_CTNED objPrioridad)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_modifica_prioridad_ctned(objPrioridad);
        }

        #endregion

        public List<T_GENM_ACTIVIDAD_CTNED> prd_select_actividad_ctned(int ID_PROYECTO_CTNED, int VERSION)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_select_actividad_ctned(ID_PROYECTO_CTNED, VERSION);
        }

        #region Update ctned tasks

        public Dictionary<string, object> prd_inserta_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_actividad_ctned(oGenmActividadCtned);
        }

        public Dictionary<string, object> prd_modifica_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_modifica_actividad_ctned(oGenmActividadCtned);
        }

        public Dictionary<string, object> prd_elimina_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_elimina_actividad_ctned(oGenmActividadCtned);
        }

        public Dictionary<string, object> prd_ordena_actividad_ctned(T_GENM_ACTIVIDAD_CTNED oGenmActividadCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_ordena_actividad_ctned(oGenmActividadCtned);
        }

        #endregion

        public List<T_GENM_ENLACE_CTNED> prd_select_enlace_ctned(int ID_PROYECTO_CTNED)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_select_enlace_ctned(ID_PROYECTO_CTNED);
        }

        #region Update ctned links

        public Dictionary<string, object> prd_inserta_enlace_ctned(T_GENM_ENLACE_CTNED oGenmEnlaceCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_enlace_ctned(oGenmEnlaceCtned);
        }

        public Dictionary<string, object> prd_modifica_enlace_ctned(T_GENM_ENLACE_CTNED oGenmEnlaceCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_modifica_enlace_ctned(oGenmEnlaceCtned);
        }

        public Dictionary<string, object> prd_elimina_enlace_ctned(T_GENM_ENLACE_CTNED oGenmEnlaceCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_elimina_enlace_ctned(oGenmEnlaceCtned);
        }

        #endregion

        public List<T_GENM_ARCHIVO_CTNED> prd_pagina_archivo_ctned(T_GENM_ARCHIVO_CTNED oGenmArchivoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_pagina_archivo_ctned(oGenmArchivoCtned);
        }

        #region files

        public Dictionary<string, object> prd_inserta_archivo_ctned(T_GENM_ARCHIVO_CTNED oGenmArchivoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_archivo_ctned(oGenmArchivoCtned);
        }

        public Dictionary<string, object> prd_elimina_archivo_ctned(T_GENM_ARCHIVO_CTNED oGenmArchivoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_elimina_archivo_ctned(oGenmArchivoCtned);
        }

        #endregion

        public List<T_GENM_RECURSO_CTNED> prd_select_recurso_ctned(int ID_PROYECTO_CTNED)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_select_recurso_ctned(ID_PROYECTO_CTNED);
        }

        #region recursos

        public List<T_GENM_RECURSO_CTNED> prd_pagina_recurso_ctned(T_GENM_RECURSO_CTNED oGenmRecursoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_pagina_recurso_ctned(oGenmRecursoCtned);
        }

        public Dictionary<string, object> prd_inserta_recurso_ctned(T_GENM_RECURSO_CTNED oGenmRecursoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_recurso_ctned(oGenmRecursoCtned);
        }

        public Dictionary<string, object> prd_elimina_recurso_ctned(T_GENM_RECURSO_CTNED oGenmRecursoCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_elimina_recurso_ctned(oGenmRecursoCtned);
        }

        #endregion

        public List<T_GENM_LECCION_CTNED> prd_select_leccion_ctned(int ID_PROYECTO_CTNED)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_select_leccion_ctned(ID_PROYECTO_CTNED);
        }

        #region Lecciones Aprendidas

        public T_GENM_LECCION_CTNED prd_obtener_leccion_ctned(int ID_LECCION_CTNED)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_obtener_leccion_ctned(ID_LECCION_CTNED);
        }

        public Dictionary<string, object> prd_inserta_leccion_ctned(T_GENM_LECCION_CTNED oGenmLeccionCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_inserta_leccion_ctned(oGenmLeccionCtned);
        }

        public Dictionary<string, object> prd_modifica_leccion_ctned(T_GENM_LECCION_CTNED oGenmLeccionCtned)
        {
            return new T_GENM_PROYECTO_CTNED_DA().prd_modifica_leccion_ctned(oGenmLeccionCtned);
        }

        #endregion
    }
}
