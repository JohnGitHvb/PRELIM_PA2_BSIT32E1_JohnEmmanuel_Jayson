using SampleWishlistCRUDAPI.Models;
using System.Xml.Linq;

namespace SampleWishlistCRUDAPI.Data
{
    public class WishlistRepository
    {
        private static readonly List<WishlistItem> Items = new();
        private static int _nextId = 1;

        public static List<WishlistItem> GetAll() => Items;

        public static WishlistItem? GetById(int id) =>
            Items.FirstOrDefault(i => i.Id == id);

        public static WishlistItem Create(WishlistItem item)
        {
            item.Id = _nextId++;
            Items.Add(item);
            return item;
        }

        public static bool Delete(int id)
        {
            var item = GetById(id);
            if (item == null) return false;

            Items.Remove(item);
            return true;
        }
    }
}
