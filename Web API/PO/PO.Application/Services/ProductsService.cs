using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class ProductsService(ICommonRepository<Product> repository) : CommonService<Product>(repository);
