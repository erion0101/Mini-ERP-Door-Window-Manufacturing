using System;

namespace Application.DTOs;

public record CreateMaterialCategoryResult(Guid CategoryId, string Name, string CodePrefix, string Message);
