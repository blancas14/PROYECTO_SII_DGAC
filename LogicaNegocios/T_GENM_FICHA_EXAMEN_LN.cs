using AccesoDatos;
using Entidades;
using System.Collections.Generic;
using System.Xml.Linq;

namespace LogicaNegocios
{
    public class T_GENM_FICHA_EXAMEN_LN
    {
        public T_GENM_FICHA_EXAMEN Prd_Get_Datos(int Id_Ficha_Examen, int Id_Pers_Jur_Centro_Med)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Get_Datos(Id_Ficha_Examen, Id_Pers_Jur_Centro_Med);
        }
        public Dictionary<string, object> Prd_Insertar_Ficha_Examen(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Insertar_Ficha_Examen(oFicha, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
        }
        public Dictionary<string, object> Prd_Actualiza_Ficha_Examen(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Actualiza_Ficha_Examen(oFicha, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
        }
        public Dictionary<string, object> Prd_Corregir_Ficha_Examen_Exam(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Corregir_Ficha_Examen_Exam(oFicha, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
        }
        public Dictionary<string, object> Prd_Corregir_Ficha_Examen_Eval(T_GENM_FICHA_EXAMEN oFicha, XElement xEleFamiliar, XElement xEleEnfermedad, XElement xEleItemEval, XElement xEleDientePaciente)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Corregir_Ficha_Examen_Eval(oFicha, xEleFamiliar, xEleEnfermedad, xEleItemEval, xEleDientePaciente);
        }
        public T_GENM_PERSONA_NATURAL Prd_Lista_Persona_Dni(int Id_TipoDocumento, string NumeroDocumento, int Id_LocalMedico)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Lista_Persona_Dni(Id_TipoDocumento, NumeroDocumento, Id_LocalMedico);
        }
        public List<T_GEND_DIENTE_PACIENTE> Prd_Lista_Diente_Paciente(int Id_TipoDocumento, string NumeroDocumento, int Id_PersonaJuridica)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Lista_Diente_Paciente(Id_TipoDocumento, NumeroDocumento, Id_PersonaJuridica);
        }
        public List<T_GENM_FICHA_EXAMEN> Prd_Pag_Ficha_Examen(int In_Id_Pers_Jur_Centro_Med, int In_Id_Centro_Medico, string In_Nombre, string In_Apellido_Paterno, string In_Apellido_Materno, int In_Id_Tipo_Documento, string In_Numero_Documento, string In_Fecha_Inicio, string In_Fecha_Fin , int In_Id_Tipo_Motivo_Eva_Lic, string In_Flg_Apto , bool In_Flg_Perfil_Medico_Evaluador, bool In_Flg_Perfil_Medico_Auditor, bool In_Flg_Perfil_Medico_Dgac, bool In_Flg_Registros_De_Hoy, int page = 1, int pageSize = 10)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Pag_Ficha_Examen(In_Id_Pers_Jur_Centro_Med, In_Id_Centro_Medico, In_Nombre, In_Apellido_Paterno, In_Apellido_Materno, In_Id_Tipo_Documento, In_Numero_Documento, In_Fecha_Inicio, In_Fecha_Fin, In_Id_Tipo_Motivo_Eva_Lic, In_Flg_Apto, In_Flg_Perfil_Medico_Evaluador, In_Flg_Perfil_Medico_Auditor, In_Flg_Perfil_Medico_Dgac, In_Flg_Registros_De_Hoy, page, pageSize);
        }
        public T_GENM_FICHA_EXAMEN Prd_Listas_Para_Busqueda(T_GENM_FICHA_EXAMEN o_GENM_FICHA_EXAMEN)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Listas_Para_Busqueda(o_GENM_FICHA_EXAMEN);
        }
        public Dictionary<string, object> Prd_Descalificar_Ficha_Examen(string Id_Ficha_Examen)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Descalificar_Ficha_Examen(Id_Ficha_Examen);
        }
        public Dictionary<string, object> Prd_Bloquear_Desbloquear_Revision_Otros_Centros_Medicos(string Id_Ficha_Examen)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Bloquear_Desbloquear_Revision_Otros_Centros_Medicos(Id_Ficha_Examen);
        }
        public Dictionary<string, object> Prd_Retirar_DM_Ficha_Examen(string Id_Ficha_Examen)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Retirar_DM_Ficha_Examen(Id_Ficha_Examen);
        }
        public Dictionary<string, object> Prd_Eliminar_Ficha_Examen(string Id_Ficha_Examen, string Id_Pers_Jur_Centro_med)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Eliminar_Ficha_Examen(Id_Ficha_Examen, Id_Pers_Jur_Centro_med);
        }
        public T_GENM_FICHA_EXAMEN Prd_Obtener_Perfil_Usuario(T_GENM_FICHA_EXAMEN o_GENM_FICHA_EXAMEN)
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Obtener_Perfil_Usuario(o_GENM_FICHA_EXAMEN);
        }
        public List<T_GENM_USUARIO> Prd_Lista_Usuarios_Medicos()
        {
            return new T_GENM_FICHA_EXAMEN_DA().Prd_Lista_Usuarios_Medicos();
        }
    }
}
