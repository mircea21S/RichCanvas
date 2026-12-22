using System.Windows.Controls;

using RichCanvasUIA.Client.Debug_Mode.Status_Bar;

namespace RichCanvasUIA.Client.Debug_Mode.Minimal_Editor
{
    /// <summary>
    /// Interaction logic for MinimalRichCanvasControl.xaml
    /// </summary>
    public partial class MinimalRichCanvasControl : UserControl, IRichCanvasStatusSource
    {
        public RichCanvas.RichCanvas RichCanvas => minimalCanvas;

        public MinimalRichCanvasControl()
        {
            InitializeComponent();
        }
    }
}
