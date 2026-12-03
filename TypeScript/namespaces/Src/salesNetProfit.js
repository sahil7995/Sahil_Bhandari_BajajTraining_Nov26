"use strict";
var ExternalSales;
(function (ExternalSales) {
    function salesNetProfit(cogs, sales, amount, gstPercent) {
        const profit = amount * (gstPercent / 100);
        const salesNetProfit = amount + profit;
        return salesNetProfit;
    }
    ExternalSales.salesNetProfit = salesNetProfit;
})(ExternalSales || (ExternalSales = {}));
var InternalSales;
(function (InternalSales) {
    function salesNetProfit(cogs, sales, amount) {
        const salesNetProfit = sales - cogs + amount;
        return salesNetProfit;
    }
    InternalSales.salesNetProfit = salesNetProfit;
})(InternalSales || (InternalSales = {}));
console.log(`\u20B9${ExternalSales.salesNetProfit(12000, 13000, 150000, 18)}`);
console.log(`\u20B9${InternalSales.salesNetProfit(12000, 13000, 150000)}`);
//# sourceMappingURL=salesNetProfit.js.map