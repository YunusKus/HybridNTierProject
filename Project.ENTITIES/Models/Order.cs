using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.ENTITIES.Models
{
    public class Order : BaseEntity
    {
        public string ShippingAddress { get; set; } //Kullanıcının siparisi talep ettigi (siparisin gonderilecegi) adres
        public string Email { get; set; } //Uye olmayan bir kullanıcının Email'i ozel olarak burada tutulur (Null gecildiyse anlayın ki kullanıcı uye olarak alısveris yapmıstır)
        public string NameDescription { get; set; } //Üye olmayan bir kullanıcının isim acıklaması burada tutulur (Null gecildiyse anlayın ki kullanıcı uye olarak alısveris yapmıstır)
        public decimal PriceOfOrder { get; set; } //Siparişin toplam fiyatı (Sepetin onaylanan fiyatı)

        public int? AppUserID { get; set; } //Null gecilebiliyorsa anlayın ki kullanıcı üye degildir

        //Relational Properties
        public virtual AppUser AppUser { get; set; }
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

    }
}
