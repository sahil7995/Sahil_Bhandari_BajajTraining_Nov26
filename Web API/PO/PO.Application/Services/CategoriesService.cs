using PO.Application.Contracts;
using PO.Models;

namespace PO.Application.Services;

public class CategoriesService(ICommonRepository<Category> repository) : CommonService<Category>(repository);
