public class CostCalculatorService
{
    private readonly OfferEngine _offerEngine;

    public CostCalculatorService()
    {
        _offerEngine = new OfferEngine();
    }

    public (double discount, double finalCost) Calculate(double baseCost, Package pkg)
    {
        double initialCost = baseCost + (pkg.Weight * 10) + (pkg.Distance * 5);

        double discountPercent = _offerEngine.GetDiscountPercentage(pkg);   
        double discountAmount = initialCost * discountPercent;              

        double finalCost = initialCost - discountAmount;                    

        return (discountAmount, finalCost);
    }
}