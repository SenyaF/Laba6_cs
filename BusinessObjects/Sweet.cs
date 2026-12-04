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
            if (string.IsNullOrWhiteSpace(Name))
                AddRule(new BusinessRule(nameof(Name), "Название сладости не может быть пустым."));
            if (Weight <= 0)
                AddRule(new BusinessRule(nameof(Weight), "Вес должен быть больше 0 г."));
            if (SugarContent < 0)
                AddRule(new BusinessRule(nameof(SugarContent), "Содержание сахара не может быть отрицательным."));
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
