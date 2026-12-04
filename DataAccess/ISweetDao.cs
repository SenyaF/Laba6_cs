using System.Collections.Generic;
using BusinessObjects;

namespace DataAccess
{
    public interface ISweetDao
    {
        List<Sweet> LoadCatalog();
        void SaveGiftReport(GiftBox gift, string filePath);
    }
}
