using System;

namespace Entidades.Base
{
    public class BELogDevice
    {
        public string EnrollNumber { get; set; }
        public DateTime LogTime { get; set; }
        public int InOutMode { get; set; }
        public int VerifyMode { get; set; }
        public int WorkCode { get; set; }
    }
}
