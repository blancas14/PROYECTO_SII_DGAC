using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_GEND_CERTI_OFI_PERSONAL_SEG_LN
    {
        public List<T_GEND_CERTI_OFI_PERSONAL_SEG> prd_Search_Certi_Ofi_Personal_Seg(T_GEND_CERTI_OFI_PERSONAL_SEG p_Gend_Certi_Ofi_Personal_Seg, int NumPag, int CantRegxPag)
        {
            return new T_GEND_CERTI_OFI_PERSONAL_SEG_DA().prd_Search_Certi_Ofi_Personal_Seg(p_Gend_Certi_Ofi_Personal_Seg, NumPag, CantRegxPag);
        }

        public T_GEND_CERTI_OFI_PERSONAL_SEG prd_Get_Certi_Ofi_Personal_Seg(string XID_CERTI_OFI_PERSONAL_SEG, string XID_PERSONA_JURIDICA)
        {
            return new T_GEND_CERTI_OFI_PERSONAL_SEG_DA().prd_Get_Certi_Ofi_Personal_Seg(XID_CERTI_OFI_PERSONAL_SEG, XID_PERSONA_JURIDICA);
        }

        public Dictionary<string, object> prd_Update_Certi_Ofi_Personal_Seg(T_GEND_CERTI_OFI_PERSONAL_SEG o_Gend_Certi_Ofi_Personal_Seg)
        {
            return new T_GEND_CERTI_OFI_PERSONAL_SEG_DA().prd_Update_Certi_Ofi_Personal_Seg(o_Gend_Certi_Ofi_Personal_Seg);
        }

        public List<T_GEND_CERTI_OFI_PERSONAL_SEG> prd_Select_Certi_Ofi_Personal_Seg(string XID_CERTIFICACION_OFICIALES, string XID_PERSONA_JURIDICA)
        {
            return new T_GEND_CERTI_OFI_PERSONAL_SEG_DA().prd_Select_Certi_Ofi_Personal_Seg(XID_CERTIFICACION_OFICIALES, XID_PERSONA_JURIDICA);
        }
    }
}
