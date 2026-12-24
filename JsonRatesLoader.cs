namespace CurrencyConverterApplication
{
    internal class JsonRatesLoader : IRatesLoader
    {
        public int Load()
        {
            return AutoRatesLoader.Load();
        }
    }
}