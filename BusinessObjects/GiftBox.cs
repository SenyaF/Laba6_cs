using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace BusinessObjects
{
    public class GiftBox : BusinessObject, IEnumerable<Sweet>
    {
        public string BoxName { get; set; }
        private readonly List<Sweet> _sweets = new List<Sweet>();

        public GiftBox(string boxName)
        {
            BoxName = boxName;
        }

        public void AddSweet(Sweet sweet)
        {
            if (!sweet.IsValid())
                throw new System.ArgumentException(string.Join("; ", sweet.BrokenRules.Select(r => r.ErrorMessage)));
            _sweets.Add(sweet);
        }

        public void RemoveSweet(Sweet sweet) => _sweets.Remove(sweet);

        public double GetTotalWeight() => _sweets.Sum(s => s.Weight);

        public void SortByWeight() => _sweets.Sort();

        public void SortBySugar() => _sweets.Sort((s1, s2) => s1.SugarContent.CompareTo(s2.SugarContent));

        public List<Sweet> FindBySugarRange(double minSugar, double maxSugar) =>
            _sweets.Where(s => s.SugarContent >= minSugar && s.SugarContent <= maxSugar).ToList();

        protected override void Validate()
        {
            if (string.IsNullOrWhiteSpace(BoxName))
                AddRule(new BusinessRule(nameof(BoxName), "Укажите название подарка."));
            if (!_sweets.Any())
                AddRule(new BusinessRule("Sweets", "Подарок не может быть пустым."));
        }

        public IEnumerator<Sweet> GetEnumerator() => _sweets.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
