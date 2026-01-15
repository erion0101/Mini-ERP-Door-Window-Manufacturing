using Application.Features.Commands.Command;
using Application.DTOs;
using Domain.Interfaces.Repository;
using Application.PipelineBehaviors;
using Domain.Entites;
using Domain.Enum;
using MediatR;
using Infrastruction.dbContext;
using Microsoft.EntityFrameworkCore;
using Application.Services.IService;

namespace Application.Features.Commands.Handler;

/// <summary>
/// Handler për CreateProductCommand - krijon Product me materiale dhe StockTransactions.
/// Code gjenerohet automatikisht, Quantity e materialeve llogaritet bazuar në Width/Height,
/// Price llogaritet bazuar në koston e materialeve.
/// </summary>
public class CreateProductHandler : IRequestHandler<CreateProductCommand, Result<CreateProductResult>>
{
    private readonly IProductRepository _productRepository;
    private readonly IMaterialRepository _materialRepository;
    private readonly ApplicationDbContext _context;
    private readonly IAuditLogService _auditLogService;

    private const decimal MARKUP_PERCENTAGE = 0.30m; // 30% markup mbi koston e materialeve

    public CreateProductHandler(
        IProductRepository productRepository,
        IMaterialRepository materialRepository,
        ApplicationDbContext context,
        IAuditLogService auditLogService)
    {
        _productRepository = productRepository;
        _materialRepository = materialRepository;
        _context = context;
        _auditLogService = auditLogService;
    }

    public async Task<Result<CreateProductResult>> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        // Validim: Duhet të ketë të paktën një material
        if (request.MaterialIds == null || !request.MaterialIds.Any())
        {
            return Result<CreateProductResult>.Failure("Product duhet të ketë të paktën një material.");
        }

        // Validim: Kontrollo nëse të gjitha materialet ekzistojnë (me Category të ngarkuar)
        var materials = await _context.Materials
            .Include(m => m.Category)
            .Where(m => request.MaterialIds.Contains(m.Id))
            .ToListAsync(cancellationToken);

        if (materials.Count != request.MaterialIds.Count)
        {
            return Result<CreateProductResult>.Failure("Një ose më shumë materiale nuk u gjetën.");
        }

        // Validim: Kontrollo që materialet të kenë kategori të ndryshme (jo duplicate)
        var materialCategoryIds = materials.Select(m => m.CategoryId).ToList();
        var duplicateCategoryIds = materialCategoryIds
            .GroupBy(c => c)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicateCategoryIds.Any())
        {
            var duplicateCategoryNames = materials
                .Where(m => duplicateCategoryIds.Contains(m.CategoryId))
                .Select(m => m.Category.Name)
                .Distinct()
                .ToList();
            
            return Result<CreateProductResult>.Failure(
                $"Nuk lejohet të ketë më shumë se 1 material të së njëjtës kategori. Kategoritë e dubluara: {string.Join(", ", duplicateCategoryNames)}");
        }

        // Validim: Kontrollo që materialet kanë kategori të definuar
        foreach (var material in materials)
        {
            if (material.Category == null)
            {
                return Result<CreateProductResult>.Failure(
                    $"Material '{material.Name}' (Code: {material.Code}) nuk ka kategori të definuar.");
            }
        }

        // Kategoritë e kërkuara bazuar në ProductCategory (CodePrefix)
        var requiredCategoryPrefixes = GetRequiredCategoryPrefixesForProduct(request.Category);
        
        // Kontrollo që të gjitha kategoritë e kërkuara të jenë të pranishme
        var presentCategoryPrefixes = materials
            .Where(m => m.Category != null)
            .Select(m => m.Category!.CodePrefix.ToUpperInvariant())
            .Distinct()
            .ToList();

        var missingCategoryPrefixes = requiredCategoryPrefixes
            .Where(rc => !presentCategoryPrefixes.Contains(rc.ToUpperInvariant()))
            .ToList();

        if (missingCategoryPrefixes.Any())
        {
            return Result<CreateProductResult>.Failure(
                $"Kategoritë e munguara për {request.Category}: {string.Join(", ", missingCategoryPrefixes)}");
        }

        // Gjenero Code automatikisht: CATEGORY-YYYYMMDD-XXXXX (p.sh. WINDOW-20240115-A1B2C)
        var categoryPrefix = request.Category == ProductCategory.Door ? "DOOR" : "WINDOW";
        var datePrefix = DateTime.UtcNow.ToString("yyyyMMdd");
        var randomSuffix = Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
        var generatedCode = $"{categoryPrefix}-{datePrefix}-{randomSuffix}";

        // Kontrollo nëse Code ekziston (pak e mundur, por për siguri)
        var existingProduct = await _productRepository.GetByCodeAsync(generatedCode, cancellationToken);
        if (existingProduct != null)
        {
            // Nëse ekziston, gjenero një tjetër
            randomSuffix = Guid.NewGuid().ToString().Substring(0, 5).ToUpper();
            generatedCode = $"{categoryPrefix}-{datePrefix}-{randomSuffix}";
        }

        // Llogarit siperfaqen në m² (width dhe height në mm, konverto në m)
        var areaInSquareMeters = (request.Width / 1000m) * (request.Height / 1000m);
        
        // Llogarit perimeter në m (për profile alumini)
        var perimeterInMeters = 2 * ((request.Width / 1000m) + (request.Height / 1000m));

        // Llogarit quantity dhe kosto totale për çdo material
        decimal totalCost = 0;
        var productMaterials = new List<ProductMaterial>();

        foreach (var material in materials)
        {
            decimal quantity = 0;
            
            // Llogarit quantity bazuar në njësinë e materialit
            switch (material.Unit.ToLower())
            {
                case "meter katror":
                case "m²":
                case "square meter":
                case "sqm":
                    // Për xham dhe pllaka - përdor siperfaqe
                    quantity = areaInSquareMeters;
                    break;
                    
                case "meter":
                case "m":
                    // Për profile dhe rezina - përdor perimeter
                    quantity = perimeterInMeters;
                    break;
                    
                case "piece":
                case "copë":
                case "pcs":
                    // Për hardware (vara, kyçe, etj.) - përdor 1 ose bazuar në kategori
                    if (request.Category == ProductCategory.Door)
                    {
                        quantity = 3; // 3 pjesë hardware për dyer (2 vara + 1 kyç)
                    }
                    else // Window
                    {
                        quantity = 2; // 2 pjesë hardware për dritare (vara)
                    }
                    break;
                    
                case "paketë":
                case "pack":
                    quantity = 1; // 1 paketë
                    break;
                    
                default:
                    // Default: përdor siperfaqe
                    quantity = areaInSquareMeters;
                    break;
            }

            // Llogarit kosto për këtë material
            var materialCost = (material.PurchasePrice ?? 0) * quantity;
            totalCost += materialCost;

            // Krijo ProductMaterial me notes nga Description i materialit
            var productMaterial = new ProductMaterial
            {
                Id = Guid.NewGuid(),
                ProductId = Guid.Empty, // Do të vendoset pas krijimit të Product
                MaterialId = material.Id,
                Quantity = quantity,
                Notes = material.Description ?? $"{material.Name} - {quantity} {material.Unit}",
                CreatedAt = DateTime.UtcNow
            };
            productMaterials.Add(productMaterial);
        }

        // Llogarit Price bazuar në totalCost + markup (30%)
        var calculatedPrice = totalCost * (1 + MARKUP_PERCENTAGE);

        // Krijo Product të ri
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Code = generatedCode,
            Name = request.Name,
            Description = request.Description,
            Category = request.Category.ToString(), // Convert enum në string
            Unit = "Piece",
            Price = Math.Round(calculatedPrice, 2),
            Cost = Math.Round(totalCost, 2),
            Width = request.Width,
            Height = request.Height,
            GlassType = request.GlassType,
            StockQuantity = 0, // Product është specifikim, jo stok item (make-to-order)
            MinimumStockLevel = null, // Nuk zbatohet për make-to-order
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Vendos ProductId në ProductMaterials
        foreach (var pm in productMaterials)
        {
            pm.ProductId = product.Id;
            product.ProductMaterials.Add(pm);
        }

        // Ruaj Product dhe ProductMaterials në databazë
        // IMPORTANT: Product është vetëm specifikim prodhimi, materialet NUK konsumohen këtu
        // Materialet do të konsumohen kur WorkOrder fillon (StartWorkOrderHandler)
        var createdProduct = await _productRepository.CreateAsync(product, cancellationToken);

        // Krijo audit log
        await _auditLogService.LogActionAsync(
            entityName: "Product",
            entityId: createdProduct.Id.ToString(),
            action: "Create",
            description: $"Product '{createdProduct.Name}' (Code: {createdProduct.Code}) u krijua me {materials.Count} materiale. Çmim: {calculatedPrice:F2}",
            newValues: new
            {
                Id = createdProduct.Id,
                Code = createdProduct.Code,
                Name = createdProduct.Name,
                Category = createdProduct.Category,
                Width = createdProduct.Width,
                Height = createdProduct.Height,
                Price = createdProduct.Price,
                MaterialsCount = materials.Count
            },
            cancellationToken: cancellationToken);

        var result = new CreateProductResult(
            ProductId: createdProduct.Id,
            Code: createdProduct.Code,
            Name: createdProduct.Name,
            MaterialsCount: materials.Count,
            Message: $"Product specification '{createdProduct.Name}' u krijua me sukses me Code '{createdProduct.Code}'. Kosto e materialeve: {totalCost:F2}, Çmim: {calculatedPrice:F2}. Materialet do të konsumohen kur WorkOrder fillon."
        );

        return Result<CreateProductResult>.Success(result);
    }

    /// <summary>
    /// Kthen listën e CodePrefix-eve të kategorive të kërkuara bazuar në ProductCategory.
    /// Për Door: ALUMINI, GLASS, SEAL, HANDLE, LOCK, INSUL, PROFILE, BRACKET, SCREW, FOAM, GASKET, PLATE
    /// Për Window: ALUMINI, GLASS, SEAL, HANDLE, INSUL, PROFILE, BRACKET, SCREW, FOAM, GASKET
    /// </summary>
    private List<string> GetRequiredCategoryPrefixesForProduct(ProductCategory productCategory)
    {
        // Kategoritë e përbashkëta për të dy
        var commonPrefixes = new List<string>
        {
            "ALUMINI",      // Për frame
            "GLASS",        // Xham
            "SEAL",         // Rezina sigilimi
            "INSUL",        // Izolim
            "PROFILE",      // Profile rreshtim
            "BRACKET",      // Kllapa
            "SCREW",        // Vida
            "FOAM",         // Shkumë
            "GASKET"        // Rezina xhami
        };

        if (productCategory == ProductCategory.Door)
        {
            // Për Door duhen edhe:
            var doorPrefixes = new List<string>(commonPrefixes)
            {
                "HANDLE",   // Vara
                "LOCK",     // Kyçe
                "PLATE"     // Pllaka për fletë të derës
            };
            return doorPrefixes;
        }
        else // Window
        {
            // Për Window duhen:
            var windowPrefixes = new List<string>(commonPrefixes)
            {
                "HANDLE"    // Vara dritareje
            };
            return windowPrefixes;
        }
    }
}
