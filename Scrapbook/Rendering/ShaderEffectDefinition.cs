using Scrapbook.Rendering.Abstractions;

namespace Scrapbook.Rendering
{
    public sealed record ShaderEffectDefinition : EffectDefinition
    {
        public Guid ShaderAssetId { get; init; }

        public Dictionary<string, ShaderParameterValue> Parameters { get; init; } = [];
    }
}
