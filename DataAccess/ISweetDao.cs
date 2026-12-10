using System.Collections.Generic;
using BusinessObjects;

namespace DataAccess
{
    public interface ISweetDao
    {
        List<Sweet> LoadCatalog();
        void AddSweetToCatalog(Sweet sweet);
        void RemoveSweetFromCatalog(string sweetName);
        void SaveGiftReport(GiftBox gift, string filePath);
    }
}
