using RegEx.Models.Treeview;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using RegEx.Helpers;
using RegEx.Models.Ast;
using RegEx.Parsing;
using RegEx.Views;
using RegexHelper = RegEx.Helpers.RegexHelper;

namespace RegEx
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<RegexNode> RegexTree { get; } = new ObservableCollection<RegexNode>();
        private RegexNode _selectedNode;

        public MainWindow()
        {
            InitializeComponent();

            RichTextBoxHelper.InitializeColorScheme();

            tv_Regex.SelectedItemChanged += TreeView_SelectedItemChanged;
            rtb_Regex.TextChanged += rtb_Regex_TextChanged;
            rtb_Match.TextChanged += rtb_Match_TextChanged;


            DataContext = this;
        }

        private void rtb_Regex_TextChanged(object sender, TextChangedEventArgs e)
        {
            rtb_Regex.TextChanged -= rtb_Regex_TextChanged;

            string regexText = rtb_Regex.GetPlainText().TrimEnd('\r', '\n');

            if (RegexHelper.IsValidRegex(regexText, lb_Warning))
            {
                RebuildTreeFromRegex(@regexText);
                rtb_Regex.HighlightRegex(@regexText);
                rtb_Match.HighlightMatches(@regexText, lb_Warning);
            }


            rtb_Regex.TextChanged += rtb_Regex_TextChanged;
        }

        private void rtb_Match_TextChanged(object sender, TextChangedEventArgs e)
        {
            rtb_Match.TextChanged -= rtb_Match_TextChanged;

            string regexText = rtb_Regex.GetPlainText().TrimEnd('\r', '\n');
            bool valid = RegexHelper.IsValidRegex(regexText, lb_Warning);

            rtb_Regex.UpdateRegexValidationUI(valid);

            if (valid)
            {
                rtb_Match.HighlightMatches(@regexText, lb_Warning);
            }


            rtb_Match.TextChanged += rtb_Match_TextChanged;
        }

        private void rtb_Replacement_TextChanged(object sender, TextChangedEventArgs e)
        {
            rtb_Replacement.TextChanged -= rtb_Match_TextChanged;

            string replacement = rtb_Replacement.GetPlainText().TrimEnd('\r', '\n');

            //if (RegexHelper.IsValidRegex(replacement))
            //{
            //    rtb_Replacement.HighlightRegex(@replacement);
            //}

            rtb_Replacement.TextChanged += rtb_Match_TextChanged;
        }



        // Expression flag
        private void cb_ExpressionFlagHandler(object sender, RoutedEventArgs e)
        {
            if (!(sender is CheckBox cb) || !(cb.Tag is string flag)) // if sender isnt checkbox or has no tag, escape.
                return;

            //tb_Regex.AppendText(flag);

            RegexOptions option = RegexOptions.None;

            switch (flag)
            {
                case "i":
                    option = RegexOptions.IgnoreCase;
                    break;
                case "m":
                    option = RegexOptions.Multiline;
                    break;
                case "s":
                    option = RegexOptions.Singleline;
                    break;
                case "n":
                    option = RegexOptions.ExplicitCapture;
                    break;
                case "x":
                    option = RegexOptions.IgnorePatternWhitespace;
                    break;
            }

            if (cb.IsChecked == true)
                RegexHelper.Options |= option;   // ADD flag
            else
                RegexHelper.Options &= ~option;  // REMOVE flag
        }

        // Literals
        private void AddLiteral_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (!(sender is ListBoxItem lbi) || !(lbi.Tag is string flag))
                return;

            rtb_Regex.AddText(flag);
        }
        private void AddText_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            var dialog = new InputDialog("Enter Text:", "");
            dialog.Owner = this;

            if (dialog.ShowDialog() == true)
            {
                rtb_Regex.AddText(dialog.Value);
            }
        }

        //Quantifiers
        private void AddQuantifier_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (!(sender is ListBoxItem lbi) || !(lbi.Tag is string flag))
                return;

            rtb_Regex.AddText(flag);
        }

        private void AddExact_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var dialog = new InputDialog("Enter exact number of repetitions (n):", "3");
            dialog.Owner = this;

            if (dialog.ShowDialog() == true && int.TryParse(dialog.Value, out int n) && n >= 0)
            {
                rtb_Regex.AddText($"{{{n}}}");
            }
        }

        private void AddRange_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var dialog = new RangeInputDialog(2, 5) { Owner = this };

            if (dialog.ShowDialog() == true)
            {
                rtb_Regex.AddText($"{{{dialog.Min},{dialog.Max}}}");
            }
        }


        //Group
        private void AddGroup_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (!(sender is ListBoxItem lbi) || !(lbi.Name is string name))
                return;
            else if (name.Contains("lbi_Capturing"))
                //Capturing
                rtb_Regex.AddText("()", -1);
            else
                //NonCapturing
                rtb_Regex.AddText("(?:)");
        }

        private void AddLookahead_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            if (!(sender is ListBoxItem lbi) || !(lbi.Name is string name))
                return;
            else if (name.Contains("Positive"))
                rtb_Regex.AddText("(?=)", -1);

            else
                rtb_Regex.AddText("(?!)", -1);
        }

        //Anchors
        private void AddAnchor_MouseDoubleClick(object sender, RoutedEventArgs e)
        {
            ListBoxItem lbi = sender as ListBoxItem;
            if (lbi == null)
            {
                return;
            }
            string flag = lbi.Tag as string;
            if (flag == null)
            {
                return;
            }

            rtb_Regex.AddText(flag);
        }


        #region Treeview

        private void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            _selectedNode = e.NewValue as RegexNode;
            UpdatePropertiesPanel();
        }

        private void RebuildTreeFromRegex(string regex)
        {
            RegexTree.Clear();

            if (RegexHelper.IsValidRegex(regex))
            {
                var parser = new RegexParser();

                var nodes = parser.Parse(regex);

                foreach (var node in nodes)
                {
                    RegexTree.Add(node);
                }
            }

        }

        /// <summary>
        /// Depcrecated Used to fill in nodes directly to the Treeview instead of the regEx.
        /// </summary>
        /// <param name="node"></param>
        private void AddNodeToTree(RegexNode node)
        {
            if (_selectedNode != null && _selectedNode.CanHaveChildren)
            {
                _selectedNode.Children.Add(node);
                node.Parent = _selectedNode;
            }
            else
            {
                RegexTree.Add(node);
                node.Parent = null;
            }

            if (node.CanHaveChildren)
            {
                _selectedNode = node;
                ExpandNodeInTreeView(node);
            }

            UpdateRegexPreview();
        }

        private void ExpandNodeInTreeView(RegexNode node)
        {
            TreeViewItem FindItem(ItemsControl parent)
            {
                foreach (object item in parent.Items)
                {
                    TreeViewItem tvi = (TreeViewItem)parent.ItemContainerGenerator.ContainerFromItem(item);
                    if (tvi != null)
                    {
                        if (item == node) return tvi;
                        TreeViewItem found = FindItem(tvi);
                        if (found != null) return found;
                    }
                }
                return null;
            }

            TreeViewItem treeNode = FindItem(tv_Regex);
            if (treeNode != null)
            {
                treeNode.IsExpanded = true;
                treeNode.BringIntoView();
            }
        }


        private void UpdateRegexPreview()
        {
            string regex = string.Concat(RegexTree.Select(n => n.ToRegex()));
            rtb_Regex.SetText(regex);
        }

        #endregion



        //Properties
        private void tb_Value_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_selectedNode is RawRegexNode raw)
            {
                raw.Text = tb_Value.Text;
                UpdateRegexPreview();
            }
        }

        private void cb_Greedy_Checked(object sender, RoutedEventArgs e)
        {
            if (_selectedNode is RawRegexNode raw)
            {
                raw.IsCaseSensitive = cb_CaseSensitive.IsChecked ?? true;
                UpdateRegexPreview();
            }
        }

        private void b_RemoveComponent_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedNode == null) return;

            if (_selectedNode.Parent != null)
            {
                _selectedNode.Parent.Children.Remove(_selectedNode);
            }
            else
            {
                RegexTree.Remove(_selectedNode);
            }

            _selectedNode = null;
            UpdatePropertiesPanel();
            UpdateRegexPreview();
        }

        private void UpdatePropertiesPanel()
        {
            if (_selectedNode == null)
            {
                tb_Type.Text = "";
                tb_Value.Text = "";
                cb_CaseSensitive.IsChecked = false;

                tb_Value.IsEnabled = false;
                cb_CaseSensitive.IsEnabled = false;
                b_RemoveComponent.IsEnabled = false;
                return;
            }

            tb_Type.Text = _selectedNode.DisplayName;

            tb_Value.IsEnabled = _selectedNode is RawRegexNode;
            cb_CaseSensitive.IsEnabled = _selectedNode is RawRegexNode;

            tb_Value.Text = (_selectedNode as RawRegexNode)?.Text ?? "";
            cb_CaseSensitive.IsChecked = (_selectedNode as RawRegexNode)?.IsCaseSensitive ?? false;

            b_RemoveComponent.IsEnabled = true;
        }

        private void b_ReplaceMatchedText_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string pattern = rtb_Regex.GetPlainText().Trim();
                string replacement = rtb_Regex.GetPlainText().Trim();

                if (string.IsNullOrEmpty(pattern))
                    return;

                string inputText = rtb_Match.GetPlainText();

                string result = Regex.Replace(
                    inputText,
                    pattern,
                    replacement,
                    RegexHelper.Options
                );

                rtb_Match.SetText(result);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Regex Replace Error");
            }
        }

        private void b_BuildRegex_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
