using System;

namespace CurrencyConverterApplication
{
    internal abstract class CurrencyConversionBase
    {
        public abstract decimal Convert(
            decimal amount,
            decimal fromRate,
            decimal toRate);
    }

    internal class DailyCurrencyConverter : CurrencyConversionBase
    {
        public override decimal Convert(
            decimal amount,
            decimal fromRate,
            decimal toRate)
        {
            if (fromRate <= 0 || toRate <= 0)
            {
                throw new ArgumentException("سعر العملة غير صالح");
            }

            return amount * toRate / fromRate;
        }
    }
}