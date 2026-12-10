using System.Collections.Generic;
using BusinessObjects;

namespace Services
{
    public interface IGiftService
    {
        List<Sweet> GetAvailableSweets();
        void CreateNewCatalogSweet(string type, string name, string weightText, string sugarText, string extra, bool isGlazed);
        void DeleteCatalogSweet(Sweet sweet);
        GiftBox CurrentGift { get; }
        void CreateNewGift(string boxName);
        void AddSweetToGift(Sweet sweet);
        void RemoveSweetFromGift(Sweet sweet);
        double GetTotalWeight();
        void SortGiftBySugar();
        void SortGiftByWeight();
        List<Sweet> FilterBySugar(double min, double max);
        void ExportGiftToXml(string filePath);
    }
}
