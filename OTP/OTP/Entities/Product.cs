using Microsoft.EntityFrameworkCore;
using OTP.Entities;
using System.ComponentModel.DataAnnotations;

namespace OTP.Entities;

[Index(nameof(Article), IsUnique = true)]
public sealed class Product : Entity
{
    private readonly List<ProductMaterial> _norms = new();

    private Product()
    {
    }

    [Required]
    [MaxLength(200)]
    public string Name { get; private set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Article { get; private set; } = string.Empty;

    public IReadOnlyList<ProductMaterial> Norms => _norms;

    public static Product Create(string name, string article, IEnumerable<ProductMaterial> norms)
    {
        var product = new Product();
        product.Update(name, article, norms);
        return product;
    }

    public void Update(string name, string article, IEnumerable<ProductMaterial> norms)
    {
        var validName = Guard.NotBlank(name, "Название");
        var validArticle = Guard.NotBlank(article, "Артикул");
        var validNorms = Guard.NotNull(norms, nameof(norms)).ToList();

        if (validNorms.Count == 0)
        {
            throw new ArgumentException("Укажите хотя бы один материал, необходимый для изделия.");
        }

        Name = validName;
        Article = validArticle;
        _norms.Clear();
        _norms.AddRange(validNorms);
    }
}
