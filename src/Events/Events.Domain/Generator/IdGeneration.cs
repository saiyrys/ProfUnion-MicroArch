using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events.Domain.Generator
{
    public static class IdGeneration
    {
        public static long GenerateId()
        {
            Random random = new Random();
            return ((long)(uint) random.Next(int.MinValue, int.MaxValue)) << 32 | (uint)random.Next(int.MinValue, int.MaxValue);
        }
    }
}
