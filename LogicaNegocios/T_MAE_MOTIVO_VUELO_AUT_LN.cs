using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_MOTIVO_VUELO_AUT_LN
    {
        public List<T_MAE_MOTIVO_VUELO_AUT> PRD_SEL_PAG_MOTIVO_AUT(string cbxAmbito, string cbxAutorizacion, string DESCRIPCION, int NumPag, int CantRegxPagina)
        {
            return new T_MAE_MOTIVO_VUELO_AUT_DA().PRD_SEL_PAG_MOTIVO_AUT(cbxAmbito, cbxAutorizacion,DESCRIPCION, NumPag, CantRegxPagina);
        }

        public T_MAE_MOTIVO_VUELO_AUT PRD_MSELEC_MOTIVO_VUELO_AUT(T_MAE_MOTIVO_VUELO_AUT o_MAE_MOTIVO_VUELO_AUT)
        {
            return new T_MAE_MOTIVO_VUELO_AUT_DA().PRD_MSELEC_MOTIVO_VUELO_AUT(o_MAE_MOTIVO_VUELO_AUT);
        }

        public Dictionary<string, object> PRD_INSERT_MOTIVO_VUELO_AUT(T_MAE_MOTIVO_VUELO_AUT o_MAE_MOTIVO_VUELO_AUT)
        {
            return new T_MAE_MOTIVO_VUELO_AUT_DA().PRD_INSERT_MOTIVO_VUELO_AUT(o_MAE_MOTIVO_VUELO_AUT);
        } 
    }
}
