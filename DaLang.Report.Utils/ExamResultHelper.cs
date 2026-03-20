using DaLang.Report.Entity.Dtos;
using System.Data;

namespace DaLang.Report.Utils;

public class ExamResultHelper
{
    public static DataTable ChangeRoutineTable(List<ExamResultDto> resultList, string cols = "ItemResult")
    {
        var dt = new DataTable();
        if (resultList != null && resultList.Count > 0)
        {
            var createCols = cols.Split(',');
            foreach (var col in createCols)
            {
                var columns = resultList.Select(v => $"Item_{v.ItemCode}_{v.ItemName}_{col}").Distinct().ToList();
                foreach (var column in columns)
                    dt.Columns.Add(column);
            }



            var row = dt.NewRow();

            foreach (var r in resultList)
            {
                foreach (var col in createCols)
                {
                    var val = r.GetType().GetProperty(col).GetValue(r, null);
                    row[$"Item_{r.ItemCode}_{r.ItemName}_{col}"] = val;
                }
            }

            dt.Rows.Add(row);
        }
        return dt;
    }
}
