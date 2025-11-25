using AccesoDatos;
using Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicaNegocios
{
    public class T_MAE_SUB_CODIGO_ATA_LN
    {
        public List<T_MAE_SUB_CODIGO_ATA> prd_sel_sub_cod_ata_ids()
        {
            return new T_MAE_SUB_CODIGO_ATA_DA().prd_sel_sub_cod_ata_ids();
        }
    }
}
