using System;
using System.Runtime.Serialization;

namespace Entidades
{
    [DataContract]
    [Serializable]
    public partial class T_AUX_REPO_CERTI_OFI : BETreeView
    {
        [DataMember]
        public int ID_REPO_CERTI_OF { get; set; }
    }
}
