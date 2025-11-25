using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GENM_TRABAJADOR_LN
    {
        public List<T_GENM_TRABAJADOR> prd_get_trabajadores(string NOMBRE_COMPLETO)
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_trabajadores(NOMBRE_COMPLETO);
        }

        public List<T_GENM_CARGO> prd_get_cargos()
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_cargos();
        }

        public List<T_GENM_DIRECCION_MTC> prd_get_direcciones_mtc()
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_direcciones_mtc();
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_get_coordinacion_tecnicas(int ID_DIRECCION_MTC)
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_coordinacion_tecnicas(ID_DIRECCION_MTC);
        }

        public List<T_GENM_TRABAJADOR> prd_get_trabajadores_coordinacion(int ID_COORDINACION_TECNICA)
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_trabajadores_coordinacion(ID_COORDINACION_TECNICA);
        }

        public T_GENM_DIRECCION_MTC prd_detalle_direccion_mtc(string XID_DIRECCION_COORDINACION)
        {
            return new T_GENM_TRABAJADOR_DA().prd_detalle_direccion_mtc(XID_DIRECCION_COORDINACION);
        }

        public T_GENM_TRABAJADOR prd_get_trabajador(int ID_TRABAJADOR)
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_trabajador(ID_TRABAJADOR);
        }

        public Dictionary<string, object> prd_create_trabajador(T_GENM_TRABAJADOR o_Trabajador)
        {
            return new T_GENM_TRABAJADOR_DA().prd_create_trabajador(o_Trabajador);
        }

        public Dictionary<string, object> prd_update_trabajador(T_GENM_TRABAJADOR o_Trabajador)
        {
            return new T_GENM_TRABAJADOR_DA().prd_update_trabajador(o_Trabajador);
        }

        public List<T_GENM_PERSONA_NATURAL> prd_get_personas(string NOMBRE_COMPLETO) 
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_personas(NOMBRE_COMPLETO);
        }

        public List<T_GENM_TRABAJADOR> prd_sel_trabajador_copia(string XCOORDINACION_TECNICA, int XID_PERSONA_NATURAL)
        {
            return new T_GENM_TRABAJADOR_DA().prd_sel_trabajador_copia(XCOORDINACION_TECNICA, XID_PERSONA_NATURAL);
        }

        public List<string> prd_sel_traba_copia_oficio(string XOFICIO_INSPECCION)
        {
            return new T_GENM_TRABAJADOR_DA().prd_sel_traba_copia_oficio(XOFICIO_INSPECCION);
        }

        public List<T_GENM_TRABAJADOR> prd_combo_investigador()
        {
            return new T_GENM_TRABAJADOR_DA().prd_combo_investigador();
        }

        public List<T_GENM_TRABAJADOR> prd_sel_pag_investigador(string objnNombreInvestigador, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TRABAJADOR_DA().prd_sel_pag_investigador(objnNombreInvestigador, NumPag, CantRegxPag);
        }

        public List<T_GENM_TRABAJADOR> prd_pagina_trabajador(string nombre_completo, string tipo_contrato, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_TRABAJADOR_DA().prd_pagina_trabajador(nombre_completo, tipo_contrato, NumPag, CantRegxPag);
        }

        public Dictionary<string, object> prd_inserta_personal(T_GENM_TRABAJADOR o_Trabajador)
        {
            return new T_GENM_TRABAJADOR_DA().prd_inserta_personal(o_Trabajador);
        }

        public T_GENM_TRABAJADOR prd_detalle_personal(string ID_TRABAJADOR)
        {
            return new T_GENM_TRABAJADOR_DA().prd_detalle_personal(ID_TRABAJADOR);
        }

        public Dictionary<string, object> prd_update_personal(T_GENM_TRABAJADOR o_Trabajador)
        {
            return new T_GENM_TRABAJADOR_DA().prd_update_personal(o_Trabajador);
        }

        #region AREA DE INSTRUCCIION

        public T_GENM_CONTACTO_PNATURAL PRD_MSELECT_TRABAJADOR_PN(T_GENM_CONTACTO_PNATURAL o_ContactoPN)
        {
            return new T_GENM_TRABAJADOR_DA().PRD_MSELECT_TRABAJADOR_PN(o_ContactoPN);
        }

        #endregion


        #region DATOS ESCALAFON

        /// <summary>
        /// INSERT - Informacion Laboral
        /// </summary>
        /// <param name="o_Trabajador"></param>
        /// <returns></returns>
        public Dictionary<string, object> PRD_INSERT_LABORAL_TRABAJADOR(T_GENM_TRABAJADOR o_Trabajador)
        {
            return new T_GENM_TRABAJADOR_DA().PRD_INSERT_LABORAL_TRABAJADOR(o_Trabajador);
        }

        /// <summary>
        /// UPDATE - Información Laboral
        /// </summary>
        /// <param name="o_Trabajador"></param>
        /// <returns></returns>
        public Dictionary<string, object> PRD_UPDATE_LAB_TRABAJADOR(T_GENM_TRABAJADOR o_Trabajador)
        {
            return new T_GENM_TRABAJADOR_DA().PRD_UPDATE_LAB_TRABAJADOR(o_Trabajador);
        }
        public T_GENM_TRABAJADOR prd_get_DatosContrato(string XID_CONTRATO_TRABAJADOR = "")
        {
            return new T_GENM_TRABAJADOR_DA().prd_get_DatosContrato(XID_CONTRATO_TRABAJADOR);
        }

        public Dictionary<string, object> PRD_INSERT_CESE_CONTRATO (T_GENM_TRABAJADOR OBJ_TRABAJADOR)
        {
            return new T_GENM_TRABAJADOR_DA().PRD_INSERT_CESE_CONTRATO(OBJ_TRABAJADOR);
        }

        public List<T_GENM_TRABAJADOR> PRD_PAGINA_TRABAJADOR_RRHH(string NOMBRE_COMPLETO, string ESTADO_TRABAJADOR, string XID_DIRECCION_MTC, string XID_COORDINACION_TECNICA, string XID_CONDICION_LABORAL, string XID_TIPO_CONTRATO, int NumPag, int CantRegxPag)
        {
            return new T_GENM_TRABAJADOR_DA().PRD_PAGINA_TRABAJADOR_RRHH(NOMBRE_COMPLETO, ESTADO_TRABAJADOR, XID_DIRECCION_MTC, XID_COORDINACION_TECNICA, XID_CONDICION_LABORAL, XID_TIPO_CONTRATO, NumPag, CantRegxPag);
        }
        #endregion

        public Dictionary<string, object> prd_valida_vacacion(T_GENM_TRABAJADOR o_Trabajador)
        {
            return new T_GENM_TRABAJADOR_DA().prd_valida_vacacion(o_Trabajador);
        }

        public List<T_GENM_COORDINACION_TECNICA> prd_select_ct_area(int Id_Datos_Rai, int Id_CT)
        {
            return new T_GENM_TRABAJADOR_DA().prd_select_ct_area(Id_Datos_Rai, Id_CT);
        }
        public List<T_GENM_COORDINACION_TECNICA> prd_select_ct_rai(int Id_CT)
        {
            return new T_GENM_TRABAJADOR_DA().prd_select_ct_rai(Id_CT);
        }

        public T_GENM_TRABAJADOR prd_Get_Trabajador(string XID_TRABAJADOR)
        {
            return new T_GENM_TRABAJADOR_DA().prd_Get_Trabajador(XID_TRABAJADOR);
        }
    }
}
