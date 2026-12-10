using System;

namespace BusinessObjects
{
    public abstract class Sweet : BusinessObject, IComparable<Sweet>
    {
        public string Name { get; set; }
        public double Weight { get; set; }
        public double SugarContent { get; set; }

        protected Sweet(string name, double weight, double sugarContent)
        {
            Name = name;
            Weight = weight;
            SugarContent = sugarContent;
        }

        public abstract string GetDescription();

        protected override void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name) || Name.Trim().Length < 2)
                AddRule(new BusinessRule(nameof(Name), "Название должно содержать минимум 2 символа."));

            if (double.IsNaN(Weight) || double.IsInfinity(Weight) || Weight <= 0 || Weight > 5000)
                AddRule(new BusinessRule(nameof(Weight), "Вес должен быть от 0.1 до 5000 г."));

            if (double.IsNaN(SugarContent) || double.IsInfinity(SugarContent) || SugarContent < 0 || SugarContent > 100)
                AddRule(new BusinessRule(nameof(SugarContent), "Содержание сахара должно быть от 0 до 100 г."));
        }

        public int CompareTo(Sweet other)
        {
            if (other == null) return 1;
            return Weight.CompareTo(other.Weight);
        }

        public override string ToString()
        {
            return $"{Name} ({GetDescription()}) | Вес: {Weight}г | Сахар: {SugarContent}г";
        }
    }
}
