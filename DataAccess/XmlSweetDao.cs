using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using BusinessObjects;

namespace DataAccess
{
    public class XmlSweetDao : ISweetDao
    {
        private readonly string _catalogPath;

        public XmlSweetDao(string catalogPath = "sweets_catalog.xml")
        {
            _catalogPath = catalogPath;
            EnsureCatalogExists();
        }

        private void EnsureCatalogExists()
        {
            if (File.Exists(_catalogPath)) return;

            var doc = new XDocument(
                new XElement("SweetsCatalog",
                    new XElement("Sweet", new XAttribute("Type", "Chocolate"),
                        new XElement("Name", "Алёнка"),
                        new XElement("Weight", 15),
                        new XElement("Sugar", 8.5),
                        new XElement("Extra", "Молочный")),
                    new XElement("Sweet", new XAttribute("Type", "Chocolate"),
                        new XElement("Name", "Вдохновение"),
                        new XElement("Weight", 12),
                        new XElement("Sugar", 5.1),
                        new XElement("Extra", "Темный")),
                    new XElement("Sweet", new XAttribute("Type", "Caramel"),
                        new XElement("Name", "Барбарис"),
                        new XElement("Weight", 8),
                        new XElement("Sugar", 6.2),
                        new XElement("Extra", "Фруктовая")),
                    new XElement("Sweet", new XAttribute("Type", "Marshmallow"),
                        new XElement("Name", "Шармэль"),
                        new XElement("Weight", 35),
                        new XElement("Sugar", 22.0),
                        new XElement("Extra", "true"))
                )
            );
            doc.Save(_catalogPath);
        }

        public List<Sweet> LoadCatalog()
        {
            var doc = XDocument.Load(_catalogPath);
            var list = new List<Sweet>();

            foreach (var el in doc.Root.Elements("Sweet"))
            {
                string type = el.Attribute("Type").Value;
                string name = el.Element("Name").Value;
                double weight = double.Parse(el.Element("Weight").Value, CultureInfo.InvariantCulture);
                double sugar = double.Parse(el.Element("Sugar").Value, CultureInfo.InvariantCulture);
                string extra = el.Element("Extra").Value;

                Sweet sweet;
                switch (type)
                {
                    case "Chocolate":
                        sweet = new ChocolateCandy(name, weight, sugar, extra);
                        break;
                    case "Caramel":
                        sweet = new CaramelCandy(name, weight, sugar, extra);
                        break;
                    case "Marshmallow":
                        sweet = new Marshmallow(name, weight, sugar, bool.Parse(extra));
                        break;
                    default:
                        throw new InvalidDataException($"Неизвестный тип сладости: {type}");
                }
                list.Add(sweet);
            }
            return list;
        }

        public void AddSweetToCatalog(Sweet sweet)
        {
            var doc = XDocument.Load(_catalogPath);
            string type;
            string extra;

            if (sweet is ChocolateCandy choc)
            {
                type = "Chocolate";
                extra = choc.ChocolateType;
            }
            else if (sweet is CaramelCandy car)
            {
                type = "Caramel";
                extra = car.Filling;
            }
            else if (sweet is Marshmallow marsh)
            {
                type = "Marshmallow";
                extra = marsh.IsGlazed.ToString().ToLower();
            }
            else
            {
                throw new InvalidDataException("Неподдерживаемый класс сладости.");
            }

            doc.Root.Add(new XElement("Sweet",
                new XAttribute("Type", type),
                new XElement("Name", sweet.Name.Trim()),
                new XElement("Weight", sweet.Weight.ToString(CultureInfo.InvariantCulture)),
                new XElement("Sugar", sweet.SugarContent.ToString(CultureInfo.InvariantCulture)),
                new XElement("Extra", extra.Trim())
            ));

            doc.Save(_catalogPath);
        }
        public void RemoveSweetFromCatalog(string sweetName)
        {
            var doc = XDocument.Load(_catalogPath);
            var target = doc.Root.Elements("Sweet")
                .FirstOrDefault(el => string.Equals(el.Element("Name")?.Value, sweetName, System.StringComparison.OrdinalIgnoreCase));

            if (target != null)
            {
                target.Remove();
                doc.Save(_catalogPath);
            }
        }

        public void SaveGiftReport(GiftBox gift, string filePath)
        {
            var doc = new XDocument(
                new XElement("NewYearGift",
                    new XAttribute("Name", gift.BoxName),
                    new XAttribute("TotalWeight", gift.GetTotalWeight()),
                    gift.Select(s => new XElement("Item",
                        new XAttribute("Name", s.Name),
                        new XAttribute("Description", s.GetDescription()),
                        new XAttribute("Weight", s.Weight),
                        new XAttribute("Sugar", s.SugarContent)))
                )
            );
            doc.Save(filePath);
        }
    }
}
