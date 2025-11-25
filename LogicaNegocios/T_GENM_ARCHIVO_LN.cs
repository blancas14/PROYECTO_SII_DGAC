using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_ARCHIVO_LN
    {
        public Dictionary<string, object> prd_inserta_archivo(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            return new T_GENM_ARCHIVO_DA().prd_inserta_archivo(o_Genm_Archivo);
        }

        public T_GENM_ARCHIVO prd_obtener_archivo(string IDENTIFICADOR)
        {
            return new T_GENM_ARCHIVO_DA().prd_obtener_archivo(IDENTIFICADOR);
        }
        
        public Dictionary<string, object> prd_crear_carpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            return new T_GENM_ARCHIVO_DA().prd_crear_carpeta(o_Genm_Archivo);
        }

        public Dictionary<string, object> prd_editar_carpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            return new T_GENM_ARCHIVO_DA().prd_editar_carpeta(o_Genm_Archivo);
        }

        public T_GENM_ARCHIVO prd_sel_archivo()
        {
            return new T_GENM_ARCHIVO_DA().prd_sel_archivo();
        }

        public List<T_GENM_ARCHIVO> prd_sel_carpetas(int ID_USUARIO_REG, int ID_DIRECTORIO)
        {
            return new T_GENM_ARCHIVO_DA().prd_sel_carpetas(ID_USUARIO_REG, ID_DIRECTORIO);
        }

        public List<T_GENM_ARCHIVO> prd_lista_archivo(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            return new T_GENM_ARCHIVO_DA().prd_lista_archivo(o_Genm_Archivo);
        }

        public List<T_GENM_ARCHIVO> prd_pagina_archivo(T_GENM_ARCHIVO oGenmArchivo, int page, int pageSize)
        {
            return new T_GENM_ARCHIVO_DA().prd_pagina_archivo(oGenmArchivo, page, pageSize);
        }

        public Dictionary<string, object> prd_eliminar_archivo(T_GENM_ARCHIVO objArchivo)
        {
            return new T_GENM_ARCHIVO_DA().prd_eliminar_archivo(objArchivo);
        }

        public Dictionary<string, object> prd_eliminar_carpeta(T_GENM_ARCHIVO o_Genm_Archivo)
        {
            return new T_GENM_ARCHIVO_DA().prd_eliminar_carpeta(o_Genm_Archivo);
        }

        public Dictionary<string, object> prd_inserta_bandeja_archivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo)
        {
            return new T_GENM_ARCHIVO_DA().prd_inserta_bandeja_archivo(oGenmBandejaArchivo);
        }

        public List<T_GENM_BANDEJA_ARCHIVO> prd_sel_inbox(int In_Id_Trabajador)
        {
            return new T_GENM_ARCHIVO_DA().prd_sel_inbox(In_Id_Trabajador);
        }

        public T_GENM_TRABAJADOR prd_obtener_trabajador(int Id_Usuario)
        {
            return new T_GENM_ARCHIVO_DA().prd_obtener_trabajador(Id_Usuario);
        }

        public List<T_MAE_MOTIVO_ENVIO_ARCHIVO> prd_sel_motivos_envio_archivo()
        {
            return new T_GENM_ARCHIVO_DA().prd_sel_motivos_envio_archivo();
        }

        public List<T_GENM_BANDEJA_ARCHIVO> prd_pagina_historial_archivo(T_GENM_BANDEJA_ARCHIVO oGenmBandejaArchivo, int page, int pageSize)
        {
            return new T_GENM_ARCHIVO_DA().prd_pagina_historial_archivo(oGenmBandejaArchivo, page, pageSize);
        }

        public List<T_GENM_TRABAJADOR> prd_sel_trabajadores()
        {
            return new T_GENM_ARCHIVO_DA().prd_sel_trabajadores();
        }
    }
}
