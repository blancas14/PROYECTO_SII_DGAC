using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace PDGAC_IntegradoWCF.Utils
{
    [DataContract]
    [Serializable]
    public class UserClaims
    {
        [DataMember]
        public string UserId { get; set; }

        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public string FullName { get; set; }

        [DataMember]
        public string Role { get; set; }
    }
}