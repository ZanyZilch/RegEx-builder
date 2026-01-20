using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RegEx.Models.Ast
{
    public abstract class RegexNode
    {
        public string DisplayName { get; set; }
        public ObservableCollection<RegexNode> Children { get; set; } = new ObservableCollection<RegexNode>();
        public RegexNode Parent { get; set; } = null;
        public virtual bool CanHaveChildren => false;
        protected RegexNode(string displayName)
        {
            DisplayName = displayName;
        }
        public abstract string ToRegex();
    }

}
