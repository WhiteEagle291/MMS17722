using MMS17722.Server.Filters;

namespace MMS17722.Server.Services;

public class FilterRegistry
{
    private readonly Dictionary<string, IImageFilter> _filters;

    public FilterRegistry()
    {
        _filters = new Dictionary<string, IImageFilter>()
        {
            { "grayscale", new GrayscaleFilter() },
            { "gamma", new GammaFilter() },
            { "flip", new FlipFilter() },
            { "meanremoval", new MeanRemovalFilter() },
            { "edgedetectdifference", new EdgeDetectDifferenceFilter() },
            { "randomjitter", new RandomJitterFilter() },
            { "sierra", new SierraFilter() },
            { "crossdomaincolorize", new CrossDomainColorizeFilter() }
        };
    }

    public IImageFilter? Get(string name)
    {
        return _filters.TryGetValue(
            name.ToLower(),
            out var filter)
            ? filter
            : null;
    }
}