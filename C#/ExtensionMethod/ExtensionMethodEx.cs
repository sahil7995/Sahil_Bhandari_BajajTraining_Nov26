namespace ExtensionMethod;

internal static class ExtensionMethodEx //all extension method must be written in static class which suggest all extension method will be static
{
    public static double SalesNetProfit(this Sales salesdouble,double cogs,double expense, double actualSales,int gstPercentage) //method's first parameter should be the class object for which you want to add extension with 'this' keyword for extension method
    {
        double gstAmount=(actualSales+gstPercentage)/100;
        return actualSales - (cogs + expense + gstAmount);

    }

}
