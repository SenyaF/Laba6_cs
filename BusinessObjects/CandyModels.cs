namespace BusinessObjects
{
    public class ChocolateCandy : Sweet
    {
        public string ChocolateType { get; set; }

        public ChocolateCandy(string name, double weight, double sugarContent, string chocolateType)
            : base(name, weight, sugarContent)
        {
            ChocolateType = chocolateType;
        }

        public override string GetDescription() => $"Шоколадная ({ChocolateType})";
    }

    public class CaramelCandy : Sweet
    {
        public string Filling { get; set; }

        public CaramelCandy(string name, double weight, double sugarContent, string filling)
            : base(name, weight, sugarContent)
        {
            Filling = filling;
        }

        public override string GetDescription() => $"Карамель ({Filling})";
    }

    public class Marshmallow : Sweet
    {
        public bool IsGlazed { get; set; }

        public Marshmallow(string name, double weight, double sugarContent, bool isGlazed)
            : base(name, weight, sugarContent)
        {
            IsGlazed = isGlazed;
        }

        public override string GetDescription() => IsGlazed ? "Зефир в глазури" : "Классический зефир";
    }
}
