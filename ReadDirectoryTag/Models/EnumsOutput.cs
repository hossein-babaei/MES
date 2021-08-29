using System.Collections.Generic;

namespace ReadDirectoryTag.Models
{
    public class EnumsOutput
    {
        public string Name { get; set; }
        public List<EnumValue> Values { get; set; }
    }

    public class EnumValue
    {
        public string EnumValName { get; set; }
        public int EnumValValue { get; set; }
    }
}
