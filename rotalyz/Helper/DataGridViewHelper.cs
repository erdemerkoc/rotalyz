using System.Windows.Forms;

namespace rotalyz.Helpers
{
    public static class DataGridViewHelper
    {
        public static void SetColumnHeaders(
            DataGridView grid,
            params (string ColumnName, string HeaderText)[] headers)
        {
            foreach (var (columnName, headerText) in headers)
            {
                if (grid.Columns[columnName] is DataGridViewColumn column)
                {
                    column.HeaderText = headerText;
                }
            }
        }
    }
}
