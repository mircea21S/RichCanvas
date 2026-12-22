using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

using RichCanvasUIA.Client.Debug_Mode.Editor;

namespace RichCanvasUIA.Client.Debug_Mode.RichCanvasItems
{
    /// <summary>
    /// Interaction logic for RichCanvasEditorItemPreview.xaml
    /// </summary>
    public partial class RichCanvasEditorItemPreview : UserControl
    {
        public static DependencyProperty RichCanvasEditorControlProperty = DependencyProperty.Register(nameof(RichCanvasEditorControl),
            typeof(RichCanvasEditorControl),
            typeof(RichCanvasEditorItemPreview),
            new FrameworkPropertyMetadata(default(RichCanvasEditorControl)));

        public RichCanvasEditorControl RichCanvasEditorControl
        {
            get => (RichCanvasEditorControl)GetValue(RichCanvasEditorControlProperty);
            set => SetValue(RichCanvasEditorControlProperty, value);
        }

        public RichCanvasEditorItemPreview()
        {
            InitializeComponent();
        }

        private void NumberBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                e.Handled = !IsLenientNumeric(GetCandidateText(textBox, e.Text));
            }
        }

        private void NumberBox_Pasting(object sender, DataObjectPastingEventArgs e)
        {
            if (sender is TextBox textBox
                && e.DataObject.GetDataPresent(DataFormats.Text)
                && e.DataObject.GetData(DataFormats.Text) is string pastedText)
            {
                if (!IsLenientNumeric(GetCandidateText(textBox, pastedText)))
                {
                    e.CancelCommand();
                }
            }
        }

        private void NumberBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && sender is TextBox textBox)
            {
                CommitNumberBox(textBox);
                textBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
                e.Handled = true;
            }
        }

        private void NumberBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                CommitNumberBox(textBox);
            }
        }

        private void NumberBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox textBox)
            {
                Dispatcher.BeginInvoke(new Action(textBox.SelectAll));
            }
        }

        private static void CommitNumberBox(TextBox textBox)
        {
            var binding = BindingOperations.GetBindingExpression(textBox, TextBox.TextProperty);
            if (binding == null)
            {
                return;
            }

            if (TryParseNumeric(textBox.Text, out _))
            {
                binding.UpdateSource();
            }
            else
            {
                // Revert invalid input (empty, "-", ...) to the current value.
                binding.UpdateTarget();
            }
        }

        private static string GetCandidateText(TextBox textBox, string input)
        {
            return textBox.Text
                .Remove(textBox.SelectionStart, textBox.SelectedText.Length)
                .Insert(textBox.SelectionStart, input);
        }

        // Allows intermediate editing states ("", "-", "12.") but no letters or duplicate separators.
        private static bool IsLenientNumeric(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return true;
            }

            int i = text[0] == '-' ? 1 : 0;
            bool seenSeparator = false;

            for (; i < text.Length; i++)
            {
                char c = text[i];
                if (char.IsDigit(c))
                {
                    continue;
                }

                if ((c == '.' || c == ',') && !seenSeparator)
                {
                    seenSeparator = true;
                    continue;
                }

                return false;
            }

            return true;
        }

        private static bool TryParseNumeric(string text, out double value)
        {
            return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
                || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }
}
