using System.ComponentModel.DataAnnotations;

namespace InventoryApp.Models  // 
{
    public class Urun
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Ürün adı zorunludur.")]
        [Display(Name = "Ürün Adı")]
        public string Ad { get; set; }

        [Display(Name = "Kategori")]
        public string Kategori { get; set; }

        [Range(0, 1000000)]
        [Display(Name = "Fiyat (₺)")]
        public decimal Fiyat { get; set; }

        [Display(Name = "Stok Adedi")]
        public int StokMiktari { get; set; }

        [Display(Name = "Kayıt Tarihi")]
        [DataType(DataType.Date)]
        public DateTime KayitTarihi { get; set; } = DateTime.Now;
    }
}