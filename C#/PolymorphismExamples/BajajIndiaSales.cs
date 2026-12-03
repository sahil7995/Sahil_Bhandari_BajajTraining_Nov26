namespace PolymorphismExamples;

internal class BajajIndiaSales
{
    /// <summary>
    /// Use this method for internal sales net profit calculation wihtout GST
    /// </summary>
    /// <param name="cogs">Cost of Goods and Services</param>
    /// <param name="expense">Expense done during the sales period or other costs</param>
    /// <param name="actualSales">This is incoming money from the sales </param>
    /// <returns>Sales Net Profit without GST Amount</returns>
    public double SalesNetProfit(double cogs, double expense, double actualSales) //this is for interanl sales
    {
        return actualSales - (cogs + expense);
    }

    /// <summary>
    /// Use this method for external sales net profit calculation wiht GST
    /// </summary>
    /// <param name="cogs">Cost of Goods and Services</param>
    /// <param name="expense">Expense done during the sales period or other costs</param>
    /// <param name="actualSales">This is incoming money from the sales </param>
    /// <param name="gstPercentage">This is field wise GST Percentage</param>
    /// <returns>Sales Net Profit without GST Amount</returns>
    public double SalesNetProfit(double cogs, double expense, double actualSales,int gstPercentage) //this is for external sales
    {
        double gstAmount = (actualSales * gstPercentage) / 100;
        return actualSales - (cogs + expense+gstAmount);
    }

    public virtual double NriCountryWiseExtraCharges(string Country="Gulf") // default value parameter
    {
        if (Country == "Gulf")
        {
            return 1000;
        }
        return 2000;
    }
}

internal class BajajNriSales : BajajIndiaSales
{
    public double SalesNetProfit(double cogs, double expense, double actualSales, int gstPercentage, double nriCharges) 
    {
        double gstAmount = (actualSales * gstPercentage) / 100;
        double nriShareToGov = (nriCharges * 20) / 100;
        return (actualSales+nriCharges) - (cogs + expense + gstAmount+nriShareToGov);
    }

    public override double NriCountryWiseExtraCharges(string Country = "Gulf")
    {
        //return base.NriCountryWiseExtraCharges(Country); // base is referring to base class or parent class(same as super in java)

        return 2500;
    }


}
