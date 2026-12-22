using System;
using System.Windows;
using System.Windows.Controls;

using RichCanvasUIA.Client.Debug_Mode.Status_Bar;

namespace RichCanvasUIA.Client.Debug_Mode
{
    /// <summary>
    /// Interaction logic for DebugModeMainWindow.xaml
    /// </summary>
    public partial class DebugModeMainWindow : UserControl
    {
        public DebugModeMainWindow()
        {
            InitializeComponent();
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            statusBar.DataContext = FindStatusSources(tabControl.SelectedContent as DependencyObject)?.RichCanvas;
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!ReferenceEquals(e.OriginalSource, tabControl))
            {
                return;
            }

            if (e.AddedItems[0] is DependencyObject tabItem)
            {
                IRichCanvasStatusSource source = FindStatusSources(tabItem);
                if (statusBar != null)
                {
                    statusBar.DataContext = source?.RichCanvas;
                }
            }
        }

        private static IRichCanvasStatusSource FindStatusSources(DependencyObject root)
        {
            if (root is IRichCanvasStatusSource source)
            {
                return source;
            }

            foreach (object child in LogicalTreeHelper.GetChildren(root))
            {
                if (child is DependencyObject childElement)
                {
                    IRichCanvasStatusSource found = FindStatusSources(childElement);
                    if (found != null)
                    {
                        return found;
                    }
                }
            }

            return null;
        }
    }
}
