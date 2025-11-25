using dotless.Core.Parser.Functions;
using dotless.Core.Parser.Infrastructure.Nodes;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace Entidades.Helpers
{
    public class ListtoTreeConverter
    {
        public List<BETreeView> ToTree(List<BETreeView> items, string parentId)
        {
            return items
                .Where(o => o.parentId == parentId)
                .Select(o => new BETreeView
                {
                    id = o.id,
                    text = o.text,
                    parentId = o.parentId,
                    hasChildren = o.hasChildren,
                    @checked = o.@checked,
                    expanded = true,
                    isDisabled = o.isDisabled,
                    title = o.title,
                    items = ToTree(items, o.id)
                })
                .ToList();
        }
    }
}
