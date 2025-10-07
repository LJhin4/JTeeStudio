using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TeeStudioAPI.Database.Object
{
    public class ExtensionModel
    {
    }
    public enum ClientTypeEnum : byte
    {
        Web = 1,
        Mobile = 2
    }
    public enum SourceTypeEnum : byte
    {
        OpenAI = 1,
        StabilityAI = 2,
        VertexAI = 3
    }
}
