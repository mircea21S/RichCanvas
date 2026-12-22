using System.Windows;
using System.Windows.Controls;

using RichCanvas;

using RichCanvasUIA.Client.Debug_Mode.Status_Bar;

namespace RichCanvasUIA.Client.Debug_Mode.Editor
{
    /// <summary>
    /// Interaction logic for RichCanvasEditorControl.xaml
    /// </summary>
    public partial class RichCanvasEditorControl : UserControl, IRichCanvasStatusSource
    {
        // make it get-only. Think of adding it directly to RichCanvas library?
        public static DependencyProperty SelectedContainerProperty = DependencyProperty.Register(nameof(SelectedContainer),
            typeof(RichCanvasContainer),
            typeof(RichCanvasEditorControl),
            new FrameworkPropertyMetadata(default(RichCanvasContainer)));

        public RichCanvasContainer SelectedContainer
        {
            get => (RichCanvasContainer)GetValue(SelectedContainerProperty);
            set => SetValue(SelectedContainerProperty, value);
        }

        public RichCanvas.RichCanvas RichCanvas => source;

        public RichCanvasEditorControl()
        {
            InitializeComponent();
        }

        private void Source_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (source.SelectedItem != null)
            {
                SelectedContainer = (RichCanvasContainer)source.ItemContainerGenerator.ContainerFromItem(source.SelectedItem);
            }
            else
            {
                SelectedContainer = null;
            }
        }
    }
}
