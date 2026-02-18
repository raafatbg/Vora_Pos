using System.Windows;
using VoraPOS.Core.models; // Make sure this matches your model's namespace

namespace VoraPOS
{
    public partial class App : Application
    {
        // This is the missing piece!
        public static User? CurrentUser { get; set; }
    }
}