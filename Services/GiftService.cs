using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BusinessObjects;
using DataAccess;

namespace Services
{
    public class GiftService : IGiftService
    {
        private readonly ISweetDao _sweetDao;
        public GiftBox CurrentGift { get; private set; }

        public GiftService()
        {
            _sweetDao = new XmlSweetDao();
            CurrentGift = new GiftBox("Сладкий сундучок 2026");
        }

        public List<Sweet> GetAvailableSweets() => _sweetDao.LoadCatalog();

        public void CreateNewCatalogSweet(string type, string name, string weightText, string sugarText, string extra, bool isGlazed)
        {
           
            string normWeight = (weightText ?? "").Trim().Replace(',', '.');
            string normSugar = (sugarText ?? "").Trim().Replace(',', '.');

            if (!double.TryParse(normWeight, NumberStyles.Float, CultureInfo.InvariantCulture, out double weight))
                throw new ArgumentException("Вес должен быть корректным числом (например, 15.5).");

            if (!double.TryParse(normSugar, NumberStyles.Float, CultureInfo.InvariantCulture, out double sugar))
                throw new ArgumentException("Содержание сахара должно быть корректным числом (например, 8.2).");

            
            var existing = _sweetDao.LoadCatalog();
            if (existing.Any(s => string.Equals(s.Name.Trim(), (name ?? "").Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException($"Сладость с названием «{name.Trim()}» уже есть в каталоге.");

            
            Sweet newSweet;
            switch (type)
            {
                case "Шоколадная":
                    newSweet = new ChocolateCandy(name, weight, sugar, extra);
                    break;
                case "Карамель":
                    newSweet = new CaramelCandy(name, weight, sugar, extra);
                    break;
                case "Зефир":
                    newSweet = new Marshmallow(name, weight, sugar, isGlazed);
                    break;
                default:
                    throw new ArgumentException("Выберите корректный тип сладости.");
            }

            if (!newSweet.IsValid())
            {
                string errors = string.Join("\n• ", newSweet.BrokenRules.Select(r => r.ErrorMessage));
                throw new ArgumentException($"Обнаружены ошибки в данных:\n• {errors}");
            }

            _sweetDao.AddSweetToCatalog(newSweet);
        }
        public void DeleteCatalogSweet(Sweet sweet)
        {
            if (sweet == null)
                throw new ArgumentException("Выберите сладость для удаления из каталога.");

            _sweetDao.RemoveSweetFromCatalog(sweet.Name);
        }

        public void CreateNewGift(string boxName) => CurrentGift = new GiftBox(boxName);

        public void AddSweetToGift(Sweet sweet) => CurrentGift.AddSweet(sweet);

        public void RemoveSweetFromGift(Sweet sweet) => CurrentGift.RemoveSweet(sweet);

        public double GetTotalWeight() => CurrentGift.GetTotalWeight();

        public void SortGiftBySugar() => CurrentGift.SortBySugar();

        public void SortGiftByWeight() => CurrentGift.SortByWeight();

        public List<Sweet> FilterBySugar(double min, double max) => CurrentGift.FindBySugarRange(min, max);

        public void ExportGiftToXml(string filePath)
        {
            if (!CurrentGift.IsValid())
            {
                string errors = string.Join("\n• ", CurrentGift.BrokenRules.Select(r => r.ErrorMessage));
                throw new InvalidOperationException($"Ошибка валидации подарка:\n• {errors}");
            }
            _sweetDao.SaveGiftReport(CurrentGift, filePath);
        }
    }
}
