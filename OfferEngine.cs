using System;
using System.Collections.Generic;
using System.Linq;

public class OfferEngine
{

    private readonly List<IOfferRule> _rules;

    public OfferEngine()
    {
        _rules = new List<IOfferRule>()
        {
             new OFR001(),
             new OFR002(),
             new OFR003()

        };

    }
    public double GetDiscountPercentage(Package package)
    {
        if (package == null || string.IsNullOrWhiteSpace(package.OfferCode))
            return 0;

        string code = package.OfferCode.Trim().ToUpper();

        var rule = _rules.FirstOrDefault(r =>
            string.Equals(r.OfferCode, code, StringComparison.OrdinalIgnoreCase));

        if (rule == null)
            return 0;

        return rule.GetDiscountPercentage(package);
    }
}