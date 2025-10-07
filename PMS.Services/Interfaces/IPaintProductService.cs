using System;
using PMS.Models;

namespace PMS.Services.Interfaces;

public interface IPaintProductService
{
    Task<PaintProduct> CreatePaintProductAsync(PaintProduct paintProduct);
}
