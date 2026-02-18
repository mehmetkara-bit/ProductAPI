using ProductAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Swagger servisini ekle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Geliştirme ortamında Swagger'ı aktif et
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection(); //burada taraycı sıkınıtısı oluyor, istersen kaldır.

// 📦 Ürün listesi
var products = new List<Product>
{
    new Product { Id = 1, Name = "Laptop", Price = 15000, Stock = 10, Description = "Gaming Laptop" },
    new Product { Id = 2, Name = "Mouse", Price = 500, Stock = 50, Description = "Wireless Mouse" },
    new Product { Id = 3, Name = "Keyboard", Price = 1000, Stock = 30, Description = "Mechanical Keyboard" }
};

// 🟢 GET: Tüm ürünler
app.MapGet("/api/products", () =>
{
    return Results.Ok(products);
})
.WithName("GetProducts");

// 🟢 GET: ID'ye göre ürün
app.MapGet("/api/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    return product is null ? Results.NotFound() : Results.Ok(product);
})
.WithName("GetProductById");

// 🟡 POST: Yeni ürün ekle
app.MapPost("/api/products", (Product newProduct) =>
{
    newProduct.Id = products.Max(p => p.Id) + 1;
    products.Add(newProduct);
    return Results.Created($"/api/products/{newProduct.Id}", newProduct);
})
.WithName("CreateProduct");

// 🔵 PUT: Ürün güncelle
app.MapPut("/api/products/{id}", (int id, Product updatedProduct) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product is null) return Results.NotFound();
    
    product.Name = updatedProduct.Name;
    product.Price = updatedProduct.Price;
    product.Description = updatedProduct.Description;
    product.Stock = updatedProduct.Stock;
    
    return Results.NoContent();
})
.WithName("UpdateProduct");

// 🔴 DELETE: Ürün sil
app.MapDelete("/api/products/{id}", (int id) =>
{
    var product = products.FirstOrDefault(p => p.Id == id);
    if (product is null) return Results.NotFound();
    
    products.Remove(product);
    return Results.NoContent();
})
.WithName("DeleteProduct");

app.Run();
