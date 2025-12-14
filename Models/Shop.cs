using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Collections.Generic;

namespace RustiAdrianLab7.Models
{
    public class Shop
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ShopName { get; set; }
        public string Adress { get; set; }

        public string ShopDetails
        {
            get { return ShopName + " - " + Adress; }
        }

        [OneToMany]
        public List<ShopList> ShopLists { get; set; }
    }
}