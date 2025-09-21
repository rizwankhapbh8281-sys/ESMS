using System.Data;

namespace ESMS.Models
{
    public static class Common
    {
        public static List<T> ConvertToList<T>(DataTable dt)
        {
            var columnNames = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName.ToLower()).ToList();
            var properties = typeof(T).GetProperties();
            return dt.AsEnumerable().Select(row => {
                var objT = Activator.CreateInstance<T>();
                foreach (var pro in properties)
                {
                    if (columnNames.Contains(pro.Name.ToLower()))
                    {
                        try
                        {
                            pro.SetValue(objT, row[pro.Name]);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }
                    }
                }
                return objT;
            }).ToList();
        }
        private static String[] units = { "Zero", "One", "Two", "Three",
    "Four", "Five", "Six", "Seven", "Eight", "Nine", "Ten", "Eleven",
    "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen",
    "Seventeen", "Eighteen", "Nineteen" };
        private static String[] tens = { "", "", "Twenty", "Thirty", "Forty",
    "Fifty", "Sixty", "Seventy", "Eighty", "Ninety" };

        public static String ConvertAmount(double amount)
        {
            try
            {
                Int64 amount_int = (Int64)amount;
                Int64 amount_dec = (Int64)Math.Round((amount - (double)(amount_int)) * 100);
                String result = Convert(amount_int) + " Dollar" + (amount_int == 1 ? "" : "s");

                if (amount_dec > 0)
                {
                    result += " and " + Convert(amount_dec) + " Cent" + (amount_dec == 1 ? "" : "s");
                }

                return result + " Only.";
            }
            catch (Exception e)
            {
                // Handle exception if needed
            }
            return "";
        }

        public static String Convert(Int64 i)
        {
            if (i < 20)
            {
                return units[i];
            }
            if (i < 100)
            {
                return tens[i / 10] + ((i % 10 > 0) ? " " + Convert(i % 10) : "");
            }
            if (i < 1000)
            {
                return units[i / 100] + " Hundred"
                        + ((i % 100 > 0) ? " and " + Convert(i % 100) : "");
            }
            if (i < 1000000) // Change 100000 to 1000000 for thousands
            {
                return Convert(i / 1000) + " Thousand "
                        + ((i % 1000 > 0) ? " " + Convert(i % 1000) : "");
            }
            if (i < 1000000000) // Keep this for millions
            {
                return Convert(i / 1000000) + " Million "
                        + ((i % 1000000 > 0) ? " " + Convert(i % 1000000) : "");
            }
            return Convert(i / 1000000000) + " Billion "
                    + ((i % 1000000000 > 0) ? " " + Convert(i % 1000000000) : "");
        }

    }
}
