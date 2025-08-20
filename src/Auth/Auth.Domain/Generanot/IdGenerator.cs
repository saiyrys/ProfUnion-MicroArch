using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Auth.Domain.Generanot
{
    public class IdGenerator
    {
        public static long GenerateId()
        {
            Random random = new Random();
            return ((long)(uint)random.Next(int.MinValue, int.MaxValue)) << 32 | (uint)random.Next(int.MinValue, int.MaxValue);
        }
    }
}
