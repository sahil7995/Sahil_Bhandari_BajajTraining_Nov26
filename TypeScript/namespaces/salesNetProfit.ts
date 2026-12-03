namespace ExternalSales {
  export function salesNetProfit(
    cogs: number,
    sales: number,
    amount: number,
    gstPercent: number
  ) {
    const profit = amount * (gstPercent / 100);
    const salesNetProfit = amount + profit;
    return salesNetProfit;
  }
}

namespace InternalSales {
  export function salesNetProfit(
    cogs: number,
    sales: number,
    amount: number
  ) {
    const salesNetProfit = sales - cogs + amount;
    return salesNetProfit;
  }
}

console.log(`\u20B9${ExternalSales.salesNetProfit(12000, 13000, 150000, 18)}`);
console.log(`\u20B9${InternalSales.salesNetProfit(12000, 13000, 150000)}`);