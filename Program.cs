var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var daftarProduk = new List<TokoOnlineApi.Produk>
{
    new TokoOnlineApi.Produk { Id = 1, Nama = "Kemeja", Kategori = "Pakaian", Harga = 1000000, Stok = 20},
    new TokoOnlineApi.Produk { Id = 2, Nama = "Celana", Kategori = "Pakaian", Harga = 1300000, Stok = 20},
    new TokoOnlineApi.Produk { Id = 3, Nama = "Sepatu", Kategori = "Pakaian",  Harga = 5000000, Stok = 20}
};

app.MapGet("/api/produk/{id}", (int id) =>
{
    var Produk = daftarProduk.FirstOrDefault(x => x.Id == id);
    if (Produk == null)
    {
        return Results.NotFound(new{message = $"Produk gak ditemukan"});
    }
    return Results.Ok(Produk);

});

app.MapGet("/api/produk/kategori/{namaKategori}", (string namaKategori) =>
{
    var produkKategori = daftarProduk.Where(x => x.Kategori.ToLower() == namaKategori.ToLower()).ToList();
    if(produkKategori == null || produkKategori.Count == 0)
    {
        return Results.NotFound(new{message = $"Produk gak ditemukan"});
    }
    else
    {
        return Results.Ok(produkKategori);
    }
});

app.MapPost("/api/Produk", (TokoOnlineApi.Produk produkBaru) =>
{
    produkBaru.Id = daftarProduk.Count +1;
    daftarProduk.Add(produkBaru);
    return Results.Created($"/api/produk/{produkBaru.Id}", produkBaru);
});

app.MapPut("/api/Produk/{id}", (int id, TokoOnlineApi.Produk updateProduk) =>
{
    var produk = daftarProduk.FirstOrDefault(x => x.Id == id);
    if(produk == null)
    {
        return Results.NotFound(new{message = $"Produk gak ditemukan"});
    }
    produk.Nama = updateProduk.Nama;
    produk.Harga = updateProduk.Harga;
    produk.Stok = updateProduk.Stok;
    produk.Kategori = updateProduk.Kategori;

    return Results.Ok(produk);
});

app.MapDelete("/api/Produk/{id}", (int id) =>
{
    var produk = daftarProduk.FirstOrDefault(x => x.Id == id);
    if(produk == null)
    {
        return Results.NotFound(new{message = $"Produk gak ditemukan"});
    }
    daftarProduk.Remove(produk);
    return Results.NoContent();
});


app.Run();
