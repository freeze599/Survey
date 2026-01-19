using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Survey2_res.Lib
{
    public class Helper
    {
        public void ReloadGrid<T>(DataGridView gridName, List<T> dataSource, List<int> hideCollIdx = null, bool hasDeleteAction = false, bool hasUpdateAction = false) where T : class
        {
            try
            {
                gridName.DataSource = null;
                gridName.Columns.Clear();
                gridName.DataSource = dataSource;

                if (hideCollIdx != null && hideCollIdx.Count > 0)
                {
                    foreach (int idx in hideCollIdx)
                    {
                        gridName.Columns[idx].Visible = false;
                    }
                }

                if (hasDeleteAction)
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Actions";
                    btnDelete.Name = "btnDelete";
                    btnDelete.Text = "Delete";
                    btnDelete.UseColumnTextForButtonValue = true;
                    gridName.Columns.Add(btnDelete);
                }
                if (hasUpdateAction)
                {
                    DataGridViewButtonColumn btnUpdate = new DataGridViewButtonColumn();
                    btnUpdate.HeaderText = "Actions";
                    btnUpdate.Name = "btnUpdate";
                    btnUpdate.Text = "Update";
                    btnUpdate.UseColumnTextForButtonValue = true;
                    gridName.Columns.Add(btnUpdate);
                }
            }
            catch { throw; }
        }
    }
}
