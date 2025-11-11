using Syncfusion.Maui.Toolkit.Charts;

namespace MAUI_C14_NET10.Pages.Controls
{
    public class LegendExt : ChartLegend
    {
        protected override double GetMaximumSizeCoefficient()
        {
            return 0.5;
        }
    }
}
