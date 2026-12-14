using System.Data;

namespace практ2
{
   
    public static class VisualArray
    {
        public static DataTable ToDataTable2D(int[,] mas)
        {
            
            DataTable table = new DataTable();
            int M = mas.GetLength(0); 
            int N = mas.GetLength(1); 

            
            for (int j = 0; j < N; j++)
            {
                table.Columns.Add("Столбец " + (j + 1), typeof(int));
            }

            
            for (int i = 0; i < M; i++)
            {
                DataRow row = table.NewRow();
                for (int j = 0; j < N; j++)
                {
                    row[j] = mas[i, j];
                }
                table.Rows.Add(row);
            }

            return table;
        }
    }
}