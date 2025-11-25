using AccesoDatos;
using Entidades;
using Entidades.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using UtilesWeb;
using UtilFactoria;

namespace LogicaNegocios
{
    public class T_GENM_INFRACCION_LN
    {
        public T_GENM_INFRACCION prd_nueva_Infraccion()
        {
            return new T_GENM_INFRACCION_DA().prd_nueva_Infraccion();
        }

        public T_GENM_INFRACCION prd_select_Infraccion(string Index)
        {
            return new T_GENM_INFRACCION_DA().prd_select_Infraccion(Index);
        }
        public T_GENM_INFRACCION prd_detalle_infraccion (string Index)
        {
            return new T_GENM_INFRACCION_DA().prd_detalle_infraccion(Index);
        }
        public Dictionary<string, object> prd_inserta_infraccion(T_GENM_INFRACCION objinfraccion)
        {
            return new T_GENM_INFRACCION_DA().prd_inserta_infraccion(objinfraccion);
        }
        public Dictionary<string, object> prd_atualiza_infraccion(T_GENM_INFRACCION objinfraccion)
        {
            return new T_GENM_INFRACCION_DA().prd_atualiza_infraccion(objinfraccion);
        }
        public Dictionary<string, object> prd_aprueba_infraccion(T_GENM_INFRACCION o_TGENM_INFRACCION)
        {
            return new T_GENM_INFRACCION_DA().prd_aprueba_infraccion(o_TGENM_INFRACCION);
        }

        public List<T_MAE_AERODROMO> prd_select_aerodromo(string id_departamento)
        {
            return new T_GENM_INFRACCION_DA().prd_select_aerodromo(id_departamento);
        }
        public List<T_GENM_INFRACCION> prd_sel_pag_Infraccion(string In_Id_TipoInfractor, string In_Id_Infractor, string In_Id_Categoria, string flg_aprobado, string str_fec_ini, string str_fec_fin, string num_doc_tramite, int NumPag = 1, int CantRegxPag = 10)
        {
            return new T_GENM_INFRACCION_DA().prd_sel_pag_Infraccion(In_Id_TipoInfractor, In_Id_Infractor, In_Id_Categoria, flg_aprobado, str_fec_ini, str_fec_fin, num_doc_tramite, NumPag, CantRegxPag);
        }
        public string fn_get_representante_legal (string XID_INFRACTOR)
        {
            return new T_GENM_INFRACCION_DA().fn_get_representante_legal(XID_INFRACTOR);
        }
        public string fn_get_categoria_empresa(string xid_expediente, string XID_INFRACTOR)
        {
            return new T_GENM_INFRACCION_DA().fn_get_categoria_empresa(xid_expediente,XID_INFRACTOR);
        }
        public string fn_get_categoria_personal(string xid_expediente, string XID_PERSONAL)
        {
            return new T_GENM_INFRACCION_DA().fn_get_categoria_personal(xid_expediente, XID_PERSONAL);
        }
        public Dictionary<string, object> prd_UpdateProcesal(T_GENM_INFRACCION objInfraccion)
        {
            return new T_GENM_INFRACCION_DA().prd_UpdateProcesal(objInfraccion);
        }

        public string fn_Get_Direccion_Infractor(string cod_infractor,int id_infractor)
        {
            return new T_GENM_INFRACCION_DA().fn_Get_Direccion_Infractor(cod_infractor, id_infractor);
        }

        public Dictionary<string, object> prd_inserta_infraccionMulti(T_GENM_INFRACCION objinfraccion, XElement xEleInfractor)
        {
            return new T_GENM_INFRACCION_DA().prd_inserta_infraccionMulti(objinfraccion, xEleInfractor);
        }
        public Dictionary<string, object> prd_aprueba_Linfraccion(XElement xEleInspectorRai)
        {
            return new T_GENM_INFRACCION_DA().prd_aprueba_Linfraccion(xEleInspectorRai);
        }
        public BEParameter prd_LastUserUpdate(string index)
        {
            return new T_GENM_INFRACCION_DA().prd_LastUserUpdate(index);
        }

        public Dictionary<string,object> prd_Delete_infraccion(string XID_INFRACCION)
        {
            return new T_GENM_INFRACCION_DA().prd_Delete_infraccion(XID_INFRACCION);
        }


        public List<BEAutocomplete> PRD_LISTA_GIRO_X_PJ(string XID_PERSONA_JURIDICA)
        {
            int vacio = 0;
            List<BEAutocomplete> l_categoriasalida = new List<BEAutocomplete>();
                BEAutocomplete o_Autocomplete = new BEAutocomplete();
                o_Autocomplete.label = "SIN CATEGORÍA";
                o_Autocomplete.value = CShrapEncryption.EncryptString(vacio.ToString(), VariablesWeb.AuthKey);
            List<BEAutocomplete>  l_categoria = new T_GENM_INFRACCION_DA().PRD_LISTA_GIRO_X_PJ(XID_PERSONA_JURIDICA);

            l_categoriasalida.Add(o_Autocomplete);
           foreach (BEAutocomplete obj in l_categoria)
           {
               l_categoriasalida.Add(obj);
           }

           return l_categoriasalida;
        }

        public List<BEAutocomplete> PRD_LISTA_LICENCIA_X_PA(string XID_PERSONAL_AERONAUTICO)
        {
            int vacio = 0;
            List<BEAutocomplete> l_categoriasalida = new List<BEAutocomplete>();
            BEAutocomplete o_Autocomplete = new BEAutocomplete();
            o_Autocomplete.label = "SIN CATEGORÍA";
            o_Autocomplete.value = CShrapEncryption.EncryptString(vacio.ToString(), VariablesWeb.AuthKey);
            List<BEAutocomplete> l_categoria = new T_GENM_INFRACCION_DA().PRD_LISTA_LICENCIA_X_PA(XID_PERSONAL_AERONAUTICO);

            l_categoriasalida.Add(o_Autocomplete);
            foreach (BEAutocomplete obj in l_categoria)
            {
                l_categoriasalida.Add(obj);
            }

            return l_categoriasalida;
        }

    }
}
