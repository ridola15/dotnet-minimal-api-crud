namespace TokoOnlineApi;

public class Produk
{
    public int Id {get; set;}
    public string Nama {get; set;} = string.Empty;
    public int Harga {get; set;}
    public int Stok {get; set;}
    public string Kategori { get; set;} = string.Empty;
}