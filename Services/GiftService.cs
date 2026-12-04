using System;
using System.Collections.Generic;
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
                string errors = string.Join("\n", CurrentGift.BrokenRules.Select(r => r.ErrorMessage));
                throw new InvalidOperationException($"Ошибка валидации подарка:\n{errors}");
            }
            _sweetDao.SaveGiftReport(CurrentGift, filePath);
        }
    }
}
