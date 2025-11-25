using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_HABILITACION_LN
    {
        public List<T_GENM_HABILITACION> prd_pagina_habilitacion(string DESCRIPCION)
        {
            return new T_GENM_HABILITACION_DA().prd_pagina_habilitacion(DESCRIPCION);
        }

        public T_GENM_HABILITACION prd_get_habilitacion(int ID_HABILITACION)
        {
            return new T_GENM_HABILITACION_DA().prd_get_habilitacion(ID_HABILITACION);
        }

        public Dictionary<string, object> prd_create_habilitacion(T_GENM_HABILITACION Habilitacion)
        {
            return new T_GENM_HABILITACION_DA().prd_create_habilitacion(Habilitacion);
        }

        public Dictionary<string, object> prd_update_habilitacion(T_GENM_HABILITACION Habilitacion)
        {
            return new T_GENM_HABILITACION_DA().prd_update_habilitacion(Habilitacion);
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_coordinacion_x_giro(int ID_GIRO)
        {
            return new T_GENM_HABILITACION_DA().prd_select_coordinacion_x_giro(ID_GIRO);
        }

        public List<T_GENM_HABILITACION> prd_select_habilitacion(string giro)
        {
            return new T_GENM_HABILITACION_DA().prd_select_habilitacion(giro);
        }

        public List<int> prd_select_coordinacion_x_habilitacion(int ID_HABILITACION)
        {
            return new T_GENM_HABILITACION_DA().prd_select_coordinacion_x_habilitacion(ID_HABILITACION);
        }

        public List<T_GENM_HABILITACION> prd_get_habilitacion_x_giro(int ID_GIRO)
        {
            return new T_GENM_HABILITACION_DA().prd_get_habilitacion_x_giro(ID_GIRO);
        }

        public List<T_GENM_HABILITACION> prd_get_Hab_Plan_Vig(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            return new T_GENM_HABILITACION_DA().prd_get_Hab_Plan_Vig(Id_Giro, Id_Plan_Vigilancia, Id_Mes, Id_Inspector);
        }

        public List<T_GENM_HABILITACION> prd_get_Hab_Plan_Vig2(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes, string Id_Inspector)
        {
            return new T_GENM_HABILITACION_DA().prd_get_Hab_Plan_Vig2(Id_Giro, Id_Plan_Vigilancia, Id_Mes, Id_Inspector);
        }

        public List<T_GENM_HABILITACION> prd_get_hab_vig_baja(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_hab_vig_baja(Id_Plan_Vigilancia, Id_Persona_Juridica, Id_Giro);
        }

        public List<T_GENM_HABILITACION> prd_sel_hab_sus_pv(string Id_Persona_Juridica, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_sel_hab_sus_pv(Id_Persona_Juridica, Id_Giro);
        }

        public List<T_GENM_HABILITACION> prd_get_Hab_PV_Total(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes)
        {
            return new T_GENM_HABILITACION_DA().prd_get_Hab_PV_Total(Id_Giro, Id_Plan_Vigilancia, Id_Mes);
        }

        public List<T_GENM_HABILITACION> prd_get_Habilita_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_Habilita_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro);
        }
        public List<T_GENM_HABILITACION> prd_get_Habilita_Avsec_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Ciudad, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_Habilita_Avsec_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Ciudad, Id_Giro);
        }
        public List<T_GENM_HABILITACION> prd_get_Habilita_Aerodro_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_Habilita_Aerodro_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro);
        }
        public List<T_GENM_HABILITACION> prd_get_habil_air_ope_PV(string Id_Plan_Vigilancia, string Id_Tipo_Actividad, string Id_Mes, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_habil_air_ope_PV(Id_Plan_Vigilancia, Id_Tipo_Actividad, Id_Mes, Id_Giro);
        }
        public List<T_GENM_HABILITACION> prd_get_Hab_Planifi_Vig(string Id_Giro, string Id_Plan_Vigilancia, string Id_Mes)
        {
            return new T_GENM_HABILITACION_DA().prd_get_Hab_Planifi_Vig(Id_Giro, Id_Plan_Vigilancia, Id_Mes);
        }
        public List<T_GENM_HABILITACION> prd_rpt_habi_discrepancia(string Id_Plan_Vigilancia, string Id_Persona_Juridica, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_rpt_habi_discrepancia(Id_Plan_Vigilancia, Id_Persona_Juridica, Id_Giro);
        }
        public List<T_GENM_HABILITACION> prd_get_habilita_masiva(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, int Id_Estado_Planificado, int Id_Estado_Programado)
        {
            return new T_GENM_HABILITACION_DA().prd_get_habilita_masiva(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Estado_Planificado, Id_Estado_Programado);
        }
        public List<T_GENM_HABILITACION> prd_get_habilita_aprobado(string Id_Plan_Vigilancia, string Id_Mes, string Id_Giro, int Id_Estado_Aprobado, int Id_Estado_Programado)
        {
            return new T_GENM_HABILITACION_DA().prd_get_habilita_aprobado(Id_Plan_Vigilancia, Id_Mes, Id_Giro, Id_Estado_Aprobado, Id_Estado_Programado);
        }
        public List<T_GENM_HABILITACION> prd_select_habilita_x_giro(string ID_GIRO)
        {
            return new T_GENM_HABILITACION_DA().prd_select_habilita_x_giro(ID_GIRO);
        }

        public List<T_GENM_HABILITACION> prd_get_habilitacion_ops(string Id_PJ, string Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_habilitacion_ops(Id_PJ, Id_Giro);
        }
        public List<T_GENM_HABILITACION> prd_get_emp_habi_ds(int Id_Inspector, string Id_Persona_Juridica, int Id_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_emp_habi_ds(Id_Inspector, Id_Persona_Juridica, Id_Giro);
        }
        public List<T_GENM_HABILITACION> prd_get_habilita_ide(int In_Lista_Verificacion, int In_Tipo_Actividad, int In_Tipo_Inspeccion, int In_Giro)
        {
            return new T_GENM_HABILITACION_DA().prd_get_habilita_ide(In_Lista_Verificacion, In_Tipo_Actividad, In_Tipo_Inspeccion, In_Giro);
        }

    }
}
