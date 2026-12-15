using Newtonsoft.Json;

namespace Lively.Models.LivelyControls
{
    public class SliderModel : ControlModel
    {
        [JsonIgnore]
        [JsonProperty("tick")]
        public int Tick { get; set; }

        [JsonProperty("min")]
        public double Min { get; set; }

        [JsonProperty("max")]
        public double Max { get; set; }

        [JsonProperty("value")]
        public double Value { get; set; }

        // 默认值为 1，否则如果缺失将为 0，并在移动滑块时崩溃。
        [JsonProperty("step")]
        public double Step { get; set; } = 1f;

        public SliderModel() : base("slider") { }
    }
}
